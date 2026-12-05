using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 进程内服务端监听，对应原厂 <c>nHandleType == 1</c> 的形态。
///
/// 原厂证据（<c>.testdata/rea/imvs6000-pseudocode/04951_1806225d0</c> 模式 1 分支）：
/// <c>GetTcpFreePort</c> 取空闲端口 → <c>SM_Init</c> → 句柄 <c>+0x90 = 1</c>；
/// <c>CServerManager::InitServerLib</c>（<c>05778_180661f10</c>）注册
/// 消息 / 模块数据 / 运行结果 三个回调后按模式调 <c>SM_SP_ServerInit(1)</c>。
///
/// 本类只负责「监听 + 会话 + 帧收发」，命令如何落到引擎由
/// <see cref="SevPlatformCommandHandler"/> 提供（C5 逐项接 228 个入口）。
/// </summary>
internal sealed class SevPlatformServer : IDisposable
{
	private readonly TcpListener listener;

	private readonly CancellationTokenSource shutdown = new CancellationTokenSource();

	private readonly ConcurrentDictionary<int, Task> sessions = new ConcurrentDictionary<int, Task>();

	private readonly SevPlatformCommandHandler handler;

	private int sessionSeed;

	private bool disposed;

	private SevPlatformServer(TcpListener listener, SevPlatformCommandHandler handler)
	{
		this.listener = listener;
		this.handler = handler;
	}

	/// <summary>实际监听端口（原厂 <c>GetTcpFreePort</c> 的返回值语义）。</summary>
	internal int Port => ((IPEndPoint)listener.LocalEndpoint).Port;

	/// <summary>
	/// 启动监听。<paramref name="port"/> 为 0 时由系统分配空闲端口
	/// （与原厂 <c>GetTcpFreePort</c> 目的相同，但不先取后绑，避免端口竞态）。
	/// </summary>
	internal static SevPlatformServer Start(SevPlatformCommandHandler handler, int port = 0)
	{
		if (handler == null)
		{
			throw new ArgumentNullException(nameof(handler));
		}
		TcpListener listener = new TcpListener(IPAddress.Loopback, port);
		listener.Start();
		SevPlatformServer server = new SevPlatformServer(listener, handler);
		server.AcceptLoop();
		return server;
	}

	/// <summary>当前连接数（诊断用）。</summary>
	internal int SessionCount => sessions.Count;

	private void AcceptLoop()
	{
		_ = Task.Run(async () =>
		{
			while (!shutdown.IsCancellationRequested)
			{
				TcpClient client;
				try
				{
					client = await listener.AcceptTcpClientAsync(shutdown.Token).ConfigureAwait(false);
				}
				catch (OperationCanceledException)
				{
					return;
				}
				catch (ObjectDisposedException)
				{
					return;
				}
				catch (SocketException)
				{
					if (shutdown.IsCancellationRequested)
					{
						return;
					}
					throw;
				}
				int id = Interlocked.Increment(ref sessionSeed);
				sessions[id] = ServeAsync(id, client);
			}
		});
	}

	private async Task ServeAsync(int id, TcpClient client)
	{
		try
		{
			using (client)
			{
				client.NoDelay = true;
				NetworkStream stream = client.GetStream();
				while (!shutdown.IsCancellationRequested)
				{
					string request = await SevPlatformFrameCodec.ReadAsync(stream, shutdown.Token).ConfigureAwait(false);
					if (request == null)
					{
						return;
					}
					if (!SevPlatformFrameCodec.TryParse(request, out uint command, out string payload))
					{
						// 原厂对无法解析的报文返回 0xE0000109（ParsePubBuf 协议错），
						// 应答文本按原厂 "Err*%d" 形态。
						await WriteAsync(stream, SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109))).ConfigureAwait(false);
						continue;
					}
					string response = handler(command, payload);
					await WriteAsync(stream, SevPlatformFrameCodec.Compose(command, response)).ConfigureAwait(false);
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			sessions.TryRemove(id, out _);
		}
	}

	private async Task WriteAsync(NetworkStream stream, string text)
	{
		byte[] frame = SevPlatformFrameCodec.Encode(text);
		await stream.WriteAsync(frame, shutdown.Token).ConfigureAwait(false);
	}

	/// <summary>要求所有会话在当前请求处理完后退出。</summary>
	internal void Stop()
	{
		if (!shutdown.IsCancellationRequested)
		{
			shutdown.Cancel();
		}
		listener.Stop();
	}

	public void Dispose()
	{
		if (disposed)
		{
			return;
		}
		disposed = true;
		Stop();
		foreach (KeyValuePair<int, Task> session in sessions)
		{
			try
			{
				session.Value.Wait(TimeSpan.FromSeconds(1));
			}
			catch (AggregateException)
			{
			}
		}
		shutdown.Dispose();
	}
}

/// <summary>
/// 服务端命令处理：入参为原厂宏号与载荷文本，返回应答载荷文本（为 null 表示只回宏号）。
/// </summary>
internal delegate string SevPlatformCommandHandler(uint command, string payload);
