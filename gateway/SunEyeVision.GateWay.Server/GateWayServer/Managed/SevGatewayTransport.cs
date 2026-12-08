using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 托管通信传输基类，替换原厂 <c>MvTcpClient.dll</c> / <c>MvTcpServer.dll</c> / <c>MvUdp.dll</c> / <c>MvSerial.dll</c>。
/// <para>
/// 收到数据先入接收队列：界面「接收数据」走平台 dataqueue 通道
/// （<c>SevCommManagerModule.GetReadData</c> → <c>GetBinaryDataForDataqueue(ID, nDataSize, "ReadData-设备#地址")</c>）。
/// <c>GW_PF_ReadData</c> 是另一条语义——**按地址读设备**：<c>CommunicationDevice.DataSynCmdExecute</c>
/// 按 <c>PollEnable</c> 逐个地址调 <c>GW_ReadData(moduleId, addressId, 2*num)</c>，由协议设备组帧问答后返回寄存器字节。
/// 两者不可混用：队列没有地址维度，不能拿来回答按地址读。
/// </para>
/// </summary>
internal abstract class SevGatewayTransport : IDisposable
{
	protected readonly object Sync = new object();

	private readonly Queue<byte> _received = new Queue<byte>();

	private bool _disposed;

	/// <summary>是否已建立可用连接。</summary>
	internal bool IsOpen { get; private set; }

	/// <summary>
	/// 当前数据的地址号：协议设备按地址问答时由驱动在发请求前写下该地址，
	/// 透传通道保持 -1。接收事件按 模块/地址 绑定匹配（原厂收到数据头带 moduleId/addressId）。
	/// </summary>
	internal int CurrentAddressId { get; set; } = -1;

	/// <summary>当前连接状态变化（true=连接，false=断开），供事件回传使用。</summary>
	internal event Action<bool> ConnectionChanged;

	/// <summary>打开/建立连接。失败直接抛出，由调用方转成明确错误码。</summary>
	internal abstract void Open();

	/// <summary>关闭连接。</summary>
	internal abstract void Close();

	/// <summary>发送一段字节，内部负责加锁与异常上抛。</summary>
	protected abstract void SendCore(byte[] data);

	internal void Send(byte[] data)
	{
		if (data == null || data.Length == 0)
		{
			return;
		}
		lock (Sync)
		{
			if (!IsOpen)
			{
				// 不在这里自动建连：原厂未连接时界面先拦「请连接通信设备！」，
				// 自动建连会把一次发送阻塞到 TCP 超时（实测 2s），且违背 ConnectState 开关语义。
				throw new InvalidOperationException("设备未连接，无法发送。");
			}
			SendCore(data);
		}
	}

	/// <summary>从接收队列取数据，返回实际取出字节数（0 表示当前无数据）。</summary>
	internal int Dequeue(IntPtr buffer, int maxBytes)
	{
		if (buffer == IntPtr.Zero || maxBytes <= 0)
		{
			return 0;
		}
		byte[] chunk = TakeReceived(maxBytes);
		if (chunk.Length == 0)
		{
			return 0;
		}
		global::System.Runtime.InteropServices.Marshal.Copy(chunk, 0, buffer, chunk.Length);
		return chunk.Length;
	}

	/// <summary>取走队列里的字节（最多 <paramref name="maxBytes"/> 个），队列为空返回长度 0 的数组。</summary>
	internal byte[] TakeReceived(int maxBytes)
	{
		if (maxBytes <= 0)
		{
			return Array.Empty<byte>();
		}
		lock (Sync)
		{
			if (_received.Count == 0)
			{
				return Array.Empty<byte>();
			}
			int count = Math.Min(maxBytes, _received.Count);
			byte[] chunk = new byte[count];
			for (int i = 0; i < count; i++)
			{
				chunk[i] = _received.Dequeue();
			}
			return chunk;
		}
	}

	/// <summary>当前队列里的字节数（协议问答按此判断是否还需继续等响应）。</summary>
	internal int ReceivedCount
	{
		get
		{
			lock (Sync)
			{
				return _received.Count;
			}
		}
	}

	/// <summary>窥视队首若干字节但不消费：协议响应可能分多段到达，先确认能完整解析再取走。</summary>
	internal byte[] PeekReceived(int maxBytes)
	{
		if (maxBytes <= 0)
		{
			return Array.Empty<byte>();
		}
		lock (Sync)
		{
			if (_received.Count == 0)
			{
				return Array.Empty<byte>();
			}
			int count = Math.Min(maxBytes, _received.Count);
			byte[] chunk = new byte[count];
			int index = 0;
			foreach (byte value in _received)
			{
				if (index >= count)
				{
					break;
				}
				chunk[index++] = value;
			}
			return chunk;
		}
	}

	/// <summary>
	/// 清空接收队列。按地址发请求前先丢弃残留：协议设备是「发请求-等响应」一问一答
	/// （证据 <c>CommunicationDevice.DataSynCmdExecute</c> → <c>GW_ReadData(moduleId, addressId, 2*num)</c>），
	/// 队列里的上一帧会让响应落到错误的帧边界。
	/// </summary>
	internal void ClearReceived()
	{
		lock (Sync)
		{
			_received.Clear();
		}
	}

	/// <summary>把收到的字节追加进队列。</summary>
	/// <summary>收到一段数据（供结果回调推送用；数据同时进接收队列供 ReadData 取）。</summary>
	internal event Action<byte[], int> DataReceived;

	internal void Enqueue(byte[] data, int length)
	{
		if (data == null || length <= 0)
		{
			return;
		}
		lock (Sync)
		{
			for (int i = 0; i < length; i++)
			{
				_received.Enqueue(data[i]);
			}
		}
		// 原件设备模块收到数据后既入数据队列（GW_PF_ReadData），也经结果回调推给界面
		// （证据：GatewaySdkManager.Instance_DeviceResultCallBack → DeviceReceiveDataEevnt → 界面接收列表）。
		DataReceived?.Invoke(data, length);
	}

	protected void SetOpen(bool value)
	{
		if (IsOpen == value)
		{
			return;
		}
		IsOpen = value;
		ConnectionChanged?.Invoke(value);
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("[网关传输] 关闭连接异常：" + ex.Message);
		}
	}
}

/// <summary>TCP 客户端：参数 <c>TargetIP</c> / <c>TargetPort</c>。</summary>
internal sealed class SevTcpClientTransport : SevGatewayTransport
{
	private readonly string _ip;

	private readonly int _port;

	private readonly int _timeoutMs;

	private TcpClient _client;

	public SevTcpClientTransport(string ip, int port, int timeoutMs)
	{
		_ip = ip;
		_port = port;
		_timeoutMs = timeoutMs;
	}

	internal override void Open()
	{
		Close();
		TcpClient client = new TcpClient();
		try
		{
			if (!client.ConnectAsync(_ip, _port).Wait(_timeoutMs))
			{
				throw new TimeoutException($"连接 {_ip}:{_port} 超时（{_timeoutMs}ms）");
			}
			client.NoDelay = true;
			_client = client;
			SetOpen(true);
			StartReadLoop(client);
			LogHelper.objLog.Info($"[网关传输] TCP 客户端已连接 {_ip}:{_port}");
		}
		catch (Exception)
		{
			client.Dispose();
			SetOpen(false);
			throw;
		}
	}

	private void StartReadLoop(TcpClient client)
	{
		Thread thread = new Thread(() => ReadLoop(client))
		{
			IsBackground = true,
			Name = "SevGateway-TcpClientRead"
		};
		thread.Start();
	}

	private void ReadLoop(TcpClient client)
	{
		byte[] buffer = new byte[4096];
		try
		{
			NetworkStream stream = client.GetStream();
			while (IsOpen)
			{
				int read = stream.Read(buffer, 0, buffer.Length);
				if (read <= 0)
				{
					break;
				}
				Enqueue(buffer, read);
			}
		}
		catch (Exception ex)
		{
			if (IsOpen)
			{
				LogHelper.objLog.Error("[网关传输] TCP 客户端读线程异常：" + ex.Message);
			}
		}
		SetOpen(false);
	}

	internal override void Close()
	{
		lock (Sync)
		{
			SetOpen(false);
			_client?.Dispose();
			_client = null;
		}
	}

	protected override void SendCore(byte[] data)
	{
		if (_client == null || !_client.Connected)
		{
			throw new InvalidOperationException($"TCP 客户端未连接 {_ip}:{_port}");
		}
		_client.GetStream().Write(data, 0, data.Length);
	}
}

/// <summary>TCP 服务端：参数 <c>HostIP</c> / <c>HostPort</c>，接受第一条接入连接。</summary>
internal sealed class SevTcpServerTransport : SevGatewayTransport
{
	private readonly string _ip;

	private readonly int _port;

	private TcpListener _listener;

	private TcpClient _client;

	public SevTcpServerTransport(string ip, int port)
	{
		_ip = ip;
		_port = port;
	}

	internal override void Open()
	{
		Close();
		IPAddress address = string.IsNullOrEmpty(_ip) || _ip == "0.0.0.0"
			? IPAddress.Any
			: IPAddress.Parse(_ip);
		TcpListener listener = new TcpListener(address, _port);
		listener.Start();
		_listener = listener;
		SetOpen(true);
		Thread thread = new Thread(AcceptLoop)
		{
			IsBackground = true,
			Name = "SevGateway-TcpServerAccept"
		};
		thread.Start();
		LogHelper.objLog.Info($"[网关传输] TCP 服务端已监听 {_ip}:{_port}");
	}

	private void AcceptLoop()
	{
		try
		{
			while (IsOpen)
			{
				TcpClient client = _listener.AcceptTcpClient();
				lock (Sync)
				{
					_client?.Dispose();
					_client = client;
				}
				client.NoDelay = true;
				LogHelper.objLog.Info("[网关传输] TCP 服务端已接入客户端 " + client.Client.RemoteEndPoint);
				Thread readThread = new Thread(() => ReadLoop(client))
				{
					IsBackground = true,
					Name = "SevGateway-TcpServerRead"
				};
				readThread.Start();
			}
		}
		catch (Exception ex)
		{
			if (IsOpen)
			{
				LogHelper.objLog.Error("[网关传输] TCP 服务端接受连接异常：" + ex.Message);
			}
		}
	}

	private void ReadLoop(TcpClient client)
	{
		byte[] buffer = new byte[4096];
		try
		{
			NetworkStream stream = client.GetStream();
			while (IsOpen)
			{
				int read = stream.Read(buffer, 0, buffer.Length);
				if (read <= 0)
				{
					break;
				}
				Enqueue(buffer, read);
			}
		}
		catch (Exception ex)
		{
			if (IsOpen)
			{
				LogHelper.objLog.Error("[网关传输] TCP 服务端读线程异常：" + ex.Message);
			}
		}
	}

	internal override void Close()
	{
		lock (Sync)
		{
			SetOpen(false);
			try
			{
				_listener?.Stop();
			}
			catch (Exception)
			{
				// Stop 在已释放时可能抛，属正常收尾。
			}
			_listener = null;
			_client?.Dispose();
			_client = null;
		}
	}

	protected override void SendCore(byte[] data)
	{
		TcpClient client = _client;
		if (client == null || !client.Connected)
		{
			throw new InvalidOperationException($"TCP 服务端 {_ip}:{_port} 尚无客户端连接");
		}
		client.GetStream().Write(data, 0, data.Length);
	}
}

/// <summary>UDP：参数 <c>HostIP</c>/<c>HostPort</c> 为本地绑定，<c>TargetIP</c>/<c>TargetPort</c> 为发送目标。</summary>
internal sealed class SevUdpTransport : SevGatewayTransport
{
	private readonly string _hostIp;

	private readonly int _hostPort;

	private readonly string _targetIp;

	private readonly int _targetPort;

	private UdpClient _client;

	private IPEndPoint _target;

	public SevUdpTransport(string hostIp, int hostPort, string targetIp, int targetPort)
	{
		_hostIp = hostIp;
		_hostPort = hostPort;
		_targetIp = targetIp;
		_targetPort = targetPort;
	}

	internal override void Open()
	{
		Close();
		IPEndPoint local = new IPEndPoint(
			string.IsNullOrEmpty(_hostIp) || _hostIp == "0.0.0.0" ? IPAddress.Any : IPAddress.Parse(_hostIp),
			_hostPort);
		_target = new IPEndPoint(IPAddress.Parse(_targetIp), _targetPort);
		UdpClient client = new UdpClient(local);
		// Windows 语义：发送过对端未监听的报文后会收到 ICMP 端口不可达，
		// 下一次 Receive 会抛 10054(ConnectionReset) 并让接收线程退出。
		// 关闭该行为（SIO_UDP_CONNRESET），否则先发后收的用法必定收不到数据。
		try
		{
			client.Client.IOControl(unchecked((int)0x9800000C), new byte[] { 0, 0, 0, 0 }, null);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("[网关传输] 关闭 UDP 连接重置失败：" + ex.Message);
		}
		_client = client;
		SetOpen(true);
		Thread thread = new Thread(() => ReceiveLoop(client))
		{
			IsBackground = true,
			Name = "SevGateway-UdpReceive"
		};
		thread.Start();
		LogHelper.objLog.Info($"[网关传输] UDP 已绑定 {local} → 目标 {_target}");
	}

	private void ReceiveLoop(UdpClient client)
	{
		IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);
		while (IsOpen)
		{
			try
			{
				byte[] data = client.Receive(ref remote);
				Enqueue(data, data.Length);
			}
			catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionReset)
			{
				// 上一条发送触发的 ICMP 提示，跳过继续收。
				continue;
			}
			catch (ObjectDisposedException)
			{
				break;
			}
			catch (Exception ex)
			{
				if (IsOpen)
				{
					LogHelper.objLog.Error("[网关传输] UDP 接收线程异常：" + ex.Message);
				}
				break;
			}
		}
	}

	internal override void Close()
	{
		lock (Sync)
		{
			SetOpen(false);
			_client?.Dispose();
			_client = null;
		}
	}

	protected override void SendCore(byte[] data)
	{
		if (_client == null)
		{
			throw new InvalidOperationException($"UDP 未绑定 {_hostIp}:{_hostPort}");
		}
		_client.Send(data, data.Length, _target);
	}
}

/// <summary>
/// 串口传输：替换原件 <c>MvSerial.dll</c>。
/// 参数名与取值口径来自原厂设备包
/// <c>GateWay/Module/SerialModule/SerialModuleAlgorithmTab.xml</c>：
/// <c>ComPort</c>（EnumEntryCOM）、<c>Baudrate</c>（枚举值即波特率）、<c>DataBits</c>（Value=5..8）、
/// <c>StopBits</c>（Value 0=1、1=1.5、2=2）、<c>Parity</c>（Value 0=NOPARITY、1=ODDPARITY、
/// 2=EVENPARITY、3=MARKPARITY、4=SPACEPARITY）、<c>ReadIntervalTimeout</c>（毫秒）。
/// </summary>
internal sealed class SevSerialTransport : SevGatewayTransport
{
	private readonly string _portName;

	private readonly int _baudRate;

	private readonly int _dataBits;

	private readonly int _stopBitsValue;

	private readonly int _parityValue;

	private readonly int _readTimeout;

	private SerialPort _port;

	internal SevSerialTransport(string portName, int baudRate, int dataBits, int stopBitsValue, int parityValue, int readTimeout)
	{
		_portName = portName;
		_baudRate = baudRate;
		_dataBits = dataBits;
		_stopBitsValue = stopBitsValue;
		_parityValue = parityValue;
		_readTimeout = readTimeout <= 0 ? 100 : readTimeout;
	}

	private static StopBits ToStopBits(int value)
	{
		return value switch
		{
			1 => StopBits.OnePointFive,
			2 => StopBits.Two,
			_ => StopBits.One
		};
	}

	private static Parity ToParity(int value)
	{
		return value switch
		{
			1 => Parity.Odd,
			2 => Parity.Even,
			3 => Parity.Mark,
			4 => Parity.Space,
			_ => Parity.None
		};
	}

	internal override void Open()
	{
		Close();
		SerialPort port = new SerialPort(_portName, _baudRate, ToParity(_parityValue), _dataBits, ToStopBits(_stopBitsValue))
		{
			ReadTimeout = _readTimeout,
			WriteTimeout = _readTimeout
		};
		port.Open();
		_port = port;
		SetOpen(true);
		Thread thread = new Thread(() => ReadLoop(port))
		{
			IsBackground = true,
			Name = "SevGateway-SerialRead"
		};
		thread.Start();
		LogHelper.objLog.Info($"[网关传输] 串口已打开 {_portName} {_baudRate},{_dataBits},{_stopBitsValue},{_parityValue}");
	}

	private void ReadLoop(SerialPort port)
	{
		byte[] buffer = new byte[4096];
		try
		{
			while (IsOpen)
			{
				int read;
				try
				{
					read = port.Read(buffer, 0, buffer.Length);
				}
				catch (TimeoutException)
				{
					continue;
				}
				if (read <= 0)
				{
					continue;
				}
				Enqueue(buffer, read);
			}
		}
		catch (Exception ex)
		{
			if (IsOpen)
			{
				LogHelper.objLog.Error("[网关传输] 串口读线程异常：" + ex.Message);
			}
		}
		SetOpen(false);
	}

	internal override void Close()
	{
		lock (Sync)
		{
			SetOpen(false);
			try
			{
				_port?.Close();
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error("[网关传输] 串口关闭异常：" + ex.Message);
			}
			_port?.Dispose();
			_port = null;
		}
	}

	protected override void SendCore(byte[] data)
	{
		if (_port == null || !_port.IsOpen)
		{
			throw new InvalidOperationException($"串口未打开 {_portName}");
		}
		_port.Write(data, 0, data.Length);
	}
}
