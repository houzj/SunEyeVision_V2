using System;
using System.Runtime.InteropServices;
using SunEyeVision.Log;
using SunEyeVision.Util;
using SunEyeVision.ExternalCall.Common;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 方案管理
/// </summary>
public class SolutionManager
{
	/// <summary>
	/// 方案加载错误码
	/// </summary>
	private int nSolutionLoadErrorCode;

	/// <summary>
	/// 方案保存错误码
	/// </summary>
	private int nSolutionSaveErrorCode;

	/// <summary>
	/// 加载通知标志
	/// </summary>
	private bool mWaitLoadSolutionFlag;

	/// <summary>
	/// 保存通知标志
	/// </summary>
	private bool mWaitSaveSolutionFlag;

	/// <summary>
	/// 开始方案保存
	/// </summary>
	public event ModuleSolutionSaveBeginCallBack OnSolutionSaveBeginCallBack;

	/// <summary>
	/// 方案保存进度
	/// </summary>
	public event ModuleSolutionSaveProcessCallBack OnSolutionSaveProgressCallBack;

	/// <summary>
	/// 方案保存结束
	/// </summary>
	public event ModuleSolutionSaveEndCallBack OnSolutionSaveEndCallBack;

	/// <summary>
	/// 开始加载方案
	/// </summary>
	public event ModuleSolutionLoadBeginCallBack OnSolutionLoadBeginCallBack;

	/// <summary>
	/// 方案加载结束
	/// </summary>
	public event ModuleSolutionLoadEndCallBack OnSolutionLoadEndCallBack;

	/// <summary>
	/// 模块方案加载进度
	/// </summary>
	public event ModuleSolutionLoadProcessCallBack OnSolutionLoadProgressCallBack;

	/// <summary>
	/// 界面数据
	/// </summary>
	public event ModuleSolutionInterfaceFileCallBack OnSolutionInterfaceFileCallBack;

	/// <summary>
	/// 加载方案时通知获取界面数据
	/// </summary>
	public event UIGlobalProcessObjectIDCallBack OnUIGlobalProcessObjectIDCallBack;

	/// <summary>
	/// 接收全局脚本上报数据事件
	/// </summary>
	public event GlobalScriptReportCallBack OnGlobalScriptRecvDataCallBack;

	/// <summary>
	/// 底层模块上报数据到主界面
	/// </summary>
	public event ReportDataCallBack OnReportDataToSev;

	/// <summary>
	/// 底层包资源信息
	/// </summary>
	public event ResourceUsageCallBack OnResourceUsagePushCallBack;

	/// <summary>
	/// 加密狗状态回调
	/// </summary>
	public event DongleCallBack OnDongleCallBack;

	/// <summary>
	/// 服务状态回调
	/// </summary>
	public event ServerStatusCallBack OnServerStatusCallBack;

	/// <summary>
	/// 界面心跳异常
	/// </summary>
	public event ClientHeartNotice OnClientHeartNotice;

	/// <summary>
	/// 代理崩溃
	/// </summary>
	public event ProxyCrashNotice OnProxyCrashNotice;

	/// <summary>
	/// 全局脚本崩溃
	/// </summary>
	public event GlobalScriptCrashMotice OnGlobalScriptCrashNotice;

	/// <summary>
	/// 加载方案后是否执行资源预分配
	/// </summary>
	public event ExecuteAfterLoad OnExecuteAfterLoad;

	/// <summary>
	/// 方案加载时模块错误警告信息
	/// </summary>
	public event ModelLoadWarn OnModelLoadWarn;

	/// <summary>
	/// 流程解注册状态信息
	/// </summary>
	public event ProcedureUnRegisterCallBack OnProcedureUnRegister;

	/// <summary>
	/// 关闭方案状态信息
	/// </summary>
	public event CloseSolutionCallBack OnCloseSolutionCallBack;

	/// <summary>
	/// 连续运行回调
	/// </summary>
	public event ModuleStartRunStatusCallBack OnModuleContinousRunStatusCallBack;

	/// <summary>
	/// 数据队列上报信息
	/// </summary>
	public event DataQueueReportDataCallBack OnDataQueueReportDataCallBack;

	/// <summary>
	/// 接收数据回调 (设备ID(1字节) AddressID(1字节) 数据)
	/// </summary>
	public event CommunicationDataCallBack OnCommunicationRecvCallBack;

	/// <summary>
	/// 通信状态回调 (状态 设备ID(1字节))
	/// </summary>
	public event CommunicationDataCallBack OnCommunicationStatusCallBack;

	/// <summary>
	/// 相机取图结束信息回调
	/// </summary>
	public event CameraCollectCallBack OnCameraCollectCallBack;

	public event CameraCollectCallBack OnCameraCollectStartCallBack;

	/// <summary>
	/// 相机连接状态信息回调（相机断线后，打开全局相机模块配置界面需要较长时间，请耐心等待！）
	/// </summary>
	public event CameraConnectStatusCallBack OnCameraConnectStatusCallBack;

	/// <summary>
	/// 通信连接状态回调
	/// </summary>
	public event CommuConnectCallBack OnCommuConnectCallBack;

	/// <summary>
	/// 全局/局部变量数据上报事件
	/// </summary>
	public event VarValueChangedCallBack OnVarValueChangeCallBack;

	/// <summary>
	/// 方案执行结束
	/// </summary>
	public event SolutionRunEndCallBack OnSolutionRunEndCallBack;

	public SolutionManager()
	{
		CSevObjectBase.OnModuleSolutionSaveBeginCallBack += GetSolutionSaveBeginCallBackInfo;
		CSevObjectBase.OnModuleSolutionSaveProcessCallBack += GetSolutionSaveProgressCallBackInfo;
		CSevObjectBase.OnModuleSolutionSaveEndCallBack += GetSolutionSaveEndCallBackInfo;
		CSevObjectBase.OnModuleSolutionLoadBeginCallBack += GetSolutionLoadBeginCallBackInfo;
		CSevObjectBase.OnModuleSolutionLoadProcessCallBack += GetSolutionLoadProgressCallBackInfo;
		CSevObjectBase.OnModuleSolutionLoadEndCallBack += GetSolutionLoadEndCallBackInfo;
		CSevObjectBase.OnModuleSolutionInterfaceFileCallBack += GetSolutionInterfaceFileCallBackInfo;
		CSevObjectBase.OnUIGlobalProcessObjectIDCallBack += GetUIGlobalProcessObjectIDCallBackInfo;
		CSevObjectBase.OnGlobalScriptRecvDataCallBack += GlobalScriptReceiveDataCallBackInfo;
		CSevObjectBase.OnReportDataToSev += CSevObjectBase_OnReportDataToSev;
		CSevObjectBase.OnResourceUsagePush += CSevObjectBase_OnResourceUsagePush;
		CSevObjectBase.OnDongleCallBack += CSevObjectBase_OnDongleCallBack;
		CSevObjectBase.OnServerStatusCallBack += CSevObjectBase_OnServerStatusCallBack;
		CSevObjectBase.OnProxyCrashNotice += CSevObjectBase_OnProxyCrashCallBack;
		CSevObjectBase.OnGlobalScriptCrashNotice += CSevObjectBase_OnGlobalScriptCrashCallBack;
		CSevObjectBase.OnExecuteAfterLoad += CSevObjectBase_ExecuteAfterLoad;
		CSevObjectBase.OnModelLoadWarn += CSevObjectBase_OnModelLoadWarn;
		CSevObjectBase.OnProcedureUnRegisterCallBack += GetProcedureUnRegisterCallBackInfo;
		CSevObjectBase.OnCloseSolutionCallBack += GetCloseSolutionCallBackInfo;
		CSevObjectBase.OnModuleContinousRunStatusCallBack += GetPlatformContinousRunStatusCallBack;
		CSevObjectBase.OnDataQueueReportDataCallBack += GetDataQueueReportDataCallBack;
		CSevObjectBase.OnCommuRecvDataCallBack += GetCommuRecvDataCallBack;
		CSevObjectBase.OnCommuStatusCallBack += GetCommuStatusCallBack;
		CSevObjectBase.OnCameraCollectCallBack += GetCameraCollectCallBack;
		CSevObjectBase.OnCameraCollectStartCallBack += GetCameraCollectStartCallBack;
		CSevObjectBase.OnCameraConnectStatusCallBack += GetCameraConnectStatusCallBack;
		CSevObjectBase.OnCommuConnectCallBack += GetCommuConnectCallBack;
		CSevObjectBase.OnVarValueChangeCallBack += GetVarValueChangeCallBack;
		CSevObjectBase.OnSolutionRunEndCallBack += GetSolutionRunEndCallBack;
	}

	private void CSevObjectBase_OnModelLoadWarn(ImvsSdkDefine.IMVS_LOAD_MODULE_ERROR_INFO_LIST stErrorInfo)
	{
		OnModelLoadWarn?.Invoke(stErrorInfo);
	}

	private void CSevObjectBase_ExecuteAfterLoad(ImvsSdkDefine.IMVS_EXECUTE_STATE_AFTER_LOAD_INFO stExecuteState)
	{
		OnExecuteAfterLoad?.Invoke(stExecuteState);
	}

	private void CSevObjectBase_OnGlobalScriptCrashCallBack(ImvsSdkDefine.IMVS_GLOBALSCRIPT_CRASH_INFO gloabalScriptCrashInfo)
	{
		OnGlobalScriptCrashNotice?.Invoke(gloabalScriptCrashInfo);
	}

	private void CSevObjectBase_OnProxyCrashCallBack(ImvsSdkDefine.IMVS_PROXY_CRASH_SP_INFO proxyCrashInfo)
	{
		OnProxyCrashNotice?.Invoke(proxyCrashInfo);
	}

	private void CSevObjectBase_OnServerStatusCallBack(ImvsSdkDefine.IMVS_SERVER_INFO serverInfo)
	{
		OnServerStatusCallBack?.Invoke(serverInfo);
	}

	private void CSevObjectBase_OnDongleCallBack(ImvsSdkDefine.IMVS_DONGLE_INFO moduleInfo)
	{
		OnDongleCallBack?.Invoke(moduleInfo);
	}

	private void CSevObjectBase_OnResourceUsagePush(ImvsSdkDefine.IMVS_RESOURCE_USAGE_INFO resourceInfo)
	{
		OnResourceUsagePushCallBack?.Invoke(resourceInfo);
	}

	private void GetProcedureUnRegisterCallBackInfo(ImvsSdkDefine.IMVS_PROCEDURE_UNREGISTER_INFO procUnregisterInfo)
	{
		OnProcedureUnRegister?.Invoke(procUnregisterInfo);
	}

	private void GetCloseSolutionCallBackInfo(ImvsSdkDefine.IMVS_CLOSE_SOLUTION_STATUS_INFO closeSolInfo)
	{
		OnCloseSolutionCallBack?.Invoke(closeSolInfo);
	}

	public void LoadSolution(string strPath, string strPassword)
	{
		int num = -536870657;
		bool flag = true;
		num = ServerSDKAPI.IMVS_LoadSolution(bCheckSolFlag: CSevObjectBase.GetIsSDKMode() ? true : false, handle: CSevObjectBase.mhandle, strPath: strPath, strPassWord: strPassword);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
	}

	public void SyncLoadSolution(string strPath, string strPassword, bool isReportSilent = true)
	{
		int num = -536870657;
		bool flag = true;
		nSolutionLoadErrorCode = 0;
		mWaitLoadSolutionFlag = false;
		num = ServerSDKAPI.IMVS_LoadSolution(bCheckSolFlag: CSevObjectBase.GetIsSDKMode() ? true : false, handle: CSevObjectBase.mhandle, strPath: strPath, strPassWord: strPassword, bReportSilenceRunFlag: isReportSilent);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
		SyncWaitor.Wait(ref mWaitLoadSolutionFlag);
		if (CSevObjectBase.GetIsSDKMode() && nSolutionLoadErrorCode != 0)
		{
			SevCoreException ex2 = new SevCoreException(nSolutionLoadErrorCode);
			throw ex2;
		}
	}

	public void SaveSolution(string strPath, string strPassword, IntPtr pData, uint nDataLen)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SaveSolution(CSevObjectBase.mhandle, strPath, strPassword, pData, nDataLen);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
	}

	public void SyncSaveSolution(string strPath, string strPassword, IntPtr pData, uint nDataLen)
	{
		int num = -536870657;
		nSolutionSaveErrorCode = 0;
		mWaitSaveSolutionFlag = false;
		num = ServerSDKAPI.IMVS_SaveSolution(CSevObjectBase.mhandle, strPath, strPassword, pData, nDataLen);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
		SyncWaitor.Wait(ref mWaitSaveSolutionFlag);
		if (CSevObjectBase.GetIsSDKMode() && nSolutionSaveErrorCode != 0)
		{
			SevCoreException ex2 = new SevCoreException(nSolutionSaveErrorCode);
			throw ex2;
		}
	}

	public ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? GetAllProcessList()
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST structure = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_PROCESS_INFO_LIST)));
		if (intPtr != IntPtr.Zero)
		{
			num = ServerSDKAPI.IMVS_GetAllProcessList(CSevObjectBase.mhandle, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				SevCoreException ex = new SevCoreException(num);
				if (num != -536870122)
				{
					throw ex;
				}
				return structure;
			}
			ExternalCallHelper.PtrToStructure(intPtr, ref structure);
			return structure;
		}
		return null;
	}

	public void CheckSolution(string strPath, ref uint nHasPwd, ref uint nValidFormat)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_CheckSolution(strPath, ref nHasPwd, ref nValidFormat);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void CheckPassword(string strPath, string strPassWord, ref int nIsCorrect)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_CheckPassword(strPath, strPassWord, ref nIsCorrect);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public string GetSolutionVersion(string strPath, string strPassWord)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_SOLUTION_VERSION_INFO pstSolutionVersionInfo = default;
		num = ServerSDKAPI.IMVS_GetSolutionVersion(CSevObjectBase.mhandle, strPath, strPassWord, ref pstSolutionVersionInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return pstSolutionVersionInfo.strTargetSolutionInfo;
	}

	public void ExecuteOnce()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExecuteOnce(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void ContinousRunStart()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ContinousRunStart(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void StopExecute(uint nWaitTime = 3u)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_StopExecute(CSevObjectBase.mhandle, nWaitTime);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetcontinousRunInterval(uint nMillSecond)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetContinousRunInterval(CSevObjectBase.mhandle, nMillSecond);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void GlobalScriptExecuteOnce()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExecuteOnce4GlobalScript(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void GlobalScriptContinousRunStart()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ContinousRunStart4GlobalScript(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void GlobalScriptStopExecute()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_StopExecute4GlobalScript(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void StartGlobalScript()
	{
		int num = -536870657;
		IntPtr intPtr = Marshal.AllocHGlobal(2048);
		num = NativeMethods.IMVS_StartGlobalScript(CSevObjectBase.mhandle, 2048u, intPtr);
		Marshal.FreeHGlobal(intPtr);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void GetDongleAuthority()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_GetDongleAuthority(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void CloseSolution()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_CloseSolution(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetUIParamValue(uint nObjectID, string strParamName, IntPtr pData, uint nDataLen, uint nRecvWaitTime = 10000u)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetUIParamValue(CSevObjectBase.mhandle, nObjectID, strParamName, pData, nDataLen, nRecvWaitTime);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	/// <summary>
	/// 删除对象UI参数
	/// </summary>
	/// <param name="nObjectID"> 对象ID </param>
	/// <param name="strParamName"></param>
	/// <param name="nBlurDelete">是否模糊删除（0：否，1：是）</param>
	/// <returns></returns>
	public void DeleteUIParamValue(uint nObjectID, string strParamName, uint nBlurDelete = 0u)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_DeleteUIParamValue(CSevObjectBase.mhandle, nObjectID, strParamName, nBlurDelete);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void DeleteAllUIParamValue(uint nObjectID)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_DeleteAllUIParamValue(CSevObjectBase.mhandle, nObjectID);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void ReleaseUIParamData()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ReleaseUIParamData(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetReportModuleResult(ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST stReportModuInfoList)
	{
		int num = -536870657;
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST)));
		Marshal.StructureToPtr(stReportModuInfoList, intPtr, fDeleteOld: true);
		num = ServerSDKAPI.IMVS_SetReportModuleResult(CSevObjectBase.mhandle, intPtr);
		if (num != 0)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
	}

	public void SetReportModuleResult_V2(ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE nMode, uint nModuId = 0u, bool bIsEnable = false)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetReportModuleResult_V2(CSevObjectBase.mhandle, nMode, nModuId, bIsEnable);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetAllReportModuleResult()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetAllReportModuleResult(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetNoneReportModuleResult()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetNoneReportModuleResult(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetExecuteDelayTime(uint nDelayTime)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetExecuteDelayTime(CSevObjectBase.mhandle, nDelayTime);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO_LIST? GetAllModuleList()
	{
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST structure = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST)));
		if (intPtr == IntPtr.Zero)
		{
			SevCoreException ex = new SevCoreException(-536870909);
			throw ex;
		}
		int num = ServerSDKAPI.IMVS_GetAllModuleList(CSevObjectBase.mhandle, intPtr);
		if (num == 0)
		{
			ExternalCallHelper.PtrToStructure(intPtr, ref structure);
			return structure;
		}
		Marshal.FreeHGlobal(intPtr);
		throw new SevCoreException(num);
	}

	public void SetServerReadyEvent()
	{
		int num = ServerSDKAPI.IMVS_SetServerReadyEvent(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SilentExecute(int bIfAllModu = 0)
	{
		int num = ServerSDKAPI.IMVS_MakeModulesPrepared(stCameraInfoList: new ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST
		{
			nIsAllModuRun = bIfAllModu
		}, handle: CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	/// <summary>
	/// 获取方案是否修改信息
	/// </summary>
	/// <param name="nSolModify"> 1：有修改，0：无修改 </param>
	/// <returns></returns>
	public bool IsSolModifyInfo()
	{
		uint nSolModify = 0u;
		int num = ServerSDKAPI.IMVS_GetSolModifyInfo(CSevObjectBase.mhandle, ref nSolModify);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		if (nSolModify != 0)
		{
			return true;
		}
		return false;
	}

	public void SetSolModifyFlag(uint nModifyFlag)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetSolModifyFlag(CSevObjectBase.mhandle, nModifyFlag);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	/// <summary>
	/// 屏蔽模块结果回调
	/// </summary>
	public void ShieldModuleCbResult()
	{
		int num = ServerSDKAPI.IMVS_ShieldModuleCbResult(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	/// <summary>
	/// 获取自动保存方案状态信息
	/// </summary>
	/// <returns>自动保存方案状态（1：开启，0：未开启）</returns>
	public uint GetAutoSaveSolState()
	{
		uint pnStatus = 0u;
		int num = ServerSDKAPI.IMVS_GetAutoSaveSolState(CSevObjectBase.mhandle, ref pnStatus);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return pnStatus;
	}

	/// <summary>
	/// 设置自动保存方案状态信息
	/// </summary>
	/// <param name="nStatus"> 自动保存方案状态（1：开启，0：关闭） </param>
	/// <returns></returns>
	public void SetAutoSaveSolState(uint nStatus)
	{
		int num = ServerSDKAPI.IMVS_SetAutoSaveSolState(CSevObjectBase.mhandle, nStatus);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	/// <summary>
	/// 获取方案路径
	/// </summary>
	public string GetSolutionPath(out string strPassword)
	{
		int num = -536870657;
		string text = "";
		uint num2 = 1024u;
		uint nRealPathSize = 0u;
		IntPtr intPtr = Marshal.AllocHGlobal((int)num2);
		uint num3 = 32u;
		IntPtr intPtr2 = Marshal.AllocHGlobal((int)num3);
		uint nRealPwdSize = 0u;
		num = ServerSDKAPI.IMVS_GetSolutionPath(CSevObjectBase.mhandle, num2, intPtr, ref nRealPathSize, num3, intPtr2, ref nRealPwdSize);
		if (num != 0 || nRealPathSize == 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		byte[] array = new byte[nRealPathSize];
		Marshal.Copy(intPtr, array, 0, (int)nRealPathSize);
		text = StringUtil.UTF8GetString(array).Trim(default(char));
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
		}
		if (nRealPwdSize != 0)
		{
			byte[] array2 = new byte[nRealPwdSize];
			Marshal.Copy(intPtr2, array2, 0, (int)nRealPwdSize);
			strPassword = StringUtil.UTF8GetString(array2).Trim(default(char));
		}
		else
		{
			strPassword = null;
		}
		if (intPtr2 != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr2);
		}
		return text;
	}

	/// <summary>
	/// 是否存在第三方软件运行信息
	/// </summary>
	/// <returns>存在：true; 不存在：false</returns>
	public bool bIsThirdSoftwareRun()
	{
		LogHelper.Info("bIsThirdSoftwareRun----begin");
		ImvsSdkDefine.IMVS_THIRD_SOFTWARE_INFO_LIST stThirdSoftwareInfo = new ImvsSdkDefine.IMVS_THIRD_SOFTWARE_INFO_LIST
		{
			astSoftwareInfo = new ImvsSdkDefine.IMVS_THIRD_SOFTWARE_INFO[16]
		};
		int num = ServerSDKAPI.IMVS_GetThirdSoftwareInfo(CSevObjectBase.mhandle, ref stThirdSoftwareInfo);
		LogHelper.Info("bIsThirdSoftwareRun----end");
		if (num != 0)
		{
			return false;
		}
		if (stThirdSoftwareInfo.nNum > 0)
		{
			return true;
		}
		return false;
	}

	/// <summary>
	/// 获取所有可执行流程列表
	/// </summary>
	public void GetAllExecutableProcedure(ref ImvsSdkDefine.IMVS_PROCESS_INFO_LIST stProcessInfoList)
	{
		int num = 0;
		IntPtr zero = IntPtr.Zero;
		zero = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_PROCESS_INFO_LIST)));
		if (IntPtr.Zero != zero)
		{
			num = ServerSDKAPI.IMVS_GetAllExecutableProcedure(CSevObjectBase.mhandle, zero);
			if (num != 0)
			{
				Marshal.FreeHGlobal(zero);
				zero = IntPtr.Zero;
				SevCoreException ex = new SevCoreException(num);
				throw ex;
			}
			ExternalCallHelper.PtrToStructureWithoutFree(zero, ref stProcessInfoList);
			Marshal.FreeHGlobal(zero);
			zero = IntPtr.Zero;
			return;
		}
		num = -536870909;
		SevCoreException ex2 = new SevCoreException(num);
		throw ex2;
	}

	/// <summary>
	/// 校验数据是否加密狗加密
	/// </summary>
	/// <param name="dataByte">校验数据</param>
	/// <param name="isEncrypted">是否加密</param>
	/// <returns>错误码</returns>
	public int CheckDataEncryptByDongle(byte[] dataByte, ref bool isEncrypted)
	{
		int num = -536870657;
		GCHandle gCHandle = GCHandle.Alloc(dataByte, GCHandleType.Pinned);
		try
		{
			IntPtr pData = gCHandle.AddrOfPinnedObject();
			if (!gCHandle.IsAllocated)
			{
				return -536870911;
			}
			num = ServerSDKAPI.IMVS_CheckDataEncryptByDongle(CSevObjectBase.mhandle, pData, (uint)dataByte.Length, ref isEncrypted);
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
		}
		return num;
	}

	/// <summary>
	/// 获取加密狗内密钥
	/// </summary>
	/// <param name="keyBuff">密钥数据</param>
	/// <param name="bIsContainKey">是否设置有密钥</param>
	/// <returns>错误码</returns>
	public int GetEncryptionFromDongle(ref byte[] keyBuff, ref bool bIsContainKey)
	{
		int num = -536870657;
		keyBuff = new byte[16];
		GCHandle gCHandle = GCHandle.Alloc(keyBuff, GCHandleType.Pinned);
		try
		{
			IntPtr pKeyBuff = gCHandle.AddrOfPinnedObject();
			if (!gCHandle.IsAllocated)
			{
				return -536870911;
			}
			num = ServerSDKAPI.IMVS_GetEncryptionFromDongle(CSevObjectBase.mhandle, pKeyBuff, 16u, ref bIsContainKey);
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
		}
		return num;
	}

	/// <summary>
	/// 通过加密狗加密数据
	/// </summary>
	/// <param name="dataIn">明文数据</param>
	/// <param name="keyBuff">密钥数据</param>
	/// <param name="dataOut">密文数据</param>
	/// <returns>错误码</returns>
	public int DataEncryptByDongle(byte[] dataIn, byte[] keyBuff, ref byte[] dataOut)
	{
		int num = -536870657;
		int num2 = dataIn.Length + 84;
		dataOut = new byte[num2];
		GCHandle gCHandle = GCHandle.Alloc(dataIn, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(keyBuff, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(dataOut, GCHandleType.Pinned);
		uint nDataLenOut = 0u;
		try
		{
			IntPtr pDataIn = gCHandle.AddrOfPinnedObject();
			IntPtr pKeyBuff = gCHandle2.AddrOfPinnedObject();
			IntPtr pDataOut = gCHandle3.AddrOfPinnedObject();
			if (!gCHandle.IsAllocated || !gCHandle2.IsAllocated || !gCHandle3.IsAllocated)
			{
				return -536870911;
			}
			num = ServerSDKAPI.IMVS_DataEncryptByDongle(CSevObjectBase.mhandle, pDataIn, (uint)dataIn.Length, pKeyBuff, pDataOut, (uint)num2, ref nDataLenOut);
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
			if (gCHandle2.IsAllocated)
			{
				gCHandle2.Free();
			}
			if (gCHandle3.IsAllocated)
			{
				gCHandle3.Free();
			}
		}
		return num;
	}

	public int SetSaveImageModuBigFile(uint nModuleID, string strPath, bool bIsEnableSetBigFile)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetSaveImageModuBigFile(CSevObjectBase.mhandle, nModuleID, strPath, bIsEnableSetBigFile);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return num;
	}

	public int GetSaveImageModuBigFile(uint nModuleID, ref string strPath, ref bool bIsEnableSetBigFile)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetSaveImageModuBigFile(CSevObjectBase.mhandle, nModuleID, ref strPath, ref bIsEnableSetBigFile);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return num;
	}

	/// <summary>
	/// 通过加密狗解密数据
	/// </summary>
	/// <param name="dataIn">密文数据</param>
	/// <param name="keyBuff">密钥数据</param>
	/// <param name="dataOut">明文数据</param>
	/// <returns>错误码</returns>
	public int DataDecryptByDongle(byte[] dataIn, byte[] keyBuff, ref byte[] dataOut)
	{
		int num = -536870657;
		int num2 = dataIn.Length - 84;
		dataOut = new byte[num2];
		GCHandle gCHandle = GCHandle.Alloc(dataIn, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(keyBuff, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(dataOut, GCHandleType.Pinned);
		uint nDataLenOut = 0u;
		try
		{
			IntPtr pDataIn = gCHandle.AddrOfPinnedObject();
			IntPtr pKeyBuff = gCHandle2.AddrOfPinnedObject();
			IntPtr pDataOut = gCHandle3.AddrOfPinnedObject();
			if (!gCHandle.IsAllocated || !gCHandle2.IsAllocated || !gCHandle3.IsAllocated)
			{
				return -536870911;
			}
			num = ServerSDKAPI.IMVS_DataDecryptByDongle(CSevObjectBase.mhandle, pDataIn, (uint)dataIn.Length, pKeyBuff, pDataOut, (uint)num2, ref nDataLenOut);
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
			if (gCHandle2.IsAllocated)
			{
				gCHandle2.Free();
			}
			if (gCHandle3.IsAllocated)
			{
				gCHandle3.Free();
			}
		}
		return num;
	}

	/// <summary>
	/// 获取加密狗系列
	/// </summary>
	public int GetDongleSeries()
	{
		int num = -536870657;
		int nDongleSeries = 0;
		num = ServerSDKAPI.GetDongleSeries(CSevObjectBase.mhandle, ref nDongleSeries);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return nDongleSeries;
	}

	/// <summary>
	/// 通过全名称获取模块ID
	/// </summary>
	/// <param name="strFullName">全名称</param>
	/// <param name="bIsIndependentGro">是否独立Group</param>
	/// <param name="nModuleId">模块ID</param>
	/// <returns>错误码</returns>
	public int GetModuleIDByFullName(string strFullName, bool bIsIndependentGro, ref uint nModuleId)
	{
		int num = -536870657;
		return ServerSDKAPI.IMVS_PF_GetModuleIDByFullName(CSevObjectBase.mhandle, strFullName, bIsIndependentGro, ref nModuleId);
	}

	/// <summary>
	/// 设置全局参数
	/// </summary>
	/// <param name="nModuleID">预留</param>
	/// <returns>错误码</returns>
	public int SetGlobalConfig(uint nModuleID, string strName, string strValue)
	{
		return ServerSDKAPI.IMVS_SetGlobalConfig(CSevObjectBase.mhandle, nModuleID, strName, strValue);
	}

	/// <summary>
	/// 获取全局参数
	/// </summary>
	/// <param name="nModuleID">预留</param>
	/// <returns>错误码</returns>
	public int GetGlobalConfig(uint nModuleID, string strName, ref string strValue)
	{
		return ServerSDKAPI.IMVS_GetGlobalConfig(CSevObjectBase.mhandle, nModuleID, strName, ref strValue);
	}

	public int MakeServerReportDongleInfo(ref ImvsSdkDefine.IMVS_DONGLE_INFO pstDongleInfo)
	{
		return ServerSDKAPI.IMVS_MakeServerReportDongleInfo(CSevObjectBase.mhandle, ref pstDongleInfo);
	}

	private void GetSolutionSaveBeginCallBackInfo(ImvsSdkDefine.IMVS_SOLUTION_SAVE_BEGEIN_INFO saveSolBeginInfo)
	{
		OnSolutionSaveBeginCallBack?.Invoke(saveSolBeginInfo);
	}

	private void GetSolutionSaveProgressCallBackInfo(ImvsSdkDefine.IMVS_SOLUTION_SAVE_PROCESS_INFO saveSolProcessInfo)
	{
		OnSolutionSaveProgressCallBack?.Invoke(saveSolProcessInfo);
	}

	private void GetSolutionSaveEndCallBackInfo(ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO saveSolSaveEndInfo)
	{
		OnSolutionSaveEndCallBack?.Invoke(saveSolSaveEndInfo);
		nSolutionSaveErrorCode = (int)saveSolSaveEndInfo.nStatus;
		mWaitSaveSolutionFlag = true;
	}

	private void GetSolutionLoadBeginCallBackInfo(ImvsSdkDefine.IMVS_SOLUTION_LOAD_BEGEIN_INFO loadSolBeginInfo)
	{
		OnSolutionLoadBeginCallBack?.Invoke(loadSolBeginInfo);
	}

	private void GetSolutionLoadProgressCallBackInfo(ImvsSdkDefine.IMVS_SOLUTION_LOAD_PROCESS_INFO loadSolProgressInfo)
	{
		OnSolutionLoadProgressCallBack?.Invoke(loadSolProgressInfo);
	}

	/// <summary>
	/// 方案加载结束了
	/// </summary>
	/// <param name="loadSolEndInfo"></param>
	private void GetSolutionLoadEndCallBackInfo(ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO loadSolEndInfo)
	{
		OnSolutionLoadEndCallBack?.Invoke(loadSolEndInfo);
		nSolutionLoadErrorCode = (int)loadSolEndInfo.nStatus;
		for (int i = 0; i < 1000; i++)
		{
			ServerSDKManager.serverSDKManager.mProcessManager.mProcedureNormalFlag[i] = 1u;
		}
		mWaitLoadSolutionFlag = true;
	}

	private void GetSolutionInterfaceFileCallBackInfo(ImvsSdkDefine.IMVS_SOLUTION_LOAD_INTERFACE_FILE_INFO loadSolInterfaceInfo)
	{
		OnSolutionInterfaceFileCallBack?.Invoke(loadSolInterfaceInfo);
	}

	/// <summary>
	/// 界面数据已经到了
	/// </summary>
	/// <param name="globalProcessUiObjInfo"></param>
	private void GetUIGlobalProcessObjectIDCallBackInfo(ImvsSdkDefine.IMVS_GLOBAL_PROCESS_UI_OBJECT_INFO globalProcessUiObjInfo)
	{
		OnUIGlobalProcessObjectIDCallBack?.Invoke(globalProcessUiObjInfo);
	}

	private void GlobalScriptReceiveDataCallBackInfo(ImvsSdkDefine.IMVS_GLOBALSCRIPT_REPORTDATA_INFO globalScrptReportInfo)
	{
		OnGlobalScriptRecvDataCallBack?.Invoke(globalScrptReportInfo);
	}

	private void CSevObjectBase_OnReportDataToSev(ImvsSdkDefine.IMVS_ALGORITHM_INIT_RESULT_INFO algResultInfor)
	{
		OnReportDataToSev?.Invoke(algResultInfor);
	}

	private void GetPlatformContinousRunStatusCallBack(ImvsSdkDefine.IMVS_STATUS_START_RUN_INFO statusInfo)
	{
		OnModuleContinousRunStatusCallBack?.Invoke(statusInfo);
	}

	private void GetDataQueueReportDataCallBack(ImvsSdkDefine.IMVS_REPORT_DATAQUEUE_INFO dataQueueReportInfo)
	{
		OnDataQueueReportDataCallBack?.Invoke(dataQueueReportInfo);
	}

	private void GetCommuRecvDataCallBack(ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO reportDataInfo)
	{
		OnCommunicationRecvCallBack?.Invoke(reportDataInfo);
	}

	private void GetCommuStatusCallBack(ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO reportDataInfo)
	{
		OnCommunicationStatusCallBack?.Invoke(reportDataInfo);
	}

	private void GetCameraCollectCallBack(ImvsSdkDefine.IMVS_CAMERA_COLLECT_INFO cameraCollectInfo)
	{
		OnCameraCollectCallBack?.Invoke(cameraCollectInfo);
	}

	private void GetCameraCollectStartCallBack(ImvsSdkDefine.IMVS_CAMERA_COLLECT_INFO cameraCollectStartInfo)
	{
		OnCameraCollectStartCallBack?.Invoke(cameraCollectStartInfo);
	}

	private void GetCameraConnectStatusCallBack(ImvsSdkDefine.IMVS_CAMERA_CONNECT_STATUS_INFO cameraConnectStatusInfo)
	{
		OnCameraConnectStatusCallBack?.Invoke(cameraConnectStatusInfo);
	}

	private void GetCommuConnectCallBack(ImvsSdkDefine.IMVS_COMMUNICATION_CONNECT_INFO connectCollectInfo)
	{
		OnCommuConnectCallBack?.Invoke(connectCollectInfo);
	}

	private void GetVarValueChangeCallBack(ImvsSdkDefine.IMVS_VAR_REPORT_VALUE_INFO varChangeInfo)
	{
		OnVarValueChangeCallBack?.Invoke(varChangeInfo);
	}

	private void GetSolutionRunEndCallBack()
	{
		OnSolutionRunEndCallBack?.Invoke();
	}
}
