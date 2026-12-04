using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using SunEyeVision.PlatformProtocol;

namespace SunEyeVision.PlatformClient;

/// <summary>
/// 平台服务客户端。与 <see cref="PlatformResponse"/> 的约定：
/// 应答与推送是两条独立帧，客户端必须按 <c>response</c> 名分派；
/// 请求按 <c>requestId</c> 与应答配对，不假定严格的先来后到。
/// </summary>
public sealed class PlatformClient : IDisposable
{
	private readonly TcpClient _client;

	private readonly NetworkStream _stream;

	private readonly object _writeLock = new object();

	private readonly Dictionary<long, PlatformResponse> _responses = new Dictionary<long, PlatformResponse>();

	private readonly object _responseLock = new object();

	private readonly Thread _reader;

	private volatile bool _running = true;

	/// <summary>读线程已结束（对端关闭或断链）。置位后 <see cref="Send"/> 立刻失败，不再空等到超时。</summary>
	private volatile bool _closed;

	private long _requestId;

	/// <summary>服务端主动推送（模块结果等）；回调在读取线程上执行，调用方自行切线程。</summary>
	public event Action<PlatformResponse> Pushed;

	public PlatformClient(string host, int port)
	{
		_client = new TcpClient(host, port);
		// 协议是一问一答的小报文：Nagle 会等对端 ACK 再发下一段，叠加 Delayed ACK 后
		// 每条命令固定多出 200~400ms。加载方案要发上百条命令，累计就是“卡在方案加载中”。
		_client.NoDelay = true;
		_stream = _client.GetStream();
		_reader = new Thread(ReadLoop) { IsBackground = true, Name = "SevPlatformClientReader" };
		_reader.Start();
	}

	/// <summary>发一条请求并等应答；超时抛 TimeoutException（不返回假成功）。</summary>
	public PlatformResponse Send(string commandName, object body, int timeoutMs = 15000)
	{
		int commandId = PlatformCommand.GetId(commandName);
		if (commandId == 0)
		{
			throw new ArgumentException("未登记的命令名：" + commandName, nameof(commandName));
		}
		long requestId = Interlocked.Increment(ref _requestId);
		PlatformRequest request = new PlatformRequest
		{
			Request = commandName,
			CommandId = commandId,
			RequestId = requestId,
			Body = body == null ? (JsonElement?)null : JsonSerializer.SerializeToElement(body)
		};
		lock (_writeLock)
		{
			PlatformFraming.WriteFrame(_stream, request);
		}
		int waited = 0;
		while (waited < timeoutMs)
		{
			lock (_responseLock)
			{
				if (_responses.TryGetValue(requestId, out PlatformResponse response))
				{
					_responses.Remove(requestId);
					return response;
				}
			}
			if (_closed)
			{
				throw new IOException("平台服务连接已关闭，应答未到达：" + commandName + "（requestId=" + requestId + "）");
			}
			Thread.Sleep(5);
			waited += 5;
		}
		throw new TimeoutException("等待应答超时：" + commandName + "（requestId=" + requestId + "）");
	}

	private void ReadLoop()
	{
		while (_running)
		{
			byte[] payload;
			try
			{
				payload = PlatformFraming.ReadFrame(_stream);
			}
			catch (IOException)
			{
				_closed = true;
				return;
			}
			catch (ObjectDisposedException)
			{
				_closed = true;
				return;
			}
			if (payload == null)
			{
				_closed = true;
				return;
			}
			PlatformResponse message;
			try
			{
				message = PlatformFraming.ReadMessage<PlatformResponse>(payload);
			}
			catch (JsonException)
			{
				continue;
			}
			// 推送：没有对应请求，按 response 名分派给订阅者。
			if (message.RequestId == 0L)
			{
				Pushed?.Invoke(message);
				continue;
			}
			lock (_responseLock)
			{
				_responses[message.RequestId] = message;
			}
		}
	}

	public void Dispose()
	{
		_running = false;
		try
		{
			_stream?.Close();
		}
		catch (IOException)
		{
		}
		_client?.Close();
		_reader?.Join(500);
	}
}
