using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using SunEyeVision.Log;
using SunEyeVision.PlatformProtocol;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.PlatformService;

/// <summary>
/// 命令处理器契约。每个条目对应原厂一条命令名，参数在 <see cref="PlatformRequest.Body"/>。
/// </summary>
internal delegate PlatformResponse CommandHandler(PlatformRequest request);

/// <summary>
/// 平台服务宿主：TCP 监听 + 长度前缀 JSON 报文 + 命令分派。
/// 传输层自我方实现，报文形状（request/response + nCmd/nCmdRet + body）按原厂取证结果。
/// </summary>
internal sealed class PlatformServer : IDisposable
{
	private readonly ServiceConfig _config;

	private readonly Dictionary<string, CommandHandler> _handlers =
		new Dictionary<string, CommandHandler>(StringComparer.Ordinal);

	private TcpListener _listener;

	private Thread _acceptThread;

	private volatile bool _running;

	private readonly List<NetworkStream> _sessions = new List<NetworkStream>();

	private readonly object _sessionLock = new object();

	/// <summary>写锁：应答与主动推送可能来自不同线程，必须串行写同一连接，否则帧交错。</summary>
	private readonly object _writeLock = new object();

	/// <summary>当前服务实例。命令处理器要主动上报（服务端 → 客户端）时经它广播。</summary>
	internal static PlatformServer Current { get; private set; }

	public PlatformServer(ServiceConfig config)
	{
		_config = config;
	}

	/// <summary>注册一条命令；重复注册直接抛异常（报错优先，不静默覆盖）。</summary>
	public void Register(string commandName, CommandHandler handler)
	{
		if (PlatformCommand.GetId(commandName) == 0)
		{
			throw new ArgumentException("未在命令表中登记的命令名：" + commandName, nameof(commandName));
		}
		if (_handlers.ContainsKey(commandName))
		{
			throw new InvalidOperationException("命令已注册：" + commandName);
		}
		_handlers[commandName] = handler;
	}

	public void Start()
	{
		Current = this;
		_listener = new TcpListener(IPAddress.Parse(_config.ListenAddress), _config.ListenPort);
		_listener.Start();
		_running = true;
		_acceptThread = new Thread(AcceptLoop)
		{
			IsBackground = true,
			Name = "SevPlatformAccept"
		};
		_acceptThread.Start();
	}

	private void AcceptLoop()
	{
		while (_running)
		{
			TcpClient client;
			try
			{
				client = _listener.AcceptTcpClient();
			}
			catch (SocketException)
			{
				return;
			}
			catch (ObjectDisposedException)
			{
				return;
			}
			// 与客户端一致：小报文一问一答必须关 Nagle，否则每条命令多出 200~400ms 往返。
			client.NoDelay = true;
			Thread worker = new Thread(() => Serve(client))
			{
				IsBackground = true,
				Name = "SevPlatformSession"
			};
			worker.Start();
		}
	}

	private void Serve(TcpClient client)
	{
		using (client)
		{
			// 0 = 不因空闲回收：界面与服务端是常驻长连接（原件同样不会因为用户停手就断开）。
			if (_config.IdleTimeoutMs > 0)
			{
				client.ReceiveTimeout = _config.IdleTimeoutMs;
			}
			using NetworkStream stream = client.GetStream();
			RegisterSession(stream);
			// 客户端连上就先拿到一条服务器状态（原厂 infoType 10 = IMVS_SERVER_INFO）。
			// nServerStatus 必须发 0：MainWindowData.cs:898 把 status != 0 解释为「服务异常关闭」
			// 并 Environment.Exit(0)（本方与原厂逐行一致）。此前发 1 会让客户端在连接后自行退出。
			ReportPlatformInfo(10u, EngineCommands.StructBytes(new ImvsSdkDefine.IMVS_SERVER_INFO
			{
				nServerStatus = 0u,
				nReserved = new uint[4]
			}));
			try
			{
			while (_running)
			{
				byte[] payload;
				try
				{
					payload = PlatformFraming.ReadFrame(stream);
				}
				catch (IOException ex)
				{
					// 空闲超时与对端关闭都走这里；留下痕迹，避免"连接莫名断了"无从定位。
					LogHelper.Info($"[平台连接] 读端结束：{ex.Message}");
					return;
				}
				if (payload == null)
				{
					return;
				}
				PlatformResponse response;
				string commandName = null;
				long requestId = 0L;
				try
				{
					PlatformRequest request = PlatformFraming.ReadMessage<PlatformRequest>(payload);
					commandName = request?.Request;
					requestId = request?.RequestId ?? 0L;
					LogHelper.Info($"[平台命令] 开始 {commandName} requestId={requestId}");
					response = Dispatch(request);
					LogHelper.Info($"[平台命令] 完成 {commandName} requestId={requestId} error={response.Error}");
				}
				catch (JsonException ex)
				{
					response = new PlatformResponse
					{
						Response = commandName,
						CommandId = PlatformCommand.GetId(commandName),
						RequestId = requestId,
						Error = PlatformCommand.ParamInvalid,
						Message = "报文不是合法 JSON：" + ex.Message
					};
				}
				catch (Exception ex)
				{
					// 服务端必须留下失败痕迹：命令一旦抛异常，界面侧只会看到错误码，没有这条日志就无从定位。
					LogHelper.Error($"[平台命令] 异常 {commandName} requestId={requestId} {ex.GetType().Name}: {ex.Message} {ex.StackTrace}");
					// 应答必须回填 requestId/nCmd：客户端按 requestId 配对请求与应答，
					// 缺失时会被当成主动推送丢掉，调用方只能一直等到超时。
					response = new PlatformResponse
					{
						Response = commandName,
						CommandId = PlatformCommand.GetId(commandName),
						RequestId = requestId,
						Error = PlatformCommand.NotSupported,
						Message = "处理异常：" + ex.Message
					};
				}
				lock (_writeLock)
				{
					PlatformFraming.WriteFrame(stream, response);
				}
			}
			}
			finally
			{
				UnregisterSession(stream);
			}
		}
	}

	private void RegisterSession(NetworkStream stream)
	{
		lock (_sessionLock)
		{
			_sessions.Add(stream);
		}
	}

	private void UnregisterSession(NetworkStream stream)
	{
		lock (_sessionLock)
		{
			_sessions.Remove(stream);
		}
	}

	/// <summary>
	/// 向所有已连接客户端推送一条消息（服务端主动上报，例如模块结果）。
	/// 单条连接写失败即剔除该连接，不影响其他客户端。
	/// </summary>
	public void Broadcast(object message)
	{
		NetworkStream[] snapshot;
		lock (_sessionLock)
		{
			snapshot = _sessions.ToArray();
		}
		foreach (NetworkStream stream in snapshot)
		{
			try
			{
				lock (_writeLock)
				{
					PlatformFraming.WriteFrame(stream, message);
				}
			}
			catch (IOException)
			{
				UnregisterSession(stream);
			}
			catch (ObjectDisposedException)
			{
				UnregisterSession(stream);
			}
		}
	}

	/// <summary>
	/// 向客户端上报一条平台消息（服务端 → 客户端的观察通道）。
	/// infoType 用原厂 IMVS_OUTPUT_PLATFORM_INFO 的既有编号，载荷是该消息对应的原厂结构体原始字节；
	/// 客户端按同一结构体反序列化后分发给既有订阅者，界面代码不需要改。
	/// </summary>
	public void ReportPlatformInfo(uint infoType, byte[] payload)
	{
		Broadcast(new PlatformResponse
		{
			Response = "ReportPlatformInfo",
			CommandId = 0,
			Body = JsonSerializer.SerializeToElement(new
			{
				infoType,
				data = payload == null ? null : Convert.ToBase64String(payload)
			})
		});
	}

	/// <summary>分派：校验命令名与 nCmd 一致，未注册的命令明确返回不支持。</summary>
	internal PlatformResponse Dispatch(PlatformRequest request)
	{
		if (request == null || string.IsNullOrEmpty(request.Request))
		{
			return new PlatformResponse
			{
				Error = PlatformCommand.ParamInvalid,
				Message = "缺少 request 字段"
			};
		}
		int expected = PlatformCommand.GetId(request.Request);
		if (expected == 0)
		{
			return new PlatformResponse
			{
				Error = PlatformCommand.NotSupported,
				Message = "未登记的命令名：" + request.Request
			};
		}
		if (request.CommandId != expected)
		{
			return new PlatformResponse
			{
				Response = request.Request,
				CommandId = request.CommandId,
				RequestId = request.RequestId,
				Error = PlatformCommand.ParamInvalid,
				Message = "nCmd 与命令名不匹配：nCmd=" + request.CommandId + "，应为 " + expected
			};
		}
		if (!_handlers.TryGetValue(request.Request, out CommandHandler handler))
		{
			return new PlatformResponse
			{
				Response = request.Request,
				CommandId = request.CommandId,
				RequestId = request.RequestId,
				Error = PlatformCommand.NotSupported,
				Message = "命令尚未接入引擎：" + request.Request
			};
		}
		PlatformResponse result = handler(request);
		result.Response = request.Request;
		result.CommandId = request.CommandId;
		result.RequestId = request.RequestId;
		return result;
	}

	/// <summary>空对象体，供无参命令构造应答。</summary>
	internal static JsonElement EmptyBody()
	{
		return JsonSerializer.SerializeToElement(new { });
	}

	public void Dispose()
	{
		if (ReferenceEquals(Current, this))
		{
			Current = null;
		}
		_running = false;
		try
		{
			_listener?.Stop();
		}
		catch (SocketException)
		{
		}
		_listener = null;
		_acceptThread?.Join(1000);
		_acceptThread = null;
	}
}
