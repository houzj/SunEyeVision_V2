using System;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.UtilSpace;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public static class ServerSDKAPI
{
	public static int IMVS_GetBuildVersion(ref uint nYear, ref uint nMonth, ref uint nDay)
	{
		return NativeMethods.IMVS_GetBuildVersion(ref nYear, ref nMonth, ref nDay);
	}

	public static int IMVS_CreateHandle(ref IntPtr handle, ref ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO pstPlatformBasicInfo)
	{
		return NativeMethods.IMVS_CreateHandle(ref handle, ref pstPlatformBasicInfo);
	}

	public static int IMVS_DestroyHandle(IntPtr handle, uint nTakeoverType = 0u)
	{
		return NativeMethods.IMVS_DestroyHandle(handle, nTakeoverType);
	}

	public static int IMVS_PF_DestroyHandle(IntPtr handle)
	{
		return NativeMethods.IMVS_PF_DestroyHandle(handle);
	}

	public static int IMVS_RegisterOutputPlatformInfoCallBack(IntPtr handle, delegateOutputCallBack pOutputCallBack, IntPtr user)
	{
		return NativeMethods.IMVS_RegisterOutputPlatformInfoCallBack(handle, pOutputCallBack, user);
	}

	public static int IMVS_RegisterOutputPlatformInfoCallBack_V32(IntPtr handle, delegateOutputCallBack pOutputCallBack, IntPtr user)
	{
		return NativeMethods.IMVS_RegisterOutputPlatformInfoCallBack_V32(handle, pOutputCallBack, user);
	}

	public static int IMVS_ClearCustomOutputInfo(IntPtr handle, uint nProcessID)
	{
		return NativeMethods.IMVS_ClearCustomOutputInfo(handle, nProcessID);
	}

	public static int IMVS_GetPlatformDetailedInfo(IntPtr pHandle, IntPtr pstPlatformDetailedInfo)
	{
		return NativeMethods.IMVS_GetPlatformDetailedInfo(pHandle, pstPlatformDetailedInfo);
	}

	public static int IMVS_SubscribeResultEx(IntPtr pHandle, IntPtr pstSubscribeInfo)
	{
		return NativeMethods.IMVS_SubscribeResultEx(pHandle, pstSubscribeInfo);
	}

	public static int IMVS_UnSubscribeResultEx(IntPtr pHhandle, IntPtr pstSubscribeInfo)
	{
		return NativeMethods.IMVS_UnSubscribeResultEx(pHhandle, pstSubscribeInfo);
	}

	public static int IMVS_StopExecute(IntPtr pHandle, uint waitTime)
	{
		return NativeMethods.IMVS_StopExecute(pHandle, waitTime);
	}

	public static int IMVS_StopExecute_V30(IntPtr pHandle, uint processID, uint waitTime)
	{
		return NativeMethods.IMVS_StopExecute_V30(pHandle, processID, waitTime);
	}

	public static int IMVS_CloseOneModule(IntPtr pHandle, uint nModuleId)
	{
		return NativeMethods.IMVS_CloseOneModule(pHandle, nModuleId);
	}

	public static int IMVS_EnableModule(IntPtr pHandle, uint nModuleID, uint nEnableFlag = 0u)
	{
		return NativeMethods.IMVS_EnableModule(pHandle, nModuleID, nEnableFlag);
	}

	public static int IMVS_GetModuleState(IntPtr handle, uint nModuleID, ref uint nModuleState)
	{
		return NativeMethods.IMVS_GetModuleState(handle, nModuleID, ref nModuleState);
	}

	public static int IMVS_ConnectOneModule(IntPtr pHandle, uint nPreModuleId, uint nNextModuleId)
	{
		return NativeMethods.IMVS_ConnectOneModule(pHandle, nPreModuleId, nNextModuleId);
	}

	public static int IMVS_DisConnectOneModule(IntPtr pHandle, uint nPreModuleId, uint nNextModuleId)
	{
		return NativeMethods.IMVS_DisConnectOneModule(pHandle, nPreModuleId, nNextModuleId);
	}

	public static int IMVS_ExecuteOnce(IntPtr pHandle)
	{
		return NativeMethods.IMVS_ExecuteOnce(pHandle, IntPtr.Zero);
	}

	public static int IMVS_ContinousRunStart(IntPtr pHandle)
	{
		return NativeMethods.IMVS_ContinousRunStart(pHandle);
	}

	public static int IMVS_ExecuteOnce_V30(IntPtr pHandle, uint nProcessID, string strCommand = null, bool bIsP2P = false)
	{
		return NativeMethods.IMVS_ExecuteOnce_V30(pHandle, nProcessID, strCommand, bIsP2P);
	}

	public static int IMVS_ContinousRunStart_V30(IntPtr pHandle, uint nProcessID)
	{
		return NativeMethods.IMVS_ContinousRunStart_V30(pHandle, nProcessID);
	}

	public static int IMVS_CloseSolution(IntPtr handle)
	{
		return NativeMethods.IMVS_CloseSolution(handle);
	}

	public static int IMVS_SetContinousRunInterval_V30(IntPtr handle, uint processID, uint millSecond)
	{
		return NativeMethods.IMVS_SetContinousRunInterval_V30(handle, processID, millSecond);
	}

	public static int IMVS_GetProcContinousRunInterval(IntPtr handle, uint processID, ref uint millSecond)
	{
		return NativeMethods.IMVS_GetProcContinousRunInterval(handle, processID, ref millSecond);
	}

	public static int IMVS_SetContinousRunInterval(IntPtr handle, uint millSecond)
	{
		return NativeMethods.IMVS_SetContinousRunInterval(handle, millSecond);
	}

	public static int IMVS_SelfExecuteOneModule(IntPtr handle, uint nModuleId)
	{
		return NativeMethods.IMVS_SelfExecuteOneModule(handle, nModuleId);
	}

	public static int IMVS_SyncSelfExecuteOneModule(IntPtr handle, uint nModuleId)
	{
		return NativeMethods.IMVS_SyncSelfExecuteOneModule(handle, nModuleId);
	}

	public static int IMVS_GetAllModuleList(IntPtr handle, IntPtr pstModuleInfoList)
	{
		return NativeMethods.IMVS_GetAllModuleList(handle, pstModuleInfoList);
	}

	public static int IMVS_GetAllProcessList(IntPtr handle, IntPtr pstProcessInfoList)
	{
		return NativeMethods.IMVS_GetAllProcessList(handle, pstProcessInfoList);
	}

	public static int IMVS_SetModuDisplayName(IntPtr handle, uint nModuleID, string strDisplayName)
	{
		return NativeMethods.IMVS_SetModuDisplayName(handle, nModuleID, strDisplayName);
	}

	public static int IMVS_SetProcName(IntPtr handle, uint nProcessID, string strProcName)
	{
		return NativeMethods.IMVS_SetProcName(handle, nProcessID, strProcName);
	}

	public static int IMVS_CtrlCallBackModuResult(IntPtr handle, uint nModuleID, uint nCallbackStatus)
	{
		return NativeMethods.IMVS_CtrlCallBackModuResult(handle, nModuleID, nCallbackStatus);
	}

	public static int IMVS_SaveSolution(IntPtr handle, string strPath, string strPassWord, IntPtr pData, uint nDataLen)
	{
		return NativeMethods.IMVS_SaveSolution(handle, strPath, strPassWord, pData, nDataLen);
	}

	public static int IMVS_CheckSolution(string strPath, ref uint pnHasPwd, ref uint pnValidFormat)
	{
		return NativeMethods.IMVS_CheckSolution(strPath, ref pnHasPwd, ref pnValidFormat);
	}

	public static int IMVS_CheckPassword(string strPath, string strPassWord, ref int pnIsCorrect)
	{
		return NativeMethods.IMVS_CheckPassword(strPath, strPassWord, ref pnIsCorrect);
	}

	public static int IMVS_GetSolutionVersion(IntPtr handle, string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_SOLUTION_VERSION_INFO pstSolutionVersionInfo)
	{
		return NativeMethods.IMVS_GetSolutionVersion(handle, strPath, strPassWord, ref pstSolutionVersionInfo);
	}

	public static int IMVS_LoadSolution(IntPtr handle, string strPath, string strPassWord)
	{
		return NativeMethods.IMVS_LoadSolution(handle, strPath, strPassWord);
	}

	public static string IMVS_GetLastError()
	{
		return NativeMethods.IMVS_GetLastError();
	}

	public static int IMVS_AddOneModule(IntPtr handle, ref ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO pstSyncAddModuInput, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo)
	{
		return NativeMethods.IMVS_AddOneModule(handle, ref pstSyncAddModuInput, ref pstModuleInfo);
	}

	public static int IMVS_AddOneModule(IntPtr handle, string strModuleName, uint nProcessId)
	{
		return NativeMethods.IMVS_AddOneModuleWithProcId(handle, strModuleName, nProcessId);
	}

	public static int IMVS_AddOneProcess(IntPtr handle, string strDisplayName, ref ImvsSdkDefine.IMVS_PROCESS_INFO stPrcInfo)
	{
		return NativeMethods.IMVS_AddOneProcess(handle, strDisplayName, ref stPrcInfo);
	}

	public static int IMVS_GetParamValue(IntPtr handle, uint nModuleID, string strName, ref string strValue)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(4096);
		int num = NativeMethods.IMVS_GetParamValue(handle, nModuleID, strName, 4096u, intPtr);
		if (num == 0)
		{
			strValue = (string)UTF8Marshaler.GetInstance("cookie").MarshalNativeToManaged(intPtr);
		}
		Marshal.FreeHGlobal(intPtr);
		return num;
	}

	public static int IMVS_SetParamValue(IntPtr handle, uint nModuleID, string strName, string strValue)
	{
		return NativeMethods.IMVS_SetParamValue(handle, nModuleID, strName, strValue);
	}

	public static int IMVS_SetParamValueForImageSource(IntPtr handle, uint nModuleID, string strParam, string strPath)
	{
		return NativeMethods.IMVS_SetParamValueForImageSource(handle, nModuleID, strParam, strPath);
	}

	public static int IMVS_DeleteOneProcess(IntPtr handle, uint nProcessID)
	{
		return NativeMethods.IMVS_DeleteOneProcess(handle, nProcessID);
	}

	public static int IMVS_ExecuteOnce4GlobalScript(IntPtr handle)
	{
		return NativeMethods.IMVS_ExecuteOnce4GlobalScript(handle);
	}

	public static int IMVS_ContinousRunStart4GlobalScript(IntPtr handle)
	{
		return NativeMethods.IMVS_ContinousRunStart4GlobalScript(handle);
	}

	public static int IMVS_StopExecute4GlobalScript(IntPtr handle)
	{
		return NativeMethods.IMVS_StopExecute4GlobalScript(handle);
	}

	public static int IMVS_GetModuleListInProcess(IntPtr handle, uint nProcessID, IntPtr pModuList)
	{
		return NativeMethods.IMVS_GetModuleListInProcess(handle, nProcessID, pModuList);
	}

	public static int IMVS_GetModuleListByType(IntPtr handle, uint nModuleType, IntPtr pstModuleInfoList)
	{
		return NativeMethods.IMVS_GetModuleListByType(handle, nModuleType, pstModuleInfoList);
	}

	public static int IMVS_GetTakeoverStatus(IntPtr handle, ref ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO takeoverInfo)
	{
		return NativeMethods.IMVS_GetTakeoverStatus(handle, ref takeoverInfo);
	}

	public static int IMVS_GetPlatformDetailedInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO platformInfo)
	{
		return NativeMethods.IMVS_GetPlatformDetailedInfo(handle, ref platformInfo);
	}

	public static int IMVS_GetAutoLoadSolution(IntPtr handle, ref ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO solInfo)
	{
		return NativeMethods.IMVS_GetAutoLoadSolution(handle, ref solInfo);
	}

	public static int IMVS_SetAutoLoadSolution(IntPtr handle, ref ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO solInfo)
	{
		return NativeMethods.IMVS_SetAutoLoadSolution(handle, ref solInfo);
	}

	public static int IMVS_ShieldModuleCbResult(IntPtr handle, uint shieldFlag = 0u)
	{
		return NativeMethods.IMVS_ShieldModuleCbResult(handle, shieldFlag);
	}

	public static int IMVS_ShieldProcess(IntPtr handle, uint nProcessID, uint nShieldFlag)
	{
		return NativeMethods.IMVS_ShieldProcess(handle, nProcessID, nShieldFlag);
	}

	public static int IMVS_GetProcedureShieldGlobalCtrl(IntPtr handle, uint nProcessID, ref uint nShieldFlag)
	{
		return NativeMethods.IMVS_GetProcedureShieldGlobalCtrl(handle, nProcessID, ref nShieldFlag);
	}

	public static int IMVS_CopyModuleParam(IntPtr handle, uint nSrcModuleId, uint nDstModuleId)
	{
		return NativeMethods.IMVS_CopyModuleParam(handle, nSrcModuleId, nDstModuleId);
	}

	public static int IMVS_SetServerReadyEvent(IntPtr handle)
	{
		return NativeMethods.IMVS_SetServerReadyEvent(handle);
	}

	public static int IMVS_MakeModulesPrepared(IntPtr handle, ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST stCameraInfoList)
	{
		ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST iMVS_CAMERA_PIC_INFO_LIST = new ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST
		{
			stCamPicInfoList = new ImvsSdkDefine.IMVS_CAMERA_PIC_INFO[256],
			nNum = stCameraInfoList.nNum,
			nIsAllModuRun = stCameraInfoList.nIsAllModuRun
		};
		int num = 0;
		if (stCameraInfoList.stCamPicInfoList != null && stCameraInfoList.nNum > 0)
		{
			for (num = 0; num < stCameraInfoList.nNum; num++)
			{
				iMVS_CAMERA_PIC_INFO_LIST.stCamPicInfoList[num] = stCameraInfoList.stCamPicInfoList[num];
			}
		}
		if (stCameraInfoList.nReserved != null)
		{
			for (num = 0; num < 4; num++)
			{
				iMVS_CAMERA_PIC_INFO_LIST.nReserved[num] = stCameraInfoList.nReserved[num];
			}
		}
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST)));
		Marshal.StructureToPtr((object)iMVS_CAMERA_PIC_INFO_LIST, intPtr, true);
		int result = NativeMethods.IMVS_MakeModulesPrepared(handle, intPtr);
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		return result;
	}

	public static int IMVS_SetProcedureRunPolicy(IntPtr handle, ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo)
	{
		return NativeMethods.IMVS_SetProcedureRunPolicy(handle, ref stProcRunPolicyInfo);
	}

	public static int IMVS_GetProcedureRunPolicy(IntPtr handle, ref ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo)
	{
		return NativeMethods.IMVS_GetProcedureRunPolicy(handle, ref stProcRunPolicyInfo);
	}

	public static int IMVS_GetSolutionPath(IntPtr handle, uint nPathSize, IntPtr strSolPath, ref uint nRealPathSize)
	{
		return NativeMethods.IMVS_GetSolutionPath(handle, nPathSize, strSolPath, ref nRealPathSize);
	}

	public static int IMVS_GetProcessorInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_PROCESSOR_INFO stProcessorInfo)
	{
		return NativeMethods.IMVS_GetProcessorInfo(handle, ref stProcessorInfo);
	}

	public static int IMVS_CopyModuleAlgParam(IntPtr handle, uint nSrcModuID, uint nDstModuID)
	{
		return NativeMethods.IMVS_CopyModuleAlgParam(handle, nSrcModuID, nDstModuID);
	}

	public static int IMVS_SetDefaultParamList(IntPtr handle, uint nModuleID)
	{
		return NativeMethods.IMVS_SetDefaultParamList(handle, nModuleID);
	}

	public static int IMVS_SetGroupIO(IntPtr handle, ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST stGroupIOInfoList)
	{
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST)));
		Marshal.StructureToPtr((object)stGroupIOInfoList, intPtr, true);
		int result = NativeMethods.IMVS_SetGroupIO(handle, intPtr);
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		return result;
	}

	public static int IMVS_SetProcedureIO(IntPtr handle, ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST stPrcIOInfoList)
	{
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST)));
		Marshal.StructureToPtr((object)stPrcIOInfoList, intPtr, true);
		int result = NativeMethods.IMVS_SetProcedureIO(handle, intPtr);
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		return result;
	}

	public static int IMVS_BindGlobalVarParam(IntPtr handle, ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo)
	{
		ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST iMVS_BIND_GLOBALVAR_PARAM_INFO_LIST = new ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST
		{
			astBindGlobalVarList = new ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO[128],
			nNum = stGlobalVarInfo.nNum
		};
		if (stGlobalVarInfo.astBindGlobalVarList != null)
		{
			for (int i = 0; i < stGlobalVarInfo.nNum; i++)
			{
				iMVS_BIND_GLOBALVAR_PARAM_INFO_LIST.astBindGlobalVarList[i] = stGlobalVarInfo.astBindGlobalVarList[i];
			}
		}
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST)));
		Marshal.StructureToPtr((object)iMVS_BIND_GLOBALVAR_PARAM_INFO_LIST, intPtr, true);
		int result = NativeMethods.IMVS_BindGlobalVarParam(handle, intPtr);
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		return result;
	}

	public static int IMVS_UnBindGlobalVarParam(IntPtr handle, ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo)
	{
		return NativeMethods.IMVS_UnBindGlobalVarParam(handle, ref stGlobalVarInfo);
	}

	public static int IMVS_GetBindGlobalVarParam(IntPtr handle, uint nModuleId, int nIndex, int nQueNum, ref ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo)
	{
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST)));
		Marshal.StructureToPtr((object)stGlobalVarInfo, intPtr, true);
		int result = NativeMethods.IMVS_GetBindGlobalVarParam(handle, nModuleId, nIndex, nQueNum, intPtr);
		stGlobalVarInfo = (ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST)Marshal.PtrToStructure(intPtr, typeof(ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST));
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		return result;
	}

	public static int IMVS_SetModuleParamBinding(IntPtr handle, ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST stModuleVarInfo)
	{
		ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST iMVS_BIND_MODULE_PARAM_INFO_LIST = new ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST
		{
			astBindModuVarList = new ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO[128],
			nNum = stModuleVarInfo.nNum
		};
		if (stModuleVarInfo.astBindModuVarList != null)
		{
			for (int i = 0; i < stModuleVarInfo.nNum; i++)
			{
				iMVS_BIND_MODULE_PARAM_INFO_LIST.astBindModuVarList[i] = stModuleVarInfo.astBindModuVarList[i];
			}
		}
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST)));
		Marshal.StructureToPtr((object)iMVS_BIND_MODULE_PARAM_INFO_LIST, intPtr, true);
		int result = NativeMethods.IMVS_SetModuleParamBinding(handle, intPtr);
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		return result;
	}

	public static int IMVS_DelModuleParamBinding(IntPtr handle, ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO_LIST stModuleVarInfo)
	{
		return NativeMethods.IMVS_DelModuleParamBinding(handle, ref stModuleVarInfo);
	}

	public static int IMVS_GetModuleParamBindingList(IntPtr handle, uint nModuleId, int nIndex, int nQueNum, ref ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST stModuleVarInfo)
	{
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST)));
		Marshal.StructureToPtr((object)stModuleVarInfo, intPtr, true);
		int result = NativeMethods.IMVS_GetModuleParamBindingList(handle, nModuleId, nIndex, nQueNum, intPtr);
		stModuleVarInfo = (ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST)Marshal.PtrToStructure(intPtr, typeof(ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST));
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		return result;
	}

	public static int IMVS_LightSaveSolution(IntPtr handle, uint nRecvWaitTime)
	{
		return NativeMethods.IMVS_LightSaveSolution(handle, nRecvWaitTime);
	}

	public static int IMVS_NotifyLoadSolutionEnd(IntPtr handle, uint nClientType, int nErrorCode)
	{
		return NativeMethods.IMVS_NotifyLoadSolutionEnd(handle, nClientType, nErrorCode);
	}

	public static int IMVS_ExportProcess(IntPtr handle, uint nProcessId, string strPath, string strPassword)
	{
		return NativeMethods.IMVS_ExportProcess(handle, nProcessId, strPath, strPassword);
	}

	public static int IMVS_SyncExportProcess(IntPtr handle, uint nProcessId, string strPath, string strPassword)
	{
		return NativeMethods.IMVS_SyncExportProcess(handle, nProcessId, strPath, strPassword);
	}

	public static int IMVS_ImportProcess(IntPtr handle, string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay)
	{
		return NativeMethods.IMVS_ImportProcess(handle, strPath, strPassword, nIsIgnoreGlobal, nIdAllocateWay);
	}

	public static int IMVS_SyncImportProcess(IntPtr handle, string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_PROCESS_INFO stProcessInfo)
	{
		return NativeMethods.IMVS_SyncImportProcess(handle, strPath, strPassword, nIsIgnoreGlobal, nIdAllocateWay, ref stProcessInfo);
	}

	public static int IMVS_SetProcRunParam(IntPtr handle, uint nProcessId, uint nStopAction)
	{
		return NativeMethods.IMVS_SetProcRunParam(handle, nProcessId, nStopAction);
	}

	public static int IMVS_GetProcRunParam(IntPtr handle, uint nProcessId, ref uint nStopAction)
	{
		return NativeMethods.IMVS_GetProcRunParam(handle, nProcessId, ref nStopAction);
	}

	public static int IMVS_GetObjectLimits(IntPtr handle, ref uint nMaxProcessNum, ref uint nMaxModuleNum)
	{
		return NativeMethods.IMVS_GetObjectLimits(handle, ref nMaxProcessNum, ref nMaxModuleNum);
	}

	public static int IMVS_SetMaxModuleNum(IntPtr handle, uint nMaxModuleNum)
	{
		return NativeMethods.IMVS_SetMaxModuleNum(handle, nMaxModuleNum);
	}

	public static int IMVS_GetCustomOutputSubscribeInfo(IntPtr handle, uint nProcessID, uint nIndexNum, IntPtr pstCustomSubInfoList)
	{
		return NativeMethods.IMVS_GetCustomOutputSubscribeInfo(handle, nProcessID, nIndexNum, pstCustomSubInfoList);
	}

	public static int IMVS_SetCustomOutputSubscribeInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_INFO pstCustomSubInfo)
	{
		return NativeMethods.IMVS_SetCustomOutputSubscribeInfo(handle, ref pstCustomSubInfo);
	}

	public static int IMVS_GetAllProcedureShieldState(IntPtr handle, ref uint nShieldFlag)
	{
		return NativeMethods.IMVS_GetAllProcedureShieldState(handle, ref nShieldFlag);
	}

	public static int IMVS_GetPrcVersion(IntPtr handle, string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo)
	{
		return NativeMethods.IMVS_GetPrcVersion(handle, strPath, strPassWord, ref pstVersionInfo);
	}

	public static int IMVS_GetGroVersion(IntPtr handle, string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo)
	{
		return NativeMethods.IMVS_GetGroVersion(handle, strPath, strPassWord, ref pstVersionInfo);
	}

	public static int IMVS_SetModuInputIOInfo(IntPtr handle, uint nObjectId, IntPtr pstModuInfo)
	{
		return NativeMethods.IMVS_SetModuInputIOInfo(handle, nObjectId, pstModuInfo);
	}

	public static int IMVS_SetModuOutputIOInfo(IntPtr handle, uint nObjectId, IntPtr pstModuInfo)
	{
		return NativeMethods.IMVS_SetModuOutputIOInfo(handle, nObjectId, pstModuInfo);
	}

	public static int IMVS_GetModuInputIOInfo(IntPtr handle, uint nModuId, ref IntPtr pstModuIOInfo)
	{
		return NativeMethods.IMVS_GetModuInputIOInfo(handle, nModuId, ref pstModuIOInfo);
	}

	public static int IMVS_GetModuOutputIOInfo(IntPtr handle, uint nModuId, uint nDataType, ref IntPtr pstModuIOInfo)
	{
		return NativeMethods.IMVS_GetModuOutputIOInfo(handle, nModuId, nDataType, ref pstModuIOInfo);
	}

	public static int IMVS_SetUIParamValue(IntPtr handle, uint nObjectID, string strParamName, IntPtr pData, uint nDataLen, uint nRecvWaitTime)
	{
		return NativeMethods.IMVS_SetUIParamValue(handle, nObjectID, strParamName, pData, nDataLen, nRecvWaitTime);
	}

	public static int IMVS_GetUIParamValueByKey(IntPtr handle, uint nObjectID, string strParamName, ref IntPtr pData, ref uint nDataLen, uint nRecvWaitTime)
	{
		return NativeMethods.IMVS_GetUIParamValueByKey(handle, nObjectID, strParamName, ref pData, ref nDataLen, nRecvWaitTime);
	}

	public static int IMVS_FuzzyQueryUIParamValue(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST astModuleId, string strParamName, bool bIsFuzzyQuery, ref IntPtr pUiParamInfoList)
	{
		return NativeMethods.IMVS_FuzzyQueryUIParamValue(handle, ref astModuleId, strParamName, bIsFuzzyQuery, ref pUiParamInfoList);
	}

	public static int IMVS_DeleteAllUIParamValue(IntPtr handle, uint nObjectID)
	{
		return NativeMethods.IMVS_DeleteAllUIParamValue(handle, nObjectID);
	}

	public static int IMVS_GetUIParamValueByObject(IntPtr handle, uint nObjectID, ref IntPtr pUIObjParamInfoList)
	{
		return NativeMethods.IMVS_GetUIParamValueByObject(handle, nObjectID, ref pUIObjParamInfoList);
	}

	public static int IMVS_GetFirstLayerModuleTree(IntPtr handle, uint nObjectID, uint nObjectType, IntPtr pNodeTreeInfoList)
	{
		return NativeMethods.IMVS_GetFirstLayerModuleTree(handle, nObjectID, nObjectType, pNodeTreeInfoList);
	}

	public static int IMVS_GetFirstLayerModuleConnect(IntPtr handle, uint nProcessID, uint nObjectType, ref IntPtr pModuConnectInfoList)
	{
		return NativeMethods.IMVS_GetFirstLayerModuleConnect(handle, nProcessID, nObjectType, ref pModuConnectInfoList);
	}

	public static int IMVS_GetFirstLayerModuleSubscribe(IntPtr handle, uint nProcessID, uint nObjectType, ref IntPtr pModuSubInfoList)
	{
		return NativeMethods.IMVS_GetFirstLayerModuleSubscribe(handle, nProcessID, nObjectType, ref pModuSubInfoList);
	}

	public static int IMVS_ReleaseUIParamData(IntPtr handle)
	{
		return NativeMethods.IMVS_ReleaseUIParamData(handle);
	}

	public static int IMVS_SetReportModuleResult(IntPtr handle, IntPtr pReportModuInfoList)
	{
		return NativeMethods.IMVS_SetReportModuleResult(handle, pReportModuInfoList);
	}

	public static int IMVS_SetReportModuleResult_V2(IntPtr handle, ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE nMode, uint nModuId = 0u, bool bIsEnable = false)
	{
		return NativeMethods.IMVS_SetReportModuleResult_V2(handle, nMode, nModuId, bIsEnable);
	}

	public static int IMVS_SetAllReportModuleResult(IntPtr handle)
	{
		return NativeMethods.IMVS_SetAllReportModuleResult(handle);
	}

	public static int IMVS_SetNoneReportModuleResult(IntPtr handle)
	{
		return NativeMethods.IMVS_SetNoneReportModuleResult(handle);
	}

	public static int IMVS_KeepModuleLastResult(IntPtr handle, uint nModuleID, bool bIsUnchanged)
	{
		return NativeMethods.IMVS_KeepModuleLastResult(handle, nModuleID, bIsUnchanged);
	}

	public static int IMVS_QueryModuleRunningState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pQueryModuStaInfoList)
	{
		return NativeMethods.IMVS_QueryModuleRunningState(handle, ref pastModuleId, ref pQueryModuStaInfoList);
	}

	public static int IMVS_QueryModuleHistoryResult(IntPtr handle, uint nModuleID, int nIndex, uint nRequestNum, ref IntPtr pQueryModuResInfoList, bool bResBuffFirst)
	{
		return NativeMethods.IMVS_QueryModuleHistoryResult(handle, nModuleID, nIndex, nRequestNum, ref pQueryModuResInfoList, bResBuffFirst);
	}

	public static int IMVS_GetModuleExportData(IntPtr handle, uint nModuleID, string strModuDisplayName, uint nWaitTime, ref IntPtr pstModuExportData)
	{
		return NativeMethods.IMVS_GetModuleExportData(handle, nModuleID, strModuDisplayName, nWaitTime, ref pstModuExportData);
	}

	public static int IMVS_ImportModuleData(IntPtr handle, ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INPUT pstImportData)
	{
		return NativeMethods.IMVS_ImportModuleData(handle, ref pstImportData);
	}

	public static int IMVS_ImportModuleDataEx(IntPtr handle, ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO pstModuImportData, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo)
	{
		return NativeMethods.IMVS_ImportModuleDataEx(handle, ref pstModuImportData, ref pstModuleInfo);
	}

	public static int IMVS_StartGlobalScript(IntPtr handle, uint nTransDataSize, IntPtr strTransData)
	{
		return NativeMethods.IMVS_StartGlobalScript(handle, nTransDataSize, strTransData);
	}

	public static int IMVS_AddGroupSonModule(IntPtr handle, ImvsSdkDefine.IMVS_GROUP_MODULE_INFO pstGroupModuInfo)
	{
		return NativeMethods.IMVS_AddGroupSonModule(handle, ref pstGroupModuInfo);
	}

	public static int IMVS_RemoveGroupSonModule(IntPtr handle, ImvsSdkDefine.IMVS_GROUP_MODULE_INFO pstGroupModuInfo)
	{
		return NativeMethods.IMVS_RemoveGroupSonModule(handle, ref pstGroupModuInfo);
	}

	public static int IMVS_DeleteGroupModule(IntPtr handle, uint nGroupModuleID)
	{
		return NativeMethods.IMVS_DeleteGroupModule(handle, nGroupModuleID);
	}

	public static int IMVS_ExportGroupModule(IntPtr handle, uint nGroupId, uint nGroupLevel, string strPath, string strPassword)
	{
		return NativeMethods.IMVS_ExportGroupModule(handle, nGroupId, nGroupLevel, strPath, strPassword);
	}

	public static int IMVS_SyncExportGroupModule(IntPtr handle, uint nGroupId, uint nGroupLevel, string strPath, string strPassword)
	{
		return NativeMethods.IMVS_SyncExportGroupModule(handle, nGroupId, nGroupLevel, strPath, strPassword);
	}

	public static int IMVS_ImportGroupModule(IntPtr handle, uint nProcessID, uint nGroupID, string strPath, string strPassword, uint nIdAllocateWay)
	{
		return NativeMethods.IMVS_ImportGroupModule(handle, nProcessID, nGroupID, strPath, strPassword, nIdAllocateWay);
	}

	public static int IMVS_VersionUpgradeFlag(IntPtr handle, bool bToolFlag)
	{
		return NativeMethods.IMVS_VersionUpgradeFlag(handle, bToolFlag);
	}

	public static int IMVS_ImportIndependentGroup(IntPtr handle, uint nProcessID, string strPath, string strPassword, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo)
	{
		return NativeMethods.IMVS_ImportIndependentGroup(handle, nProcessID, strPath, strPassword, nIdAllocateWay, ref pstModuleInfo);
	}

	public static int IMVS_SyncImportGroupModule(IntPtr handle, uint nProcessID, uint nGroupID, string strPath, string strPassword, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo)
	{
		return NativeMethods.IMVS_SyncImportGroupModule(handle, nProcessID, nGroupID, strPath, strPassword, nIdAllocateWay, ref pstModuleInfo);
	}

	public static int IMVS_GetBinaryLength(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue, uint nRecvWaitTime)
	{
		return NativeMethods.IMVS_GetBinaryLength(handle, nModuleID, ref strValue, nRecvWaitTime);
	}

	public static int IMVS_GetBinaryData(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue, uint nRecvWaitTime)
	{
		return NativeMethods.IMVS_GetBinaryData(handle, nModuleID, ref strValue, nRecvWaitTime);
	}

	public static int IMVS_SetBinaryData(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO strValue, uint nRecvWaitTime)
	{
		return NativeMethods.IMVS_SetBinaryData(handle, nModuleID, ref strValue, nRecvWaitTime);
	}

	public static int IMVS_SetInputInt(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo)
	{
		return NativeMethods.IMVS_SetInputInt(handle, nModuleID, ref pstIntListInfo);
	}

	public static int IMVS_SetInputFloat(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo)
	{
		return NativeMethods.IMVS_SetInputFloat(handle, nModuleID, ref pstFloatListInfo);
	}

	public static int IMVS_SetInputString(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO pstStringListInfo)
	{
		return NativeMethods.IMVS_SetInputString(handle, nModuleID, ref pstStringListInfo);
	}

	public static int IMVS_SetInputImage(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo)
	{
		return NativeMethods.IMVS_SetInputImage(handle, nModuleID, ref pstImageInfo);
	}

	public static int IMVS_SetInputPointset(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstPointsetInfo)
	{
		return NativeMethods.IMVS_SetInputPointset(handle, nModuleID, ref pstPointsetInfo);
	}

	public static int IMVS_SetInputBytes(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstBytesInfo)
	{
		return NativeMethods.IMVS_SetInputBytes(handle, nModuleID, ref pstBytesInfo);
	}

	public static int IMVS_DeleteUIParamValue(IntPtr handle, uint nObjectID, string strParamName, uint nBlurDelete)
	{
		return NativeMethods.IMVS_DeleteUIParamValue(handle, nObjectID, strParamName, nBlurDelete);
	}

	public static int IMVS_ExportMultiModuleData(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, uint nWaitTime, ref IntPtr pstModuExportData)
	{
		return NativeMethods.IMVS_ExportMultiModuleData(handle, ref pastModuleId, nWaitTime, ref pstModuExportData);
	}

	public static int IMVS_ImportMultiModuleData(IntPtr handle, IntPtr pastModuleImportData, IntPtr pstModuleInfoList, IntPtr pstImportNodeList)
	{
		return NativeMethods.IMVS_ImportMultiModuleData(handle, pastModuleImportData, pstModuleInfoList, pstImportNodeList);
	}

	public static int IMVS_GetMultiModuleConnect(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pstModuConnectInfoList)
	{
		return NativeMethods.IMVS_GetMultiModuleConnect(handle, ref pastModuleId, ref pstModuConnectInfoList);
	}

	public static int IMVS_GetMultiModuleSubscribe(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pstModuSubInfoList)
	{
		return NativeMethods.IMVS_GetMultiModuleSubscribe(handle, ref pastModuleId, ref pstModuSubInfoList);
	}

	public static int IMVS_GetAllGlobalModule(IntPtr handle, IntPtr pstModuleInfoList)
	{
		return NativeMethods.IMVS_GetAllGlobalModule(handle, pstModuleInfoList);
	}

	public static int IMVS_GetParamList(IntPtr handle, uint nModuleID, IntPtr pstModuleParamList)
	{
		return NativeMethods.IMVS_GetParamList(handle, nModuleID, pstModuleParamList);
	}

	public static int IMVS_SetParamList(IntPtr handle, uint nModuleID, IntPtr pstModuleParamList)
	{
		return NativeMethods.IMVS_SetParamList(handle, nModuleID, pstModuleParamList);
	}

	public static int IMVS_GetSolModifyInfo(IntPtr handle, ref uint nSolModify)
	{
		return NativeMethods.IMVS_GetSolModifyInfo(handle, ref nSolModify);
	}

	public static int IMVS_SetSolModifyFlag(IntPtr handle, uint nModifyFlag)
	{
		return NativeMethods.IMVS_SetSolModifyFlag(handle, nModifyFlag);
	}

	public static int IMVS_QueryIOBeSubscribed(IntPtr handle, uint nModuleId, string strIOName, ref IntPtr pstIOSubInfoList)
	{
		return NativeMethods.IMVS_QueryIOBeSubscribed(handle, nModuleId, strIOName, ref pstIOSubInfoList);
	}

	public static int IMVS_ClearModuleHistoryResult(IntPtr handle, uint nModuleId)
	{
		return NativeMethods.IMVS_ClearModuleHistoryResult(handle, nModuleId);
	}

	public static int IMVS_GetMultiModuEnableState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref ImvsSdkDefine.IMVS_MODULE_STATE_LIST pstModuStateInfo)
	{
		return NativeMethods.IMVS_GetMultiModuEnableState(handle, ref pastModuleId, ref pstModuStateInfo);
	}

	public static int IMVS_GetAutoSaveSolState(IntPtr handle, ref uint pnStatus)
	{
		return NativeMethods.IMVS_GetAutoSaveSolState(handle, ref pnStatus);
	}

	public static int IMVS_SetAutoSaveSolState(IntPtr handle, uint nStatus)
	{
		return NativeMethods.IMVS_SetAutoSaveSolState(handle, nStatus);
	}

	public static int IMVS_LightSaveSolutionEx(IntPtr handle)
	{
		return NativeMethods.IMVS_LightSaveSolutionEx(handle);
	}

	public static int IMVS_GetThirdSoftwareInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_THIRD_SOFTWARE_INFO_LIST stThirdSoftwareInfo)
	{
		return NativeMethods.IMVS_GetThirdSoftwareInfo(handle, ref stThirdSoftwareInfo);
	}

	public static int IMVS_SetProcedureWaitTime(IntPtr handle, uint nProcessID, uint nWaitTime)
	{
		return NativeMethods.IMVS_SetProcedureWaitTime(handle, nProcessID, nWaitTime);
	}

	public static int IMVS_GetProcedureWaitTime(IntPtr handle, uint nProcessID, ref uint nWaitTime)
	{
		return NativeMethods.IMVS_GetProcedureWaitTime(handle, nProcessID, ref nWaitTime);
	}

	public static int IMVS_PF_GetDongleAuthority(IntPtr handle)
	{
		return NativeMethods.IMVS_PF_GetDongleAuthority(handle);
	}

	public static string IMVS_PF_GetErrorMsg_CS(int nErrorCode)
	{
		new IntPtr(0);
		return Marshal.PtrToStringAnsi(NativeMethods.IMVS_PF_GetErrorMsg((uint)nErrorCode));
	}

	public static int IMVS_PF_CreateHandle(ref IntPtr handle, string strServerPath = "")
	{
		return NativeMethods.IMVS_PF_CreateHandle(ref handle, strServerPath);
	}

	public static int IMVS_PF_ExecuteOnceEX_V30(IntPtr handle, uint nProcessID, string strCommand, ref uint pnExecuteCount)
	{
		return NativeMethods.IMVS_PF_ExecuteOnceEX_V30(handle, nProcessID, strCommand, ref pnExecuteCount);
	}

	public static int IMVS_PF_CtrlCallBackModuResult(IntPtr handle, uint nModuleID, uint nCallbackStatus)
	{
		return NativeMethods.IMVS_PF_CtrlCallBackModuResult(handle, nModuleID, nCallbackStatus);
	}

	public static int IMVS_PF_ImportProcess(IntPtr handle, string strImportPath, string strPassword, bool bOverrideGlobal, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_SYNC_IMPORT_PROCESS_INFO pstProcessInfo)
	{
		return NativeMethods.IMVS_PF_ImportProcess(handle, strImportPath, strPassword, bOverrideGlobal, nIdAllocateWay, ref pstProcessInfo);
	}

	public static int IMVS_PF_SetImageBufferNodeNum(IntPtr handle, uint nModuleId, uint nBufferNodeNum)
	{
		return NativeMethods.IMVS_PF_SetImageBufferNodeNum(handle, nModuleId, nBufferNodeNum);
	}

	public static int IMVS_PF_SetImageData(IntPtr handle, ImvsSdkDefine.IMVS_PF_INPUT_IMAGE_INFO stInputImageInfo)
	{
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_PF_INPUT_IMAGE_INFO)));
		Marshal.StructureToPtr((object)stInputImageInfo, intPtr, true);
		int result = NativeMethods.IMVS_PF_SetImageData(handle, intPtr);
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		return result;
	}

	public static int IMVS_PF_SetModuleResultBuffer(IntPtr handle, bool bBufferEnable, uint nBufferNum)
	{
		return NativeMethods.IMVS_PF_SetModuleResultBuffer(handle, bBufferEnable, nBufferNum);
	}

	public static int IMVS_PF_GetModuleResultBuffer(IntPtr handle, ref bool bBufferEnable, ref uint nBufferNum)
	{
		return NativeMethods.IMVS_PF_GetModuleResultBuffer(handle, ref bBufferEnable, ref nBufferNum);
	}

	public static int IMVS_SetProcedureReentrant(IntPtr handle, bool bReentrantEnable, uint nReentrantNum)
	{
		return NativeMethods.IMVS_SetProcedureReentrant(handle, bReentrantEnable, nReentrantNum);
	}

	public static int IMVS_GetProcedureReentrant(IntPtr handle, ref bool bReentrantEnable, ref uint nReentrantNum)
	{
		return NativeMethods.IMVS_GetProcedureReentrant(handle, ref bReentrantEnable, ref nReentrantNum);
	}

	public static bool FtpInit(IntPtr handle, string strHost, int uPort, string strLogin, string strPassword)
	{
		return NativeMethods.IMVS_FtpInit(handle, strHost, (uint)uPort, strLogin, strPassword);
	}

	public static bool FtpDownloadFile(IntPtr handle, string strOutputfile, string strPath, bool bCover = false)
	{
		return NativeMethods.IMVS_FtpDownloadFile(handle, strOutputfile, strPath, bCover);
	}

	public static bool FtpDownloadDir(IntPtr handle, string strOutputfile, string strPath, bool bCover = false)
	{
		return NativeMethods.IMVS_FtpDownloadDir(handle, strOutputfile, strPath, bCover);
	}

	public static bool FtpUploadFile(IntPtr handle, string strLocalFile, string strRemoteFile, bool bCreatDir = true, bool bCover = false)
	{
		return NativeMethods.IMVS_FtpUploadFile(handle, strLocalFile, strRemoteFile, bCreatDir, bCover);
	}

	public static bool FtpUploadDir(IntPtr handle, string strLocalDir, string strRemoteDir, bool bCover = false)
	{
		return NativeMethods.IMVS_FtpUploadDir(handle, strLocalDir, strRemoteDir, bCover);
	}

	public static bool FtpCheckFileName(IntPtr handle, string strRemoteFile)
	{
		return NativeMethods.IMVS_FtpCheckFileName(handle, strRemoteFile);
	}

	public static bool FtpCreatDir(IntPtr handle, string strRemoteDir)
	{
		return NativeMethods.IMVS_FtpCreateDir(handle, strRemoteDir);
	}

	public static bool FtpRemoveFile(IntPtr handle, string strRemoteFile)
	{
		return NativeMethods.IMVS_FtpRemoveFile(handle, strRemoteFile);
	}

	public static bool FtpRemoveDir(IntPtr handle, string strRemoteDir)
	{
		return NativeMethods.IMVS_FtpRemoveDir(handle, strRemoteDir);
	}

	public static bool FtpRename(IntPtr handle, string strOldName, string strNewName)
	{
		return NativeMethods.IMVS_FtpRename(handle, strOldName, strNewName);
	}

	public static bool FtpRemoteList(IntPtr handle, string strRemoteDir, ref int nDataLength, ref byte[] dataByte, bool bOnlyName = false)
	{
		IntPtr intPtr = IntPtr.Zero;
		bool flag = false;
		try
		{
			if (nDataLength == 0)
			{
				return NativeMethods.IMVS_FtpRemoteList(handle, strRemoteDir, ref nDataLength, intPtr, bOnlyName);
			}
			intPtr = Marshal.AllocHGlobal(nDataLength);
			flag = NativeMethods.IMVS_FtpRemoteList(handle, strRemoteDir, ref nDataLength, intPtr, bOnlyName);
			if (flag)
			{
				Marshal.Copy(intPtr, dataByte, 0, nDataLength);
			}
		}
		catch (Exception)
		{
			flag = false;
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(intPtr);
				intPtr = IntPtr.Zero;
			}
		}
		return flag;
	}

	public static bool FtpDeInit(IntPtr handle)
	{
		return NativeMethods.IMVS_FtpDeInit(handle);
	}

	public static int SetFilePathFromWindows(IntPtr handle, byte[] dataByte, string strParamName, uint nModuleID, IntPtr dataPtr, ref int nDataLen)
	{
		int result = -1;
		IntPtr intPtr = Marshal.AllocHGlobal(dataByte.Length);
		Marshal.Copy(dataByte, 0, intPtr, dataByte.Length);
		IntPtr intPtr2 = new IntPtr(0);
		try
		{
			if (nDataLen == 0)
			{
				ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO iMVS_SET_BINARY_DATA_INFO = new ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO
				{
					pBinaryData = intPtr,
					nBinaryLenth = (uint)dataByte.Length,
					strName = StringUtil.UTF8GetFixLenBytes(strParamName, 256)
				};
				intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO)));
				if (IntPtr.Zero != intPtr2)
				{
					Marshal.StructureToPtr((object)iMVS_SET_BINARY_DATA_INFO, intPtr2, true);
				}
				result = NativeMethods.IMVS_SetFilePathFromWindows(handle, intPtr2, strParamName, nModuleID, dataPtr, ref nDataLen);
			}
			else
			{
				result = NativeMethods.IMVS_SetFilePathFromWindows(handle, intPtr, strParamName, nModuleID, dataPtr, ref nDataLen);
			}
		}
		catch (Exception)
		{
			return -1;
		}
		finally
		{
			if (IntPtr.Zero != intPtr)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			if (IntPtr.Zero != intPtr2)
			{
				Marshal.FreeHGlobal(intPtr2);
				intPtr2 = IntPtr.Zero;
			}
		}
		return result;
	}

	public static int GenerateFileToWindows(IntPtr handle, string strLocalPath, string strParamName, uint nModuleID, IntPtr pTempPath, bool bDeleteTempFile = true)
	{
		return NativeMethods.IMVS_GenerateFileToWindows(handle, strLocalPath, strParamName, nModuleID, pTempPath, bDeleteTempFile);
	}
}
