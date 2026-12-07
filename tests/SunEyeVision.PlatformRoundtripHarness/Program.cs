using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Threading;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.PlatformRoundtripHarness;

/// <summary>
/// 平台两进程往返验证台（T6）：单 exe 双角色。
///
/// 服务端：配置驱动引擎与服务端启动（同宿主路径：StartServerByExe=1 + ServerSetting），
///   触发 CSevObjectBase 静态构造即完成 IMVS_CreateHandle(mode=1)，随后预建流程。
/// 客户端：显式 IMVS_CreateHandle(mode=2) 连接（RemoteBusiness=1 时业务命令投到对端），
///   依次执行模式 2 命令序列，每步打印返回码；非 0 记失败（ExitCode=1）。
///
/// 运行目录必须是 artifacts\Release\SunEyeVision\（引擎按 AppContext.BaseDirectory 扫描 Module(sp)）。
/// 配置（SunEyeVision.PlatformRoundtripHarness.dll.config）：
///   RemoteBusiness=1、StartServerByExe=1、ServerSetting=127.0.0.1:5556。
/// </summary>
internal static class Program
{
	private static int _failures;

	/// <summary>当前冒烟分组（矩阵按平台接缝分组统计）。</summary>
	private static string _currentGroup = "未分组";

	/// <summary>分组统计：通过/失败条数。</summary>
	private static readonly Dictionary<string, (int Pass, int Fail)> _groupStats =
		new Dictionary<string, (int, int)>(StringComparer.Ordinal);

	/// <summary>本进程角色（Main 解析），Log 按角色追加写 harness-&lt;role&gt;.log。</summary>
	private static string _roleName = "client";

	private static int Main(string[] args)
	{
		string role = GetArg(args, "--role") ?? "client";
		// 双角色共用一份程序集但模式组合不同（server=mode 1 自起监听、client=mode 2 连远端），
		// 按角色在首次 ConfigurationManager 读取前切配置文件（APP_CONFIG_FILE）。
		AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE",
			System.IO.Path.Combine(AppContext.BaseDirectory, $"harness-{role}.config"));
		_roleName = role;
		int port = int.TryParse(GetArg(args, "--port"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedPort) ? parsedPort : 5556;
		Log($"role={role} port={port}");
		try
		{
			if (role == "server")
			{
				return RunServer(port);
			}
			return RunClient(port, args);
		}
		catch (Exception ex)
		{
			Log("FATAL " + ex);
			return 2;
		}
	}

	/// <summary>服务端：配置驱动引擎初始化，再显式起模式 1 监听，预建流程，等待客户端跑完退出。</summary>
	private static int RunServer(int port)
	{
		// 触发 CSevObjectBase 静态构造（StartServerByExe=0 → 本地句柄，不起监听——
		// 双角色共用一份配置，监听由本角色显式建，避免客户端进程抢端口）。
		RuntimeHelpers.RunClassConstructor(typeof(CSevObjectBase).TypeHandle);

		// 显式起模式 1 监听（SevPlatformServer 独立于本地句柄，可后建）。
		ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO info = new ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO
		{
			nServerType = 0u,
			nHandleType = 1u,
			nPort = (ushort)port,
			nIp = IPAddrConvert.StringToInt("127.0.0.1"),
			nReserved = new uint[16]
		};
		IntPtr serverHandle = IntPtr.Zero;
		int startCode = ServerSDKAPI.IMVS_CreateHandle(ref serverHandle, ref info);
		Check("server IMVS_CreateHandle(mode=1)", startCode);
		if (startCode != 0)
		{
			return 2;
		}
		Log($"server listening on {port}");
		// 流程由客户端 1020 建（服务端对象图同步登记），这里不再预建空流程：
		// 空流程会让「执行方案内全部流程」在 CheckBeforeRun 处直接失败，掩盖真正的对象图问题。

		// 自适应等待：等客户端写出完成标记（harness-client.log 含 roundtrip done）再打印服务端对象图。
		// 只认本次启动之后写入的内容：日志为追加写，旧轮次的 "roundtrip done" 会残留，
		// 仅按 mtime 判断会在客户端刚写首行时误命中并提前退出（本轮 3026 用例即因此被断开连接）。
		string clientLog = System.IO.Path.Combine(
			AppContext.BaseDirectory, "harness-client.log");
		long initialLength = System.IO.File.Exists(clientLog)
			? new System.IO.FileInfo(clientLog).Length
			: 0L;
		DateTime waitStart = DateTime.Now;
		Log("server waiting for client roundtrip...");
		for (int waited = 0; waited < 120_000; waited += 2000)
		{
			if (System.IO.File.Exists(clientLog)
				&& System.IO.File.GetLastWriteTime(clientLog) >= waitStart)
			{
				string fullText = ReadShared(clientLog);
				if (fullText.Length > initialLength
					&& fullText.Substring((int)initialLength).Contains("roundtrip done"))
				{
					break;
				}
			}
			Thread.Sleep(2000);
		}
		DumpServerGraph(serverHandle);
		Log("server done");
		return _failures == 0 ? 0 : 1;
	}

	/// <summary>打印服务端对象图（IMVS_GetAllModuleList），验证客户端命令确实落在服务端。</summary>
	private static void DumpServerGraph(IntPtr serverHandle)
	{
		try
		{
			int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST));
			IntPtr ptr = Marshal.AllocHGlobal(size);
			try
			{
				int code = ServerSDKAPI.IMVS_GetAllModuleList(serverHandle, ptr);
				Log($"server GetAllModuleList -> 0x{code:X8}");
				if (code == 0)
				{
					ImvsSdkDefine.IMVS_MODULE_INFO_LIST result =
						Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>(ptr);
					Log($"server modules: nNum={result.nNum}");
					for (uint i = 0; i < result.nNum && i < result.astModuleInfo.Length; i++)
					{
						ImvsSdkDefine.IMVS_MODULE_INFO info = result.astModuleInfo[i];
						Log($"  module[{i}] id={info.nNodeID} proc={info.nProcessID} type={info.nModuleType} " +
							$"name={ReadFixed(info.strModuleName)} display={ReadFixed(info.strDisplayName)}");
					}
				}
			}
			finally
			{
				Marshal.FreeHGlobal(ptr);
			}
		}
		catch (Exception ex)
		{
			Log("server dump failed: " + ex.Message);
		}
	}

	/// <summary>客户端：模式 2 连接后按模式 2 命令序列往返。</summary>
	private static int RunClient(int port, string[] args)
	{
		Log($"config: RemoteBusiness={SunEyeVision.Utility.ConfigurationHelper.GetConfig("RemoteBusiness")} " +
			$"ServerSetting={SunEyeVision.Utility.ConfigurationHelper.GetConfig("ServerSetting")} " +
			$"StartServerByExe={SunEyeVision.Utility.ConfigurationHelper.GetConfig("StartServerByExe")}");
		ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO info = new ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO
		{
			nServerType = 0u,
			nClientType = 2u,
			nHandleType = 2u,
			nPort = (ushort)port,
			nIp = IPAddrConvert.StringToInt("127.0.0.1"),
			nReserved = new uint[16]
		};
		IntPtr handle = IntPtr.Zero;
		int code = ServerSDKAPI.IMVS_CreateHandle(ref handle, ref info);
		Check("client IMVS_CreateHandle(mode=2)", code);
		if (code != 0 || handle == IntPtr.Zero)
		{
			return 2;
		}

		// 1010 模块数量上限。
		Group("对象图与模块创建");
		Check("1010 IMVS_SetMaxModuleNum(100)", ServerSDKAPI.IMVS_SetMaxModuleNum(handle, 100));

		// 1020 在根下建流程（parentNodeType=1、parentNodeID=10999，同原厂 SyncAddOneModule 口径）。
		ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO addInput = DefaultAddInput(10999u, 1u, "流程1");
		ImvsSdkDefine.IMVS_MODULE_INFO moduleInfo = DefaultModuleInfo();
		code = ServerSDKAPI.IMVS_AddOneModule(handle, ref addInput, ref moduleInfo);
		Check("1020 IMVS_AddOneModule(流程1)", code);
		if (code != 0)
		{
			return Finish(handle);
		}
		uint processId = moduleInfo.nNodeID;
		Log($"client created process id={processId}");

		// 1020 在流程下建两个模块（声明包在 Release 目录：图像源 + 二值化）。
		ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO imgInput = DefaultAddInput(processId, 1u, "ImageSource");
		ImvsSdkDefine.IMVS_MODULE_INFO imgInfo = DefaultModuleInfo();
		Check("1020 IMVS_AddOneModule(ImageSource)", ServerSDKAPI.IMVS_AddOneModule(handle, ref imgInput, ref imgInfo));
		uint imageModuleId = imgInfo.nNodeID;

		ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO binInput = DefaultAddInput(processId, 1u, "ImageBinarization");
		ImvsSdkDefine.IMVS_MODULE_INFO binInfo = DefaultModuleInfo();
		Check("1020 IMVS_AddOneModule(ImageBinarization)", ServerSDKAPI.IMVS_AddOneModule(handle, ref binInput, ref binInfo));
		uint binModuleId = binInfo.nNodeID;

		if (imageModuleId == binModuleId)
		{
			Log($"FAIL module ids collide: image={imageModuleId} bin={binModuleId}");
			_failures++;
			return Finish(handle);
		}
		// 原厂模块 id 从 0 起（方案级单池，SevEngineWorld.NextModuleId），0 是合法 id，不判无效。
		Log($"client modules: image={imageModuleId} bin={binModuleId}");

		// 1018 模块改名。
		Check("1018 IMVS_SetModuDisplayName", ServerSDKAPI.IMVS_SetModuDisplayName(handle, binModuleId, "二值化1"));

		// 1005 连线。
		Check("1005 IMVS_ConnectOneModule", ServerSDKAPI.IMVS_ConnectOneModule(handle, imageModuleId, binModuleId));

		// 1011 订阅（图像源输出 → 二值化输入）。订阅在服务端同时建立端口数据流，
		// 因此保持到 1003 执行之后才撤销（原厂连接与订阅共同决定输入可用性）。
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subscribe = DefaultSubscribe(imageModuleId, binModuleId);
		IntPtr subscribePtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_SUBSCRIBE_INFO)));
		// 图像源给一张测试图，否则 1003 会在取图处失败、掩盖对象图问题。
		Check("图像源参数 AddImage", ServerSDKAPI.IMVS_SetParamValueForImageSource(
			handle, imageModuleId, "AddImage", GetTestImage(args)));
		try
		{
			Marshal.StructureToPtr(subscribe, subscribePtr, false);
			Check("1011 IMVS_SubscribeResultEx", ServerSDKAPI.IMVS_SubscribeResultEx(handle, subscribePtr));
		}
		finally
		{
			Marshal.FreeHGlobal(subscribePtr);
		}

		// 1146 查 IO 是否被订阅（远端）：服务端订阅表应返回刚经 1011 建立的那一条。
		int subscribeSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>();
		IntPtr ioSubBuffer = Marshal.AllocHGlobal(subscribeSize);
		try
		{
			for (int i = 0; i < subscribeSize; i++)
			{
				Marshal.WriteByte(ioSubBuffer, i, 0);
			}
			code = ServerSDKAPI.IMVS_QueryIOBeSubscribed(handle, binModuleId, "InImage",
				ImvsSdkDefine.IMVS_IO_BE_SUBSCRIBED_TYPE.IO_BE_SUBSCRIBED_TYPE_GENARAL, ref ioSubBuffer);
			Check("1146 IMVS_QueryIOBeSubscribed(远端)", code);
			if (code == 0)
			{
				ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subInfo =
					Marshal.PtrToStructure<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>(ioSubBuffer);
				string subInput = ReadFixed(subInfo.strSubInput);
				string subOutput = ReadFixed(subInfo.strPubOutput);
				Log($"  subscribe sub={subInfo.nSubModuleID} input={subInput} pub={subInfo.nPubModuleID} output={subOutput}");
				if (subInfo.nSubModuleID != binModuleId || subInput != "InImage")
				{
					Log("FAIL 1146 返回的订阅项与 1011 写入不一致");
					_failures++;
				}
			}
		}
		finally
		{
			Marshal.FreeHGlobal(ioSubBuffer);
		}

		// 1147 删输入端口上的参数订阅（远端）：删掉后 1146 查不到该订阅，再重建订阅供后续执行段使用。
		Check("1147 IMVS_DeleteIOBeSubscribedByParams(远端)",
			ServerSDKAPI.IMVS_DeleteIOBeSubscribedByParams(handle, binModuleId, "InImage"));
		IntPtr afterDeleteBuffer = Marshal.AllocHGlobal(subscribeSize);
		try
		{
			for (int i = 0; i < subscribeSize; i++)
			{
				Marshal.WriteByte(afterDeleteBuffer, i, 0);
			}
			code = ServerSDKAPI.IMVS_QueryIOBeSubscribed(handle, binModuleId, "InImage",
				ImvsSdkDefine.IMVS_IO_BE_SUBSCRIBED_TYPE.IO_BE_SUBSCRIBED_TYPE_GENARAL, ref afterDeleteBuffer);
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO leftover = code == 0
				? Marshal.PtrToStructure<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>(afterDeleteBuffer)
				: default;
			if (code == 0 && leftover.nSubModuleID == binModuleId)
			{
				Log("FAIL 1147 删订阅后 1146 仍能查到该订阅");
				_failures++;
			}
			else
			{
				Log($"  1147 删订阅后 1146 查不到（0x{code:X8}）");
			}
		}
		finally
		{
			Marshal.FreeHGlobal(afterDeleteBuffer);
		}

		// 重建订阅：1003 执行依赖端口数据流，不能因为验证 1147 把输入断开。
		IntPtr resubscribePtr = Marshal.AllocHGlobal(subscribeSize);
		try
		{
			Marshal.StructureToPtr(subscribe, resubscribePtr, false);
			Check("1011 重建订阅(供执行段)", ServerSDKAPI.IMVS_SubscribeResultEx(handle, resubscribePtr));
		}
		finally
		{
			Marshal.FreeHGlobal(resubscribePtr);
		}

		// 1064/1065 首层连线/订阅（原厂报文 "%d-%u-%u" = 命令、对象 ID、对象类型；
		// 05935_18069b100:93-95 / 05936_18069bce0:80-82）：服务端按对象取直属模块，
		// 应答与本进程直取同一份订阅/连线表。
		IntPtr firstLayerConnect = IntPtr.Zero;
		code = ServerSDKAPI.IMVS_GetFirstLayerModuleConnect(handle, processId, 1u, ref firstLayerConnect);
		Group("远端连线与订阅查询");
		Check("1064 IMVS_GetFirstLayerModuleConnect(远端)", code);
		if (firstLayerConnect != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(firstLayerConnect);
		}

		IntPtr firstLayerSubscribe = IntPtr.Zero;
		code = ServerSDKAPI.IMVS_GetFirstLayerModuleSubscribe(handle, processId, 1u, ref firstLayerSubscribe);
		Check("1065 IMVS_GetFirstLayerModuleSubscribe(远端)", code);
		if (code == 0 && firstLayerSubscribe != IntPtr.Zero)
		{
			ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex subHeader =
				Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex>(firstLayerSubscribe);
			Log($"  firstLayer subscribe nNum={subHeader.nNum}");
			if (subHeader.nNum < 1)
			{
				Log("FAIL 1065 首层订阅未返回 1011 建立的订阅项");
				_failures++;
			}
			Marshal.FreeHGlobal(firstLayerSubscribe);
		}

		// 1116 写一条模块参数绑定 → 1118 读回（远端）：绑定表在服务端，读回的必须是刚写的那条。
		ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST bindWrite = default;
		bindWrite.nNum = 1;
		bindWrite.astBindModuVarList = new[] { DefaultModuleBindInfo(binModuleId, "Exposure") };
		Group("参数绑定族");
		Check("1116 IMVS_SetModuleParamBinding(远端)", ServerSDKAPI.IMVS_SetModuleParamBinding(handle, bindWrite));

		ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST bindList = default;
		code = ServerSDKAPI.IMVS_GetModuleParamBindingList(handle, binModuleId, 0, 128, ref bindList);
		Check("1118 IMVS_GetModuleParamBindingList(远端)", code);
		if (code == 0)
		{
			string readName = bindList.nNum > 0 && bindList.astBindModuVarList != null
				? ReadFixed(bindList.astBindModuVarList[0].strParamName)
				: string.Empty;
			Log($"  binding total={bindList.nTotalNum} page={bindList.nNum} first={readName}");
			if (bindList.nTotalNum != 1 || readName != "Exposure")
			{
				Log("FAIL 1118 读回的绑定与 1116 写入不一致");
				_failures++;
			}
		}

		ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO_LIST bindDelete = default;
		bindDelete.nNum = 1;
		bindDelete.astBindModuVarList = new[]
		{
			new ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO
			{
				nModuleId = binModuleId,
				strParamName = Fill("Exposure", 128)
			}
		};
		Check("1117 IMVS_DelModuleParamBinding(远端)", ServerSDKAPI.IMVS_DelModuleParamBinding(handle, bindDelete));

		// 1047/1048 绑定/解绑全局变量：与 1116/1117 同一张服务端绑定表，只是分类为「全局变量」。
		ImvsSdkDefine.IMVS_SUBSCRIBE_MODU_PARAM_INFO globalBindValue =
			DefaultModuleBindInfo(binModuleId, "Exposure").stBindValue;
		ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST globalBindWrite = default;
		globalBindWrite.nNum = 1;
		globalBindWrite.astBindGlobalVarList = new[]
		{
			new ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO
			{
				nModuleId = binModuleId,
				eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_STRING,
				strParamName = Fill("Exposure", 128),
				stBindValue = globalBindValue
			}
		};
		Check("1047 IMVS_BindGlobalVarParam(远端)", ServerSDKAPI.IMVS_BindGlobalVarParam(handle, globalBindWrite));

		ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST globalBindList = default;
		code = ServerSDKAPI.IMVS_GetBindGlobalVarParam(handle, binModuleId, 0, 128, ref globalBindList);
		Check("1050 IMVS_GetBindGlobalVarParam(远端)", code);
		if (code == 0)
		{
			Log($"  global binding total={globalBindList.nTotalNum} page={globalBindList.nNum}");
			if (globalBindList.nTotalNum != 1)
			{
				Log("FAIL 1050 未读回 1047 刚写入的全局变量绑定");
				_failures++;
			}
		}

		ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST globalUnbind = default;
		globalUnbind.nNum = 1;
		globalUnbind.astBindGlobalVarList = new[]
		{
			new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO
			{
				nModuleId = binModuleId,
				eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_STRING,
				strParamName = Fill("Exposure", 128),
				stBindValue = globalBindValue
			}
		};
		Check("1048 IMVS_UnBindGlobalVarParam(远端)", ServerSDKAPI.IMVS_UnBindGlobalVarParam(handle, globalUnbind));

		ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST globalBindAfter = default;
		code = ServerSDKAPI.IMVS_GetBindGlobalVarParam(handle, binModuleId, 0, 128, ref globalBindAfter);
		if (code == 0 && globalBindAfter.nTotalNum != 0)
		{
			Log($"FAIL 1048 解绑后仍剩 {globalBindAfter.nTotalNum} 条全局变量绑定");
			_failures++;
		}
		else
		{
			Log($"OK   1048 解绑后全局变量绑定已清空（0x{code:X8}）");
		}

		// 1038 启用 + 1039 查状态。
		Check("1038 IMVS_EnableModule", ServerSDKAPI.IMVS_EnableModule(handle, binModuleId, 1u));
		uint moduleState = 0u;
		code = ServerSDKAPI.IMVS_GetModuleState(handle, binModuleId, ref moduleState);
		Check("1039 IMVS_GetModuleState", code);
		if (code == 0)
		{
			Log($"  moduleState(enable)={moduleState}");
		}

		// 1009/1033 连续运行间隔（原厂 SM_SetContinousRunInterval 0x3f1 / _V30 0x409）：
		// 模式 2 下循环在服务端，间隔必须落到服务端，否则连跑按默认 100ms 走。
		Group("连跑与执行控制");
		Check("1009 IMVS_SetContinousRunInterval(远端)", ServerSDKAPI.IMVS_SetContinousRunInterval(handle, 250u));
		Check("1033 IMVS_SetContinousRunInterval_V30(远端)",
			ServerSDKAPI.IMVS_SetContinousRunInterval_V30(handle, processId, 250u));

		// 1030/1031 连续运行启动/停止（T11b B 域，我方协议号）：启动后立即停止，
		// 验证服务端 ContinuousRunTask 起停链路（不等待执行轮次，roundtrip 只验命令往返）。
		Check("1030 IMVS_ContinousRunStart(远端)", ServerSDKAPI.IMVS_ContinousRunStart(handle));
		Check("1031 IMVS_StopExecute(远端)", ServerSDKAPI.IMVS_StopExecute(handle, 500u));

		// 1035 流程列表 / 1036 连线 / 1037 界面参数（全链路对照 P0 域 2/3，我方协议号）。
		uint serverProcessId = 0u;
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST processList = new ImvsSdkDefine.IMVS_PROCESS_INFO_LIST();
		IntPtr processBuffer = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_PROCESS_INFO_LIST)));
		try
		{
			code = ServerSDKAPI.IMVS_GetAllProcessList(handle, processBuffer);
			Group("流程与参数读写");
		Check("1035 GetAllProcessList", code);
			if (code == 0)
			{
				ImvsSdkDefine.IMVS_PROCESS_INFO_LIST filled =
					Marshal.PtrToStructure<ImvsSdkDefine.IMVS_PROCESS_INFO_LIST>(processBuffer);
				Log($"  processList nNum={filled.nNum}");
				if (filled.nNum > 0 && filled.astProcessInfo != null && filled.astProcessInfo.Length > 0)
				{
					// 服务端认定的流程 ID 才是远端命令的有效键，缓存下来给 1056 一类流程命令用。
					serverProcessId = filled.astProcessInfo[0].nProcID;
					Log($"  服务端流程 ID={serverProcessId}（客户端建流程时返回 {processId}）");
				}
			}
		}
		finally
		{
			Marshal.FreeHGlobal(processBuffer);
		}
		ImvsSdkDefine.IMVS_MODULE_ID_LIST connectIdList = default;
		connectIdList.nNum = 2;
		connectIdList.anModuleId = new uint[2064];
		connectIdList.anModuleId[0] = imageModuleId;
		connectIdList.anModuleId[1] = binModuleId;
		IntPtr connectInfo = IntPtr.Zero;
		code = ServerSDKAPI.IMVS_GetMultiModuleConnect(handle, ref connectIdList, ref connectInfo);
		Check("1036 GetMultiModuleConnect", code);
		Check("1037 SetUIParamValue", ServerSDKAPI.IMVS_SetUIParamValue(handle, binModuleId, "TestKey",
			Marshal.StringToHGlobalAnsi("abc"), 3, 3000u));
		IntPtr uiValue = IntPtr.Zero;
		uint uiLen = 0u;
		code = ServerSDKAPI.IMVS_GetUIParamValueByKey(handle, binModuleId, "TestKey", ref uiValue, ref uiLen, 3000u);
		Check("1037 GetUIParamValue(读回)", code);
		if (code == 0 && uiLen == 3)
		{
			Log("  1037 读回 3 字节一致");
		}

		// 1079 清空该对象全部界面参数（远端）：清空后 1145 必须查不到刚写的 TestKey。
		Check("1079 IMVS_DeleteAllUIParamValue(远端)",
			ServerSDKAPI.IMVS_DeleteAllUIParamValue(handle, binModuleId));
		int existAfterClear = ServerSDKAPI.IMVS_CheckUIParamExist(handle, binModuleId, "TestKey");
		if (existAfterClear == 0)
		{
			Log("FAIL 1079 清空界面参数后 1145 仍命中 TestKey");
			_failures++;
		}
		else
		{
			Log($"  1079 清空后 1145 不再命中（0x{existAfterClear:X8}）");
		}

		// 1049 恢复默认算法参数（远端）：把 HighThreshold 改成 42，重置后必须回到声明默认 255。
		Check("1016 写入 HighThreshold=42",
			ServerSDKAPI.IMVS_SetParamValue(handle, binModuleId, "HighThreshold", "42"));
		Check("1049 IMVS_SetDefaultParamList(远端)",
			ServerSDKAPI.IMVS_SetDefaultParamList(handle, binModuleId));
		string thresholdAfterReset = string.Empty;
		code = ServerSDKAPI.IMVS_GetParamValue(handle, binModuleId, "HighThreshold", ref thresholdAfterReset);
		Log($"  1049 重置后 HighThreshold={(code == 0 ? thresholdAfterReset : "(读取失败)")}（声明默认 255）");
		if (code != 0 || thresholdAfterReset != "255")
		{
			Log("FAIL 1049 重置后 HighThreshold 未回到声明默认值");
			_failures++;
		}

		// 1040/1045 复制模块参数（远端）：新建一个二值化作为目标，验证「全部参数」与「只复制算法参数」的差别。
		ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO copyInput = DefaultAddInput(processId, 1u, "ImageBinarization");
		ImvsSdkDefine.IMVS_MODULE_INFO copyInfo = DefaultModuleInfo();
		code = ServerSDKAPI.IMVS_AddOneModule(handle, ref copyInput, ref copyInfo);
		Check("1020 IMVS_AddOneModule(复制目标)", code);
		if (code == 0)
		{
			uint copyDestId = copyInfo.nNodeID;
			Check("1016 源模块 HighThreshold=42",
				ServerSDKAPI.IMVS_SetParamValue(handle, binModuleId, "HighThreshold", "42"));
			Check("1040 IMVS_CopyModuleParam(远端)",
				ServerSDKAPI.IMVS_CopyModuleParam(handle, binModuleId, copyDestId));
			string copiedAll = string.Empty;
			code = ServerSDKAPI.IMVS_GetParamValue(handle, copyDestId, "HighThreshold", ref copiedAll);
			Log($"  1040 复制后目标 HighThreshold={(code == 0 ? copiedAll : "(读取失败)")}（源 42）");
			if (code != 0 || copiedAll != "42")
			{
				Log("FAIL 1040 复制后目标模块参数与源不一致");
				_failures++;
			}

			// 1045 只复制算法参数：源改成 99 并挂一条界面参数，目标应只拿到 99，不拿到界面参数。
			Check("1016 源模块 HighThreshold=99",
				ServerSDKAPI.IMVS_SetParamValue(handle, binModuleId, "HighThreshold", "99"));
			ServerSDKAPI.IMVS_SetUIParamValue(handle, binModuleId, "ProbeUI",
				Marshal.StringToHGlobalAnsi("x"), 1, 3000u);
			Check("1045 IMVS_CopyModuleAlgParam(远端)",
				ServerSDKAPI.IMVS_CopyModuleAlgParam(handle, binModuleId, copyDestId));
			string copiedAlg = string.Empty;
			code = ServerSDKAPI.IMVS_GetParamValue(handle, copyDestId, "HighThreshold", ref copiedAlg);
			int uiCopied = ServerSDKAPI.IMVS_CheckUIParamExist(handle, copyDestId, "ProbeUI");
			Log($"  1045 复制后目标 HighThreshold={(code == 0 ? copiedAlg : "(读取失败)")}（源 99）、目标有源界面参数={uiCopied == 0}");
			if (code != 0 || copiedAlg != "99" || uiCopied == 0)
			{
				Log("FAIL 1045 只复制算法参数时目标值不对或界面参数被误复制");
				_failures++;
			}

			Check("1004 IMVS_CloseOneModule(复制目标)", ServerSDKAPI.IMVS_CloseOneModule(handle, copyDestId));
		}

		// 1056 读流程运行参数（停止 NG 动作，远端）：键取服务端认定的流程 ID。
		uint stopOnNgAction = 0u;
		uint runParamProcessId = serverProcessId != 0u ? serverProcessId : processId;
		code = ServerSDKAPI.IMVS_GetProcRunParam(handle, runParamProcessId, ref stopOnNgAction);
		Check("1056 IMVS_GetProcRunParam(远端)", code);
		if (code == 0)
		{
			Log($"  1056 流程 {runParamProcessId} 停止NG动作={stopOnNgAction}");
		}

		// 1167 写组 IO 上报模式（远端）：原厂结构按参数逐项，读回走客户端镜像。
		ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST modeList =
			new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST
			{
				nGroupId = binModuleId,
				nIONum = 2,
				stGroupIOMode = new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO[1024],
				nReserved = new uint[4]
			};
		modeList.stGroupIOMode[0] = new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO
		{
			nMode = 1u,
			strParamName = Fill("OutA", 128)
		};
		modeList.stGroupIOMode[1] = new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO
		{
			nMode = 0u,
			strParamName = Fill("OutB", 128)
		};
		IntPtr modePtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST)));
		try
		{
			Marshal.StructureToPtr(modeList, modePtr, false);
			Check("1167 IMVS_SetGroupIOReportMode(远端)", ServerSDKAPI.IMVS_SetGroupIOReportMode(handle, modePtr));

			ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST readModes =
				new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST
				{
					nGroupId = binModuleId,
					stGroupIOMode = new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO[1024],
					nReserved = new uint[4]
				};
			Marshal.StructureToPtr(readModes, modePtr, false);
			int modeReadCode = ServerSDKAPI.IMVS_GetGroupIOReportMode(handle, modePtr);
			if (modeReadCode == 0)
			{
				ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST filledModes =
					Marshal.PtrToStructure<ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST>(modePtr);
				string firstName = ReadFixed(filledModes.stGroupIOMode[0].strParamName);
				string secondName = ReadFixed(filledModes.stGroupIOMode[1].strParamName);
				Log($"  1167 读回 nIONum={filledModes.nIONum} [{firstName}={filledModes.stGroupIOMode[0].nMode}, "
					+ $"{secondName}={filledModes.stGroupIOMode[1].nMode}]（写入 OutA=1, OutB=0）");
				if (filledModes.nIONum != 2
					|| firstName != "OutA" || filledModes.stGroupIOMode[0].nMode != 1u
					|| secondName != "OutB" || filledModes.stGroupIOMode[1].nMode != 0u)
				{
					Log("FAIL 1167 逐参数上报模式读回与写入不一致");
					_failures++;
				}
			}
			else
			{
				Log($"FAIL 1167 读回失败 0x{modeReadCode:X8}");
				_failures++;
			}
		}
		finally
		{
			Marshal.FreeHGlobal(modePtr);
		}

		// 1078/1080 方案修改标记（原厂 SM_GetSolModifyInfo 0x436 / SM_SetSolModifyFlag 0x438）：
		// 服务端参数写入会置脏，客户端经 1078 必须读到 1；写 0 后再读回 0。
		uint modifyFlag = 0u;
		code = ServerSDKAPI.IMVS_GetSolModifyInfo(handle, ref modifyFlag);
		Group("方案保存与脏标记");
		Check("1078 IMVS_GetSolModifyInfo(远端)", code);
		if (code == 0 && modifyFlag == 0)
		{
			Log("FAIL 1078 服务端已写参数，脏标记应为 1");
			_failures++;
		}
		Check("1080 IMVS_SetSolModifyFlag(0)", ServerSDKAPI.IMVS_SetSolModifyFlag(handle, 0u));
		modifyFlag = 99u;
		code = ServerSDKAPI.IMVS_GetSolModifyInfo(handle, ref modifyFlag);
		if (code == 0 && modifyFlag != 0)
		{
			Log($"FAIL 1080 清零后 1078 仍返回 {modifyFlag}");
			_failures++;
		}

		// 3026 二进制参数写入（两进程形态，T10d）：写 RoiType（box ROI 22 字节）→ 读回逐字节比对。
		byte[] binaryPayload = new byte[22];
		binaryPayload[0] = 2;
		for (int i = 2; i < binaryPayload.Length; i++)
		{
			binaryPayload[i] = (byte)(i * 3);
		}
		ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO setBinInfo = default;
		setBinInfo.strName = Fill("RoiType", 256);
		IntPtr setBinPtr = Marshal.AllocHGlobal(binaryPayload.Length);
		try
		{
			Marshal.Copy(binaryPayload, 0, setBinPtr, binaryPayload.Length);
			setBinInfo.pBinaryData = setBinPtr;
			setBinInfo.nBinaryLenth = (uint)binaryPayload.Length;
			Check("3026 IMVS_SetBinaryData(RoiType)",
				ServerSDKAPI.IMVS_SetBinaryData(handle, binModuleId, ref setBinInfo, 3000u));
		}
		finally
		{
			Marshal.FreeHGlobal(setBinPtr);
		}
		// 长度查询先走一遍：UI 读取二进制参数（ModuleParam.IUserBytesData → ModuleManager.GetBinaryData）
		// 第一步就是 IMVS_GetBinaryLength，两进程下必须投到服务端（原厂 SM_GetBinaryLength 同样下发 0xbd3）。
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO binLengthInfo = new ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO
		{
			strName = Fill("RoiType", 256),
			nReserved = new uint[4]
		};
		Check("3027 IMVS_GetBinaryLength(RoiType)", ServerSDKAPI.IMVS_GetBinaryLength(handle, binModuleId, ref binLengthInfo, 3000u));
		if (binLengthInfo.nBinaryLength == binaryPayload.Length)
		{
			Log($"  长度一致 len={binLengthInfo.nBinaryLength}");
		}
		else
		{
			Log($"FAIL 长度不一致 len={binLengthInfo.nBinaryLength} 期望={binaryPayload.Length}");
			_failures++;
		}
		ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO getBinInfo = default;
		getBinInfo.strName = Fill("RoiType", 256);
		const int readCapacity = 256;
		IntPtr getBinPtr = Marshal.AllocHGlobal(readCapacity);
		try
		{
			getBinInfo.pBinaryData = getBinPtr;
			getBinInfo.nBinaryDataMallocSize = readCapacity;
			int readCode = ServerSDKAPI.IMVS_GetBinaryData(handle, binModuleId, ref getBinInfo, 3000u);
			Check("3027 IMVS_GetBinaryData(RoiType 读回)", readCode);
			if (readCode == 0)
			{
				byte[] readBack = new byte[getBinInfo.nBinaryLength];
				Marshal.Copy(getBinPtr, readBack, 0, (int)getBinInfo.nBinaryLength);
				bool identical = readBack.Length == binaryPayload.Length;
				for (int i = 0; identical && i < readBack.Length; i++)
				{
					identical = readBack[i] == binaryPayload[i];
				}
				Log($"{(identical ? "OK  " : "FAIL")} 3026 读回比对 len={readBack.Length}/{binaryPayload.Length}");
				if (!identical)
				{
					_failures++;
				}
			}
		}
		finally
		{
			Marshal.FreeHGlobal(getBinPtr);
		}

		// 1085 保存方案（远端）：对象图在服务端，客户端本地保存会写出空参数表。
		// 断言落盘包里有模块块与界面参数块：mode 2 下只有服务端保存才带这两样
		// （客户端本地保存的图没有模块参数，实测量产 1196 字节、零 UiParamData 条目）。
		string savePath = System.IO.Path.Combine(AppContext.BaseDirectory, "harness-roundtrip.sev");
		if (System.IO.File.Exists(savePath))
		{
			System.IO.File.Delete(savePath);
		}
		Check("1085 IMVS_SaveSolution(远端)", ServerSDKAPI.IMVS_SaveSolution(handle, savePath, string.Empty, IntPtr.Zero, 0u));
		if (System.IO.File.Exists(savePath))
		{
			bool hasXml = false;
			bool hasFrame = false;
			int uiParamEntries = 0;
			using (System.IO.Compression.ZipArchive archive =
				System.IO.Compression.ZipFile.OpenRead(savePath))
			{
				foreach (System.IO.Compression.ZipArchiveEntry entry in archive.Entries)
				{
					if (entry.FullName.EndsWith("VmServer.xml", StringComparison.Ordinal) && entry.Length > 0)
					{
						hasXml = true;
					}
					if (entry.FullName.EndsWith("MoudleFrame", StringComparison.Ordinal) && entry.Length > 0)
					{
						hasFrame = true;
					}
					if (entry.FullName.IndexOf("UiParamData/", StringComparison.Ordinal) >= 0 && entry.Length > 0)
					{
						uiParamEntries++;
					}
				}
			}
			bool ok = hasXml && hasFrame && uiParamEntries >= 2;
			Log($"{(ok ? "OK  " : "FAIL")} 1085 落盘 xml={hasXml} frame={hasFrame} 界面参数条目={uiParamEntries} 大小={new System.IO.FileInfo(savePath).Length}");
			if (!ok)
			{
				_failures++;
			}
		}
		else
		{
			Log("FAIL 1085 未生成方案文件");
			_failures++;
		}

		// 保存成功后服务端脏标记应清零（与客户端 Save→ClearModified 同口径），否则关闭会再提示保存。
		uint savedModifyFlag = 99u;
		code = ServerSDKAPI.IMVS_GetSolModifyInfo(handle, ref savedModifyFlag);
		if (code == 0 && savedModifyFlag != 0)
		{
			Log($"FAIL 1085 保存后 1078 仍返回 {savedModifyFlag}");
			_failures++;
		}

		// 1003 执行一次（服务端执行全部流程；完成后的工作状态经服务端 2003 推送回客户端，
		// 1054 无公共入口（原件 ServerSDKAPI 同样没有），由推送间接验证）。
		Check("1003 IMVS_ExecuteOnce", ServerSDKAPI.IMVS_ExecuteOnce(handle));

		// 1012 执行后撤销订阅（撤销后端口关联清空，同原厂）。
		IntPtr unsubPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_SUBSCRIBE_INFO)));
		try
		{
			Marshal.StructureToPtr(subscribe, unsubPtr, false);
			Check("1012 IMVS_UnSubscribeResultEx", ServerSDKAPI.IMVS_UnSubscribeResultEx(handle, unsubPtr));
		}
		finally
		{
			Marshal.FreeHGlobal(unsubPtr);
		}

		// 1034 屏蔽/解除。
		Check("1034 IMVS_ShieldProcess(0)", ServerSDKAPI.IMVS_ShieldProcess(handle, processId, 0u));

		// 1004 删模块 + 镜像删除验证 + 1026 删流程 + 1084 关方案。
		Check("1004 IMVS_CloseOneModule", ServerSDKAPI.IMVS_CloseOneModule(handle, binModuleId));
		// 镜像删除验证（T10d）：服务端对象图必须与引擎侧对称删除（SevCorePlatformBackend.DeleteNode
		// 同步 SevSolution.DeleteModule）。若对象图残留，重建同名模块会命中旧节点。
		ImvsSdkDefine.IMVS_MODULE_INFO rebuiltInfo = DefaultModuleInfo();
		int rebuildCode = ServerSDKAPI.IMVS_AddOneModule(handle, ref binInput, ref rebuiltInfo);
		Check("1020 IMVS_AddOneModule(ImageBinarization 重建·镜像删除验证)", rebuildCode);
		if (rebuildCode == 0)
		{
			uint rebuiltId = rebuiltInfo.nNodeID;
			Log($"client rebuilt bin module id={rebuiltId} (原 id={binModuleId})");
			Check("1004 IMVS_CloseOneModule(重建后删除)", ServerSDKAPI.IMVS_CloseOneModule(handle, rebuiltId));
		}
		Check("1026 IMVS_DeleteOneProcess", ServerSDKAPI.IMVS_DeleteOneProcess(handle, processId));
		Check("1084 IMVS_CloseSolution", ServerSDKAPI.IMVS_CloseSolution(handle));

		// 1086 重开刚落盘的方案：1085 写盘 → 1084 关闭 → 1086 读回。
		// 这条覆盖此前往返台无法验证的「重开」链路（服务端按文件重建对象图，客户端只建投影）。
		Group("方案重开往返");
		code = ServerSDKAPI.IMVS_LoadSolution(handle, savePath, string.Empty);
		Check("1086 IMVS_LoadSolution(重开刚落盘方案)", code);
		if (code == 0)
		{
			IntPtr reloadedBuffer = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_PROCESS_INFO_LIST)));
			try
			{
				int listCode = ServerSDKAPI.IMVS_GetAllProcessList(handle, reloadedBuffer);
				ImvsSdkDefine.IMVS_PROCESS_INFO_LIST reloaded = listCode == 0
					? Marshal.PtrToStructure<ImvsSdkDefine.IMVS_PROCESS_INFO_LIST>(reloadedBuffer)
					: default;
				Log($"  重开后流程数={reloaded.nNum}（保存前 1）");
				if (listCode != 0 || reloaded.nNum != 1)
				{
					Log("FAIL 1086 重开后流程数与保存前不一致");
					_failures++;
				}
			}
			finally
			{
				Marshal.FreeHGlobal(reloadedBuffer);
			}

			// 参数随方案重开保留：保存前源二值化模块 HighThreshold=99。
			string reloadedThreshold = string.Empty;
			int reloadedThresholdCode = ServerSDKAPI.IMVS_GetParamValue(
				handle, binModuleId, "HighThreshold", ref reloadedThreshold);
			Log($"  重开后模块 {binModuleId} HighThreshold={(reloadedThresholdCode == 0 ? reloadedThreshold : "(读取失败)")}（保存前 99）");
			if (reloadedThresholdCode != 0 || reloadedThreshold != "99")
			{
				Log("FAIL 1086 重开后模块参数未保留");
				_failures++;
			}
			Check("1084 IMVS_CloseSolution(重开后)", ServerSDKAPI.IMVS_CloseSolution(handle));
		}

		Log($"client roundtrip done，failures={_failures}");
		DumpGroupStats();
		return Finish(handle);
	}

	private static int Finish(IntPtr handle)
	{
		ServerSDKAPI.IMVS_DestroyHandle(handle);
		Log($"failures={_failures}");
		return _failures == 0 ? 0 : 1;
	}

	private static void Check(string step, int code)
	{
		Log($"{(code == 0 ? "OK  " : "FAIL")} [{_currentGroup}] {step} -> 0x{code:X8}");
		_groupStats.TryGetValue(_currentGroup, out (int Pass, int Fail) stat);
		_groupStats[_currentGroup] = code == 0 ? (stat.Pass + 1, stat.Fail) : (stat.Pass, stat.Fail + 1);
		if (code != 0)
		{
			_failures++;
		}
	}

	/// <summary>切换冒烟分组（矩阵输出按平台接缝归类，失败能直接对应到命令族）。</summary>
	private static void Group(string name)
	{
		_currentGroup = name;
		Log($"==== 分组：{name} ====");
	}

	/// <summary>打印分组汇总（每组通过/失败，供矩阵一次性判断接缝是否接上）。</summary>
	private static void DumpGroupStats()
	{
		Log("==== 冒烟矩阵分组汇总 ====");
		foreach (KeyValuePair<string, (int Pass, int Fail)> pair in _groupStats)
		{
			Log($"{pair.Key}: 通过={pair.Value.Pass} 失败={pair.Value.Fail}");
		}
		Log($"总计: 失败={_failures}");
	}

	private static ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO DefaultAddInput(uint parentNodeId, uint parentNodeType, string name)
	{
		return new ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO
		{
			nParentNodeID = parentNodeId,
			nParentNodeType = parentNodeType,
			strModuleDllName = Fill(name, 64),
			strDisplayName = Fill(name, 256),
			nWaitTime = 5000u,
			nReserved = new uint[4]
		};
	}

	private static ImvsSdkDefine.IMVS_MODULE_INFO DefaultModuleInfo()
	{
		return new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			strDisplayName = new byte[256],
			strModuleName = new byte[64],
			strModuleGUID = new byte[256],
			nReserved = new uint[4]
		};
	}

	private static ImvsSdkDefine.IMVS_PROCESS_INFO DefaultProcessInfo()
	{
		return new ImvsSdkDefine.IMVS_PROCESS_INFO
		{
			strProcName = new byte[64],
			strProcGUID = new byte[256],
			nReserved = new uint[4]
		};
	}

	/// <summary>
	/// 订阅画像：输入端口与输出端口都按原厂口径填「叶子端口名」（<c>VmIO.cs:1138-1149</c>
	/// 用 <c>GetLeafIO(strPubOutput)</c> 直接按叶子名定位，不写组合端口路径）。
	/// </summary>
	private static ImvsSdkDefine.IMVS_SUBSCRIBE_INFO DefaultSubscribe(uint pubId, uint subId)
	{
		return new ImvsSdkDefine.IMVS_SUBSCRIBE_INFO
		{
			nSubModuleID = subId,
			strSubInput = Fill("InImage", 256),
			nPubModuleID = pubId,
			strPubOutput = Fill("Image", 256),
			nIsPubConstant = 0u,
			nIndexModuleID = 0u,
			strIndex = new byte[256],
			nIsIndexConstant = 0u,
			nReserved = new uint[4]
		};
	}

	/// <summary>
	/// 模块参数绑定项画像：定长数组全部初始化，否则 <c>StructureToPtr</c> 会因 null 数组抛异常。
	/// 值是常量字符串，与界面「参数绑定到常量」的写入路径同结构。
	/// </summary>
	private static ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO DefaultModuleBindInfo(uint moduleId, string paramName)
	{
		return new ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO
		{
			nModuleId = moduleId,
			eVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_STRING,
			strParamName = Fill(paramName, 128),
			stBindValue = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODU_PARAM_INFO
			{
				eVarType = ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_CONSTANT,
				strConstantValue = Fill("1", 256),
				stVariableValue = new ImvsSdkDefine.IMVS_VARIABLE_VALUE_INFO
				{
					strIndexConstant = new byte[256],
					stIndexVariable = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODULE_PARAM_INFO
					{
						byParamName = new byte[128]
					},
					stModuleParam = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODULE_PARAM_INFO
					{
						byParamName = new byte[128]
					}
				}
			}
		};
	}

	/// <summary>
	/// 测试图：优先用 --image 指定的文件；否则在临时目录生成 640×480 24 位 BMP（白底 + 中央黑矩形），
	/// 供图像源取图、二值化阈值分割使用。
	/// </summary>
	private static string GetTestImage(string[] args)
	{
		string given = GetArg(args, "--image");
		if (!string.IsNullOrEmpty(given))
		{
			return given;
		}
		const int width = 640;
		const int height = 480;
		string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "SunEyeVision.RoundtripHarness.bmp");
		if (System.IO.File.Exists(path))
		{
			return path;
		}
		int rowBytes = width * 3;
		int imageSize = rowBytes * height;
		byte[] buffer = new byte[54 + imageSize];
		buffer[0] = (byte)'B';
		buffer[1] = (byte)'M';
		WriteInt32(buffer, 2, buffer.Length);
		WriteInt32(buffer, 10, 54);
		WriteInt32(buffer, 14, 40);
		WriteInt32(buffer, 18, width);
		WriteInt32(buffer, 22, height);
		WriteInt16(buffer, 26, 1);
		WriteInt16(buffer, 28, 24);
		WriteInt32(buffer, 34, imageSize);
		WriteInt32(buffer, 38, 2835);
		WriteInt32(buffer, 42, 2835);
		for (int y = 0; y < height; y++)
		{
			// BMP 像素数据自下而上存储。
			int offset = 54 + (height - 1 - y) * rowBytes;
			for (int x = 0; x < width; x++)
			{
				byte value = x >= 160 && x < 480 && y >= 120 && y < 360 ? (byte)0 : (byte)255;
				buffer[offset + x * 3] = value;
				buffer[offset + x * 3 + 1] = value;
				buffer[offset + x * 3 + 2] = value;
			}
		}
		System.IO.File.WriteAllBytes(path, buffer);
		return path;
	}

	private static void WriteInt32(byte[] buffer, int offset, int value)
	{
		buffer[offset] = (byte)value;
		buffer[offset + 1] = (byte)(value >> 8);
		buffer[offset + 2] = (byte)(value >> 16);
		buffer[offset + 3] = (byte)(value >> 24);
	}

	private static void WriteInt16(byte[] buffer, int offset, int value)
	{
		buffer[offset] = (byte)value;
		buffer[offset + 1] = (byte)(value >> 8);
	}

	private static byte[] Fill(string value, int size)
	{
		byte[] buffer = new byte[size];
		if (string.IsNullOrEmpty(value))
		{
			return buffer;
		}
		byte[] bytes = System.Text.Encoding.UTF8.GetBytes(value);
		Array.Copy(bytes, buffer, Math.Min(bytes.Length, size));
		return buffer;
	}

	private static string ReadFixed(byte[] buffer)
	{
		int length = Array.IndexOf(buffer ?? Array.Empty<byte>(), (byte)0);
		if (length < 0)
		{
			length = buffer?.Length ?? 0;
		}
		return System.Text.Encoding.UTF8.GetString(buffer, 0, length);
	}

	private static string GetArg(string[] args, string name)
	{
		for (int i = 0; i < args.Length - 1; i++)
		{
			if (string.Equals(args[i], name, StringComparison.Ordinal))
			{
				return args[i + 1];
			}
		}
		return null;
	}

	/// <summary>读被其它进程以写方式持有的日志文件（共享读写打开）。</summary>
	private static string ReadShared(string path)
	{
		try
		{
			using var stream = new System.IO.FileStream(path, System.IO.FileMode.Open,
				System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite);
			using var reader = new System.IO.StreamReader(stream);
			return reader.ReadToEnd();
		}
		catch (Exception ex)
		{
			Log("read shared log failed: " + ex.Message);
			return string.Empty;
		}
	}

	private static void Log(string message)
	{
		string line = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
		Console.WriteLine(line);
		// 服务端靠 harness-client.log 的完成标记判断客户端跑完，本方法必须落文件；
		// 只写控制台时服务端会空转到超时。共享读写打开已被 ReadShared 支持。
		try
		{
			System.IO.File.AppendAllText(
				System.IO.Path.Combine(AppContext.BaseDirectory, $"harness-{_roleName}.log"),
				line + Environment.NewLine);
		}
		catch (Exception ex)
		{
			Console.WriteLine($"log file write failed: {ex.Message}");
		}
	}
}
