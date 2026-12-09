using System;
using System.IO;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;

using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 界面进程侧的网关客户端（原厂 <c>GW-PlatformSDK.dll</c> 的角色）：一条 TCP 连到服务端 cmd 端口，
/// 每条命令一行 JSON。连接参数来自模块 11000 参数 <c>GetProxyInitPort</c>
/// （证据：<c>GlobalCommunication.xaml.cs:621</c> → <c>MainArea.InitSource</c> → 本类 <see cref="Connect"/>）。
/// <para>
/// 本进程<b>不</b>持有引擎：<see cref="SevGatewayRuntime"/> 只在服务端进程里由
/// <see cref="SevGatewayEngine.Initialize"/> 初始化；这里所有能力都必须经 TCP 到达服务端，
/// 连不上就是显式错误（<see cref="SevGatewayWire.ErrorTransport"/>），绝不本地伪造成功。
/// </para>
/// <para>
/// 回调：<c>GW_PF_SetResultCallback</c> 等只在本地登记委托，实际数据由 pub 通道
/// （<c>cmdPort + 1</c>）推送回来后再按原厂签名（<see cref="IntPtr"/> 缓冲区）转交。
/// </para>
/// </summary>
internal sealed class SevGatewayRpcClient
{
	private const int ConnectTimeoutMilliseconds = 3000;

	/// <summary>cmd 应答读取上限：服务端卡死时不让界面线程无限等待。</summary>
	private const int CmdReadTimeoutMilliseconds = 30000;

	private readonly object _sync = new object();

	private readonly object _callbackSync = new object();

	private TcpClient _client;

	private SevGatewayWireConnection _connection;

	private long _requestId;

	private string _ip;

	private int _port;

	private volatile bool _pubListening;

	private readonly object _pubSync = new object();

	private SevGatewayWireConnection _pubConnection;

	private delegateResultCallBack _resultCallback;

	private IntPtr _resultUserData;

	private delegateRecvEventCallBack _recvEventCallback;

	private IntPtr _recvEventUserData;

	private delegateEventCallBack _eventCallback;

	private IntPtr _eventUserData;

	private SevGatewayRpcClient()
	{
	}

	internal static SevGatewayRpcClient Instance { get; } = new SevGatewayRpcClient();

	/// <summary>cmd 通道是否已连接。</summary>
	internal bool IsConnected
	{
		get
		{
			lock (_sync)
			{
				return _connection != null && _client != null && _client.Connected;
			}
		}
	}

	/// <summary>当前 cmd 端点（未连接时为空/0）。</summary>
	internal string EndPoint
	{
		get
		{
			lock (_sync)
			{
				return _ip == null ? null : $"{_ip}:{_port}";
			}
		}
	}

	#region 连接

	/// <summary>
	/// 连接服务端 cmd 端口并起 pub 订阅。返回 0 成功；
	/// 端口未就绪/拒绝连接返回 <see cref="SevGatewayWire.ErrorTransport"/>（同时记录明确日志）。
	/// </summary>
	internal int Connect(string ip, int port)
	{
		if (port <= 0 || port >= 65535)
		{
			LogHelper.objLog.Error($"[网关客户端] 端口非法：{port}（应取模块 11000 参数 GetProxyInitPort）");
			return SevGatewayWire.ErrorTransport;
		}
		string host = string.IsNullOrWhiteSpace(ip) ? "127.0.0.1" : ip;
		StopPubListener();
		lock (_sync)
		{
			if (_connection != null && _port == port && string.Equals(_ip, host, StringComparison.Ordinal))
			{
				return 0;
			}
			CloseConnectionLocked();
			TcpClient client = new TcpClient();
			try
			{
				IAsyncResult pending = client.BeginConnect(host, port, null, null);
				if (!pending.AsyncWaitHandle.WaitOne(ConnectTimeoutMilliseconds))
				{
					client.Close();
					LogHelper.objLog.Error($"[网关客户端] 连接 {host}:{port} 超时（{ConnectTimeoutMilliseconds}ms）"
						+ "——服务端 cmd 通道未就绪");
					return SevGatewayWire.ErrorTransport;
				}
				client.EndConnect(pending);
			}
			catch (SocketException ex)
			{
				client.Close();
				LogHelper.objLog.Error($"[网关客户端] 连接 {host}:{port} 失败：{ex.SocketErrorCode} {ex.Message}");
				return SevGatewayWire.ErrorTransport;
			}
			catch (ObjectDisposedException ex)
			{
				client.Close();
				LogHelper.objLog.Error($"[网关客户端] 连接 {host}:{port} 失败：{ex.Message}");
				return SevGatewayWire.ErrorTransport;
			}
			_client = client;
			_connection = new SevGatewayWireConnection(client, $"client/{host}:{port}", CmdReadTimeoutMilliseconds);
			_ip = host;
			_port = port;
		}
		LogHelper.objLog.Info($"[网关客户端] 已连接服务端 cmd 通道 {host}:{port}");
		StartPubListener(host, port + 1);
		return 0;
	}

	/// <summary>断开 cmd 与 pub 通道（服务端引擎继续运行，模块/设备表不随界面关闭而清空）。</summary>
	internal void Disconnect()
	{
		StopPubListener();
		lock (_sync)
		{
			CloseConnectionLocked();
		}
	}

	private void CloseConnectionLocked()
	{
		_connection?.Dispose();
		_connection = null;
		_client = null;
		_port = 0;
		_ip = null;
	}

	/// <summary>传输层失败后按原端点重连一次（界面与服务平台同时重启的常见场景）。</summary>
	private bool TryReconnectLocked()
	{
		string host = _ip;
		int port = _port;
		if (host == null || port <= 0)
		{
			return false;
		}
		CloseConnectionLocked();
		return Connect(host, port) == 0;
	}

	#endregion

	#region 请求

	/// <summary>按命令名发一条命令（命令码自动取自命令表）。</summary>
	internal int Invoke(string operation, JsonObject args, out JsonObject body)
	{
		return Invoke(SevGatewayCommandTable.CodeOf(operation), operation, args, out body);
	}

	/// <summary>发一条命令（显式命令码 + 命令名，服务端按两者一致性校验）。</summary>
	internal int Invoke(int command, string operation, JsonObject args, out JsonObject body)
	{
		body = null;
		lock (_sync)
		{
			if (_connection == null && !TryReconnectLocked())
			{
				LogHelper.objLog.Error($"[网关客户端] 未连接服务端，命令 {operation} 无法发送");
				return SevGatewayWire.ErrorTransport;
			}
			SevGatewayWireConnection connection = _connection;
			long requestId = ++_requestId;
			JsonObject request = SevGatewayWire.CreateRequest(operation, command, requestId, args);
			try
			{
				connection.Writer.Write(SevGatewayWire.Serialize(request));
				connection.Writer.Write('\n');
				connection.Writer.Flush();
				string responseLine = connection.Reader.ReadLine();
				if (responseLine == null)
				{
					// 服务端关闭连接时命令可能已执行：不自动重发（避免重复建模块/重复下发设备写），
					// 由调用方在下一次操作时经 TryReconnectLocked 重连。
					CloseConnectionLocked();
					LogHelper.objLog.Error($"[网关客户端] 命令 {operation} 应答为空（连接被关闭）");
					return SevGatewayWire.ErrorTransport;
				}
				JsonObject response = SevGatewayWire.TryParse(responseLine, out string error);
				if (response == null)
				{
					LogHelper.objLog.Error($"[网关客户端] 命令 {operation} 应答非法：{error}");
					return SevGatewayWire.ErrorMalformedMessage;
				}
				if (!SevGatewayWire.TryReadHead(response, out SevGatewayWire.Head head, out string headError))
				{
					LogHelper.objLog.Error($"[网关客户端] 命令 {operation} 应答头非法：{headError}");
					return SevGatewayWire.ErrorMalformedMessage;
				}
				if (head.RequestId != 0 && head.RequestId != requestId)
				{
					// 行式请求/应答严格配对；串号说明通道上有别的东西，按非法应答拒绝。
					LogHelper.objLog.Error($"[网关客户端] 命令 {operation} 应答序号不符：期望 {requestId}，收到 {head.RequestId}");
					return SevGatewayWire.ErrorMalformedMessage;
				}
				body = SevGatewayWire.GetObject(response, "body");
				return head.ErrorCode;
			}
			catch (IOException ex)
			{
				CloseConnectionLocked();
				LogHelper.objLog.Error($"[网关客户端] 命令 {operation} 传输失败：{ex.Message}");
				return SevGatewayWire.ErrorTransport;
			}
			catch (ObjectDisposedException ex)
			{
				CloseConnectionLocked();
				LogHelper.objLog.Error($"[网关客户端] 命令 {operation} 连接已释放：{ex.Message}");
				return SevGatewayWire.ErrorTransport;
			}
		}
	}

	#endregion

	#region 回调登记

	internal int SetResultCallback(delegateResultCallBack callback, IntPtr userData)
	{
		lock (_callbackSync)
		{
			_resultCallback = callback;
			_resultUserData = userData;
		}
		return 0;
	}

	internal int SetRecvEventCallback(delegateRecvEventCallBack callback, IntPtr userData)
	{
		lock (_callbackSync)
		{
			_recvEventCallback = callback;
			_recvEventUserData = userData;
		}
		return 0;
	}

	internal int SetEventCallback(delegateEventCallBack callback, IntPtr userData)
	{
		lock (_callbackSync)
		{
			_eventCallback = callback;
			_eventUserData = userData;
		}
		return 0;
	}

	#endregion

	#region pub 订阅

	private void StartPubListener(string host, int pubPort)
	{
		if (pubPort <= 0 || pubPort >= 65535)
		{
			LogHelper.objLog.Error($"[网关客户端] pub 端口非法：{pubPort}（按 cmd 端口 + 1 计算）");
			return;
		}
		Thread thread = new Thread(() => PubLoop(host, pubPort))
		{
			IsBackground = true,
			Name = "SevGatewayPubClient"
		};
		_pubListening = true;
		thread.Start();
	}

	private void StopPubListener()
	{
		_pubListening = false;
		lock (_pubSync)
		{
			_pubConnection?.Dispose();
			_pubConnection = null;
		}
	}

	private void PubLoop(string host, int pubPort)
	{
		while (_pubListening)
		{
			TcpClient client = null;
			try
			{
				client = new TcpClient();
				IAsyncResult pending = client.BeginConnect(host, pubPort, null, null);
				if (!pending.AsyncWaitHandle.WaitOne(ConnectTimeoutMilliseconds))
				{
					LogHelper.objLog.Error($"[网关客户端] 连接 pub 通道 {host}:{pubPort} 超时，"
						+ "设备数据/事件回调暂不可用（cmd 通道不受影响）");
					Thread.Sleep(2000);
					continue;
				}
				client.EndConnect(pending);
				LogHelper.objLog.Info($"[网关客户端] 已订阅 pub 通道 {host}:{pubPort}");
				using (SevGatewayWireConnection connection = new SevGatewayWireConnection(client, $"pubclient/{host}:{pubPort}"))
				{
					lock (_pubSync)
					{
						_pubConnection = connection;
					}
					while (_pubListening)
					{
						string line = connection.Reader.ReadLine();
						if (line == null)
						{
							break;
						}
						DispatchPublish(line);
					}
					lock (_pubSync)
					{
						if (ReferenceEquals(_pubConnection, connection))
						{
							_pubConnection = null;
						}
					}
				}
			}
			catch (SocketException ex)
			{
				LogHelper.objLog.Error($"[网关客户端] pub 通道连接失败：{ex.SocketErrorCode} {ex.Message}");
				Thread.Sleep(2000);
			}
			catch (IOException ex)
			{
				LogHelper.objLog.Error($"[网关客户端] pub 通道读失败：{ex.Message}");
				Thread.Sleep(2000);
			}
			catch (ObjectDisposedException)
			{
				return;
			}
			finally
			{
				client?.Close();
			}
		}
	}

	/// <summary>把一条 pub 推送按 <c>kind</c> 还原成原厂回调签名（<see cref="IntPtr"/> 缓冲区）。</summary>
	private void DispatchPublish(string line)
	{
		JsonObject message = SevGatewayWire.TryParse(line, out string error);
		if (message == null)
		{
			LogHelper.objLog.Error($"[网关客户端] pub 报文非法：{error}");
			return;
		}
		JsonObject body = SevGatewayWire.GetObject(message, "body");
		string kind = SevGatewayWire.GetString(body, "kind")
			?? SevGatewayWire.GetString(SevGatewayWire.GetObject(message, "head"), "description");
		try
		{
			switch (kind)
			{
				case "deviceData":
					OnDeviceData(body);
					break;

				case "recvEvent":
					OnRecvEvent(body);
					break;

				case "eventStatus":
					OnEventStatus(body);
					break;

				default:
					LogHelper.objLog.Error($"[网关客户端] pub 推送类型未处理：{kind}（本轮未定义，不静默丢弃）");
					break;
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关客户端] pub 回调异常 kind={kind}：{ex}");
		}
	}

	private void OnDeviceData(JsonObject body)
	{
		delegateResultCallBack callback;
		IntPtr userData;
		lock (_callbackSync)
		{
			callback = _resultCallback;
			userData = _resultUserData;
		}
		if (callback == null)
		{
			LogHelper.objLog.Error("[网关客户端] 收到设备数据但未登记结果回调，已丢弃（GW_PF_SetResultCallback 未调用）");
			return;
		}
		byte[] payload = DecodePayload(body);
		if (payload == null || payload.Length == 0)
		{
			return;
		}
		int moduleId = SevGatewayWire.TryGetInt(body, "moduleId", out int module) ? module : 0;
		int addressId = SevGatewayWire.TryGetInt(body, "addressId", out int address) ? address : -1;
		IntPtr buffer = Marshal.AllocHGlobal(payload.Length);
		try
		{
			Marshal.Copy(payload, 0, buffer, payload.Length);
			callback(moduleId, addressId, buffer, payload.Length, userData);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	private void OnRecvEvent(JsonObject body)
	{
		delegateRecvEventCallBack callback;
		IntPtr userData;
		lock (_callbackSync)
		{
			callback = _recvEventCallback;
			userData = _recvEventUserData;
		}
		if (callback == null)
		{
			LogHelper.objLog.Error("[网关客户端] 收到接收事件但未登记回调，已丢弃（GW_PF_SetRecvEventCalBack 未调用）");
			return;
		}
		if (!SevGatewayWire.TryGetInt(body, "eventId", out int eventId))
		{
			eventId = 0;
		}
		JsonArray items = SevGatewayWire.GetArray(body, "results");
		GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results = items == null
			? Array.Empty<GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE>()
			: SevGatewayWireCodec.FromArrayNode<GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE>(items);
		if (results.Length == 0)
		{
			return;
		}
		int elementSize = Marshal.SizeOf(typeof(GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE));
		IntPtr buffer = Marshal.AllocHGlobal(elementSize * results.Length);
		try
		{
			for (int i = 0; i < results.Length; i++)
			{
				Marshal.StructureToPtr(results[i], IntPtr.Add(buffer, i * elementSize), false);
			}
			callback(eventId, IntPtr.Zero, IntPtr.Zero, results.Length, buffer, userData);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	private void OnEventStatus(JsonObject body)
	{
		delegateEventCallBack callback;
		IntPtr userData;
		lock (_callbackSync)
		{
			callback = _eventCallback;
			userData = _eventUserData;
		}
		if (callback == null)
		{
			LogHelper.objLog.Error("[网关客户端] 收到状态事件但未登记回调，已丢弃（GW_PF_SetEventCalBack 未调用）");
			return;
		}
		if (!SevGatewayWire.TryGetInt(body, "eventType", out int eventType))
		{
			eventType = 0;
		}
		string shape = SevGatewayWire.GetString(body, "shape") ?? "none";
		IntPtr buffer = IntPtr.Zero;
		int length = 0;
		try
		{
			switch (shape)
			{
				case "moduleId":
					SevGatewayWire.TryGetInt(body, "moduleId", out int moduleId);
					buffer = Marshal.AllocHGlobal(sizeof(int));
					Marshal.WriteInt32(buffer, moduleId);
					length = sizeof(int);
					break;

				case "solution":
					SevGatewayWire.TryGetInt(body, "errorCode", out int errorCode);
					length = Marshal.SizeOf(typeof(GatewaySdkDefine.LOAD_SOLUTION_FINISHED_PARAM));
					buffer = Marshal.AllocHGlobal(length);
					for (int i = 0; i < length; i++)
					{
						Marshal.WriteByte(buffer, i, 0);
					}
					Marshal.WriteInt32(buffer, errorCode);
					break;

				case "analysis":
				{
					JsonArray items = SevGatewayWire.GetArray(body, "items");
					GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS[] values = items == null
						? Array.Empty<GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS>()
						: SevGatewayWireCodec.FromArrayNode<GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS>(items);
					int elementSize = Marshal.SizeOf(typeof(GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS));
					length = elementSize * values.Length;
					if (length == 0)
					{
						break;
					}
					buffer = Marshal.AllocHGlobal(length);
					for (int i = 0; i < values.Length; i++)
					{
						Marshal.StructureToPtr(values[i], IntPtr.Add(buffer, i * elementSize), false);
					}
					break;
				}

				case "bytes":
				{
					byte[] payload = DecodePayload(body);
					length = payload?.Length ?? 0;
					if (length == 0)
					{
						break;
					}
					buffer = Marshal.AllocHGlobal(length);
					Marshal.Copy(payload, 0, buffer, length);
					break;
				}

				default:
					LogHelper.objLog.Error($"[网关客户端] 状态事件载荷形状未处理：{shape}");
					break;
			}
			callback((GatewaySdkDefine.eEVENT_TYPE)eventType, buffer, userData, length);
		}
		finally
		{
			if (buffer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(buffer);
			}
		}
	}

	private static byte[] DecodePayload(JsonObject body)
	{
		string base64 = SevGatewayWire.GetString(body, "data");
		if (string.IsNullOrEmpty(base64))
		{
			return null;
		}
		try
		{
			return Convert.FromBase64String(base64);
		}
		catch (FormatException ex)
		{
			LogHelper.objLog.Error("[网关客户端] pub 载荷不是合法 Base64：" + ex.Message);
			return null;
		}
	}

	#endregion
}
