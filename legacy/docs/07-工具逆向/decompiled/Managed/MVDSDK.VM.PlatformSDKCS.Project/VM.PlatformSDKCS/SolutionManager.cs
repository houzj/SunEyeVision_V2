using System;
using System.Runtime.InteropServices;
using Hik.Util;
using HikExternalCall.Common;

namespace VM.PlatformSDKCS;

public class SolutionManager
{
	private bool mWaitLoadSolutionFlag;

	private bool mWaitSaveSolutionFlag;

	public event ModuleSolutionSaveBeginCallBack OnSolutionSaveBeginCallBack;

	public event ModuleSolutionSaveProcessCallBack OnSolutionSaveProgressCallBack;

	public event ModuleSolutionSaveEndCallBack OnSolutionSaveEndCallBack;

	public event ModuleSolutionLoadBeginCallBack OnSolutionLoadBeginCallBack;

	public event ModuleSolutionLoadEndCallBack OnSolutionLoadEndCallBack;

	public event ModuleSolutionLoadProcessCallBack OnSolutionLoadProgressCallBack;

	public event ModuleSolutionInterfaceFileCallBack OnSolutionInterfaceFileCallBack;

	public event UIGlobalProcessObjectIDCallBack OnUIGlobalProcessObjectIDCallBack;

	public event GlobalScriptReportCallBack OnGlobalScriptRecvDataCallBack;

	public event ReportDataCallBack OnReportDataToVM;

	public event ResourceUsageCallBack OnResourceUsagePushCallBack;

	public event DongleCallBack OnDongleCallBack;

	public event ServerStatusCallBack OnServerStatusCallBack;

	public event ClientHeartNotice OnClientHeartNotice;

	public event ProxyCrashNotice OnProxyCrashNotice;

	public event GlobalScriptCrashMotice OnGlobalScriptCrashNotice;

	public event ExecuteAfterLoad OnExecuteAfterLoad;

	public event ModelLoadWarn OnModelLoadWarn;

	public event ProcedureUnRegisterCallBack OnProcedureUnRegister;

	public event CloseSolutionCallBack OnCloseSolutionCallBack;

	public event ModuleStartRunStatusCallBack OnModuleContinousRunStatusCallBack;

	public event DataQueueReportDataCallBack OnDataQueueReportDataCallBack;

	public event CommunicationDataCallBack OnCommunicationRecvCallBack;

	public event CommunicationDataCallBack OnCommunicationStatusCallBack;

	public event CameraCollectCallBack OnCameraCollectCallBack;

	public event CommuConnectCallBack OnCommuConnectCallBack;

	public SolutionManager()
	{
		CVmObjectBase.OnModuleSolutionSaveBeginCallBack += GetSolutionSaveBeginCallBackInfo;
		CVmObjectBase.OnModuleSolutionSaveProcessCallBack += GetSolutionSaveProgressCallBackInfo;
		CVmObjectBase.OnModuleSolutionSaveEndCallBack += GetSolutionSaveEndCallBackInfo;
		CVmObjectBase.OnModuleSolutionLoadBeginCallBack += GetSolutionLoadBeginCallBackInfo;
		CVmObjectBase.OnModuleSolutionLoadProcessCallBack += GetSolutionLoadProgressCallBackInfo;
		CVmObjectBase.OnModuleSolutionLoadEndCallBack += GetSolutionLoadEndCallBackInfo;
		CVmObjectBase.OnModuleSolutionInterfaceFileCallBack += GetSolutionInterfaceFileCallBackInfo;
		CVmObjectBase.OnUIGlobalProcessObjectIDCallBack += GetUIGlobalProcessObjectIDCallBackInfo;
		CVmObjectBase.OnGlobalScriptRecvDataCallBack += GlobalScriptReceiveDataCallBackInfo;
		CVmObjectBase.OnReportDataToVM += CVmObjectBase_OnReportDataToVM;
		CVmObjectBase.OnResourceUsagePush += CVmObjectBase_OnResourceUsagePush;
		CVmObjectBase.OnDongleCallBack += CVmObjectBase_OnDongleCallBack;
		CVmObjectBase.OnServerStatusCallBack += CVmObjectBase_OnServerStatusCallBack;
		CVmObjectBase.OnProxyCrashNotice += CVmObjectBase_OnProxyCrashCallBack;
		CVmObjectBase.OnGlobalScriptCrashNotice += CVmObjectBase_OnGlobalScriptCrashCallBack;
		CVmObjectBase.OnExecuteAfterLoad += CVmObjectBase_ExecuteAfterLoad;
		CVmObjectBase.OnModelLoadWarn += CVmObjectBase_OnModelLoadWarn;
		CVmObjectBase.OnProcedureUnRegisterCallBack += GetProcedureUnRegisterCallBackInfo;
		CVmObjectBase.OnCloseSolutionCallBack += GetCloseSolutionCallBackInfo;
		CVmObjectBase.OnModuleContinousRunStatusCallBack += GetPlatformContinousRunStatusCallBack;
		CVmObjectBase.OnDataQueueReportDataCallBack += GetDataQueueReportDataCallBack;
		CVmObjectBase.OnCommuRecvDataCallBack += GetCommuRecvDataCallBack;
		CVmObjectBase.OnCommuStatusCallBack += GetCommuStatusCallBack;
		CVmObjectBase.OnCameraCollectCallBack += GetCameraCollectCallBack;
		CVmObjectBase.OnCommuConnectCallBack += GetCommuConnectCallBack;
	}

	private void CVmObjectBase_OnModelLoadWarn(ImvsSdkDefine.IMVS_LOAD_MODULE_ERROR_INFO_LIST stErrorInfo)
	{
		OnModelLoadWarn?.Invoke(stErrorInfo);
	}

	private void CVmObjectBase_ExecuteAfterLoad(ImvsSdkDefine.IMVS_EXECUTE_STATE_AFTER_LOAD_INFO stExecuteState)
	{
		OnExecuteAfterLoad?.Invoke(stExecuteState);
	}

	private void CVmObjectBase_OnGlobalScriptCrashCallBack(ImvsSdkDefine.IMVS_GLOBALSCRIPT_CRASH_INFO gloabalScriptCrashInfo)
	{
		OnGlobalScriptCrashNotice?.Invoke(gloabalScriptCrashInfo);
	}

	private void CVmObjectBase_OnProxyCrashCallBack(ImvsSdkDefine.IMVS_PROXY_CRASH_SP_INFO proxyCrashInfo)
	{
		OnProxyCrashNotice?.Invoke(proxyCrashInfo);
	}

	private void CVmObjectBase_OnServerStatusCallBack(ImvsSdkDefine.IMVS_SERVER_INFO serverInfo)
	{
		OnServerStatusCallBack?.Invoke(serverInfo);
	}

	private void CVmObjectBase_OnDongleCallBack(ImvsSdkDefine.IMVS_DONGLE_INFO moduleInfo)
	{
		OnDongleCallBack?.Invoke(moduleInfo);
	}

	private void CVmObjectBase_OnResourceUsagePush(ImvsSdkDefine.IMVS_RESOURCE_USAGE_INFO resourceInfo)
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
		num = ServerSDKAPI.IMVS_LoadSolution(CVmObjectBase.mhandle, strPath, strPassword);
		if (num != 0)
		{
			throw new VmException(num);
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
	}

	public void SyncLoadSolution(string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_LoadSolution(CVmObjectBase.mhandle, strPath, strPassword);
		if (num != 0)
		{
			throw new VmException(num);
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
		mWaitLoadSolutionFlag = false;
		SyncWaitor.Wait(ref mWaitLoadSolutionFlag);
	}

	public void SaveSolution(string strPath, string strPassword, IntPtr pData, uint nDataLen)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SaveSolution(CVmObjectBase.mhandle, strPath, strPassword, pData, nDataLen);
		if (num != 0)
		{
			throw new VmException(num);
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
	}

	public void SyncSaveSolution(string strPath, string strPassword, IntPtr pData, uint nDataLen)
	{
		int num = -536870657;
		mWaitSaveSolutionFlag = false;
		num = ServerSDKAPI.IMVS_SaveSolution(CVmObjectBase.mhandle, strPath, strPassword, pData, nDataLen);
		if (num != 0)
		{
			throw new VmException(num);
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
		SyncWaitor.Wait(ref mWaitSaveSolutionFlag);
	}

	public ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? GetAllProcessList()
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST structure = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_PROCESS_INFO_LIST)));
		if (intPtr != IntPtr.Zero)
		{
			num = ServerSDKAPI.IMVS_GetAllProcessList(CVmObjectBase.mhandle, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				VmException ex = new VmException(num);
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
			throw new VmException(num);
		}
	}

	public void CheckPassword(string strPath, string strPassWord, ref int nIsCorrect)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_CheckPassword(strPath, strPassWord, ref nIsCorrect);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public string GetSolutionVersion(string strPath, string strPassWord)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_SOLUTION_VERSION_INFO pstSolutionVersionInfo = default;
		num = ServerSDKAPI.IMVS_GetSolutionVersion(CVmObjectBase.mhandle, strPath, strPassWord, ref pstSolutionVersionInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return pstSolutionVersionInfo.strTargetSolutionInfo;
	}

	public void ExecuteOnce()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExecuteOnce(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void ContinousRunStart()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ContinousRunStart(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void StopExecute(uint nWaitTime = 3u)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_StopExecute(CVmObjectBase.mhandle, nWaitTime);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetcontinousRunInterval(uint nMillSecond)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetContinousRunInterval(CVmObjectBase.mhandle, nMillSecond);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GlobalScriptExecuteOnce()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExecuteOnce4GlobalScript(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GlobalScriptContinousRunStart()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ContinousRunStart4GlobalScript(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GlobalScriptStopExecute()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_StopExecute4GlobalScript(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void StartGlobalScript()
	{
		int num = -536870657;
		IntPtr intPtr = Marshal.AllocHGlobal(2048);
		num = NativeMethods.IMVS_StartGlobalScript(CVmObjectBase.mhandle, 2048u, intPtr);
		Marshal.FreeHGlobal(intPtr);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GetDongleAuthority()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_GetDongleAuthority(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void CloseSolution()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_CloseSolution(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetUIParamValue(uint nObjectID, string strParamName, IntPtr pData, uint nDataLen, uint nRecvWaitTime = 10000u)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetUIParamValue(CVmObjectBase.mhandle, nObjectID, strParamName, pData, nDataLen, nRecvWaitTime);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GetUIParamValueByKey(uint nObjectID, string strParamName, IntPtr pData, ref uint nDataLen)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetUIParamValueByKey(CVmObjectBase.mhandle, nObjectID, strParamName, ref pData, ref nDataLen, 10000u);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void DeleteUIParamValue(uint nObjectID, string strParamName, uint nBlurDelete = 0u)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_DeleteUIParamValue(CVmObjectBase.mhandle, nObjectID, strParamName, nBlurDelete);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void DeleteAllUIParamValue(uint nObjectID)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_DeleteAllUIParamValue(CVmObjectBase.mhandle, nObjectID);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST GetUIParamValueByObject(uint nObjectID)
	{
		try
		{
			int num = -536870657;
			ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex structure = default;
			IntPtr pUIObjParamInfoList = IntPtr.Zero;
			num = ServerSDKAPI.IMVS_GetUIParamValueByObject(CVmObjectBase.mhandle, nObjectID, ref pUIObjParamInfoList);
			if (num != 0)
			{
				throw new VmException(num);
			}
			if (pUIObjParamInfoList != IntPtr.Zero)
			{
				ExternalCallHelper.PtrToStructureWithoutFree(pUIObjParamInfoList, ref structure);
				return new ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST(structure);
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public void ReleaseUIParamData()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ReleaseUIParamData(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetReportModuleResult(ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST stReportModuInfoList)
	{
		int num = -536870657;
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST)));
		Marshal.StructureToPtr((object)stReportModuInfoList, intPtr, true);
		num = ServerSDKAPI.IMVS_SetReportModuleResult(CVmObjectBase.mhandle, intPtr);
		if (num != 0)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			throw new VmException(num);
		}
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
	}

	public void SetReportModuleResult_V2(ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE nMode, uint nModuId = 0u, bool bIsEnable = false)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetReportModuleResult_V2(CVmObjectBase.mhandle, nMode, nModuId, bIsEnable);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetAllReportModuleResult()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetAllReportModuleResult(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetNoneReportModuleResult()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetNoneReportModuleResult(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST? QueryModuleRunningState(uint[] nModuleId)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId = default;
		ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST structure = default;
		IntPtr pQueryModuStaInfoList = IntPtr.Zero;
		pastModuleId.anModuleId = new uint[1024];
		Array.Copy(nModuleId, pastModuleId.anModuleId, nModuleId.Length);
		pastModuleId.nNum = nModuleId.Length;
		num = ServerSDKAPI.IMVS_QueryModuleRunningState(CVmObjectBase.mhandle, ref pastModuleId, ref pQueryModuStaInfoList);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (pQueryModuStaInfoList != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pQueryModuStaInfoList, ref structure);
			return structure;
		}
		return null;
	}

	public ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST? QueryModuleHistoryResult(uint nModuleID, int nIndex, uint nRequestNum, bool bResBuffFirst = true)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST structure = default;
		IntPtr pQueryModuResInfoList = IntPtr.Zero;
		num = ServerSDKAPI.IMVS_QueryModuleHistoryResult(CVmObjectBase.mhandle, nModuleID, nIndex, nRequestNum, ref pQueryModuResInfoList, bResBuffFirst);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (pQueryModuResInfoList != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pQueryModuResInfoList, ref structure);
			return structure;
		}
		return null;
	}

	public ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? QueryModuleOneResult(uint nModuleID, bool bResBuffFirst = true)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST structure = default;
		IntPtr pQueryModuResInfoList = IntPtr.Zero;
		num = ServerSDKAPI.IMVS_QueryModuleHistoryResult(CVmObjectBase.mhandle, nModuleID, 0, 1u, ref pQueryModuResInfoList, bResBuffFirst);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (pQueryModuResInfoList != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pQueryModuResInfoList, ref structure);
			if (1 == structure.nNum)
			{
				return structure.pastModuResultList[0];
			}
			return null;
		}
		return null;
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO_LIST? GetAllModuleList()
	{
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST structure = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST)));
		if (intPtr == IntPtr.Zero)
		{
			throw new VmException(-536870909);
		}
		if (ServerSDKAPI.IMVS_GetAllModuleList(CVmObjectBase.mhandle, intPtr) == 0)
		{
			ExternalCallHelper.PtrToStructure(intPtr, ref structure);
			return structure;
		}
		Marshal.FreeHGlobal(intPtr);
		return null;
	}

	public void SetServerReadyEvent()
	{
		int num = ServerSDKAPI.IMVS_SetServerReadyEvent(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SilentExecute(int bIfAllModu = 0)
	{
		int num = ServerSDKAPI.IMVS_MakeModulesPrepared(stCameraInfoList: new ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST
		{
			nIsAllModuRun = bIfAllModu
		}, handle: CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public bool IsSolModifyInfo()
	{
		uint nSolModify = 0u;
		int num = ServerSDKAPI.IMVS_GetSolModifyInfo(CVmObjectBase.mhandle, ref nSolModify);
		if (num != 0)
		{
			throw new VmException(num);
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
		num = ServerSDKAPI.IMVS_SetSolModifyFlag(CVmObjectBase.mhandle, nModifyFlag);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void ShieldModuleCbResult()
	{
		int num = ServerSDKAPI.IMVS_ShieldModuleCbResult(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public uint GetAutoSaveSolState()
	{
		uint pnStatus = 0u;
		int num = ServerSDKAPI.IMVS_GetAutoSaveSolState(CVmObjectBase.mhandle, ref pnStatus);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return pnStatus;
	}

	public void SetAutoSaveSolState(uint nStatus)
	{
		int num = ServerSDKAPI.IMVS_SetAutoSaveSolState(CVmObjectBase.mhandle, nStatus);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public string GetSolutionPath()
	{
		int num = -536870657;
		uint num2 = 1024u;
		uint nRealPathSize = 0u;
		IntPtr intPtr = Marshal.AllocHGlobal((int)num2);
		num = ServerSDKAPI.IMVS_GetSolutionPath(CVmObjectBase.mhandle, num2, intPtr, ref nRealPathSize);
		if (num != 0 || nRealPathSize == 0)
		{
			throw new VmException(num);
		}
		byte[] array = new byte[nRealPathSize];
		Marshal.Copy(intPtr, array, 0, (int)nRealPathSize);
		string result = StringUtil.UTF8GetString(array).Trim(default(char));
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
		}
		return result;
	}

	public bool bIsThirdSoftwareRun()
	{
		ImvsSdkDefine.IMVS_THIRD_SOFTWARE_INFO_LIST stThirdSoftwareInfo = new ImvsSdkDefine.IMVS_THIRD_SOFTWARE_INFO_LIST
		{
			astSoftwareInfo = new ImvsSdkDefine.IMVS_THIRD_SOFTWARE_INFO[16]
		};
		if (ServerSDKAPI.IMVS_GetThirdSoftwareInfo(CVmObjectBase.mhandle, ref stThirdSoftwareInfo) != 0)
		{
			return false;
		}
		if (stThirdSoftwareInfo.nNum > 0)
		{
			return true;
		}
		return false;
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

	private void GetSolutionLoadEndCallBackInfo(ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO loadSolEndInfo)
	{
		OnSolutionLoadEndCallBack?.Invoke(loadSolEndInfo);
		mWaitLoadSolutionFlag = true;
	}

	private void GetSolutionInterfaceFileCallBackInfo(ImvsSdkDefine.IMVS_SOLUTION_LOAD_INTERFACE_FILE_INFO loadSolInterfaceInfo)
	{
		OnSolutionInterfaceFileCallBack?.Invoke(loadSolInterfaceInfo);
	}

	private void GetUIGlobalProcessObjectIDCallBackInfo(ImvsSdkDefine.IMVS_GLOBAL_PROCESS_UI_OBJECT_INFO globalProcessUiObjInfo)
	{
		OnUIGlobalProcessObjectIDCallBack?.Invoke(globalProcessUiObjInfo);
	}

	private void GlobalScriptReceiveDataCallBackInfo(ImvsSdkDefine.IMVS_GLOBALSCRIPT_REPORTDATA_INFO globalScrptReportInfo)
	{
		OnGlobalScriptRecvDataCallBack?.Invoke(globalScrptReportInfo);
	}

	private void CVmObjectBase_OnReportDataToVM(ImvsSdkDefine.IMVS_ALGORITHM_INIT_RESULT_INFO algResultInfor)
	{
		OnReportDataToVM?.Invoke(algResultInfor);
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

	private void GetCommuConnectCallBack(ImvsSdkDefine.IMVS_COMMUNICATION_CONNECT_INFO connectCollectInfo)
	{
		OnCommuConnectCallBack?.Invoke(connectCollectInfo);
	}
}
