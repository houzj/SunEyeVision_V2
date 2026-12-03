using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using SunEyeVision.PlatformProtocol;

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
			client.ReceiveTimeout = _config.IdleTimeoutMs;
			using NetworkStream stream = client.GetStream();
			while (_running)
			{
				byte[] payload;
				try
				{
					payload = PlatformFraming.ReadFrame(stream);
				}
				catch (IOException)
				{
					return;
				}
				if (payload == null)
				{
					return;
				}
				PlatformResponse response;
				try
				{
					response = Dispatch(PlatformFraming.ReadMessage<PlatformRequest>(payload));
				}
				catch (JsonException ex)
				{
					response = new PlatformResponse
					{
						Error = PlatformCommand.ParamInvalid,
						Message = "报文不是合法 JSON：" + ex.Message
					};
				}
				catch (Exception ex)
				{
					response = new PlatformResponse
					{
						Error = PlatformCommand.NotSupported,
						Message = "处理异常：" + ex.Message
					};
				}
				PlatformFraming.WriteFrame(stream, response);
			}
		}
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
