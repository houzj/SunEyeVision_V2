using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

internal static class NativeMethods
{
	private const string platformSDK_lib = ".\\iMVS-6000PlatformSDK.dll";

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetBuildVersion(ref uint nYear, ref uint nMonth, ref uint nDay);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_CreateHandle(ref IntPtr handle, ref ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO pstPlatformBasicInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_DestroyHandle(IntPtr handle, uint nTakeoverType = 0u);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CharSet = CharSet.Ansi)]
	public static extern int IMVS_RegisterOutputPlatformInfoCallBack(IntPtr handle, delegateOutputCallBack pOutputCallBack, IntPtr user);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CharSet = CharSet.Ansi)]
	public static extern int IMVS_RegisterOutputPlatformInfoCallBack_V32(IntPtr handle, delegateOutputCallBack pOutputCallBack, IntPtr user);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ClearCustomOutputInfo(IntPtr handle, uint nProcessID);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetPlatformDetailedInfo(IntPtr handle, IntPtr pstPlatformDetailedInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SubscribeResultEx(IntPtr handle, IntPtr pstSubscribeInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_UnSubscribeResultEx(IntPtr handle, IntPtr pstSubscribeInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_StopExecute_V30(IntPtr handle, uint nProcessID, uint nWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_StopExecute(IntPtr handle, uint nWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ConnectOneModule(IntPtr handle, uint nPreModuleId, uint nNextModuleId);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_DisConnectOneModule(IntPtr handle, uint nPreModuleId, uint nNextModuleId);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_CloseOneModule(IntPtr handle, uint nModuleId);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_EnableModule(IntPtr handle, uint nModuleID, uint nEnableFlag = 0u);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetModuleState(IntPtr handle, uint nModuleID, ref uint nModuleState);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ExecuteOnce(IntPtr handle, IntPtr p);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ContinousRunStart(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetModuleListByType(IntPtr handle, uint nModuleType, IntPtr pstModuleInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetAllModuleList(IntPtr handle, IntPtr pstModuleInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetModuleListInProcess(IntPtr handle, uint nProcessID, IntPtr pstModuleInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ExecuteOnce_V30(IntPtr handle, uint nProcessID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strCommand, bool bIsP2P = false);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ContinousRunStart_V30(IntPtr handle, uint nProcessID);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_CloseSolution(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetContinousRunInterval(IntPtr handle, uint millSecond);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetContinousRunInterval_V30(IntPtr handle, uint processID, uint millSecond);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetProcContinousRunInterval(IntPtr handle, uint processID, ref uint millSecond);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SelfExecuteOneModule(IntPtr handle, uint nModuleId);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SyncSelfExecuteOneModule(IntPtr handle, uint nModuleId);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern string IMVS_GetLastError();

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_AddOneModule(IntPtr handle, ref ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO pstSyncAddModuInput, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetAllProcessList(IntPtr handle, IntPtr pstProcessInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetModuDisplayName(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strDisplayName);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_CtrlCallBackModuResult(IntPtr handle, uint nModuleID, uint nCallbackStatus);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SaveSolution(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord, IntPtr pData, uint nDataLen);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_CheckSolution([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, ref uint pnHasPwd, ref uint pnValidFormat);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_LoadSolution(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_CheckPassword([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord, ref int pnIsCorrect);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetSolutionVersion(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_SOLUTION_VERSION_INFO pstSolutionVersionInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetCustomOutputSubscribeInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_INFO pstCustomSubInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetCustomOutputSubscribeInfo(IntPtr handle, uint nProcessID, uint nIndexNum, IntPtr pstCustomSubInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_OpenGlobalScriptInteface(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ExecuteOnce4GlobalScript(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ContinousRunStart4GlobalScript(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_StopExecute4GlobalScript(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetParamValue4GlobalScript(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strTransData);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetParamValue4GlobalScript(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strReqData, uint nTransDataSize, IntPtr strTransData);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_StartGlobalScript(IntPtr handle, uint nTransDataSize, IntPtr strTransData);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetParamValue(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strName, uint nStrValueSize, IntPtr strValue);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SetParamValue(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strName, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strValue);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SetParamValueForImageSource(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strName, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_GetBinaryLength(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue, uint nRecvWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_GetBinaryData(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue, uint nRecvWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SetBinaryData(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO strValue, uint nRecvWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_AddOneProcess(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strDisplayName, ref ImvsSdkDefine.IMVS_PROCESS_INFO pstPrcInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SetProcName(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strName);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_DeleteOneProcess(IntPtr handle, uint nProcessID);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_AddOneModuleWithProcId(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strModuleName, uint nProcessID);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetTakeoverStatus(IntPtr handle, ref ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO stTakeoverInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetPlatformDetailedInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO stPlatformInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetAutoLoadSolution(IntPtr handle, ref ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO stSolInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetAutoLoadSolution(IntPtr handle, ref ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO stSolInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ShieldModuleCbResult(IntPtr handle, uint nShiledFlag = 0u);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ShieldProcess(IntPtr handle, uint nProcessID, uint nShiledFlag);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetProcedureShieldGlobalCtrl(IntPtr handle, uint nProcessID, ref uint nShiledFlag);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_CopyModuleParam(IntPtr handle, uint nSrcModuleId, uint nDstModuleId);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetServerReadyEvent(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_MakeModulesPrepared(IntPtr handle, IntPtr pstCamPicInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SetProcedureRunPolicy(IntPtr handle, ref ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_GetProcedureRunPolicy(IntPtr handle, ref ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetSolutionPath(IntPtr handle, uint nPathSize, IntPtr strSolPath, ref uint nRealPathSize);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_GetProcessorInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_PROCESSOR_INFO pstProcessorInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_CopyModuleAlgParam(IntPtr handle, uint nSrcModuID, uint nDstModuID);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SetDefaultParamList(IntPtr handle, uint nModuleID);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_AddGroupSonModule(IntPtr handle, ref ImvsSdkDefine.IMVS_GROUP_MODULE_INFO pstGroupModuInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_RemoveGroupSonModule(IntPtr handle, ref ImvsSdkDefine.IMVS_GROUP_MODULE_INFO pstGroupModuInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_DeleteGroupModule(IntPtr handle, uint nGroupModuleID);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_ExportGroupModule(IntPtr handle, uint nGroupId, uint nGroupLevel, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SyncExportGroupModule(IntPtr handle, uint nGroupId, uint nGroupLevel, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_ImportGroupModule(IntPtr handle, uint nProcessID, uint nGroupID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword, uint nIdAllocateWay);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_VersionUpgradeFlag(IntPtr handle, bool bToolFlag);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_ImportIndependentGroup(IntPtr handle, uint nProcessID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SyncImportGroupModule(IntPtr handle, uint nProcessID, uint nGroupID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SetGroupIO(IntPtr handle, IntPtr pstGroupIOInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_BindGlobalVarParam(IntPtr handle, IntPtr pGlobalVarInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_UnBindGlobalVarParam(IntPtr handle, ref ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST pstGlobalVarInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_GetBindGlobalVarParam(IntPtr handle, uint nModuleId, int nIndex, int nQueNum, IntPtr pGlobalVarInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_LightSaveSolution(IntPtr handle, uint nRecvWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_NotifyLoadSolutionEnd(IntPtr handle, uint nClientType, int nErrorCode);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_ExportProcess(IntPtr handle, uint nProcessId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SyncExportProcess(IntPtr handle, uint nProcessId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_ImportProcess(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SyncImportProcess(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_PROCESS_INFO pstProcessInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetProcRunParam(IntPtr handle, uint nProcessID, uint nStopNGAction);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetProcRunParam(IntPtr handle, uint nProcessID, ref uint pnStopNGAction);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetObjectLimits(IntPtr handle, ref uint pnMaxProcessNum, ref uint pnMaxModuleNum);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetMaxModuleNum(IntPtr handle, uint pnMaxModuleNum);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetUIParamValue(IntPtr handle, uint nObjectID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strParamName, IntPtr pData, uint nDataLen, uint nRecvWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetUIParamValueByKey(IntPtr handle, uint nObjectID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strParamName, ref IntPtr pData, ref uint nDataLen, uint nRecvWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetUIParamValueByObject(IntPtr handle, uint nObjectID, ref IntPtr pUIObjParamInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetFirstLayerModuleTree(IntPtr handle, uint nObjectID, uint nObjectType, IntPtr pNodeTreeInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetFirstLayerModuleConnect(IntPtr handle, uint nProcessID, uint nObjectType, ref IntPtr pModuConnectInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetFirstLayerModuleSubscribe(IntPtr handle, uint nProcessID, uint nObjectType, ref IntPtr pModuSubInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ReleaseUIParamData(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetReportModuleResult(IntPtr handle, IntPtr pReportModuInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetReportModuleResult_V2(IntPtr handle, ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE nMode, uint nModuId = 0u, bool bIsEnable = false);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetAllReportModuleResult(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetNoneReportModuleResult(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_KeepModuleLastResult(IntPtr handle, uint nModuleID, bool bIsUnchanged);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_QueryModuleRunningState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pQueryModuStaInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_QueryModuleHistoryResult(IntPtr handle, uint nModuleID, int nIndex, uint nRequestNum, ref IntPtr pQueryModuResInfoList, bool bResBuffFirst = true);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetModuleExportData(IntPtr handle, uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strModuDisplayName, uint nWaitTime, ref IntPtr pstModuExportData);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ImportModuleData(IntPtr handle, ref ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INPUT pstImportData);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ImportModuleDataEx(IntPtr handle, ref ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO pstModuImportData, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetInputInt(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetInputFloat(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetInputString(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO pstStringListInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetInputImage(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetInputPointset(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstPointsetInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetInputBytes(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstBytesInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_DeleteUIParamValue(IntPtr handle, uint nObjectID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strParamName, uint nBlurDelete);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ExportMultiModuleData(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, uint nWaitTime, ref IntPtr pstModuExportData);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ImportMultiModuleData(IntPtr handle, IntPtr pastModuleImportData, IntPtr pstModuleInfoList, IntPtr pstImportNodeList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetMultiModuleConnect(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pstModuConnectInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetMultiModuleSubscribe(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pstModuSubInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetAllGlobalModule(IntPtr handle, IntPtr pstModuleInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetParamList(IntPtr handle, uint nModuleID, IntPtr pstModuleParamList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetParamList(IntPtr handle, uint nModuleID, IntPtr pstModuleParamList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetSolModifyInfo(IntPtr handle, ref uint nSolModify);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_FuzzyQueryUIParamValue(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strParamName, bool bIsFuzzyQuery, ref IntPtr pUiParamInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_DeleteAllUIParamValue(IntPtr handle, uint nObjectID);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetSolModifyFlag(IntPtr handle, uint nModifyFlag);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_QueryIOBeSubscribed(IntPtr handle, uint nModuleId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strIOName, ref IntPtr pstIOSubInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ClearModuleHistoryResult(IntPtr handle, uint nModuleId);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetAllProcedureShieldState(IntPtr handle, ref uint nShiledFlag);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetMultiModuEnableState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref ImvsSdkDefine.IMVS_MODULE_STATE_LIST pstModuStateInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SetProcedureIO(IntPtr handle, IntPtr pstPrcIOInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetAutoSaveSolState(IntPtr handle, ref uint pnStatus);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetAutoSaveSolState(IntPtr handle, uint nStatus);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_LightSaveSolutionEx(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetThirdSoftwareInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_THIRD_SOFTWARE_INFO_LIST pstThirdSoftwareInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetProcedureWaitTime(IntPtr handle, uint nProcessID, uint nWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetProcedureWaitTime(IntPtr handle, uint nProcessID, ref uint nWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetPrcVersion(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetGroVersion(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_GetModuInputIOInfo(IntPtr handle, uint nModuId, ref IntPtr pstModuIOInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_GetModuOutputIOInfo(IntPtr handle, uint nModuId, uint nDataType, ref IntPtr pstModuIOInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SetModuInputIOInfo(IntPtr handle, uint nObjectId, IntPtr pstModuInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SetModuOutputIOInfo(IntPtr handle, uint nObjectId, IntPtr pstModuInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_SetModuleParamBinding(IntPtr handle, IntPtr pstModuParamInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_DelModuleParamBinding(IntPtr handle, ref ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO_LIST pstModuParamInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_GetModuleParamBindingList(IntPtr handle, uint nModuleId, int nIndex, int nQueNum, IntPtr pGlobalVarInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern IntPtr IMVS_PF_GetErrorMsg(uint nErrorCode);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_PF_CreateHandle(ref IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strServerPath);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_PF_ExecuteOnceEX_V30(IntPtr handle, uint nProcessID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strCommand, ref uint pnExecuteCount);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_PF_CtrlCallBackModuResult(IntPtr handle, uint nModuleID, uint nCallbackStatus);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int IMVS_PF_ImportProcess(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strImportPath, string strPassword, bool bOverrideGlobal, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_SYNC_IMPORT_PROCESS_INFO pstProcessInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_PF_SetImageData(IntPtr handle, IntPtr pInputImageInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_PF_SetImageBufferNodeNum(IntPtr handle, uint nModuleId, uint nBufferNodeNum);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_PF_DestroyHandle(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_PF_SetModuleResultBuffer(IntPtr handle, bool bBufferEnable, uint nBufferNum);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_PF_GetModuleResultBuffer(IntPtr handle, ref bool bBufferEnable, ref uint nBufferNum);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetProcedureReentrant(IntPtr handle, bool bReentrantEnable, uint nReentrantNum);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetProcedureReentrant(IntPtr handle, ref bool bReentrantEnable, ref uint nReentrantNum);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_PF_GetDongleAuthority(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern bool IMVS_FtpInit(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strHost, uint uPort, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strLogin, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strPassword);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern bool IMVS_FtpDownloadFile(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strLocalFile, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strRemoteFile, bool bCover = false);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern bool IMVS_FtpDownloadDir(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strLocalDir, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strRemoteDir, bool bCover = false);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern bool IMVS_FtpUploadFile(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strLocalFile, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strRemoteFile, bool bCreatDir = true, bool bCover = false);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern bool IMVS_FtpUploadDir(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strLocalFile, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strRemoteFile, bool bCover = false);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern bool IMVS_FtpCheckFileName(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strRemoteFile);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern bool IMVS_FtpCreateDir(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strRemoteDir);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern bool IMVS_FtpRemoveFile(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strRemoteFile);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern bool IMVS_FtpRemoveDir(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strRemoteDir);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern bool IMVS_FtpRename(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strOldName, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strNewName);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern bool IMVS_FtpRemoteList(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strRemoteDir, ref int nDataLength, IntPtr pData, bool bOnlyName = false);

	[DllImport(".\\iMVS-6000PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern bool IMVS_FtpDeInit(IntPtr handle);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetFilePathFromWindows(IntPtr handle, IntPtr pInputData, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strParamName, uint nModuleID, IntPtr pData, ref int nDataLen);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GenerateFileToWindows(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strLocalPath, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.PlatformSDKCS.UTF8Marshaler")] string strParamName, uint nModuleID, IntPtr pTempPath, bool bDelTempFile = true);
}
