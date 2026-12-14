using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SunEyeVision.Utility.TaskbarSingleInstance;

/// <summary>
/// Named Pipe 投递策略：首实例监听命名管道，后续实例连接写入命令行参数后退出。
/// 原件默认的 Remoting 策略依赖 .NET Remoting（.NET Core 起已移除），本策略为其托管替代；
/// 单实例互斥仍由 <see cref="SingleInstanceManager"/> 的 Mutex 承担，本类只负责参数投递通道。
/// 参数编码：'\n' 连接（.sol 方案路径不含换行）；remoteIsAdmin 恒 false（同用户会话内转发）。
/// </summary>
public sealed class PipeArgumentsDeliveryStrategy : ArgumentsDeliveryStrategy
{
	private const string PipePrefix = "SunEyeVision.SingleInstance.";
	private CancellationTokenSource _cts;
	private volatile NamedPipeServerStream _server;

	private static string GetPipeName(string applicationId)
	{
		return PipePrefix + Math.Abs(applicationId.GetHashCode()).ToString("X8");
	}

	protected override void OnInitializeFirstInstance(string applicationId)
	{
		_cts = new CancellationTokenSource();
		_ = Task.Run(() => ListenLoop(applicationId, _cts.Token));
	}

	private async Task ListenLoop(string applicationId, CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			NamedPipeServerStream server = new NamedPipeServerStream(
				GetPipeName(applicationId),
				PipeDirection.In,
				maxNumberOfServerInstances: 1,
				PipeTransmissionMode.Byte,
				PipeOptions.Asynchronous);
			_server = server;
			try
			{
				await server.WaitForConnectionAsync(token).ConfigureAwait(false);
				string text;
				using (StreamReader reader = new StreamReader(server, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024, leaveOpen: true))
				{
					text = await reader.ReadToEndAsync().ConfigureAwait(false);
				}
				if (text.Length == 0)
				{
					continue;
				}
				NotifyArgumentsReceived(text.Split('\n'), remoteIsAdmin: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (IOException)
			{
				// 客户端连接后异常断开：继续下一轮监听。
			}
			catch (ObjectDisposedException)
			{
				break;
			}
			finally
			{
				try
				{
					server.Dispose();
				}
				catch
				{
				}
			}
		}
	}

	protected override void OnDeliverArgumentsToFirstInstance(string applicationId, string[] args)
	{
		using NamedPipeClientStream client = new NamedPipeClientStream(
			serverName: ".",
			pipeName: GetPipeName(applicationId),
			PipeDirection.Out);
		// 首实例必然在运行（互斥由 SingleInstanceManager 的 Mutex 保证），超时视为异常状态直接失败暴露。
		client.Connect(timeout: 3000);
		using StreamWriter writer = new StreamWriter(client, Encoding.UTF8, bufferSize: 1024, leaveOpen: false);
		writer.Write(string.Join("\n", args ?? Array.Empty<string>()));
		writer.Flush();
	}

	protected override void OnCleanup()
	{
		_cts?.Cancel();
		try
		{
			_server?.Dispose();
		}
		catch
		{
		}
	}
}

/// <summary>命名管道投递策略工厂（<see cref="SingleInstanceManagerSetup.Factory"/> 指定项）。</summary>
public sealed class PipeDeliveryStrategyFactory : DeliveryStrategyFactory
{
	protected internal override ArgumentsDeliveryStrategy CreateStrategy()
	{
		return new PipeArgumentsDeliveryStrategy();
	}
}
