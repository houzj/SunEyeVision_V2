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
	/// 设置模块显示名（原厂 1018，<c>CServerManager::SM_SetModuDisplayName</c>，
	/// 报文 <c>"%d-%u-%s"</c> = 命令码、模块 ID、显示名；<c>05833_180671900:28</c>。
	/// 入口校验模块 ID &lt; <c>0x80000000</c> 且名字非空。
	/// </summary>
	internal const uint CommandSetModuleDisplayName = 1018u;

	/// <summary>
	/// 设置流程名（原厂 1027，<c>CServerManager::SM_SetProcName</c>，
	/// 报文 <c>"%d-%u-%s"</c> = 命令码、流程 ID、名称；<c>05832_180671690:59</c>。
	/// 入口校验流程 ID ≥ 1、名称非空、UTF-8 字符数 ≤ 16 且字节数 &lt; 64。
	/// </summary>
	internal const uint CommandSetProcessName = 1027u;

	/// <summary>
	/// 模块参数读写（原厂 1016，<c>CServerManager::SM_SetParamValue</c> 与
	/// <c>SM_GetParamValue</c> 共用命令码）。写报文 <c>"%d-%u-Set*%s*%s"</c>、
	/// 读报文 <c>"%d-%u-Get*%s*%u"</c>；首参 <c>0x3f8</c> 即 1016
	/// （<c>05809_180667770:58</c>、<c>05810_1806679c0:134</c>），
	/// 服务端分派 <c>PlatformManager/02119_180602df0:3723 case 0x3f8</c>。
	/// </summary>
	internal const uint CommandSetParamValue = 1016u;

	/// <summary>
	/// 设置模块数量上限（原厂 1010，<c>CServerManager::SM_SetMaxModuleNum</c>，
	/// 报文 <c>"%d-%u"</c> = 命令码、上限；<c>05850_180677020:18</c>）。
	/// </summary>
	internal const uint CommandSetMaxModuleNum = 1010u;

	/// <summary>
	/// 模块启用/禁用与结果回调开关（原厂 1038，<c>CServerManager::SM_EnableModule</c>，
	/// 报文 <c>"%d-%u-%u-%u"</c> = 命令码、模块 ID、启用标志、回调标志；
	/// <c>05858_180677ee0:44</c>。入口 <c>IMVS_EnableModule</c> 的回调标志恒传 1
	/// （<c>05364_180648ad0:43</c> 的 <c>FUN_180677ee0(...,1)</c>），发送失败原厂抛异常）。
	/// </summary>
	internal const uint CommandEnableModule = 1038u;

	/// <summary>
	/// 流程屏蔽/解屏蔽（原厂 1034，<c>CServerManager::SM_ShieldProcess</c>，
	/// 报文 <c>"%d-%u-%u"</c> = 命令码、流程 ID、屏蔽标志；<c>05839_180673290:27</c>。
	/// 入口校验流程 ID ≥ 1。
	/// </summary>
	internal const uint CommandShieldProcess = 1034u;

	/// <summary>
	/// 关闭/删除一个模块（原厂 1004，<c>CServerManager::SM_CloseOneModule</c>，
	/// 报文 <c>"%d-%s-%d"</c>；<c>05793_180663f90:27</c> 的 <c>%s</c> 是常量
	/// <c>"none"</c>（<c>.rdata 0xac53f4</c>）、<c>%d</c> 是模块 ID，故实报文为
	/// <c>1004-none-&lt;模块ID&gt;</c>）。
	/// </summary>
	internal const uint CommandCloseOneModule = 1004u;

	/// <summary>
	/// 连接两个模块（原厂 1005，<c>CServerManager::SM_ConnectOneModule</c>，
	/// 报文 <c>"%d-%s-%u-%s-%u"</c>；<c>05796_180664890:20</c>，两处 <c>%s</c> 均为常量
	/// <c>"none"</c>，<c>%u</c> 依次是前置模块 ID、后置模块 ID）。
	/// </summary>
	internal const uint CommandConnectOneModule = 1005u;

	/// <summary>
	/// 断开两个模块（原厂 1006，<c>CServerManager::SM_DisConnectOneModule</c>，
	/// 报文口径同 1005；<c>05797_180664a80:20</c>）。
	/// </summary>
	internal const uint CommandDisconnectOneModule = 1006u;

	/// <summary>
	/// 在指定流程下新建模块（原厂 1019，<c>CServerManager::SM_AddOneModuleWithProcId</c>，
	/// 报文 <c>"%d-%s-%u"</c> = 命令码、模块名、流程 ID；<c>05824_18066fe80:28</c>，
	/// 入口断言模块名非空、流程 ID &gt; 0。模块信息由服务端广播 2002 推给客户端）。
	/// </summary>
	internal const uint CommandAddOneModuleWithProcId = 1019u;

	/// <summary>
	/// 订阅结果（原厂 1011，<c>CServerManager::SM_SubscribeResultEx</c>，
	/// 报文 <c>"%d-%u . %s . %u . %s . %u . %u . %s . %u"</c>；<c>05803_180665490:29</c>）。
	/// 字段顺序由结构 <see cref="ImvsSdkDefine.IMVS_SUBSCRIBE_INFO"/> 与构造点
	/// <c>0x180665681</c> 的栈槽写入逐项吻合：订阅方 ID、订阅输入名、发布方 ID、
	/// 发布输出名、发布常量标志、索引模块 ID、索引名、索引常量标志。
	/// 字段间分隔是 <c>" . "</c>（空格-点-空格），只有命令码后是 <c>'-'</c>。
	/// </summary>
	internal const uint CommandSubscribeResultEx = 1011u;

	/// <summary>撤销结果订阅（原厂 1012，报文口径同 1011；<c>05804_1806659a0:29</c>）。</summary>
	internal const uint CommandUnsubscribeResultEx = 1012u;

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
				string response = pending.Task.GetAwaiter().GetResult();
				SunEyeVision.Log.LogHelper.Info($"[平台客户端] 命令 {command} 已应答，响应长度={response?.Length ?? 0}");
				return response;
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

	/// <summary>
	/// 设置模块显示名（原厂 1018）：载荷 <c>模块ID-显示名</c>。名字可能含 <c>'-'</c>，
	/// 服务端按 <c>"%d-%u-%s"</c> 只切前两段（见 <see cref="SevPlatformHost"/> 的 1018 分支）。
	/// </summary>
	internal bool SetModuleDisplayName(uint moduleId, string name, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandSetModuleDisplayName,
			string.Concat(moduleId.ToString(CultureInfo.InvariantCulture), "-", name ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>设置流程名（原厂 1027）：载荷 <c>流程ID-名称</c>，切分口径同 1018。</summary>
	internal bool SetProcessName(uint processId, string name, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandSetProcessName,
			string.Concat(processId.ToString(CultureInfo.InvariantCulture), "-", name ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>写模块运行参数（原厂 1016 Set）：载荷 <c>模块ID-Set*名字*值</c>。</summary>
	internal bool SetParamValue(uint moduleId, string name, string value, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandSetParamValue,
			string.Concat(
				moduleId.ToString(CultureInfo.InvariantCulture),
				"-Set*",
				name,
				"*",
				value ?? string.Empty));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>读模块运行参数（原厂 1016 Get）：载荷 <c>模块ID-Get*名字*缓冲长度</c>，应答 <c>OK&lt;值&gt;</c>。</summary>
	internal bool TryGetParamValue(uint moduleId, string name, uint bufferSize, out string value, out int errorCode)
	{
		errorCode = 0;
		value = null;
		string body = Request(
			CommandSetParamValue,
			string.Concat(
				moduleId.ToString(CultureInfo.InvariantCulture),
				"-Get*",
				name,
				"*",
				bufferSize.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
		{
			return false;
		}
		value = body.Length > 2 ? body.Substring(2) : string.Empty;
		return true;
	}

	/// <summary>设置模块数量上限（原厂 1010）：载荷 <c>上限</c>。</summary>
	internal bool SetMaxModuleNum(uint maxModuleNum, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandSetMaxModuleNum,
			maxModuleNum.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 模块启用/禁用（原厂 1038）：载荷 <c>模块ID-启用标志-回调标志</c>。
	/// 原厂入口 <c>IMVS_EnableModule</c> 的回调标志恒为 1，故此处不接受调用方传值。
	/// </summary>
	internal bool EnableModule(uint moduleId, uint enableFlag, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandEnableModule,
			string.Concat(
				moduleId.ToString(CultureInfo.InvariantCulture),
				"-",
				enableFlag.ToString(CultureInfo.InvariantCulture),
				"-1"));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>流程屏蔽/解屏蔽（原厂 1034）：载荷 <c>流程ID-屏蔽标志</c>。</summary>
	internal bool ShieldProcess(uint processId, uint shieldFlag, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandShieldProcess,
			string.Concat(
				processId.ToString(CultureInfo.InvariantCulture),
				"-",
				shieldFlag.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 关闭/删除模块（原厂 1004）：载荷 <c>none-模块ID</c>（<c>%s</c> 段是常量 "none"）。
	/// </summary>
	internal bool CloseOneModule(uint moduleId, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandCloseOneModule,
			string.Concat("none-", moduleId.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 连接两个模块（原厂 1005）：载荷 <c>none-前置ID-none-后置ID</c>，两处 <c>%s</c>
	/// 都是常量 "none"，实参只有两个模块 ID。
	/// </summary>
	internal bool ConnectOneModule(uint preModuleId, uint nextModuleId, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandConnectOneModule,
			string.Concat(
				"none-",
				preModuleId.ToString(CultureInfo.InvariantCulture),
				"-none-",
				nextModuleId.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>断开两个模块（原厂 1006）：载荷口径同 1005。</summary>
	internal bool DisconnectOneModule(uint preModuleId, uint nextModuleId, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandDisconnectOneModule,
			string.Concat(
				"none-",
				preModuleId.ToString(CultureInfo.InvariantCulture),
				"-none-",
				nextModuleId.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>在指定流程下新建模块（原厂 1019）：载荷 <c>模块名-流程ID</c>。</summary>
	internal bool AddOneModuleWithProcId(string moduleName, uint processId, out int errorCode)
	{
		errorCode = 0;
		string body = Request(
			CommandAddOneModuleWithProcId,
			string.Concat(moduleName ?? string.Empty, "-", processId.ToString(CultureInfo.InvariantCulture)));
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
	}

	/// <summary>
	/// 订阅/撤销结果（原厂 1011/1012）：8 个字段按 <see cref="ImvsSdkDefine.IMVS_SUBSCRIBE_INFO"/>
	/// 的成员顺序以 <c>" . "</c> 连接，命令码后用 <c>'-'</c>。
	/// </summary>
	internal bool SubscribeResult(ImvsSdkDefine.IMVS_SUBSCRIBE_INFO info, bool unsubscribe, out int errorCode)
	{
		errorCode = 0;
		string payload = string.Join(
			" . ",
			info.nSubModuleID.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(info.strSubInput),
			info.nPubModuleID.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(info.strPubOutput),
			info.nIsPubConstant.ToString(CultureInfo.InvariantCulture),
			info.nIndexModuleID.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(info.strIndex),
			info.nIsIndexConstant.ToString(CultureInfo.InvariantCulture));
		string body = Request(
			unsubscribe ? CommandUnsubscribeResultEx : CommandSubscribeResultEx,
			payload);
		if (SevPlatformFrameCodec.TryParseError(body, out errorCode))
		{
			return false;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal);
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
