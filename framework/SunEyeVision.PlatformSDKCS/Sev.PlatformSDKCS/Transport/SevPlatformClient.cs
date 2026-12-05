using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.Log;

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
/// 原厂把服务端事件放在独立 PUB/SUB socket 上（<c>scommunication</c> 的 HkrmqPub/Sub 两套类，
/// <c>CServerManager::InitServerLib</c> 注册消息 / 模块数据 / 运行结果三个回调，
/// <c>05778_180661f10</c>），订阅回调签名是 <c>(buf, len, userData)</c>（<c>06034_1806bd6c0</c>
/// <c>ServerMsgCallbackFuncSub</c>）。本产品用长度前缀替代 nanomsg，一条连接即可承载两类帧，
/// 因此按宏号区间分流：请求命令码 1000–1999，推送宏 2000 起（<c>ParsePubBuf</c> 的
/// <c>0x7d0</c>–<c>0x805</c> 与 5000 全部 ≥ 2000）。应答仍然与请求一一对应。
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

	/// <summary>
	/// 查询流程工作状态（原厂 1054，<c>CServerManager::SM_GetProcessWorkStatus</c>，
	/// 报文 <c>"%d-%d"</c> = (1054, 流程 ID)，应答 <c>"OK-&lt;状态&gt;"</c>，
	/// <c>05925_180696cc0:73</c> / 应答解析 <c>:112-119</c>）。
	/// </summary>
	internal const uint CommandGetProcessWorkStatus = 1054u;

	/// <summary>
	/// 查询模块状态（原厂 1039，<c>CServerManager::SM_GetModuleState</c>，报文 <c>"%d-%u"</c> =
	/// (1039, 模块 ID)，应答第 1 段 <c>"OK"</c>、第 2 段 <c>nEnableFlag</c>、第 3 段 <c>nCallBackFlag</c>，
	/// <c>05859_1806780b0:100</c> / 应答解析 <c>:130-145</c>）。
	/// </summary>
	internal const uint CommandGetModuleState = 1039u;

	/// <summary>
	/// 关闭方案（原厂 1084，<c>CServerManager::SM_CloseSolution</c>，报文 <c>"%d-%u"</c> =
	/// (1084, 客户端类型)，<c>05815_1806698f0:34-35</c>；入口 <c>IMVS_CloseSolution</c>
	/// 只有一个句柄参数，无其它字段）。
	/// </summary>
	internal const uint CommandCloseSolution = 1084u;

	/// <summary>
	/// 新增一个模块（原厂 1020，<c>CServerManager::SM_AddOneModule</c>，
	/// 报文 <c>"%d-%u\t%u\t%s\t%s\t%u"</c> = 命令码、父节点类型、父节点 ID、模块 DLL 名、显示名、等待毫秒；
	/// 实参落点见 <c>05792_180663ab0:83</c> 的调用点 <c>0x180663bf7</c>。
	/// 应答按 <c>\t</c> 拆分，首段 <c>OK</c>，其后依次回填 <c>nNodeID</c>、<c>nModuleType</c>、
	/// <c>strModuleName</c>、<c>strDisplayName</c>（解析侧 <c>05792_180663ab0:100-180</c>）。
	/// </summary>
	internal const uint CommandAddOneModule = 1020u;

	/// <summary>
	/// 删除一个流程（原厂 1026，<c>CServerManager::SM_DeleteOneProcess</c>，报文 <c>"%d-%u-%d"</c> =
	/// 命令码、流程 ID、发起方客户端类型；实参落点见 <c>05831_180671500:28</c> 前的
	/// <c>r9d=0x402</c>、<c>[rsp+0x20]=EBX</c>(流程 ID)、<c>[rsp+0x28]=[rdi+0x1ac]</c>(客户端类型)）。
	/// 服务端删完记录后按该客户端类型广播 2017，客户端据 <c>nClientType != 0</c> 摘除对象。
	/// </summary>
	internal const uint CommandDeleteOneProcess = 1026u;

	/// <summary>
	/// 推送宏的下界。原厂请求命令码是 <c>0x3e9</c>–<c>0x48f</c>（1001–1167），
	/// 推送宏是 <c>0x7d0</c>（2000）起，两者区间不重叠，可据此在同一连接上分流。
	/// </summary>
	internal const uint PushMacroThreshold = 2000u;

	private readonly TcpClient client;

	private readonly NetworkStream stream;

	private readonly object requestGate = new object();

	private readonly CancellationTokenSource shutdown = new CancellationTokenSource();

	/// <summary>当前等待应答的请求。请求按 <see cref="requestGate"/> 串行，因此最多一个。</summary>
	private TaskCompletionSource<string> pendingRequest;

	private bool disposed;

	/// <summary>注册时使用的客户端地址；注销与重复注册清理都按它定位（原厂以地址为会话键）。</summary>
	internal string RegisteredAddress { get; private set; } = string.Empty;

	/// <summary>
	/// 服务端推送事件：宏号 + 载荷（已去宏号段）。
	/// 对应原厂 <c>ServerMsgCallbackFuncSub(buf, len, userData)</c>；
	/// 在独立读线程上触发，订阅方不要在此阻塞。
	/// </summary>
	internal event Action<uint, string> PlatformOutput;

	private SevPlatformClient(TcpClient client)
	{
		this.client = client;
		stream = client.GetStream();
		_ = Task.Run(ReadLoopAsync);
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
			TaskCompletionSource<string> pending = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
			Volatile.Write(ref pendingRequest, pending);
			try
			{
				string request = SevPlatformFrameCodec.Compose(command, payload);
				byte[] frame = SevPlatformFrameCodec.Encode(request);
				stream.Write(frame, 0, frame.Length);
				stream.Flush();
			}
			catch
			{
				// 写失败：撤掉刚登记的等待项，避免下一个应答错配到它身上。
				Interlocked.CompareExchange(ref pendingRequest, null, pending);
				throw;
			}
			try
			{
				return pending.Task.GetAwaiter().GetResult();
			}
			catch
			{
				Interlocked.CompareExchange(ref pendingRequest, null, pending);
				throw;
			}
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
			ClientType = clientType;
			return true;
		}
		return false;
	}

	/// <summary>注册时上报的客户端类型，后续命令（如 1084 关闭方案）要带同一个值。</summary>
	internal int ClientType { get; private set; }

	/// <summary>关闭方案（原厂 1084，报文 <c>"%d-%u"</c> = (1084, 客户端类型)）。</summary>
	internal bool CloseSolution(out int errorCode)
	{
		errorCode = 0;
		string body = Request(CommandCloseSolution, ClientType.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 新增模块（原厂 1020）：载荷 <c>父节点类型\t父节点ID\t模块DLL名\t显示名\t等待毫秒</c>；
	/// 应答 <c>OK\t节点ID\t模块类型\t模块名\t显示名</c>，按原厂解析逐段回填 <c>IMVS_MODULE_INFO</c>。
	/// </summary>
	internal bool AddOneModule(ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO input,
		out uint nodeId, out uint moduleType, out string moduleName, out string displayName, out int errorCode)
	{
		nodeId = 0u;
		moduleType = 0u;
		moduleName = string.Empty;
		displayName = string.Empty;
		errorCode = 0;
		string payload = string.Join(
			"\t",
			input.nParentNodeType.ToString(CultureInfo.InvariantCulture),
			input.nParentNodeID.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(input.strModuleDllName),
			SunEyeVision.Util.StringUtil.UTF8GetString(input.strDisplayName),
			input.nWaitTime.ToString(CultureInfo.InvariantCulture));
		string body = Request(CommandAddOneModule, payload);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		string[] fields = SevPlatformFrameCodec.SplitFields(body, '\t');
		if (fields.Length < 5 || !fields[0].StartsWith("OK", StringComparison.Ordinal))
		{
			errorCode = unchecked((int)0xE0000109);
			return false;
		}
		if (!uint.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out nodeId)
			|| !uint.TryParse(fields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out moduleType))
		{
			errorCode = unchecked((int)0xE0000109);
			return false;
		}
		moduleName = fields[3];
		displayName = fields[4];
		return true;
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

	/// <summary>删除流程（原厂 1026）：载荷 <c>流程ID-客户端类型</c>，服务端删完广播 2017。</summary>
	internal bool DeleteOneProcess(uint processId, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandDeleteOneProcess,
			string.Concat(
				processId.ToString(CultureInfo.InvariantCulture),
				"-",
				ClientType.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 独立读循环：应答交给等待项，推送交给订阅者。
	/// 连接断开时把未完成的请求置为失败，而不是让调用方无限等待。
	/// </summary>
	private async Task ReadLoopAsync()
	{
		try
		{
			while (!shutdown.IsCancellationRequested)
			{
				string frame = await SevPlatformFrameCodec.ReadAsync(stream, shutdown.Token).ConfigureAwait(false);
				if (frame == null)
				{
					break;
				}
				if (!SevPlatformFrameCodec.TryParse(frame, out uint macro, out string body))
				{
					LogHelper.Error($"平台报文无法解析，已丢弃：{frame}");
					continue;
				}
				if (macro >= PushMacroThreshold)
				{
					RaisePlatformOutput(macro, body);
					continue;
				}
				TaskCompletionSource<string> pending = Interlocked.Exchange(ref pendingRequest, null);
				pending?.TrySetResult(body);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (IOException ex)
		{
			if (!shutdown.IsCancellationRequested)
			{
				LogHelper.Error($"平台连接读失败：{ex.Message}");
			}
		}
		finally
		{
			TaskCompletionSource<string> pending = Interlocked.Exchange(ref pendingRequest, null);
			pending?.TrySetException(new IOException("服务端在应答前关闭了连接。"));
		}
	}

	private void RaisePlatformOutput(uint macro, string body)
	{
		Action<uint, string> handlers = PlatformOutput;
		if (handlers == null)
		{
			return;
		}
		try
		{
			handlers(macro, body);
		}
		catch (Exception ex)
		{
			// 订阅方异常不能拖垮读循环，否则后续推送与应答全部停摆。
			LogHelper.Error($"平台推送处理抛出异常（宏 {macro}）：{ex.Message}");
		}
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
