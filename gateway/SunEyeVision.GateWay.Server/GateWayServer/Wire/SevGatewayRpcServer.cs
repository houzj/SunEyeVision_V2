using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Text.Json.Nodes;

using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 服务端 cmd 通道（原厂 <c>GW-PlatformSDK</c> 的 <c>tcp://127.0.0.1:10000</c> 角色）。
/// <para>
/// 引擎本就随模块 11000 在本进程内，这一层只做「收行式 JSON → 按命令码分派 → 回行式 JSON」，
/// 与 <see cref="SevGatewayRpcClient"/> 成对；界面进程不再持有引擎，只持有一条 TCP 连接。
/// </para>
/// <para>
/// pub 通道（原厂 <c>:10001</c>）由 <see cref="SevGatewayPubServer"/> 承担：把引擎的结果/事件回调
/// 包成 <c>type=publish</c> 的行式 JSON 推给订阅者。<b>帧封装未复刻</b>（原厂 <c>scommunication.dll</c>
/// 的二进制帧头未取证），因此本通道只保证本产品两端互通，不与原厂原生 SDK 二进制互通。
/// </para>
/// </summary>
internal sealed class SevGatewayRpcServer
{
	private readonly object _sync = new object();

	private readonly List<SevGatewayWireConnection> _sessions = new List<SevGatewayWireConnection>();

	private readonly SevGatewayPubServer _pub = new SevGatewayPubServer();

	private TcpListener _listener;

	private Thread _acceptThread;

	private volatile bool _running;

	private bool _callbacksBound;

	/// <summary>cmd 端口是否在监听。</summary>
	internal bool IsListening => _running;

	/// <summary>当前 pub 订阅数（自测用：等待订阅建立再触发推送，避免时序抖动）。</summary>
	internal int PubSubscriberCount => _pub.SubscriberCount;

	/// <summary>当前 cmd 连接数（自测用）。</summary>
	internal int SessionCount
	{
		get
		{
			lock (_sync)
			{
				return _sessions.Count;
			}
		}
	}

	/// <summary>
	/// 在 <paramref name="ip"/>:<paramref name="cmdPort"/> 起 cmd 监听，并在 <c>cmdPort + 1</c> 起 pub 监听，
	/// 同时把引擎回调接到 pub 广播。返回 0 成功；端口不可绑返回 <see cref="SevGatewayWire.ErrorTransport"/>。
	/// </summary>
	internal int Start(string ip, int cmdPort)
	{
		if (cmdPort <= 0 || cmdPort >= 65535)
		{
			LogHelper.objLog.Error($"[网关cmd] 端口非法：{cmdPort}");
			return SevGatewayWire.ErrorTransport;
		}
		IPAddress address = ResolveAddress(ip);
		lock (_sync)
		{
			if (_running)
			{
				return 0;
			}
			try
			{
				_listener = new TcpListener(address, cmdPort);
				_listener.Start();
			}
			catch (SocketException ex)
			{
				LogHelper.objLog.Error($"[网关cmd] 监听 {address}:{cmdPort} 失败：{ex.Message}");
				_listener = null;
				return SevGatewayWire.ErrorTransport;
			}
			_running = true;
			_acceptThread = new Thread(() => AcceptLoop(_listener, cmdPort))
			{
				IsBackground = true,
				Name = "SevGatewayCmdAccept"
			};
			_acceptThread.Start();
		}

		LogHelper.objLog.Info($"[网关cmd] 已监听 {address}:{cmdPort}（行式 JSON，命令码分派）");

		int pubCode = _pub.Start(address, cmdPort + 1);
		if (pubCode != 0)
		{
			// cmd 通道可用但 pub 不可用：显式登记，回调不会被静默丢弃（订阅者会收到连接失败日志）。
			LogHelper.objLog.Error($"[网关cmd] pub 通道监听 {address}:{cmdPort + 1} 失败，"
				+ "设备数据/事件回调暂不可推送（cmd 通道不受影响）");
		}
		BindEngineCallbacks();
		return 0;
	}

	/// <summary>停止监听、断开所有会话与 pub 订阅，并解绑引擎回调。</summary>
	internal void Stop()
	{
		UnbindEngineCallbacks();
		_pub.Stop();
		lock (_sync)
		{
			_running = false;
			try
			{
				_listener?.Stop();
			}
			catch (SocketException)
			{
				// 关闭失败不影响退出流程。
			}
			_listener = null;
			foreach (SevGatewayWireConnection session in _sessions.ToArray())
			{
				session.Dispose();
			}
			_sessions.Clear();
		}
	}

	#region cmd 连接

	private void AcceptLoop(TcpListener listener, int cmdPort)
	{
		while (_running)
		{
			TcpClient client;
			try
			{
				client = listener.AcceptTcpClient();
			}
			catch (SocketException ex)
			{
				if (_running)
				{
					LogHelper.objLog.Error($"[网关cmd] 接受连接失败：{ex.Message}");
				}
				return;
			}
			catch (ObjectDisposedException)
			{
				return;
			}
			SevGatewayWireConnection session = new SevGatewayWireConnection(client, $"cmd/{cmdPort}");
			lock (_sync)
			{
				_sessions.Add(session);
			}
			Thread worker = new Thread(() => ServeSession(session))
			{
				IsBackground = true,
				Name = "SevGatewayCmdSession"
			};
			worker.Start();
		}
	}

	private void ServeSession(SevGatewayWireConnection session)
	{
		LogHelper.objLog.Info($"[网关cmd] 客户端接入：{session.Name}");
		try
		{
			while (_running)
			{
				string line = session.Reader.ReadLine();
				if (line == null)
				{
					break;
				}
				HandleLine(session, line);
			}
		}
		catch (IOException)
		{
			// 对端断开：正常收尾，不当异常刷日志。
		}
		catch (ObjectDisposedException)
		{
			// 服务端停止时主动关闭会话。
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关cmd] 会话异常：{ex}");
		}
		finally
		{
			lock (_sync)
			{
				_sessions.Remove(session);
			}
			session.Dispose();
			LogHelper.objLog.Info($"[网关cmd] 客户端断开：{session.Name}");
		}
	}

	/// <summary>处理一行请求：解析 → 校验 → 分派 → 回包。任何一步失败都回显式错误应答。</summary>
	internal void HandleLine(SevGatewayWireConnection session, string line)
	{
		JsonObject message = SevGatewayWire.TryParse(line, out string parseError);
		if (message == null)
		{
			LogHelper.objLog.Error($"[网关cmd] 非法报文（{session.Name}）：{parseError}");
			session.Send(SevGatewayWire.CreateResponse(
				0, string.Empty, 0, SevGatewayWire.ErrorMalformedMessage, "非法报文：" + parseError, null));
			return;
		}
		if (!SevGatewayWire.TryReadHead(message, out SevGatewayWire.Head head, out string headError))
		{
			LogHelper.objLog.Error($"[网关cmd] 报文头非法（{session.Name}）：{headError}");
			session.Send(SevGatewayWire.CreateResponse(
				0, string.Empty, 0, SevGatewayWire.ErrorMalformedMessage, "报文头非法：" + headError, null));
			return;
		}
		if (!string.Equals(head.Type, SevGatewayWire.TypeRequest, StringComparison.Ordinal))
		{
			LogHelper.objLog.Error($"[网关cmd] 非请求报文（{session.Name}）：type={head.Type}");
			session.Send(SevGatewayWire.CreateResponse(
				head.Command, head.Description, head.RequestId,
				SevGatewayWire.ErrorMalformedMessage, "head.type 必须为 request", null));
			return;
		}
		if (!SevGatewayCommandTable.TryResolve(head.Command, head.Description, out SevGatewayCommandTable.Entry command))
		{
			string detail = head.Command != 0
				? $"未知命令码 {head.Command}（description={head.Description}）"
				: $"未知命令名 {head.Description}";
			LogHelper.objLog.Error($"[网关cmd] {detail}");
			session.Send(SevGatewayWire.CreateResponse(
				head.Command, head.Description, head.RequestId,
				SevGatewayWire.ErrorUnknownCommand, detail, null));
			return;
		}

		SevGatewayRpcDispatcher.Result result = SevGatewayRpcDispatcher.Dispatch(
			command.Name, SevGatewayWire.GetObject(message, "body"));
		if (result.Code != 0)
		{
			LogHelper.objLog.Error($"[网关cmd] 命令 {command.Name} 失败：0x{result.Code:X8} {result.ErrorDesc}");
		}
		session.Send(SevGatewayWire.CreateResponse(
			command.Code,
			command.Name,
			head.RequestId,
			result.Code,
			result.ErrorDesc,
			result.Body));
	}

	#endregion

	#region pub 广播

	/// <summary>把引擎回调包成 pub 报文推给所有订阅者（无订阅者时不报错，避免每帧刷日志）。</summary>
	private void Broadcaster(string kind, JsonObject body)
	{
		if (body == null)
		{
			return;
		}
		body["kind"] = kind;
		_pub.Broadcast(SevGatewayWire.CreatePublish(kind, body));
	}

	private void BindEngineCallbacks()
	{
		if (_callbacksBound)
		{
			return;
		}
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.SetResultCallback(OnResult, IntPtr.Zero);
		runtime.SetRecvEventCallback(OnRecvEvent, IntPtr.Zero);
		runtime.SetEventCallback(OnEventStatus, IntPtr.Zero);
		_callbacksBound = true;
	}

	private void UnbindEngineCallbacks()
	{
		if (!_callbacksBound)
		{
			return;
		}
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.SetResultCallback(null, IntPtr.Zero);
		runtime.SetRecvEventCallback(null, IntPtr.Zero);
		runtime.SetEventCallback(null, IntPtr.Zero);
		_callbacksBound = false;
	}

	/// <summary>设备收到数据：原厂 <c>Instance_DeviceResultCallBack</c> 的载荷（模块号、地址号、原始字节）。</summary>
	private void OnResult(int moduleId, int addressId, IntPtr data, int length, IntPtr userData)
	{
		if (data == IntPtr.Zero || length <= 0)
		{
			return;
		}
		byte[] payload = new byte[length];
		System.Runtime.InteropServices.Marshal.Copy(data, payload, 0, length);
		Broadcaster("deviceData", new JsonObject
		{
			["moduleId"] = moduleId,
			["addressId"] = addressId,
			["length"] = length,
			["data"] = Convert.ToBase64String(payload)
		});
	}

	/// <summary>接收事件命中：载荷是 <c>RECV_EVENT_OUTPUT_RESULT_SINGLE[]</c>（原厂回调的第 1/4/5 参数）。</summary>
	private void OnRecvEvent(int eventId, IntPtr eventName, IntPtr eventType, int count, IntPtr data, IntPtr userData)
	{
		if (data == IntPtr.Zero || count <= 0)
		{
			return;
		}
		Array results = SevGatewayWireCodec.ReadArrayFromBuffer(
			typeof(GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE), data, count);
		Broadcaster("recvEvent", new JsonObject
		{
			["eventId"] = eventId,
			["results"] = SevGatewayWireCodec.ToArrayNode(results)
		});
	}

	/// <summary>状态事件：按原厂回调的载荷形状（模块号/方案结果/分析数组/文本）分别推送。</summary>
	private void OnEventStatus(GatewaySdkDefine.eEVENT_TYPE type, IntPtr data, IntPtr userData, int length)
	{
		JsonObject body = new JsonObject
		{
			["eventType"] = (int)type
		};
		if (type == GatewaySdkDefine.eEVENT_TYPE.EVENT_CONNECT
			|| type == GatewaySdkDefine.eEVENT_TYPE.EVENT_DISCONNECT)
		{
			body["shape"] = "moduleId";
			body["moduleId"] = data == IntPtr.Zero ? 0 : System.Runtime.InteropServices.Marshal.ReadInt32(data);
		}
		else if (type == GatewaySdkDefine.eEVENT_TYPE.EVENT_LOAD_SOLUTION_FINISHED
			|| type == GatewaySdkDefine.eEVENT_TYPE.EVENT_SAVE_SOLUTION_FINISHED)
		{
			body["shape"] = "solution";
			body["errorCode"] = data == IntPtr.Zero
				? 0
				: System.Runtime.InteropServices.Marshal.ReadInt32(data);
		}
		else if ((type == GatewaySdkDefine.eEVENT_TYPE.GW_EVENT_ANALYZE
				|| type == GatewaySdkDefine.eEVENT_TYPE.GW_EVENT_SEND)
			&& data != IntPtr.Zero && length > 0)
		{
			body["shape"] = "analysis";
			Array items = SevGatewayWireCodec.ReadArrayFromBuffer(
				typeof(GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS), data,
				length / System.Runtime.InteropServices.Marshal.SizeOf(typeof(GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS)));
			body["items"] = SevGatewayWireCodec.ToArrayNode(items);
		}
		else if (data != IntPtr.Zero && length > 0)
		{
			byte[] payload = new byte[length];
			System.Runtime.InteropServices.Marshal.Copy(data, payload, 0, length);
			body["shape"] = "bytes";
			body["data"] = Convert.ToBase64String(payload);
		}
		else
		{
			body["shape"] = "none";
		}
		Broadcaster("eventStatus", body);
	}

	#endregion

	private static IPAddress ResolveAddress(string ip)
	{
		if (string.IsNullOrWhiteSpace(ip))
		{
			return IPAddress.Loopback;
		}
		return IPAddress.TryParse(ip, out IPAddress address) ? address : IPAddress.Loopback;
	}
}

/// <summary>一条行式 JSON 连接（cmd 会话或 pub 订阅者）。</summary>
internal sealed class SevGatewayWireConnection : IDisposable
{
	private readonly object _writeLock = new object();

	private readonly TcpClient _client;

	internal SevGatewayWireConnection(TcpClient client, string name, int readTimeoutMilliseconds = 0)
	{
		_client = client;
		Name = name;
		if (readTimeoutMilliseconds > 0)
		{
			// 只给 cmd 会话设读超时（服务端卡死时不至于让界面线程永久阻塞）；pub 订阅保持无限等待。
			_client.ReceiveTimeout = readTimeoutMilliseconds;
		}
		try
		{
			_client.NoDelay = true;
		}
		catch (SocketException)
		{
			// NoDelay 设置失败不影响功能。
		}
		Stream = _client.GetStream();
		Reader = new StreamReader(Stream, new UTF8Encoding(false), false, 4096, true);
		Writer = new StreamWriter(Stream, new UTF8Encoding(false), 4096, true) { AutoFlush = false };
	}

	internal string Name { get; }

	internal NetworkStream Stream { get; }

	internal StreamReader Reader { get; }

	internal StreamWriter Writer { get; }	/// <summary>写一行 JSON（整行加锁，避免多线程广播时半行交错）。</summary>
	internal bool Send(JsonObject message)
	{
		string line = SevGatewayWire.Serialize(message);
		lock (_writeLock)
		{
			try
			{
				Writer.Write(line);
				Writer.Write('\n');
				Writer.Flush();
				return true;
			}
			catch (IOException)
			{
				return false;
			}
			catch (ObjectDisposedException)
			{
				return false;
			}
		}
	}

	public void Dispose()
	{
		try
		{
			Writer?.Dispose();
		}
		catch (IOException)
		{
			// 断开阶段的写失败无需处理。
		}
		try
		{
			Reader?.Dispose();
		}
		catch (IOException)
		{
			// 同上。
		}
		try
		{
			_client?.Close();
		}
		catch (SocketException)
		{
			// 同上。
		}
	}
}

/// <summary>
/// pub 通道（原厂 <c>tcp://0.0.0.0:10001</c> 的角色）：维护订阅连接并把推送报文广播出去。
/// 订阅者掉线只移除连接并记日志；推送失败不阻塞调用方（回调来自设备接收线程）。
/// </summary>
internal sealed class SevGatewayPubServer
{
	private readonly object _sync = new object();

	private readonly List<SevGatewayWireConnection> _subscribers = new List<SevGatewayWireConnection>();

	private TcpListener _listener;

	private Thread _acceptThread;

	private volatile bool _running;

	internal bool IsListening => _running;

	internal int SubscriberCount
	{
		get
		{
			lock (_sync)
			{
				return _subscribers.Count;
			}
		}
	}

	internal int Start(IPAddress address, int port)
	{
		lock (_sync)
		{
			if (_running)
			{
				return 0;
			}
			try
			{
				_listener = new TcpListener(address, port);
				_listener.Start();
			}
			catch (SocketException ex)
			{
				LogHelper.objLog.Error($"[网关pub] 监听 {address}:{port} 失败：{ex.Message}");
				_listener = null;
				return SevGatewayWire.ErrorTransport;
			}
			_running = true;
			_acceptThread = new Thread(() => AcceptLoop(_listener, port))
			{
				IsBackground = true,
				Name = "SevGatewayPubAccept"
			};
			_acceptThread.Start();
		}
		LogHelper.objLog.Info($"[网关pub] 已监听 {address}:{port}（订阅推送）");
		return 0;
	}

	internal void Stop()
	{
		lock (_sync)
		{
			_running = false;
			try
			{
				_listener?.Stop();
			}
			catch (SocketException)
			{
				// 关闭失败不影响退出流程。
			}
			_listener = null;
			foreach (SevGatewayWireConnection subscriber in _subscribers)
			{
				subscriber.Dispose();
			}
			_subscribers.Clear();
		}
	}

	/// <summary>广播一条推送报文；返回实际送达的订阅者数。</summary>
	internal int Broadcast(JsonObject message)
	{
		SevGatewayWireConnection[] snapshot;
		lock (_sync)
		{
			snapshot = _subscribers.ToArray();
		}
		int sent = 0;
		foreach (SevGatewayWireConnection subscriber in snapshot)
		{
			if (subscriber.Send(message))
			{
				sent++;
			}
			else
			{
				lock (_sync)
				{
					_subscribers.Remove(subscriber);
				}
				subscriber.Dispose();
				LogHelper.objLog.Info($"[网关pub] 订阅者已断开：{subscriber.Name}");
			}
		}
		return sent;
	}

	private void AcceptLoop(TcpListener listener, int port)
	{
		while (_running)
		{
			TcpClient client;
			try
			{
				client = listener.AcceptTcpClient();
			}
			catch (SocketException ex)
			{
				if (_running)
				{
					LogHelper.objLog.Error($"[网关pub] 接受订阅失败：{ex.Message}");
				}
				return;
			}
			catch (ObjectDisposedException)
			{
				return;
			}
			SevGatewayWireConnection subscriber = new SevGatewayWireConnection(client, $"pub/{port}");
			lock (_sync)
			{
				_subscribers.Add(subscriber);
			}
			LogHelper.objLog.Info($"[网关pub] 订阅者接入：{subscriber.Name}");
			// 订阅通道单向（服务端 → 界面），读端只用于感知对端断开。
			Thread watcher = new Thread(() => WatchSubscriber(subscriber))
			{
				IsBackground = true,
				Name = "SevGatewayPubWatch"
			};
			watcher.Start();
		}
	}

	private void WatchSubscriber(SevGatewayWireConnection subscriber)
	{
		try
		{
			while (_running)
			{
				if (subscriber.Reader.ReadLine() == null)
				{
					break;
				}
				// 订阅者上行报文当前无定义（原厂 pub 订阅细节未取证）：明确记日志而不是静默丢弃。
				LogHelper.objLog.Info($"[网关pub] 忽略订阅者上行报文（未定义）：{subscriber.Name}");
			}
		}
		catch (IOException)
		{
			// 正常断开。
		}
		catch (ObjectDisposedException)
		{
			// 服务端停止。
		}
		finally
		{
			lock (_sync)
			{
				_subscribers.Remove(subscriber);
			}
			subscriber.Dispose();
		}
	}
}
