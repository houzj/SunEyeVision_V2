using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 客户端侧到服务端的连接，对应原厂 <c>nHandleType == 2</c>。
///
/// 原厂证据（<c>.testdata/rea/imvs6000-pseudocode/04899_1806165e0</c> 的
/// <c>param_3 == 2</c> 分支）：从全局服务信息取服务端端口后 <c>SM_Init</c>；
/// 客户端到服务端的请求是文本 <c>"&lt;命令码&gt;-&lt;字段&gt;..."</c>
/// （<c>PlatformManager/02119_180602df0</c> 的 <c>FUN_18058ce70(param_2, param_3, "-")</c> + <c>atoi</c>），
/// 错误应答是 <c>"Err*&lt;码&gt;"</c>、成功应答以 <c>"OK"</c> 起头
/// （<c>02140_18061bb30</c> 的 <c>"Err*%d"</c> 与 <c>"OK"</c> 常量）。
///
/// 请求-应答同步：原厂 SDK 入口是同步语义，这里按同一顺序「发一帧、读一帧」。
/// </summary>
internal sealed class SevPlatformClient : IDisposable
{
	/// <summary>客户端注册命令（原厂 1001，<c>ControlRegisterCommandDealer</c>）。</summary>
	internal const uint CommandRegister = 1001u;

	/// <summary>客户端注销命令（原厂 1002，<c>FUN_18061ca10</c> → 删心跳地址 <c>FUN_18061d830</c>）。</summary>
	internal const uint CommandUnregister = 1002u;

	/// <summary>
	/// 执行一次（原厂 1003，客户端 <c>058</c> 侧 <c>CServerManager::SM_ExecuteOnce</c>）。
	/// 原厂 <c>IMVS_ExecuteOnce(handle, p)</c> 的 <c>p</c> 由托管层恒传 0，
	/// 因此实际报文只有 <c>"1003"</c>，语义是执行方案内全部流程。
	/// </summary>
	internal const uint CommandExecuteOnce = 1003u;

	private readonly TcpClient client;

	private readonly NetworkStream stream;

	private readonly object requestGate = new object();

	private readonly CancellationTokenSource shutdown = new CancellationTokenSource();

	private bool disposed;

	/// <summary>注册时使用的客户端地址；注销与重复注册清理都按它定位（原厂以地址为会话键）。</summary>
	internal string RegisteredAddress { get; private set; } = string.Empty;

	private SevPlatformClient(TcpClient client)
	{
		this.client = client;
		stream = client.GetStream();
	}

	internal static SevPlatformClient Connect(string host, int port, int timeoutMilliseconds)
	{
		if (string.IsNullOrEmpty(host) || port <= 0 || port > 65535)
		{
			throw new ArgumentException($"服务端地址 {host}:{port} 非法。");
		}
		TcpClient client = new TcpClient
		{
			NoDelay = true
		};
		try
		{
			if (!client.ConnectAsync(host, port).Wait(timeoutMilliseconds))
			{
				throw new TimeoutException($"连接服务端 {host}:{port} 超时（{timeoutMilliseconds} ms）。");
			}
			return new SevPlatformClient(client);
		}
		catch
		{
			client.Dispose();
			throw;
		}
	}

	/// <summary>
	/// 发一条请求并同步等待应答。返回应答载荷原文（已去命令码段）；
	/// 错误应答原样返回 <c>Err*&lt;码&gt;</c>，由调用方判定。
	/// </summary>
	internal string Request(uint command, string payload)
	{
		lock (requestGate)
		{
			if (disposed)
			{
				throw new ObjectDisposedException(nameof(SevPlatformClient));
			}
			string request = SevPlatformFrameCodec.Compose(command, payload);
			byte[] frame = SevPlatformFrameCodec.Encode(request);
			stream.Write(frame, 0, frame.Length);
			stream.Flush();
			string response = SevPlatformFrameCodec.ReadAsync(stream, shutdown.Token).GetAwaiter().GetResult();
			if (response == null)
			{
				throw new IOException("服务端在应答前关闭了连接。");
			}
			if (!SevPlatformFrameCodec.TryParse(response, out uint _, out string body))
			{
				throw new InvalidDataException($"应答报文无法解析：{response}");
			}
			return body;
		}
	}

	/// <summary>按原厂 1001 注册：载荷为 <c>地址-类型</c>（<c>21</c> 详见取证文档字段表）。</summary>
	internal bool Register(string clientAddress, int clientType, out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandRegister, $"{clientAddress}-{clientType}");
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body != null && body.StartsWith("OK", StringComparison.Ordinal))
		{
			RegisteredAddress = clientAddress;
			return true;
		}
		return false;
	}

	/// <summary>按原厂 1002 注销：载荷首项为客户端地址（原厂删心跳地址）。</summary>
	internal bool Unregister(string clientAddress, out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandUnregister, clientAddress);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	public void Dispose()
	{
		if (disposed)
		{
			return;
		}
		disposed = true;
		try
		{
			shutdown.Cancel();
		}
		catch (ObjectDisposedException)
		{
		}
		stream.Dispose();
		client.Dispose();
		shutdown.Dispose();
	}
}
