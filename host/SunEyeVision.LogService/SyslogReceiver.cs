using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace SunEyeVision.LogService;

/// <summary>
/// UDP 日志接收端。原厂日志服务导出类为 <c>CMvUdp</c>（NetLayerInit / Read / Write / GetCurrentPort），
/// 客户端是 log4net 的 <c>UdpAppender</c> / <c>RemoteSyslogAppender</c>（默认 syslog 端口 514）。
/// 这里按同一形态实现：UDP 收报 → 解析级别 → 按 <c>LogLevel</c> 过滤 → 落盘。
/// </summary>
internal sealed class SyslogReceiver : IDisposable
{
	private readonly int _port;

	private readonly int _minLevel;

	private readonly RotatingLogWriter _writer;

	private Socket _socket;

	private Thread _thread;

	private volatile bool _running;

	public SyslogReceiver(int port, int minLevel, RotatingLogWriter writer)
	{
		_port = port;
		_minLevel = minLevel;
		_writer = writer;
	}

	/// <summary>绑定端口并启动接收线程；端口被占用时抛异常（报错优先，不静默换端口）。</summary>
	public void Start()
	{
		_socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
		_socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, false);
		_socket.Bind(new IPEndPoint(IPAddress.Any, _port));
		_socket.ReceiveTimeout = 500;
		_running = true;
		_thread = new Thread(Loop)
		{
			IsBackground = true,
			Name = "SevLogUdpReceiver"
		};
		_thread.Start();
	}

	private void Loop()
	{
		byte[] buffer = new byte[64 * 1024];
		EndPoint remote = new IPEndPoint(IPAddress.Any, 0);
		while (_running)
		{
			int count;
			try
			{
				count = _socket.ReceiveFrom(buffer, ref remote);
			}
			catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut)
			{
				continue;
			}
			catch (ObjectDisposedException)
			{
				return;
			}
			if (count <= 0)
			{
				continue;
			}
			string text = Encoding.UTF8.GetString(buffer, 0, count).TrimEnd('\r', '\n', '\0');
			if (text.Length == 0)
			{
				continue;
			}
			if (ParseLevel(text) < _minLevel)
			{
				continue;
			}
			_writer.Write(text);
		}
	}

	/// <summary>
	/// 解析日志级别：优先 syslog 的 <c>&lt;PRI&gt;</c> 前缀（severity = PRI &amp; 7），
	/// 否则按文本里的级别词判定，都没有时按 info 处理。
	/// </summary>
	internal static int ParseLevel(string text)
	{
		if (text.Length > 2 && text[0] == '<')
		{
			int close = text.IndexOf('>');
			// net48 无 Span/AsSpan：改用 Substring + string.TryParse
			if (close > 0 && int.TryParse(text.Substring(1, close - 1), NumberStyles.Integer,
				CultureInfo.InvariantCulture, out int pri))
			{
				return (pri & 7) switch
				{
					<= 3 => 4,
					4 => 3,
					7 => 1,
					_ => 2
				};
			}
		}
		if (text.IndexOf("ERROR", StringComparison.OrdinalIgnoreCase) >= 0
			|| text.IndexOf("FATAL", StringComparison.OrdinalIgnoreCase) >= 0
			|| text.IndexOf("错误", StringComparison.Ordinal) >= 0)
		{
			return 4;
		}
		if (text.IndexOf("WARN", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return 3;
		}
		if (text.IndexOf("DEBUG", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return 1;
		}
		if (text.IndexOf("TRACE", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return 0;
		}
		return 2;
	}

	public void Dispose()
	{
		_running = false;
		try
		{
			_thread?.Join(1000);
		}
		catch (ThreadStateException)
		{
		}
		_socket?.Close();
		_socket?.Dispose();
		_socket = null;
	}
}
