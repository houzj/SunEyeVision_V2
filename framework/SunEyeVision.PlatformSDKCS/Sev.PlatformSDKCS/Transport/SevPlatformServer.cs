using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.Log;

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

	private readonly ConcurrentDictionary<int, SevPlatformSession> sessions = new ConcurrentDictionary<int, SevPlatformSession>();

	private readonly SevPlatformCommandHandler handler;

	private int sessionSeed;

	private bool disposed;

	private SevPlatformServer(TcpListener listener, SevPlatformCommandHandler handler)
	{
		this.listener = listener;
		this.handler = handler;
	}

	/// <summary>
	/// 一条已连接的会话。应答与推送都写同一条连接，因此写入必须串行，
	/// 否则两条帧的字节会交错（原厂由消息库保证单帧原子，这里用写锁给出同一保证）。
	/// </summary>
	private sealed class SevPlatformSession
	{
		internal SevPlatformSession(NetworkStream stream)
		{
			Stream = stream;
		}

		internal NetworkStream Stream { get; }

		internal SemaphoreSlim WriteGate { get; } = new SemaphoreSlim(1, 1);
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
				SevPlatformSession session = new SevPlatformSession(client.GetStream())
				{
					// NetworkStream 在 TcpClient 释放时一并失效，这里只持有流。
				};
				sessions[id] = session;
				_ = ServeAsync(id, client, session);
			}
		});
	}

	private async Task ServeAsync(int id, TcpClient client, SevPlatformSession session)
	{
		try
		{
			using (client)
			{
				client.NoDelay = true;
				NetworkStream stream = session.Stream;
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
						await WriteAsync(session, SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109))).ConfigureAwait(false);
						continue;
					}
					string response;
					try
					{
						response = handler(command, payload);
					}
					catch (Exception ex)
					{
						// 命令处理异常不能拖垮会话（原会话异常会让应答永远不返回、客户端只见连接关闭）。
						LogHelper.Error($"[平台服务端] 命令 {command} 处理异常：{ex}");
						response = SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
					}
					await WriteAsync(session, SevPlatformFrameCodec.Compose(command, response)).ConfigureAwait(false);
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (ObjectDisposedException)
		{
		}
		finally
		{
			sessions.TryRemove(id, out _);
		}
	}

	private async Task WriteAsync(SevPlatformSession session, string text)
	{
		byte[] frame = SevPlatformFrameCodec.Encode(text);
		await session.WriteGate.WaitAsync(shutdown.Token).ConfigureAwait(false);
		try
		{
			await session.Stream.WriteAsync(frame, 0, frame.Length, shutdown.Token).ConfigureAwait(false);
		}
		finally
		{
			session.WriteGate.Release();
		}
	}

	/// <summary>
	/// 向所有已连接会话推送一条服务端事件。原厂是 PUB socket 广播
	/// （<c>SM_SP_ServerSetMsgCallback</c> / 模块数据 / 运行结果三个回调，
	/// <c>05778_180661f10</c>），报文体同样是 <c>"&lt;宏号&gt;-&lt;字段&gt;..."</c>。
	///
	/// 单条推送写失败只丢弃该会话（对端已断或正在断开），不影响其他会话与应答通道。
	/// </summary>
	internal void Broadcast(uint macro, params object[] fields)
	{
		string payload = fields == null || fields.Length == 0
			? null
			: string.Join("-", Array.ConvertAll(fields, field => Convert.ToString(field, System.Globalization.CultureInfo.InvariantCulture)));
		string text = SevPlatformFrameCodec.Compose(macro, payload);
		foreach (KeyValuePair<int, SevPlatformSession> pair in sessions)
		{
			SevPlatformSession session = pair.Value;
			_ = WritePushAsync(session, text);
		}
	}

	private async Task WritePushAsync(SevPlatformSession session, string text)
	{
		try
		{
			await WriteAsync(session, text).ConfigureAwait(false);
		}
		catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is OperationCanceledException || ex is SocketException)
		{
			LogHelper.Error($"平台推送写会话失败，丢弃该会话：{ex.Message}");
		}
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
		// 会话任务在 shutdown.Cancel 后自行退出并移除自己；这里只等正在写的帧落盘。
		foreach (KeyValuePair<int, SevPlatformSession> pair in sessions)
		{
			if (pair.Value.WriteGate.Wait(TimeSpan.FromSeconds(1)))
			{
				pair.Value.WriteGate.Release();
			}
		}
		shutdown.Dispose();
	}
}

/// <summary>
/// 服务端命令处理：入参为原厂宏号与载荷文本，返回应答载荷文本（为 null 表示只回宏号）。
/// </summary>
internal delegate string SevPlatformCommandHandler(uint command, string payload);
