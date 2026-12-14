using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.Log;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 平台宿主 seam 的托管实现（进程内）。
///
/// 原厂 <c>iMVS-6000PlatformSDK.dll</c> 是平台宿主的原生实现，负责句柄、流程/模块注册、
/// 接管状态与回调；本产品不链接该原生库，改为在本程序集内提供等价能力。
/// 当前只落地启动链所需的最小面：句柄、流程注册、接管状态、平台信息、全局脚本触发。
/// 后续接入独立 Server 进程时，只替换本类内部实现，上层 <see cref="NativeMethods"/> 签名不变。
/// </summary>
internal static class SevPlatformHost
{
	internal const int Ok = 0;

	/// <summary>
	/// 0xE000000D：原厂码表原文「正在加载方案」。调用方对它的处理是「可重试」——
	/// <c>SevSolution.GetSolutionTakeState</c> 不把它当成失败终止；本产品在「上游暂时给不出结果」时返回该码。
	/// </summary>
	internal const int Retryable = -536870899;

	/// <summary>
	/// 模块数量上限。原厂由服务端按授权给出并经 IMVS_GetObjectLimits 返回；
	/// 本产品不接狗，上限即内核对象图容量（SevSolution.MaxModuleCount 启动时取本值）。
	/// </summary>
	internal static int MaxModuleCount = 2048;

	/// <summary>平台侧自动加载上次方案的开关与路径（IMVS_SetAutoLoadSolution 记录）。</summary>
	internal static uint AutoLoadSolutionState;

	/// <summary>自动加载方案路径。</summary>
	internal static string AutoLoadSolutionPath = string.Empty;

	private static readonly object SyncRoot = new object();

	/// <summary>模块启用开关（1=启用、0=禁用），原厂由服务端保存。</summary>
	private static readonly Dictionary<uint, uint> ModuleEnableFlags = new Dictionary<uint, uint>();

	/// <summary>流程屏蔽开关（1=屏蔽、0=正常），原厂由服务端保存。</summary>
	private static readonly Dictionary<uint, uint> ProcessShieldFlags = new Dictionary<uint, uint>();

	/// <summary>
	/// 每个流程当前的工作状态（1=执行中、0=空闲）。原厂服务端在执行入口与结束上报处维护这份状态，
	/// 客户端 <c>IMVS_PF_GetProcessWorkStatus</c>（命令 1054，<c>05925_180696cc0</c>）查的就是它；
	/// 本产品由 <see cref="ExecuteProcedureCore"/>（置 1）与 <see cref="ReportIdle"/>
	/// （置 0）维护同一份表。
	/// </summary>
	private static readonly Dictionary<uint, uint> ProcessWorkStatuses = new Dictionary<uint, uint>();

	/// <summary>模块显示名（用于重名校验与查询），原厂由服务端保存。</summary>
	private static readonly Dictionary<uint, string> ModuleNames = new Dictionary<uint, string>();

	/// <summary>模块所属流程（重名校验范围），随显示名一起记录。</summary>
	private static readonly Dictionary<uint, uint> ModuleProcesses = new Dictionary<uint, uint>();

	private static readonly Dictionary<uint, string> Processes = new Dictionary<uint, string>();

	private static readonly Dictionary<int, IntPtr> ErrorMessages = new Dictionary<int, IntPtr>();

	// 流程 ID 从 10000 起：调用方 ProcessManager.SyncExecuteOnce 用 (nProcessID - 10000) 索引
	// 1000 槽的运行标志表，即流程 ID 合法区间为 10000..10999。


	private static uint _nextModuleId = 1;

	private static IntPtr _handle = IntPtr.Zero;

	/// <summary>模式 1 的进程内服务端监听（原厂 <c>CServerManager::SM_Init(mode=1)</c>）。</summary>
	private static SevPlatformServer _server;

	/// <summary>模式 2 的客户端连接（原厂 <c>nHandleType == 2</c>）。</summary>
	private static SevPlatformClient _client;

	/// <summary>
	/// 资源占用采集（原厂服务端插件 <c>PlugMonitorResource.dll</c> 的承接者）。
	/// 只有“服务端角色”的进程启动它——模式 0 本地引擎与模式 1 自起服务端；
	/// 模式 2 由远端服务端产生并推送，本进程只接收。
	/// </summary>
	private static SevPlatformResourceMonitor _resourceMonitor;

	/// <summary>
	/// 远端业务命令开关。
	///
	/// 原厂客户端没有独立对象图：模块、连线、参数、订阅都落在服务端，客户端只是代理。
	/// 本产品客户端目前仍在本地建方案、改参数，服务端只有一份空方案；因此<b>对象同步通道落地前</b>,
	/// 业务动作必须留在持有方案的一侧——否则就是"服务端执行空方案却回 OK"的假成功
	/// （取证与后续计划见 C9 与 <c>docs/05-框架架构/2026/12/05/平台运行形态与句柄模式-20261205-230946.html</c>）。
	///
	/// 配置项 <c>RemoteBusiness="1"</c> 显式开启（模式 2 两进程往返验证与远程部署用）；
	/// 未配置即 false，业务动作留在本地并记日志——与原厂"客户端只是代理"的形态一致由部署决定。
	/// </summary>
	private static readonly bool RemoteBusinessOperationsEnabled =
		SunEyeVision.Utility.ConfigurationHelper.GetConfig("RemoteBusiness") == "1";

	/// <summary>模式 2 判定的公开面：其他 seam 方法（NativeMethods 等）做远端分支用。</summary>
	internal static bool RemoteBusinessMode => RemoteBusinessOperationsEnabled;

	/// <summary>最近一次「服务端分配节点 ID」的回填槽（1019 建模块，T11b 方案镜像读取）。</summary>
	internal static uint LastCreatedNodeId { get; private set; }

	/// <summary>读取并清空最近一次服务端分配的节点 ID。</summary>
	internal static uint ConsumeLastCreatedNodeId()
	{
		uint id = LastCreatedNodeId;
		LastCreatedNodeId = 0u;
		return id;
	}

	/// <summary>模式 2 下把「启动连续运行」投到服务端（1030，T11b B 域）。返回 0 表示成功。</summary>
	internal static int RemoteStartContinuousRun()
	{
		SevPlatformClient remote = RemoteClient;
		if (!RemoteBusinessMode || remote == null)
		{
			return Ok;
		}
		string body = remote.Request(SevPlatformClient.CommandStartContinuousRun, null);
		if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
		{
			return remoteCode;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal) ? Ok : Fail(Retryable);
	}

	/// <summary>模式 2 下把「停止全部连续运行」投到服务端（1031，T11b B 域）。返回 0 表示成功。</summary>
	internal static int RemoteStopContinuousRun()
	{
		SevPlatformClient remote = RemoteClient;
		if (!RemoteBusinessMode || remote == null)
		{
			return Ok;
		}
		string body = remote.Request(SevPlatformClient.CommandStopContinuousRun, null);
		if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
		{
			return remoteCode;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal) ? Ok : Fail(Retryable);
	}

	/// <summary>模式 2 下按流程投「停止连续运行」（原厂 1032 = SM_StopExecute_V30）。</summary>
	internal static int RemoteStopContinuousRunForProcess(uint processId)
	{
		SevPlatformClient remote = RemoteClient;
		if (!RemoteBusinessMode || remote == null)
		{
			return Ok;
		}
		string body = remote.Request(
			SevPlatformClient.CommandStopContinuousRunV30,
			processId.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
		{
			return remoteCode;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal) ? Ok : Fail(Retryable);
	}

	/// <summary>模式 2 下按流程投「启动连续运行」（1030 单流程形态，V30 语义）。</summary>
	internal static int RemoteStartContinuousRunForProcess(uint processId)
	{
		SevPlatformClient remote = RemoteClient;
		if (!RemoteBusinessMode || remote == null)
		{
			return Ok;
		}
		string body = remote.Request(
			SevPlatformClient.CommandStartContinuousRunV30,
			processId.ToString(CultureInfo.InvariantCulture));
		if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
		{
			return remoteCode;
		}
		return body != null && body.StartsWith("OK", StringComparison.Ordinal) ? Ok : Fail(Retryable);
	}

	/// <summary>当前客户端连接（模式 2 下由 EnsureClientConnection 建立并持有）。</summary>
	internal static SevPlatformClient RemoteClient
	{
		get
		{
			lock (SyncRoot)
			{
				return _client;
			}
		}
	}

	/// <summary>已提示过“远端业务动作仍走本地”，避免连续执行时刷屏。</summary>
	private static int _remoteBusinessDeferredLogged;

	/// <summary>
	/// 服务端登记的客户端会话：键为客户端地址（原厂以地址识别会话，
	/// <c>02140_18061bb30</c> 的 <c>Client [%s] heartbeat info is exist, need clear resource</c>）。
	/// </summary>
	private static readonly ConcurrentDictionary<string, SevPlatformClientRegistration> ServerClients =
		new ConcurrentDictionary<string, SevPlatformClientRegistration>(StringComparer.Ordinal);

	/// <summary>服务端会话登记项。</summary>
	internal sealed class SevPlatformClientRegistration
	{
		internal string Address = string.Empty;

		internal int ClientType;

		internal int ProcessId;

		internal DateTime RegisteredAt;
	}

	internal static IntPtr Handle
	{
		get
		{
			lock (SyncRoot)
			{
				return _handle;
			}
		}
	}

	/// <summary>
	/// 模式 1 实际监听端口（未起监听返回 0）。
	/// 对应原厂全局服务信息里的服务端端口（模式下写 <c>+0xc96c</c>、客户端模式下读同一位置），
	/// 同进程内可直接取用；跨进程时由部署配置的 <c>ServerSetting</c> 指定。
	/// </summary>
	internal static int ServerPort
	{
		get
		{
			lock (SyncRoot)
			{
				return _server?.Port ?? 0;
			}
		}
	}

	internal static int CreateHandle(out IntPtr handle)
	{
		return CreateHandle(out handle, default(ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO));
	}

	/// <summary>
	/// 建句柄，按原厂 <c>IMVS_PLATFORM_BASIC_INFO.nHandleType</c> 选择运行形态。
	///
	/// 原厂 <c>CClientManager::CM_CreateHandle</c>（<c>.testdata/rea/imvs6000-pseudocode/04951_1806225d0</c>）
	/// 按该字段分支：<c>0</c> 本地进程内引擎；<c>1</c> 自起服务端（<c>GetTcpFreePort</c> + <c>SM_Init</c>，
	/// 句柄 <c>+0x90=1</c>）；<c>2</c> 连远端服务端（<c>FUN_1806165e0(handle, nPort, 2)</c> + <c>FUN_180621a30</c>）；
	/// <c>3</c> <c>WSAStartup</c> 后走 <c>SM_Init</c>。三种服务端形态均要求 <c>nServerType==0</c>
	/// （<c>CServerManager::SM_Init</c>，<c>05789_180662c50</c>）。
	///
	/// 本产品目前只接入模式 0（引擎在调用方进程内，与原厂本地模式同构）；
	/// 服务端形态尚未接入，这里显式返回不支持，<b>不</b>静默降级成本地——
	/// 否则配置了 <c>ServerSetting</c> 的客户端会以为自己连上了服务端。
	/// </summary>
	internal static int CreateHandle(out IntPtr handle, in ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO basicInfo)
	{
		uint handleType = basicInfo.nHandleType;
		// 原厂只接受 VM 服务端类型（SM_Init：nServerType != 0 直接 0xE0000001）。
		if (basicInfo.nServerType != 0u)
		{
			handle = IntPtr.Zero;
			return unchecked((int)0xE0000001);
		}
		if (handleType == 2u || handleType == 3u)
		{
			// 连远端服务端（原厂 FUN_1806165e0(handle, nPort, 2) + FUN_180621a30 / WSAStartup + SM_Init）。
			// 地址与端口取平台基本信息（原厂同样用 nIp/nPort）；连上后按 1001 注册。
			lock (SyncRoot)
			{
				if (_client == null)
				{
					string host = IPAddrConvert.IntToString(basicInfo.nIp);
					try
					{
						_client = SevPlatformClient.Connect(host, basicInfo.nPort, 5000);
					}
					catch (Exception ex) when (ex is SocketException || ex is TimeoutException || ex is IOException)
					{
						_client = null;
						handle = IntPtr.Zero;
						LogHelper.Error($"连接平台服务端 {host}:{basicInfo.nPort} 失败：{ex.Message}");
						return ImvsSdkDefine.IMVS_EC_NOT_SUPPORT;
					}
					string clientAddress = $"{host}:{basicInfo.nPort}";
					if (!_client.Register(clientAddress, (int)basicInfo.nClientType, out int registerCode))
					{
						_client.Dispose();
						_client = null;
						handle = IntPtr.Zero;
						LogHelper.Error($"平台服务端注册失败，返回码 {registerCode}。");
						return registerCode != 0 ? registerCode : ImvsSdkDefine.IMVS_EC_NOT_SUPPORT;
					}
					_client.PlatformOutput += OnPlatformOutput;
				}
				if (_handle == IntPtr.Zero)
				{
					_handle = (IntPtr)0x53455631;
				}
				handle = _handle;
			}
			ReportDongleInfo();
			return Ok;
		}
		if (handleType == 1u)
		{
			// 自起服务端监听（原厂模式 1：GetTcpFreePort + SM_Init，句柄 +0x90=1）。
			// 引擎仍在本进程内，监听用于让其他客户端连进来（C5 逐命令接）。
			// 端口：平台基本信息给了就用它（跨进程部署时服务端与客户端共用 ServerSetting 端口），
			// 未给则同原厂取空闲端口；同进程客户端经 ServerPort 读取（对应原厂全局服务信息 +0xc96c）。
			lock (SyncRoot)
			{
				if (_server == null)
				{
					_server = SevPlatformServer.Start(HandleServerCommand, basicInfo.nPort);
				}
				if (_handle == IntPtr.Zero)
				{
					_handle = (IntPtr)0x53455631;
				}
				handle = _handle;
			}
			EnsureResourceMonitorStarted();
			ReportDongleInfo();
			return Ok;
		}
		lock (SyncRoot)
		{
			if (_handle == IntPtr.Zero)
			{
				_handle = (IntPtr)0x53455631;
			}
			handle = _handle;
		}
		EnsureResourceMonitorStarted();
		// 原厂由服务端推送加密狗状态；本产品不启用授权校验，句柄创建后推一次「已授权、无限制」，
		// 让界面（MainWindowData.DogState/StrDogState）拿到正常状态而不是 Error。
		ReportDongleInfo();
		return Ok;
	}

	/// <summary>
	/// 订阅命令（1011/1012）的字段分隔符：原厂格式串
	/// <c>"%d-%u . %s . %u . %s . %u . %u . %s . %u"</c> 用空格-点-空格分隔 8 个字段，
	/// 命令码后则是一个 <c>'-'</c>（<c>05803_180665490:29</c>）。
	/// </summary>
	private static readonly string[] SubscriptionSeparator = { " . " };

	/// <summary>
	/// 服务端监听收到的命令。
	/// 1001 是原厂客户端注册（<c>ControlRegisterCommandDealer</c>，<c>PlatformManager/02140_18061bb30</c>）：
	/// 载荷为 <c>'-'</c> 分隔的字段，少于 2 项回 <c>Err*&lt;0xE0000109&gt;</c>；
	/// 登记以地址为键，同一地址重复注册先清理旧登记；成功应答以 <c>OK</c> 起头。
	/// 其余命令码到引擎入口的映射尚未接（C5 逐项进行），统一回「不支持」。
	/// </summary>
	private static string HandleServerCommand(uint command, string payload)
	{
		LogHelper.Info($"[平台服务端] 收到命令 {command}，载荷长度={payload?.Length ?? 0}");
		if (command == SevPlatformClient.CommandUnregister)
		{
			// 1002 注销：删客户端心跳地址（原厂 FUN_18061ca10 → FUN_18061d830，
			// 日志 "Delete client heartbeat address[%s]"）；第 1 项即地址。
			string[] unregisterFields = SevPlatformFrameCodec.SplitFields(payload, '-');
			if (unregisterFields.Length < 1 || string.IsNullOrEmpty(unregisterFields[0]))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			ServerClients.TryRemove(unregisterFields[0], out _);
			return "OK";
		}
		if (command == SevPlatformClient.CommandExecuteOnce)
		{
			// 1003 执行一次：原厂 SM_ExecuteOnce 在参数为空时即「执行方案内全部流程」，
			// 而托管层 IMVS_ExecuteOnce(handle) 恒把第二个参数传 0（ServerSDKAPI.cs:174），
			// 因此这里没有字段。执行结果按错误码转原厂 Err 应答。
			// 扩展（我方协议，全链路对照 P0 域 1）：载荷带流程 ID = 单流程执行
			//（ExecuteOnce_V30 语义；原厂该形态命令号未取证，复用 1003 + 载荷区分）。
			string executePayload = payload?.Trim();
			if (!string.IsNullOrEmpty(executePayload)
				&& uint.TryParse(executePayload, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint executeProcessId)
				&& executeProcessId != 0u)
			{
				int singleCode = ExecuteProcedure(executeProcessId);
				return singleCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(singleCode);
			}
			int executeCode = ExecuteAllProcedures();
			return executeCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(executeCode);
		}
		if (command == SevPlatformClient.CommandGetProcessWorkStatus)
		{
			// 1054 查询流程工作状态（原厂 SM_GetProcessWorkStatus，报文 "%d-%d"）：
			// 应答第 1 段 "OK"、第 2 段是状态（客户端 atoi 后写出参，05925_180696cc0:112-119）。
			string[] workFields = SevPlatformFrameCodec.SplitFields(payload, '-');
			if (workFields.Length < 1
				|| !uint.TryParse(workFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint workProcessId)
				|| workProcessId == 0u)
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			uint workStatus;
			lock (ProcessWorkStatuses)
			{
				workStatus = ReadProcessWorkStatus(workProcessId);
			}
			return "OK-" + workStatus.ToString(CultureInfo.InvariantCulture);
		}
		if (command == SevPlatformClient.CommandGetModuleState)
		{
			// 1039 查询模块状态（原厂 SM_GetModuleState，报文 "%d-%u"）：应答三段，
			// 第 1 段 "OK"、第 2 段 nEnableFlag、第 3 段 nCallBackFlag（05859_1806780b0:130-145）。
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
			uint moduleId;
			if (!uint.TryParse(payload, NumberStyles.Integer, CultureInfo.InvariantCulture, out moduleId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			uint enableFlag;
			lock (ModuleEnableFlags)
			{
				// 未登记的模块按「默认启用」应答（与本地体 GetModuleState 同口径、与原厂新建模块
				// 默认可执行的语义一致）。曾默认 0（禁用）→ 客户端 isForbidden=true → 新建节点
				// 红条并连锁 IsLoadFailed=true（两进程实测 2026-12-07）。
				enableFlag = ModuleEnableFlags.TryGetValue(moduleId, out uint flag) ? flag : 1u;
			}
			uint callBackFlag = backend.IsReportModuleResultEnabled(moduleId) ? 1u : 0u;
			return string.Concat(
				"OK-",
				enableFlag.ToString(CultureInfo.InvariantCulture),
				"-",
				callBackFlag.ToString(CultureInfo.InvariantCulture));
		}
		if (command == SevPlatformClient.CommandSetParamValue)
		{
			// 1016 模块参数读写（原厂 SM_SetParamValue / SM_GetParamValue 共用命令码）：
			// 写 "%d-%u-Set*%s*%s"（05809_180667770:58）、读 "%d-%u-Get*%s*%u"（05810_1806679c0:134）。
			// 名字与值内部可能含 '-'（路径、表达式），故只在命令码与模块 ID 之间切第一刀。
			int paramDash = payload.IndexOf('-');
			if (paramDash <= 0
				|| !uint.TryParse(payload.Substring(0, paramDash), NumberStyles.Integer,
					CultureInfo.InvariantCulture, out uint paramModuleId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			string paramTail = payload.Substring(paramDash + 1);
			bool isWrite = paramTail.StartsWith("Set*", StringComparison.Ordinal);
			bool isRead = paramTail.StartsWith("Get*", StringComparison.Ordinal);
			if (!isWrite && !isRead)
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			// Set 段：名字*值；Get 段：名字*缓冲长度（长度由调用方给出，服务端不需按它分配）。
			string[] paramFields = paramTail.Substring(4).Split('*');
			if (paramFields.Length < 2 || string.IsNullOrEmpty(paramFields[0]))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			ISevPlatformHostBackend paramBackend = SevPlatformHostBackend.Engine;
			if (isWrite)
			{
				return paramBackend.SetParamValue(paramModuleId, paramFields[0], paramFields[1])
					? "OK"
					: SevPlatformFrameCodec.ComposeError(ParamNotExist);
			}
			bool paramFound = paramBackend.TryGetParamValue(paramModuleId, paramFields[0], out string paramValue)
				&& paramValue != null;
			if (!paramFound)
			{
				// 失败只在异常路径记一次：带模块与参数名，否则界面只显示错误码无法定位。
				LogHelper.Error($"读参数失败：模块={paramModuleId} 参数={paramFields[0]}（服务端参数表无此项）");
			}
			return paramFound
				? "OK" + paramValue
				: SevPlatformFrameCodec.ComposeError(ParamNotExist);
		}
		if (command == SevPlatformClient.CommandBindGlobalVarParam
			|| command == SevPlatformClient.CommandUnbindGlobalVarParam
			|| command == SevPlatformClient.CommandSetModuleParamBinding
			|| command == SevPlatformClient.CommandDelModuleParamBinding)
		{
			// 参数绑定族（原厂独立命令号）：1047 绑全局变量 / 1048 解绑全局变量 /
			// 1116 绑模块参数 / 1117 解绑模块参数（05919:0x417、05920:0x418、05976:0x45c、05977:0x45d）。
			// 载荷「模块ID \t 参数名 [\t base64(绑定项)]」；绑定项结构按本地实现原样过界。
			bool bindGlobal = command == SevPlatformClient.CommandBindGlobalVarParam;
			bool unbindGlobal = command == SevPlatformClient.CommandUnbindGlobalVarParam;
			bool isGlobalVar = bindGlobal || unbindGlobal;
			bool isWriteOp = bindGlobal || command == SevPlatformClient.CommandSetModuleParamBinding;
			string[] bindFields = SevPlatformFrameCodec.SplitFields(payload, '\t');
			if (bindFields.Length < 2
				|| !uint.TryParse(bindFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint bindModuleId)
				|| string.IsNullOrEmpty(bindFields[1]))
			{
				return SevPlatformFrameCodec.ComposeError(ParamInvalid);
			}
			ISevPlatformHostBackend bindBackend = SevPlatformHostBackend.Engine;
			if (isWriteOp)
			{
				byte[] bindItem = Array.Empty<byte>();
				if (bindFields.Length > 2 && bindFields[2].Length > 0)
				{
					bindItem = new byte[bindFields[2].Length];
					if (!Convert.TryFromBase64String(bindFields[2], bindItem, out int writtenBytes))
					{
						return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000001));
					}
					if (writtenBytes < bindItem.Length)
					{
						Array.Resize(ref bindItem, writtenBytes);
					}
				}
				return bindBackend.SetParamBinding(isGlobalVar, bindModuleId, bindFields[1], bindItem)
					? "OK"
					: SevPlatformFrameCodec.ComposeError(ParamInvalid);
			}
			// 解绑不存在的绑定视为成功（与本地实现同口径）。
			bindBackend.DeleteParamBinding(isGlobalVar, bindModuleId, bindFields[1]);
			return "OK";
		}
		if (command == SevPlatformClient.CommandGetBindGlobalVarParam
			|| command == SevPlatformClient.CommandGetModuleParamBindingList)
		{
			// 1050 读全局变量绑定 / 1118 读模块参数绑定列表（05921_180695ff0:0x41a、05978_1806ab850:0x45e，
			// 报文原型 "%d-%d-%s"）。本方载荷「模块ID \t 起始下标 \t 页大小」；
			// 绑定项字节是客户端写入时送来的原始结构，服务端不解包、按分页口径原样回传。
			bool readGlobal = command == SevPlatformClient.CommandGetBindGlobalVarParam;
			string[] readFields = SevPlatformFrameCodec.SplitFields(payload, '\t');
			if (readFields.Length < 1
				|| !uint.TryParse(readFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint readModuleId))
			{
				return SevPlatformFrameCodec.ComposeError(ParamInvalid);
			}
			int readIndex = 0;
			int readQueNum = 128;
			if (readFields.Length > 1)
			{
				int.TryParse(readFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out readIndex);
			}
			if (readFields.Length > 2)
			{
				int.TryParse(readFields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out readQueNum);
			}
			IList<byte[]> readItems = SevPlatformHostBackend.Engine.GetParamBindings(readModuleId, readGlobal);
			if (readItems == null)
			{
				return SevPlatformFrameCodec.ComposeError(Retryable);
			}
			return "OK-" + ComposePagedBindingPayload(readItems, readIndex, readQueNum);
		}
		if (command == SevPlatformClient.CommandQueryIOBeSubscribed)
		{
			// 1146 查 IO 是否被订阅（05963_1806a6f60:0x47a，报文原型 "%d-%u-%s"）。
			// 本方载荷「模块ID \t 输入名」（输入名为空表示该模块全部订阅）；
			// 应答 base64(条数|base64(订阅结构)…)。
			string[] subFields = SevPlatformFrameCodec.SplitFields(payload, '\t');
			if (subFields.Length < 1
				|| !uint.TryParse(subFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint subModuleId))
			{
				return SevPlatformFrameCodec.ComposeError(ParamInvalid);
			}
			string subIoName = subFields.Length > 1 ? subFields[1] : string.Empty;
			IList<SevResultSubscribe> subscriptions = SevPlatformHostBackend.Engine.GetResultSubscriptions(new[] { subModuleId });
			if (subscriptions == null)
			{
				return SevPlatformFrameCodec.ComposeError(Retryable);
			}
			StringBuilder subText = new StringBuilder();
			int subCount = 0;
			foreach (SevResultSubscribe item in subscriptions)
			{
				if (item.SubModuleId != subModuleId || item.IsPubConstant != 0)
				{
					continue;
				}
				if (!string.IsNullOrEmpty(subIoName) && item.SubInput != subIoName)
				{
					continue;
				}
				subText.Append('|').Append(Convert.ToBase64String(StructToBytes(ToSubscribeStruct(item))));
				subCount++;
			}
			string subBody = string.Concat(subCount.ToString(CultureInfo.InvariantCulture), subText.ToString());
			return "OK-" + Convert.ToBase64String(Encoding.UTF8.GetBytes(subBody));
		}
		if (command == SevPlatformClient.CommandDeleteIoSubscribedByParams)
		{
			// 1147 删输入端口上的参数订阅（原厂 SM_DeleteIOBeSubscribedByParams 0x47b，与 1146 同族）。
			// 本方载荷沿用 1146 的「模块ID \t 输入名」；删除失败按 ParamNotExist 返回，不静默成功。
			string[] delFields = SevPlatformFrameCodec.SplitFields(payload, '\t');
			if (delFields.Length < 1
				|| !uint.TryParse(delFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint delModuleId))
			{
				return SevPlatformFrameCodec.ComposeError(ParamInvalid);
			}
			string delIoName = delFields.Length > 1 ? delFields[1] : string.Empty;
			return SevPlatformHostBackend.Engine.DeleteIoSubscribedByParams(delModuleId, delIoName)
				? "OK"
				: SevPlatformFrameCodec.ComposeError(ParamNotExist);
		}
		if (command == SevPlatformClient.CommandLoadSolution)
		{
			// 1086 加载方案（原厂 SM_LoadSolution，命令码 0x43e = 1086，
			// 05808_180666cb0:415-419 同保存的 "%d-%d\t%s\t%s\t%s\t%d"）。本方载荷取「路径 \t 密码」。
			// 服务端装载后重建流程注册表并清掉上一方案的运行状态；客户端随后按同一文件建本地投影。
			string[] loadFields = SevPlatformFrameCodec.SplitFields(payload, '\t');
			if (loadFields.Length < 1 || string.IsNullOrEmpty(loadFields[0]))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			string loadPassword = loadFields.Length > 1 ? loadFields[1] : string.Empty;
			ISevPlatformHostBackend loadBackend = SevPlatformHostBackend.Engine;
			if (!loadBackend.TryLoadSolution(loadFields[0], loadPassword))
			{
				return SevPlatformFrameCodec.ComposeError(ParamNotExist);
			}
			ClearProcessWorkStatuses();
			RebuildProcessRegistry();
			return "OK";
		}
		if (command == SevPlatformClient.CommandSaveSolution)
		{
			// 1085 保存方案（原厂 SM_SaveSolution，命令码 0x43d = 1085，
			// 05805_180665c60:242-247 组装 "%d-%d\t%s\t%s\t%s\t%d"）。
			// 服务端持有完整对象图（参数、界面参数、连线），由它落盘；本方载荷取「路径 \t 密码」两段。
			string[] saveFields = SevPlatformFrameCodec.SplitFields(payload, '\t');
			if (saveFields.Length < 1 || string.IsNullOrEmpty(saveFields[0]))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			string savePassword = saveFields.Length > 1 ? saveFields[1] : string.Empty;
			ISevPlatformHostBackend saveBackend = SevPlatformHostBackend.Engine;
			return saveBackend.TrySaveSolution(saveFields[0], savePassword)
				? "OK"
				: SevPlatformFrameCodec.ComposeError(ParamNotExist);
		}
		if (command == SevPlatformClient.CommandCloseSolution)
		{
			// 1084 关闭方案（原厂 SM_CloseSolution，报文 "%d-%u" = (1084, 客户端类型)，
			// 05815_1806698f0:34-35）：服务端丢掉当前方案对象图，成功回 "OK"。
			ISevPlatformHostBackend closeBackend = SevPlatformHostBackend.Engine;
			if (!closeBackend.TryCloseSolution())
			{
				return SevPlatformFrameCodec.ComposeError(ModuleNotSupported);
			}
			ClearProcessWorkStatuses();
			return "OK";
		}
		if (command == SevPlatformClient.CommandAddOneModule)
		{
			// 1020 新增模块（原厂 SM_AddOneModule，报文 "%d-%u\t%u\t%s\t%s\t%u" =
			// 命令码、父节点类型、父节点 ID、模块 DLL 名、显示名、等待毫秒；05792_180663ab0:83）。
			// 应答按 '\t' 拆分，首段 OK，其后 nNodeID、nModuleType、模块名、显示名
			// （解析侧 05792_180663ab0:100-180 的落点 +0 / +0x150 / +0x104 / +4）。
			string[] addFields = SevPlatformFrameCodec.SplitFields(payload, '\t');
			if (addFields.Length < 4
				|| !uint.TryParse(addFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint parentType)
				|| !uint.TryParse(addFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint parentNodeId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			ISevPlatformHostBackend addBackend = SevPlatformHostBackend.Engine;
			// 服务端对象图：原厂服务端持有模块实例与端口并据此执行，客户端只是投影。
			// 远端命令必须走 Server 变体，否则服务端只有引擎侧表、执行时按流程查不到模块（0xE0000001）。
			if (!addBackend.TryCreateServerModule(parentNodeId, parentType, addFields[2], addFields[3],
					out uint addedId, out string addedName, out uint addedModuleType))
			{
				return SevPlatformFrameCodec.ComposeError(Retryable);
			}
			string addedDisplayName = string.IsNullOrEmpty(addedName) ? addFields[3] : addedName;
			ImvsSdkDefine.IMVS_MODULE_INFO addedInfo = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = addedId,
				strDisplayName = Fill(addedDisplayName, 256),
				strModuleName = Fill(addFields[2], 64),
				nIsFatherLoop = 0u,
				nAlgorithmInitResult = 0u,
				// 父节点是流程时可直接确定所属流程；父节点是组时由上层按 Parent 链解析（同本地路径）。
				// 全局模块（方案根下的非流程模块）不属于任何流程，nProcessID 保持 0。
				nProcessID = parentType == 1u && parentNodeId != 10999u && parentNodeId != 0u ? parentNodeId : 0u,
				nModuleType = addedModuleType,
				strModuleGUID = Fill(Guid.NewGuid().ToString("N"), 256),
				nReserved = new uint[4]
			};
			SevPlatformServer server = _server;
			if (server != null)
			{
				server.Broadcast(2002u, BuildModuleInfoPayload(addedInfo));
			}
			return string.Join(
				"\t",
				"OK",
				addedId.ToString(CultureInfo.InvariantCulture),
				addedInfo.nModuleType.ToString(CultureInfo.InvariantCulture),
				addFields[2],
				addedDisplayName);
		}
		if (command == SevPlatformClient.CommandDeleteOneProcess)
		{
			// 1026 删除流程（原厂 SM_DeleteOneProcess，报文 "%d-%u-%d" = 命令码、流程 ID、客户端类型）。
			// 删完按该客户端类型广播 2017（载荷 流程ID*错误码*名称*客户端类型），
			// 客户端以 nClientType != 0 为摘除判据（SevSolution.cs:4349）。
			string[] deleteFields = SevPlatformFrameCodec.SplitFields(payload, '-');
			if (deleteFields.Length < 2
				|| !uint.TryParse(deleteFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint deletedProcessId)
				|| !int.TryParse(deleteFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int requesterClientType))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			ISevPlatformHostBackend deleteBackend = SevPlatformHostBackend.Engine;
			deleteBackend.TryGetNode(deletedProcessId, out string deletedProcessName);
			int deleteCode = RemoveProcess(deletedProcessId);
			if (deleteCode != Ok)
			{
				return SevPlatformFrameCodec.ComposeError(deleteCode);
			}
			SevPlatformServer deleteServer = _server;
			if (deleteServer != null)
			{
				deleteServer.Broadcast(
					2017u,
					string.Concat(
						deletedProcessId.ToString(CultureInfo.InvariantCulture),
						"*0*",
						deletedProcessName ?? string.Empty,
						"*",
						requesterClientType.ToString(CultureInfo.InvariantCulture)));
			}
			return "OK";
		}
		if (command == SevPlatformClient.CommandSetModuleDisplayName)
		{
			// 1018 设置模块显示名（原厂 SM_SetModuDisplayName，报文 "%d-%u-%s"，
			// 05833_180671900:28）：名字中可能含 '-'，与 sscanf_s 的 "%d-%u-%s" 一致，
			// 只切前两段，其余按原样拼回名字。
			string[] nameFields = SevPlatformFrameCodec.SplitFields(payload, '-');
			if (nameFields.Length < 2
				|| !uint.TryParse(nameFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint displayModuleId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			string displayName = nameFields.Length > 2
				? string.Join("-", nameFields, 1, nameFields.Length - 1)
				: nameFields[1];
			int displayCode = SetModuleDisplayName(displayModuleId, displayName);
			return displayCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(displayCode);
		}
		if (command == SevPlatformClient.CommandSetProcessName)
		{
			// 1027 设置流程名（原厂 SM_SetProcName，报文 "%d-%u-%s"，05832_180671690:59），
			// 切分口径同 1018。
			string[] processNameFields = SevPlatformFrameCodec.SplitFields(payload, '-');
			if (processNameFields.Length < 2
				|| !uint.TryParse(processNameFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint namedProcessId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			string processName = processNameFields.Length > 2
				? string.Join("-", processNameFields, 1, processNameFields.Length - 1)
				: processNameFields[1];
			int processNameCode = SetProcessName(namedProcessId, processName);
			return processNameCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(processNameCode);
		}
		if (command == SevPlatformClient.CommandSetMaxModuleNum)
		{
			// 1010 设置模块数量上限（原厂 SM_SetMaxModuleNum，报文 "%d-%u"，
			// 05850_180677020:18）。
			if (!uint.TryParse(payload, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint maxModuleNum))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			return SetMaxModuleNum(maxModuleNum) == Ok
				? "OK"
				: SevPlatformFrameCodec.ComposeError(Retryable);
		}
		if (command == SevPlatformClient.CommandEnableModule)
		{
			// 1038 模块启用/禁用 + 结果回调（原厂 SM_EnableModule，报文 "%d-%u-%u-%u"，
			// 05858_180677ee0:44）。第 4 段回调标志由服务端落到与 1039 查询同一张开关表。
			string[] enableFields = SevPlatformFrameCodec.SplitFields(payload, '-');
			if (enableFields.Length < 3
				|| !uint.TryParse(enableFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint enabledModuleId)
				|| !uint.TryParse(enableFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint enableFlag)
				|| !uint.TryParse(enableFields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint callBackFlag))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			int enableCode = EnableModule(enabledModuleId, enableFlag);
			if (enableCode != Ok)
			{
				return SevPlatformFrameCodec.ComposeError(enableCode);
			}
			ISevPlatformHostBackend enableBackend = SevPlatformHostBackend.Engine;
			enableBackend.SetReportModuleResult(3, enabledModuleId, callBackFlag != 0u);
			return "OK";
		}
		if (command == SevPlatformClient.CommandStartContinuousRun)
		{
			// 1030 启动连续运行（我方协议号，原厂命令号缺证见 CommandStartContinuousRun 注释）：
			// 载荷「[流程ID-]间隔毫秒」——无流程 ID 段 = 方案级全部流程；带 = 单流程（V30 语义）。
			// 可空 = 服务端默认周期。
			uint startInterval = 0u;
			uint startProcessId = 0u;
			if (!string.IsNullOrWhiteSpace(payload))
			{
				string[] startFields = payload.Split('-');
				if (startFields.Length == 2
					&& uint.TryParse(startFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out startProcessId)
					&& uint.TryParse(startFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out startInterval))
				{
					// 单流程形态。
				}
				else if (startFields.Length == 1)
				{
					uint.TryParse(startFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out startInterval);
					startProcessId = 0u;
				}
				else
				{
					return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
				}
			}
			int startCode = startProcessId == 0u
				? ContinousRunStartAll(startInterval)
				: ContinousRunStart(startProcessId, startInterval);
			return startCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(startCode);
		}
		if (command == SevPlatformClient.CommandExecuteOnceV30)
		{
			// 1030 单流程执行（原厂 SM_ExecuteOnce_V30）：载荷流程 ID，同步执行完应答。
			if (!uint.TryParse(payload?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint v30ExecuteId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			int v30ExecuteCode = ExecuteProcedure(v30ExecuteId);
			return v30ExecuteCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(v30ExecuteCode);
		}
		if (command == SevPlatformClient.CommandSelfExecuteModule)
		{
			// 1013 单模块自执行（原厂 SM_SelfExecuteOneModule）：载荷模块 ID，同步执行完应答。
			if (!uint.TryParse(payload?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint selfModuleId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			int selfCode = ExecuteModule(selfModuleId);
			return selfCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(selfCode);
		}
		if (command == SevPlatformClient.CommandStartContinuousRunV30)
		{
			// 1031 单流程连续运行（原厂 SM_ContinousRunStart_V30）：载荷流程 ID。
			if (!uint.TryParse(payload?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint v30ProcessId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			int v30StartCode = ContinousRunStart(v30ProcessId, 0u);
			return v30StartCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(v30StartCode);
		}
		if (command == SevPlatformClient.CommandStopContinuousRunV30)
		{
			// 1032 单流程停止（原厂 SM_StopExecute_V30）：载荷流程 ID。
			if (!uint.TryParse(payload?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint v30StopId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			int v30StopCode = StopExecute(v30StopId, 3000u);
			return v30StopCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(v30StopCode);
		}
		if (command == SevPlatformClient.CommandStopContinuousRun)
		{
			// 1031 停止全部连续运行（我方协议号）：载荷为空。
			int stopCode = StopExecuteAll(3000u);
			return stopCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(stopCode);
		}
		if (command == SevPlatformClient.CommandSetContinuousRunInterval)
		{
			// 1009 方案级连续运行间隔（原厂 SM_SetContinousRunInterval，0x3f1，报文 "%d-%u"；
			// 05802_180665350:19）。载荷只剩间隔毫秒（命令号已由帧解析剥掉）。
			if (!uint.TryParse(payload?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint defaultInterval))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			int intervalCode = SetDefaultContinuousInterval(defaultInterval);
			return intervalCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(intervalCode);
		}
		if (command == SevPlatformClient.CommandSetContinuousRunIntervalV30)
		{
			// 1033 单流程连续运行间隔（原厂 SM_SetContinousRunInterval_V30，0x409，报文 "%d-%u-%u"；
			// 05828_180670550:28）。载荷 = 流程 ID-间隔毫秒。
			string[] intervalFields = (payload ?? string.Empty).Split('-');
			if (intervalFields.Length < 2
				|| !uint.TryParse(intervalFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint intervalProcessId)
				|| !uint.TryParse(intervalFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint processInterval))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			int processIntervalCode = SetContinuousInterval(intervalProcessId, processInterval);
			return processIntervalCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(processIntervalCode);
		}
		if (command == SevPlatformClient.CommandGetSubscriptions)
		{
			// 1075 批量订阅（原厂 SM_GetMultiModuleSubscribe）：载荷模块 ID 逗号串，应答 OK-<base64 订阅项>。
			// 客户端 LoadModuleRelateIO 经此建立端口 RelateIO（缺本 case 时应答 ParamNotExist，
			// 端口关联全部为空 → 必填端口未就绪 → 模块构造 ReFlashReadyState 抛异常弹框）。
			return AnswerSubscriptions(ParseIdCsv(payload));
		}
		if (command == SevPlatformClient.CommandGetFirstLayerModuleSubscribe)
		{
			// 1065 首层订阅（原厂 SM_GetFirstLayerModuleSubscribe）：报文 "%d-%u-%u" = 命令、对象 ID、对象类型
			// （05936_18069bce0:80-82）。对象既可能是流程也可能是组，直属模块按父 ID 取。
			if (!TryParseObjectIdType(payload, out uint subObjectId, out _))
			{
				return SevPlatformFrameCodec.ComposeError(ParamInvalid);
			}
			return AnswerSubscriptions(
				SevPlatformHostBackend.Engine.GetFirstLayerModuleIds(subObjectId) ?? Array.Empty<uint>());
		}
		if (command == SevPlatformClient.CommandGetProcessList)
		{
			// 1035 流程列表（我方协议号，全链路对照 P0 域 2，登记缺证）：应答 base64(id:name;…)。
			uint[] processIds = SevPlatformHostBackend.Engine.GetProcedureIds();
			if (processIds == null)
			{
				return SevPlatformFrameCodec.ComposeError(Retryable);
			}
			StringBuilder processText = new StringBuilder();
			foreach (uint processId in processIds)
			{
				if (processText.Length > 0)
				{
					processText.Append(';');
				}
				processText.Append(processId.ToString(CultureInfo.InvariantCulture));
				processText.Append(':');
				processText.Append(TryGetNodeName(processId) ?? string.Empty);
			}
			return "OK-" + Convert.ToBase64String(Encoding.UTF8.GetBytes(processText.ToString()));
		}
		if (command == SevPlatformClient.CommandGetModuleConnects)
		{
			// 1074 批量连线（原厂 SM_GetMultiModuleConnect）：载荷模块 ID 逗号串，应答 base64(pre:next;…)。
			return AnswerModuleConnects(ParseIdCsv(payload));
		}
		if (command == SevPlatformClient.CommandGetFirstLayerModuleConnect)
		{
			// 1064 首层连线（原厂 SM_GetFirstLayerModuleConnect）：报文 "%d-%u-%u"（05935_18069b100:93-95）。
			if (!TryParseObjectIdType(payload, out uint connectObjectId, out _))
			{
				return SevPlatformFrameCodec.ComposeError(ParamInvalid);
			}
			return AnswerModuleConnects(
				SevPlatformHostBackend.Engine.GetFirstLayerModuleIds(connectObjectId) ?? Array.Empty<uint>());
		}
		if (command == SevPlatformClient.CommandFuzzyQueryUiParamValue)
		{
			// 1062 模糊查询（原厂 SM_FuzzyQueryUIParamValue）：载荷「id,id,… <0x1f> 参数名 <0x1f> 模糊标志」，
			// 首段是模块 ID 列表而非单个 ID，不能走下面按单 ID 的校验与 op 分派。
			string[] fuzzyParts = payload.Split((char)0x1f);
			if (fuzzyParts.Length < 3)
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			string fuzzyName = fuzzyParts[1];
			bool fuzzyMode = fuzzyParts[2] == "1";
			List<KeyValuePair<string, byte[]>> fuzzyHits = new List<KeyValuePair<string, byte[]>>();
			ISevPlatformHostBackend fuzzyBackend = SevPlatformHostBackend.Engine;
			foreach (uint fuzzyModuleId in ParseIdCsv(fuzzyParts[0]))
			{
				IList<KeyValuePair<string, byte[]>> moduleValues = fuzzyBackend.GetUiParams(fuzzyModuleId);
				if (moduleValues == null)
				{
					continue;
				}
				foreach (KeyValuePair<string, byte[]> pair in moduleValues)
				{
					bool hit = fuzzyMode
						? pair.Key.IndexOf(fuzzyName, StringComparison.OrdinalIgnoreCase) >= 0
						: string.Equals(pair.Key, fuzzyName, StringComparison.OrdinalIgnoreCase);
					if (hit)
					{
						fuzzyHits.Add(new KeyValuePair<string, byte[]>(
							fuzzyModuleId.ToString(CultureInfo.InvariantCulture) + ":" + pair.Key, pair.Value));
					}
				}
			}
			return "OK-" + SerializeUiParamPairs(fuzzyHits);
		}
		if (command == SevPlatformClient.CommandCheckUiParamExist
			|| command == SevPlatformClient.CommandSetUiParamValue
			|| command == SevPlatformClient.CommandDeleteUiParamValue
			|| command == SevPlatformClient.CommandGetUiParamValueByObject)
		{
			// 界面参数族（原厂独立命令号，字节扫描取证）：1145 存在检查 / 1059 写 / 1071 删 /
			// 1061 按对象取全部 / 1062 模糊查询。载荷「模块ID键[base64]」。
			int uiOp = command == SevPlatformClient.CommandCheckUiParamExist ? 0
				: command == SevPlatformClient.CommandSetUiParamValue ? 2
				: command == SevPlatformClient.CommandDeleteUiParamValue ? 3
				: command == SevPlatformClient.CommandGetUiParamValueByObject ? 4
				: -1;
			string[] uiFields = payload.Split('');
			if (uiFields.Length < 2
				|| !uint.TryParse(uiFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint uiModuleId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			// op=4 允许空键（按对象取全部）；1062 模糊查询的载荷格式独立，已在上面单独处理。
			string uiKey = uiFields.Length > 1 ? uiFields[1] : string.Empty;
			ISevPlatformHostBackend uiBackend = SevPlatformHostBackend.Engine;
			switch (uiOp)
			{
				case 0:
					return uiBackend.TryGetUIParam(uiModuleId, uiKey, out _)
						? "OK"
						: SevPlatformFrameCodec.ComposeError(ParamNotExist);
				case 1:
				{
					if (!uiBackend.TryGetUIParam(uiModuleId, uiKey, out byte[] uiReadValue) || uiReadValue == null)
					{
						return SevPlatformFrameCodec.ComposeError(ParamNotExist);
					}
					return "OK-" + Convert.ToBase64String(uiReadValue);
				}
				case 2:
				{
					byte[] uiWrite = uiFields.Length > 2 && uiFields[2].Length > 0
						? Convert.FromBase64String(uiFields[2])
						: Array.Empty<byte>();
					return uiBackend.SetUIParam(uiModuleId, uiKey, uiWrite)
						? "OK"
						: SevPlatformFrameCodec.ComposeError(Retryable);
				}
				case 3:
					return uiBackend.DeleteUIParam(uiModuleId, uiKey)
						? "OK"
						: SevPlatformFrameCodec.ComposeError(Retryable);
				case 4:
				{
					IList<KeyValuePair<string, byte[]>> allValues = uiBackend.GetUiParams(uiModuleId);
					if (allValues == null)
					{
						return SevPlatformFrameCodec.ComposeError(ParamNotExist);
					}
					return "OK-" + SerializeUiParamPairs(allValues);
				}
				default:
					return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
		}
		if (command == SevPlatformClient.CommandDeleteAllUiParamValue)
		{
			// 1079 清空某对象的全部界面参数（原厂 SM_DeleteAllUIParamValue）。载荷 = 对象 ID；应答 OK。
			if (!uint.TryParse(payload, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint clearObjectId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			return SevPlatformHostBackend.Engine.ClearUIParams(clearObjectId)
				? "OK"
				: SevPlatformFrameCodec.ComposeError(Retryable);
		}
		if (command == SevPlatformClient.CommandSetDefaultParamList)
		{
			// 1049 恢复模块算法参数为声明默认值（原厂 SM_SetDefaultParamList）。载荷 = 模块 ID；应答 OK。
			if (!uint.TryParse(payload, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint resetModuleId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			return SevPlatformHostBackend.Engine.TryResetModuleParams(resetModuleId)
				? "OK"
				: SevPlatformFrameCodec.ComposeError(ParamNotExist);
		}
		if (command == SevPlatformClient.CommandCopyModuleParam
			|| command == SevPlatformClient.CommandCopyModuleAlgParam)
		{
			// 1040 复制模块全部参数 / 1045 只复制算法参数（原厂 SM_CopyModuleParam / SM_CopyModuleAlgParam）。
			// 本方载荷「源ID \t 目标ID」；参数表在服务端，复制由服务端执行。
			string[] copyFields = SevPlatformFrameCodec.SplitFields(payload, '\t');
			if (copyFields.Length < 2
				|| !uint.TryParse(copyFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint copySourceId)
				|| !uint.TryParse(copyFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint copyDestId))
			{
				return SevPlatformFrameCodec.ComposeError(ParamInvalid);
			}
			bool algorithmOnly = command == SevPlatformClient.CommandCopyModuleAlgParam;
			return SevPlatformHostBackend.Engine.TryCopyModuleParams(copySourceId, copyDestId, algorithmOnly)
				? "OK"
				: SevPlatformFrameCodec.ComposeError(ParamNotExist);
		}
		if (command == SevPlatformClient.CommandGetProcRunParam)
		{
			// 1056 读流程运行参数（停止 NG 动作，原厂 SM_GetProcRunParam）。载荷 = 流程 ID；应答 OK-<动作>。
			if (!uint.TryParse(payload, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint runParamProcessId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			return SevPlatformHostBackend.Engine.TryGetProcStopOnNg(runParamProcessId, out uint stopOnNgAction)
				? "OK" + stopOnNgAction.ToString(CultureInfo.InvariantCulture)
				: SevPlatformFrameCodec.ComposeError(ParamNotExist);
		}
		if (command == SevPlatformClient.CommandSetGroupIoReportMode)
		{
			// 1167 写组 IO 上报模式（原厂 SM_SetGroupIOReportMode，结构本来就按参数逐项）。
			// 本方载荷「组ID \t 条目数 \t base64(参数名) \t 模式 …」。
			string[] modeFields = SevPlatformFrameCodec.SplitFields(payload, '\t');
			if (modeFields.Length < 2
				|| !uint.TryParse(modeFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint ioGroupId)
				|| !int.TryParse(modeFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int modeCount)
				|| modeCount < 0
				|| modeFields.Length < 2 + modeCount * 2)
			{
				return SevPlatformFrameCodec.ComposeError(ParamInvalid);
			}
			List<KeyValuePair<string, uint>> reportModes = new List<KeyValuePair<string, uint>>(modeCount);
			for (int i = 0; i < modeCount; i++)
			{
				if (!uint.TryParse(modeFields[3 + i * 2], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint modeValue))
				{
					return SevPlatformFrameCodec.ComposeError(ParamInvalid);
				}
				string encodedName = modeFields[2 + i * 2];
				string name = encodedName.Length == 0
					? string.Empty
					: Encoding.UTF8.GetString(Convert.FromBase64String(encodedName));
				reportModes.Add(new KeyValuePair<string, uint>(name, modeValue));
			}
			return SevPlatformHostBackend.Engine.SetGroupIoReportModes(ioGroupId, reportModes)
				? "OK"
				: SevPlatformFrameCodec.ComposeError(ParamNotExist);
		}
		if (command == SevPlatformClient.CommandGetMultiObjectLoadState)
		{
			// 1142 批量读模块加载/使能状态（原厂 SM_GetMultiObjectLoadState，权威表字节扫描；
			// 客户端实现 05846_180675850）。载荷模块 ID 逗号串，应答 base64(id,enable,callback;…)。
			// 服务端只经后端能力取状态（本程序集不能直接引用 Core 的对象图类型）。
			ISevPlatformHostBackend stateBackend = SevPlatformHostBackend.Engine;
			List<uint> stateIds = new List<uint>(ParseIdCsv(payload));
			int stateBufferSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_STATE_LIST));
			IntPtr stateBuffer = Marshal.AllocHGlobal(stateBufferSize);
			try
			{
				if (!stateBackend.TryFillModuleStateList(stateIds.ToArray(), stateBuffer))
				{
					return SevPlatformFrameCodec.ComposeError(Retryable);
				}
				ImvsSdkDefine.IMVS_MODULE_STATE_LIST stateList =
					(ImvsSdkDefine.IMVS_MODULE_STATE_LIST)Marshal.PtrToStructure(
						stateBuffer, typeof(ImvsSdkDefine.IMVS_MODULE_STATE_LIST));
				StringBuilder stateText = new StringBuilder();
				int stateCount = Math.Max(stateList.nNum, 0);
				for (int i = 0; i < stateCount && i < stateList.astModuState.Length; i++)
				{
					ImvsSdkDefine.IMVS_MODULE_STATE_INFO stateInfo = stateList.astModuState[i];
					stateText.Append(stateInfo.nModuleId.ToString(CultureInfo.InvariantCulture));
					stateText.Append(',');
					stateText.Append(stateInfo.nEnable.ToString(CultureInfo.InvariantCulture));
					stateText.Append(',');
					stateText.Append(stateInfo.nCallback.ToString(CultureInfo.InvariantCulture));
					stateText.Append(';');
				}
				return "OK-" + Convert.ToBase64String(Encoding.UTF8.GetBytes(stateText.ToString()));
			}
			finally
			{
				Marshal.FreeHGlobal(stateBuffer);
			}
		}
		if (command == SevPlatformClient.CommandGetAllProcedureShieldState)
		{
			// 1104 读全方案屏蔽状态（原厂 SM_GetAllProcedureShieldState，0x450，
			// 报文 "%d" 只带命令码，05844_180674840:70-71）。应答 "OK-<0|1>"。
			uint allShieldFlag = 0u;
			int allShieldCode = GetAllProcedureShieldState(ref allShieldFlag);
			return allShieldCode == Ok
				? "OK-" + allShieldFlag.ToString(CultureInfo.InvariantCulture)
				: SevPlatformFrameCodec.ComposeError(allShieldCode);
		}
		if (command == SevPlatformClient.CommandGetSolModifyInfo)
		{
			// 1078 读方案修改标记（原厂 SM_GetSolModifyInfo，0x436，报文 "%d" 无字段；
			// 客户端 atoi 取应答第二段，05959_1806a5dd0:72-73/151）。应答 "OK-<0|1>"。
			uint modifyState = 0u;
			int modifyCode = GetSolutionModifyInfo(ref modifyState);
			return modifyCode == Ok
				? "OK-" + modifyState.ToString(CultureInfo.InvariantCulture)
				: SevPlatformFrameCodec.ComposeError(modifyCode);
		}
		if (command == SevPlatformClient.CommandSetSolModifyFlag)
		{
			// 1080 写方案修改标记（原厂 SM_SetSolModifyFlag，0x438，报文 "%d-%u"；
			// 05962_1806a6c80:52-53）。载荷只剩标记本身（命令号已由帧解析剥掉）。
			if (!uint.TryParse(payload?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint modifyFlag))
			{
				return SevPlatformFrameCodec.ComposeError(ParamInvalid);
			}
			int setModifyCode = SetSolutionModifyFlag(modifyFlag);
			return setModifyCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(setModifyCode);
		}
		if (command == SevPlatformClient.CommandGetProcedureShieldGlobalCtrl)
		{
			// 1037 读流程屏蔽全局控制标记（原厂 SM_GetProcedureShieldGlobalCtrl，0x40d，
			// 报文 "%d-%u" = 命令码 + 流程 ID，05843_180674330:70-72）。应答 "OK-<标记>"。
			string[] shieldReadFields = SevPlatformFrameCodec.SplitFields(payload, '-');
			if (shieldReadFields.Length < 1
				|| !uint.TryParse(shieldReadFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint shieldReadProcessId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			uint shieldReadFlag = 0u;
			int shieldReadCode = GetProcedureShieldGlobalCtrl(shieldReadProcessId, ref shieldReadFlag);
			return shieldReadCode == Ok
				? "OK-" + shieldReadFlag.ToString(CultureInfo.InvariantCulture)
				: SevPlatformFrameCodec.ComposeError(shieldReadCode);
		}
		if (command == SevPlatformClient.CommandShieldProcess)
		{
			// 1034 流程屏蔽/解屏蔽（原厂 SM_ShieldProcess，报文 "%d-%u-%u"，
			// 05839_180673290:27）。
			string[] shieldFields = SevPlatformFrameCodec.SplitFields(payload, '-');
			if (shieldFields.Length < 2
				|| !uint.TryParse(shieldFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint shieldedProcessId)
				|| !uint.TryParse(shieldFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint shieldFlag))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			int shieldCode = ShieldProcess(shieldedProcessId, shieldFlag);
			return shieldCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(shieldCode);
		}
		if (command == SevPlatformClient.CommandCloseOneModule)
		{
			// 1004 关闭/删除模块（原厂 SM_CloseOneModule，报文 "%d-%s-%d"，
			// 05793_180663f90:27）：第 2 段是常量 "none"，第 3 段才是模块 ID。
			string[] closeFields = SevPlatformFrameCodec.SplitFields(payload, '-');
			if (closeFields.Length < 2
				|| !uint.TryParse(closeFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint closedModuleId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			int closeCode = RemoveModule(closedModuleId);
			return closeCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(closeCode);
		}
		if (command == SevPlatformClient.CommandSetBinaryData)
		{
			// 3026 二进制参数写入（原厂 PF_M_SetBinaryData 0xbd2，02972_1806a0320:56 →
			// FUN_1805f62e0:72-80：载荷按 '\t' 拆段 = 模块 ID、参数名，数据另行送达；
			// 本产品数据随报文第三段直达，见 SevPlatformClient.CommandSetBinaryData 注释链）。
			string[] binaryFields = SevPlatformFrameCodec.SplitFields(payload, '\t');
			if (binaryFields.Length < 2
				|| !uint.TryParse(binaryFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint binaryModuleId)
				|| binaryModuleId > int.MaxValue
				|| string.IsNullOrEmpty(binaryFields[1]))
			{
				// 模块 ID 断言与原厂一致：> MODULE_ID_INVALID 拒绝（FUN_18066f150:10e8）。
				return SevPlatformFrameCodec.ComposeError(ParamNotExist);
			}
			byte[] binaryValue = Array.Empty<byte>();
			if (binaryFields.Length > 2 && binaryFields[2].Length > 0)
			{
				// 非法 base64 视为参数错误（原厂同段解析失败按 SM 层错误码回），不抛异常打断服务端线程。
				binaryValue = new byte[binaryFields[2].Length];
				if (!Convert.TryFromBase64String(binaryFields[2], binaryValue, out int writtenBytes))
				{
					return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000001));
				}
				if (writtenBytes < binaryValue.Length)
				{
					Array.Resize(ref binaryValue, writtenBytes);
				}
			}
			ISevPlatformHostBackend binaryBackend = SevPlatformHostBackend.Engine;
			bool binaryWritten = binaryBackend.SetBinaryParam(binaryModuleId, binaryFields[1], binaryValue);
			return binaryWritten
				? "OK"
				: SevPlatformFrameCodec.ComposeError(Retryable);
		}
		if (command == SevPlatformClient.CommandGetBinaryData)
		{
			// 3027 二进制参数读取（原厂 CServerManager::SM_GetBinaryData 下发 0xbd3，
			// 05822_18066f6b0:0x377/0xbd3：载荷 "%u\t%s" = 模块 ID、参数名；
			// 前置断言模块 ID < 0x80000000，容量由客户端校验）。
			string[] readBinaryFields = SevPlatformFrameCodec.SplitFields(payload, '\t');
			if (readBinaryFields.Length < 2
				|| !uint.TryParse(readBinaryFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint readBinaryModuleId)
				|| readBinaryModuleId > int.MaxValue
				|| string.IsNullOrEmpty(readBinaryFields[1]))
			{
				return SevPlatformFrameCodec.ComposeError(ParamNotExist);
			}
			if (!TryReadBinaryValue(readBinaryModuleId, readBinaryFields[1], out byte[] readBinaryValue)
				|| readBinaryValue == null)
			{
				return SevPlatformFrameCodec.ComposeError(ParamNotExist);
			}
			// 3027 应答保持原格式 "OK"+base64（无连字符）：客户端 TryGetBinaryData 按 Substring(2) 解析，
			// 3026/1019 等用 "OK-<值>" 的形态不适用于本命令（改格式会破坏既有解析）。
			return "OK" + Convert.ToBase64String(readBinaryValue);
		}
		if (command == SevPlatformClient.CommandConnectOneModule
			|| command == SevPlatformClient.CommandDisconnectOneModule)
		{
			// 1005/1006 连接/断开（原厂 SM_ConnectOneModule / SM_DisConnectOneModule，
			// 报文 "%d-%s-%u-%s-%u"，05796_180664890:20 / 05797_180664a80:20）：
			// 两处 %s 都是常量 "none"，实参是第 2 段的模块 ID 与第 4 段的模块 ID。
			string[] linkFields = SevPlatformFrameCodec.SplitFields(payload, '-');
			if (linkFields.Length < 4
				|| !uint.TryParse(linkFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint preModuleId)
				|| !uint.TryParse(linkFields[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint nextModuleId))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			int linkCode = command == SevPlatformClient.CommandConnectOneModule
				? ConnectModules(preModuleId, nextModuleId)
				: DisconnectModules(preModuleId, nextModuleId);
			return linkCode == Ok ? "OK" : SevPlatformFrameCodec.ComposeError(linkCode);
		}
		if (command == SevPlatformClient.CommandAddOneModuleWithProcId)
		{
			// 1019 在指定流程下新建模块（原厂 SM_AddOneModuleWithProcId，报文 "%d-%s-%u"，
			// 05824_18066fe80:28）：模块名在中间，可能含 '-'，所以从右侧切最后一段作为流程 ID。
			int splitAt = payload.LastIndexOf('-');
			if (splitAt <= 0
				|| !uint.TryParse(payload.Substring(splitAt + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint targetProcessId)
				|| targetProcessId == 0u)
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			string newModuleName = payload.Substring(0, splitAt);
			if (newModuleName.Length == 0)
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			// 服务端对象图：1019 在服务端建模块实例并在服务端方案对象图登记，供服务端执行使用。
			// 应答 "OK-<节点ID>"：客户端（模式 2 投影/方案镜像）必须拿服务端分配的 ID 建代理并回写
			// 本地对象 ID，否则后续按 ID 的操作（参数/连线/删除）在服务端查无此节点。
			// 1020 应答本就带完整 IMVS_MODULE_INFO（nNodeID 在首段），1019 对齐该语义。
			// （原厂 1019 应答形态待取证确认；我方帧协议自洽即可，两端同代码库同改。）
			return SevPlatformHostBackend.Engine.TryAddServerModule(targetProcessId, newModuleName, out uint newModuleId)
				? "OK-" + newModuleId.ToString(CultureInfo.InvariantCulture)
				: SevPlatformFrameCodec.ComposeError(Retryable);
		}
		if (command == SevPlatformClient.CommandSubscribeResultEx
			|| command == SevPlatformClient.CommandUnsubscribeResultEx)
		{
			// 1011/1012 订阅/撤销结果（原厂 SM_SubscribeResultEx，报文
			// "%d-%u . %s . %u . %s . %u . %u . %s . %u"，05803_180665490:29）：
			// 8 个字段的顺序与 IMVS_SUBSCRIBE_INFO 的成员顺序一致（构造点 0x180665681
			// 的栈槽写入逐项吻合），字段间隔为 " . "。
			string[] subscribeFields = payload.Split(SubscriptionSeparator, StringSplitOptions.None);
			if (subscribeFields.Length < 8
				|| !uint.TryParse(subscribeFields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint subModuleId)
				|| !uint.TryParse(subscribeFields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint pubModuleId)
				|| !uint.TryParse(subscribeFields[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint isPubConstant)
				|| !uint.TryParse(subscribeFields[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint indexModuleId)
				|| !uint.TryParse(subscribeFields[7], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint isIndexConstant))
			{
				return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
			}
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subscribeInfo = new ImvsSdkDefine.IMVS_SUBSCRIBE_INFO
			{
				nSubModuleID = subModuleId,
				strSubInput = Fill(subscribeFields[1], 256),
				nPubModuleID = pubModuleId,
				strPubOutput = Fill(subscribeFields[3], 256),
				nIsPubConstant = isPubConstant,
				nIndexModuleID = indexModuleId,
				strIndex = Fill(subscribeFields[6], 256),
				nIsIndexConstant = isIndexConstant,
				nReserved = new uint[4]
			};
			ISevPlatformHostBackend subscribeBackend = SevPlatformHostBackend.Engine;
			bool unsubscribe = command == SevPlatformClient.CommandUnsubscribeResultEx;
			return subscribeBackend.SetResultSubscription(ToSubscribeModel(subscribeInfo), unsubscribe)
				? "OK"
				: SevPlatformFrameCodec.ComposeError(ParamNotExist);
		}
		if (command != SevPlatformClient.CommandRegister)
		{
			return SevPlatformFrameCodec.ComposeError(ImvsSdkDefine.IMVS_EC_NOT_SUPPORT);
		}
		string[] fields = SevPlatformFrameCodec.SplitFields(payload, '-');
		if (fields.Length < 2)
		{
			return SevPlatformFrameCodec.ComposeError(unchecked((int)0xE0000109));
		}
		string address = fields[0];
		int.TryParse(fields[1], out int clientType);
		// 原厂对同地址的旧会话先清资源再重新登记。
		SevPlatformClientRegistration registration = new SevPlatformClientRegistration
		{
			Address = address,
			ClientType = clientType,
			ProcessId = Environment.ProcessId,
			RegisteredAt = DateTime.Now
		};
		ServerClients[address] = registration;
		// 原厂成功应答是 "%s-%s-%s-%d-%s%s-%s" 起头 "OK"，带服务端地址与进程 ID；
		// 字段语义只确认到「地址 + 进程 ID」，其余段待 C5 逐命令核对后补齐。
		return $"OK-{address}-{Environment.ProcessId}";
	}

	/// <summary>
	/// 上报授权状态：nDongleStatus=0（正常）；相机数/剩余时间取界面判定的「无限制」阈值
	/// （MainWindowData.IsUnlimitOfCamera 用 &gt;=10000、IsUnlimitOfRemainTime 用 &gt;=1000000）。
	/// </summary>
	internal static void ReportDongleInfo()
	{
		ImvsSdkDefine.IMVS_DONGLE_INFO info = new ImvsSdkDefine.IMVS_DONGLE_INFO
		{
			nDongleStatus = 0,
			strDongleType = FixedUtf8("SunEyeVision", 16),
			nCameraNum = 10000,
			nRemainTime = 1000000,
			nDongleSeries = 0,
			strDongleSerialNo = FixedUtf8("SEV-NO-DONGLE", 16),
			nSoftLanguage = 0,
			nReserved = new uint[3]
		};
		CSevObjectBase.RaiseDongleInfo(info);
	}

	/// <summary>写入定长 UTF8 缓冲（不足补 0，超长截断）。</summary>
	internal static byte[] FixedUtf8(string value, int size)
	{
		byte[] buffer = new byte[size];
		if (string.IsNullOrEmpty(value))
		{
			return buffer;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		Array.Copy(bytes, buffer, Math.Min(bytes.Length, size));
		return buffer;
	}

	/// <summary>
	/// 服务端推送的服务端事件宏（原厂 <c>ParsePubBuf</c> 的 2000–2050 与 5000）。
	/// 本产品先把客户端等结果的关键路径接通：2003 工作状态 → <c>infoType 14</c>
	/// （<c>CSevObjectBase.delegateOutputCallBackFunc</c> case 14 = <c>IMVS_MODULE_WORK_STAUS</c>）。
	/// 其余宏暂未解码字段，按未处理登记并记日志，不伪造内容。
	/// </summary>
	private static void OnPlatformOutput(uint macro, string payload)
	{
		switch (macro)
		{
			case 2002u:
				RaiseModuleInfoFromPush(payload);
				break;
			case 2007u:
				RaiseProcedureRegisterFromPush(payload);
				break;
			case 2011u:
				RaiseResourceUsageFromPush(payload);
				break;
			case 2017u:
				RaiseProcedureUnregisterFromPush(payload);
				break;
			case 2003u:
				RaiseWorkStatusFromPush(payload);
				break;
			case 2065u:
				ApplyExecutionResultFromPush(payload);
				break;
			case 5000u:
				// 原厂 ParsePubBuf 的 5000 是数据载荷帧；脚本 ShowImage/DrawShape 的双进程回灌走这里。
				SevScriptRenderTransport.OnPushReceived(payload);
				break;
			default:
				LogUnhandledPushMacro(macro);
				break;
		}
	}

	/// <summary>已记过日志的未处理推送宏，避免连续执行时刷屏。</summary>
	private static readonly ConcurrentDictionary<uint, bool> UnhandledPushMacros = new ConcurrentDictionary<uint, bool>();

	private static void LogUnhandledPushMacro(uint macro)
	{
		if (UnhandledPushMacros.TryAdd(macro, true))
		{
			LogHelper.Error($"平台推送宏 {macro} 尚未接入（字段布局未解码），本条及后续同类推送已丢弃。");
		}
	}

	/// <summary>
	/// 服务端回传的模块结果（原厂 <c>0x811</c> 方案运行结束的模块结果列表，
	/// 客户端回调 <c>infoType 23</c> 后走 <c>MModuleManager_OnModuleResultCallBack</c>）。
	/// 载荷非法时异常向上抛给读循环的统一处理（记日志后继续，不吞）。
	/// </summary>
	private static void ApplyExecutionResultFromPush(string payload)
	{
		SevPlatformResultPayload result = SevPlatformResultPayload.Deserialize(payload);
		LogHelper.Info($"[平台客户端] 收到模块结果：流程={result?.ProcessId} 执行号={result?.ExecuteCount} 模块数={result?.Modules?.Count ?? 0}");
		SevPlatformHostBackend.Engine?.ApplyExecutionResult(result);
	}

	/// <summary>
	/// 按原厂 <c>ParseWorkStateInfo</c> 的 <c>"%u-%u-%f"</c> 还原工作状态并走平台消息通道。
	/// 原厂解析器只填这三段，结构体其余字段保持 0，这里照此还原。
	/// </summary>
	private static void RaiseWorkStatusFromPush(string payload)
	{
		string[] fields = SevPlatformFrameCodec.SplitFields(payload, '-');
		if (fields.Length < 2)
		{
			LogHelper.Error($"工作状态推送字段不足（需要 2 项，实际 {fields.Length} 项）：{payload}");
			return;
		}
		if (!uint.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint workStatus)
			|| !uint.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint processId))
		{
			LogHelper.Error($"工作状态推送字段非法：{payload}");
			return;
		}
		// 远端推来的状态同时落表，保证模式 2 下本地查询（1054 已由服务端回答，
		// 这条是兜底一致）与推送值不会分叉。
		SetProcessWorkStatus(processId, workStatus);
		// 第三段（流程耗时）在原厂解析中可缺省，缺省时 nIsTimeValid=0。
		float processTime = 0f;
		bool hasTime = fields.Length >= 3
			&& float.TryParse(fields[2], NumberStyles.Float, CultureInfo.InvariantCulture, out processTime);
		// 第 4 段是本方补传的执行号：原厂结构 IMVS_MODULE_WORK_STAUS 有 nExecuteCount，
		// 但推送格式只带三段；两进程下结果渲染按执行号交换，缺它会永远按 0 取图。
		// 原厂解析只读前三段，多余一段不影响其对端。
		uint executeCount = 0u;
		if (fields.Length >= 4)
		{
			uint.TryParse(fields[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out executeCount);
		}
		ImvsSdkDefine.IMVS_MODULE_WORK_STAUS status = new ImvsSdkDefine.IMVS_MODULE_WORK_STAUS
		{
			nWorkStatus = workStatus,
			nProcessID = processId,
			nIsTimeValid = hasTime ? 1u : 0u,
			fProcessTime = hasTime ? processTime : 0f,
			nExecuteCount = executeCount,
			strReCommand = new byte[16],
			nIsExecuteNormal = 0u,
			nReserved = new uint[3]
		};
		RaisePlatformInfo(14u, ToStructBytes(status));
	}

	/// <summary>
	/// 按原厂 <c>CServerManager::ParseModuleInfoRes</c> 的
	/// <c>"%u.%u.%[^.].%[^.].%u.%[^.].%u"</c>（<c>06060_1806c2b10:60</c>）还原模块注册信息。
	/// 七段落点由该函数的 sscanf 实参确定（结构基址 <c>rsp+0xA0</c>，
	/// 实参 <c>rsp+0x1EC / 0xA0 / 0x1A4 / 0xA4 / 0x1F0 / 0x1F4 / 0x1E8</c>，
	/// 对应结构偏移 332 / 0 / 260 / 4 / 336 / 340 / 328）：
	/// <list type="number">
	/// <item>nProcessID</item><item>nNodeID</item><item>strModuleName（容量 0x40）</item>
	/// <item>strDisplayName（容量 0x100）</item><item>nModuleType</item>
	/// <item>strModuleGUID（容量 0x100）</item><item>nAlgorithmInitResult</item>
	/// </list>
	/// <c>nIsFatherLoop</c> 不在此报文内。原厂解析成功后以 infoType 1
	/// （<c>IMVS_ENUM_OUTPUT_PlATFORM_INFO_MODULE</c>）回调，客户端经
	/// <c>CSevObjectBase.delegateOutputCallBackFunc</c> case 1 转 <c>ModuleManager</c> 的注册事件。
	/// </summary>
	private static void RaiseModuleInfoFromPush(string payload)
	{
		// 原厂 %[^.] 逐段取到下一个 '.' 为止，最后一段吃剩余内容；名字里含 '.' 时同样会被截断。
		if (!TrySplitDotFields(payload, 7, out string[] fields))
		{
			LogHelper.Error($"模块注册推送字段不足（需要 7 项）：{payload}");
			return;
		}
		if (!uint.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint processId)
			|| !uint.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint nodeId)
			|| !uint.TryParse(fields[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint moduleType)
			|| !uint.TryParse(fields[6], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint initResult))
		{
			LogHelper.Error($"模块注册推送字段非法：{payload}");
			return;
		}
		ImvsSdkDefine.IMVS_MODULE_INFO info = new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			nNodeID = nodeId,
			strDisplayName = FixedUtf8(fields[3], 256),
			strModuleName = FixedUtf8(fields[2], 64),
			nIsFatherLoop = 0u,
			nAlgorithmInitResult = initResult,
			nProcessID = processId,
			nModuleType = moduleType,
			strModuleGUID = FixedUtf8(fields[5], 256),
			nReserved = new uint[4]
		};
		RaisePlatformInfo(1u, ToStructBytes(info));
	}

	/// <summary>
	/// 按原厂 <c>CServerManager::ParseProcedureRegister</c> 的
	/// <c>"%u.%[^.].%u.%[^.].%d"</c>（<c>06074_1806c6b80:48</c>）还原流程注册信息（宏 2007）。
	/// 五段依次为 <c>nProcID</c>、<c>strProcName</c>（容量 0x40）、<c>nModuleType</c>、
	/// <c>strProcGUID</c>（容量 0x100）、<c>nInitErrorCode</c>；
	/// 结构 <c>IMVS_PROCESS_INFO</c> 大小 0x15c = 348，与回调入参标量一致（同函数 <c>local_198 = 0x15c…</c>）。
	/// 回调 infoType = 0x301 = <c>IMVS_ENUM_OUTPUT_PLATFORM_INFO_PROCEDURE_REGISTER_INFO</c>。
	/// </summary>
	private static void RaiseProcedureRegisterFromPush(string payload)
	{
		if (!TrySplitDotFields(payload, 5, out string[] fields))
		{
			LogHelper.Error($"流程注册推送字段不足（需要 5 项）：{payload}");
			return;
		}
		if (!uint.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint procId)
			|| !uint.TryParse(fields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint moduleType)
			|| !int.TryParse(fields[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int initErrorCode))
		{
			LogHelper.Error($"流程注册推送字段非法：{payload}");
			return;
		}
		ImvsSdkDefine.IMVS_PROCESS_INFO info = new ImvsSdkDefine.IMVS_PROCESS_INFO
		{
			nProcID = procId,
			strProcName = FixedUtf8(fields[1], 64),
			nModuleType = moduleType,
			strProcGUID = FixedUtf8(fields[3], 256),
			nInitErrorCode = initErrorCode,
			nReserved = new uint[4]
		};
		RaisePlatformInfo(769u, ToStructBytes(info));
	}

	/// <summary>
	/// 按原厂 <c>CServerManager::ParseResourceUsageInfo</c>（<c>06081_1806c91a0</c>）还原资源占用（宏 2011）：
	/// 用 <c>FUN_18063d6d0</c> 按分隔符 <c>DAT_180ac5120</c>（实测为 <c>"-"</c>）拆分，要求至少 3 段，
	/// 依次 <c>atoi</c> 为 <c>nMemUsage</c> / <c>nCPUUsage</c> / <c>nHardSpace</c>
	/// （<c>:75-98</c>）；第 4 段网络占用在原厂缺省时保持 0。
	/// 回调 infoType <c>0x308</c> = <c>IMVS_ENUM_OUTPUT_PLATFORM_INFO_RESOURCE_USAGE_INFO</c>（<c>:104</c>）。
	/// </summary>
	private static void RaiseResourceUsageFromPush(string payload)
	{
		string[] fields = SevPlatformFrameCodec.SplitFields(payload, '-');
		if (fields.Length < 3)
		{
			LogHelper.Error($"资源占用推送字段不足（需要 3 项，实际 {fields.Length} 项）：{payload}");
			return;
		}
		ImvsSdkDefine.IMVS_RESOURCE_USAGE_INFO info = new ImvsSdkDefine.IMVS_RESOURCE_USAGE_INFO
		{
			nMemUsage = Atoi(fields[0]),
			nCPUUsage = Atoi(fields[1]),
			nHardSpace = Atoi(fields[2]),
			nNetWorkUsage = fields.Length > 3 ? Atoi(fields[3]) : 0,
			nReserved = new uint[3]
		};
		RaisePlatformInfo(776u, ToStructBytes(info));
	}

	/// <summary>
	/// 按原厂 <c>CServerManager::ParseProcedureUnregisterInfo</c>（<c>06091_1806d05b0</c>）还原流程注销（宏 2017）：
	/// 用 <c>FUN_18063d6d0</c> 按分隔符 <c>DAT_180ab4910</c>（实测为 <c>"*"</c>）拆分，要求至少 4 段
	/// （不足时回 <c>0xE0000007</c>）；第 1/2/4 段 <c>atoi</c>、第 3 段按 <c>%s</c> 写 64 字节名字。
	/// 落到 <see cref="ImvsSdkDefine.IMVS_PROCEDURE_UNREGISTER_INFO"/> 的偏移是
	/// <c>+0=nClientType(第 4 段)</c>、<c>+4=nProcessID(第 1 段)</c>、<c>+8=nErrorCode(第 2 段)</c>、
	/// <c>+12=strProcessName(第 3 段)</c>，结构 92 字节与解析侧 <c>memset 0x58</c>+字段一致；
	/// 回调 infoType <c>0x314</c> = <c>IMVS_ENUM_OUTPUT_PlATFORM_INFO_PROCEDURE_UNREGISTER_INFO</c>。
	/// </summary>
	private static void RaiseProcedureUnregisterFromPush(string payload)
	{
		string[] fields = SevPlatformFrameCodec.SplitFields(payload, '*');
		if (fields.Length < 4)
		{
			LogHelper.Error($"流程注销推送字段不足（需要 4 项，实际 {fields.Length} 项）：{payload}");
			return;
		}
		ImvsSdkDefine.IMVS_PROCEDURE_UNREGISTER_INFO info = new ImvsSdkDefine.IMVS_PROCEDURE_UNREGISTER_INFO
		{
			nClientType = (uint)Atoi(fields[3]),
			nProcessID = (uint)Atoi(fields[0]),
			nErrorCode = Atoi(fields[1]),
			strProcessName = FixedUtf8(fields[2], 64),
			nReserved = new uint[4]
		};
		RaisePlatformInfo(788u, ToStructBytes(info));
	}

	/// <summary>与原厂 <c>atoi</c> 同语义：空串或非数字前缀一律得 0，不做异常或兜底提示。</summary>
	private static int Atoi(string text)
	{
		return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : 0;
	}

	/// <summary>按原厂 <c>%[^.]</c> 语义拆分点分隔字段：前 count-1 段取到下一个 <c>'.'</c>，最后一段吃剩余内容。</summary>
	private static bool TrySplitDotFields(string text, int count, out string[] fields)
	{
		fields = new string[count];
		string rest = text ?? string.Empty;
		for (int i = 0; i < count - 1; i++)
		{
			int dot = rest.IndexOf('.');
			if (dot < 0)
			{
				return false;
			}
			fields[i] = rest.Substring(0, dot);
			rest = rest.Substring(dot + 1);
		}
		fields[count - 1] = rest;
		return true;
	}

	/// <summary>把平台结构体编组成推送载荷字节（按 <see cref="Marshal.SizeOf(Type)"/> 的实际布局）。</summary>
	private static byte[] ToStructBytes<T>(T value) where T : struct
	{
		int size = Marshal.SizeOf(typeof(T));
		byte[] bytes = new byte[size];
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(value, buffer, false);
			Marshal.Copy(buffer, bytes, 0, size);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
		return bytes;
	}

	/// <summary>
	/// 启动资源占用采集（原厂服务端插件 <c>PlugMonitorResource.dll</c> 的 <c>InitPluginInstance</c>：
	/// <c>LoadCfgParam</c> 读间隔 → <c>StartMonitorThread</c> 起线程）。重复调用只起一份。
	/// </summary>
	private static void EnsureResourceMonitorStarted()
	{
		lock (SyncRoot)
		{
			if (_resourceMonitor == null)
			{
				_resourceMonitor = SevPlatformResourceMonitor.Start(PublishResourceUsage);
			}
		}
	}

	/// <summary>
	/// 上报一次资源占用：本进程内走平台消息通道（infoType <c>0x308</c>），
	/// 有远端会话时按原厂报文 <c>2011-内存-CPU-磁盘</c> 广播（原厂 <c>SendResourceUsage2PlugMgr</c>
	/// 把该文本交给插件管理器再转发给客户端）。
	/// </summary>
	internal static void PublishResourceUsage(int memoryUsage, int cpuUsage, int diskFreeMegabytes)
	{
		ImvsSdkDefine.IMVS_RESOURCE_USAGE_INFO info = new ImvsSdkDefine.IMVS_RESOURCE_USAGE_INFO
		{
			nMemUsage = memoryUsage,
			nCPUUsage = cpuUsage,
			nHardSpace = diskFreeMegabytes,
			nNetWorkUsage = 0,
			nReserved = new uint[3]
		};
		RaisePlatformInfo(776u, ToStructBytes(info));
		SevPlatformServer server = _server;
		if (server != null)
		{
			server.Broadcast(2011u, memoryUsage, cpuUsage, diskFreeMegabytes);
		}
	}

	internal static int DestroyHandle()
	{
		// 原厂 StopMonitorThead：先置退出标志并等采集线程结束，再回收其它句柄资源，
		// 避免线程在回调里访问已经清空的登记表。
		Interlocked.Exchange(ref _resourceMonitor, null)?.Dispose();
		lock (SyncRoot)
		{
			if (_server != null)
			{
				_server.Dispose();
				_server = null;
			}
			if (_client != null)
			{
				// 原厂注销删心跳地址（1002）；连不上时服务端会按超时清理，这里不让失败阻断关闭。
				try
				{
					if (!string.IsNullOrEmpty(_client.RegisteredAddress))
					{
						_client.Unregister(_client.RegisteredAddress, out _);
					}
				}
				catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is InvalidDataException)
				{
					LogHelper.Error($"平台服务端注销失败：{ex.Message}");
				}
				_client.Dispose();
				_client = null;
			}
			ServerClients.Clear();
			_handle = IntPtr.Zero;
			_outputPlatform4ObjectCallBack = null;
			_outputPlatform4ObjectUser = IntPtr.Zero;
			Processes.Clear();
			lock (ProcessWorkStatuses)
			{
				ProcessWorkStatuses.Clear();
			}
			ProcessShieldFlags.Clear();
			ModuleEnableFlags.Clear();
			ModuleNames.Clear();
			ModuleProcesses.Clear();
			return Ok;
		}
	}

	/// <summary>
	/// 注册一个流程并分配流程 ID。原厂由原生侧分配，这里用递增计数保持唯一。
	/// </summary>
	internal static int AddProcess(string displayName, ref ImvsSdkDefine.IMVS_PROCESS_INFO processInfo)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（全链路对照 P0）：流程由服务端建——复用 1020（parentNodeID=10999，同原厂
			// CreateToModuleSet 的流程建法），服务端分配 ID 后回填 IMVS_PROCESS_INFO。
			ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO input = new ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO
			{
				nParentNodeType = 1u,
				nParentNodeID = 10999u,
				strModuleDllName = Fill(displayName ?? string.Empty, 64),
				strDisplayName = Fill(displayName ?? string.Empty, 256),
				nWaitTime = 5000u
			};
			ImvsSdkDefine.IMVS_MODULE_INFO createdInfo = default;
			int addCode = AddModule(ref input, ref createdInfo);
			if (addCode != 0)
			{
				return addCode;
			}
			string createdDisplay = ReadFixedName(createdInfo.strDisplayName);
			string finalRemoteName = string.IsNullOrEmpty(createdDisplay) ? displayName : createdDisplay;
			lock (SyncRoot)
			{
				Processes[createdInfo.nNodeID] = finalRemoteName ?? string.Empty;
			}
			processInfo.nProcID = createdInfo.nNodeID;
			processInfo.strProcName = Fill(finalRemoteName, 64);
			processInfo.strProcGUID = Fill(Guid.NewGuid().ToString("N"), 256);
			processInfo.nInitErrorCode = 0;
			processInfo.nReserved = new uint[4];
			return Ok;
		}
		LogLocalFallback("AddProcess");
		// 原厂流程 id 由服务端分配：VmModule.CreateToModuleSet 里 parentNodeType=1、
		// parentNodeID=10999 走 SyncAddOneModule，客户端拿返回的 IMVS_MODULE_INFO 建代理。
		// 客户端本地计数会与服务端分叉，画布按本地 id 拉节点树直接返回 E000000D（对象不存在）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryCreateModule(10999u, 1u, displayName ?? string.Empty, displayName ?? string.Empty, out uint id, out string createdName))
		{
			return Retryable;
		}
		string finalName = string.IsNullOrEmpty(createdName) ? displayName : createdName;
		lock (SyncRoot)
		{
			Processes[id] = finalName ?? string.Empty;
		}
		processInfo.nProcID = id;
		processInfo.strProcName = Fill(finalName, 64);
		processInfo.strProcGUID = Fill(Guid.NewGuid().ToString("N"), 256);
		processInfo.nInitErrorCode = 0;
		processInfo.nReserved = new uint[4];
		// 原厂服务端在流程登记后推送宏 2007（06074_1806c6b80 的输入），模式 1 有对端时广播。
		if (_server != null)
		{
			_server.Broadcast(2007u, BuildProcedureRegisterPayload(processInfo));
		}
		return Ok;
	}

	/// <summary>
	/// 流程信息 → 原厂 2007 文本：<c>procID.procName.moduleType.procGUID.initErrorCode</c>。
	/// 段落顺序与 <c>ParseProcedureRegister</c> 的 sscanf 实参一一对应（同 <see cref="RaiseProcedureRegisterFromPush"/>）。
	/// </summary>
	private static string BuildProcedureRegisterPayload(ImvsSdkDefine.IMVS_PROCESS_INFO info)
	{
		return string.Join(".",
			info.nProcID.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(info.strProcName),
			info.nModuleType.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(info.strProcGUID),
			info.nInitErrorCode.ToString(CultureInfo.InvariantCulture));
	}

	/// <summary>
	/// 删除一个流程（原厂 <c>IMVS_DeleteOneProcess</c> → 命令 <c>0x402</c> →
	/// <c>CTopoDataMgr::DeleteProcedure</c>）。
	///
	/// 原厂语义（docs/07-工具逆向/native/ModuleFrame/03015_180108fc0_FUN_180108fc0.c）：
	/// 流程不存在 → <c>0xE0000316</c>（:58）；结果分发未空闲 → <c>0xE0000300</c>（:316）；
	/// 随后逐个删除子模块、摘流程记录，最后才发通知（:258/:268/:300）。
	/// 客户端对象图由托管层 <c>SevProcedure.Dispose</c> 在调用本方法前摘除，这里只做服务端拆除。
	/// </summary>
	internal static int RemoveProcess(uint processId)
	{
		// 原厂 SM_DeleteOneProcess 的前置断言：nProcessID 必须大于 PROCEDURE_ID_INVALID(0)
		// （05831_180671500_FUN_180671500.c:20-25），否则按参数不存在拒绝。
		if (processId == 0u)
		{
			return ParamNotExist;
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：删除由服务端执行，本机对象由服务端广播的 2017 摘除（与原厂同序）。
			if (!remote.DeleteOneProcess(processId, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			return Ok;
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetNode(processId, out string processName))
		{
			return ProcessNotExist;
		}
		if (backend.IsProcedureRunning(processId))
		{
			return ProcessBusy;
		}
		// 服务端拆除：子模块树、连线、订阅（原厂 DeleteProcedure 的三段遍历）。
		backend.DeleteNode(processId);
		lock (SyncRoot)
		{
			Processes.Remove(processId);
		}
		lock (ContinuousRuns)
		{
			ContinuousIntervals.Remove(processId);
		}
		lock (SyncRoot)
		{
			ProcessShieldFlags.Remove(processId);
		}
		// 流程删除后工作状态表同步摘除，避免 1054 查到已不存在的流程留下旧值。
		lock (ProcessWorkStatuses)
		{
			ProcessWorkStatuses.Remove(processId);
		}
		// 原厂先删记录再通知（03015:258-310）；本机发起的删除由 nClientType=0 标识，
		// 界面处理器按 !=0 过滤，因此这条通知只服务于其他客户端。
		CSevObjectBase.RaiseProcedureUnRegister(processId, processName);
		LogHelper.Info($"删除流程:流程={processId} {processName}");
		return Ok;
	}

	/// <summary>
	/// 关闭/删除一个模块节点（原厂 <c>IMVS_CloseOneModule</c> → 命令 <c>0x3ec</c> →
	/// <c>CTopoDataMgr::DeleteModule</c>）：删引擎侧子树、连线与订阅。
	/// 原厂对不存在的模块只记日志并返回 0（03024_18010ad10_FUN_18010ad10.c:61-69），这里同样幂等。
	/// </summary>
	internal static int RemoveModule(uint moduleId)
	{
		// 原厂 SM_CloseOneModule 的前置断言：int(nModuleId) > MODULE_ID_INVALID 时拒绝
		// （05793_180663f90_FUN_180663f90.c:20-25），返回 -0x1fffffff。
		if (moduleId > int.MaxValue)
		{
			return ParamNotExist;
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：节点由服务端对象图删除（原厂 1004），客户端不再本地删。
			try
			{
				if (!remote.CloseOneModule(moduleId, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				// 客户端本地仍持有该 ID 的结果缓存与订阅；模块 ID 会复用，不清会让新建的同 ID 模块
				// 读到已删模块的历史结果（历史查询按 ID 走本地缓存）。
				SevPlatformHostBackend.Engine.ClearModuleObservedData(moduleId);
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端删除模块失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		backend.DeleteNode(moduleId);
		return Ok;
	}

	/// <summary>
	/// 方案加载后重建流程注册表。原厂服务端在加载时自行维护流程管理器；
	/// 本产品没有服务端，由对象图回填，保证重命名时能按原厂语义做重名校验。
	/// </summary>
	/// <summary>
	/// 上报「方案加载结束」。原厂由服务端在加载完成后通过平台消息回调
	/// <c>IMVS_SOLUTION_LOAD_END_INFO</c> 通知客户端；客户端 <c>SolutionManager.SyncLoadSolution</c>
	/// 就靠它解除等待并做收尾（缺这条上报，加载线程会一直卡在 SyncWaitor 上，界面画布空着）。
	/// 本产品在 <see cref="NativeMethods.IMVS_LoadSolution"/> 成功后统一上报一次。
	/// </summary>
	/// <summary>客户端注册的「平台消息回调」（原厂由 IMVS_RegisterOutputPlatformInfoCallBack 注册）。</summary>
	private static delegateOutputCallBack _outputPlatformInfoCallBack;

	/// <summary>
	/// PF 层结果回调（原厂 <c>IMVS_PF_RegisterResultCallBack</c> → <c>FUN_18061bd80</c>，
	/// 与 <c>IMVS_RegisterOutputPlatformInfoCallBack</c> 的 <c>FUN_180663360</c> 是两个不同槽位：
	/// <c>05254_1806424b0_IMVS_PF_RegisterResultCallBack.c</c> 与
	/// <c>05311_180645740_IMVS_RegisterOutputPlatformInfoCallBack.c</c>）。
	/// 脚本宿主注册 PF 回调时只能落到本槽位，不能覆盖平台消息回调，
	/// 否则工作状态（infoType 14）等平台消息会全部丢失。
	/// </summary>
	private static delegateOutputCallBack _outputPlatformResultCallBack;

	/// <summary>保存 PF 层结果回调（独立槽位，不覆盖 <see cref="_outputPlatformInfoCallBack"/>）。</summary>
	internal static void RegisterOutputPlatformResultCallBack(delegateOutputCallBack callback)
	{
		_outputPlatformResultCallBack = callback;
	}

	/// <summary>
	/// 保存注册的平台消息回调。原厂由原生 SDK 记住并以服务端消息回调它；
	/// 本产品没有原生层，改由托管侧记住，服务端上报时经 <see cref="RaisePlatformInfo(uint, byte[])"/> 触发。
	/// </summary>
	internal static void RegisterOutputPlatformInfoCallBack(delegateOutputCallBack callback)
	{
		_outputPlatformInfoCallBack = callback;
	}

	/// <summary>
	/// 客户端注册的「对象结果回调」（原厂 <c>IMVS_RegisterResultCallBack4Object</c> →
	/// <c>CServerManager::SM_RegisterResultCallBack4Object</c>，<c>05853_1806777e0</c>）。
	/// 原厂把它放在独立槽位 <c>+0x23f8</c>（<c>m_cbOutputPlatform4ObjInfo</c>），
	/// 与普通平台消息回调 <c>+0x23d0</c> 并存；上报时对同一结构体再回调一次，
	/// userData 取各自的槽位（<c>06061_1806c2eb0:169-172</c> 工作状态、
	/// <c>06023_1806bbfc0:153-177</c> 停止状态），两个订阅者互不影响。
	/// </summary>
	private static delegateOutputCallBack _outputPlatform4ObjectCallBack;

	/// <summary>4Object 槽位登记的 userData（原厂 <c>+0x2400</c>，与普通槽位的 <c>+0x23e0</c> 分开）。</summary>
	private static IntPtr _outputPlatform4ObjectUser;

	/// <summary>
	/// 注册对象结果回调。原厂判据（<c>05853_1806777e0:11-24</c>）：
	/// 句柄查不到对象返回 <c>0xE0000006</c>；槽位已占用且新回调非空返回 <c>0xE0000007</c>
	/// （<c>0xE0000007</c> 的原厂文案是 <c>IMVS_EC_NOT_SUPPORT</c>，
	/// 见 <c>04897_180615270:589</c>），必须先传 <c>null</c> 注销才能换一个。
	/// </summary>
	internal static int RegisterResultCallBack4Object(IntPtr handle, delegateOutputCallBack callback, IntPtr user)
	{
		lock (SyncRoot)
		{
			if (handle == IntPtr.Zero || handle != _handle)
			{
				return unchecked((int)0xE0000006);
			}
			if (_outputPlatform4ObjectCallBack != null && callback != null)
			{
				return ImvsSdkDefine.IMVS_EC_NOT_SUPPORT;
			}
			_outputPlatform4ObjectCallBack = callback;
			_outputPlatform4ObjectUser = callback == null ? IntPtr.Zero : user;
			return Ok;
		}
	}

	/// <summary>把一次平台消息补发给 4Object 槽位（原厂是同一结构体的第二次回调）。</summary>
	private static void RaisePlatform4ObjectInfo(IntPtr shell)
	{
		delegateOutputCallBack callback = _outputPlatform4ObjectCallBack;
		if (callback == null)
		{
			return;
		}
		try
		{
			callback(shell, _outputPlatform4ObjectUser);
		}
		catch (Exception ex)
		{
			LogHelper.Error("对象结果回调分发失败：" + ex.Message);
		}
	}

	/// <summary>
	/// 触发一次平台消息（服务端 → 客户端唯一观察通道）。
	/// 载荷按原厂结构体字节传递，由 <c>CSevObjectBase.delegateOutputCallBackFunc</c>
	/// 按 <paramref name="infoType"/> 反序列化成对应结构再分发给既有订阅者。
	/// </summary>
	internal static void RaisePlatformInfo(uint infoType, byte[] payload)
	{
		delegateOutputCallBack callback = _outputPlatformInfoCallBack;
		delegateOutputCallBack callback4Object = _outputPlatform4ObjectCallBack;
		if (callback == null && callback4Object == null)
		{
			LogHelper.Error("平台消息无人接收（未注册回调）：infoType=" + infoType);
			return;
		}
		IntPtr payloadPtr = IntPtr.Zero;
		IntPtr shell = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_OUTPUT_PLATFORM_INFO)));
		try
		{
			if (payload != null && payload.Length > 0)
			{
				payloadPtr = Marshal.AllocHGlobal(payload.Length);
				Marshal.Copy(payload, 0, payloadPtr, payload.Length);
			}
			ImvsSdkDefine.IMVS_OUTPUT_PLATFORM_INFO info = new ImvsSdkDefine.IMVS_OUTPUT_PLATFORM_INFO
			{
				nInfoType = infoType,
				pData = payloadPtr,
				nDataSize = (uint)(payload?.Length ?? 0),
				nDataLen = (uint)(payload?.Length ?? 0),
				nReserved = new uint[4]
			};
			Marshal.StructureToPtr(info, shell, false);
			if (callback != null)
			{
				callback(shell, IntPtr.Zero);
			}
			RaisePlatform4ObjectInfo(shell);
		}
		catch (Exception ex)
		{
			LogHelper.Error("平台消息分发失败：infoType=" + infoType + " " + ex.Message);
		}
		finally
		{
			if (payloadPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(payloadPtr);
			}
			Marshal.FreeHGlobal(shell);
		}
	}

	internal static void ReportSolutionLoadEnd(string path, uint status)
	{
		ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO info = new ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO
		{
			nClientType = 0u,
			nStatus = status,
			strSolPath = Fill(path ?? string.Empty, 780),
			nReserved = new uint[4]
		};
		CSevObjectBase.RaiseSolutionLoadEnd(info);
	}

	/// <summary>上报「方案保存结束」（原厂 infoType 17）；客户端 <c>SyncSaveSolution</c> 靠它解除等待。</summary>
	internal static void ReportSolutionSaveEnd(string path, uint status)
	{
		ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO info = new ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO
		{
			nClientType = 0u,
			nStatus = status,
			strSolPath = Fill(path ?? string.Empty, 780),
			nReserved = new uint[4]
		};
		CSevObjectBase.RaiseSolutionSaveEnd(info);
	}

	internal static void RebuildProcessRegistry()
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		IList<KeyValuePair<uint, string>> processes = backend.GetProcesses();
		lock (SyncRoot)
		{
			Processes.Clear();
			for (int i = 0; i < processes.Count; i++)
			{
				Processes[processes[i].Key] = processes[i].Value ?? string.Empty;
			}
		}
		LogHelper.Info($"重建流程注册表:数量={processes.Count}");
	}

	/// <summary>
	/// 重命名流程（原厂 <c>CProcedureMngForSp::SetProcdureName</c> →
	/// <c>FilterNodeManagerForSP::SetModuDisplayName</c>）。
	///
	/// 原厂错误码（见产品 ErrorCode 码表）：
	/// <c>0xE0000021</c> 名称不合法、<c>0xE0000327</c> 名称重复、<c>0xE0000316</c> 流程不存在。
	/// 托管层 <c>SevProcedure.Name</c> 的 setter 先调本方法，失败抛 <c>SevCoreException</c>，
	/// 因此本地名不会被错误改写。
	///
	/// 注意：<c>Processes</c> 由 <c>IMVS_AddOneProcess</c> 填充；方案加载恢复的流程当前不重建该表，
	/// 所以这里不因「表里没有」就报流程不存在，只做名称合法性与表内重名校验。
	/// </summary>
	internal static int SetProcessName(uint processId, string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return NameInvalid;
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：流程名由服务端登记（原厂 1027），客户端不再本地改名。
			try
			{
				if (!remote.SetProcessName(processId, name, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端设置流程名失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		lock (SyncRoot)
		{
			foreach (KeyValuePair<uint, string> pair in Processes)
			{
				if (pair.Key != processId && string.Equals(pair.Value, name, StringComparison.Ordinal))
				{
					return NameDuplicated;
				}
			}
			Processes[processId] = name;
		}
		return Ok;
	}

	/// <summary>0xE0000021 名称不合法。</summary>
	internal const int NameInvalid = unchecked((int)0xE0000021);

	/// <summary>0xE0000001 参数错误。</summary>
	internal const int ParamInvalid = unchecked((int)0xE0000001);

	/// <summary>0xE0000007 操作不支持（目标模块不存在）。</summary>
	internal const int ModuleNotSupported = unchecked((int)0xE0000007);

	/// <summary>0xE0000315 模块输出无法找到（查询无结果）。</summary>
	internal const int ResultNotFound = unchecked((int)0xE0000315);

	/// <summary>结构体 → 原始字节（绑定项整结构透传给服务端，避免逐字段漏项）。</summary>
	private static byte[] StructToBytes<T>(T value) where T : struct
	{
		int size = Marshal.SizeOf<T>();
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(value, buffer, false);
			byte[] bytes = new byte[size];
			Marshal.Copy(buffer, bytes, 0, size);
			return bytes;
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>原始字节 → 结构体；长度不符返回 default。</summary>
	private static T BytesToStruct<T>(byte[] bytes) where T : struct
	{
		if (bytes == null || bytes.Length != Marshal.SizeOf<T>())
		{
			return default;
		}
		IntPtr buffer = Marshal.AllocHGlobal(bytes.Length);
		try
		{
			Marshal.Copy(bytes, 0, buffer, bytes.Length);
			return Marshal.PtrToStructure<T>(buffer);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>读定长 UTF8 字段（原厂用 <c>byte[128]</c> 定长缓冲，'\0' 之后无效）。</summary>
	private static string ReadFixedUtf8(byte[] buffer)
	{
		if (buffer == null)
		{
			return string.Empty;
		}
		int length = Array.IndexOf(buffer, (byte)0);
		if (length < 0)
		{
			length = buffer.Length;
		}
		return length == 0 ? string.Empty : Encoding.UTF8.GetString(buffer, 0, length);
	}

	/// <summary>绑定全局变量（原厂 IMVS_BindGlobalVarParam）。绑定表在平台服务端。</summary>
	internal static int BindGlobalVarParam(ref ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST list)
	{
		int count = (int)list.nNum;
		if (count < 0 || list.astBindGlobalVarList == null || count > list.astBindGlobalVarList.Length)
		{
			return ParamInvalid;
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（原厂 1047）：绑定表在服务端，逐项投递；任一项失败即返回，与原厂按项校验同口径。
			for (int i = 0; i < count; i++)
			{
				ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO item = list.astBindGlobalVarList[i];
				string paramName = ReadFixedUtf8(item.strParamName);
				if (string.IsNullOrEmpty(paramName))
				{
					return ParamInvalid;
				}
				if (!remote.TrySetParamBinding(true, item.nModuleId, paramName, StructToBytes(item), out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : ParamInvalid;
				}
			}
			return Ok;
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO item = list.astBindGlobalVarList[i];
			string paramName = ReadFixedUtf8(item.strParamName);
			if (string.IsNullOrEmpty(paramName))
			{
				return ParamInvalid;
			}
			if (!backend.SetParamBinding(true, item.nModuleId, paramName, StructToBytes(item)))
			{
				return ParamInvalid;
			}
		}
		return Ok;
	}

	/// <summary>解绑全局变量（原厂 IMVS_UnBindGlobalVarParam）。解绑不存在的绑定视为成功。</summary>
	internal static int UnBindGlobalVarParam(ref ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST list)
	{
		int count = (int)list.nNum;
		if (count < 0 || list.astBindGlobalVarList == null || count > list.astBindGlobalVarList.Length)
		{
			return ParamInvalid;
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（原厂 1048）：解绑不存在的绑定视为成功，不因服务端返回失败中断。
			for (int i = 0; i < count; i++)
			{
				string paramName = ReadFixedUtf8(list.astBindGlobalVarList[i].strParamName);
				if (string.IsNullOrEmpty(paramName))
				{
					continue;
				}
				if (!remote.TryDeleteParamBinding(true, list.astBindGlobalVarList[i].nModuleId, paramName, out int remoteCode)
					&& remoteCode != 0)
				{
					return remoteCode;
				}
			}
			return Ok;
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO item = list.astBindGlobalVarList[i];
			string paramName = ReadFixedUtf8(item.strParamName);
			if (string.IsNullOrEmpty(paramName))
			{
				continue;
			}
			backend.DeleteParamBinding(true, item.nModuleId, paramName);
		}
		return Ok;
	}

	/// <summary>
	/// 查询模块的全局变量绑定（原厂 IMVS_GetBindGlobalVarParam）。
	/// 调用方分页循环为 <c>while (num &lt; nTotalNum)</c>，因此<b>绝不允许</b>返回
	/// <c>nTotalNum &gt; 0 且 nNum == 0</c>（会造成死循环）。
	/// </summary>
	internal static int GetBindGlobalVarParam(uint moduleId, int index, int queNum, ref ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST output)
	{
		const int Capacity = 128;
		ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO[] buffer =
			new ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO[Capacity];
		for (int i = 0; i < Capacity; i++)
		{
			buffer[i] = CreateEmptyBindInfo();
		}

		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		IList<byte[]> items;
		int total;
		bool alreadyPaged;
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（原厂 1050）：绑定表在服务端，分页由服务端按同一 index/queNum 口径切好再回传。
			if (!remote.TryGetBindGlobalVarParam(moduleId, index, queNum, out string payload, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			items = ParsePagedBindingPayload(payload, out total);
			if (items == null)
			{
				return Retryable;
			}
			alreadyPaged = true;
		}
		else
		{
			LogLocalFallback("GetBindGlobalVarParam");
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
			items = backend.GetParamBindings(moduleId, true);
			if (items == null)
			{
				return Retryable;
			}
			total = items.Count;
			alreadyPaged = false;
		}

		int copied = 0;
		int start = index < 0 ? 0 : index;
		int pageSize = queNum < 0 ? 0 : Math.Min(queNum, Capacity);
		for (int i = 0; i < items.Count && copied < Capacity; i++)
		{
			if (!alreadyPaged && (i < start || copied >= pageSize))
			{
				continue;
			}
			ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO item =
				BytesToStruct<ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO>(items[i]);
			// 结构体里的定长数组如果被写成 null，后续封送会抛异常，这里统一补成空表。
			buffer[copied] = item.strParamName == null ? CreateEmptyBindInfo() : item;
			if (buffer[copied].strParamName == null)
			{
				buffer[copied].strParamName = new byte[128];
			}
			copied++;
		}

		output.nTotalNum = (uint)total;
		output.nNum = (uint)copied;
		output.astBindGlobalVarList = buffer;
		output.nReserved = new uint[4];
		return Ok;
	}

	/// <summary>
	/// 解析服务端回传的分页绑定列表：<c>base64(总数|本页条数|base64(绑定项)…)</c>。
	/// 返回 null 表示载荷非法（调用方按可重试处理，不伪造空结果）。
	/// </summary>
	private static IList<byte[]> ParsePagedBindingPayload(string base64Payload, out int total)
	{
		total = 0;
		if (string.IsNullOrEmpty(base64Payload))
		{
			return null;
		}
		try
		{
			string text = Encoding.UTF8.GetString(Convert.FromBase64String(base64Payload));
			string[] fields = SevPlatformFrameCodec.SplitFields(text, '|');
			if (fields.Length < 2
				|| !int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out total)
				|| !int.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int count))
			{
				return null;
			}
			List<byte[]> items = new List<byte[]>(count);
			for (int i = 0; i < count && i + 2 < fields.Length; i++)
			{
				items.Add(fields[i + 2].Length == 0 ? null : Convert.FromBase64String(fields[i + 2]));
			}
			return items;
		}
		catch (FormatException)
		{
			return null;
		}
	}

	/// <summary>
	/// 服务端按分页口径回传绑定项：<c>base64(总数|本页条数|base64(绑定项)…)</c>。
	/// 绑定项字节是写入时客户端送来的原始结构字节，服务端不解包、原样回传。
	/// </summary>
	private static string ComposePagedBindingPayload(IList<byte[]> all, int index, int queNum)
	{
		int start = index < 0 ? 0 : index;
		int pageSize = queNum < 0 ? 0 : Math.Min(queNum, 128);
		StringBuilder tail = new StringBuilder();
		int copied = 0;
		for (int i = start; i < all.Count && copied < pageSize; i++)
		{
			byte[] item = all[i];
			tail.Append('|');
			tail.Append(item == null || item.Length == 0 ? string.Empty : Convert.ToBase64String(item));
			copied++;
		}
		string text = string.Concat(
			all.Count.ToString(CultureInfo.InvariantCulture),
			"|",
			copied.ToString(CultureInfo.InvariantCulture),
			tail.ToString());
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
	}

	/// <summary>构造一个字段已初始化的空绑定项（ByValArray 不能为 null，否则封送时抛异常）。</summary>
	internal static ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO CreateEmptyBindInfo()
	{
		return new ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO
		{
			strParamName = new byte[128],
			stBindValue = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODU_PARAM_INFO
			{
				strConstantValue = new byte[256],
				stVariableValue = new ImvsSdkDefine.IMVS_VARIABLE_VALUE_INFO
				{
					strIndexConstant = new byte[256],
					stIndexVariable = CreateEmptyModuleParamInfo(),
					stModuleParam = CreateEmptyModuleParamInfo()
				}
			}
		};
	}

	private static ImvsSdkDefine.IMVS_SUBSCRIBE_MODULE_PARAM_INFO CreateEmptyModuleParamInfo()
	{
		return new ImvsSdkDefine.IMVS_SUBSCRIBE_MODULE_PARAM_INFO
		{
			byParamName = new byte[128]
		};
	}

	/// <summary>绑定模块运行参数（原厂 IMVS_SetModuleParamBinding）。绑定表在平台服务端；同一「模块 + 参数名」按覆盖。</summary>
	internal static int SetModuleParamBinding(IntPtr pstModuParamInfo)
	{
		if (pstModuParamInfo == IntPtr.Zero)
		{
			return ParamInvalid;
		}
		ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST list =
			(ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST)Marshal.PtrToStructure(
				pstModuParamInfo, typeof(ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST));
		int count = (int)list.nNum;
		if (count < 0 || list.astBindModuVarList == null || count > list.astBindModuVarList.Length)
		{
			return ParamInvalid;
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（原厂 1116）：绑定项结构原样过界，服务端按同一字段解释。
			for (int i = 0; i < count; i++)
			{
				ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO item = list.astBindModuVarList[i];
				string paramName = ReadFixedUtf8(item.strParamName);
				if (string.IsNullOrEmpty(paramName))
				{
					return ParamInvalid;
				}
				if (!remote.TrySetParamBinding(false, item.nModuleId, paramName, StructToBytes(CloneBindInfo(item)), out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : ParamInvalid;
				}
			}
			return Ok;
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO item = list.astBindModuVarList[i];
			string paramName = ReadFixedUtf8(item.strParamName);
			if (string.IsNullOrEmpty(paramName))
			{
				return ParamInvalid;
			}
			if (!backend.SetParamBinding(false, item.nModuleId, paramName, StructToBytes(CloneBindInfo(item))))
			{
				return ParamInvalid;
			}
		}
		return Ok;
	}

	/// <summary>解绑模块运行参数（原厂 IMVS_DelModuleParamBinding）。解绑不存在的绑定视为成功。</summary>
	internal static int DelModuleParamBinding(ref ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO_LIST list)
	{
		int count = (int)list.nNum;
		if (count < 0 || list.astBindModuVarList == null || count > list.astBindModuVarList.Length)
		{
			return ParamInvalid;
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（原厂 1117）。
			for (int i = 0; i < count; i++)
			{
				string paramName = ReadFixedUtf8(list.astBindModuVarList[i].strParamName);
				if (string.IsNullOrEmpty(paramName))
				{
					continue;
				}
				if (!remote.TryDeleteParamBinding(false, list.astBindModuVarList[i].nModuleId, paramName, out int remoteCode)
					&& remoteCode != 0)
				{
					return remoteCode;
				}
			}
			return Ok;
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO item = list.astBindModuVarList[i];
			string paramName = ReadFixedUtf8(item.strParamName);
			if (string.IsNullOrEmpty(paramName))
			{
				continue;
			}
			backend.DeleteParamBinding(false, item.nModuleId, paramName);
		}
		return Ok;
	}

	/// <summary>
	/// 查询模块的参数绑定（原厂 IMVS_GetModuleParamBindingList）。
	/// 调用方一次取一页（<c>nIndex</c> 偏移 / <c>nQueNum</c> 页大小），
	/// <b>绝不允许</b>返回 <c>nTotalNum &gt; 0 且 nNum == 0</c>（会造成分页死循环）。
	/// </summary>
	internal static int GetModuleParamBindingList(uint moduleId, int index, int queNum, IntPtr pOutput)
	{
		if (pOutput == IntPtr.Zero)
		{
			return ParamInvalid;
		}
		const int Capacity = 128;
		ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO[] buffer = new ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO[Capacity];
		for (int i = 0; i < Capacity; i++)
		{
			buffer[i] = CreateEmptyModuleBindInfo();
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		IList<byte[]> items;
		int total;
		bool alreadyPaged;
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（原厂 1118）：绑定表在服务端，分页由服务端切好后回传。
			if (!remote.TryGetModuleParamBindingList(moduleId, index, queNum, out string payload, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			items = ParsePagedBindingPayload(payload, out total);
			if (items == null)
			{
				return Retryable;
			}
			alreadyPaged = true;
		}
		else
		{
			LogLocalFallback("GetModuleParamBindingList");
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
			items = backend.GetParamBindings(moduleId, false);
			if (items == null)
			{
				return Retryable;
			}
			total = items.Count;
			alreadyPaged = false;
		}

		int copied = 0;
		int startIndex = index < 0 ? 0 : index;
		int pageSize = queNum < 0 ? 0 : Math.Min(queNum, Capacity);
		for (int i = 0; i < items.Count && copied < Capacity; i++)
		{
			if (!alreadyPaged && (i < startIndex || copied >= pageSize))
			{
				continue;
			}
			ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO item =
				BytesToStruct<ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO>(items[i]);
			buffer[copied] = item.strParamName == null ? CreateEmptyModuleBindInfo() : item;
			copied++;
		}
		ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST output =
			new ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST
			{
				nTotalNum = (uint)total,
				nNum = (uint)copied,
				astBindModuVarList = buffer,
				nReserved = new uint[4]
			};
		Marshal.StructureToPtr(output, pOutput, false);
		return Ok;
	}

	/// <summary>构造一个字段已初始化的模块参数绑定项（ByValArray 不能为 null）。</summary>
	internal static ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO CreateEmptyModuleBindInfo()
	{
		return new ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO
		{
			strParamName = new byte[128],
			stBindValue = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODU_PARAM_INFO
			{
				strConstantValue = new byte[256],
				stVariableValue = new ImvsSdkDefine.IMVS_VARIABLE_VALUE_INFO
				{
					strIndexConstant = new byte[256],
					stIndexVariable = CreateEmptyModuleParamInfo(),
					stModuleParam = CreateEmptyModuleParamInfo()
				}
			}
		};
	}

	/// <summary>深拷贝绑定项：其中的定长字节字段是数组引用，复制时不能共用同一缓冲。</summary>
	private static ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO CloneBindInfo(ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO source)
	{
		ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO copy = CreateEmptyModuleBindInfo();
		copy.nModuleId = source.nModuleId;
		copy.eVarType = source.eVarType;
		copy.strParamName = CopyBytes(source.strParamName, 128);
		copy.stBindValue.eVarType = source.stBindValue.eVarType;
		copy.stBindValue.strConstantValue = CopyBytes(source.stBindValue.strConstantValue, 256);
		copy.stBindValue.stVariableValue.eIndexType = source.stBindValue.stVariableValue.eIndexType;
		copy.stBindValue.stVariableValue.strIndexConstant =
			CopyBytes(source.stBindValue.stVariableValue.strIndexConstant, 256);
		copy.stBindValue.stVariableValue.stModuleParam.nModuleId =
			source.stBindValue.stVariableValue.stModuleParam.nModuleId;
		copy.stBindValue.stVariableValue.stModuleParam.byParamName =
			CopyBytes(source.stBindValue.stVariableValue.stModuleParam.byParamName, 128);
		copy.stBindValue.stVariableValue.stIndexVariable.nModuleId =
			source.stBindValue.stVariableValue.stIndexVariable.nModuleId;
		copy.stBindValue.stVariableValue.stIndexVariable.byParamName =
			CopyBytes(source.stBindValue.stVariableValue.stIndexVariable.byParamName, 128);
		return copy;
	}

	private static byte[] CopyBytes(byte[] source, int length)
	{
		byte[] copy = new byte[length];
		if (source != null)
		{
			Array.Copy(source, copy, Math.Min(source.Length, length));
		}
		return copy;
	}

	/// <summary>0xE0000327 名称重复。</summary>
	internal const int NameDuplicated = unchecked((int)0xE0000327);

	/// <summary>0xE0000316 流程不存在。</summary>
	internal const int ProcessNotExist = unchecked((int)0xE0000316);

	/// <summary>
	/// 流程忙碌（结果分发未空闲），原厂删除流程的拒绝码
	/// （docs/07-工具逆向/native/ModuleFrame/03015_180108fc0_FUN_180108fc0.c:316）；
	/// 删除模块同样使用该码（03024_18010ad10_FUN_18010ad10.c:161）。
	/// </summary>
	internal const int ProcessBusy = unchecked((int)0xE0000300);

	/// <summary>
	/// 重命名模块（原厂 <c>CiMVSWorkJob::SetModuleDisplayName</c> →
	/// <c>FilterNodeManagerForSP::SetModuDisplayName</c>）。
	///
	/// 原厂会做重名校验（日志 <c>Module[%d] name[%s] duplicated</c>），因为托管层改名后
	/// 会按新名字重建连接索引（<c>SourceIndex&lt;name&gt;</c> / <c>TargetIndex&lt;name&gt;</c>），
	/// 同名会串连接。这里按「同一流程内模块名唯一」校验。
	/// </summary>
	internal static int SetModuleDisplayName(uint moduleId, string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return NameInvalid;
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：模块显示名由服务端登记（原厂 1018），客户端不再本地改名。
			try
			{
				if (!remote.SetModuleDisplayName(moduleId, name, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端设置模块显示名失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		uint processId = 0u;
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		bool hasProcess = backend.TryGetModuleProcessId(moduleId, out processId);
		List<uint> stale = null;
		lock (SyncRoot)
		{
			foreach (KeyValuePair<uint, string> pair in ModuleNames)
			{
				if (pair.Key == moduleId || !string.Equals(pair.Value, name, StringComparison.Ordinal))
				{
					continue;
				}
				// 删模块不会回调改名，旧名字会留在表里。若照旧算重名，同一个名字第二次使用
				// （删除后重建/重新导入再改名）会永远失败，所以先确认主人是否还在对象图里。
				if (!backend.TryGetModuleProcessId(pair.Key, out uint otherProcess))
				{
					(stale ??= new List<uint>()).Add(pair.Key);
					continue;
				}
				if (!hasProcess || otherProcess == processId)
				{
					return NameDuplicated;
				}
			}
			if (stale != null)
			{
				foreach (uint staleId in stale)
				{
					ModuleNames.Remove(staleId);
					ModuleProcesses.Remove(staleId);
				}
			}
			ModuleNames[moduleId] = name;
			if (hasProcess)
			{
				ModuleProcesses[moduleId] = processId;
			}
		}
		return Ok;
	}

	internal static int NextModuleId(out uint moduleId)
	{
		// 统一由对象图分配（原厂由服务端分配）；后端不可用时退到本地计数器。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.NextModuleId(out moduleId))
		{
			return Ok;
		}
		lock (SyncRoot)
		{
			moduleId = _nextModuleId++;
			return Ok;
		}
	}

	/// <summary>
	/// 创建模块：原厂由服务端分配模块 ID 并把模块登记到父对象下。
	/// 本产品的模块对象就是当前托管实例，登记由 <c>SevModule.AddModuleTo</c> 完成，
	/// 这里只负责分配 ID 并回填平台侧模块信息（名称/类型/GUID），供上层 <c>SevModule.Init</c> 使用。
	/// </summary>
	internal static int AddModule(ref ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO input, ref ImvsSdkDefine.IMVS_MODULE_INFO info)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：模块由服务端创建并分配 id（原厂 1020），客户端只回填服务端给的信息，
			// 对象由图由服务端广播的 2002 推送给客户端代理登记（同原厂 CSevObjectBase 的注册链）。
			if (!remote.AddOneModule(input, out uint remoteNodeId, out uint remoteModuleType,
					out string remoteName, out string remoteDisplayName, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			info.nNodeID = remoteNodeId;
			info.strDisplayName = Fill(remoteDisplayName, 256);
			info.strModuleName = Fill(remoteName, 64);
			info.nIsFatherLoop = 0u;
			info.nAlgorithmInitResult = 0u;
			info.nProcessID = input.nParentNodeType == 1u ? input.nParentNodeID : 0u;
			info.nModuleType = remoteModuleType;
			info.strModuleGUID = Fill(Guid.NewGuid().ToString("N"), 256);
			info.nReserved = new uint[4];
			return Ok;
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		// 原厂由服务端分配模块 id 并回填 IMVS_MODULE_INFO；客户端本地编号会与服务端分叉，
		// 导致后续按 id 拉节点树/取参数全部落空（E000000D 对象不存在）。
		uint id = 0u;
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryCreateModule(input.nParentNodeID, input.nParentNodeType,
				SunEyeVision.Util.StringUtil.UTF8GetString(input.strModuleDllName),
				SunEyeVision.Util.StringUtil.UTF8GetString(input.strDisplayName), out id, out string serverName))
		{
			return Retryable;
		}
		info.nNodeID = id;
		// 显示名以服务端为准（原厂由服务端在 IMVS_MODULE_INFO 里回填，例如默认流程「流程1」）。
		if (string.IsNullOrEmpty(serverName))
		{
			info.strDisplayName = CopyFixed(input.strDisplayName, 256);
		}
		else
		{
			info.strDisplayName = Fill(serverName, 256);
		}
		info.strModuleName = CopyFixed(input.strModuleDllName, 64);
		info.nIsFatherLoop = 0u;
		info.nAlgorithmInitResult = 0u;
		// 父节点是流程时可直接确定为所属流程；父节点是组时由上层按 Parent 链解析，这里不臆造。
		info.nProcessID = input.nParentNodeType == 1u ? input.nParentNodeID : 0u;
		// 普通工具模块的类型值（流程=1、组=20、局部变量=25 均已被消费方单独判定，普通模块为默认 0）。
		info.nModuleType = 0u;
		info.strModuleGUID = Fill(Guid.NewGuid().ToString("N"), 256);
		info.nReserved = new uint[4];
		// 原厂服务端把新登记的模块推给所有客户端（宏 2002 即 ParseModuleInfoRes 的输入，
		// 见 06060_1806c2b10）。模式 1 下本进程就是服务端，登记成功即广播；
		// 模式 0 没有对端，不产生推送。
		if (_server != null)
		{
			_server.Broadcast(2002u, BuildModuleInfoPayload(info));
		}
		return Ok;
	}

	/// <summary>
	/// 模块信息 → 原厂 2002 文本：<c>processID.nodeID.moduleName.displayName.moduleType.GUID.initResult</c>。
	/// 段落顺序与 <c>ParseModuleInfoRes</c> 的 sscanf 实参一一对应（同 <see cref="RaiseModuleInfoFromPush"/>）。
	/// </summary>
	private static string BuildModuleInfoPayload(ImvsSdkDefine.IMVS_MODULE_INFO info)
	{
		return string.Join(".",
			info.nProcessID.ToString(CultureInfo.InvariantCulture),
			info.nNodeID.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(info.strModuleName),
			SunEyeVision.Util.StringUtil.UTF8GetString(info.strDisplayName),
			info.nModuleType.ToString(CultureInfo.InvariantCulture),
			SunEyeVision.Util.StringUtil.UTF8GetString(info.strModuleGUID),
			info.nAlgorithmInitResult.ToString(CultureInfo.InvariantCulture));
	}

	/// <summary>界面参数不存在（原厂用该码让调用方返回 null，而不是当成错误）。</summary>
	internal const int ParamNotExist = -536870911;

	/// <summary>
	/// 0xE0000302 容器下没有该类型的关联模块。
	/// 调用方（<c>SevModuleSet.AddOrGetLocalVariableModule</c>）按该码返回 null，不当错误处理。
	/// </summary>
	internal const int ModuleNotRelated = unchecked((int)0xE0000302);

	/// <summary>
	/// 操作不支持（原厂 <c>0xE0000007</c>）。用于本产品明确不复刻的能力，
	/// 例如导出算法代码：缓冲内容由原厂 <c>ExportMVDCode.dll</c> 私有格式解析，本产品没有等价实现。
	/// </summary>
	internal const int NotSupported = -536870905;

	/// <summary>缓冲区不足（原厂 <c>0xE0000002</c>）：调用方按回写的实际长度重新分配后重试。</summary>
	internal const int BufferTooSmall = -536870910;

	/// <summary>读当前方案路径与密码（原厂 IMVS_GetSolutionPath）。</summary>
	internal static int GetSolutionPath(out string path, out string password)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		path = string.Empty;
		password = string.Empty;
		if (!backend.TryGetSolutionPath(out string currentPath, out string currentPassword))
		{
			return ParamNotExist;
		}
		path = currentPath ?? string.Empty;
		password = currentPassword ?? string.Empty;
		return Ok;
	}

	/// <summary>保存到当前方案路径（原厂 IMVS_LightSaveSolution）。</summary>
	internal static int LightSaveSolution()
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryLightSaveSolution() ? Ok : ParamNotExist;
	}

	/// <summary>读流程/组导出文件版本（原厂 IMVS_GetPrcVersion / IMVS_GetGroVersion）。</summary>
	internal static int GetFileVersion(string path, out string version)
	{
		version = null;
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetFileVersion(path, out string value))
		{
			return ParamNotExist;
		}
		version = value;
		return Ok;
	}

	/// <summary>全部模块列表（原厂 IMVS_GetAllModuleList）。</summary>
	internal static int GetAllModuleList(IntPtr buffer)
	{
		LogLocalFallback("GetAllModuleList");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (buffer == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		return backend.TryFillAllModuleList(buffer) ? Ok : ParamNotExist;
	}

	/// <summary>
	/// 给所有相机模块把 <c>CheckCameraOpened</c> 置为空串（原厂 <c>IMVS_PF_SetAllCameraCheckParam</c> →
	/// <c>CClientManager::PF_SetAllCameraCheckParam</c>，<c>04990_180630e10</c>）：
	/// 先 <c>SM_GetAllModuleList</c>，再只对模块名为 <c>GlobalCameraModule</c> / <c>CameraModule</c> 的
	/// 逐个 <c>SetParamValue(id, "CheckCameraOpened", …)</c>（<c>:65-70</c> 的两处 <c>strcmp</c> 判据）。
	/// 写入的常量 <c>DAT_180aab591</c> 解出来是空串（<c>iMVS-6000PlatformSDK.dll 0xaaa391</c>），
	/// 即「清掉已开相机校验标记」，不是置 1。内存申请失败按原厂返回 <c>0xE0000002</c>（<c>:24-29</c>）。
	/// </summary>
	internal static int SetAllCameraCheckParam(IntPtr handle)
	{
		LogLocalFallback("SetAllCameraCheckParam");
		if (handle == IntPtr.Zero || handle != _handle)
		{
			return unchecked((int)0xE0000006);
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		int listSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST));
		int infoSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_INFO));
		IntPtr buffer = IntPtr.Zero;
		try
		{
			try
			{
				buffer = Marshal.AllocHGlobal(listSize);
			}
			catch (OutOfMemoryException)
			{
				return unchecked((int)0xE0000002);
			}
			// 原厂只申请不清零，这里清零是为了让未写满的 nNum 不会带着上一次的残留值。
			Marshal.Copy(new byte[listSize], 0, buffer, listSize);
			if (!backend.TryFillAllModuleList(buffer))
			{
				return ParamNotExist;
			}
			int count = Marshal.ReadInt32(buffer);
			for (int i = 0; i < count; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_INFO info =
					Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_INFO>(buffer + 4 + (i * infoSize));
				string moduleName = ReadFixedName(info.strModuleName);
				if (moduleName != "GlobalCameraModule" && moduleName != "CameraModule")
				{
					continue;
				}
				if (!backend.SetParamValue(info.nNodeID, "CheckCameraOpened", string.Empty))
				{
					return Retryable;
				}
			}
			return Ok;
		}
		finally
		{
			if (buffer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(buffer);
			}
		}
	}

	/// <summary>按模块类型过滤的模块列表（原厂 IMVS_GetModuleListByType）。</summary>
	internal static int GetModuleListByType(uint moduleType, IntPtr buffer)
	{
		LogLocalFallback("GetModuleListByType");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (buffer == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		return backend.TryFillModuleListByType(moduleType, buffer) ? Ok : ParamNotExist;
	}

	/// <summary>全部流程列表（原厂 IMVS_GetAllProcessList）。客户端 <c>SevSolution.LoadProcedures</c> 靠它重建方案根节点。</summary>
	internal static int GetAllProcessList(IntPtr buffer)
	{
		if (buffer == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（全链路对照 P0 域 2）：流程表由服务端持有（1035）。
			if (!remote.TryGetProcessList(out string processBase64, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			FillProcessListFromRemote(processBase64, buffer);
			return Ok;
		}
		LogLocalFallback("GetAllProcessList");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryFillProcessList(buffer) ? Ok : ParamNotExist;
	}

	/// <summary>把 1035 应答（base64(id:name;…)）打包进 IMVS_PROCESS_INFO_LIST 缓冲（客户端侧）。</summary>
	private static void FillProcessListFromRemote(string base64Payload, IntPtr buffer)
	{
		string text = string.IsNullOrEmpty(base64Payload)
			? string.Empty
			: Encoding.UTF8.GetString(Convert.FromBase64String(base64Payload));
		List<(uint Id, string Name)> entries = new List<(uint Id, string Name)>();
		foreach (string item in text.Split(';', StringSplitOptions.RemoveEmptyEntries))
		{
			int colon = item.IndexOf(':');
			if (colon <= 0)
			{
				continue;
			}
			if (uint.TryParse(item.Substring(0, colon), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint id))
			{
				entries.Add((id, item.Substring(colon + 1)));
			}
		}
		int max = 1000; // 原厂流程上限（SevCorePlatformBackend.MaxProcessCount 同值；缓冲按此上限分配）
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST list = new ImvsSdkDefine.IMVS_PROCESS_INFO_LIST
		{
			nNum = (uint)Math.Min(entries.Count, max),
			astProcessInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO[max],
			nReserved = new uint[4]
		};
		for (int i = 0; i < list.nNum; i++)
		{
			list.astProcessInfo[i] = new ImvsSdkDefine.IMVS_PROCESS_INFO
			{
				nProcID = entries[i].Id,
				strProcName = Fill(entries[i].Name, 64),
				nModuleType = 1u,
				strProcGUID = Fill(string.Empty, 256),
				nInitErrorCode = 0,
				nReserved = new uint[4]
			};
		}
		Marshal.StructureToPtr(list, buffer, false);
	}

	/// <summary>可执行流程列表（原厂 IMVS_GetAllExecutableProcedure）。</summary>
	internal static int GetAllExecutableProcedure(IntPtr buffer)
	{
		LogLocalFallback("GetAllExecutableProcedure");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (buffer == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		return backend.TryFillExecutableProcessList(buffer) ? Ok : ParamNotExist;
	}

	/// <summary>按端口名写模块输入值（原厂 IMVS_SetInputInt / SetInputFloat / SetInputString）。</summary>
	internal static int SetModuleInputValues(uint moduleId, string name, object[] values)
	{
		LogLocalFallback("SetModuleInputValues");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (string.IsNullOrEmpty(name))
		{
			return ParamNotExist;
		}
		return backend.SetModuleInputValues(moduleId, name, values) ? Ok : ParamNotExist;
	}

	/// <summary>界面参数是否存在；存在返回 <see cref="Ok"/>。</summary>
	internal static int CheckUIParamExist(uint moduleId, string key)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：同 GetUIParamValue——按对象取全部后本地判断键存在（原厂 1145 亦走按对象族）。
			if (!remote.UiParam(0, moduleId, key, null, out string remoteAll, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : ParamNotExist;
			}
			return DeserializeUiParamPairs(remoteAll)
				.Any(pair => string.Equals(pair.Key, key, StringComparison.Ordinal))
				? Ok
				: ParamNotExist;
		}
		LogLocalFallback("CheckUIParamExist");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryGetUIParam(moduleId, key, out _) ? Ok : ParamNotExist;
	}

	/// <summary>读界面参数：成功时在非托管堆上分配字节块并写回指针，由调用方经 ReleaseDynamicMemory 释放。</summary>
	internal static int GetUIParamValue(uint moduleId, string key, ref IntPtr pData, ref uint nDataLen)
	{
		pData = IntPtr.Zero;
		nDataLen = 0u;
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		byte[] value;
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（P0 域 3）：原厂 1060 单键读服务端空实现（02119 case 0x424 回操作不支持），
			// 真实读走 1061 按对象取全部 → 客户端按键取值。
			if (!remote.UiParam(1, moduleId, key, null, out string remoteAll, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : ParamNotExist;
			}
			List<KeyValuePair<string, byte[]>> pairs = DeserializeUiParamPairs(remoteAll);
			KeyValuePair<string, byte[]> hit = pairs.FirstOrDefault(pair => string.Equals(pair.Key, key, StringComparison.Ordinal));
			if (hit.Key == null)
			{
				return ParamNotExist;
			}
			value = hit.Value ?? Array.Empty<byte>();
		}
		else
		{
			LogLocalFallback("GetUIParamValue");
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
			if (!backend.TryGetUIParam(moduleId, key, out value) || value == null)
			{
				return ParamNotExist;
			}
		}
		IntPtr buffer = Marshal.AllocHGlobal(value.Length == 0 ? 1 : value.Length);
		if (value.Length > 0)
		{
			Marshal.Copy(value, 0, buffer, value.Length);
		}
		pData = buffer;
		nDataLen = (uint)value.Length;
		return Ok;
	}

	internal static int SetUIParamValue(uint moduleId, string key, IntPtr pData, uint nDataLen)
	{
		byte[] value = new byte[nDataLen];
		if (nDataLen != 0 && pData != IntPtr.Zero)
		{
			Marshal.Copy(pData, value, 0, (int)nDataLen);
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（全链路对照 P0 域 3）：界面参数写入服务端（1037 op=2）。
			if (!remote.UiParam(2, moduleId, key, Convert.ToBase64String(value), out _, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			return Ok;
		}
		LogLocalFallback("SetUIParamValue");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetUIParam(moduleId, key, value) ? Ok : Retryable;
	}

	internal static int DeleteUIParam(uint moduleId, string key, uint nBlurDelete)
	{
		if (nBlurDelete != 0)
		{
			// 原厂该参数表示「模糊删除」，但当前代码库没有任何调用方使用非 0 值，
			// 也没有可核对的原厂行为证据；按报错优先处理，不猜匹配规则。
			throw new NotSupportedException("界面参数模糊删除尚未实现（缺少原厂证据）");
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（1037 op=3）。
			return remote.UiParam(3, moduleId, key, null, out _, out int remoteCode)
				? Ok
				: (remoteCode != 0 ? remoteCode : Retryable);
		}
		LogLocalFallback("DeleteUIParam");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.DeleteUIParam(moduleId, key) ? Ok : Retryable;
	}

	internal static int ClearUIParams(uint moduleId)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：界面参数表在服务端，清空必须落到服务端（原厂 SM_DeleteAllUIParamValue 1079）。
			// 只清本地副本会让服务端残留旧条目，重开方案时又被回灌。
			try
			{
				if (remote.DeleteAllUiParamValue(moduleId, out int remoteCode))
				{
					return Ok;
				}
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端清空界面参数失败：{ex.Message}");
				return Retryable;
			}
		}
		LogLocalFallback("ClearUIParams");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.ClearUIParams(moduleId) ? Ok : Retryable;
	}

	/// <summary>
	/// 恢复模块算法参数为声明默认值（原厂 <c>IMVS_SetDefaultParamList</c> 1049）。
	/// 模式 2 时参数表在服务端，必须经服务端重置；本地回退只服务单进程形态。
	/// </summary>
	internal static int ResetModuleParams(uint moduleId)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			try
			{
				if (remote.SetDefaultParamList(moduleId, out int remoteCode))
				{
					return Ok;
				}
				return remoteCode != 0 ? remoteCode : ParamNotExist;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端恢复默认参数失败：{ex.Message}");
				return Retryable;
			}
		}
		LogLocalFallback("ResetModuleParams");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryResetModuleParams(moduleId) ? Ok : ParamNotExist;
	}

	/// <summary>
	/// 组 IO 上报模式的客户端镜像：原厂 Set 走 1167 落服务端，Get 的原生命令号未取得，
	/// 跨进程读取按镜像回答（与 1036 连跑间隔同一做法），保证配置界面设完能读回自己设的值。
	/// </summary>
	private static readonly Dictionary<uint, List<KeyValuePair<string, uint>>> GroupIoReportModeMirror =
		new Dictionary<uint, List<KeyValuePair<string, uint>>>();

	/// <summary>写组 IO 上报模式（原厂 <c>IMVS_SetGroupIOReportMode</c> 1167）：按参数名逐项，整组替换。</summary>
	internal static int SetGroupIoReportModes(uint groupId, IReadOnlyList<KeyValuePair<string, uint>> modes)
	{
		if (groupId == 0u || modes == null)
		{
			return ParamNotExist;
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			try
			{
				if (!remote.SetGroupIoReportModes(groupId, modes, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端写组 IO 上报模式失败：{ex.Message}");
				return Retryable;
			}
		}
		else
		{
			LogLocalFallback("SetGroupIoReportModes");
			if (!SevPlatformHostBackend.Engine.SetGroupIoReportModes(groupId, modes))
			{
				return ParamNotExist;
			}
		}
		lock (SyncRoot)
		{
			GroupIoReportModeMirror[groupId] = new List<KeyValuePair<string, uint>>(modes);
		}
		return Ok;
	}

	/// <summary>读组 IO 上报模式：先取客户端镜像，没有时问后端（服务端自身/单进程）。</summary>
	internal static IReadOnlyList<KeyValuePair<string, uint>> GetGroupIoReportModes(uint groupId)
	{
		lock (SyncRoot)
		{
			if (GroupIoReportModeMirror.TryGetValue(groupId, out List<KeyValuePair<string, uint>> mirrored))
			{
				return mirrored;
			}
		}
		return SevPlatformHostBackend.Engine.GetGroupIoReportModes(groupId);
	}

	/// <summary>
	/// 复制模块参数（原厂 <c>IMVS_CopyModuleParam</c> 1040 / <c>IMVS_CopyModuleAlgParam</c> 1045）。
	/// 模式 2 时参数表在服务端，复制必须由服务端执行；客户端本地复制只是投影副本。
	/// </summary>
	internal static int CopyModuleParams(uint sourceId, uint destId, bool algorithmOnly)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			try
			{
				if (remote.CopyModuleParam(sourceId, destId, algorithmOnly, out int remoteCode))
				{
					return Ok;
				}
				return remoteCode != 0 ? remoteCode : ParamNotExist;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端复制模块参数失败：{ex.Message}");
				return Retryable;
			}
		}
		LogLocalFallback("CopyModuleParams");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryCopyModuleParams(sourceId, destId, algorithmOnly) ? Ok : ParamNotExist;
	}

	/// <summary>
	/// 读流程运行参数（停止 NG 动作，原厂 <c>IMVS_GetProcRunParam</c> 1056）。
	/// 模式 2 时流程参数在服务端，经 1056 读远端。
	/// </summary>
	internal static int GetProcRunParam(uint processId, ref uint stopAction)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			try
			{
				if (!remote.TryGetProcRunParam(processId, out uint remoteStopAction, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : ParamNotExist;
				}
				stopAction = remoteStopAction;
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端读流程运行参数失败：{ex.Message}");
				return Retryable;
			}
		}
		LogLocalFallback("GetProcRunParam");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetProcStopOnNg(processId, out uint stopOnNg))
		{
			return ParamNotExist;
		}
		stopAction = stopOnNg;
		return Ok;
	}

	/// <summary>
	/// 读模块运行参数：把值以 UTF8 写入调用方提供的缓冲（原厂语义），参数不存在时返回
	/// <see cref="ParamNotExist"/>，由调用方决定是否抛出。
	/// </summary>
	internal static int GetParamValue(uint moduleId, string name, uint bufferSize, IntPtr buffer)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：参数表在服务端，读值经 1016 Get 往返（原厂 SM_GetParamValue）。
			try
			{
				if (!remote.TryGetParamValue(moduleId, name, bufferSize, out string remoteValue, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : ParamNotExist;
				}
				return CopyOut(remoteValue, bufferSize, buffer);
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端读参数失败：{ex.Message}");
				return Retryable;
			}
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		string value;
		if (!backend.TryGetParamValue(moduleId, name, out value) || value == null)
		{
			return ParamNotExist;
		}
		return CopyOut(value, bufferSize, buffer);
	}

	/// <summary>把参数值以 UTF8 写入调用方缓冲（不足补 0，超长截断）。</summary>
	private static int CopyOut(string value, uint bufferSize, IntPtr buffer)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		int copy = Math.Min(bytes.Length, (int)bufferSize - 1);
		if (buffer != IntPtr.Zero && bufferSize > 0)
		{
			if (copy > 0)
			{
				Marshal.Copy(bytes, 0, buffer, copy);
			}
			// 空串也必须写结尾 0：调用方按 C 字符串读取缓冲，不写终止符会把未初始化字节当值
			// （实测空 AllItemsId 读回残留 '`'，通信页新增行时 int.Parse 失败）。
			Marshal.WriteByte(buffer, copy, 0);
		}
		return Ok;
	}

	internal static int SetParamValue(uint moduleId, string name, string value)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：参数表与服务端模块实例在服务端，写值经 1016 Set 往返（原厂 SM_SetParamValue），
			// 由服务端解释业务含义（如图像源 AddImage 回写图片列表）。
			try
			{
				if (remote.SetParamValue(moduleId, name, value, out int remoteCode))
				{
					return Ok;
				}
				// 失败只在异常路径记一次：带模块/参数名与错误码，否则界面只显示错误码无法定位。
				LogHelper.Error($"参数写入被服务端拒绝：模块={moduleId} 参数={name} 值={value} 码=0x{remoteCode:X8}");
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端写参数失败：{ex.Message}");
				return Retryable;
			}
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetParamValue(moduleId, name, value) ? Ok : Retryable;
	}

	internal static int SetBinaryParam(uint moduleId, ref ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO info)
	{
		string name = ReadFixedName(info.strName);
		byte[] data = new byte[info.nBinaryLenth];
		if (info.nBinaryLenth != 0 && info.pBinaryData != IntPtr.Zero)
		{
			Marshal.Copy(info.pBinaryData, data, 0, (int)info.nBinaryLenth);
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：二进制参数由服务端写引擎参数表（原厂 3026，证据见
			// SevPlatformClient.CommandSetBinaryData 注释链）。
			try
			{
				if (!remote.SetBinaryData(moduleId, name, data, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端写二进制参数失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetBinaryParam(moduleId, name, data) ? Ok : Retryable;
	}

	/// <summary>非托管 IMVS_MODULE_CONNECT_INFO_LIST_EX 的托管镜像（原类型指针字段为 private）。</summary>
	[StructLayout(LayoutKind.Sequential)]
	private struct ConnectInfoListHeader
	{
		public int nNum;
		public IntPtr pModuleConnectInfo;
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	/// <summary>
	/// 登记模块连接边（原厂 <c>IMVS_ConnectOneModule</c>）。
	/// 原厂连接拓扑由平台服务端维护，客户端不留副本，查询一律回到服务端。
	/// </summary>
	internal static int ConnectModules(uint preModuleId, uint nextModuleId)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：连接边由服务端拓扑维护（原厂 1005）。
			try
			{
				if (!remote.ConnectOneModule(preModuleId, nextModuleId, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端连接模块失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.ConnectModules(preModuleId, nextModuleId) ? Ok : ParamNotExist;
	}

	internal static int DisconnectModules(uint preModuleId, uint nextModuleId)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：连接边由服务端拓扑维护（原厂 1006）。
			try
			{
				if (!remote.DisconnectOneModule(preModuleId, nextModuleId, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端断开模块失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.DisconnectModules(preModuleId, nextModuleId) ? Ok : ParamNotExist;
	}

	/// <summary>
	/// 在指定流程下新建模块（原厂 <c>IMVS_AddOneModuleWithProcId</c> → 命令 1019，
	/// 报文 <c>"%d-%s-%u"</c> = (1019, 模块名, 流程 ID)，<c>05824_18066fe80:28</c>）。
	/// 原厂入口断言模块名非空、流程 ID &gt; 0；模块信息由服务端广播 2002 推给客户端。
	/// </summary>
	internal static int AddModuleWithProcessId(uint processId, string moduleName)
	{
		if (string.IsNullOrEmpty(moduleName) || processId == 0u)
		{
			return ParamInvalid;
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			try
			{
				if (!remote.AddOneModuleWithProcId(moduleName, processId, out uint remoteNodeId, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				LastCreatedNodeId = remoteNodeId;
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端按流程新建模块失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryAddModule(processId, moduleName, out uint _) ? Ok : ParamNotExist;
	}

	/// <summary>
	/// 批量查询模块连接关系：按请求的模块 ID 逐个填前置/后置列表。
	/// 调用方会读取返回的非托管结构并在读完后调用 IMVS_ReleaseDynamicMemory 释放，
	/// 因此这里用 Marshal.AllocHGlobal 分配（不能指向托管内存）。
	/// </summary>
	/// <summary>流程第一层模块的连接信息（原厂 IMVS_GetFirstLayerModuleConnect）。</summary>
	internal static int GetFirstLayerModuleConnect(uint processId, uint objectType, ref IntPtr connectInfoList)
	{
		connectInfoList = IntPtr.Zero;
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 1064 首层连线（原厂 SM_GetFirstLayerModuleConnect，报文 "%d-%u-%u"）：服务端按对象解析直属模块。
			if (!remote.TryGetFirstLayerModuleConnects(processId, objectType, out string edgeBase64, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			FillConnectsFromRemote(edgeBase64, out connectInfoList);
			return Ok;
		}
		LogLocalFallback("GetFirstLayerModuleConnect");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		uint[] ids = backend.GetFirstLayerModuleIds(processId);
		if (ids == null)
		{
			return ParamNotExist;
		}
		ImvsSdkDefine.IMVS_MODULE_ID_LIST moduleIds = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			nNum = Math.Min(ids.Length, 2064),
			anModuleId = new uint[2064],
			nReserved = new uint[4]
		};
		for (int i = 0; i < moduleIds.nNum; i++)
		{
			moduleIds.anModuleId[i] = ids[i];
		}
		return GetMultiModuleConnect(ref moduleIds, ref connectInfoList);
	}


	/// <summary>流程第一层模块的连线（原厂 IMVS_GetFirstLayerModuleConnect）。</summary>
	/// <summary>流程第一层模块的订阅信息（原厂 IMVS_GetFirstLayerModuleSubscribe）。</summary>
	internal static int GetFirstLayerModuleSubscribe(uint processId, uint objectType, ref IntPtr subscribeInfoList)
	{
		subscribeInfoList = IntPtr.Zero;
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 1065 首层订阅（原厂 SM_GetFirstLayerModuleSubscribe，报文 "%d-%u-%u"）：服务端按对象解析直属模块。
			if (!remote.TryGetFirstLayerModuleSubscribes(processId, objectType, out string subBase64, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			IList<SevResultSubscribe> remoteSubs = DeserializeSubscriptions(subBase64);
			MarshalSubscribeList(remoteSubs, ref subscribeInfoList);
			return Ok;
		}
		LogLocalFallback("GetFirstLayerModuleSubscribe");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		uint[] ids = backend.GetFirstLayerModuleIds(processId);
		if (ids == null)
		{
			return ParamNotExist;
		}
		ImvsSdkDefine.IMVS_MODULE_ID_LIST moduleIds = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			nNum = Math.Min(ids.Length, 2064),
			anModuleId = new uint[2064],
			nReserved = new uint[4]
		};
		for (int i = 0; i < moduleIds.nNum; i++)
		{
			moduleIds.anModuleId[i] = ids[i];
		}
		return GetMultiModuleSubscribe(ref moduleIds, ref subscribeInfoList);
	}

	/// <summary>
	/// 批量查询订阅（原厂 <c>IMVS_GetMultiModuleSubscribe</c>）。
	/// 原厂订阅表在平台服务端；这里向服务端查询后按原厂结构体回填，客户端不再保留本地订阅副本。
	/// </summary>
	internal static int GetMultiModuleSubscribe(ref ImvsSdkDefine.IMVS_MODULE_ID_LIST moduleIds, ref IntPtr subscribeInfoList)
	{
		subscribeInfoList = IntPtr.Zero;
		int count = Math.Max(moduleIds.nNum, 0);
		if (count == 0)
		{
			return Ok;
		}
		uint[] ids = new uint[count];
		for (int i = 0; i < count; i++)
		{
			ids[i] = moduleIds.anModuleId[i];
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		IList<SevResultSubscribe> subscriptions;
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（T11b）：订阅表由服务端持有——客户端 LoadModuleRelateIO 建立端口关联
			// 依赖本查询；查本地空表会让全部必填端口 RelateIO 为 null，节点全部「未就绪」红框。
			// 载荷 = 模块 ID 逗号串；应答 OK-<base64>（订阅项序列化，格式见 SerializeSubscriptions）。
			string idPayload = string.Join(",", ids.Select(id => id.ToString(CultureInfo.InvariantCulture)));
			string body = remote.Request(SevPlatformClient.CommandGetSubscriptions, idPayload);
			if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
			{
				return remoteCode;
			}
			if (body == null || !body.StartsWith("OK", StringComparison.Ordinal))
			{
				return Fail(Retryable);
			}
			string base64 = body.Length > 3 ? body.Substring(3) : string.Empty;
			subscriptions = DeserializeSubscriptions(base64);
		}
		else
		{
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
			subscriptions = backend.GetResultSubscriptions(ids);
		}
		if (subscriptions == null)
		{
			return Retryable;
		}
		MarshalSubscribeList(subscriptions, ref subscribeInfoList);
		return Ok;
	}

	/// <summary>订阅项序列化（1033 应答载荷）：每项 8 段以  分隔，项间 ，整体 base64。</summary>
	internal static string SerializeSubscriptions(IList<SevResultSubscribe> subscriptions)
	{
		StringBuilder text = new StringBuilder();
		foreach (SevResultSubscribe subscription in subscriptions)
		{
			if (text.Length > 0)
			{
				text.Append('');
			}
			text.Append(string.Join("",
				subscription.SubModuleId.ToString(CultureInfo.InvariantCulture),
				subscription.SubInput ?? string.Empty,
				subscription.PubModuleId.ToString(CultureInfo.InvariantCulture),
				subscription.PubOutput ?? string.Empty,
				subscription.IsPubConstant.ToString(CultureInfo.InvariantCulture),
				subscription.IndexModuleId.ToString(CultureInfo.InvariantCulture),
				subscription.Index ?? string.Empty,
				subscription.IsIndexConstant.ToString(CultureInfo.InvariantCulture)));
		}
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(text.ToString()));
	}

	/// <summary>订阅项序列化的逆操作（模式 2 客户端侧）。</summary>
	internal static List<SevResultSubscribe> DeserializeSubscriptions(string base64)
	{
		List<SevResultSubscribe> result = new List<SevResultSubscribe>();
		if (string.IsNullOrEmpty(base64))
		{
			return result;
		}
		string text = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
		foreach (string item in text.Split(''))
		{
			if (item.Length == 0)
			{
				continue;
			}
			string[] f = item.Split('');
			if (f.Length < 8
				|| !uint.TryParse(f[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint subModuleId)
				|| !uint.TryParse(f[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint pubModuleId)
				|| !uint.TryParse(f[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint isPubConstant)
				|| !uint.TryParse(f[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint indexModuleId)
				|| !uint.TryParse(f[7], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint isIndexConstant))
			{
				throw new InvalidDataException($"订阅表应答字段不符：{item}");
			}
			result.Add(new SevResultSubscribe
			{
				SubModuleId = subModuleId,
				SubInput = f[1],
				PubModuleId = pubModuleId,
				PubOutput = f[3],
				IsPubConstant = isPubConstant,
				IndexModuleId = indexModuleId,
				Index = f[6],
				IsIndexConstant = isIndexConstant
			});
		}
		return result;
	}

	/// <summary>把订阅列表按原厂 <c>IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex</c> 布局写入非托管内存（调用方负责释放）。</summary>
	private static void MarshalSubscribeList(IList<SevResultSubscribe> subscriptions, ref IntPtr subscribeInfoList)
	{
		int count = subscriptions.Count;
		ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex header =
			new ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex
			{
				nNum = count,
				nReserved = new uint[4]
			};
		IntPtr items = IntPtr.Zero;
		if (count > 0)
		{
			int itemSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>();
			items = Marshal.AllocHGlobal(itemSize * count);
			for (int i = 0; i < count; i++)
			{
				Marshal.StructureToPtr(ToSubscribeStruct(subscriptions[i]), IntPtr.Add(items, i * itemSize), false);
			}
		}
		int headerSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex>();
		IntPtr buffer = Marshal.AllocHGlobal(headerSize);
		Marshal.StructureToPtr(header, buffer, false);
		// pSubscribeInfo 是 internal 字段，按偏移写入数组指针。
		int offset = Marshal.OffsetOf(
			typeof(ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex), "pSubscribeInfo").ToInt32();
		Marshal.WriteIntPtr(buffer, offset, items);
		subscribeInfoList = buffer;
	}

	private static SevResultSubscribe ToSubscribeModel(ImvsSdkDefine.IMVS_SUBSCRIBE_INFO info)
	{
		return new SevResultSubscribe
		{
			SubModuleId = info.nSubModuleID,
			SubInput = StringUtil.UTF8GetString(info.strSubInput),
			PubModuleId = info.nPubModuleID,
			PubOutput = StringUtil.UTF8GetString(info.strPubOutput),
			IsPubConstant = info.nIsPubConstant,
			IndexModuleId = info.nIndexModuleID,
			Index = StringUtil.UTF8GetString(info.strIndex),
			IsIndexConstant = info.nIsIndexConstant
		};
	}

	private static ImvsSdkDefine.IMVS_SUBSCRIBE_INFO ToSubscribeStruct(SevResultSubscribe item)
	{
		return new ImvsSdkDefine.IMVS_SUBSCRIBE_INFO
		{
			nSubModuleID = item.SubModuleId,
			strSubInput = StringUtil.UTF8GetFixLenBytes(item.SubInput ?? string.Empty, 256),
			nPubModuleID = item.PubModuleId,
			strPubOutput = StringUtil.UTF8GetFixLenBytes(item.PubOutput ?? string.Empty, 256),
			nIsPubConstant = item.IsPubConstant,
			nIndexModuleID = item.IndexModuleId,
			strIndex = StringUtil.UTF8GetFixLenBytes(item.Index ?? string.Empty, 256),
			nIsIndexConstant = item.IsIndexConstant,
			nReserved = new uint[4]
		};
	}

	internal static int GetMultiModuleConnect(ref ImvsSdkDefine.IMVS_MODULE_ID_LIST moduleIds, ref IntPtr connectInfoList)
	{
		int count = Math.Max(moduleIds.nNum, 0);
		if (count == 0)
		{
			connectInfoList = IntPtr.Zero;
			return Ok;
		}
		uint[] ids = new uint[count];
		for (int i = 0; i < count; i++)
		{
			ids[i] = moduleIds.anModuleId[i];
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		IList<(uint PreModuleId, uint NextModuleId)> edges;
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（全链路对照 P0 域 2）：连线表在服务端（1036）。
			string idPayload = string.Join(",", ids.Select(id => id.ToString(CultureInfo.InvariantCulture)));
			if (!remote.TryGetModuleConnects(idPayload, out string edgeBase64, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			edges = ParseConnectsFromRemote(edgeBase64);
		}
		else
		{
			LogLocalFallback("GetMultiModuleConnect");
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
			edges = backend.GetModuleConnects(ids);
		}
		if (edges == null)
		{
			return Retryable;
		}
		Dictionary<uint, List<uint>> nexts = new Dictionary<uint, List<uint>>();
		Dictionary<uint, List<uint>> pres = new Dictionary<uint, List<uint>>();
		foreach ((uint pre, uint next) in edges)
		{
			if (!nexts.TryGetValue(pre, out List<uint> nextList))
			{
				nextList = new List<uint>();
				nexts[pre] = nextList;
			}
			if (!nextList.Contains(next))
			{
				nextList.Add(next);
			}
			if (!pres.TryGetValue(next, out List<uint> preList))
			{
				preList = new List<uint>();
				pres[next] = preList;
			}
			if (!preList.Contains(pre))
			{
				preList.Add(pre);
			}
		}

		int itemSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO>();
		IntPtr items = Marshal.AllocHGlobal(itemSize * count);
		for (int i = 0; i < count; i++)
		{
			uint id = moduleIds.anModuleId[i];
			List<uint> nextList = nexts.TryGetValue(id, out List<uint> n) ? n : new List<uint>();
			List<uint> preList = pres.TryGetValue(id, out List<uint> p) ? p : new List<uint>();
			ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO info = new ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO
			{
				nModuleId = (int)id,
				nNextModuNum = nextList.Count,
				anNextModuleId = new uint[2064],
				nPreModuNum = preList.Count,
				anPreModuleId = new uint[2064]
			};
			for (int n2 = 0; n2 < nextList.Count && n2 < 2064; n2++)
			{
				info.anNextModuleId[n2] = nextList[n2];
			}
			for (int p2 = 0; p2 < preList.Count && p2 < 2064; p2++)
			{
				info.anPreModuleId[p2] = preList[p2];
			}
			Marshal.StructureToPtr(info, IntPtr.Add(items, i * itemSize), false);
		}

		ConnectInfoListHeader header = new ConnectInfoListHeader
		{
			nNum = count,
			pModuleConnectInfo = items,
			nReserved = new uint[4]
		};
		IntPtr headerPtr = Marshal.AllocHGlobal(Marshal.SizeOf<ConnectInfoListHeader>());
		Marshal.StructureToPtr(header, headerPtr, false);
		connectInfoList = headerPtr;
		return Ok;
	}

	/// <summary>
	/// 批量查询模块加载状态：按传入的模块 ID 列表逐个填「已加载、可回传结果」，
	/// 供节点状态条、连线可连接性判断与「输入源」枚举使用。
	/// 调用方已按 IMVS_MODULE_STATE_LIST 尺寸分配好非托管缓冲，这里只负责填充。
	/// </summary>
	internal static int FillMultiObjectLoadState(ref ImvsSdkDefine.IMVS_MODULE_ID_LIST moduleIds, IntPtr pstModuStateInfo)
	{
		if (pstModuStateInfo == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		int count = Math.Max(moduleIds.nNum, 0);
		uint[] ids = new uint[count];
		for (int i = 0; i < count; i++)
		{
			ids[i] = moduleIds.anModuleId[i];
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（原厂 1142）：使能/禁用状态在服务端，客户端本地镜像里的标记不可信。
			try
			{
				string idPayload = string.Join(",", ids.Select(id => id.ToString(CultureInfo.InvariantCulture)));
				if (!remote.TryGetMultiObjectLoadState(idPayload, out string stateBase64, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : ParamNotExist;
				}
				string text = stateBase64.Length == 0
					? string.Empty
					: Encoding.UTF8.GetString(Convert.FromBase64String(stateBase64));
				ImvsSdkDefine.IMVS_MODULE_STATE_LIST remoteList = new ImvsSdkDefine.IMVS_MODULE_STATE_LIST
				{
					nNum = count,
					astModuState = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO[2064],
					nReserved = new uint[4]
				};
				int filled = 0;
				foreach (string entry in text.Split(';', StringSplitOptions.RemoveEmptyEntries))
				{
					string[] parts = entry.Split(',');
					if (parts.Length < 3
						|| !uint.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint stateId)
						|| !uint.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint stateEnable)
						|| !uint.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint stateCallback)
						|| filled >= count)
					{
						continue;
					}
					remoteList.astModuState[filled] = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO
					{
						nModuleId = stateId,
						nEnable = stateEnable,
						nCallback = stateCallback
					};
					filled++;
				}
				remoteList.nNum = filled;
				Marshal.StructureToPtr(remoteList, pstModuStateInfo, false);
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端批量读模块状态失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryFillModuleStateList(ids, pstModuStateInfo) ? Ok : ParamNotExist;
	}

	/// <summary>
	/// 取某对象的全部界面参数（原厂 <c>IMVS_GetUIParamValueByObject</c>）。
	/// 整块分配：header + 项数组 + 数据区在同一块里，调用方只需按顶层指针释放一次。
	/// </summary>
	internal static int GetUIParamValueByObject(uint objectId, ref IntPtr paramInfoList)
	{
		paramInfoList = IntPtr.Zero;
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		IList<KeyValuePair<string, byte[]>> values;
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（全链路对照 P0 域 3，参数页批量读）：1037 op=4，应答 OK-<base64 键值对序列化>。
			if (!remote.UiParam(4, objectId, string.Empty, null, out string remoteBase64, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : ParamNotExist;
			}
			values = DeserializeUiParamPairs(remoteBase64);
		}
		else
		{
			LogLocalFallback("GetUIParamValueByObject");
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
			values = backend.GetUiParams(objectId);
		}
		if (values == null)
		{
			return ParamNotExist;
		}
		return PackUiParamList(values, ref paramInfoList);
	}

	/// <summary>
	/// 按模块列表与参数名查询界面参数（原厂 <c>IMVS_FuzzyQueryUIParamValue</c>）。
	/// <paramref name="fuzzy"/> 为 true 时按包含匹配，否则按名称相等匹配。
	/// </summary>
	internal static int FuzzyQueryUIParamValue(ref ImvsSdkDefine.IMVS_MODULE_ID_LIST moduleIds,
		string paramName, bool fuzzy, ref IntPtr paramInfoList)
	{
		paramInfoList = IntPtr.Zero;
		int count = Math.Max(moduleIds.nNum, 0);
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（参数页批量查询）：1037 op=5，载荷「id,id,…参数名模糊标志」，应答键值对序列化。
			List<string> idTexts = new List<string>(count);
			for (int i = 0; i < count && i < 2064; i++)
			{
				idTexts.Add(moduleIds.anModuleId[i].ToString(CultureInfo.InvariantCulture));
			}
			string fuzzyPayload = string.Join(",", idTexts)
				+ "" + (paramName ?? string.Empty)
				+ "" + (fuzzy ? "1" : "0");
			if (!remote.UiParamRaw(5, fuzzyPayload, out string remoteBase64, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : ParamNotExist;
			}
			List<(uint ObjectId, string Name, byte[] Value)> matchedRemote = new List<(uint, string, byte[])>();
			foreach (KeyValuePair<string, byte[]> pair in DeserializeUiParamPairs(remoteBase64))
			{
				// 键格式「模块ID:参数名」，与 PackFuzzyUiParamList 的入参口径一致。
				int sep = pair.Key.IndexOf(':');
				if (sep > 0
					&& uint.TryParse(pair.Key.Substring(0, sep), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint ownerId))
				{
					matchedRemote.Add((ownerId, pair.Key.Substring(sep + 1), pair.Value));
				}
			}
			return PackFuzzyUiParamList(matchedRemote, ref paramInfoList);
		}
		LogLocalFallback("FuzzyQueryUIParamValue");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		List<(uint ObjectId, string Name, byte[] Value)> matched = new List<(uint, string, byte[])>();
		for (int i = 0; i < count && i < 2064; i++)
		{
			uint moduleId = moduleIds.anModuleId[i];
			IList<KeyValuePair<string, byte[]>> values = backend.GetUiParams(moduleId);
			if (values == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, byte[]> pair in values)
			{
				bool hit = fuzzy
					? pair.Key.IndexOf(paramName ?? string.Empty, StringComparison.OrdinalIgnoreCase) >= 0
					: string.Equals(pair.Key, paramName, StringComparison.OrdinalIgnoreCase);
				if (hit)
				{
					matched.Add((moduleId, pair.Key, pair.Value));
				}
			}
		}
		return PackFuzzyUiParamList(matched, ref paramInfoList);
	}

	/// <summary>界面参数键值对序列化（1037 op=4/5 应答）：每项「键base64值」、项间 、整体 base64。</summary>
	internal static string SerializeUiParamPairs(IEnumerable<KeyValuePair<string, byte[]>> values)
	{
		StringBuilder text = new StringBuilder();
		foreach (KeyValuePair<string, byte[]> pair in values)
		{
			if (text.Length > 0)
			{
				text.Append('');
			}
			text.Append(pair.Key);
			text.Append('');
			text.Append(Convert.ToBase64String(pair.Value ?? Array.Empty<byte>()));
		}
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(text.ToString()));
	}

	/// <summary>界面参数键值对序列化的逆操作。</summary>
	internal static List<KeyValuePair<string, byte[]>> DeserializeUiParamPairs(string base64)
	{
		List<KeyValuePair<string, byte[]>> result = new List<KeyValuePair<string, byte[]>>();
		if (string.IsNullOrEmpty(base64))
		{
			return result;
		}
		string text = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
		foreach (string item in text.Split(''))
		{
			if (item.Length == 0)
			{
				continue;
			}
			int sep = item.IndexOf('');
			if (sep < 0)
			{
				continue;
			}
			string key = item.Substring(0, sep);
			string valueText = item.Substring(sep + 1);
			result.Add(new KeyValuePair<string, byte[]>(key,
				valueEncodingSafe(valueText)));
		}
		return result;
	}

	private static byte[] valueEncodingSafe(string base64Value)
	{
		return string.IsNullOrEmpty(base64Value) ? Array.Empty<byte>() : Convert.FromBase64String(base64Value);
	}

	/// <summary>
	/// 模糊查询结果按原厂 <c>IMVS_UIPARAM_INFO_LIST_EX</c> 布局打包（内联 2064 项，每项的
	/// <c>pastParamValPtr</c> 指向值数组）。读取方 <c>ModuleManager.FuzzyQueryUIParamValue</c>
	/// 用的就是这个结构；此前这里按 <c>IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex</c>（只有指针头）
	/// 写入，读取方按 2064 项内联数组解析同一块内存，越界读到未映射页会直接崩 CLR。
	/// 头部/值记录/数据区同块分配，调用方仍只释放顶层指针。
	/// </summary>
	private static int PackFuzzyUiParamList(IList<(uint ObjectId, string Name, byte[] Value)> values, ref IntPtr paramInfoList)
	{
		paramInfoList = IntPtr.Zero;
		const int MaxItemCount = 2064;
		int count = Math.Min(values?.Count ?? 0, MaxItemCount);
		int headerSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST_EX>();
		int infoSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_UIPARAM_INFO_EX>();
		int valueSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_UIPARAM_VALUE_EX>();
		int infoOffset = Marshal.OffsetOf(
			typeof(ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST_EX), "astUiParamInfo").ToInt32();
		int valuePtrOffset = Marshal.OffsetOf(
			typeof(ImvsSdkDefine.IMVS_UIPARAM_INFO_EX), "pastParamValPtr").ToInt32();
		int dataTotal = 0;
		for (int i = 0; i < count; i++)
		{
			dataTotal += values[i].Value?.Length ?? 0;
		}
		int valuesSize = valueSize * count;
		IntPtr block = Marshal.AllocHGlobal(Math.Max(headerSize + valuesSize + dataTotal, 1));
		ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST_EX header = new ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST_EX
		{
			nNum = count,
			astUiParamInfo = new ImvsSdkDefine.IMVS_UIPARAM_INFO_EX[MaxItemCount],
			nReserved = new uint[4]
		};
		Marshal.StructureToPtr(header, block, false);
		IntPtr valueBase = IntPtr.Add(block, headerSize);
		IntPtr dataBase = IntPtr.Add(valueBase, valuesSize);
		int dataOffset = 0;
		for (int i = 0; i < count; i++)
		{
			(uint objectId, string name, byte[] value) = values[i];
			byte[] payload = value ?? Array.Empty<byte>();
			IntPtr itemPtr = IntPtr.Add(block, infoOffset + i * infoSize);
			Marshal.WriteInt32(itemPtr, 0, (int)objectId);
			Marshal.WriteInt32(itemPtr, 4, 1);
			IntPtr recordPtr = IntPtr.Add(valueBase, i * valueSize);
			Marshal.WriteIntPtr(itemPtr, valuePtrOffset, recordPtr);
			ImvsSdkDefine.IMVS_UIPARAM_VALUE_EX record = new ImvsSdkDefine.IMVS_UIPARAM_VALUE_EX
			{
				strParamName = Fill(name ?? string.Empty, 128),
				pData = payload.Length > 0 ? IntPtr.Add(dataBase, dataOffset) : IntPtr.Zero,
				nLen = (uint)payload.Length
			};
			Marshal.StructureToPtr(record, recordPtr, false);
			if (payload.Length > 0)
			{
				Marshal.Copy(payload, 0, IntPtr.Add(dataBase, dataOffset), payload.Length);
			}
			dataOffset += payload.Length;
		}
		paramInfoList = block;
		return Ok;
	}

	/// <summary>界面参数列表整块打包：header + 项数组 + 数据区同块，调用方只释放顶层指针。</summary>
	private static int PackUiParamList(IList<KeyValuePair<string, byte[]>> values, ref IntPtr paramInfoList)
	{
		paramInfoList = IntPtr.Zero;
		int count = values?.Count ?? 0;
		int headerSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex>();
		int itemSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_Ex>();
		int dataTotal = 0;
		for (int i = 0; i < count; i++)
		{
			dataTotal += values[i].Value?.Length ?? 0;
		}
		int blockSize = headerSize + itemSize * count + dataTotal;
		IntPtr block = Marshal.AllocHGlobal(Math.Max(blockSize, 1));
		IntPtr itemPtr = IntPtr.Add(block, headerSize);
		IntPtr dataPtr = IntPtr.Add(itemPtr, itemSize * count);
		int dataOffset = 0;
		for (int i = 0; i < count; i++)
		{
			byte[] value = values[i].Value ?? Array.Empty<byte>();
			if (value.Length > 0)
			{
				Marshal.Copy(value, 0, IntPtr.Add(dataPtr, dataOffset), value.Length);
			}
			ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_Ex item = new ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_Ex
			{
				strParamName = Fill(values[i].Key ?? string.Empty, 128),
				pData = value.Length > 0 ? IntPtr.Add(dataPtr, dataOffset) : IntPtr.Zero,
				nDataLen = (uint)value.Length
			};
			Marshal.StructureToPtr(item, IntPtr.Add(itemPtr, i * itemSize), false);
			dataOffset += value.Length;
		}
		ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex header =
			new ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex
			{
				nParamNum = count,
				nReserved = new uint[4]
			};
		Marshal.StructureToPtr(header, block, false);
		int offset = Marshal.OffsetOf(
			typeof(ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex), "pUIObjParamInfo").ToInt32();
		Marshal.WriteIntPtr(block, offset, itemPtr);
		paramInfoList = block;
		return Ok;
	}

	/// <summary>模块执行延时（毫秒）。原厂由服务端保存并在调度时使用；本产品进程内调度，仅记录。</summary>
	internal static uint ExecuteDelayTime { get; private set; }

	internal static int SetExecuteDelayTime(uint delayTime)
	{
		LogLocalFallback("SetExecuteDelayTime");
		ExecuteDelayTime = delayTime;
		return Ok;
	}

	/// <summary>查询模块状态：本产品模块在进程内常驻且已加载，统一返回 1（正常）。</summary>
	internal static int GetModuleState(uint moduleId, ref uint moduleState)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：启用/回调标志在服务端（原厂 1039 报文 "%d-%u"，应答三段
			// OK/nEnableFlag/nCallBackFlag，05859_1806780b0:130-145）；本入口只暴露第一段。
			try
			{
				string body = remote.Request(
					SevPlatformClient.CommandGetModuleState,
					moduleId.ToString(CultureInfo.InvariantCulture));
				if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
				{
					return remoteCode;
				}
				string[] stateFields = SevPlatformFrameCodec.SplitFields(body, '-');
				if (stateFields.Length < 2 || !stateFields[0].StartsWith("OK", StringComparison.Ordinal))
				{
					return unchecked((int)0xE0000109);
				}
				moduleState = uint.TryParse(stateFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint enableFlag)
					? enableFlag
					: 0u;
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端查询模块状态失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		lock (ModuleEnableFlags)
		{
			moduleState = ModuleEnableFlags.TryGetValue(moduleId, out uint flag) ? flag : 1u;
		}
		return Ok;
	}

	/// <summary>
	/// 模块启用/禁用（原厂 IMVS_EnableModule）：<paramref name="enableFlag"/> 1=启用、0=禁用。
	/// 原厂该状态存在服务端；本产品没有服务端，存在 seam 层，供 IsForbidden 的初始读取使用。
	/// 只登记开关，不回写模块属性（属性 setter 会反向调用本方法，回写会递归）。
	/// </summary>
	internal static int EnableModule(uint moduleId, uint enableFlag)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：启用状态登记在服务端（原厂 1038），客户端只等应答。
			try
			{
				if (!remote.EnableModule(moduleId, enableFlag, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端设置模块启用状态失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		lock (ModuleEnableFlags)
		{
			ModuleEnableFlags[moduleId] = enableFlag;
		}
		return Ok;
	}

	/// <summary>
	/// 设置模块数量上限（原厂 <c>IMVS_SetMaxModuleNum</c> → 命令 1010，报文
	/// <c>"%d-%u"</c> = (1010, 上限)，<c>05850_180677020:18</c>）。
	/// 原厂上限由服务端持有；本方本地也记一份，供 <c>IMVS_GetObjectLimits</c> 回填。
	/// </summary>
	internal static int SetMaxModuleNum(uint maxModuleNum)
	{
		MaxModuleCount = (int)maxModuleNum;
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			try
			{
				if (!remote.SetMaxModuleNum(maxModuleNum, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端设置模块上限失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		backend.TrySetMaxModuleNum(maxModuleNum);
		return Ok;
	}

	/// <summary>流程屏蔽全局控制标记：本产品暂不支持该开关，返回 0（未屏蔽）。</summary>
	/// <summary>
	/// 流程屏蔽/解屏蔽（原厂 <c>IMVS_ShieldProcess</c> →
	/// <c>CProcedureMngForSp::SetProcShieldGlobalCtrl</c>）。1=屏蔽、0=解除。
	/// </summary>
	internal static int ShieldProcess(uint processId, uint shieldFlag)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：屏蔽状态登记在服务端（原厂 1034），客户端只等应答。
			try
			{
				if (!remote.ShieldProcess(processId, shieldFlag, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				// 本地缓存同步（全链路对照 P1）：GetProcedureShieldGlobalCtrl/GetAllProcedureShieldState
				// 读的是客户端 ProcessShieldFlags 缓存，写入成功后必须同步，否则读回旧状态。
				lock (SyncRoot)
				{
					ProcessShieldFlags[processId] = shieldFlag;
				}
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端设置流程屏蔽状态失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		lock (SyncRoot)
		{
			ProcessShieldFlags[processId] = shieldFlag;
		}
		return Ok;
	}

	/// <summary>读单个流程的屏蔽状态（原厂 IMVS_GetProcedureShieldGlobalCtrl）。</summary>
	internal static int GetProcedureShieldGlobalCtrl(uint processId, ref uint shieldFlag)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（原厂 1037）：屏蔽标记写在服务端，客户端本地表不会更新，必须回服务端读。
			try
			{
				return remote.TryGetProcedureShieldGlobalCtrl(processId, out shieldFlag, out int remoteCode)
					? Ok
					: (remoteCode != 0 ? remoteCode : Retryable);
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端读屏蔽标记失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		lock (SyncRoot)
		{
			shieldFlag = ProcessShieldFlags.TryGetValue(processId, out uint flag) ? flag : 0u;
		}
		return Ok;
	}

	/// <summary>读全方案是否有被屏蔽的流程（原厂 IMVS_GetAllProcedureShieldState）。</summary>
	internal static int GetAllProcedureShieldState(ref uint shieldFlag)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（原厂 1104）：屏蔽标记在服务端。
			try
			{
				return remote.TryGetAllProcedureShieldState(out shieldFlag, out int remoteCode)
					? Ok
					: (remoteCode != 0 ? remoteCode : Retryable);
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端读全方案屏蔽状态失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		lock (SyncRoot)
		{
			uint value = 0u;
			foreach (uint flag in ProcessShieldFlags.Values)
			{
				if (flag != 0u)
				{
					value = 1u;
					break;
				}
			}
			shieldFlag = value;
		}
		return Ok;
	}

	/// <summary>
	/// 方案修改标记（原厂 <c>IMVS_GetSolModifyInfo</c> / <c>SM_GetSolModifyInfo</c> = 1078）。
	/// 模式 2 下脏标记在服务端（参数写入、模块增删都发生在那边），必须读远端；
	/// 否则客户端只看本进程方案对象，改过参数再关闭不会提示保存。
	/// </summary>
	internal static int GetSolutionModifyInfo(ref uint modifyFlag)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			try
			{
				return remote.TryGetSolModifyInfo(out modifyFlag, out int remoteCode)
					? Ok
					: (remoteCode != 0 ? remoteCode : Retryable);
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端读方案修改标记失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetSolModify(out uint state))
		{
			return ParamNotExist;
		}
		modifyFlag = state;
		return Ok;
	}

	/// <summary>设置方案修改标记（原厂 <c>IMVS_SetSolModifyFlag</c> / <c>SM_SetSolModifyFlag</c> = 1080）。</summary>
	internal static int SetSolutionModifyFlag(uint modifyFlag)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			try
			{
				return remote.TrySetSolModifyFlag(modifyFlag, out int remoteCode)
					? Ok
					: (remoteCode != 0 ? remoteCode : Retryable);
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端写方案修改标记失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetSolModify(modifyFlag) ? Ok : ParamNotExist;
	}

	/// <summary>
	/// 设置流程与全局变量的关联（原厂 <c>IMVS_SetProcRelatedWithGlobal</c>，<c>05453_18064e400</c>，
	/// 报文 <c>1111-&lt;流程标识&gt;\t&lt;结构里的 id 列表&gt;</c>，<c>05971_1806a98f0:105</c>）。
	/// 原厂服务端对该命令直接回 <c>0xE0000007</c>：<c>02119_180602df0:8873-8876</c> 的
	/// <c>case 0x457/case 0x458</c> 无任何处理，只置 <c>-0x1ffffff9</c>；查询用的
	/// <c>case 0x459</c>（<c>:13621</c>）同样回该码。也就是该能力在 4.4.0 服务端未实现。
	/// 本方按同一结果返回，不另造关联表——造了反而与原件行为不一致。
	/// </summary>
	internal static int SetProcRelatedWithGlobal(IntPtr handle)
	{
		LogLocalFallback("SetProcRelatedWithGlobal");
		return CheckHandleOrNotSupported(handle);
	}

	/// <summary>删除流程关联（原厂 <c>IMVS_DeleteProcRelated</c>，<c>05454_18064e510</c>，报文 1112），语义同上。</summary>
	internal static int DeleteProcRelated(IntPtr handle)
	{
		LogLocalFallback("DeleteProcRelated");
		return CheckHandleOrNotSupported(handle);
	}

	/// <summary>查询流程关联（原厂 <c>IMVS_GetProcRelatedInfo</c>，<c>05455_18064e620</c>，报文 1113），语义同上。</summary>
	internal static int GetProcRelatedInfo(IntPtr handle)
	{
		LogLocalFallback("GetProcRelatedInfo");
		return CheckHandleOrNotSupported(handle);
	}

	/// <summary>
	/// 三个流程关联入口的公共前置：原厂先按句柄查对象，查不到返回 <c>0xE0000006</c>
	/// （<c>05453_18064e400:17</c> 的 <c>-0x1ffffffa</c>），查到后命令本身回 <c>0xE0000007</c>。
	/// </summary>
	private static int CheckHandleOrNotSupported(IntPtr handle)
	{
		if (handle == IntPtr.Zero || handle != _handle)
		{
			return unchecked((int)0xE0000006);
		}
		return ImvsSdkDefine.IMVS_EC_NOT_SUPPORT;
	}

	/// <summary>
	/// 关闭方案（原厂 <c>IMVS_CloseSolution</c> → 命令 1084，报文 <c>"%d-%u"</c> =
	/// (1084, 客户端类型)，<c>05815_1806698f0:34-35</c>；入口只有一个句柄参数。
	/// 对象同步通道未接入前，业务动作留在持有方案的一侧（同 <see cref="RemoteBusinessOperationsEnabled"/>），
	/// 因此这里清的是本进程引擎的方案。
	/// </summary>
	internal static int CloseSolution(IntPtr handle)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 远端路径先按句柄找对象，找不到回 0xE0000006（05337_180646f40 的入口校验）。
			if (handle == IntPtr.Zero || handle != _handle)
			{
				return unchecked((int)0xE0000006);
			}
			try
			{
				if (!remote.CloseSolution(out int code))
				{
					return code != 0 ? code : Retryable;
				}
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端关闭方案失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryCloseSolution())
		{
			return ModuleNotSupported;
		}
		ClearProcessWorkStatuses();
		return Ok;
	}

	/// <summary>
	/// 模式 2 已连上服务端、但对象同步通道未接入时，业务动作仍走本地。
	/// 记一次说明，避免连续执行时刷屏（同 <see cref="RemoteBusinessOperationsEnabled"/> 的依据）。
	/// </summary>
	private static void LogRemoteBusinessDeferredOnce()
	{
		LogLocalFallback("LogRemoteBusinessDeferredOnce调用点");
	}


	/// <summary>1036 应答解析（base64 "pre:next;…"）。</summary>
	private static List<(uint PreModuleId, uint NextModuleId)> ParseConnectsFromRemote(string edgeBase64)
	{
		string edgeText = string.IsNullOrEmpty(edgeBase64)
			? string.Empty
			: Encoding.UTF8.GetString(Convert.FromBase64String(edgeBase64));
		List<(uint PreModuleId, uint NextModuleId)> edges = new List<(uint PreModuleId, uint NextModuleId)>();
		foreach (string item in edgeText.Split(';', StringSplitOptions.RemoveEmptyEntries))
		{
			string[] pair = item.Split(':');
			if (pair.Length == 2
				&& uint.TryParse(pair[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint preId)
				&& uint.TryParse(pair[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint nextId))
			{
				edges.Add((preId, nextId));
			}
		}
		return edges;
	}

	/// <summary>
	/// 首层连线查询（GetFirstLayerModuleConnect 模式 2）：把 1036 应答按原厂
	/// IMVS_MODULE_CONNECT_INFO 数组（定长 2064 内嵌）打包，与 GetMultiModuleConnect 本地体同口径。
	/// </summary>
	private static void FillConnectsFromRemote(string edgeBase64, out IntPtr connectInfoList)
	{
		List<(uint PreModuleId, uint NextModuleId)> edges = ParseConnectsFromRemote(edgeBase64);
		List<uint> ids = new List<uint>();
		foreach ((uint pre, uint next) in edges)
		{
			if (!ids.Contains(pre))
			{
				ids.Add(pre);
			}
			if (!ids.Contains(next))
			{
				ids.Add(next);
			}
		}
		int count = ids.Count;
		int itemSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO>();
		IntPtr items = count == 0 ? IntPtr.Zero : Marshal.AllocHGlobal(itemSize * count);
		for (int i = 0; i < count; i++)
		{
			uint id = ids[i];
			List<uint> nextList = new List<uint>();
			List<uint> preList = new List<uint>();
			foreach ((uint pre, uint next) in edges)
			{
				if (pre == id && !nextList.Contains(next))
				{
					nextList.Add(next);
				}
				if (next == id && !preList.Contains(pre))
				{
					preList.Add(pre);
				}
			}
			ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO info = new ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO
			{
				nModuleId = (int)id,
				nNextModuNum = nextList.Count,
				anNextModuleId = new uint[2064],
				nPreModuNum = preList.Count,
				anPreModuleId = new uint[2064]
			};
			for (int n2 = 0; n2 < nextList.Count && n2 < 2064; n2++)
			{
				info.anNextModuleId[n2] = nextList[n2];
			}
			for (int p2 = 0; p2 < preList.Count && p2 < 2064; p2++)
			{
				info.anPreModuleId[p2] = preList[p2];
			}
			Marshal.StructureToPtr(info, IntPtr.Add(items, i * itemSize), false);
		}
		ConnectInfoListHeader header = new ConnectInfoListHeader
		{
			nNum = count,
			pModuleConnectInfo = items,
			nReserved = new uint[4]
		};
		IntPtr headerPtr = Marshal.AllocHGlobal(Marshal.SizeOf<ConnectInfoListHeader>());
		Marshal.StructureToPtr(header, headerPtr, false);
		connectInfoList = headerPtr;
	}

	/// <summary>取节点名（对象图查询失败返回 null，由调用方决定如何呈现）。</summary>
	private static string TryGetNodeName(uint nodeId)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend != null && backend.TryGetNode(nodeId, out string name) ? name : null;
	}

	/// <summary>解析逗号分隔的 ID 串（空串返回空数组）。</summary>
	private static uint[] ParseIdCsv(string payload)
	{
		if (string.IsNullOrWhiteSpace(payload))
		{
			return Array.Empty<uint>();
		}
		List<uint> ids = new List<uint>();
		foreach (string part in payload.Split(','))
		{
			if (uint.TryParse(part.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint id))
			{
				ids.Add(id);
			}
		}
		return ids.ToArray();
	}

	/// <summary>
	/// 解析原厂首层查询报文的后两段：`&lt;对象ID&gt;-&lt;对象类型&gt;`
	/// （帧组装已剥掉最前面的命令号，见 <c>SevPlatformFrameCodec.TryParse</c>）。
	/// </summary>
	private static bool TryParseObjectIdType(string payload, out uint objectId, out uint objectType)
	{
		objectId = 0u;
		objectType = 0u;
		if (string.IsNullOrWhiteSpace(payload))
		{
			return false;
		}
		string[] parts = payload.Trim().Split('-');
		if (parts.Length < 2)
		{
			return false;
		}
		return uint.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out objectId)
			&& uint.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out objectType);
	}

	/// <summary>订阅表应答：<c>OK-&lt;base64 订阅项&gt;</c>；订阅表尚未建立时回可重试。</summary>
	private static string AnswerSubscriptions(uint[] moduleIds)
	{
		IList<SevResultSubscribe> subscriptions = SevPlatformHostBackend.Engine.GetResultSubscriptions(moduleIds);
		if (subscriptions == null)
		{
			return SevPlatformFrameCodec.ComposeError(Retryable);
		}
		return "OK-" + SerializeSubscriptions(subscriptions);
	}

	/// <summary>连线应答：<c>OK-&lt;base64(pre:next;…)&gt;</c>；取不到连线表时回可重试。</summary>
	private static string AnswerModuleConnects(uint[] moduleIds)
	{
		IList<(uint PreModuleId, uint NextModuleId)> edges =
			SevPlatformHostBackend.Engine.GetModuleConnects(moduleIds);
		if (edges == null)
		{
			return SevPlatformFrameCodec.ComposeError(Retryable);
		}
		StringBuilder edgeText = new StringBuilder();
		foreach ((uint preId, uint nextId) in edges)
		{
			if (edgeText.Length > 0)
			{
				edgeText.Append(';');
			}
			edgeText.Append(preId.ToString(CultureInfo.InvariantCulture));
			edgeText.Append(':');
			edgeText.Append(nextId.ToString(CultureInfo.InvariantCulture));
		}
		return "OK-" + Convert.ToBase64String(Encoding.UTF8.GetBytes(edgeText.ToString()));
	}

	/// <summary>本地回退记录（全链路对照分析用，用户 2026-12-07 指示）：模式 2 已连服务端时，
	/// 业务入口落本地即记录——实机操作一遍后，日志完整列出「应远端化而未远端化」的全部触达点。
	/// 同方法按次计数，首次记详情，避免刷屏同时不丢信息。
	/// </summary>
	private static void LogLocalFallback(string method, string detail = null)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (!RemoteBusinessOperationsEnabled || remote == null)
		{
			return;
		}
		int count = LocalFallbackCounts.AddOrUpdate(method, 1, (_, c) => c + 1);
		if (count == 1)
		{
			LogHelper.Info($"[本地回退] {method}（首次）{(!string.IsNullOrEmpty(detail) ? " " + detail : "")}");
		}
	}

	private static readonly ConcurrentDictionary<string, int> LocalFallbackCounts =
		new ConcurrentDictionary<string, int>(StringComparer.Ordinal);

	/// <summary>方案关闭后清空按流程的工作状态表（流程对象已随方案丢弃，不留旧值）。</summary>
	private static void ClearProcessWorkStatuses()
	{
		lock (ProcessWorkStatuses)
		{
			ProcessWorkStatuses.Clear();
		}
	}

	/// <summary>保存方案（原厂 IMVS_SaveSolution）。附加数据 pData 原厂用于扩展段，本产品不使用。</summary>
	internal static int SaveSolution(string path, string password)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：方案对象图在服务端（参数、界面参数、连线都只在服务端完整），
			// 客户端本地保存会写出空参数表，必须由服务端落盘（原厂 SM_SaveSolution 0x43d = 1085）。
			try
			{
				if (!remote.TrySaveSolution(path, password, out int remoteCode))
				{
					SaveProgress = 0;
					return remoteCode != 0 ? remoteCode : Fail(ParamNotExist);
				}
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端保存方案失败：{ex.Message}");
				SaveProgress = 0;
				return Retryable;
			}
			SaveProgress = 100;
			// 原厂保存结束由服务端通知调用方（SM_NotifySaveSolutionEnd）；本方请求-应答同步返回即完成，
			// 这里补发同一通知，释放 SyncSaveSolution 的等待，不额外新造事件。
			SevPlatformHostBackend.NotifySolutionSaveEnd(path, 0u);
			return Ok;
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		SaveProgress = 0;
		bool saved = backend.TrySaveSolution(path, password);
		// 本方保存是同步的：返回即完成，进度直接置满（原厂由服务端回填百分比，见
		// FUN_180668e20 的 *param_2 = atoi(...)，0 表示成功）。
		SaveProgress = saved ? 100 : 0;
		return saved ? Ok : Fail(ParamNotExist);
	}

	/// <summary>加载方案（原厂 IMVS_LoadSolution）。</summary>
	internal static int LoadSolution(string path, string password)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（原厂 1086）：服务端先按同一文件建图。客户端随后建的投影里，
			// 模块构造会写默认参数（1059/3026），服务端必须已有该模块。
			try
			{
				if (!remote.TryLoadSolution(path, password, out int remoteCode))
				{
					LoadProgress = 0;
					return remoteCode != 0 ? remoteCode : Fail(ParamNotExist);
				}
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端加载方案失败：{ex.Message}");
				LoadProgress = 0;
				return Retryable;
			}
		}
		else if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		LoadProgress = 0;
		bool loaded = backend.TryLoadSolution(path, password);
		LoadProgress = loaded ? 100 : 0;
		return loaded ? Ok : Fail(ParamNotExist);
	}

	/// <summary>
	/// 最近一次保存进度（百分比）。原厂由服务端按通道回填，
	/// <c>IMVS_GetSaveProgress</c> 经 <c>FUN_180668e20</c> 把服务端字段 <c>atoi</c> 后写回调用方（<c>05813:156</c>）。
	/// </summary>
	internal static int SaveProgress { get; private set; }

	/// <summary>最近一次加载进度（百分比），来源同上（<c>IMVS_GetLoadProgress</c> → <c>FUN_180669390</c>）。</summary>
	internal static int LoadProgress { get; private set; }

	/// <summary>
	/// 查询保存进度。原厂 <c>IMVS_GetSaveProgress</c>（<c>05335_180646d40</c>）先按句柄查对象，
	/// 句柄无效返回 <c>0xE0000006</c>，成功后把服务端字段 <c>atoi</c> 写回调用方。
	/// </summary>
	internal static int GetSaveProgress(IntPtr handle, out int progress)
	{
		LogLocalFallback("GetSaveProgress");
		if (handle == IntPtr.Zero)
		{
			progress = 0;
			return unchecked((int)0xE0000006);
		}
		progress = SaveProgress;
		return Ok;
	}

	/// <summary>查询加载进度（<c>05336_180646e40</c>），语义同 <see cref="GetSaveProgress"/>。</summary>
	internal static int GetLoadProgress(IntPtr handle, out int progress)
	{
		LogLocalFallback("GetLoadProgress");
		if (handle == IntPtr.Zero)
		{
			progress = 0;
			return unchecked((int)0xE0000006);
		}
		progress = LoadProgress;
		return Ok;
	}

	/// <summary>
	/// 服务端路径（原厂 <c>CClientManager::PF_SetServerPath</c> 写入的全局串，
	/// <c>05539_180652d90:24</c> 的 <c>FUN_1805911d0(&amp;DAT_180c3e240, ...)</c>）。
	/// 连接服务端时若未显式给出地址，按它取。
	/// </summary>
	internal static string ServerPath { get; private set; } = string.Empty;

	/// <summary>设置服务端路径；空指针返回 <c>0xE0000001</c>（原厂断言 <c>nullptr != strServerPath</c>）。</summary>
	internal static int SetServerPath(string serverPath)
	{
		if (serverPath == null)
		{
			return unchecked((int)0xE0000001);
		}
		ServerPath = serverPath;
		return Ok;
	}

	/// <summary>
	/// 全局编码（原厂 <c>IMVS_SetGlobalEncoding</c> 写入全局 <c>DAT_180ca0284</c>，
	/// <c>05540_180652da0</c>；无返回值）。本方字符串统一 UTF-8，此值只做保存与查询。
	/// </summary>
	internal static uint GlobalEncoding { get; private set; }

	/// <summary>写全局编码；原厂语义是纯赋值。</summary>
	internal static void SetGlobalEncoding(uint encoding)
	{
		GlobalEncoding = encoding;
	}

	/// <summary>读自动保存方案状态（原厂 IMVS_GetAutoSaveSolState）。</summary>
	internal static int GetAutoSaveSolState(ref uint status)
	{
		LogLocalFallback("GetAutoSaveSolState");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetAutoSaveSolState(out uint state))
		{
			return ParamNotExist;
		}
		status = state;
		return Ok;
	}

	/// <summary>写自动保存方案状态（原厂 IMVS_SetAutoSaveSolState）。</summary>
	internal static int SetAutoSaveSolState(uint status)
	{
		LogLocalFallback("SetAutoSaveSolState");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TrySetAutoSaveSolState(status) ? Ok : ParamNotExist;
	}

	/// <summary>模块端口登记（nIoClass：1=输入、2=输出）→ 端口名列表。原厂由平台服务端维护，本产品在进程内记录。</summary>
	internal static readonly Dictionary<string, List<string>> ModuleIoRegistry = new Dictionary<string, List<string>>();

	/// <summary>非托管 IMVS_MODULE_IO_INFO_LIST 的托管镜像（原类型为无布局特性的 class，不能直接 PtrToStructure）。</summary>
	[StructLayout(LayoutKind.Sequential)]
	private struct ModuleIoInfoListHeader
	{
		public int nIoClass;
		public int nNum;
		public IntPtr pstModuIoInfo;
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct ModuleIoInfoItem
	{
		public int nDataType;
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] szParamName;
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] szParamType;
		public int nNum;
		public IntPtr pstCombInfo;
	}

	/// <summary>
	/// 登记模块输入/输出端口信息。
	/// 原件由平台服务端保存该表并据此生成动态端口与显示对象；本产品端口来自包内声明（GetModuInput/OutputIOInfo），
	/// 这里只需接受并记录，调用方随后会用它自己的托管列表建立动态 IO。若不接受，连接后的显示对象不会生成，
	/// 表现为参数页「输入源」下拉为空。
	/// </summary>
	internal static int SetModuleIoInfo(uint moduleId, int ioClass, IntPtr pstModuInfo)
	{
		LogLocalFallback("SetModuleIoInfo");
		if (pstModuInfo == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		ModuleIoInfoListHeader header = Marshal.PtrToStructure<ModuleIoInfoListHeader>(pstModuInfo);
		int cls = header.nIoClass == 0 ? ioClass : header.nIoClass;
		List<string> names = new List<string>(Math.Max(header.nNum, 0));
		if (header.pstModuIoInfo != IntPtr.Zero && header.nNum > 0)
		{
			int size = Marshal.SizeOf<ModuleIoInfoItem>();
			for (int i = 0; i < header.nNum; i++)
			{
				IntPtr itemPtr = IntPtr.Add(header.pstModuIoInfo, i * size);
				ModuleIoInfoItem item = Marshal.PtrToStructure<ModuleIoInfoItem>(itemPtr);
				names.Add(ReadFixedName(item.szParamName));
			}
		}
		ModuleIoRegistry[moduleId + ":" + cls] = names;
		return Ok;
	}

	/// <summary>
	/// 查询端口是否被订阅（原厂 <c>IMVS_QueryIOBeSubscribed</c>）。
	/// 订阅表在服务端，按模块 ID（可选端口名）过滤后按原厂
	/// <c>IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex</c> 布局回填，调用方按同一结构体读取。
	/// </summary>
	internal static int QueryIoBeSubscribed(uint moduleId, string ioName, IntPtr pstIOSubInfoList)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>();
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（原厂 1146）：订阅表由服务端维护，客户端只按需查询。
			if (pstIOSubInfoList == IntPtr.Zero)
			{
				return Ok;
			}
			if (!remote.TryQueryIOBeSubscribed(moduleId, ioName, out string payload, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			IList<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO> structs = ParseSubscribePayload(payload);
			if (structs == null)
			{
				return Retryable;
			}
			for (int i = 0; i < structs.Count; i++)
			{
				Marshal.StructureToPtr(structs[i], IntPtr.Add(pstIOSubInfoList, i * size), false);
			}
			return Ok;
		}
		LogLocalFallback("QueryIoBeSubscribed");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		IList<SevResultSubscribe> subscriptions = backend.GetResultSubscriptions(new[] { moduleId });
		if (subscriptions == null)
		{
			return Retryable;
		}
		List<SevResultSubscribe> matched = new List<SevResultSubscribe>();
		foreach (SevResultSubscribe item in subscriptions)
		{
			if (item.SubModuleId != moduleId || item.IsPubConstant != 0)
			{
				continue;
			}
			if (!string.IsNullOrEmpty(ioName) && item.SubInput != ioName)
			{
				continue;
			}
			matched.Add(item);
		}
		if (pstIOSubInfoList == IntPtr.Zero || matched.Count == 0)
		{
			return Ok;
		}
		for (int i = 0; i < matched.Count; i++)
		{
			Marshal.StructureToPtr(ToSubscribeStruct(matched[i]), IntPtr.Add(pstIOSubInfoList, i * size), false);
		}
		return Ok;
	}

	/// <summary>
	/// 解析服务端回传的订阅列表：<c>base64(条数|base64(订阅结构)…)</c>。
	/// 返回 null 表示载荷非法或结构长度不符（调用方按可重试处理）。
	/// </summary>
	private static IList<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO> ParseSubscribePayload(string base64Payload)
	{
		if (string.IsNullOrEmpty(base64Payload))
		{
			return null;
		}
		try
		{
			string text = Encoding.UTF8.GetString(Convert.FromBase64String(base64Payload));
			string[] fields = SevPlatformFrameCodec.SplitFields(text, '|');
			if (fields.Length < 1
				|| !int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int count))
			{
				return null;
			}
			int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>();
			List<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO> items = new List<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>(count);
			for (int i = 0; i < count && i + 1 < fields.Length; i++)
			{
				byte[] bytes = Convert.FromBase64String(fields[i + 1]);
				if (bytes.Length != size)
				{
					return null;
				}
				items.Add(BytesToStruct<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>(bytes));
			}
			return items;
		}
		catch (FormatException)
		{
			return null;
		}
	}

	/// <summary>
	/// 登记结果订阅（原厂 <c>IMVS_SubscribeResultEx</c>）。
	/// 订阅表由平台服务端维护；客户端只提交，加载后再按需查询还原 <c>RelateIO</c>。
	/// </summary>
	internal static int SubscribeResult(IntPtr pstSubscribeInfo)
	{
		if (pstSubscribeInfo == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO info =
			Marshal.PtrToStructure<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>(pstSubscribeInfo);
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：订阅表由服务端持有（原厂 1011）。
			try
			{
				if (!remote.SubscribeResult(info, false, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端订阅结果失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetResultSubscription(ToSubscribeModel(info), false) ? Ok : ParamNotExist;
	}

	/// <summary>撤销结果订阅（原厂 <c>IMVS_UnSubscribeResultEx</c>）。</summary>
	internal static int UnsubscribeResult(IntPtr pstSubscribeInfo)
	{
		if (pstSubscribeInfo == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO info =
			Marshal.PtrToStructure<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>(pstSubscribeInfo);
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：订阅表由服务端持有（原厂 1012）。
			try
			{
				if (!remote.SubscribeResult(info, true, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
				return Ok;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端撤销结果订阅失败：{ex.Message}");
				return Retryable;
			}
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetResultSubscription(ToSubscribeModel(info), true) ? Ok : ParamNotExist;
	}

	/// <summary>
	/// 删除某模块某个输入端口上的参数订阅（原厂 <c>IMVS_DeleteIOBeSubscribedByParams</c>）。
	/// 订阅表按「订阅方模块 + 输入端口名」定位；名字为空表示该模块全部输入端口。
	/// </summary>
	internal static int DeleteIoSubscribedByParams(uint moduleId, string ioName)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：订阅表在服务端，删订阅必须落到服务端（原厂 SM_DeleteIOBeSubscribedByParams 0x47b = 1147）。
			// 只删本地投影会让服务端继续按旧输入名绑定，动态输入改名后执行取不到值。
			try
			{
				if (remote.DeleteIoSubscribedByParams(moduleId, ioName, out int remoteCode))
				{
					return Ok;
				}
				return remoteCode != 0 ? remoteCode : ParamNotExist;
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端删订阅失败：{ex.Message}");
				return Retryable;
			}
		}
		LogLocalFallback("DeleteIoSubscribedByParams");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.DeleteIoSubscribedByParams(moduleId, ioName) ? Ok : ParamNotExist;
	}

	internal static int GetBinaryLength(uint moduleId, ref ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO info)
	{
		string binaryName = ReadFixedName(info.strName);
		byte[] data;
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 长度查询没有独立命令：原厂 SM_GetBinaryLength 直接下发 3027（0xbd3）取数据后
			// 只回填长度（05821_18066f3c0_FUN_18066f3c0.c:0x7b-0x98 调 (param_1+0x23a0)(0xbd3,...)，
			// 0x1c7 处把返回长度写进 param_3+0x100）。这里照此走同一远端读取。
			try
			{
				if (!remote.TryGetBinaryData(moduleId, binaryName, out data, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端读二进制参数长度失败：{ex.Message}");
				return Retryable;
			}
		}
		else
		{
			if (remote != null)
			{
				LogRemoteBusinessDeferredOnce();
			}
			ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
			if (!backend.TryGetBinaryParam(moduleId, binaryName, out data) || data == null)
			{
				return ParamNotExist;
			}
		}
		info.nBinaryLength = (uint)data.Length;
		return Ok;
	}

	internal static int GetBinaryData(uint moduleId, ref ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO info)
	{
		string binaryName = ReadFixedName(info.strName);
		byte[] data;
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：二进制参数由服务端回传（原厂 3027，证据见 SevPlatformClient.CommandGetBinaryData）。
			try
			{
				if (!remote.TryGetBinaryData(moduleId, binaryName, out data, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端读二进制参数失败：{ex.Message}");
				return Retryable;
			}
		}
		else
		{
			if (remote != null)
			{
				LogRemoteBusinessDeferredOnce();
			}
			if (!TryReadBinaryValue(moduleId, binaryName, out data) || data == null)
			{
				return ParamNotExist;
			}
		}
		if (data.Length > info.nBinaryDataMallocSize)
		{
			// 调用方应先经 IMVS_GetBinaryLength 申请容量；容量不足属于调用方用法错误，直接报错不截断。
			throw new InvalidOperationException($"二进制参数 {binaryName} 长度 {data.Length} 超过调用方缓冲 {info.nBinaryDataMallocSize}");
		}
		if (data.Length != 0 && info.pBinaryData != IntPtr.Zero)
		{
			Marshal.Copy(data, 0, info.pBinaryData, data.Length);
		}
		info.nBinaryLength = (uint)data.Length;
		return Ok;
	}

	/// <summary>
	/// 读取二进制值（服务端本地体，3027 case 与 <see cref="GetBinaryData"/> 共用）：
	/// 模块动态 IO 定义（原厂协议）DynamicInData/DynamicOutData 不落参数表，由服务端按
	/// 模块端口声明动态组装 XML（原厂 AssembModuIOInfoProtocol 05907_180692220 同语义；
	/// 客户端 CM_GetModuInputIOInfo 04966_180626770 消费）；其余键查模块参数表。
	/// </summary>
	private static bool TryReadBinaryValue(uint moduleId, string binaryName, out byte[] data)
	{
		data = null;
		if (string.Equals(binaryName, SevPlatformClient.DynamicInDataParamName, StringComparison.Ordinal)
			|| string.Equals(binaryName, SevPlatformClient.DynamicOutDataParamName, StringComparison.Ordinal))
		{
			int ioClass = binaryName == SevPlatformClient.DynamicInDataParamName ? 1 : 2;
			ISevPlatformHostBackend dynamicBackend = SevPlatformHostBackend.Engine;
			IList<SevModuleIoPort> dynamicPorts = dynamicBackend?.GetModuleIoPorts(moduleId, ioClass);
			if (dynamicPorts == null)
			{
				return false;
			}
			data = SevModuleIoPortCodec.Serialize(dynamicPorts, ioClass);
			return true;
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend != null && backend.TryGetBinaryParam(moduleId, binaryName, out data) && data != null;
	}

	private static string ReadFixedName(byte[] buffer)
	{
		if (buffer == null)
		{
			return string.Empty;
		}
		return Encoding.UTF8.GetString(buffer).TrimEnd('\0');
	}

	/// <summary>
	/// 执行线程：对应原厂 <c>CiMVSWorkJob::StartRun</c> 里 <c>_beginthreadex</c> 创建的
	/// <c>m_hSolutionThread</c>（高优先级、事件驱动）。
	///
	/// 原厂执行链是「调用方投递 → 方案线程执行 → 结果经回调通道回宿主」，
	/// 托管侧 <c>SyncExecuteOnce</c> 只用 <c>PrecisionWait</c> 等状态回调，不自己跑模块。
	/// 这里保持同样形状：调用方只入队，模块在后台线程执行。
	/// </summary>
	private static readonly BlockingCollection<Action> ExecutionQueue =
		new BlockingCollection<Action>(new System.Collections.Concurrent.ConcurrentQueue<Action>());

	private static readonly Thread ExecutionThread = StartExecutionThread();

	private static Thread StartExecutionThread()
	{
		Thread thread = new Thread(() =>
		{
			foreach (Action work in ExecutionQueue.GetConsumingEnumerable())
			{
				try
				{
					work();
				}
				catch (Exception ex)
				{
					// 单个任务失败不影响后续任务；任务自身负责上报状态。
					LogHelper.Error($"执行线程任务失败:{ex.Message}\r\n{ex.StackTrace}");
				}
			}
		})
		{
			IsBackground = true,
			Name = "SevSolutionThread"
		};
		// 原厂对方案线程 SetHighPriority；托管侧取 AboveNormal，避免与 UI 线程抢占到卡顿。
		try
		{
			thread.Priority = ThreadPriority.AboveNormal;
		}
		catch (Exception)
		{
			// 优先级设置在某些运行环境不被允许，属非关键项。
		}
		thread.Start();
		return thread;
	}

	/// <summary>
	/// 投递一次流程执行（原厂 <c>IMVS_ExecuteOnce_V30</c> 语义：组消息投递后立即返回）。
	/// 调用方（<c>ProcessManager.SyncExecuteOnce</c>）随后用 <c>PrecisionWait</c> 等
	/// 执行结束时上报的 <c>nWorkStatus=0</c>。
	/// </summary>
	internal static int ExecuteProcedureAsync(uint processId)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（P0 域 1）：单流程执行投原厂 1030（SM_ExecuteOnce_V30，字节扫描取证）。
			string body = remote.Request(
				SevPlatformClient.CommandExecuteOnceV30,
				processId.ToString(CultureInfo.InvariantCulture));
			if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
			{
				return remoteCode;
			}
			return body != null && body.StartsWith("OK", StringComparison.Ordinal) ? Ok : Fail(Retryable);
		}
		LogLocalFallback("ExecuteProcedureAsync");
		if (SevPlatformHostBackend.Engine == null)
		{
			return Retryable;
		}
		ExecutionQueue.Add(() => ExecuteProcedureCore(processId));
		return Ok;
	}

	/// <summary>
	/// 执行一次流程（同步体）：驱动托管执行器后上报「空闲 + 执行是否正常 + 流程耗时」工作状态，
	/// 让 ProcessManager 的运行等待标志与 SevSolution 的流程状态都走原有回调链路。
	/// 模块执行失败按「执行异常」上报（流程 NG），不再抛到全局异常框。
	/// </summary>
	internal static int ExecuteProcedure(uint processId)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：同 ExecuteProcedureAsync 的远端投递（服务端执行完才应答，天然同步）。
			string body = remote.Request(
				SevPlatformClient.CommandExecuteOnce,
				processId.ToString(CultureInfo.InvariantCulture));
			if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
			{
				return remoteCode;
			}
			return body != null && body.StartsWith("OK", StringComparison.Ordinal) ? Ok : Fail(Retryable);
		}
		LogLocalFallback("ExecuteProcedure");
		return ExecuteProcedureCore(processId);
	}

	/// <summary>
	/// 执行互斥：原厂同一方案在同一时刻只有一轮执行（方案线程串行消费），
	/// 连续运行与单次投递共用同一把闸，避免两路同时推进执行计数。
	/// </summary>
	private static readonly SemaphoreSlim ExecutionGate = new SemaphoreSlim(1, 1);

	private static int ExecuteProcedureCore(uint processId)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		ExecutionGate.Wait();
		Stopwatch watch = Stopwatch.StartNew();
		bool isNormal = false;
		uint executeCount = 0u;
		try
		{
			// 原厂服务端在执行开始时把该流程标为工作状态 1，查询（1054）据此回答。
			SetProcessWorkStatus(processId, 1u);
			if (!backend.TryExecuteProcedure(processId, out isNormal, out executeCount))
			{
				return Fail(ParamNotExist);
			}
			return Ok;
		}
		catch (Exception ex)
		{
			// 执行期异常按「流程 NG」上报，不让异常逃逸到调用栈——否则等待方永远收不到完成状态。
			isNormal = false;
			LogHelper.Error($"流程执行异常:流程={processId} {ex.Message}\r\n{ex.StackTrace}");
			return Fail(Retryable);
		}
		finally
		{
			watch.Stop();
			// 先释放执行闸，再上报状态：上报走回调链，万一回调抛异常也不能把闸锁死。
			ExecutionGate.Release();
			// 原厂服务端在方案运行结束时把模块结果列回传给客户端（0x811 → infoType 23）。
			// 两进程下客户端不执行算法，这是它拿到端口值与图像共享内存名的唯一通道。
			//
			// 顺序必须是「结果先、状态后」，依据原厂客户端代码：
			// ModuleResultView.OnPreduceResultCallBackArrived 收到 nWorkStatus=0 时立即
			// UpdateRender → TryGetImage("SelectedImage") 取本轮图像并交换形状仓库
			// （decompiled/WpfControls/VMControls.WPF/ModuleResultView.xaml.cs:650-696）。
			// 它没有「等结果到齐再补一次」的分支，说明原厂服务端在推 nWorkStatus=0 之前
			// 本轮结果已经落到客户端仓库；反过来先推状态，客户端交换到的是上一轮数据，
			// 表现为「新图 + 上一轮框/轮廓」（实测：轮=13 于 .837 渲染、轮 13 数据 .848 才到）。
			BroadcastExecutionResult(processId, executeCount, isNormal);
			// 原厂契约：一次执行结束必须推一次 nWorkStatus=0；这是 ProcessManager.SyncExecuteOnce
			// 唯一释放等待（mProcessRunFlag）的通道，无论成功/失败/异常都不能漏。
			ReportIdle(processId, isNormal, executeCount, (float)watch.Elapsed.TotalMilliseconds);
		}
	}

	/// <summary>执行单个模块（原厂 IMVS_SelfExecuteOneModule）。</summary>
	internal static int ExecuteModule(uint moduleId)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2（P0 域 1）：单模块自执行投原厂 1013（SM_SelfExecuteOneModule），服务端同步执行完应答。
			string body = remote.Request(
				SevPlatformClient.CommandSelfExecuteModule,
				moduleId.ToString(CultureInfo.InvariantCulture));
			if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
			{
				return remoteCode;
			}
			return body != null && body.StartsWith("OK", StringComparison.Ordinal) ? Ok : Fail(ParamNotExist);
		}
		LogLocalFallback("ExecuteModule");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryExecuteModule(moduleId))
		{
			return Fail(ParamNotExist);
		}
		return Ok;
	}

	/// <summary>
	/// 取错误码文案（原厂 IMVS_PF_GetErrorMsg）：调用方用 PtrToStringAnsi 读取且不释放返回值，
	/// 因此按错误码缓存一块非托管字符串（进程内复用，避免每次调用泄漏）。
	/// </summary>
	internal static IntPtr GetErrorMsg(int errorCode)
	{
		lock (SyncRoot)
		{
			if (ErrorMessages.TryGetValue(errorCode, out IntPtr cached))
			{
				return cached;
			}
			string text = SunEyeVision.ErrorCode.ErrorCodeInfo.GetErrorInfo(errorCode);
			IntPtr pointer = Marshal.StringToHGlobalAnsi(text ?? string.Empty);
			ErrorMessages[errorCode] = pointer;
			return pointer;
		}
	}

	/// <summary>
	/// 脚本上报数据（原厂 IMVS_ReportData）：把脚本产生的数据交给平台脚本上报回调链。
	/// 原厂由脚本进程经通信层发给服务端；本产品同进程，直接转后端。
	/// </summary>
	internal static int ReportGlobalScriptData(IntPtr pData, uint nDataLen)
	{
		LogLocalFallback("ReportGlobalScriptData");
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return Fail(Retryable);
		}
		ImvsSdkDefine.IMVS_GLOBALSCRIPT_REPORTDATA_INFO info = new ImvsSdkDefine.IMVS_GLOBALSCRIPT_REPORTDATA_INFO
		{
			pData = pData,
			nDataLen = nDataLen,
			nReserved = new uint[4]
		};
		return backend.TryReportGlobalScriptData(info) ? Ok : Fail(ParamNotExist);
	}

	/// <summary>
	/// 上报流程空闲状态。
	/// <paramref name="executeCount"/> 必须是本次执行的次数：渲染侧用它与模块写端口时的计数比对
	/// （ModuleResultView 在 nWorkStatus==0 时按该计数触发缓存交换），给错会导致画面不刷新。
	/// </summary>
	private static void ReportIdle(uint processId, bool isNormal = true, uint executeCount = 0, float processTime = 0f)
	{
		// 状态表与回调同批更新：查询（1054）与推送必须看到同一个值。
		SetProcessWorkStatus(processId, 0u);
		ImvsSdkDefine.IMVS_MODULE_WORK_STAUS status = new ImvsSdkDefine.IMVS_MODULE_WORK_STAUS
		{
			nWorkStatus = 0u,
			nProcessID = processId,
			// 原厂由服务端回填流程耗时；本产品在 seam 处计时，nIsTimeValid=1 表示该值有效。
			nIsTimeValid = (processTime > 0f) ? 1u : 0u,
			fProcessTime = processTime,
			nExecuteCount = executeCount,
			strReCommand = new byte[16],
			nIsExecuteNormal = isNormal ? 1u : 0u,
			nReserved = new uint[3]
		};
		CSevObjectBase.RaiseWorkStatus(status);
		// 原厂由服务端在同一时刻向订阅客户端推送工作状态宏 2003
		// （CServerManager::ParseWorkStateInfo 按 "%u-%u-%f" 解析：
		// 工作状态、流程 ID、流程耗时；<c>06061_1806c2eb0</c>）。
		// 模式 0 没有监听（_server 为 null）时无事可做；模式 1 时广播给远端客户端。
		BroadcastWorkStatus(status);
	}

	/// <summary>
	/// 服务端向订阅客户端广播工作状态宏 2003（忙碌/空闲同一通道，原厂
	/// <c>CServerManager::ParseWorkStateInfo</c>，<c>06061_1806c2eb0</c>）。
	/// 客户端没有监听时为空操作。
	/// </summary>
	internal static void BroadcastWorkStatus(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS status)
	{
		SevPlatformServer server = _server;
		server?.Broadcast(2003u, status.nWorkStatus, status.nProcessID, status.fProcessTime, status.nExecuteCount);
	}

	/// <summary>
	/// 服务端把本轮模块结果回传客户端（原厂 <c>0x811</c> → 客户端 <c>infoType 23</c>）。
	/// 图像项只带共享内存名与长度，客户端按名读取，不复制像素。
	/// 客户端进程没有监听（<c>_server</c> 为 null）时直接跳过。
	/// </summary>
	private static void BroadcastExecutionResult(uint processId, uint executeCount, bool isNormal)
	{
		SevPlatformResultPayload payload = SevPlatformHostBackend.Engine?.BuildExecutionResult(processId, executeCount, isNormal);
		if (payload == null)
		{
			return;
		}
		SevPlatformServer server = _server;
		if (server == null)
		{
			// 【全链路对齐原厂】单进程 = 原厂同进程起服务端（IMVS_CREATE_HANDLE nHandleType=1），
			// 没有网络监听但服务端语义照走：构造的结果不经 2065 网络，改为在当前进程内
			// 直接投给客户端的 ApplyExecutionResult，与双进程走同一条下游回灌链
			// （ApplyExecutionResult → OnModuleResultCallBack → SetValue）。
			// 这样单/双进程共用一套 C/S 结果回传，消除此前 server==null 直接 return、
			// 单进程改走自研异步 dispatcher 抢跑状态推送、导致"结果先/状态后"顺序错乱的分叉。
			SevPlatformHostBackend.Engine?.ApplyExecutionResult(payload, writeCache: false);
			return;
		}
		LogHelper.Info($"[平台服务端] 回传模块结果：流程={processId} 执行号={executeCount} 模块数={payload.Modules.Count}");
		server.Broadcast(2065u, payload.Serialize());
	}

	/// <summary>
	/// 服务端把脚本渲染命令经原厂 5000 数据推送帧回灌客户端（原厂 ParsePubBuf 的
	/// <c>ParseDataLenInfo</c> 分支，06044_1806be0c0:87-107）。无监听进程返回 false。
	/// </summary>
	internal static bool BroadcastScriptRender(string payload)
	{
		SevPlatformServer server = _server;
		if (server == null || string.IsNullOrEmpty(payload))
		{
			return false;
		}
		server.Broadcast(RenderPushMacroForScript, payload);
		return true;
	}

	private const uint RenderPushMacroForScript = 5000u;

	/// <summary>
	/// 连续运行的一个流程任务。原厂由服务端按固定周期触发，
	/// 实测周期 94–110ms（起点到起点），停止为「排空当前轮后不再发起」。
	/// </summary>
	private sealed class ContinuousRunTask
	{
		public readonly CancellationTokenSource Cancellation = new CancellationTokenSource();

		public readonly object Gate = new object();

		public Task Loop;

		public uint IntervalMs;
	}

	/// <summary>连续运行默认间隔（毫秒）。原厂实测周期约 100ms，取服务端 ini ProcessContinueExecuteInterval，
	/// 可由 IMVS_SetContinousRunInterval 覆盖。</summary>
	internal static uint DefaultContinuousIntervalMs { get; private set; } = (uint)SevServerSettings.ProcessContinueExecuteIntervalMs;

	/// <summary>
	/// 最近一次主链失败的错误码（原厂 <c>IMVS_GetLastError</c> 的数据来源）。
	/// 记录范围限定在执行/方案/导入导出/结果查询四条主链：这些链的失败返回统一经 <see cref="Fail"/>。
	/// 其余入口的错误由各自的返回码表达，不写入这里（避免把一次无关失败当成全局状态）。
	/// </summary>
	internal static int LastErrorCode { get; private set; }

	/// <summary>记录主链错误并原样返回错误码（调用方照常判断返回值）。</summary>
	internal static int Fail(int errorCode)
	{
		if (errorCode != Ok)
		{
			LastErrorCode = errorCode;
		}
		return errorCode;
	}

	/// <summary>清空最近错误（原厂在成功调用后不再返回上一次错误）。</summary>
	internal static void ClearLastError()
	{
		LastErrorCode = Ok;
	}

	/// <summary>最近错误的文案；没有错误时返回空串。</summary>
	internal static string GetLastErrorText()
	{
		if (LastErrorCode == Ok)
		{
			return string.Empty;
		}
		return SunEyeVision.ErrorCode.ErrorCodeInfo.GetErrorInfo(LastErrorCode) ?? string.Empty;
	}

	/// <summary>
	/// 设置连续运行默认间隔（原厂 IMVS_SetContinousRunInterval 的无流程 ID 版本）。
	/// 原厂该入口设置的是服务端全局默认值，新启动的连续运行按它取间隔；
	/// 传 0 恢复默认（原厂对 0 不设死值，等同「用默认」）。
	/// </summary>
	internal static int SetDefaultContinuousInterval(uint intervalMs)
	{
		uint interval = intervalMs == 0u ? 100u : intervalMs;
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：连续运行由服务端驱动，间隔必须落在服务端（原厂 1009，报文 "%d-%u"）。
			// 本地镜像保留一份，供设置页经 GetProcContinousRunInterval 读回。
			try
			{
				if (!remote.SetContinuousRunInterval(interval, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端设置连续运行间隔失败：{ex.Message}");
				return Retryable;
			}
		}
		lock (ContinuousRuns)
		{
			DefaultContinuousIntervalMs = interval;
		}
		LogHelper.Info($"连续运行默认间隔设置为 {DefaultContinuousIntervalMs}ms");
		return Ok;
	}

	private static readonly Dictionary<uint, ContinuousRunTask> ContinuousRuns = new Dictionary<uint, ContinuousRunTask>();

	/// <summary>每流程的连续运行间隔配置（未启动时先记下，启动时生效）。</summary>
	private static readonly Dictionary<uint, uint> ContinuousIntervals = new Dictionary<uint, uint>();

	/// <summary>
	/// 启动连续运行（原厂 IMVS_ContinousRunStart_V30）。
	/// 已有任务时只更新间隔，不重复起线程（原厂对重复 start 不报错）。
	/// </summary>
	internal static int ContinousRunStart(uint processId, uint intervalMs)
	{
		LogLocalFallback("ContinousRunStart");
		if (SevPlatformHostBackend.Engine == null)
		{
			return Fail(Retryable);
		}		lock (ContinuousRuns)
		{
			uint interval = intervalMs;
			if (interval == 0u && ContinuousIntervals.TryGetValue(processId, out uint configured))
			{
				interval = configured;
			}
			if (interval == 0u)
			{
				interval = DefaultContinuousIntervalMs;
			}
			ContinuousIntervals[processId] = interval;
			LogHelper.Info($"连续运行开始:流程={processId} 间隔={interval}ms");
			if (ContinuousRuns.TryGetValue(processId, out ContinuousRunTask existing))
			{
				lock (existing.Gate)
				{
					existing.IntervalMs = interval;
				}
				return Ok;
			}
			ContinuousRunTask run = new ContinuousRunTask
			{
				IntervalMs = interval
			};
			ContinuousRuns.Add(processId, run);
			run.Loop = Task.Factory.StartNew(() => ContinuousLoop(processId, run), TaskCreationOptions.LongRunning);
		}
		return Ok;
	}

	/// <summary>方案级连续执行（原厂 IMVS_ContinousRunStart：无流程参数，覆盖全部流程）。</summary>
	internal static int ContinousRunStartAll(uint intervalMs)
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：连续运行由服务端驱动（原厂 1007 无参）。客户端**不能再起本地循环**——
			// 本地循环调 ExecuteProcedureCore，在客户端没有模块对象图，等于两端各跑一遍。
			return RemoteStartContinuousRun();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		uint[] ids = backend.GetProcedureIds();
		if (ids == null)
		{
			return Fail(ParamNotExist);
		}
		foreach (uint id in ids)
		{
			int ret = ContinousRunStart(id, intervalMs);
			if (ret != Ok)
			{
				return ret;
			}
		}
		return Ok;
	}

	/// <summary>方案级单次执行（原厂 IMVS_ExecuteOnce：覆盖全部流程，逐个同步执行）。</summary>
	internal static int ExecuteAllProcedures()
	{
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：引擎在服务端进程内，执行必须投到对端。
			// 原厂 SM_ExecuteOnce 就是发 "1003"（无字段）由服务端执行全部流程。
			string body = remote.Request(SevPlatformClient.CommandExecuteOnce, null);
			if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
			{
				return remoteCode;
			}
			return body != null && body.StartsWith("OK", StringComparison.Ordinal) ? Ok : Fail(ParamNotExist);
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		uint[] ids = backend.GetProcedureIds();
		if (ids == null)
		{
			return Fail(ParamNotExist);
		}
		int last = Ok;
		foreach (uint id in ids)
		{
			int ret = ExecuteProcedure(id);
			if (ret != Ok)
			{
				last = ret;
			}
		}
		return last;
	}

	/// <summary>更新某个流程的工作状态（1=执行中、0=空闲）。</summary>
	private static void SetProcessWorkStatus(uint processId, uint status)
	{
		lock (ProcessWorkStatuses)
		{
			ProcessWorkStatuses[processId] = status;
		}
	}

	/// <summary>读某个流程的工作状态（调用方需已持有 <see cref="ProcessWorkStatuses"/> 的锁）。</summary>
	private static uint ReadProcessWorkStatus(uint processId)
	{
		return ProcessWorkStatuses.TryGetValue(processId, out uint status) ? status : 0u;
	}

	/// <summary>
	/// 查询流程工作状态（原厂 <c>IMVS_PF_GetProcessWorkStatus</c>，<c>05290_1806445d0</c> →
	/// <c>CClientManager::PF_GetProcessWorkStatus</c>）：句柄无效回 <c>0xE0000006</c>，
	/// 流程 ID 非法回 <c>0xE0000001</c>（<c>05925_180696cc0</c> 的
	/// <c>Assertion Failed: int(nProcessID) &gt; PROCEDURE_ID_INVALID</c>）。
	/// 模式 2 走命令 <b>1054</b>（报文 <c>"%d-%d"</c>，应答 <c>"OK-&lt;状态&gt;"</c>）；
	/// 本地模式直接读与推送同源的状态表。
	/// </summary>
	internal static int GetProcessWorkStatus(IntPtr handle, uint processId, out int workStatus)
	{
		workStatus = 0;
		if (handle == IntPtr.Zero || handle != _handle)
		{
			return unchecked((int)0xE0000006);
		}
		if (processId == 0u)
		{
			return unchecked((int)0xE0000001);
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			string body = remote.Request(
				SevPlatformClient.CommandGetProcessWorkStatus,
				processId.ToString(CultureInfo.InvariantCulture));
			if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
			{
				return remoteCode;
			}
			string[] replyFields = SevPlatformFrameCodec.SplitFields(body, '-');
			if (replyFields.Length < 2 || !replyFields[0].StartsWith("OK", StringComparison.Ordinal))
			{
				return unchecked((int)0xE0000109);
			}
			return int.TryParse(replyFields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out workStatus)
				? Ok
				: unchecked((int)0xE0000109);
		}
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		lock (ProcessWorkStatuses)
		{
			workStatus = (int)ReadProcessWorkStatus(processId);
		}
		return Ok;
	}

	/// <summary>
	/// 查询模块状态里的「回调结果标志」（原厂 <c>IMVS_PF_GetCallBackModuResStatus</c>，
	/// <c>05263_180642d50</c> → <c>SM_GetModuleState</c>，<c>05859_1806780b0</c>）：
	/// 入口句柄无效回 <c>0xE0000006</c>；内部应答三段（<c>OK</c> / <c>nEnableFlag</c> / <c>nCallBackFlag</c>，
	/// <c>:130-145</c>），本入口只暴露第三段。模式 2 走命令 <b>1039</b>，本地模式读与
	/// <c>IMVS_SetReportModuleResult</c> 同一份开关（<see cref="ISevPlatformHostBackend.IsReportModuleResultEnabled"/>）。
	/// </summary>
	internal static int GetCallBackModuResStatus(IntPtr handle, uint moduleId, out int callBackFlag)
	{
		callBackFlag = 0;
		if (handle == IntPtr.Zero || handle != _handle)
		{
			return unchecked((int)0xE0000006);
		}
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			string body = remote.Request(
				SevPlatformClient.CommandGetModuleState,
				moduleId.ToString(CultureInfo.InvariantCulture));
			if (SevPlatformFrameCodec.TryParseError(body, out int remoteCode))
			{
				return remoteCode;
			}
			string[] replyFields = SevPlatformFrameCodec.SplitFields(body, '-');
			if (replyFields.Length < 3 || !replyFields[0].StartsWith("OK", StringComparison.Ordinal))
			{
				return unchecked((int)0xE0000109);
			}
			return int.TryParse(replyFields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out callBackFlag)
				? Ok
				: unchecked((int)0xE0000109);
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (remote != null)
		{
			LogRemoteBusinessDeferredOnce();
		}
		callBackFlag = backend.IsReportModuleResultEnabled(moduleId) ? 1 : 0;
		return Ok;
	}

	/// <summary>连续运行循环：固定周期（起点到起点）执行一轮并上报空闲状态。</summary>
	private static void ContinuousLoop(uint processId, ContinuousRunTask run)
	{
		CancellationToken token = run.Cancellation.Token;
		while (!token.IsCancellationRequested)
		{
			Stopwatch watch = Stopwatch.StartNew();
			// 与单次投递共用执行闸与状态上报（原厂连续执行同样由方案线程串行消费）。
			int ret = ExecuteProcedureCore(processId);
			watch.Stop();
			if (ret == ParamNotExist)
			{
				// 流程已不存在：结束连续任务，避免空转。
				break;
			}
			uint interval;
			lock (run.Gate)
			{
				interval = run.IntervalMs;
			}
			long remaining = (long)interval - watch.ElapsedMilliseconds;
			if (remaining > 0L)
			{
				token.WaitHandle.WaitOne((int)remaining);
			}
		}
		lock (ContinuousRuns)
		{
			ContinuousRuns.Remove(processId);
		}
		run.Cancellation.Dispose();
	}

	/// <summary>
	/// 停止一个流程的连续运行（原厂 IMVS_StopExecute_V30）。
	/// 语义：停止发起新一轮，等待当前轮执行完再返回（排空当前轮）。
	/// <paramref name="waitTime"/> 为原厂 nWaitTime（秒），调用方固定传 3。
	/// </summary>
	internal static int StopExecute(uint processId, uint waitTime)
	{
		LogLocalFallback("StopExecute");
		ContinuousRunTask run;
		lock (ContinuousRuns)
		{
			if (!ContinuousRuns.TryGetValue(processId, out run))
			{
				return Ok;
			}
			ContinuousRuns.Remove(processId);
		}
		try
		{
			run.Cancellation.Cancel();
		}
		catch (ObjectDisposedException)
		{
			// 循环已自行退出并释放令牌源，无需再停。
		}
		int waitMs = (int)(waitTime == 0u ? 3u : Math.Min(waitTime, 60u)) * 1000;
		try
		{
			run.Loop?.Wait(waitMs);
		}
		catch (AggregateException)
		{
			// 循环内部已记录异常，这里只为等待退出。
		}
		LogHelper.Info($"连续运行停止:流程={processId} 等待={waitMs}ms");
		return Ok;
	}

	/// <summary>停止全部连续运行（原厂 IMVS_StopExecute 无流程 ID 版本）。</summary>
	internal static int StopExecuteAll(uint waitTime)
	{
		LogLocalFallback("StopExecuteAll");
		uint[] processIds;
		lock (ContinuousRuns)
		{
			processIds = new uint[ContinuousRuns.Count];
			ContinuousRuns.Keys.CopyTo(processIds, 0);
		}
		foreach (uint processId in processIds)
		{
			StopExecute(processId, waitTime);
		}
		return Ok;
	}

	/// <summary>设置连续运行间隔（原厂 IMVS_SetContinousRunInterval_V30）。</summary>
	internal static int SetContinuousInterval(uint processId, uint intervalMs)
	{
		uint interval = intervalMs == 0u ? DefaultContinuousIntervalMs : intervalMs;
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			// 模式 2：连跑的循环在服务端，间隔必须写服务端（原厂 1033，报文 "%d-%u-%u"）。
			try
			{
				if (!remote.SetContinuousRunIntervalV30(processId, interval, out int remoteCode))
				{
					return remoteCode != 0 ? remoteCode : Retryable;
				}
			}
			catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
			{
				LogHelper.Error($"远端设置流程连续运行间隔失败：{ex.Message}");
				return Retryable;
			}
		}
		lock (ContinuousRuns)
		{
			ContinuousIntervals[processId] = interval;
			if (ContinuousRuns.TryGetValue(processId, out ContinuousRunTask run))
			{
				lock (run.Gate)
				{
					run.IntervalMs = interval;
				}
			}
		}
		return Ok;
	}

	/// <summary>读取连续运行间隔（原厂 IMVS_GetProcContinousRunInterval）。</summary>
	internal static int GetContinuousInterval(uint processId, ref uint intervalMs)
	{
		LogLocalFallback("GetContinuousInterval");
		lock (ContinuousRuns)
		{
			if (ContinuousRuns.TryGetValue(processId, out ContinuousRunTask run))
			{
				lock (run.Gate)
				{
					intervalMs = run.IntervalMs;
				}
				return Ok;
			}
			if (ContinuousIntervals.TryGetValue(processId, out uint configured))
			{
				intervalMs = configured;
				return Ok;
			}
		}
		intervalMs = DefaultContinuousIntervalMs;
		return Ok;
	}

	/// <summary>释放平台返回的动态内存：本产品的数据块都由本类在非托管堆分配，统一按 HGlobal 释放。</summary>
	internal static int ReleaseDynamicMemory(IntPtr pData)
	{
		if (pData != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(pData);
		}
		return Ok;
	}

	private static byte[] CopyFixed(byte[] source, int size)	{
		byte[] array = new byte[size];
		if (source == null)
		{
			return array;
		}
		Array.Copy(source, array, Math.Min(source.Length, size));
		return array;
	}

	/// <summary>本产品不存在「被其它客户端接管」的场景，固定返回未接管。</summary>
	internal static int GetTakeoverStatus(ref ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO info)
	{
		info.nTakeoverStatus = 0u;
		info.nReserved = new uint[4];
		return Ok;
	}

	/// <summary>平台概要信息：无方案、无密码。</summary>
	internal static int GetPlatformDetailedInfo(ref ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO info)
	{
		info.strSolutionPath = Fill(string.Empty, 780);
		info.strPassWord = Fill(string.Empty, 32);
		info.nReserved = new uint[4];
		return Ok;
	}

	internal static int FillVersionInfo(ref uint year, ref uint month, ref uint day)
	{
		year = 4u;
		month = 4u;
		day = 0u;
		return Ok;
	}

	/// <summary>本产品不启用「平台侧自动加载上次方案」，固定返回不自动加载。</summary>
	internal static int GetAutoLoadSolution(ref ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO info)
	{
		LogLocalFallback("GetAutoLoadSolution");
		info.nIfAutoLoad = 0u;
		info.strSolutionPath = Fill(string.Empty, 780);
		info.strPassWord = Fill(string.Empty, 32);
		info.nExecuteStatus = 0u;
		info.nReserved = new uint[4];
		return Ok;
	}

	/// <summary>本产品不使用硬件加密狗，固定上报「无授权狗」。</summary>
	internal static int GetDongleInfo(ref ImvsSdkDefine.IMVS_DONGLE_INFO info)
	{
		info.nDongleStatus = 0;
		info.strDongleType = Fill(string.Empty, 16);
		info.nCameraNum = 0;
		info.nRemainTime = 0;
		info.nDongleSeries = 0;
		info.strDongleSerialNo = Fill(string.Empty, 16);
		// 授权语言种类：原厂按狗给出（0=仅中文，1=多语言）。本产品不接狗，
		// 按既有「不实现狗即不做授权限制」口径报多语言可用，否则帮助菜单会被
		// MainWindowData.DoChangeLanguage(0) 隐藏语言切换并强制回中文。
		info.nSoftLanguage = 1;
		info.nReserved = new uint[3];
		return Ok;
	}

	/// <summary>
	/// 填充模块端口声明：按调用方约定在非托管堆上分配 IMVS_MODULE_IO_INFO_LIST 并写回指针，
	/// 由调用方读完结构后自行 Marshal.FreeHGlobal（原厂同样由服务端分配、客户端释放）。
	/// 模块存在但没有端口声明时返回 0 项、指针留空，调用方据此得到 null 而不是伪造端口。
	/// </summary>
	internal static int FillModuleIOInfo(uint moduleId, int ioClass, ref IntPtr pstModuIOInfo)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return Retryable;
		}
		// 模式 2（UI 客户端）：模块在服务端，IO 定义按原厂协议取——
		// CM_GetModuInputIOInfo（04966_180626770）= 3027 GetBinaryData + "DynamicInData"，
		// 输出侧 04967_180626c60 = 3027 + "DynamicOutData"；应答 XML 解析回端口树后本地打包。
		SevPlatformClient remote;
		lock (SyncRoot)
		{
			remote = _client;
		}
		IList<SevModuleIoPort> ports;
		if (RemoteBusinessOperationsEnabled && remote != null)
		{
			string dynamicParamName = ioClass == 1
				? SevPlatformClient.DynamicInDataParamName
				: SevPlatformClient.DynamicOutDataParamName;
			if (!remote.TryGetBinaryData(moduleId, dynamicParamName, out byte[] xml, out int remoteCode))
			{
				return remoteCode != 0 ? remoteCode : Retryable;
			}
			try
			{
				ports = SevModuleIoPortCodec.Deserialize(xml);
			}
			catch (InvalidCastException ex)
			{
				LogHelper.Error($"模块动态 IO 定义解析失败：模块={moduleId} {ex.Message}");
				return Retryable;
			}
		}
		else
		{
			ports = backend.GetModuleIoPorts(moduleId, ioClass);
		}
		if (ports == null)
		{
			return Retryable;
		}
		pstModuIOInfo = IntPtr.Zero;
		if (ports.Count == 0)
		{
			return Ok;
		}
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST
		{
			nIoClass = ioClass,
			nNum = ports.Count,
			pstModuIoInfo = PackPortArray(ports),
			nReserved = new uint[4]
		};
		IntPtr buffer = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)));
		Marshal.StructureToPtr(list, buffer, false);
		// 所有权转移：数组指针已写进非托管结构，由调用方读完释放。
		// 不清空的话，托管侧 IMVS_MODULE_IO_INFO_LIST 的终结器会再释放一次，造成堆损坏。
		list.pstModuIoInfo = IntPtr.Zero;
		pstModuIOInfo = buffer;
		return Ok;
	}

	/// <summary>把端口声明数组打进非托管堆；组合端口的子项递归分配，读取方按 nNum 逐项读取。</summary>
	private static IntPtr PackPortArray(IList<SevModuleIoPort> ports)
	{
		int unit = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
		IntPtr array = Marshal.AllocHGlobal(unit * ports.Count);
		for (int i = 0; i < ports.Count; i++)
		{
			SevModuleIoPort port = ports[i];
			ImvsSdkDefine.IMVS_MODULE_IO_INFO info = new ImvsSdkDefine.IMVS_MODULE_IO_INFO
			{
				nDataType = port.IsCombination ? 2 : 1,
				szParamName = Fill(port.Name ?? string.Empty, 128),
				szParamType = Fill(port.TypeName ?? string.Empty, 128),
				szExtraData = Fill(port.ExtraData ?? string.Empty, 512),
				nNum = port.Children.Count,
				pstCombInfo = port.Children.Count == 0 ? IntPtr.Zero : PackPortArray(port.Children)
			};
			Marshal.StructureToPtr(info, array + i * unit, false);
		}
		return array;
	}

	private static byte[] Fill(string value, int size)
	{
		byte[] array = new byte[size];
		if (string.IsNullOrEmpty(value))
		{
			return array;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		int copy = Math.Min(bytes.Length, size - 1);
		Array.Copy(bytes, array, copy);
		return array;
	}
}
