using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Collections.Generic;

namespace SunEyeVision.PlatformSDKCS;

internal static class NativeMethods
{
	/// <summary>FTP 会话（原厂 IMVS_Ftp* 系列共用一个连接）。</summary>
	private static readonly SevFtpClient FtpClient = new SevFtpClient();

	private const string platformSDK_lib = ".\\iMVS-6000PlatformSDK.dll";

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ModifyModuleSubInputName(IntPtr handle, uint nModuleID, string strNameOld, string strNameNew)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryRenameModuleInput(nModuleID, strNameOld, strNameNew)
		    ? SevPlatformHost.Ok
		    : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetBuildVersion(ref uint nYear, ref uint nMonth, ref uint nDay)
	{
		return SevPlatformHost.FillVersionInfo(ref nYear, ref nMonth, ref nDay);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_CreateHandle(ref IntPtr handle, ref ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO pstPlatformBasicInfo)
	{
		// 原厂按 nHandleType 选运行形态（本地/自起服务端/连服务端），见 SevPlatformHost.CreateHandle。
		return SevPlatformHost.CreateHandle(out handle, in pstPlatformBasicInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DestroyHandle(IntPtr handle, uint nTakeoverType = 0u)
	{
		return SevPlatformHost.DestroyHandle();
	}

	// 原 DllImport：销毁句柄并连带回收服务端侧资源。
	// 原厂 CClientManager::IMVS_DestroyHandleWithServer（05537_180652b70）先校验句柄、再回收服务端对象，
	// 句柄无效返回 0xE0000006；本产品句柄由本进程持有，回收与 IMVS_DestroyHandle 同一份状态。
	public static int IMVS_DestroyHandleWithServer(IntPtr handle)
	{
		if (handle == IntPtr.Zero)
		{
			return unchecked((int)0xE0000006);
		}
		return SevPlatformHost.DestroyHandle();
	}

	// 原 DllImport：设置服务端路径（CClientManager::PF_SetServerPath，05539_180652d90）。
	// 空指针返回 0xE0000001，空串按原厂存空。
	public static int IMVS_SetServerPath(string strServerPath)
	{
		return SevPlatformHost.SetServerPath(strServerPath);
	}

	// 原 DllImport：设置全局编码（05540_180652da0，原厂返回 void，纯赋值）。
	public static void IMVS_SetGlobalEncoding(uint nEncoding)
	{
		SevPlatformHost.SetGlobalEncoding(nEncoding);
	}

	// 原 DllImport：查询保存进度。原厂 IMVS_GetSaveProgress（05335_180646d40）
	// 句柄无效返回 0xE0000006，成功把服务端字段 atoi 后写回调用方（FUN_180668e20:156）。
	public static int IMVS_GetSaveProgress(IntPtr handle, out int nProgress)
	{
		return SevPlatformHost.GetSaveProgress(handle, out nProgress);
	}

	// 原 DllImport：查询加载进度（05336_180646e40 → FUN_180669390），语义同上。
	public static int IMVS_GetLoadProgress(IntPtr handle, out int nProgress)
	{
		return SevPlatformHost.GetLoadProgress(handle, out nProgress);
	}

	// 原 DllImport：PF 侧保存进度（05245_180641c40），与 IMVS_GetSaveProgress 同源同义。
	public static int IMVS_PF_GetSaveProgress(IntPtr handle, out int nProgress)
	{
		return SevPlatformHost.GetSaveProgress(handle, out nProgress);
	}

	// 原 DllImport：PF 侧加载进度（05248_180641f10），与 IMVS_GetLoadProgress 同源同义。
	public static int IMVS_PF_GetLoadProgress(IntPtr handle, out int nProgress)
	{
		return SevPlatformHost.GetLoadProgress(handle, out nProgress);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_RegisterOutputPlatformInfoCallBack(IntPtr handle, delegateOutputCallBack pOutputCallBack, IntPtr user)
	{
		// 原厂由原生 SDK 记住该回调，服务端上报时回调它；本产品没有原生层，改为托管侧记住。
		SevPlatformHost.RegisterOutputPlatformInfoCallBack(pOutputCallBack);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_RegisterOutputPlatformInfoCallBack_V32(IntPtr handle, delegateOutputCallBack pOutputCallBack, IntPtr user)
	{
		// V32 与原版签名、回调类型完全一致，原厂差异只在内部消息版本。
		// 此前返回成功却不登记回调：走 V32 注册的客户端会收不到任何平台输出信息
		// （执行结束、结果到达、流程注销等），且没有任何错误可查。这里落到同一张回调表。
		SevPlatformHost.RegisterOutputPlatformInfoCallBack(pOutputCallBack);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_RegisterOutputPlatformResultCallBack(IntPtr handle, delegateOutputCallBack pOutputCallBack, IntPtr user)
	{
		// 原厂 IMVS_PF_RegisterResultCallBack 走 FUN_18061bd80，与平台消息回调（FUN_180663360）
		// 是两个不同槽位（05254 / 05311 取证），这里落到独立槽位，不能覆盖平台消息回调。
		SevPlatformHost.RegisterOutputPlatformResultCallBack(pOutputCallBack);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_RegisterResultCallBack4Object(IntPtr handle, delegateOutputCallBack pOutputCallBack, IntPtr user)
	{
		// 原厂存到独立槽位 m_cbOutputPlatform4ObjInfo（05853_1806777e0），
		// 同一结构体上报时再回调一次，不是普通平台回调的别名。
		return SevPlatformHost.RegisterResultCallBack4Object(handle, pOutputCallBack, user);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ClearCustomOutputInfo(IntPtr handle, uint nProcessID)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryClearCustomOutputs(nProcessID) ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetPlatformDetailedInfo(IntPtr handle, IntPtr pstPlatformDetailedInfo)
	{
		// 同一原生入口的指针变体（C# 侧按签名重载）：转发到结构体重载并回写，
		// 不能像此前那样直接返回成功——调用方拿到的会是一块未回填的结构。
		if (pstPlatformDetailedInfo == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO info =
			Marshal.PtrToStructure<ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO>(pstPlatformDetailedInfo);
		int result = IMVS_GetPlatformDetailedInfo(handle, ref info);
		if (result == SevPlatformHost.Ok)
		{
			Marshal.StructureToPtr(info, pstPlatformDetailedInfo, false);
		}
		return result;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SubscribeResultEx(IntPtr handle, IntPtr pstSubscribeInfo)
	{
		return SevPlatformHost.SubscribeResult(pstSubscribeInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_UnSubscribeResultEx(IntPtr handle, IntPtr pstSubscribeInfo)
	{
		return SevPlatformHost.UnsubscribeResult(pstSubscribeInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_StopExecute_V30(IntPtr handle, uint nProcessID, uint nWaitTime)
	{
		// 模式 2：单流程停止投 1032（原厂 SM_StopExecute_V30，字节扫描取证）。
		if (SevPlatformHost.RemoteBusinessMode)
		{
			return SevPlatformHost.RemoteStopContinuousRunForProcess(nProcessID);
		}
		return SevPlatformHost.StopExecute(nProcessID, nWaitTime);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_StopExecute(IntPtr handle, uint nWaitTime)
	{
		// 模式 2：停止投 1008（原厂 SM_StopExecute）到服务端。
		if (SevPlatformHost.RemoteBusinessMode)
		{
			return SevPlatformHost.RemoteStopContinuousRun();
		}
		return SevPlatformHost.StopExecuteAll(nWaitTime);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ConnectOneModule(IntPtr handle, uint nPreModuleId, uint nNextModuleId)
	{
		return SevPlatformHost.ConnectModules(nPreModuleId, nNextModuleId);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DisConnectOneModule(IntPtr handle, uint nPreModuleId, uint nNextModuleId)
	{
		return SevPlatformHost.DisconnectModules(nPreModuleId, nNextModuleId);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_CloseOneModule(IntPtr handle, uint nModuleId)
	{
		// 原厂构造命令 0x3ec 交给服务端，由 CTopoDataMgr::DeleteModule 删除节点
		// （05793_180663f90_FUN_180663f90.c:27、03024_18010ad10_FUN_18010ad10.c）。
		return SevPlatformHost.RemoveModule(nModuleId);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_EnableModule(IntPtr handle, uint nModuleID, uint nEnableFlag = 0u)
	{
		return SevPlatformHost.EnableModule(nModuleID, nEnableFlag);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetModuleState(IntPtr handle, uint nModuleID, ref uint nModuleState)
	{
		return SevPlatformHost.GetModuleState(nModuleID, ref nModuleState);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ExecuteOnce(IntPtr handle, IntPtr p)
	{
		// 原厂 ExecuteOnce 无流程参数：执行方案内全部流程；p 保留位不参与判定。
		return SevPlatformHost.ExecuteAllProcedures();
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ContinousRunStart(IntPtr handle)
	{
		// 方案级连续执行：覆盖全部流程，间隔取流程已配置值或默认 100ms。
		// 模式 2 由宿主内部投 1007 交给服务端驱动，客户端不再起本地循环（见 ContinousRunStartAll）。
		return SevPlatformHost.ContinousRunStartAll(0u);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetModuleListByType(IntPtr handle, uint nModuleType, IntPtr pstModuleInfoList)
	{
		return SevPlatformHost.GetModuleListByType(nModuleType, pstModuleInfoList);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetAllModuleList(IntPtr handle, IntPtr pstModuleInfoList)
	{
		return SevPlatformHost.GetAllModuleList(pstModuleInfoList);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetModuleListInProcess(IntPtr handle, uint nProcessID, IntPtr pstModuleInfoList)
	{
		// 由 Core 注册的后端按本地对象图填充；后端缺失即显式报错，不返回假数据。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TryFillModuleList(nProcessID, pstModuleInfoList))
		{
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ExecuteOnce_V30(IntPtr handle, uint nProcessID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strCommand, bool bIsP2P = false)
	{
		// 原厂该入口只投递（组消息 + SetEvent），执行在方案线程；调用方随后等 nWorkStatus=0。
		return SevPlatformHost.ExecuteProcedureAsync(nProcessID);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ContinousRunStart_V30(IntPtr handle, uint nProcessID)
	{
		// 间隔由 IMVS_SetContinousRunInterval_V30 单独设置（设置页 SliderArrange 下发），
		// 这里传 0 表示「沿用已配置的间隔」，不能用默认值覆盖用户设置。
		// 模式 2：投 1031（原厂 SM_ContinousRunStart_V30）单流程形态。
		if (SevPlatformHost.RemoteBusinessMode)
		{
			return SevPlatformHost.RemoteStartContinuousRunForProcess(nProcessID);
		}
		return SevPlatformHost.ContinousRunStart(nProcessID, 0u);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_CloseSolution(IntPtr handle)
	{
		// 原厂让服务端丢掉当前方案（新建/关闭方案都先走它，见 SevSolution.CreatNewInstance / CloseSolution）。
		// 模式 2 投给远端（命令 1084），模式 0/1 清本进程引擎方案。
		return SevPlatformHost.CloseSolution(handle);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetContinousRunInterval(IntPtr handle, uint millSecond)
	{
		// 无流程 ID 的全局版本：原厂写服务端连续运行默认间隔，新启动的连续运行按它取周期。
		return SevPlatformHost.SetDefaultContinuousInterval(millSecond);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetContinousRunInterval_V30(IntPtr handle, uint processID, uint millSecond)
	{
		return SevPlatformHost.SetContinuousInterval(processID, millSecond);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetProcContinousRunInterval(IntPtr handle, uint processID, ref uint millSecond)
	{
		return SevPlatformHost.GetContinuousInterval(processID, ref millSecond);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SelfExecuteOneModule(IntPtr handle, uint nModuleId)
	{
		return SevPlatformHost.ExecuteModule(nModuleId);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SyncSelfExecuteOneModule(IntPtr handle, uint nModuleId)
	{
		// 与 IMVS_SelfExecuteOneModule 同一语义：本产品模块执行是同步的，调用返回即已执行完。
		return SevPlatformHost.ExecuteModule(nModuleId);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static string IMVS_GetLastError()
	{
		// 返回最近一次主链失败的错误码文案（执行/方案/导入导出/结果查询），无错误时为空串。
		// 此前恒定返回空串，调用方无法区分「没有错误」与「错误没被记录」。
		return SevPlatformHost.GetLastErrorText();
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_AddOneModule(IntPtr handle, ref ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO pstSyncAddModuInput, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo)
	{
		return SevPlatformHost.AddModule(ref pstSyncAddModuInput, ref pstModuleInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetAllProcessList(IntPtr handle, IntPtr pstProcessInfoList)
	{
		// 原厂返回服务端全部流程；本产品的流程在平台对象图里，由后端按同一结构体回填。
		return SevPlatformHost.GetAllProcessList(pstProcessInfoList);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetModuDisplayName(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strDisplayName)
	{
		return SevPlatformHost.SetModuleDisplayName(nModuleID, strDisplayName);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_CtrlCallBackModuResult(IntPtr handle, uint nModuleID, uint nCallbackStatus)
	{
		// 单模块结果回调开关：0 = 关闭、非 0 = 开启。落到与 SetReportModuleResult_V2 的 PART 模式同一张开关表。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetReportModuleResult(3, nModuleID, nCallbackStatus != 0u)
			? SevPlatformHost.Ok
			: SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	// 原厂该入口是空壳：函数体只有一句 return -0x1ffffff9（05300_180644f30:9），即 0xE0000007，
	// 不校验句柄也不看入参。本方按同码返回，不额外实现「保存数据」语义。
	public static int IMVS_SaveData(IntPtr handle, IntPtr pData, uint nDataLen)
	{
		return ImvsSdkDefine.IMVS_EC_NOT_SUPPORT;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SaveSolution(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord, IntPtr pData, uint nDataLen)
	{
		// 原厂由服务端写私有格式；本产品由托管后端写 ZIP + solution.json（同一对象图语义）。
		// 两进程形态下对象图在服务端，保存必须投到服务端，故统一走宿主入口（含远端分支）。
		return SevPlatformHost.SaveSolution(strPath, strPassWord);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_CheckSolution([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, ref uint pnHasPwd, ref uint pnValidFormat)
	{
		// 原厂由服务端校验方案格式与密码标记；本产品按自身容器（ZIP + solution.json）校验，
		// 容器不可读即 pnValidFormat=0，不把陌生文件当合法方案。
		bool hasPassword;
		bool validFormat;
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TryValidateSolution(strPath, out hasPassword, out validFormat))
		{
			pnHasPwd = hasPassword ? 1u : 0u;
			pnValidFormat = validFormat ? 1u : 0u;
			return SevPlatformHost.Ok;
		}
		pnHasPwd = 0u;
		pnValidFormat = 0u;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_LoadSolution(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord, bool bCheckSolFlag, bool bReportSilenceRunFlag)
	{
		// 两进程形态下服务端是执行真源：加载必须先投服务端（宿主入口的 1086 远端分支），
		// 客户端随后按同一文件建本地投影。统一走宿主入口，避免同名逻辑两处并存。
		int code = SevPlatformHost.LoadSolution(strPath, strPassWord);
		if (code == SevPlatformHost.Ok)
		{
			// 原厂由服务端在加载时建立流程管理器；这里按对象图重建平台侧流程注册表。
			SevPlatformHost.RebuildProcessRegistry();
		}
		return code;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_CheckPassword([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord, ref int pnIsCorrect)
	{
		// 本产品方案文件不带密码（IMVS_CheckSolution 恒报 pnHasPwd=0），密码校验恒通过。
		pnIsCorrect = 1;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetSolutionVersion(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_SOLUTION_VERSION_INFO pstSolutionVersionInfo)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetSolutionVersion(strPath, out string targetVersion, out string currentVersion))
		{
			return SevPlatformHost.ParamNotExist;
		}
		pstSolutionVersionInfo.strTargetSolutionInfo = targetVersion;
		pstSolutionVersionInfo.strCurrentSolutionInfo = currentVersion;
		pstSolutionVersionInfo.nReserved = new uint[4];
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetCustomOutputSubscribeInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_INFO pstCustomSubInfo)
	{
				// nIfDelete 非 0 表示撤销该条订阅。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		string inputName = StringUtil.UTF8GetString(pstCustomSubInfo.strInputParamName);
		string outputName = StringUtil.UTF8GetString(pstCustomSubInfo.strOutputParamName);
		return backend.TrySetCustomOutputSubscription(
		        (uint)pstCustomSubInfo.nSubProcessID,
		        pstCustomSubInfo.nOutputType,
		        inputName,
		        (uint)pstCustomSubInfo.nPubModuleID,
		        outputName,
		        pstCustomSubInfo.nIfDelete)
		    ? SevPlatformHost.Ok
		    : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetCustomOutputSubscribeInfo(IntPtr handle, uint nProcessID, uint nIndexNum, IntPtr pstCustomSubInfoList)
	{
		// 客户端按 10 项一页、以 nOutputNum 累加偏移读取该流程的自定义输出订阅
		// （OutputconfigManger.GetOutputInfoFromServer），来源是平台登记的订阅表。
		if (pstCustomSubInfoList == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		int index = nIndexNum > int.MaxValue ? int.MaxValue : (int)nIndexNum;
		if (!backend.TryGetCustomOutputSubscriptions(nProcessID, index, 10,
			out IList<ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_VALUE> items, out int totalNum))
		{
			return SevPlatformHost.ModuleNotSupported;
		}
		ImvsSdkDefine.IMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST list =
			new ImvsSdkDefine.IMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST
			{
				nOutputNum = items?.Count ?? 0,
				nTotalNum = totalNum,
				stCustomSubInfo = new ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_VALUE[10],
				nReservedEx = new int[4]
			};
		for (int i = 0; i < 10; i++)
		{
			list.stCustomSubInfo[i] = new ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_VALUE
			{
				nOutputType = 0,
				nVarType = 0,
				chOutputName = new byte[128],
				chConstantValue = new byte[256],
				stVariableValue = new ImvsSdkDefine.IMVS_VARIABLE_PARAM_VALUE
				{
					nModuleId = 0,
					chParamName = new byte[128],
					nReserved = new byte[64]
				}
			};
		}
		for (int i = 0; i < list.nOutputNum; i++)
		{
			list.stCustomSubInfo[i] = items[i];
		}
		Marshal.StructureToPtr(list, pstCustomSubInfoList, false);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_OpenGlobalScriptInteface(IntPtr handle)
	{
		// 原厂对应脚本宿主 ShowWindow 命令；脚本界面的呈现由已迁的 ScriptUI 负责，这里只把引擎切到可编辑态。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		return backend.TryOpenGlobalScript() ? SevPlatformHost.Ok : SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ExecuteOnce4GlobalScript(IntPtr handle)
	{
		// UI 全局 Run 主链（SevSolution.Run → GlobalScriptStartRunOnce → 本入口）。
		// 原厂语义：先确保脚本引擎已启动（IMVS_StartGlobalScript），再执行脚本一次；
		// 用户脚本的 Process（模板里调 DefaultExecuteProcess）正是由这次 RunOnce 调用的，
		// 流程执行在 Process 内部发起。
		// 此前模式 2 直接投 1003「执行全部流程」，跳过了脚本引擎——用户脚本的 Process 永远不执行
		//（实测：Hello 脚本只有 Init 有输出）。两进程下脚本引擎仍在客户端宿主内，
		// 其内部平台调用走远端通道，因此这里改成和单进程同一条链。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		if (!backend.TryStartGlobalScript(handle))
		{
			return SevPlatformHost.Retryable;
		}
		return backend.TryRunGlobalScriptOnce() ? SevPlatformHost.Ok : SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetAllExecutableProcedure(IntPtr handle, IntPtr pstProcessInfoList)
	{
		return SevPlatformHost.GetAllExecutableProcedure(pstProcessInfoList);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ContinousRunStart4GlobalScript(IntPtr handle)
	{
		// UI 全局连续运行主链（SevSolution.ContinuousRunEnable setter → ProcessManager → 本入口）。
		// 模式 2：连续运行由服务端驱动（1030），本地不再起 ContinuousRunTask。
		if (SevPlatformHost.RemoteBusinessMode)
		{
			return SevPlatformHost.RemoteStartContinuousRun();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		return backend.TryStartGlobalScriptContinuous() ? SevPlatformHost.Ok : SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_StopExecute4GlobalScript(IntPtr handle)
	{
		// 模式 2：停止投 1031 到服务端（与服务端 2003 工作状态回推同链）。
		if (SevPlatformHost.RemoteBusinessMode)
		{
			return SevPlatformHost.RemoteStopContinuousRun();
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		return backend.TryStopGlobalScript() ? SevPlatformHost.Ok : SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetParamValue4GlobalScript(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strTransData)
	{
		// 原厂对应脚本宿主 SetMsgFromUI 命令（参数透传给用户脚本）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		return backend.TrySetGlobalScriptParam(strTransData) ? SevPlatformHost.Ok : SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetParamValue4GlobalScript(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strReqData, uint nTransDataSize, IntPtr strTransData)
	{
		// 原厂对应脚本宿主 GetMsgToUI 命令；结果按定长 UTF-8 写回调用方缓冲。
		if (strTransData == IntPtr.Zero || nTransDataSize == 0u)
		{
			return SevPlatformHost.ParamNotExist;
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		if (!backend.TryGetGlobalScriptParam(strReqData, out string response))
		{
			return SevPlatformHost.Retryable;
		}
		byte[] bytes = StringUtil.UTF8GetFixLenBytes(response ?? string.Empty, (int)nTransDataSize);
		Marshal.Copy(bytes, 0, strTransData, bytes.Length);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_StartGlobalScript(IntPtr handle, uint nTransDataSize, IntPtr strTransData)
	{
		// 原厂载荷是一个模式整数（CServerManager::SM_StartGlobalScript 用 "%d" 组装请求），
		// 本产品脚本与平台同进程，固定走 DLL 形态，不需要按载荷切形态。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		return backend.TryStartGlobalScript(handle) ? SevPlatformHost.Ok : SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetParamValue(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, uint nStrValueSize, IntPtr strValue)
	{
		return SevPlatformHost.GetParamValue(nModuleID, strName, nStrValueSize, strValue);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetParamValue(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strValue)
	{
		return SevPlatformHost.SetParamValue(nModuleID, strName, strValue);
	}

	// 原厂声明：C:\Program Files\VisionMaster4.4.0\Development\V4.x\Includes\iMVS-6000PlatformSDKC.h:338
	// IMVS_PF_SetParamValue_L(handle, nModuleID, strName, strValue, nDataType)：
	// nDataType 1=整型、2=浮点型；原厂先按类型判断参数值合法性，再走写参路径。
	// 本产品不链接原厂原生库，这里按头文件语义收敛为托管 seam。
	public static int IMVS_PF_SetParamValue_L(IntPtr handle, uint nModuleID, string strName, string strValue, uint nDataType)
	{
		if (handle == IntPtr.Zero)
		{
			return unchecked((int)0xE0000006);
		}
		if (string.IsNullOrEmpty(strName) || strValue == null || (nDataType != 1u && nDataType != 2u))
		{
			return unchecked((int)0xE0000001);
		}
		bool valid = nDataType == 1u
			? int.TryParse(strValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)
			: float.TryParse(strValue, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
		return valid ? SevPlatformHost.SetParamValue(nModuleID, strName, strValue) : unchecked((int)0xE0000001);
	}

	// 原厂声明：C:\Program Files\VisionMaster4.4.0\Development\V4.x\Includes\iMVS-6000PlatformSDKC.h:465
	// IMVS_PF_SetParamList_L(handle, nModuleID, pstModuleParamList)：
	// 批量写参并判断上下限；原厂实现（04906_180617da0）跳过路径/开关类参数，
	// 本产品不链接原厂原生库，这里按同样名单与既有批次写参 seam 实现。
	private static readonly HashSet<string> ParamListLimitSkippedNames = new HashSet<string>(StringComparer.Ordinal)
	{
		"LoadModelPath", "FixtureInit", "StringInput", "LoadCalibPath",
		"SaveCalibPath", "CalibPath0", "CalibPath1", "DebugFlag"
	};

	public static int IMVS_PF_SetParamList_L(IntPtr handle, uint nModuleID, IntPtr pstModuleParamList)
	{
		if (handle == IntPtr.Zero || pstModuleParamList == IntPtr.Zero)
		{
			return handle == IntPtr.Zero ? unchecked((int)0xE0000006) : unchecked((int)0xE0000001);
		}
		ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM_LIST source =
			(ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM_LIST)Marshal.PtrToStructure(
				pstModuleParamList, typeof(ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM_LIST));
		if (source.nParamNum == 0u || source.nParamNum > 128u || source.stModuleParamList == null)
		{
			return unchecked((int)0xE0000001);
		}
		ImvsSdkDefine.IMVS_MODULE_PARAM[] items = new ImvsSdkDefine.IMVS_MODULE_PARAM[128];
		uint written = 0u;
		for (uint i = 0u; i < source.nParamNum; i++)
		{
			ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM item = source.stModuleParamList[i];
			string name = item.strParamName ?? string.Empty;
			if (ParamListLimitSkippedNames.Contains(name))
			{
				continue;
			}
			items[written] = new ImvsSdkDefine.IMVS_MODULE_PARAM
			{
				strParamName = StringUtil.UTF8GetFixLenBytes(name, 128),
				strParamValue = StringUtil.UTF8GetFixLenBytes(item.strParamValue ?? string.Empty, 512),
				nReserved = new uint[4]
			};
			written++;
		}
		if (written == 0u)
		{
			return SevPlatformHost.Ok;
		}
		IntPtr buffer = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_PARAM_LIST)));
		try
		{
			Marshal.StructureToPtr(new ImvsSdkDefine.IMVS_MODULE_PARAM_LIST
			{
				nParamNum = written,
				stModuleParamList = items,
				nReserved = new uint[4]
			}, buffer, false);
			return IMVS_SetParamList(handle, nModuleID, buffer);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetParamValueForImageSource(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath)
	{
		// 与 IMVS_SetParamValue 同形，第四个参数是图像路径；图像源模块的参数就是按名字存的路径。
		return SevPlatformHost.SetParamValue(nModuleID, strName, strPath);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetBinaryLength(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue, uint nRecvWaitTime)
	{
		return SevPlatformHost.GetBinaryLength(nModuleID, ref strValue);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetBinaryData(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue, uint nRecvWaitTime)
	{
		return SevPlatformHost.GetBinaryData(nModuleID, ref strValue);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetBinaryDataEx(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue, uint nRecvWaitTime)
	{
		// 与 IMVS_GetBinaryData 同签名同结构，Ex 版在本产品走同一读取路径。
		return SevPlatformHost.GetBinaryData(nModuleID, ref strValue);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetBinaryData(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO strValue, uint nRecvWaitTime)
	{
		return SevPlatformHost.SetBinaryParam(nModuleID, ref strValue);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_AddOneProcess(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strDisplayName, ref ImvsSdkDefine.IMVS_PROCESS_INFO pstPrcInfo)
	{
		return SevPlatformHost.AddProcess(strDisplayName, ref pstPrcInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetProcName(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName)
	{
		return SevPlatformHost.SetProcessName(nModuleID, strName);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DeleteOneProcess(IntPtr handle, uint nProcessID)
	{
		return SevPlatformHost.RemoveProcess(nProcessID);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	// 原厂签名 (handle, int, pstRelateGlobalIDList)；结构指针本产品不解引用（命令恒回 0xE0000007）。
	public static int IMVS_SetProcRelatedWithGlobal(IntPtr handle, uint nProcessID, IntPtr pstRelateGlobalIDList)
	{
		return SevPlatformHost.SetProcRelatedWithGlobal(handle);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	// 原厂签名 (handle, int, int)；报文 1112 的两个整型字段顺序即实参顺序（05972_1806a9cd0:32）。
	public static int IMVS_DeleteProcRelated(IntPtr handle, uint nProcessID, uint nRelatedId)
	{
		return SevPlatformHost.DeleteProcRelated(handle);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetProcRelatedInfo(IntPtr handle, uint nProcessID, IntPtr pstRelateGlobalIDList)
	{
		return SevPlatformHost.GetProcRelatedInfo(handle);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_AddOneModuleWithProcId(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strModuleName, uint nProcessID)
	{
		// 原厂由服务端在指定流程下新建模块并分配 ID（命令 1019）。
		return SevPlatformHost.AddModuleWithProcessId(nProcessID, strModuleName);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetTakeoverStatus(IntPtr handle, ref ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO stTakeoverInfo)
	{
		return SevPlatformHost.GetTakeoverStatus(ref stTakeoverInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetPlatformDetailedInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO stPlatformInfo)
	{
		return SevPlatformHost.GetPlatformDetailedInfo(ref stPlatformInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetAutoLoadSolution(IntPtr handle, ref ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO stSolInfo)
	{
		return SevPlatformHost.GetAutoLoadSolution(ref stSolInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetAutoLoadSolution(IntPtr handle, ref ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO stSolInfo)
	{
		// 平台侧自动加载上次方案：本产品由宿主在启动时决定是否续开上次方案，
		// 这里只接受设置（记住开关与路径），不改变宿主启动策略。
		SevPlatformHost.AutoLoadSolutionState = stSolInfo.nIfAutoLoad;
		SevPlatformHost.AutoLoadSolutionPath = System.Text.Encoding.UTF8.GetString(stSolInfo.strSolutionPath ?? new byte[0]).Replace("\u0000", string.Empty);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ShieldModuleCbResult(IntPtr handle, uint nShiledFlag = 0u)
	{
		// 全局屏蔽模块结果回调：0 = 不屏蔽（恢复全部上报）、非 0 = 屏蔽（全部不上报）。
		// 落到与 IMVS_SetReportModuleResult_V2 同一张上报开关表，只影响推送，不影响结果缓存写入。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetReportModuleResult(nShiledFlag == 0u ? 2 : 1, 0u, nShiledFlag == 0u)
			? SevPlatformHost.Ok
			: SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ShieldProcess(IntPtr handle, uint nProcessID, uint nShiledFlag)
	{
		return SevPlatformHost.ShieldProcess(nProcessID, nShiledFlag);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetProcedureShieldGlobalCtrl(IntPtr handle, uint nProcessID, ref uint nShiledFlag)
	{
		return SevPlatformHost.GetProcedureShieldGlobalCtrl(nProcessID, ref nShiledFlag);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	// 原厂 PF 版与 IMVS_GetProcedureShieldGlobalCtrl 落到同一实现 FUN_180674330
	// （SM_GetProcedureShieldGlobalCtrl，05283_180643f90:37），仅入口名不同。
	public static int IMVS_PF_GetProcedureShieldStatus(IntPtr handle, uint nProcessID, ref uint nShiledFlag)
	{
		return SevPlatformHost.GetProcedureShieldGlobalCtrl(nProcessID, ref nShiledFlag);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	// 原厂无入参：取全部模块，对 GlobalCameraModule / CameraModule 逐个写 CheckCameraOpened（04990_180630e10）。
	public static int IMVS_PF_SetAllCameraCheckParam(IntPtr handle)
	{
		return SevPlatformHost.SetAllCameraCheckParam(handle);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	// 原厂：句柄无效 0xE0000006，流程 ID 非法 0xE0000001，成功把状态写回出参（05290_1806445d0 → 05925_180696cc0）。
	public static int IMVS_PF_GetProcessWorkStatus(IntPtr handle, uint nProcessID, out int nWorkStatus)
	{
		return SevPlatformHost.GetProcessWorkStatus(handle, nProcessID, out nWorkStatus);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	// 原厂把 nEnableFlag 初值传 1、并回写 nCallBackFlag（05263_180642d50:44 → 05859_1806780b0）。
	public static int IMVS_PF_GetCallBackModuResStatus(IntPtr handle, uint nModuleID, out int nCallBackFlag)
	{
		return SevPlatformHost.GetCallBackModuResStatus(handle, nModuleID, out nCallBackFlag);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_CopyModuleParam(IntPtr handle, uint nSrcModuleId, uint nDstModuleId)
	{
				// 全部参数：运行参数 + 二进制参数 + 界面参数。
		// 模式 2 时参数表在服务端，经 1040 远端复制（见 SevPlatformHost.CopyModuleParams）。
		return SevPlatformHost.CopyModuleParams(nSrcModuleId, nDstModuleId, algorithmOnly: false);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetServerReadyEvent(IntPtr handle)
	{
		// 单进程形态没有独立服务端，「服务端就绪」在引擎初始化完成时即成立，这里只确认后端可用。
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_MakeModulesPrepared(IntPtr handle, IntPtr pstCamPicInfoList)
	{
		// 原厂「加载后静默执行」：VmSolution.Load 在 SDK 模式且 isSilentExecute 时调
		// SilentExecute(1)（legacy/.../Vm.Core/VmSolution.cs:2205-2207），由服务端把全部模块
		// 跑一遍让它们进入就绪（同文件 :3295-3298 注释「在 OnExecuteAfterLoad 中需要调用，否则出错」）。
		// nIsAllModuRun=0 表示只做相机图预置；本产品图像源自行取图、没有相机图预置对象，故不执行。
		// 静默的含义是不向界面推送结果，因此执行期间临时关掉结果上报，结束后恢复。
		int allModules = 0;
		if (pstCamPicInfoList != IntPtr.Zero)
		{
			allModules = Marshal.PtrToStructure<ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST>(pstCamPicInfoList).nIsAllModuRun;
		}
		if (allModules == 0)
		{
			return SevPlatformHost.Ok;
		}
		return SilentExecuteAllModules();
	}

	/// <summary>静默执行全部流程：执行期间不上报结果，结束后恢复上报（异常路径同样恢复）。</summary>
	private static int SilentExecuteAllModules()
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		backend.SetReportModuleResult(1, 0u, false);
		try
		{
			return SevPlatformHost.ExecuteAllProcedures();
		}
		finally
		{
			backend.SetReportModuleResult(2, 0u, true);
		}
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_MakeModulesPreparedBySelfRun(IntPtr handle, IntPtr pstCamPicInfoList)
	{
		// 自执行版与原版走同一套「加载后静默执行」语义（原厂 PF_/非 PF_ 只是调用通道不同）。
		int allModules = 0;
		if (pstCamPicInfoList != IntPtr.Zero)
		{
			allModules = Marshal.PtrToStructure<ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST>(pstCamPicInfoList).nIsAllModuRun;
		}
		if (allModules == 0)
		{
			return SevPlatformHost.Ok;
		}
		return SilentExecuteAllModules();
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetProcedureRunPolicy(IntPtr handle, ref ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TrySetProcedureRunPolicy(stProcRunPolicyInfo))
		{
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetProcedureRunPolicy(IntPtr handle, ref ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo)
	{
		// 运行策略存在方案对象图上（原厂存在服务端），设置页读写同一份值。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy;
		if (backend.TryGetProcedureRunPolicy(out policy))
		{
			stProcRunPolicyInfo = policy;
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetSolutionPath(IntPtr handle, uint nPathSize, IntPtr strSolPath, ref uint nRealPathSize, uint nPasswordSize, IntPtr strPassword, ref uint nRealPwdSize)
	{
		// 输出为 UTF8 字节缓冲（含结尾 0）；缓冲不足时回写实际所需长度，由调用方重分配重试。
		int ret = SevPlatformHost.GetSolutionPath(out string path, out string password);
		if (ret != SevPlatformHost.Ok)
		{
			nRealPathSize = 0u;
			nRealPwdSize = 0u;
			return ret;
		}
		byte[] pathBytes = System.Text.Encoding.UTF8.GetBytes(path ?? string.Empty);
		byte[] pwdBytes = System.Text.Encoding.UTF8.GetBytes(password ?? string.Empty);
		uint needPath = (uint)pathBytes.Length + 1u;
		uint needPwd = (uint)pwdBytes.Length + 1u;
		if (nPathSize < needPath || nPasswordSize < needPwd)
		{
			nRealPathSize = needPath;
			nRealPwdSize = needPwd;
			return SevPlatformHost.BufferTooSmall;
		}
		Marshal.Copy(pathBytes, 0, strSolPath, pathBytes.Length);
		Marshal.WriteByte(strSolPath, pathBytes.Length, 0);
		Marshal.Copy(pwdBytes, 0, strPassword, pwdBytes.Length);
		Marshal.WriteByte(strPassword, pwdBytes.Length, 0);
		nRealPathSize = needPath;
		nRealPwdSize = needPwd;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetProcessorInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_PROCESSOR_INFO pstProcessorInfo)
	{
		// 原厂返回服务端可用逻辑核；本产品为单进程，逻辑核即本机核数。
		pstProcessorInfo.nLogicProcessorNum = Environment.ProcessorCount;
		pstProcessorInfo.strReserved = new byte[512];
		pstProcessorInfo.nReserved = new uint[4];
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_CopyModuleAlgParam(IntPtr handle, uint nSrcModuID, uint nDstModuID)
	{
				// 只复制算法参数（运行参数），不动二进制与界面参数。
		// 模式 2 时参数表在服务端，经 1045 远端复制（见 SevPlatformHost.CopyModuleParams）。
		return SevPlatformHost.CopyModuleParams(nSrcModuID, nDstModuID, algorithmOnly: true);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetDefaultParamList(IntPtr handle, uint nModuleID)
	{
		// 原厂只重置算法参数：SDK发命令（05390_18064a420.c:12-53），服务端经
		// GetDefaultAlgConfigFromXmlFile（03192_180125510.c:59-225）→ SetModuleParam（01076_180042760.c:62-105）。
		// 本方按 Algorithm.xml 默认值逐项写回 ParamValues 并通知每个键；不清 ParamBinary/UIParams。
		// 模式 2 时参数表在服务端，经 1049 远端重置（见 SevPlatformHost.ResetModuleParams）。
		return SevPlatformHost.ResetModuleParams(nModuleID);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_AddGroupSonModule(IntPtr handle, ref ImvsSdkDefine.IMVS_GROUP_MODULE_INFO pstGroupModuInfo)
	{
				// 组与成员都在对象图里：按 IMVS_GROUP_MODULE_INFO 的 nGroupId + anModuleId[] 逐个加入。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		int count = Math.Min(pstGroupModuInfo.nSonModuNum, 2064);
		if (count < 0)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		uint[] moduleIds = new uint[count];
		for (int i = 0; i < count; i++)
		{
		    moduleIds[i] = pstGroupModuInfo.anModuleId[i];
		}
		return backend.TryAddGroupSonModule(pstGroupModuInfo.nGroupId, moduleIds)
		    ? SevPlatformHost.Ok
		    : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_RemoveGroupSonModule(IntPtr handle, ref ImvsSdkDefine.IMVS_GROUP_MODULE_INFO pstGroupModuInfo)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		int count = Math.Min(pstGroupModuInfo.nSonModuNum, 2064);
		if (count < 0)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		uint[] moduleIds = new uint[count];
		for (int i = 0; i < count; i++)
		{
		    moduleIds[i] = pstGroupModuInfo.anModuleId[i];
		}
		return backend.TryRemoveGroupSonModule(pstGroupModuInfo.nGroupId, moduleIds)
		    ? SevPlatformHost.Ok
		    : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DeleteGroupModule(IntPtr handle, uint nGroupModuleID)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryDeleteGroupModule(nGroupModuleID) ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ExportGroupModule(IntPtr handle, uint nGroupId, uint nGroupLevel, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword)
	{
		// 原厂由服务端按组切包；本产品导出该组子集到方案容器格式（不保证与原厂包互通）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TryExportGroupModule(nGroupId, strPath))
		{
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SyncExportGroupModule(IntPtr handle, uint nGroupId, uint nGroupLevel, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword)
	{
		// 同步导出与异步导出口径一致：本产品为进程内同步写出。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TryExportGroupModule(nGroupId, strPath))
		{
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ImportGroupModule(IntPtr handle, uint nProcessID, uint nGroupID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword, uint nIdAllocateWay)
	{
				// 原厂：服务端把 *.grp 展开成组节点及其子树，再回推导入结束事件；本产品在进程内同步完成同一步。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryImportGroupModule(nProcessID, nGroupID, strPath, out uint _, out string _)
		    ? SevPlatformHost.Ok
		    : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_VersionUpgradeFlag(IntPtr handle, bool bToolFlag)
	{
				// 本产品方案容器自带 SchemaVersion，不需要额外的「版本升级标记」；保持成功返回。
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ImportIndependentGroup(IntPtr handle, uint nProcessID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryImportIndependentGroup(nProcessID, strPath, out uint groupId, out string groupName))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		pstModuleInfo.nNodeID = groupId;
		pstModuleInfo.strDisplayName = StringUtil.UTF8GetFixLenBytes(groupName, 256);
		pstModuleInfo.strModuleName = StringUtil.UTF8GetFixLenBytes("IMVSGroup", 64);
		pstModuleInfo.nModuleType = 20u;
		pstModuleInfo.nProcessID = nProcessID;
		pstModuleInfo.strModuleGUID = new byte[256];
		pstModuleInfo.nReserved = new uint[4];
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SyncImportGroupModule(IntPtr handle, uint nProcessID, uint nGroupID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryImportGroupModule(nProcessID, nGroupID, strPath, out uint newGroupId, out string newGroupName))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		pstModuleInfo.nNodeID = newGroupId;
		pstModuleInfo.strDisplayName = StringUtil.UTF8GetFixLenBytes(newGroupName, 256);
		pstModuleInfo.strModuleName = StringUtil.UTF8GetFixLenBytes("IMVSGroup", 64);
		pstModuleInfo.nModuleType = 20u;
		pstModuleInfo.nProcessID = nProcessID;
		pstModuleInfo.strModuleGUID = new byte[256];
		pstModuleInfo.nReserved = new uint[4];
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetGroupIO(IntPtr handle, IntPtr pstGroupIOInfoList)
	{
				// 解析组 IO 声明表（输入/输出各是一组名称），登记到进程内状态，供 GetGroupIOReportMode 之外的读取方使用。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (pstGroupIOInfoList == IntPtr.Zero)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST list =
		    (ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST)Marshal.PtrToStructure(
		        pstGroupIOInfoList, typeof(ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST));
		int inputCount = (int)Math.Min(list.nInputNum, 1024u);
		int outputCount = (int)Math.Min(list.nOutputNum, 1024u);
		string[] inputs = new string[inputCount];
		string[] outputs = new string[outputCount];
		for (int i = 0; i < inputCount; i++)
		{
		    inputs[i] = StringUtil.UTF8GetString(list.stGroupInput[i].strParamName);
		}
		for (int i = 0; i < outputCount; i++)
		{
		    outputs[i] = StringUtil.UTF8GetString(list.stGroupOutput[i].strParamName);
		}
		return backend.TrySetGroupIo(list.nGroupId, inputs, outputs) ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_BindGlobalVarParam(IntPtr handle, IntPtr pGlobalVarInfo)
	{
		if (pGlobalVarInfo == IntPtr.Zero)
		{
			return SevPlatformHost.ParamInvalid;
		}
		ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST info =
			(ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST)Marshal.PtrToStructure(
				pGlobalVarInfo, typeof(ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST));
		return SevPlatformHost.BindGlobalVarParam(ref info);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_UnBindGlobalVarParam(IntPtr handle, IntPtr pstGlobalVarInfo)
	{
		if (pstGlobalVarInfo == IntPtr.Zero)
		{
			return SevPlatformHost.ParamInvalid;
		}
		ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST info =
			(ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST)Marshal.PtrToStructure(
				pstGlobalVarInfo, typeof(ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST));
		return SevPlatformHost.UnBindGlobalVarParam(ref info);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetBindGlobalVarParam(IntPtr handle, uint nModuleId, int nIndex, int nQueNum, IntPtr pGlobalVarInfo)
	{
		if (pGlobalVarInfo == IntPtr.Zero)
		{
			return SevPlatformHost.ParamInvalid;
		}
		ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST info =
			(ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST)Marshal.PtrToStructure(
				pGlobalVarInfo, typeof(ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST));
		int result = SevPlatformHost.GetBindGlobalVarParam(nModuleId, nIndex, nQueNum, ref info);
		if (result == SevPlatformHost.Ok)
		{
			Marshal.StructureToPtr(info, pGlobalVarInfo, true);
		}
		return result;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_LightSaveSolution(IntPtr handle, uint nRecvWaitTime)
	{
		// 保存到当前方案路径；nRecvWaitTime 是原厂服务端的确认等待时间，单进程无意义。
		return SevPlatformHost.LightSaveSolution();
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_NotifyLoadSolutionEnd(IntPtr handle, uint nClientType, int nErrorCode)
	{
		// 通知类入口：原厂客户端用它告知服务端「我已加载完」，本产品同进程加载，加载返回即完成。
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ExportProcess(IntPtr handle, uint nProcessId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword)
	{
		// 原厂由服务端导出一个流程的包；本产品把该流程（含子模块）写成方案容器格式的子集。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TryExportProcess(nProcessId, strPath))
		{
			// 原厂导出完成后由服务端推送 806 号输出信息，客户端 Export_Procedure 在
			// SyncWaitor.Wait 上等它置位（SevSolution.cs:1958-1960）；进程内必须由 seam 上报，
			// 否则删除流程时的撤销导出会一直等下去，表现为「删除没有反应」。
			CSevObjectBase.RaiseProcessExportEnd(nProcessId, strPath, 0);
			return SevPlatformHost.Ok;
		}
		CSevObjectBase.RaiseProcessExportEnd(nProcessId, strPath, SevPlatformHost.Retryable);
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SyncExportProcess(IntPtr handle, uint nProcessId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword)
	{
		// 同步导出流程文件：与 ExportProcess 同一实现（本产品导出本身是同步的）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TryExportProcess(nProcessId, strPath))
		{
			CSevObjectBase.RaiseProcessExportEnd(nProcessId, strPath, 0);
			return SevPlatformHost.Ok;
		}
		CSevObjectBase.RaiseProcessExportEnd(nProcessId, strPath, SevPlatformHost.ParamNotExist);
		return SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ImportProcess(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay)
	{
		// 全局模块来自当前方案（nIsIgnoreGlobal 由导入实现按方案既有全局模块处理），这里只做流程自身的展开。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		bool ok = backend.TryImportProcess(strPath, out uint processId, out string processName);
		// 原厂服务端导入完成后发 809 导入结束；客户端 SyncImportProcess 在 SyncWaitor 上等它置位并回填
		// 新流程 ID/名称，缺这一条导入流程会永久阻塞（ProcessManager.cs:212-240）。
		CSevObjectBase.RaiseProcessImportEnd(processId, processName, strPath,
			ok ? 0 : SevPlatformHost.ParamNotExist);
		return ok ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SyncImportProcess(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_PROCESS_INFO pstProcessInfo)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryImportProcess(strPath, out uint processId, out string processName))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		pstProcessInfo.nProcID = processId;
		pstProcessInfo.strProcName = StringUtil.UTF8GetFixLenBytes(processName, 64);
		pstProcessInfo.nModuleType = 1u;
		pstProcessInfo.strProcGUID = new byte[256];
		pstProcessInfo.nInitErrorCode = 0;
		pstProcessInfo.nReserved = new uint[4];
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetProcRunParam(IntPtr handle, uint nProcessID, uint nStopNGAction)
	{
		// 原厂 VmProcedure.IsProcessRunStop 的 setter 就是 SetProcRunParam(ID, value ? 1 : 0)，
		// getter 用 nStopAction == 1 判定，因此这里 1=NG 时停止、0=继续。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TrySetProcStopOnNg(nProcessID, nStopNGAction)
			? SevPlatformHost.Ok
			: SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetProcRunParam(IntPtr handle, uint nProcessID, ref uint pnStopNGAction)
	{
		// 模式 2 时流程参数在服务端，经 1056 读远端（见 SevPlatformHost.GetProcRunParam）。
		return SevPlatformHost.GetProcRunParam(nProcessID, ref pnStopNGAction);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetObjectLimits(IntPtr handle, ref uint pnMaxProcessNum, ref uint pnMaxModuleNum)
	{
		// 原厂按授权狗给出上限；本产品不接狗，上限取内核对象图容量：
		// 模块上限即 SevSolution.MaxModuleCount，流程上限与 SDK 流程列表容量一致（1000）。
		pnMaxProcessNum = 1000u;
		pnMaxModuleNum = 2048u;
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		backend.TryGetObjectLimits(out pnMaxProcessNum, out pnMaxModuleNum);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetMaxModuleNum(IntPtr handle, uint pnMaxModuleNum)
	{
		return SevPlatformHost.SetMaxModuleNum(pnMaxModuleNum);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_CheckUIParamExist(IntPtr handle, uint nObjectID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strParamName)
	{
		return SevPlatformHost.CheckUIParamExist(nObjectID, strParamName);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetUIParamValue(IntPtr handle, uint nObjectID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strParamName, IntPtr pData, uint nDataLen, uint nRecvWaitTime)
	{
		return SevPlatformHost.SetUIParamValue(nObjectID, strParamName, pData, nDataLen);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetUIParamValueByKey(IntPtr handle, uint nObjectID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strParamName, ref IntPtr pData, ref uint nDataLen, uint nRecvWaitTime)
	{
		return SevPlatformHost.GetUIParamValue(nObjectID, strParamName, ref pData, ref nDataLen);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetUIParamValueByObject(IntPtr handle, uint nObjectID, ref IntPtr pUIObjParamInfoList)
	{
		// 返回 IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex，整块分配，调用方按顶层指针释放一次即可。
		return SevPlatformHost.GetUIParamValueByObject(nObjectID, ref pUIObjParamInfoList);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetFirstLayerModuleTree(IntPtr handle, uint nObjectID, uint nObjectType, IntPtr pNodeTreeInfoList)
	{
		// 同上：节点树来自本地对象图（流程 → 模块；组 → 子模块）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TryFillFirstLayerTree(nObjectID, nObjectType, pNodeTreeInfoList))
		{
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetFirstLayerModuleConnect(IntPtr handle, uint nProcessID, uint nObjectType, ref IntPtr pModuConnectInfoList)
	{
		// 返回结构与 IMVS_GetMultiModuleConnect 一致，只是范围取该流程的直属模块。
		return SevPlatformHost.GetFirstLayerModuleConnect(nProcessID, nObjectType, ref pModuConnectInfoList);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetFirstLayerModuleSubscribe(IntPtr handle, uint nProcessID, uint nObjectType, ref IntPtr pModuSubInfoList)
	{
		// 返回 IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex：该流程直属模块相关的订阅项。
		return SevPlatformHost.GetFirstLayerModuleSubscribe(nProcessID, nObjectType, ref pModuSubInfoList);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ReleaseUIParamData(IntPtr handle)
	{
		// 本产品的界面参数存在各模块对象上，没有跨模块的临时缓存需要释放。
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetReportModuleResult(IntPtr handle, IntPtr pReportModuInfoList)
	{
		// 白名单语义：列表内的模块才上报结果（原厂 IMVS_REPORT_MODULE_RES_INFO_LIST）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (pReportModuInfoList == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST list =
			(ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST)Marshal.PtrToStructure(
				pReportModuInfoList, typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST));
		int count = list.nNum;
		if (count < 0 || count > 2064)
		{
			return SevPlatformHost.ParamNotExist;
		}
		uint[] moduleIds = new uint[count];
		for (int i = 0; i < count; i++)
		{
			moduleIds[i] = list.anReportModuIds[i];
		}
		return backend.SetReportModuleWhitelist(moduleIds) ? SevPlatformHost.Ok : SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetReportModuleResult_V2(IntPtr handle, ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE nMode, uint nModuId = 0u, bool bIsEnable = false)
	{
		// NONE=全关、ALL=全开、PART=单模块开关；只影响推送，不影响结果缓存。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetReportModuleResult((int)nMode, nModuId, bIsEnable)
			? SevPlatformHost.Ok
			: SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetAllReportModuleResult(IntPtr handle)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetReportModuleResult(2, 0u, true) ? SevPlatformHost.Ok : SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetNoneReportModuleResult(IntPtr handle)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetReportModuleResult(1, 0u, false) ? SevPlatformHost.Ok : SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_KeepModuleLastResult(IntPtr handle, uint nModuleID, bool bIsUnchanged)
	{
		// true = 失败轮不覆盖结果、不推送回调；节点状态与耗时照常上报。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TrySetKeepLastResult(nModuleID, bIsUnchanged)
			? SevPlatformHost.Ok
			: SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_QueryModuleRunningState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pQueryModuStaInfoList)
	{
		// 原厂由服务端返回这些模块最近上报的运行状态，客户端按返回下标逐个回填（SevModuleSet 建投影后恢复状态）。
		pQueryModuStaInfoList = IntPtr.Zero;
		if (pastModuleId.anModuleId == null || pastModuleId.nNum <= 0)
		{
			return SevPlatformHost.ParamNotExist;
		}
		int num = Math.Min((int)pastModuleId.nNum, pastModuleId.anModuleId.Length);
		uint[] ids = new uint[num];
		Array.Copy(pastModuleId.anModuleId, ids, num);
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetModuleRunningStates(ids, out IList<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> states))
		{
			return SevPlatformHost.ParamNotExist;
		}

		// 头部与状态数组放在同一块非托管内存：调用方只按返回指针释放一次（IMVS_ReleaseDynamicMemory）。
		int headerSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX));
		int itemSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO));
		IntPtr block = Marshal.AllocHGlobal(headerSize + itemSize * num);
		for (int i = 0; i < headerSize + itemSize * num; i++)
		{
			Marshal.WriteByte(block, i, 0);
		}
		ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX header =
			new ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX
			{
				nNum = num,
				nProcID = 0u,
				nReserved = new uint[4]
			};
		Marshal.StructureToPtr(header, block, false);
		// pstModuleStatuInfoPtr 是结构体私有字段，按偏移补指针（与结果缓冲构建同一手法）。
		int offsetOfItems = Marshal.OffsetOf(
			typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX), "pstModuleStatuInfoPtr").ToInt32();
		Marshal.WriteIntPtr(block, offsetOfItems, new IntPtr(block.ToInt64() + headerSize));
		for (int i = 0; i < num; i++)
		{
			Marshal.StructureToPtr(states[i], new IntPtr(block.ToInt64() + headerSize + itemSize * i), false);
		}
		pQueryModuStaInfoList = block;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	// 原厂 IMVS_QueryCurrentModuleResult（05538_180652c80）转发到与历史结果查询同一个
	// FUN_18069e010，实参把 nIndex 固定为 0、nRequestNum 固定为 1，其余 bNeedImage/bUseResStructMap
	// 固定为 1、bQueryByRunCount/nRunCount 固定为 0（05970_1806a97a0:22），
	// 即「当前结果 = 历史第 0 条，只取一条」。
	public static int IMVS_QueryCurrentModuleResult(IntPtr handle, uint nModuleID, ref IntPtr pQueryModuResInfoList, bool bResBuffFirst)
	{
		return IMVS_QueryModuleHistoryResult(handle, nModuleID, 0, 1u, ref pQueryModuResInfoList, bResBuffFirst, true, true, false, 0u);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_QueryModuleHistoryResult(IntPtr handle, uint nModuleID, int nIndex, uint nRequestNum, ref IntPtr pQueryModuResInfoList, bool bResBuffFirst, bool bNeedImage, bool bUseResStructMap, bool bQueryByRunCount, uint nRunCount)
	{
		pQueryModuResInfoList = IntPtr.Zero;
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		// 原厂语义：bQueryByRunCount 时按执行号过滤（nRunCount），否则按条数偏移分页。
		uint executeCount = bQueryByRunCount ? nRunCount : 0u;
		int requestNum = nRequestNum > int.MaxValue ? int.MaxValue : (int)nRequestNum;
		IList<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> page;
		int totalNum;
		if (!backend.TryQueryModuleResults(nModuleID, executeCount, nIndex, requestNum, out page, out totalNum))
		{
			// 模块不存在：原厂 CModuleRstCache::QueryModuleHistoryResult 返回 0xE0000007。
			return SevPlatformHost.ModuleNotSupported;
		}
		if (totalNum == 0 || page == null || page.Count == 0)
		{
			// 原厂语义：没查到结果返回 0xE0000315（模块输出无法找到），调用方据此返回 null。
			return SevPlatformHost.ResultNotFound;
		}
		pQueryModuResInfoList = SevResultBufferBuilder.Build(page, totalNum);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetDataForExportOperator(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, IntPtr pDataBuff, uint nBuffSize, ref uint nDataLen)
	{
		// 缓冲内容是原厂 MVD 代码导出库（ExportMVDCode.dll）的私有格式，本产品没有等价实现，
		// 明确返回「操作不支持」，让调用方走错误分支，而不是抛异常或返回伪造数据。
		nDataLen = 0u;
		return SevPlatformHost.NotSupported;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetModuleExportData(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strModuDisplayName, uint nWaitTime, ref IntPtr pstModuExportData)
	{
				// 导出为与方案文件同格式的字节流：header(EX) + 数据区同块，调用方按顶层指针释放一次。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		pstModuExportData = IntPtr.Zero;
		if (!backend.TryExportModulesToBytes(new uint[] { nModuleID }, out byte[] payload))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		int headerSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO_EX));
		IntPtr block = Marshal.AllocHGlobal(headerSize + payload.Length);
		Marshal.Copy(payload, 0, IntPtr.Add(block, headerSize), payload.Length);
		ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO_EX header =
		    new ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO_EX
		    {
		        pData = IntPtr.Add(block, headerSize),
		        nDataLen = (uint)payload.Length,
		        nReserved = new uint[4]
		    };
		Marshal.StructureToPtr(header, block, false);
		pstModuExportData = block;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ImportModuleData(IntPtr handle, ref ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INPUT pstImportData)
	{
		// 原厂 nDataType=1 交付模板/模型文件路径，由各工具自己的 ImportModelData 消费；
		// 框架侧只负责把数据块交给模块，格式解释在工具（未实现则返回不支持）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		int count = (int)Math.Min(pstImportData.nDataNum, 16u);
		if (count <= 0)
		{
			return SevPlatformHost.ParamNotExist;
		}
		List<byte[]> items = new List<byte[]>(count);
		for (int index = 0; index < count; index++)
		{
			ImvsSdkDefine.IMVS_PF_IMPORT_MODULE_DATA item = pstImportData.stImportModuData[index];
			if (item.pData == IntPtr.Zero || item.nDataLen == 0u || item.nDataLen > int.MaxValue)
			{
				return SevPlatformHost.ParamNotExist;
			}
			byte[] buffer = new byte[item.nDataLen];
			Marshal.Copy(item.pData, buffer, 0, (int)item.nDataLen);
			items.Add(buffer);
		}
		return backend.TryImportModuleData(pstImportData.nModuleID, pstImportData.nDataType, items)
			? SevPlatformHost.Ok
			: SevPlatformHost.NotSupported;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ImportModuleDataEx(IntPtr handle, ref ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO pstModuImportData, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (pstModuImportData.pData == IntPtr.Zero || pstModuImportData.nDataLen == 0u
		    || pstModuImportData.nDataLen > int.MaxValue)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		byte[] payload = new byte[pstModuImportData.nDataLen];
		Marshal.Copy(pstModuImportData.pData, payload, 0, (int)pstModuImportData.nDataLen);
		string displayName = StringUtil.UTF8GetString(pstModuImportData.strModuDisplayName);
		if (!backend.TryImportModuleDataEx(pstModuImportData.nParentNodeID, displayName, payload,
		    out uint moduleId, out string moduleName, out uint moduleType, out uint processId))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		pstModuleInfo.nNodeID = moduleId;
		pstModuleInfo.strDisplayName = StringUtil.UTF8GetFixLenBytes(displayName, 256);
		pstModuleInfo.strModuleName = StringUtil.UTF8GetFixLenBytes(moduleName, 64);
		pstModuleInfo.nModuleType = moduleType;
		pstModuleInfo.nProcessID = processId;
		pstModuleInfo.strModuleGUID = new byte[256];
		pstModuleInfo.nReserved = new uint[4];
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetInputInt(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo)
	{
		// 列表项按 IMVS_INPUT_INT_INFO{strParamName, nValueNum, pIntValue} 排列（见 DynamicInput 的构造）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		int count = pstIntListInfo.nNum;
		if (count <= 0 || pstIntListInfo.pstIntValueList == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO));
		long baseAddr = pstIntListInfo.pstIntValueList.ToInt64();
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_INPUT_INT_INFO info = (ImvsSdkDefine.IMVS_INPUT_INT_INFO)Marshal.PtrToStructure(
				new IntPtr(baseAddr + i * size), typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO));
			string name = StringUtil.UTF8GetString(info.strParamName);
			int valueNum = Math.Max(info.nValueNum, 0);
			object[] values = new object[valueNum];
			if (valueNum > 0 && info.pIntValue != IntPtr.Zero)
			{
				int[] raw = new int[valueNum];
				Marshal.Copy(info.pIntValue, raw, 0, valueNum);
				for (int k = 0; k < valueNum; k++)
				{
					values[k] = raw[k];
				}
			}
			if (!backend.SetModuleInputValues(nModuleID, name, values))
			{
				return SevPlatformHost.ParamNotExist;
			}
		}
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetInputFloat(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo)
	{
		// 列表项按 IMVS_INPUT_FLOAT_INFO{strParamName, nValueNum, pFloatValue} 排列（见 DynamicInput 的构造）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		int count = pstFloatListInfo.nNum;
		if (count <= 0 || pstFloatListInfo.pstFloatValueList == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO));
		long baseAddr = pstFloatListInfo.pstFloatValueList.ToInt64();
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO info = (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)Marshal.PtrToStructure(
				new IntPtr(baseAddr + i * size), typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO));
			string name = StringUtil.UTF8GetString(info.strParamName);
			int valueNum = Math.Max(info.nValueNum, 0);
			object[] values = new object[valueNum];
			if (valueNum > 0 && info.pFloatValue != IntPtr.Zero)
			{
				float[] raw = new float[valueNum];
				Marshal.Copy(info.pFloatValue, raw, 0, valueNum);
				for (int k = 0; k < valueNum; k++)
				{
					values[k] = raw[k];
				}
			}
			if (!backend.SetModuleInputValues(nModuleID, name, values))
			{
				return SevPlatformHost.ParamNotExist;
			}
		}
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetInputString(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO pstStringListInfo)
	{
		// 列表项按 IMVS_INPUT_STRING_INFO{strParamName, nValueNum, pstStringValue→IMVS_STRING_DATA_INFO[]} 排列。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		int count = pstStringListInfo.nNum;
		if (count <= 0 || pstStringListInfo.pstStringValueList == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		int itemSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_STRING_INFO));
		int dataSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_STRING_DATA_INFO));
		long baseAddr = pstStringListInfo.pstStringValueList.ToInt64();
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_INPUT_STRING_INFO info = (ImvsSdkDefine.IMVS_INPUT_STRING_INFO)Marshal.PtrToStructure(
				new IntPtr(baseAddr + i * itemSize), typeof(ImvsSdkDefine.IMVS_INPUT_STRING_INFO));
			string name = StringUtil.UTF8GetString(info.strParamName);
			int valueNum = Math.Max(info.nValueNum, 0);
			object[] values = new object[valueNum];
			if (valueNum > 0 && info.pstStringValue != IntPtr.Zero)
			{
				long dataAddr = info.pstStringValue.ToInt64();
				for (int k = 0; k < valueNum; k++)
				{
					ImvsSdkDefine.IMVS_STRING_DATA_INFO data =
						(ImvsSdkDefine.IMVS_STRING_DATA_INFO)Marshal.PtrToStructure(
							new IntPtr(dataAddr + k * dataSize), typeof(ImvsSdkDefine.IMVS_STRING_DATA_INFO));
					values[k] = StringUtil.UTF8GetString(data.strValue);
				}
			}
			if (!backend.SetModuleInputValues(nModuleID, name, values))
			{
				return SevPlatformHost.ParamNotExist;
			}
		}
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetInputImage(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo)
	{
				// 像素块只带长度与指针：沿用端口已有图像的宽高/格式，长度不一致返回 ParamNotExist（不裁剪不填充）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (pstImageInfo.nDataLen == 0u || pstImageInfo.nDataLen > int.MaxValue || pstImageInfo.pData == IntPtr.Zero)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		byte[] pixels = new byte[pstImageInfo.nDataLen];
		Marshal.Copy(pstImageInfo.pData, pixels, 0, (int)pstImageInfo.nDataLen);
		string name = StringUtil.UTF8GetString(pstImageInfo.strParamName);
		return backend.SetModuleInputPixels(nModuleID, name, pixels) ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetInputPointset(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstPointsetInfo)
	{
		// 点集块由 DynamicInput.SetInputPointset 生产：逐点 Marshal.StructureToPtr(MatchPoint) 后拼成字节流
		// （DynamicInput.cs:1251-1261、DataTransf.Structure2Bytes），因此每点布局就是 MatchPoint 的托管布局，
		// 按 16 字节（3 float + 1 int）反解回点集写进同名输入端口。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		int pointSize = Marshal.SizeOf(typeof(MatchPoint));
		if (pstPointsetInfo.nDataLen == 0u || pstPointsetInfo.pData == IntPtr.Zero
			|| pstPointsetInfo.nDataLen % (uint)pointSize != 0)
		{
			return SevPlatformHost.ParamNotExist;
		}
		int count = (int)(pstPointsetInfo.nDataLen / (uint)pointSize);
		object[] points = new object[count];
		long baseAddr = pstPointsetInfo.pData.ToInt64();
		for (int i = 0; i < count; i++)
		{
			points[i] = Marshal.PtrToStructure<MatchPoint>(new IntPtr(baseAddr + (long)pointSize * i));
		}
		string name = StringUtil.UTF8GetString(pstPointsetInfo.strParamName);
		return backend.SetModuleInputValues(nModuleID, name, points)
			? SevPlatformHost.Ok
			: SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetInputBytes(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstBytesInfo)
	{
		// 结构与调用方一致：BytesData{nDataLen, pData} 直接填进 IMVS_MODULE_INPUT_DATA_INFO
		// （见 CModuleParamBase.SetInputBytes）。字节端口的托管值是 object[]{ byte[] }。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (pstBytesInfo.nDataLen > int.MaxValue)
		{
			return SevPlatformHost.ParamNotExist;
		}
		int length = (int)pstBytesInfo.nDataLen;
		if (length > 0 && pstBytesInfo.pData == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		string name = StringUtil.UTF8GetString(pstBytesInfo.strParamName);
		byte[] data = new byte[length];
		if (length > 0)
		{
			Marshal.Copy(pstBytesInfo.pData, data, 0, length);
		}
		return backend.SetModuleInputValues(nModuleID, name, new object[] { data })
			? SevPlatformHost.Ok
			: SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DeleteUIParamValue(IntPtr handle, uint nObjectID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strParamName, uint nBlurDelete)
	{
		return SevPlatformHost.DeleteUIParam(nObjectID, strParamName, nBlurDelete);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ExportMultiModuleData(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, uint nWaitTime, ref IntPtr pstModuExportData)
	{
				// 多模块导出：按 IMVS_MODULE_ID_LIST 取模块，序列化成同一容器。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		pstModuExportData = IntPtr.Zero;
		int count = Math.Max(pastModuleId.nNum, 0);
		if (count == 0 || count > 2064)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		uint[] moduleIds = new uint[count];
		for (int i = 0; i < count; i++)
		{
		    moduleIds[i] = pastModuleId.anModuleId[i];
		}
		if (!backend.TryExportModulesToBytes(moduleIds, out byte[] payload))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		int headerSize2 = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO_EX));
		IntPtr block2 = Marshal.AllocHGlobal(headerSize2 + payload.Length);
		Marshal.Copy(payload, 0, IntPtr.Add(block2, headerSize2), payload.Length);
		ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO_EX header2 =
		    new ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO_EX
		    {
		        pData = IntPtr.Add(block2, headerSize2),
		        nDataLen = (uint)payload.Length,
		        nReserved = new uint[4]
		    };
		Marshal.StructureToPtr(header2, block2, false);
		pstModuExportData = block2;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetMultiModuleConnect(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pstModuConnectInfoList)
	{
		return SevPlatformHost.GetMultiModuleConnect(ref pastModuleId, ref pstModuConnectInfoList);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetMultiModuleSubscribe(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pstModuSubInfoList)
	{
		// 原厂订阅表在平台服务端；这里向服务端查询后按同一结构体回填。
		return SevPlatformHost.GetMultiModuleSubscribe(ref pastModuleId, ref pstModuSubInfoList);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetAllGlobalModule(IntPtr handle, IntPtr pstModuleInfoList)
	{
		// 原厂返回对象图里的全局模块（IsGlobalModu）；判定与模块自身一致，不在入口层另立规则。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		if (pstModuleInfoList == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		return backend.TryFillGlobalModuleList(pstModuleInfoList)
			? SevPlatformHost.Ok
			: SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetParamList(IntPtr handle, uint nModuleID, IntPtr pstModuleParamList)
	{
		// 原厂由服务端参数表返回模块参数清单（撤销/重做快照、参数配置比对都读它）。
		// 本产品没有服务端，等价物就是引擎参数表（模块创建时灌入声明默认值，之后随 SetParamValue 更新）。
		if (pstModuleParamList == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetModuleParams(nModuleID, out System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<string, string>> parameters))
		{
			// 原厂参数表里没有该模块时返回「模块 id 不正确」。
			return SevPlatformHost.ModuleNotSupported;
		}
		// 原厂结构：每项 strParamName 128 字节、strParamValue 512 字节（定长，含结尾 0）。
		// 超出容量的参数不能截断后返回：撤销/重做会把截断值原样写回，等于损坏参数。
		// 这类参数在原厂走二进制/界面参数通道，这里跳过并明确记录，不静默截断。
		System.Collections.Generic.List<string> skipped = null;
		int count = 0;
		ImvsSdkDefine.IMVS_MODULE_PARAM[] items = new ImvsSdkDefine.IMVS_MODULE_PARAM[128];
		for (int i = 0; i < 128; i++)
		{
			items[i] = new ImvsSdkDefine.IMVS_MODULE_PARAM
			{
				strParamName = new byte[128],
				strParamValue = new byte[512],
				nReserved = new uint[4]
			};
		}
		foreach (System.Collections.Generic.KeyValuePair<string, string> parameter in parameters)
		{
			if (count >= 128)
			{
				skipped ??= new System.Collections.Generic.List<string>();
				skipped.Add(parameter.Key + "(超出 128 项)");
				continue;
			}
			string name = parameter.Key ?? string.Empty;
			string value = parameter.Value ?? string.Empty;
			if (System.Text.Encoding.UTF8.GetByteCount(name) > 127
				|| System.Text.Encoding.UTF8.GetByteCount(value) > 511)
			{
				skipped ??= new System.Collections.Generic.List<string>();
				skipped.Add(parameter.Key);
				continue;
			}
			items[count].strParamName = StringUtil.UTF8GetFixLenBytes(name, 128);
			items[count].strParamValue = StringUtil.UTF8GetFixLenBytes(value, 512);
			count++;
		}
		if (skipped != null)
		{
			SunEyeVision.Log.LogHelper.Error(
				$"模块 {nModuleID} 的参数清单有 {skipped.Count} 项超出定长通道容量（名称 128B / 值 512B），已跳过：" +
				string.Join(",", skipped));
		}
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST list = new ImvsSdkDefine.IMVS_MODULE_PARAM_LIST
		{
			nParamNum = (uint)count,
			stModuleParamList = items,
			nReserved = new uint[4]
		};
		Marshal.StructureToPtr(list, pstModuleParamList, false);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetParamList(IntPtr handle, uint nModuleID, IntPtr pstModuleParamList)
	{
		// 列表项：IMVS_MODULE_PARAM{strParamName(128), strParamValue(512)}，逐项写入运行参数。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (pstModuleParamList == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST list =
			(ImvsSdkDefine.IMVS_MODULE_PARAM_LIST)Marshal.PtrToStructure(
				pstModuleParamList, typeof(ImvsSdkDefine.IMVS_MODULE_PARAM_LIST));
		int count = (int)Math.Min(list.nParamNum, 128u);
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_PARAM item = list.stModuleParamList[i];
			string name = StringUtil.UTF8GetString(item.strParamName);
			string value = StringUtil.UTF8GetString(item.strParamValue);
			if (!backend.SetParamValue(nModuleID, name, value))
			{
				return SevPlatformHost.ParamNotExist;
			}
		}
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetSolModifyInfo(IntPtr handle, ref uint nSolModify)
	{
		// 脏标记在方案对象上；模式 2 时由服务端持有，经原厂 1078 读远端。
		return SevPlatformHost.GetSolutionModifyInfo(ref nSolModify);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_FuzzyQueryUIParamValue(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strParamName, bool bIsFuzzyQuery, ref IntPtr pUiParamInfoList)
	{
		// 在给定模块范围内按参数名查询界面参数；结构同 GetUIParamValueByObject，整块分配。
		return SevPlatformHost.FuzzyQueryUIParamValue(ref pastModuleId, strParamName, bIsFuzzyQuery, ref pUiParamInfoList);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DeleteAllUIParamValue(IntPtr handle, uint nObjectID)
	{
		return SevPlatformHost.ClearUIParams(nObjectID);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetSolModifyFlag(IntPtr handle, uint nModifyFlag)
	{
		// 同 IMVS_GetSolModifyInfo：模式 2 时脏标记由服务端持有，经原厂 1080 写远端。
		return SevPlatformHost.SetSolutionModifyFlag(nModifyFlag);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_QueryIOBeSubscribed(IntPtr handle, uint nModuleId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strIOName, ImvsSdkDefine.IMVS_IO_BE_SUBSCRIBED_TYPE eIsIoBeSubscribed, ref IntPtr pstIOSubInfoList)
	{
		return SevPlatformHost.QueryIoBeSubscribed(nModuleId, strIOName, pstIOSubInfoList);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DeleteIOBeSubscribedByParams(IntPtr handle, uint nModuleId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strIOName)
	{
		// 删除该模块该输入端口上的参数订阅；没有匹配项返回 ParamNotExist，不静默成功。
		return SevPlatformHost.DeleteIoSubscribedByParams(nModuleId, strIOName);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ClearModuleHistoryResult(IntPtr handle, uint nModuleId)
	{
		// 原厂 CModuleRstCache::ClearModuleHistoryResult：只清空该模块的历史记录、保留保留条数上限
		// （ModuleFrame/02269_1800ce670:51-53），模块不在缓存里返回 0xE0000007（同文件:37-45）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryClearModuleResults(nModuleId)
			? SevPlatformHost.Ok
			: SevPlatformHost.ModuleNotSupported;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetAllProcedureShieldState(IntPtr handle, ref uint nShiledFlag)
	{
		return SevPlatformHost.GetAllProcedureShieldState(ref nShiledFlag);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetMultiModuEnableState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, IntPtr pstModuStateInfo)
	{
		// 与 GetMultiObjectLoadState 同一结构；nEnable 取对象图里模块的真实禁用状态，不再恒为 1。
		return SevPlatformHost.FillMultiObjectLoadState(ref pastModuleId, pstModuStateInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetMultiObjectLoadState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, IntPtr pstModuStateInfo)
	{
		return SevPlatformHost.FillMultiObjectLoadState(ref pastModuleId, pstModuStateInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetProcedureIO(IntPtr handle, IntPtr pstPrcIOInfoList)
	{
				// 结构 IMVS_PROCEDURE_IO_INFO_LIST：nProcedureId + 输入/输出各一组名称。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (pstPrcIOInfoList == IntPtr.Zero)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST list =
		    (ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST)Marshal.PtrToStructure(
		        pstPrcIOInfoList, typeof(ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST));
		int inputCount = (int)Math.Min(list.nInputNum, 1024u);
		int outputCount = (int)Math.Min(list.nOutputNum, 1024u);
		string[] inputs = new string[inputCount];
		string[] outputs = new string[outputCount];
		for (int i = 0; i < inputCount; i++)
		{
		    inputs[i] = StringUtil.UTF8GetString(list.stProcInput[i].strParamName);
		}
		for (int i = 0; i < outputCount; i++)
		{
		    outputs[i] = StringUtil.UTF8GetString(list.stProcOutput[i].strParamName);
		}
		return backend.TrySetProcedureIo(list.nProcedureId, inputs, outputs)
		    ? SevPlatformHost.Ok
		    : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetAutoSaveSolState(IntPtr handle, ref uint pnStatus)
	{
		// 方案自动保存开关由本地对象图承载（原厂存在服务端）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		uint status;
		if (backend.TryGetAutoSaveSolState(out status))
		{
			pnStatus = status;
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetAutoSaveSolState(IntPtr handle, uint nStatus)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TrySetAutoSaveSolState(nStatus))
		{
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_LightSaveSolutionEx(IntPtr handle)
	{
		// 原厂轻量保存：把当前方案写回既有路径（全局变量对话框改完就调它）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryLightSaveSolution() ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetThirdSoftwareInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_THIRD_SOFTWARE_INFO_LIST pstThirdSoftwareInfo)
	{
		// 原厂返回正在对接的第三方软件信息；本产品无第三方对接通道，按 0 项返回。
		pstThirdSoftwareInfo.nNum = 0;
		pstThirdSoftwareInfo.astSoftwareInfo = new ImvsSdkDefine.IMVS_THIRD_SOFTWARE_INFO[16];
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetProcedureWaitTime(IntPtr handle, uint nProcessID, uint nWaitTime)
	{
		// 毫秒；原厂界面 TimeOutSet 标签资源键为 Lang_ProcessTimeOutms，上限 100000。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TrySetProcedureWaitTime(nProcessID, nWaitTime)
			? SevPlatformHost.Ok
			: SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetProcedureWaitTime(IntPtr handle, uint nProcessID, ref uint nWaitTime)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetProcedureWaitTime(nProcessID, out uint waitTime))
		{
			return SevPlatformHost.ParamNotExist;
		}
		nWaitTime = waitTime;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetExecuteDelayTime(IntPtr handle, uint nDelayTime)
	{
		return SevPlatformHost.SetExecuteDelayTime(nDelayTime);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetPrcVersion(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo)
	{
		int ret = SevPlatformHost.GetFileVersion(strPath, out string version);
		if (ret != SevPlatformHost.Ok)
		{
			return ret;
		}
		pstVersionInfo.strCurrentVesionInfo = version;
		pstVersionInfo.nReserved = new uint[4];
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetGroVersion(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo)
	{
		int ret = SevPlatformHost.GetFileVersion(strPath, out string version);
		if (ret != SevPlatformHost.Ok)
		{
			return ret;
		}
		pstVersionInfo.strCurrentVesionInfo = version;
		pstVersionInfo.nReserved = new uint[4];
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetModuInputIOInfo(IntPtr handle, uint nModuId, ref IntPtr pstModuIOInfo)
	{
		return SevPlatformHost.FillModuleIOInfo(nModuId, 1, ref pstModuIOInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetModuOutputIOInfo(IntPtr handle, uint nModuId, uint nDataType, ref IntPtr pstModuIOInfo)
	{
		// nDataType 是调用方要的取用方式（2 = 普通输出、3 = 显示输出），端口集合本身相同。
		return SevPlatformHost.FillModuleIOInfo(nModuId, 2, ref pstModuIOInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetModuInputIOInfo(IntPtr handle, uint nObjectId, IntPtr pstModuInfo)
	{
		return SevPlatformHost.SetModuleIoInfo(nObjectId, 1, pstModuInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetModuOutputIOInfo(IntPtr handle, uint nObjectId, IntPtr pstModuInfo)
	{
		return SevPlatformHost.SetModuleIoInfo(nObjectId, 2, pstModuInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetModuleParamBinding(IntPtr handle, IntPtr pstModuParamInfo)
	{
				return SevPlatformHost.SetModuleParamBinding(pstModuParamInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DelModuleParamBinding(IntPtr handle, ref ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO_LIST pstModuParamInfo)
	{
				return SevPlatformHost.DelModuleParamBinding(ref pstModuParamInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetModuleParamBindingList(IntPtr handle, uint nModuleId, int nIndex, int nQueNum, IntPtr pGlobalVarInfo)
	{
				return SevPlatformHost.GetModuleParamBindingList(nModuleId, nIndex, nQueNum, pGlobalVarInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_AddDynamicParam(IntPtr handle, uint nObjectId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryAddDynamicParam(nObjectId, strName) ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ModifyDynamicParam(IntPtr handle, uint nObjectId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strNameOld, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strNameNew)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryModifyDynamicParam(nObjectId, strNameOld, strNameNew) ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DeleteDynamicParam(IntPtr handle, uint nObjectId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryDeleteDynamicParam(nObjectId, strName) ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetAllDynamicParam(IntPtr handle, uint nObjectId, IntPtr pstParamList)
	{
		// 返回 IMVS_MODULE_PARAM_LIST（nParamNum + 每项 strParamName[128]/strParamValue[512]/nReserved[4]），
		// 与调用方 ModuleManager.GetAllDynamicParam 读的字段一致；此前误填 IMVS_DYNAMIC_PARAM_RELATION_LIST，
		// 调用方按 MODULE_PARAM_LIST 解出来的是 \x08R\0\0 + 名字，动态参数名全部损坏。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (pstParamList == IntPtr.Zero)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		if (!backend.TryGetAllDynamicParam(nObjectId, out string[] names))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST list = new ImvsSdkDefine.IMVS_MODULE_PARAM_LIST
		{
		    nParamNum = (uint)Math.Min(names.Length, 128),
		    stModuleParamList = new ImvsSdkDefine.IMVS_MODULE_PARAM[128],
		    nReserved = new uint[4]
		};
		for (int i = 0; i < list.nParamNum; i++)
		{
		    // 动态参数的值不在登记表里（值就是模块参数本身），此处只回名字，值缓冲区留空。
		    list.stModuleParamList[i] = new ImvsSdkDefine.IMVS_MODULE_PARAM
		    {
		        strParamName = StringUtil.UTF8GetFixLenBytes(names[i] ?? string.Empty, 128),
		        strParamValue = new byte[512],
		        nReserved = new uint[4]
		    };
		}
		Marshal.StructureToPtr(list, pstParamList, false);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_AddDynamicParamRelation(IntPtr handle, uint nDestinID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strDestinName, uint nSourceID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strSourceName)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryAddDynamicParamRelation(nDestinID, strDestinName, nSourceID, strSourceName)
		    ? SevPlatformHost.Ok
		    : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetDynamicParamRelationByKey(IntPtr handle, uint nObjectID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, IntPtr pstRelationList)
	{
				// 每项 = 源对象 ID + 源参数名。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (pstRelationList == IntPtr.Zero)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		if (!backend.TryGetDynamicParamRelations(nObjectID, strName, out IList<KeyValuePair<uint, string>> sources))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION_LIST list = new ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION_LIST
		{
		    nNum = (uint)Math.Min(sources.Count, 128),
		    stRelationList = new ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION[128],
		    nReserved = new uint[4]
		};
		for (int i = 0; i < list.nNum; i++)
		{
		    list.stRelationList[i] = new ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION
		    {
		        nObjectID = sources[i].Key,
		        strName = StringUtil.UTF8GetFixLenBytes(sources[i].Value ?? string.Empty, 128),
		        nReserved = new uint[4]
		    };
		}
		Marshal.StructureToPtr(list, pstRelationList, false);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DeleteDynamicParamRelation(IntPtr handle, uint nDestinID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strDestinName, uint nSourceID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strSourceName)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TryDeleteDynamicParamRelation(nDestinID, strDestinName, nSourceID, strSourceName)
		    ? SevPlatformHost.Ok
		    : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetDynamicRunParamValue(IntPtr handle, uint nObjectId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strValue, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strOptionalParam)
	{
				// 动态运行参数的值就是模块运行参数，直接落同一存储，避免两份值打架。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetParamValue(nObjectId, strName, strValue) ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetDynamicRunParamValue(IntPtr handle, uint nObjectId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, uint nValueSize, IntPtr strValue, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strOptionalParam)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (strValue == IntPtr.Zero || nValueSize == 0u)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		if (!backend.TryGetParamValue(nObjectId, strName, out string text))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		byte[] bytes = System.Text.Encoding.UTF8.GetBytes(text ?? string.Empty);
		int copy = Math.Min(bytes.Length, (int)nValueSize - 1);
		if (copy > 0)
		{
		    Marshal.Copy(bytes, 0, strValue, copy);
		}
		Marshal.WriteByte(strValue, copy, 0);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetDynamicBinaryParamValue(IntPtr handle, uint nObjectId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, IntPtr pData, uint nDataLen, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strOptionalParam)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (nDataLen > 0u && pData == IntPtr.Zero)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		byte[] data = new byte[nDataLen];
		if (nDataLen > 0u)
		{
		    Marshal.Copy(pData, data, 0, (int)nDataLen);
		}
		return backend.SetBinaryParam(nObjectId, strName, data) ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetDynamicBinaryParamValue(IntPtr handle, uint nObjectId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, ref IntPtr pData, ref uint pnDataLen, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strOptionalParam)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetBinaryParam(nObjectId, strName, out byte[] data))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		pData = IntPtr.Zero;
		pnDataLen = 0u;
		if (data == null || data.Length == 0)
		{
		    return SevPlatformHost.Ok;
		}
		pData = Marshal.AllocHGlobal(data.Length);
		Marshal.Copy(data, 0, pData, data.Length);
		pnDataLen = (uint)data.Length;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetDynamicUIParamValue(IntPtr handle, uint nObjectId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, IntPtr pData, uint nDataLen, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strOptionalParam)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (nDataLen > 0u && pData == IntPtr.Zero)
		{
		    return SevPlatformHost.ParamNotExist;
		}
		byte[] data = new byte[nDataLen];
		if (nDataLen > 0u)
		{
		    Marshal.Copy(pData, data, 0, (int)nDataLen);
		}
		return backend.SetUIParam(nObjectId, strName, data) ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetDynamicUIParamValue(IntPtr handle, uint nObjectId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, ref IntPtr pData, ref uint pnDataLen, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strOptionalParam)
	{
				ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetUIParam(nObjectId, strName, out byte[] data))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		pData = IntPtr.Zero;
		pnDataLen = 0u;
		if (data == null || data.Length == 0)
		{
		    return SevPlatformHost.Ok;
		}
		pData = Marshal.AllocHGlobal(data.Length);
		Marshal.Copy(data, 0, pData, data.Length);
		pnDataLen = (uint)data.Length;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DeleteDynamicRelateUIParamValue(IntPtr handle, uint nObjectId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, ImvsSdkDefine.IMVS_FUZZY_MATCH eFuzzyMatchType, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strOptionalParam)
	{
				// 按名字删除该对象的界面参数；模糊匹配类型在本产品按精确名字处理（没有参数树可模糊）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.DeleteUIParam(nObjectId, strName) ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ReleaseDynamicMemory(IntPtr handle, ImvsSdkDefine.IMVS_RELEASE_MEMORY_TYPE eMemType, IntPtr pData)
	{
		return SevPlatformHost.ReleaseDynamicMemory(pData);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_CheckDataEncryptByDongle(IntPtr handle, IntPtr pData, uint nDataLen, ref bool bIsEncrypted)
	{
		// 本产品不使用加密狗，保存出的数据一律未加密。
		bIsEncrypted = false;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetEncryptionFromDongle(IntPtr handle, IntPtr pKeyBuff, uint nBuffSize, ref bool bIsContainKey)
	{
				// NA: 授权校验已按要求取消（不接加密狗）
		return SevPlatformHost.NotSupported;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DataEncryptByDongle(IntPtr handle, IntPtr pDataIn, uint nDataLenIn, IntPtr pKeyBuff, IntPtr pDataOut, uint nDataSizeOut, ref uint nDataLenOut)
	{
				// NA: 授权校验已按要求取消（不接加密狗）
		return SevPlatformHost.NotSupported;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_DataDecryptByDongle(IntPtr handle, IntPtr pDataIn, uint nDataLenIn, IntPtr pKeyBuff, IntPtr pDataOut, uint nDataSizeOut, ref uint nDataLenOut)
	{
				// NA: 授权校验已按要求取消（不接加密狗）
		return SevPlatformHost.NotSupported;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_AddContainerRelateModule(IntPtr handle, ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo)
	{
		// 原厂由服务端在容器下建关联模块并返回 ID 与显示名；本产品只分配 ID 并回默认名，
		// 节点由客户端（SevModuleSet.AddOrGetLocalVariableModule）按返回的 ID 自行创建，避免同 ID 两个实例。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.NextModuleId(out uint newId))
		{
		    return SevPlatformHost.Retryable;
		}
		string defaultName = StringUtil.UTF8GetString(pstRelateModuleInfo.strRelateModuleDefaultName);
		if (string.IsNullOrEmpty(defaultName))
		{
		    defaultName = pstRelateModuleInfo.nRelateModuleType == 26 ? "ProcedureComm" : "LocalVariableModule";
		}
		pstRelateModuleInfo.nRelateModuleId = (int)newId;
		pstRelateModuleInfo.strRelateModuleName = StringUtil.UTF8GetFixLenBytes(defaultName, 256);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetContainerRelateModuleInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo)
	{
		// 原厂语义：容器没有该类型的关联模块时返回 0xE0000302，上层据此返回 null 并跳过。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetContainerRelateModule(pstRelateModuleInfo.nContainerModuleId,
		        pstRelateModuleInfo.nRelateModuleType, out uint relateId, out string relateName))
		{
		    return SevPlatformHost.ModuleNotRelated;
		}
		pstRelateModuleInfo.nRelateModuleId = (int)relateId;
		pstRelateModuleInfo.strRelateModuleName = StringUtil.UTF8GetFixLenBytes(relateName, 256);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetDongleSeries(IntPtr handle, ref int nDongleSeries)
	{
				// NA: 授权校验已按要求取消（不接加密狗）
		return SevPlatformHost.NotSupported;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetVarReportState(IntPtr handle, uint nModuleID, int nState)
	{
		// 模块变量上报开关：0 = 关闭、非 0 = 开启，与单模块结果回调开关同一张表。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetReportModuleResult(3, nModuleID, nState != 0)
			? SevPlatformHost.Ok
			: SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetModuErrorInfoList(IntPtr handle, uint nObjectID, ref ImvsSdkDefine.IMVS_MODULE_RUN_ERROR_INFO_LIST pstErrorInfoList)
	{
				// 每一项：模块 ID、错误码、模块名(64)、显示名(256)，最多 16 项。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryGetModuleErrors(nObjectID, out IList<(uint ModuleId, int ErrorCode, string ModuleName, string DisplayName)> errors))
		{
		    return SevPlatformHost.ParamNotExist;
		}
		ImvsSdkDefine.IMVS_MODULE_RUN_ERROR_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_RUN_ERROR_INFO_LIST
		{
		    nNum = (uint)Math.Min(errors.Count, 16),
		    stModuErrorInfo = new ImvsSdkDefine.IMVS_MODULE_RUN_ERROR_INFO[16],
		    bReserve = new byte[16]
		};
		for (int i = 0; i < list.nNum; i++)
		{
		    list.stModuErrorInfo[i] = new ImvsSdkDefine.IMVS_MODULE_RUN_ERROR_INFO
		    {
		        nModuleID = errors[i].ModuleId,
		        nErrorCode = errors[i].ErrorCode,
		        strModuleName = StringUtil.UTF8GetFixLenBytes(errors[i].ModuleName ?? string.Empty, 64),
		        strDisplayName = StringUtil.UTF8GetFixLenBytes(errors[i].DisplayName ?? string.Empty, 256),
		        bReserve = new byte[16]
		    };
		}
		pstErrorInfoList = list;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetSaveImageModuBigFile(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPath, bool bIsEnableSetBigFile)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TrySetSaveImageModuBigFile(nModuleID, strPath, bIsEnableSetBigFile))
		{
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetSaveImageModuBigFile(IntPtr handle, uint nModuleID, IntPtr strPath, ref bool bIsEnableSetBigFile)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		string path;
		bool enable;
		if (backend.TryGetSaveImageModuBigFile(nModuleID, out path, out enable))
		{
			// 调用方按 260 字节缓冲区接收路径（ServerSDKAPI.IMVS_GetSaveImageModuBigFile）。
			WriteUtf8(strPath, path, 260);
			bIsEnableSetBigFile = enable;
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetGlobalConfig(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strValue)
	{
		// 原厂全局配置存在服务端；本产品由托管后端保存（本机配置），键值语义不变。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TrySetGlobalConfig(nModuleID, strName, strValue))
		{
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetGlobalConfig(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strName, uint nStrValueSize, IntPtr strValue)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		string value;
		if (backend.TryGetGlobalConfig(nModuleID, strName, out value))
		{
			WriteUtf8(strValue, value, (int)nStrValueSize);
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetGroupIOReportMode(IntPtr handle, IntPtr pstGroupIOInfoList)
	{
		// 结构是 IMVS_GROUP_IO_REPORT_MODE_INFO_LIST：nGroupId + nIONum + [nMode, strParamName]×n。
		// 原实现按 IMVS_GROUP_IO_INFO_LIST 解析，字段错位导致模式恒为 0、逐参数模式整份丢失。
		if (pstGroupIOInfoList == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST list =
			(ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST)Marshal.PtrToStructure(
				pstGroupIOInfoList, typeof(ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST));
		int count = Math.Min((int)list.nIONum, list.stGroupIOMode?.Length ?? 0);
		List<KeyValuePair<string, uint>> modes = new List<KeyValuePair<string, uint>>(count);
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO item = list.stGroupIOMode[i];
			string paramName = item.strParamName == null
				? string.Empty
				: Encoding.UTF8.GetString(item.strParamName).TrimEnd('\0');
			modes.Add(new KeyValuePair<string, uint>(paramName, item.nMode));
		}
		// 模式表在服务端：远端模式经 1167 落服务端，本地回退只服务单进程形态。
		return SevPlatformHost.SetGroupIoReportModes(list.nGroupId, modes);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetGroupIOReportMode(IntPtr handle, IntPtr pstGroupIOInfoList)
	{
		// 原厂该入口是原生 DllImport，Get 的命令号未取得；跨进程读取走宿主维护的镜像（与 1036 连跑间隔同口径）。
		if (pstGroupIOInfoList == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST list =
			(ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST)Marshal.PtrToStructure(
				pstGroupIOInfoList, typeof(ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST));
		IReadOnlyList<KeyValuePair<string, uint>> modes = SevPlatformHost.GetGroupIoReportModes(list.nGroupId);
		if (modes == null)
		{
			return SevPlatformHost.ParamNotExist;
		}
		int capacity = list.stGroupIOMode?.Length ?? 0;
		ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO[] items =
			new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO[capacity];
		int write = Math.Min(modes.Count, capacity);
		for (int i = 0; i < write; i++)
		{
			items[i] = new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO
			{
				nMode = modes[i].Value,
				strParamName = SevPlatformHost.FixedUtf8(modes[i].Key, 128)
			};
		}
		list.nIONum = (uint)write;
		list.stGroupIOMode = items;
		Marshal.StructureToPtr(list, pstGroupIOInfoList, false);
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static IntPtr IMVS_PF_GetErrorMsg(uint nErrorCode)
	{
		return SevPlatformHost.GetErrorMsg((int)nErrorCode);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_CreateHandle(ref IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strServerPath)
	{
		// 原厂 CVmObjectBase 静态构造在 ServerSetting 为空时走这里，是本地句柄而非远程句柄；
		// strServerPath 指定 PlatformManager.dll 所在目录，单进程形态由已装配的引擎承担，不按路径二次装载。
		return SevPlatformHost.CreateHandle(out handle);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_ExecuteOnceEX_V30(IntPtr handle, uint nProcessID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strCommand, ref uint pnExecuteCount)
	{
		// 原厂服务端执行一次并回传本次执行号；strCommand 是回调匹配串，单进程没有对端消息，
		// 只用于让调用方区分回调，不参与执行语义。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryExecuteProcedure(nProcessID, out _, out uint executeCount))
		{
			return SevPlatformHost.ModuleNotSupported;
		}
		pnExecuteCount = executeCount;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_CtrlCallBackModuResult(IntPtr handle, uint nModuleID, uint nCallbackStatus)
	{
		// 与原厂非 PF 版同义：单模块结果回调开关，0 = 关闭（StopCallBackModuResult）、
		// 非 0 = 开启（EnableCallBackModuResult，见反编译 ModuleManager.cs:1033-1051）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.SetReportModuleResult(3, nModuleID, nCallbackStatus != 0u)
			? SevPlatformHost.Ok
			: SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_ImportProcess(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strImportPath, string strPassword, bool bOverrideGlobal, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_SYNC_IMPORT_PROCESS_INFO pstProcessInfo)
	{
		// 同步导入流程：建流程节点与子树并回填 ID/显示名（客户端按 nProcID 在对象图里找新流程，
		// 见 SevProcedure.Load）。密码与全局覆盖位由导入实现按当前方案处理，单进程下无服务端分支。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (!backend.TryImportProcess(strImportPath, out uint processId, out string processName))
		{
			return SevPlatformHost.ParamNotExist;
		}
		pstProcessInfo.nProcID = processId;
		pstProcessInfo.strProcName = StringUtil.UTF8GetFixLenBytes(processName ?? string.Empty, 64);
		pstProcessInfo.nReserved = new uint[4];
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_SetImageData(IntPtr handle, IntPtr pInputImageInfo)
	{
		// 原厂 PF 结构自带宽高与像素格式，含义是「喂一张图给该模块的图像输入」；
		// 本产品按模块第一个 IMAGE 输入端口写入，二进制与路径两条分支都落到同一能力。
		if (pInputImageInfo == IntPtr.Zero)
		{
			return SevPlatformHost.ParamNotExist;
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		ImvsSdkDefine.IMVS_PF_INPUT_IMAGE_INFO info =
			Marshal.PtrToStructure<ImvsSdkDefine.IMVS_PF_INPUT_IMAGE_INFO>(pInputImageInfo);
		bool ok;
		if (info.nDataType == 1)
		{
			ok = backend.SetModuleInputImageFromFile(info.nModuleID, info.strImagePath);
		}
		else
		{
			ImvsSdkDefine.IMVS_PF_IMAGE_DATA_INFO data = info.stImageDataInfo;
			if (data.pImgData == IntPtr.Zero || data.iImgDataLen <= 0 || data.iWidth <= 0 || data.iHeight <= 0)
			{
				return SevPlatformHost.ParamNotExist;
			}
			byte[] pixels = new byte[data.iImgDataLen];
			Marshal.Copy(data.pImgData, pixels, 0, data.iImgDataLen);
			// 结构里的格式是 1=Mono8 / 2=RGB，端口协议码见 ImageData.GetPixelFormatByProtocol。
			uint protocolCode = data.iImgFormat == 2 ? 35127316u : 17301505u;
			ok = backend.SetModuleInputImage(info.nModuleID, data.iWidth, data.iHeight, protocolCode, pixels);
		}
		return ok ? SevPlatformHost.Ok : SevPlatformHost.ParamNotExist;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_SetImageBufferNodeNum(IntPtr handle, uint nModuleId, uint nBufferNodeNum)
	{
		// 原厂按模块设置图像结果缓冲槽数（BufferNodeNum，默认 2）。
		// 本产品对应 SevResultSharedMemory 的「执行号取模槽位」，此前固定 2 槽且该入口不支持。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		return backend.TrySetImageBufferNodeCount(nModuleId, nBufferNodeNum)
			? SevPlatformHost.Ok
			: SevPlatformHost.ModuleNotSupported;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_DestroyHandle(IntPtr handle)
	{
		// 与 IMVS_DestroyHandle 同一语义：句柄由本进程持有，销毁后按流程/模块状态一并清空。
		return SevPlatformHost.DestroyHandle();
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_SetModuleResultBuffer(IntPtr handle, bool bBufferEnable, uint nBufferNum)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TrySetModuleResultBuffer(bBufferEnable, nBufferNum))
		{
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_GetModuleResultBuffer(IntPtr handle, ref bool bBufferEnable, ref uint nBufferNum)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		bool enable;
		uint num;
		if (backend.TryGetModuleResultBuffer(out enable, out num))
		{
			bBufferEnable = enable;
			nBufferNum = num;
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetProcedureReentrant(IntPtr handle, bool bReentrantEnable, uint nReentrantNum)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend.TrySetProcedureReentrant(bReentrantEnable, nReentrantNum))
		{
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetProcedureReentrant(IntPtr handle, ref bool bReentrantEnable, ref uint nReentrantNum)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		bool enable;
		uint num;
		if (backend.TryGetProcedureReentrant(out enable, out num))
		{
			bReentrantEnable = enable;
			nReentrantNum = num;
			return SevPlatformHost.Ok;
		}
		return SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_GetDongleAuthority(IntPtr handle)
	{
				// NA: 单进程形态没有跨进程句柄（原厂 PF_* 用于跨进程/远程场景）
		return SevPlatformHost.NotSupported;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_SetFileSuffixVerify(IntPtr handle, bool bVerifyEnable)
	{
		// 文件后缀校验开关：原厂由服务端持有并供调用方读回；本产品落在平台状态表。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		return backend.TrySetFileSuffixVerify(bVerifyEnable, out bool _)
			? SevPlatformHost.Ok
			: SevPlatformHost.Retryable;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_GetModuleIDByFullName(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strFullName, bool bIsIndependentGro, ref uint nModuleId)
	{
		// 按「流程名.模块名」取模块 ID。此前按「PF_ 是跨进程形态」整条拒绝，
		// 但这条能力本身与进程无关（只是按名字查本方案模块表）。
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Engine;
		if (backend == null)
		{
			return SevPlatformHost.Retryable;
		}
		if (!backend.TryGetModuleIdByFullName(strFullName, bIsIndependentGro, out uint moduleId))
		{
			return SevPlatformHost.ParamNotExist;
		}
		nModuleId = moduleId;
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetDongleInfo()
	{
		// 原厂触发服务端查询并回调；本产品不启用授权校验，直接上报「已授权、无限制」。
		SevPlatformHost.ReportDongleInfo();
		return SevPlatformHost.Ok;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_MakeServerReportDongleInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_DONGLE_INFO pstDongleInfo)
	{
		return SevPlatformHost.GetDongleInfo(ref pstDongleInfo);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_PF_SetImageData3D(IntPtr handle, IntPtr pInputImageInfo)
	{
		// 3D 喂图的数据契约（每像素字节布局、坐标与强度图对应关系）手上没有原厂证据，
		// 按证据先行原则不凭推测实现，明确返回不支持让调用方走错误分支。
		return SevPlatformHost.NotSupported;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpInit(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strHost, uint uPort, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strLogin, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strPassword)
	{
		return FtpClient.Connect(strHost, uPort, strLogin, strPassword);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpDownloadFile(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strLocalFile, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strRemoteFile, bool bCover = false)
	{
		return FtpClient.DownloadFile(strLocalFile, strRemoteFile, bCover);
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpDownloadDir(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strLocalDir, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strRemoteDir, bool bCover = false)
	{
		return FtpClient.DownloadDir(strLocalDir, strRemoteDir, bCover);
	}

	/// <summary>
	/// 从本地上传单个文件到远程指定目录
	/// </summary>
	/// <returns></returns>
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpUploadFile(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strLocalFile, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strRemoteFile, bool bCreatDir = true, bool bCover = false)
	{
		return FtpClient.UploadFile(strLocalFile, strRemoteFile, bCreatDir, bCover);
	}

	/// <summary>
	/// 从本地上传整个文件夹到远程目录
	/// </summary>
	/// <returns></returns>
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpUploadDir(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strLocalFile, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strRemoteFile, bool bCover = false)
	{
		return FtpClient.UploadDir(strLocalFile, strRemoteFile, bCover);
	}

	/// <summary>
	/// 检查远程指定目录下是否存在重名文件
	/// </summary>
	/// <returns></returns>
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpCheckFileName(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strRemoteFile)
	{
		return FtpClient.Exists(strRemoteFile);
	}

	/// <summary>
	/// 在远程上创建目录，允许创建多级目录
	/// </summary>
	/// <returns></returns>
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpCreateDir(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strRemoteDir)
	{
		return FtpClient.MakeDirectory(strRemoteDir);
	}

	/// <summary>
	/// 移除远程上的文件
	/// </summary>
	/// <returns></returns>
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpRemoveFile(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strRemoteFile)
	{
		return FtpClient.DeleteFile(strRemoteFile);
	}

	/// <summary>
	/// 移除远程上的文件夹，不允许删除多级目录
	/// </summary>
	/// <returns></returns>
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpRemoveDir(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strRemoteDir)
	{
		return FtpClient.RemoveDirectory(strRemoteDir);
	}

	/// <summary>
	/// 重命名远程上的文件/文件夹
	/// </summary>
	/// <returns></returns>
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpRename(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strOldName, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strNewName)
	{
		return FtpClient.Rename(strOldName, strNewName);
	}

	/// <summary>
	/// 获取远程上的单个文件夹信息
	/// </summary>
	/// <returns></returns>
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpRemoteList(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strRemoteDir, ref int nDataLength, IntPtr pData, bool bOnlyName = false)
	{
		if (pData == IntPtr.Zero || nDataLength <= 0)
		{
			return false;
		}
		// 原厂由内部实现按 LIST/NLST 结果回填文本；本方等价实现：bOnlyName 只给名称，
		// 否则每行「名称|大小」。文本格式待原厂实机对照后校准。
		string text = bOnlyName
			? string.Join("\n", FtpClient.ListNames(strRemoteDir))
			: FormatFtpDetails(FtpClient.ListDetails(strRemoteDir));
		byte[] bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);
		if (bytes.Length > nDataLength)
		{
			// 容量不足时不截断，交由调用方扩容后重试。
			return false;
		}
		Marshal.Copy(bytes, 0, pData, bytes.Length);
		if (bytes.Length < nDataLength)
		{
			Marshal.WriteByte(pData, bytes.Length, 0);
		}
		nDataLength = bytes.Length;
		return true;
	}

	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpRemoteFileList(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strRemoteDir, IntPtr struFTPFileInfo, bool bOnlyName = false)
	{
		if (struFTPFileInfo == IntPtr.Zero)
		{
			return false;
		}
		List<ImvsSdkDefine.FTP_REMOTE_FILE_INFO> items = FtpClient.ListDetails(strRemoteDir);
		int itemSize = Marshal.SizeOf<ImvsSdkDefine.FTP_REMOTE_FILE_INFO>();
		IntPtr array = Marshal.AllocHGlobal(itemSize * Math.Max(items.Count, 1));
		for (int i = 0; i < items.Count; i++)
		{
			Marshal.StructureToPtr(items[i], IntPtr.Add(array, i * itemSize), false);
		}
		// 原厂把数组指针放进列表结构；内存随平台动态内存回收（IMVS_ReleaseDynamicMemory）。
		ImvsSdkDefine.FTP_REMOTE_FILE_LIST_INFO list = new ImvsSdkDefine.FTP_REMOTE_FILE_LIST_INFO
		{
			FTPFileInfos = array,
			FileNum = items.Count
		};
		Marshal.StructureToPtr(list, struFTPFileInfo, false);
		return true;
	}

	/// <summary>把 FTP 详情列表拼成「名称|大小」文本（原厂 IMVS_FtpRemoteList 非 bOnlyName 分支）。</summary>
	private static string FormatFtpDetails(IList<ImvsSdkDefine.FTP_REMOTE_FILE_INFO> items)
	{
		StringBuilder builder = new StringBuilder();
		foreach (ImvsSdkDefine.FTP_REMOTE_FILE_INFO item in items)
		{
			if (builder.Length > 0)
			{
				builder.Append('\n');
			}
			builder.Append(Encoding.UTF8.GetString(item.FileName ?? new byte[0]).TrimEnd('\0'));
			builder.Append('|');
			builder.Append(item.FileSize);
		}
		return builder.ToString();
	}

	/// @fn     IMVS_CheckServerPasswordStatus
	/// @brief  获取Server的密码状态（跨机使用），该接口在CreateHandle前调用，与IMVS_SetServerPassword配合使用
	/// @param  serverIP            [IN]  服务IP
	/// @param  serverPort          [IN]  服务端口
	/// @param  waitingTime         [OUT] 等待时间，锁定时有效
	/// @return IMVS_EC_OK（本机时返回）、需设置密码（IMVS_EC_AUTH_REMOTE_NO_PASSWORD）、已有密码（IMVS_EC_AUTH_ASSWORD_IS_EXIST）、账户已锁定（IMVS_EC_AUTH_USER_LOCKOUT）
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_CheckServerPasswordStatus([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string serverIP, uint serverPort, ref uint waitingTime)
	{
				// NA: 没有独立服务端，服务端连接密码相关入口不适用
		return SevPlatformHost.NotSupported;
	}

	/// @fn     IMVS_SetServerPassword
	/// @brief  设置Server密码， 该接口在CreateHandle前调用，与IMVS_CheckServerPasswordStatus配合使用
	/// @param  serverIP            [IN]  服务IP
	/// @param  serverPort          [IN]  服务端口
	/// @param  password            [IN]  密码
	/// @return 成功，返回CM_OK；失败，返回错误码
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetServerPassword([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string serverIP, uint serverPort, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string password)
	{
				// NA: 没有独立服务端，服务端连接密码相关入口不适用
		return SevPlatformHost.NotSupported;
	}

	/// @fn     IMVS_ModifyServerPassword
	/// @brief  修改Server密码，该接口需要连接服务成功后才能运行
	/// @param  oldPassword         [IN]  旧密码
	/// @param  newPassword         [IN]  新密码
	/// @return 成功，返回CM_OK；失败，返回错误码
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_ModifyServerPassword([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string oldPassword, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string newPassword)
	{
				// NA: 没有独立服务端，服务端连接密码相关入口不适用
		return SevPlatformHost.NotSupported;
	}

	/// @fn     IMVS_StartupVmFrontendWindowOnLinux
	/// @brief  拉起前端运行界面，在DestroyHandle后执行
	/// @param  serverAddress       [IN]  服务地址，形式如: 127.0.0.1:5556
	/// @return 成功，返回IMVS_EC_OK；失败，返回错误码
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_StartupSevFrontendWindowOnLinux([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string serverIP)
	{
				// NA: Linux 专用入口，本产品仅 Windows 桌面形态
		return SevPlatformHost.NotSupported;
	}

	/// @fn     IMVS_GetAlgorithmVersion
	/// @brief  获取算子版本号，包括2d算子和深度算子
	/// @param  normalVersion       [OUT]  2d算子版本
	/// @param  deeplearningVersion [OUT]  深度算子版本
	/// @return 成功，返回IMVS_EC_OK；失败，返回错误码
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GetAlgorithmVersion(ref ImvsSdkDefine.IMVS_ALGORITHM_VERSION_INFO versions)
	{
				// Normal 填产品版本（本产品的算法随产品发布），Deeplearning 本产品无深度学习算法，留空。
		versions.Normal = StringUtil.UTF8GetFixLenBytes(
		    "V" + SunEyeVision.Utility.AppVersionInfo.DisplayVersion, 64);
		versions.Deeplearning = StringUtil.UTF8GetFixLenBytes(string.Empty, 64);
		return SevPlatformHost.Ok;
	}

	/// <summary>
	/// 反初始化
	/// </summary>
	/// <returns></returns>
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static bool IMVS_FtpDeInit(IntPtr handle)
	{
		FtpClient.Close();
		return true;
	}

	/// @fn    IMVS_SetFilePathFromWindows
	/// @brief  把windows下的文件传递到linux，上层传入的是文件路径
	/// @brief  如果nOutPathSize为0，则接口会读出文件中内容然后传递到模块
	/// @brief  如果nOutPathSize为非0，则通过FTP上传文件到linux，然后把linux路径给模块，同时把linux中的路径给调用者
	/// @param  handle                  [IN]        句柄
	/// @param  pInputData              [IN]        传入的windows文件路径
	/// @param  strParamName            [IN]        设置模块参数时的参数名称，如果没有可以置NULL
	/// @param  nModuleID               [IN]        设置模块参数时模块ID
	/// @param  pData                   [OUT]       如果文件需要上传到linux，则里边会赋值liunx文件路径
	/// @param  nDataLen                [IN]        调用者为pOutFilePath分配的长度，默认为0
	/// @return 成功，返回CM_OK；失败，返回对应错误码
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_SetFilePathFromWindows(IntPtr handle, IntPtr pInputData, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strParamName, uint nModuleID, IntPtr pData, ref int nDataLen)
	{
				// NA: 入参 pInputData 的结构未公开，无法解析路径来源
		return SevPlatformHost.NotSupported;
	}

	/// @fn     IMVS_GenerateFileToWindows
	/// @brief  SDK先产生一个linux的临时路径传递到底层，接口根据bDelTempFile配置选择操作步骤
	/// @param  handle                  [IN]        句柄
	/// @param  strLocalPath            [IN]        文件路径
	/// @param  strParamName            [OUT]       参数名
	/// @param  nModuleID               [IN]        设置模块参数时模块ID
	/// @param  pTempPath               [OUT]       liunx端文件路径
	/// @param  bDelTempFile            [IN]        true：则SDK需要把linux文件拷贝到strLocalPath，然后删除linux下的文件。false：则不进行删除操作
	/// @return 成功，返回CM_OK；失败，返回错误码
	// 原 DllImport(".\\iMVS-6000PlatformSDK.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	public static int IMVS_GenerateFileToWindows(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strLocalPath, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.PlatformSDKCS.UTF8Marshaler")] string strParamName, uint nModuleID, IntPtr pTempPath, bool bDelTempFile = true)
	{
				// NA: 入参语义与 pTempPath 结构未公开，无法确定落盘位置
		return SevPlatformHost.NotSupported;
	}

	/// <summary>
	/// 把托管字符串按 UTF-8 写入调用方给的缓冲区（含结尾 0），长度按 bufferSize 截断。
	/// 原厂这些 OUT 字符串参数由原生层直接写缓冲区，托管实现需要自己做同一件事。
	/// </summary>
	private static void WriteUtf8(IntPtr buffer, string value, int bufferSize)
	{
		if (buffer == IntPtr.Zero || bufferSize <= 0)
		{
			return;
		}
		byte[] bytes = System.Text.Encoding.UTF8.GetBytes(value ?? string.Empty);
		int count = bytes.Length < bufferSize - 1 ? bytes.Length : bufferSize - 1;
		if (count > 0)
		{
			Marshal.Copy(bytes, 0, buffer, count);
		}
		Marshal.WriteByte(buffer, count, 0);
	}
}
