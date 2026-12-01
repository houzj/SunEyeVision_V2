using System;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

/// <summary>
/// 托管内核尚未实现的导出函数。
/// </summary>
/// <remarks>
/// 本文件由 <c>utilities/Gen-PlatformKernelStubs.ps1</c> 生成，签名与原厂 <c>iMVS-6000PlatformSDK.dll</c> 导出一致；
/// 调用任一函数都会显式抛出带函数名的 <see cref="KernelNotSupportedException"/>，不返回错误码，也不返回默认数据。
/// 新增实现时，把函数名加进生成脚本的已实现清单并删除对应桩，或直接重跑脚本。
/// </remarks>
public static partial class PlatformKernel
{
	/// <summary>未实现：原厂内核导出 <c>IMVS_ModifyModuleSubInputName</c>。</summary>
	public static int IMVS_ModifyModuleSubInputName(IntPtr handle, uint nModuleID, string strNameOld, string strNameNew) => throw KernelNotSupportedException.For(nameof(IMVS_ModifyModuleSubInputName));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetBuildVersion</c>。</summary>
	public static int IMVS_GetBuildVersion(ref uint nYear, ref uint nMonth, ref uint nDay) => throw KernelNotSupportedException.For(nameof(IMVS_GetBuildVersion));

	/// <summary>未实现：原厂内核导出 <c>IMVS_RegisterOutputPlatformInfoCallBack_V32</c>。</summary>
	public static int IMVS_RegisterOutputPlatformInfoCallBack_V32(IntPtr handle, delegateOutputCallBack pOutputCallBack, IntPtr user) => throw KernelNotSupportedException.For(nameof(IMVS_RegisterOutputPlatformInfoCallBack_V32));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ClearCustomOutputInfo</c>。</summary>
	public static int IMVS_ClearCustomOutputInfo(IntPtr handle, uint nProcessID) => throw KernelNotSupportedException.For(nameof(IMVS_ClearCustomOutputInfo));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetPlatformDetailedInfo</c>。</summary>
	public static int IMVS_GetPlatformDetailedInfo(IntPtr handle, IntPtr pstPlatformDetailedInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetPlatformDetailedInfo));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SubscribeResultEx</c>。</summary>
	public static int IMVS_SubscribeResultEx(IntPtr handle, IntPtr pstSubscribeInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SubscribeResultEx));

	/// <summary>未实现：原厂内核导出 <c>IMVS_UnSubscribeResultEx</c>。</summary>
	public static int IMVS_UnSubscribeResultEx(IntPtr handle, IntPtr pstSubscribeInfo) => throw KernelNotSupportedException.For(nameof(IMVS_UnSubscribeResultEx));

	/// <summary>未实现：原厂内核导出 <c>IMVS_StopExecute_V30</c>。</summary>
	public static int IMVS_StopExecute_V30(IntPtr handle, uint nProcessID, uint nWaitTime) => throw KernelNotSupportedException.For(nameof(IMVS_StopExecute_V30));

	/// <summary>未实现：原厂内核导出 <c>IMVS_StopExecute</c>。</summary>
	public static int IMVS_StopExecute(IntPtr handle, uint nWaitTime) => throw KernelNotSupportedException.For(nameof(IMVS_StopExecute));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ConnectOneModule</c>。</summary>
	public static int IMVS_ConnectOneModule(IntPtr handle, uint nPreModuleId, uint nNextModuleId) => throw KernelNotSupportedException.For(nameof(IMVS_ConnectOneModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_DisConnectOneModule</c>。</summary>
	public static int IMVS_DisConnectOneModule(IntPtr handle, uint nPreModuleId, uint nNextModuleId) => throw KernelNotSupportedException.For(nameof(IMVS_DisConnectOneModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_CloseOneModule</c>。</summary>
	public static int IMVS_CloseOneModule(IntPtr handle, uint nModuleId) => throw KernelNotSupportedException.For(nameof(IMVS_CloseOneModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_EnableModule</c>。</summary>
	public static int IMVS_EnableModule(IntPtr handle, uint nModuleID, uint nEnableFlag = 0u) => throw KernelNotSupportedException.For(nameof(IMVS_EnableModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetModuleState</c>。</summary>
	public static int IMVS_GetModuleState(IntPtr handle, uint nModuleID, ref uint nModuleState) => throw KernelNotSupportedException.For(nameof(IMVS_GetModuleState));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ExecuteOnce</c>。</summary>
	public static int IMVS_ExecuteOnce(IntPtr handle, IntPtr p) => throw KernelNotSupportedException.For(nameof(IMVS_ExecuteOnce));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ContinousRunStart</c>。</summary>
	public static int IMVS_ContinousRunStart(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_ContinousRunStart));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetModuleListByType</c>。</summary>
	public static int IMVS_GetModuleListByType(IntPtr handle, uint nModuleType, IntPtr pstModuleInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetModuleListByType));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetAllModuleList</c>。</summary>
	public static int IMVS_GetAllModuleList(IntPtr handle, IntPtr pstModuleInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetAllModuleList));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetModuleListInProcess</c>。</summary>
	public static int IMVS_GetModuleListInProcess(IntPtr handle, uint nProcessID, IntPtr pstModuleInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetModuleListInProcess));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ExecuteOnce_V30</c>。</summary>
	public static int IMVS_ExecuteOnce_V30(IntPtr handle, uint nProcessID, string strCommand, bool bIsP2P = false) => throw KernelNotSupportedException.For(nameof(IMVS_ExecuteOnce_V30));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ContinousRunStart_V30</c>。</summary>
	public static int IMVS_ContinousRunStart_V30(IntPtr handle, uint nProcessID) => throw KernelNotSupportedException.For(nameof(IMVS_ContinousRunStart_V30));

	/// <summary>未实现：原厂内核导出 <c>IMVS_CloseSolution</c>。</summary>
	public static int IMVS_CloseSolution(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_CloseSolution));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetContinousRunInterval</c>。</summary>
	public static int IMVS_SetContinousRunInterval(IntPtr handle, uint millSecond) => throw KernelNotSupportedException.For(nameof(IMVS_SetContinousRunInterval));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetContinousRunInterval_V30</c>。</summary>
	public static int IMVS_SetContinousRunInterval_V30(IntPtr handle, uint processID, uint millSecond) => throw KernelNotSupportedException.For(nameof(IMVS_SetContinousRunInterval_V30));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetProcContinousRunInterval</c>。</summary>
	public static int IMVS_GetProcContinousRunInterval(IntPtr handle, uint processID, ref uint millSecond) => throw KernelNotSupportedException.For(nameof(IMVS_GetProcContinousRunInterval));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SelfExecuteOneModule</c>。</summary>
	public static int IMVS_SelfExecuteOneModule(IntPtr handle, uint nModuleId) => throw KernelNotSupportedException.For(nameof(IMVS_SelfExecuteOneModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SyncSelfExecuteOneModule</c>。</summary>
	public static int IMVS_SyncSelfExecuteOneModule(IntPtr handle, uint nModuleId) => throw KernelNotSupportedException.For(nameof(IMVS_SyncSelfExecuteOneModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetLastError</c>。</summary>
	public static string IMVS_GetLastError() => throw KernelNotSupportedException.For(nameof(IMVS_GetLastError));

	/// <summary>未实现：原厂内核导出 <c>IMVS_AddOneModule</c>。</summary>
	public static int IMVS_AddOneModule(IntPtr handle, ref ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO pstSyncAddModuInput, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo) => throw KernelNotSupportedException.For(nameof(IMVS_AddOneModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_CtrlCallBackModuResult</c>。</summary>
	public static int IMVS_CtrlCallBackModuResult(IntPtr handle, uint nModuleID, uint nCallbackStatus) => throw KernelNotSupportedException.For(nameof(IMVS_CtrlCallBackModuResult));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SaveSolution</c>。</summary>
	public static int IMVS_SaveSolution(IntPtr handle, string strPath, string strPassWord, IntPtr pData, uint nDataLen) => throw KernelNotSupportedException.For(nameof(IMVS_SaveSolution));

	/// <summary>未实现：原厂内核导出 <c>IMVS_CheckSolution</c>。</summary>
	public static int IMVS_CheckSolution(string strPath, ref uint pnHasPwd, ref uint pnValidFormat) => throw KernelNotSupportedException.For(nameof(IMVS_CheckSolution));

	/// <summary>未实现：原厂内核导出 <c>IMVS_LoadSolution</c>。</summary>
	public static int IMVS_LoadSolution(IntPtr handle, string strPath, string strPassWord, bool bCheckSolFlag, bool bReportSilenceRunFlag) => throw KernelNotSupportedException.For(nameof(IMVS_LoadSolution));

	/// <summary>未实现：原厂内核导出 <c>IMVS_CheckPassword</c>。</summary>
	public static int IMVS_CheckPassword(string strPath, string strPassWord, ref int pnIsCorrect) => throw KernelNotSupportedException.For(nameof(IMVS_CheckPassword));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetSolutionVersion</c>。</summary>
	public static int IMVS_GetSolutionVersion(IntPtr handle, string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_SOLUTION_VERSION_INFO pstSolutionVersionInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetSolutionVersion));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetCustomOutputSubscribeInfo</c>。</summary>
	public static int IMVS_SetCustomOutputSubscribeInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_INFO pstCustomSubInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SetCustomOutputSubscribeInfo));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetCustomOutputSubscribeInfo</c>。</summary>
	public static int IMVS_GetCustomOutputSubscribeInfo(IntPtr handle, uint nProcessID, uint nIndexNum, IntPtr pstCustomSubInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetCustomOutputSubscribeInfo));

	/// <summary>未实现：原厂内核导出 <c>IMVS_OpenGlobalScriptInteface</c>。</summary>
	public static int IMVS_OpenGlobalScriptInteface(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_OpenGlobalScriptInteface));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ExecuteOnce4GlobalScript</c>。</summary>
	public static int IMVS_ExecuteOnce4GlobalScript(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_ExecuteOnce4GlobalScript));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetAllExecutableProcedure</c>。</summary>
	public static int IMVS_GetAllExecutableProcedure(IntPtr handle, IntPtr pstProcessInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetAllExecutableProcedure));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ContinousRunStart4GlobalScript</c>。</summary>
	public static int IMVS_ContinousRunStart4GlobalScript(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_ContinousRunStart4GlobalScript));

	/// <summary>未实现：原厂内核导出 <c>IMVS_StopExecute4GlobalScript</c>。</summary>
	public static int IMVS_StopExecute4GlobalScript(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_StopExecute4GlobalScript));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetParamValue4GlobalScript</c>。</summary>
	public static int IMVS_SetParamValue4GlobalScript(IntPtr handle, string strTransData) => throw KernelNotSupportedException.For(nameof(IMVS_SetParamValue4GlobalScript));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetParamValue4GlobalScript</c>。</summary>
	public static int IMVS_GetParamValue4GlobalScript(IntPtr handle, string strReqData, uint nTransDataSize, IntPtr strTransData) => throw KernelNotSupportedException.For(nameof(IMVS_GetParamValue4GlobalScript));

	/// <summary>未实现：原厂内核导出 <c>IMVS_StartGlobalScript</c>。</summary>
	public static int IMVS_StartGlobalScript(IntPtr handle, uint nTransDataSize, IntPtr strTransData) => throw KernelNotSupportedException.For(nameof(IMVS_StartGlobalScript));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetParamValueForImageSource</c>。</summary>
	public static int IMVS_SetParamValueForImageSource(IntPtr handle, uint nModuleID, string strName, string strPath) => throw KernelNotSupportedException.For(nameof(IMVS_SetParamValueForImageSource));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetBinaryDataEx</c>。</summary>
	public static int IMVS_GetBinaryDataEx(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue, uint nRecvWaitTime) => throw KernelNotSupportedException.For(nameof(IMVS_GetBinaryDataEx));

	/// <summary>未实现：原厂内核导出 <c>IMVS_AddOneProcess</c>。</summary>
	public static int IMVS_AddOneProcess(IntPtr handle, string strDisplayName, ref ImvsSdkDefine.IMVS_PROCESS_INFO pstPrcInfo) => throw KernelNotSupportedException.For(nameof(IMVS_AddOneProcess));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetProcName</c>。</summary>
	public static int IMVS_SetProcName(IntPtr handle, uint nModuleID, string strName) => throw KernelNotSupportedException.For(nameof(IMVS_SetProcName));

	/// <summary>未实现：原厂内核导出 <c>IMVS_DeleteOneProcess</c>。</summary>
	public static int IMVS_DeleteOneProcess(IntPtr handle, uint nProcessID) => throw KernelNotSupportedException.For(nameof(IMVS_DeleteOneProcess));

	/// <summary>未实现：原厂内核导出 <c>IMVS_AddOneModuleWithProcId</c>。</summary>
	public static int IMVS_AddOneModuleWithProcId(IntPtr handle, string strModuleName, uint nProcessID) => throw KernelNotSupportedException.For(nameof(IMVS_AddOneModuleWithProcId));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetTakeoverStatus</c>。</summary>
	public static int IMVS_GetTakeoverStatus(IntPtr handle, ref ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO stTakeoverInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetTakeoverStatus));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetPlatformDetailedInfo</c>。</summary>
	public static int IMVS_GetPlatformDetailedInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO stPlatformInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetPlatformDetailedInfo));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetAutoLoadSolution</c>。</summary>
	public static int IMVS_GetAutoLoadSolution(IntPtr handle, ref ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO stSolInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetAutoLoadSolution));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetAutoLoadSolution</c>。</summary>
	public static int IMVS_SetAutoLoadSolution(IntPtr handle, ref ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO stSolInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SetAutoLoadSolution));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ShieldModuleCbResult</c>。</summary>
	public static int IMVS_ShieldModuleCbResult(IntPtr handle, uint nShiledFlag = 0u) => throw KernelNotSupportedException.For(nameof(IMVS_ShieldModuleCbResult));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ShieldProcess</c>。</summary>
	public static int IMVS_ShieldProcess(IntPtr handle, uint nProcessID, uint nShiledFlag) => throw KernelNotSupportedException.For(nameof(IMVS_ShieldProcess));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetProcedureShieldGlobalCtrl</c>。</summary>
	public static int IMVS_GetProcedureShieldGlobalCtrl(IntPtr handle, uint nProcessID, ref uint nShiledFlag) => throw KernelNotSupportedException.For(nameof(IMVS_GetProcedureShieldGlobalCtrl));

	/// <summary>未实现：原厂内核导出 <c>IMVS_CopyModuleParam</c>。</summary>
	public static int IMVS_CopyModuleParam(IntPtr handle, uint nSrcModuleId, uint nDstModuleId) => throw KernelNotSupportedException.For(nameof(IMVS_CopyModuleParam));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetServerReadyEvent</c>。</summary>
	public static int IMVS_SetServerReadyEvent(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_SetServerReadyEvent));

	/// <summary>未实现：原厂内核导出 <c>IMVS_MakeModulesPrepared</c>。</summary>
	public static int IMVS_MakeModulesPrepared(IntPtr handle, IntPtr pstCamPicInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_MakeModulesPrepared));

	/// <summary>未实现：原厂内核导出 <c>IMVS_MakeModulesPreparedBySelfRun</c>。</summary>
	public static int IMVS_MakeModulesPreparedBySelfRun(IntPtr handle, IntPtr pstCamPicInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_MakeModulesPreparedBySelfRun));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetProcedureRunPolicy</c>。</summary>
	public static int IMVS_SetProcedureRunPolicy(IntPtr handle, ref ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SetProcedureRunPolicy));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetProcedureRunPolicy</c>。</summary>
	public static int IMVS_GetProcedureRunPolicy(IntPtr handle, ref ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetProcedureRunPolicy));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetSolutionPath</c>。</summary>
	public static int IMVS_GetSolutionPath(IntPtr handle, uint nPathSize, IntPtr strSolPath, ref uint nRealPathSize, uint nPasswordSize, IntPtr strPassword, ref uint nRealPwdSize) => throw KernelNotSupportedException.For(nameof(IMVS_GetSolutionPath));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetProcessorInfo</c>。</summary>
	public static int IMVS_GetProcessorInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_PROCESSOR_INFO pstProcessorInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetProcessorInfo));

	/// <summary>未实现：原厂内核导出 <c>IMVS_CopyModuleAlgParam</c>。</summary>
	public static int IMVS_CopyModuleAlgParam(IntPtr handle, uint nSrcModuID, uint nDstModuID) => throw KernelNotSupportedException.For(nameof(IMVS_CopyModuleAlgParam));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetDefaultParamList</c>。</summary>
	public static int IMVS_SetDefaultParamList(IntPtr handle, uint nModuleID) => throw KernelNotSupportedException.For(nameof(IMVS_SetDefaultParamList));

	/// <summary>未实现：原厂内核导出 <c>IMVS_AddGroupSonModule</c>。</summary>
	public static int IMVS_AddGroupSonModule(IntPtr handle, ref ImvsSdkDefine.IMVS_GROUP_MODULE_INFO pstGroupModuInfo) => throw KernelNotSupportedException.For(nameof(IMVS_AddGroupSonModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_RemoveGroupSonModule</c>。</summary>
	public static int IMVS_RemoveGroupSonModule(IntPtr handle, ref ImvsSdkDefine.IMVS_GROUP_MODULE_INFO pstGroupModuInfo) => throw KernelNotSupportedException.For(nameof(IMVS_RemoveGroupSonModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_DeleteGroupModule</c>。</summary>
	public static int IMVS_DeleteGroupModule(IntPtr handle, uint nGroupModuleID) => throw KernelNotSupportedException.For(nameof(IMVS_DeleteGroupModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ExportGroupModule</c>。</summary>
	public static int IMVS_ExportGroupModule(IntPtr handle, uint nGroupId, uint nGroupLevel, string strPath, string strPassword) => throw KernelNotSupportedException.For(nameof(IMVS_ExportGroupModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SyncExportGroupModule</c>。</summary>
	public static int IMVS_SyncExportGroupModule(IntPtr handle, uint nGroupId, uint nGroupLevel, string strPath, string strPassword) => throw KernelNotSupportedException.For(nameof(IMVS_SyncExportGroupModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ImportGroupModule</c>。</summary>
	public static int IMVS_ImportGroupModule(IntPtr handle, uint nProcessID, uint nGroupID, string strPath, string strPassword, uint nIdAllocateWay) => throw KernelNotSupportedException.For(nameof(IMVS_ImportGroupModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_VersionUpgradeFlag</c>。</summary>
	public static int IMVS_VersionUpgradeFlag(IntPtr handle, bool bToolFlag) => throw KernelNotSupportedException.For(nameof(IMVS_VersionUpgradeFlag));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ImportIndependentGroup</c>。</summary>
	public static int IMVS_ImportIndependentGroup(IntPtr handle, uint nProcessID, string strPath, string strPassword, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo) => throw KernelNotSupportedException.For(nameof(IMVS_ImportIndependentGroup));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SyncImportGroupModule</c>。</summary>
	public static int IMVS_SyncImportGroupModule(IntPtr handle, uint nProcessID, uint nGroupID, string strPath, string strPassword, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SyncImportGroupModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetGroupIO</c>。</summary>
	public static int IMVS_SetGroupIO(IntPtr handle, IntPtr pstGroupIOInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_SetGroupIO));

	/// <summary>未实现：原厂内核导出 <c>IMVS_LightSaveSolution</c>。</summary>
	public static int IMVS_LightSaveSolution(IntPtr handle, uint nRecvWaitTime) => throw KernelNotSupportedException.For(nameof(IMVS_LightSaveSolution));

	/// <summary>未实现：原厂内核导出 <c>IMVS_NotifyLoadSolutionEnd</c>。</summary>
	public static int IMVS_NotifyLoadSolutionEnd(IntPtr handle, uint nClientType, int nErrorCode) => throw KernelNotSupportedException.For(nameof(IMVS_NotifyLoadSolutionEnd));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ExportProcess</c>。</summary>
	public static int IMVS_ExportProcess(IntPtr handle, uint nProcessId, string strPath, string strPassword) => throw KernelNotSupportedException.For(nameof(IMVS_ExportProcess));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SyncExportProcess</c>。</summary>
	public static int IMVS_SyncExportProcess(IntPtr handle, uint nProcessId, string strPath, string strPassword) => throw KernelNotSupportedException.For(nameof(IMVS_SyncExportProcess));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ImportProcess</c>。</summary>
	public static int IMVS_ImportProcess(IntPtr handle, string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay) => throw KernelNotSupportedException.For(nameof(IMVS_ImportProcess));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SyncImportProcess</c>。</summary>
	public static int IMVS_SyncImportProcess(IntPtr handle, string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_PROCESS_INFO pstProcessInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SyncImportProcess));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetProcRunParam</c>。</summary>
	public static int IMVS_SetProcRunParam(IntPtr handle, uint nProcessID, uint nStopNGAction) => throw KernelNotSupportedException.For(nameof(IMVS_SetProcRunParam));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetProcRunParam</c>。</summary>
	public static int IMVS_GetProcRunParam(IntPtr handle, uint nProcessID, ref uint pnStopNGAction) => throw KernelNotSupportedException.For(nameof(IMVS_GetProcRunParam));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetObjectLimits</c>。</summary>
	public static int IMVS_GetObjectLimits(IntPtr handle, ref uint pnMaxProcessNum, ref uint pnMaxModuleNum) => throw KernelNotSupportedException.For(nameof(IMVS_GetObjectLimits));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetMaxModuleNum</c>。</summary>
	public static int IMVS_SetMaxModuleNum(IntPtr handle, uint pnMaxModuleNum) => throw KernelNotSupportedException.For(nameof(IMVS_SetMaxModuleNum));

	/// <summary>未实现：原厂内核导出 <c>IMVS_CheckUIParamExist</c>。</summary>
	public static int IMVS_CheckUIParamExist(IntPtr handle, uint nObjectID, string strParamName) => throw KernelNotSupportedException.For(nameof(IMVS_CheckUIParamExist));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetUIParamValue</c>。</summary>
	public static int IMVS_SetUIParamValue(IntPtr handle, uint nObjectID, string strParamName, IntPtr pData, uint nDataLen, uint nRecvWaitTime) => throw KernelNotSupportedException.For(nameof(IMVS_SetUIParamValue));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetUIParamValueByKey</c>。</summary>
	public static int IMVS_GetUIParamValueByKey(IntPtr handle, uint nObjectID, string strParamName, ref IntPtr pData, ref uint nDataLen, uint nRecvWaitTime) => throw KernelNotSupportedException.For(nameof(IMVS_GetUIParamValueByKey));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetUIParamValueByObject</c>。</summary>
	public static int IMVS_GetUIParamValueByObject(IntPtr handle, uint nObjectID, ref IntPtr pUIObjParamInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetUIParamValueByObject));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetFirstLayerModuleTree</c>。</summary>
	public static int IMVS_GetFirstLayerModuleTree(IntPtr handle, uint nObjectID, uint nObjectType, IntPtr pNodeTreeInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetFirstLayerModuleTree));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetFirstLayerModuleConnect</c>。</summary>
	public static int IMVS_GetFirstLayerModuleConnect(IntPtr handle, uint nProcessID, uint nObjectType, ref IntPtr pModuConnectInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetFirstLayerModuleConnect));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetFirstLayerModuleSubscribe</c>。</summary>
	public static int IMVS_GetFirstLayerModuleSubscribe(IntPtr handle, uint nProcessID, uint nObjectType, ref IntPtr pModuSubInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetFirstLayerModuleSubscribe));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ReleaseUIParamData</c>。</summary>
	public static int IMVS_ReleaseUIParamData(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_ReleaseUIParamData));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetReportModuleResult</c>。</summary>
	public static int IMVS_SetReportModuleResult(IntPtr handle, IntPtr pReportModuInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_SetReportModuleResult));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetReportModuleResult_V2</c>。</summary>
	public static int IMVS_SetReportModuleResult_V2(IntPtr handle, ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE nMode, uint nModuId = 0u, bool bIsEnable = false) => throw KernelNotSupportedException.For(nameof(IMVS_SetReportModuleResult_V2));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetAllReportModuleResult</c>。</summary>
	public static int IMVS_SetAllReportModuleResult(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_SetAllReportModuleResult));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetNoneReportModuleResult</c>。</summary>
	public static int IMVS_SetNoneReportModuleResult(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_SetNoneReportModuleResult));

	/// <summary>未实现：原厂内核导出 <c>IMVS_KeepModuleLastResult</c>。</summary>
	public static int IMVS_KeepModuleLastResult(IntPtr handle, uint nModuleID, bool bIsUnchanged) => throw KernelNotSupportedException.For(nameof(IMVS_KeepModuleLastResult));

	/// <summary>未实现：原厂内核导出 <c>IMVS_QueryModuleRunningState</c>。</summary>
	public static int IMVS_QueryModuleRunningState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pQueryModuStaInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_QueryModuleRunningState));

	/// <summary>未实现：原厂内核导出 <c>IMVS_QueryModuleHistoryResult</c>。</summary>
	public static int IMVS_QueryModuleHistoryResult(IntPtr handle, uint nModuleID, int nIndex, uint nRequestNum, ref IntPtr pQueryModuResInfoList, bool bResBuffFirst, bool bNeedImage, bool bUseResStructMap, bool bQueryByRunCount, uint nRunCount) => throw KernelNotSupportedException.For(nameof(IMVS_QueryModuleHistoryResult));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetDataForExportOperator</c>。</summary>
	public static int IMVS_GetDataForExportOperator(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, IntPtr pDataBuff, uint nBuffSize, ref uint nDataLen) => throw KernelNotSupportedException.For(nameof(IMVS_GetDataForExportOperator));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetModuleExportData</c>。</summary>
	public static int IMVS_GetModuleExportData(IntPtr handle, uint nModuleID, string strModuDisplayName, uint nWaitTime, ref IntPtr pstModuExportData) => throw KernelNotSupportedException.For(nameof(IMVS_GetModuleExportData));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ImportModuleData</c>。</summary>
	public static int IMVS_ImportModuleData(IntPtr handle, ref ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INPUT pstImportData) => throw KernelNotSupportedException.For(nameof(IMVS_ImportModuleData));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ImportModuleDataEx</c>。</summary>
	public static int IMVS_ImportModuleDataEx(IntPtr handle, ref ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO pstModuImportData, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo) => throw KernelNotSupportedException.For(nameof(IMVS_ImportModuleDataEx));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetInputInt</c>。</summary>
	public static int IMVS_SetInputInt(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SetInputInt));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetInputFloat</c>。</summary>
	public static int IMVS_SetInputFloat(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SetInputFloat));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetInputString</c>。</summary>
	public static int IMVS_SetInputString(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO pstStringListInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SetInputString));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetInputImage</c>。</summary>
	public static int IMVS_SetInputImage(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SetInputImage));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetInputPointset</c>。</summary>
	public static int IMVS_SetInputPointset(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstPointsetInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SetInputPointset));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetInputBytes</c>。</summary>
	public static int IMVS_SetInputBytes(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstBytesInfo) => throw KernelNotSupportedException.For(nameof(IMVS_SetInputBytes));

	/// <summary>未实现：原厂内核导出 <c>IMVS_DeleteUIParamValue</c>。</summary>
	public static int IMVS_DeleteUIParamValue(IntPtr handle, uint nObjectID, string strParamName, uint nBlurDelete) => throw KernelNotSupportedException.For(nameof(IMVS_DeleteUIParamValue));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ExportMultiModuleData</c>。</summary>
	public static int IMVS_ExportMultiModuleData(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, uint nWaitTime, ref IntPtr pstModuExportData) => throw KernelNotSupportedException.For(nameof(IMVS_ExportMultiModuleData));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetMultiModuleConnect</c>。</summary>
	public static int IMVS_GetMultiModuleConnect(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pstModuConnectInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetMultiModuleConnect));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetMultiModuleSubscribe</c>。</summary>
	public static int IMVS_GetMultiModuleSubscribe(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, ref IntPtr pstModuSubInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetMultiModuleSubscribe));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetAllGlobalModule</c>。</summary>
	public static int IMVS_GetAllGlobalModule(IntPtr handle, IntPtr pstModuleInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetAllGlobalModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetParamList</c>。</summary>
	public static int IMVS_GetParamList(IntPtr handle, uint nModuleID, IntPtr pstModuleParamList) => throw KernelNotSupportedException.For(nameof(IMVS_GetParamList));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetParamList</c>。</summary>
	public static int IMVS_SetParamList(IntPtr handle, uint nModuleID, IntPtr pstModuleParamList) => throw KernelNotSupportedException.For(nameof(IMVS_SetParamList));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetSolModifyInfo</c>。</summary>
	public static int IMVS_GetSolModifyInfo(IntPtr handle, ref uint nSolModify) => throw KernelNotSupportedException.For(nameof(IMVS_GetSolModifyInfo));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FuzzyQueryUIParamValue</c>。</summary>
	public static int IMVS_FuzzyQueryUIParamValue(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, string strParamName, bool bIsFuzzyQuery, ref IntPtr pUiParamInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_FuzzyQueryUIParamValue));

	/// <summary>未实现：原厂内核导出 <c>IMVS_DeleteAllUIParamValue</c>。</summary>
	public static int IMVS_DeleteAllUIParamValue(IntPtr handle, uint nObjectID) => throw KernelNotSupportedException.For(nameof(IMVS_DeleteAllUIParamValue));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetSolModifyFlag</c>。</summary>
	public static int IMVS_SetSolModifyFlag(IntPtr handle, uint nModifyFlag) => throw KernelNotSupportedException.For(nameof(IMVS_SetSolModifyFlag));

	/// <summary>未实现：原厂内核导出 <c>IMVS_QueryIOBeSubscribed</c>。</summary>
	public static int IMVS_QueryIOBeSubscribed(IntPtr handle, uint nModuleId, string strIOName, ImvsSdkDefine.IMVS_IO_BE_SUBSCRIBED_TYPE eIsIoBeSubscribed, ref IntPtr pstIOSubInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_QueryIOBeSubscribed));

	/// <summary>未实现：原厂内核导出 <c>IMVS_DeleteIOBeSubscribedByParams</c>。</summary>
	public static int IMVS_DeleteIOBeSubscribedByParams(IntPtr handle, uint nModuleId, string strIOName) => throw KernelNotSupportedException.For(nameof(IMVS_DeleteIOBeSubscribedByParams));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ClearModuleHistoryResult</c>。</summary>
	public static int IMVS_ClearModuleHistoryResult(IntPtr handle, uint nModuleId) => throw KernelNotSupportedException.For(nameof(IMVS_ClearModuleHistoryResult));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetAllProcedureShieldState</c>。</summary>
	public static int IMVS_GetAllProcedureShieldState(IntPtr handle, ref uint nShiledFlag) => throw KernelNotSupportedException.For(nameof(IMVS_GetAllProcedureShieldState));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetMultiModuEnableState</c>。</summary>
	public static int IMVS_GetMultiModuEnableState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, IntPtr pstModuStateInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetMultiModuEnableState));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetMultiObjectLoadState</c>。</summary>
	public static int IMVS_GetMultiObjectLoadState(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, IntPtr pstModuStateInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetMultiObjectLoadState));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetProcedureIO</c>。</summary>
	public static int IMVS_SetProcedureIO(IntPtr handle, IntPtr pstPrcIOInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_SetProcedureIO));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetAutoSaveSolState</c>。</summary>
	public static int IMVS_GetAutoSaveSolState(IntPtr handle, ref uint pnStatus) => throw KernelNotSupportedException.For(nameof(IMVS_GetAutoSaveSolState));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetAutoSaveSolState</c>。</summary>
	public static int IMVS_SetAutoSaveSolState(IntPtr handle, uint nStatus) => throw KernelNotSupportedException.For(nameof(IMVS_SetAutoSaveSolState));

	/// <summary>未实现：原厂内核导出 <c>IMVS_LightSaveSolutionEx</c>。</summary>
	public static int IMVS_LightSaveSolutionEx(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_LightSaveSolutionEx));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetThirdSoftwareInfo</c>。</summary>
	public static int IMVS_GetThirdSoftwareInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_THIRD_SOFTWARE_INFO_LIST pstThirdSoftwareInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetThirdSoftwareInfo));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetProcedureWaitTime</c>。</summary>
	public static int IMVS_SetProcedureWaitTime(IntPtr handle, uint nProcessID, uint nWaitTime) => throw KernelNotSupportedException.For(nameof(IMVS_SetProcedureWaitTime));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetProcedureWaitTime</c>。</summary>
	public static int IMVS_GetProcedureWaitTime(IntPtr handle, uint nProcessID, ref uint nWaitTime) => throw KernelNotSupportedException.For(nameof(IMVS_GetProcedureWaitTime));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetExecuteDelayTime</c>。</summary>
	public static int IMVS_SetExecuteDelayTime(IntPtr handle, uint nDelayTime) => throw KernelNotSupportedException.For(nameof(IMVS_SetExecuteDelayTime));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetPrcVersion</c>。</summary>
	public static int IMVS_GetPrcVersion(IntPtr handle, string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetPrcVersion));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetGroVersion</c>。</summary>
	public static int IMVS_GetGroVersion(IntPtr handle, string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetGroVersion));

	/// <summary>未实现：原厂内核导出 <c>IMVS_AddDynamicParam</c>。</summary>
	public static int IMVS_AddDynamicParam(IntPtr handle, uint nObjectId, string strName) => throw KernelNotSupportedException.For(nameof(IMVS_AddDynamicParam));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ModifyDynamicParam</c>。</summary>
	public static int IMVS_ModifyDynamicParam(IntPtr handle, uint nObjectId, string strNameOld, string strNameNew) => throw KernelNotSupportedException.For(nameof(IMVS_ModifyDynamicParam));

	/// <summary>未实现：原厂内核导出 <c>IMVS_DeleteDynamicParam</c>。</summary>
	public static int IMVS_DeleteDynamicParam(IntPtr handle, uint nObjectId, string strName) => throw KernelNotSupportedException.For(nameof(IMVS_DeleteDynamicParam));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetAllDynamicParam</c>。</summary>
	public static int IMVS_GetAllDynamicParam(IntPtr handle, uint nObjectId, IntPtr pstParamList) => throw KernelNotSupportedException.For(nameof(IMVS_GetAllDynamicParam));

	/// <summary>未实现：原厂内核导出 <c>IMVS_AddDynamicParamRelation</c>。</summary>
	public static int IMVS_AddDynamicParamRelation(IntPtr handle, uint nDestinID, string strDestinName, uint nSourceID, string strSourceName) => throw KernelNotSupportedException.For(nameof(IMVS_AddDynamicParamRelation));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetDynamicParamRelationByKey</c>。</summary>
	public static int IMVS_GetDynamicParamRelationByKey(IntPtr handle, uint nObjectID, string strName, IntPtr pstRelationList) => throw KernelNotSupportedException.For(nameof(IMVS_GetDynamicParamRelationByKey));

	/// <summary>未实现：原厂内核导出 <c>IMVS_DeleteDynamicParamRelation</c>。</summary>
	public static int IMVS_DeleteDynamicParamRelation(IntPtr handle, uint nDestinID, string strDestinName, uint nSourceID, string strSourceName) => throw KernelNotSupportedException.For(nameof(IMVS_DeleteDynamicParamRelation));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetDynamicRunParamValue</c>。</summary>
	public static int IMVS_SetDynamicRunParamValue(IntPtr handle, uint nObjectId, string strName, string strValue, string strOptionalParam) => throw KernelNotSupportedException.For(nameof(IMVS_SetDynamicRunParamValue));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetDynamicRunParamValue</c>。</summary>
	public static int IMVS_GetDynamicRunParamValue(IntPtr handle, uint nObjectId, string strName, uint nValueSize, IntPtr strValue, string strOptionalParam) => throw KernelNotSupportedException.For(nameof(IMVS_GetDynamicRunParamValue));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetDynamicBinaryParamValue</c>。</summary>
	public static int IMVS_SetDynamicBinaryParamValue(IntPtr handle, uint nObjectId, string strName, IntPtr pData, uint nDataLen, string strOptionalParam) => throw KernelNotSupportedException.For(nameof(IMVS_SetDynamicBinaryParamValue));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetDynamicBinaryParamValue</c>。</summary>
	public static int IMVS_GetDynamicBinaryParamValue(IntPtr handle, uint nObjectId, string strName, ref IntPtr pData, ref uint pnDataLen, string strOptionalParam) => throw KernelNotSupportedException.For(nameof(IMVS_GetDynamicBinaryParamValue));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetDynamicUIParamValue</c>。</summary>
	public static int IMVS_SetDynamicUIParamValue(IntPtr handle, uint nObjectId, string strName, IntPtr pData, uint nDataLen, string strOptionalParam) => throw KernelNotSupportedException.For(nameof(IMVS_SetDynamicUIParamValue));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetDynamicUIParamValue</c>。</summary>
	public static int IMVS_GetDynamicUIParamValue(IntPtr handle, uint nObjectId, string strName, ref IntPtr pData, ref uint pnDataLen, string strOptionalParam) => throw KernelNotSupportedException.For(nameof(IMVS_GetDynamicUIParamValue));

	/// <summary>未实现：原厂内核导出 <c>IMVS_DeleteDynamicRelateUIParamValue</c>。</summary>
	public static int IMVS_DeleteDynamicRelateUIParamValue(IntPtr handle, uint nObjectId, string strName, ImvsSdkDefine.IMVS_FUZZY_MATCH eFuzzyMatchType, string strOptionalParam) => throw KernelNotSupportedException.For(nameof(IMVS_DeleteDynamicRelateUIParamValue));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ReleaseDynamicMemory</c>。</summary>
	public static int IMVS_ReleaseDynamicMemory(IntPtr handle, ImvsSdkDefine.IMVS_RELEASE_MEMORY_TYPE eMemType, IntPtr pData) => throw KernelNotSupportedException.For(nameof(IMVS_ReleaseDynamicMemory));

	/// <summary>未实现：原厂内核导出 <c>IMVS_CheckDataEncryptByDongle</c>。</summary>
	public static int IMVS_CheckDataEncryptByDongle(IntPtr handle, IntPtr pData, uint nDataLen, ref bool bIsEncrypted) => throw KernelNotSupportedException.For(nameof(IMVS_CheckDataEncryptByDongle));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetEncryptionFromDongle</c>。</summary>
	public static int IMVS_GetEncryptionFromDongle(IntPtr handle, IntPtr pKeyBuff, uint nBuffSize, ref bool bIsContainKey) => throw KernelNotSupportedException.For(nameof(IMVS_GetEncryptionFromDongle));

	/// <summary>未实现：原厂内核导出 <c>IMVS_DataEncryptByDongle</c>。</summary>
	public static int IMVS_DataEncryptByDongle(IntPtr handle, IntPtr pDataIn, uint nDataLenIn, IntPtr pKeyBuff, IntPtr pDataOut, uint nDataSizeOut, ref uint nDataLenOut) => throw KernelNotSupportedException.For(nameof(IMVS_DataEncryptByDongle));

	/// <summary>未实现：原厂内核导出 <c>IMVS_DataDecryptByDongle</c>。</summary>
	public static int IMVS_DataDecryptByDongle(IntPtr handle, IntPtr pDataIn, uint nDataLenIn, IntPtr pKeyBuff, IntPtr pDataOut, uint nDataSizeOut, ref uint nDataLenOut) => throw KernelNotSupportedException.For(nameof(IMVS_DataDecryptByDongle));

	/// <summary>未实现：原厂内核导出 <c>IMVS_AddContainerRelateModule</c>。</summary>
	public static int IMVS_AddContainerRelateModule(IntPtr handle, ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo) => throw KernelNotSupportedException.For(nameof(IMVS_AddContainerRelateModule));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetContainerRelateModuleInfo</c>。</summary>
	public static int IMVS_GetContainerRelateModuleInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo) => throw KernelNotSupportedException.For(nameof(IMVS_GetContainerRelateModuleInfo));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetDongleSeries</c>。</summary>
	public static int IMVS_GetDongleSeries(IntPtr handle, ref int nDongleSeries) => throw KernelNotSupportedException.For(nameof(IMVS_GetDongleSeries));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetVarReportState</c>。</summary>
	public static int IMVS_SetVarReportState(IntPtr handle, uint nModuleID, int nState) => throw KernelNotSupportedException.For(nameof(IMVS_SetVarReportState));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetModuErrorInfoList</c>。</summary>
	public static int IMVS_GetModuErrorInfoList(IntPtr handle, uint nObjectID, ref ImvsSdkDefine.IMVS_MODULE_RUN_ERROR_INFO_LIST pstErrorInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetModuErrorInfoList));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetSaveImageModuBigFile</c>。</summary>
	public static int IMVS_SetSaveImageModuBigFile(IntPtr handle, uint nModuleID, string strPath, bool bIsEnableSetBigFile) => throw KernelNotSupportedException.For(nameof(IMVS_SetSaveImageModuBigFile));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetSaveImageModuBigFile</c>。</summary>
	public static int IMVS_GetSaveImageModuBigFile(IntPtr handle, uint nModuleID, IntPtr strPath, ref bool bIsEnableSetBigFile) => throw KernelNotSupportedException.For(nameof(IMVS_GetSaveImageModuBigFile));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetGlobalConfig</c>。</summary>
	public static int IMVS_SetGlobalConfig(IntPtr handle, uint nModuleID, string strName, string strValue) => throw KernelNotSupportedException.For(nameof(IMVS_SetGlobalConfig));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetGlobalConfig</c>。</summary>
	public static int IMVS_GetGlobalConfig(IntPtr handle, uint nModuleID, string strName, uint nStrValueSize, IntPtr strValue) => throw KernelNotSupportedException.For(nameof(IMVS_GetGlobalConfig));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetGroupIOReportMode</c>。</summary>
	public static int IMVS_SetGroupIOReportMode(IntPtr handle, IntPtr pstGroupIOInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_SetGroupIOReportMode));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetGroupIOReportMode</c>。</summary>
	public static int IMVS_GetGroupIOReportMode(IntPtr handle, IntPtr pstGroupIOInfoList) => throw KernelNotSupportedException.For(nameof(IMVS_GetGroupIOReportMode));

	/// <summary>未实现：原厂内核导出 <c>IMVS_PF_ExecuteOnceEX_V30</c>。</summary>
	public static int IMVS_PF_ExecuteOnceEX_V30(IntPtr handle, uint nProcessID, string strCommand, ref uint pnExecuteCount) => throw KernelNotSupportedException.For(nameof(IMVS_PF_ExecuteOnceEX_V30));

	/// <summary>未实现：原厂内核导出 <c>IMVS_PF_CtrlCallBackModuResult</c>。</summary>
	public static int IMVS_PF_CtrlCallBackModuResult(IntPtr handle, uint nModuleID, uint nCallbackStatus) => throw KernelNotSupportedException.For(nameof(IMVS_PF_CtrlCallBackModuResult));

	/// <summary>未实现：原厂内核导出 <c>IMVS_PF_ImportProcess</c>。</summary>
	public static int IMVS_PF_ImportProcess(IntPtr handle, string strImportPath, string strPassword, bool bOverrideGlobal, uint nIdAllocateWay, ref ImvsSdkDefine.IMVS_SYNC_IMPORT_PROCESS_INFO pstProcessInfo) => throw KernelNotSupportedException.For(nameof(IMVS_PF_ImportProcess));

	/// <summary>未实现：原厂内核导出 <c>IMVS_PF_SetImageData</c>。</summary>
	public static int IMVS_PF_SetImageData(IntPtr handle, IntPtr pInputImageInfo) => throw KernelNotSupportedException.For(nameof(IMVS_PF_SetImageData));

	/// <summary>未实现：原厂内核导出 <c>IMVS_PF_SetImageBufferNodeNum</c>。</summary>
	public static int IMVS_PF_SetImageBufferNodeNum(IntPtr handle, uint nModuleId, uint nBufferNodeNum) => throw KernelNotSupportedException.For(nameof(IMVS_PF_SetImageBufferNodeNum));

	/// <summary>未实现：原厂内核导出 <c>IMVS_PF_SetModuleResultBuffer</c>。</summary>
	public static int IMVS_PF_SetModuleResultBuffer(IntPtr handle, bool bBufferEnable, uint nBufferNum) => throw KernelNotSupportedException.For(nameof(IMVS_PF_SetModuleResultBuffer));

	/// <summary>未实现：原厂内核导出 <c>IMVS_PF_GetModuleResultBuffer</c>。</summary>
	public static int IMVS_PF_GetModuleResultBuffer(IntPtr handle, ref bool bBufferEnable, ref uint nBufferNum) => throw KernelNotSupportedException.For(nameof(IMVS_PF_GetModuleResultBuffer));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetProcedureReentrant</c>。</summary>
	public static int IMVS_SetProcedureReentrant(IntPtr handle, bool bReentrantEnable, uint nReentrantNum) => throw KernelNotSupportedException.For(nameof(IMVS_SetProcedureReentrant));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetProcedureReentrant</c>。</summary>
	public static int IMVS_GetProcedureReentrant(IntPtr handle, ref bool bReentrantEnable, ref uint nReentrantNum) => throw KernelNotSupportedException.For(nameof(IMVS_GetProcedureReentrant));

	/// <summary>未实现：原厂内核导出 <c>IMVS_PF_GetDongleAuthority</c>。</summary>
	public static int IMVS_PF_GetDongleAuthority(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_PF_GetDongleAuthority));

	/// <summary>未实现：原厂内核导出 <c>IMVS_PF_SetFileSuffixVerify</c>。</summary>
	public static int IMVS_PF_SetFileSuffixVerify(IntPtr handle, bool bVerifyEnable) => throw KernelNotSupportedException.For(nameof(IMVS_PF_SetFileSuffixVerify));

	/// <summary>未实现：原厂内核导出 <c>IMVS_PF_GetModuleIDByFullName</c>。</summary>
	public static int IMVS_PF_GetModuleIDByFullName(IntPtr handle, string strFullName, bool bIsIndependentGro, ref uint nModuleId) => throw KernelNotSupportedException.For(nameof(IMVS_PF_GetModuleIDByFullName));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetDongleInfo</c>。</summary>
	public static int IMVS_GetDongleInfo() => throw KernelNotSupportedException.For(nameof(IMVS_GetDongleInfo));

	/// <summary>未实现：原厂内核导出 <c>IMVS_MakeServerReportDongleInfo</c>。</summary>
	public static int IMVS_MakeServerReportDongleInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_DONGLE_INFO pstDongleInfo) => throw KernelNotSupportedException.For(nameof(IMVS_MakeServerReportDongleInfo));

	/// <summary>未实现：原厂内核导出 <c>IMVS_PF_SetImageData3D</c>。</summary>
	public static int IMVS_PF_SetImageData3D(IntPtr handle, IntPtr pInputImageInfo) => throw KernelNotSupportedException.For(nameof(IMVS_PF_SetImageData3D));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpInit</c>。</summary>
	public static bool IMVS_FtpInit(IntPtr handle, string strHost, uint uPort, string strLogin, string strPassword) => throw KernelNotSupportedException.For(nameof(IMVS_FtpInit));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpDownloadFile</c>。</summary>
	public static bool IMVS_FtpDownloadFile(IntPtr handle, string strLocalFile, string strRemoteFile, bool bCover = false) => throw KernelNotSupportedException.For(nameof(IMVS_FtpDownloadFile));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpDownloadDir</c>。</summary>
	public static bool IMVS_FtpDownloadDir(IntPtr handle, string strLocalDir, string strRemoteDir, bool bCover = false) => throw KernelNotSupportedException.For(nameof(IMVS_FtpDownloadDir));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpUploadFile</c>。</summary>
	public static bool IMVS_FtpUploadFile(IntPtr handle, string strLocalFile, string strRemoteFile, bool bCreatDir = true, bool bCover = false) => throw KernelNotSupportedException.For(nameof(IMVS_FtpUploadFile));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpUploadDir</c>。</summary>
	public static bool IMVS_FtpUploadDir(IntPtr handle, string strLocalFile, string strRemoteFile, bool bCover = false) => throw KernelNotSupportedException.For(nameof(IMVS_FtpUploadDir));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpCheckFileName</c>。</summary>
	public static bool IMVS_FtpCheckFileName(IntPtr handle, string strRemoteFile) => throw KernelNotSupportedException.For(nameof(IMVS_FtpCheckFileName));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpCreateDir</c>。</summary>
	public static bool IMVS_FtpCreateDir(IntPtr handle, string strRemoteDir) => throw KernelNotSupportedException.For(nameof(IMVS_FtpCreateDir));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpRemoveFile</c>。</summary>
	public static bool IMVS_FtpRemoveFile(IntPtr handle, string strRemoteFile) => throw KernelNotSupportedException.For(nameof(IMVS_FtpRemoveFile));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpRemoveDir</c>。</summary>
	public static bool IMVS_FtpRemoveDir(IntPtr handle, string strRemoteDir) => throw KernelNotSupportedException.For(nameof(IMVS_FtpRemoveDir));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpRename</c>。</summary>
	public static bool IMVS_FtpRename(IntPtr handle, string strOldName, string strNewName) => throw KernelNotSupportedException.For(nameof(IMVS_FtpRename));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpRemoteList</c>。</summary>
	public static bool IMVS_FtpRemoteList(IntPtr handle, string strRemoteDir, ref int nDataLength, IntPtr pData, bool bOnlyName = false) => throw KernelNotSupportedException.For(nameof(IMVS_FtpRemoteList));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpRemoteFileList</c>。</summary>
	public static bool IMVS_FtpRemoteFileList(IntPtr handle, string strRemoteDir, IntPtr struFTPFileInfo, bool bOnlyName = false) => throw KernelNotSupportedException.For(nameof(IMVS_FtpRemoteFileList));

	/// <summary>未实现：原厂内核导出 <c>IMVS_CheckServerPasswordStatus</c>。</summary>
	public static int IMVS_CheckServerPasswordStatus(string serverIP, uint serverPort, ref uint waitingTime) => throw KernelNotSupportedException.For(nameof(IMVS_CheckServerPasswordStatus));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetServerPassword</c>。</summary>
	public static int IMVS_SetServerPassword(string serverIP, uint serverPort, string password) => throw KernelNotSupportedException.For(nameof(IMVS_SetServerPassword));

	/// <summary>未实现：原厂内核导出 <c>IMVS_ModifyServerPassword</c>。</summary>
	public static int IMVS_ModifyServerPassword(string oldPassword, string newPassword) => throw KernelNotSupportedException.For(nameof(IMVS_ModifyServerPassword));

	/// <summary>未实现：原厂内核导出 <c>IMVS_StartupVmFrontendWindowOnLinux</c>。</summary>
	public static int IMVS_StartupVmFrontendWindowOnLinux(string serverIP) => throw KernelNotSupportedException.For(nameof(IMVS_StartupVmFrontendWindowOnLinux));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GetAlgorithmVersion</c>。</summary>
	public static int IMVS_GetAlgorithmVersion(ref ImvsSdkDefine.IMVS_ALGORITHM_VERSION_INFO versions) => throw KernelNotSupportedException.For(nameof(IMVS_GetAlgorithmVersion));

	/// <summary>未实现：原厂内核导出 <c>IMVS_FtpDeInit</c>。</summary>
	public static bool IMVS_FtpDeInit(IntPtr handle) => throw KernelNotSupportedException.For(nameof(IMVS_FtpDeInit));

	/// <summary>未实现：原厂内核导出 <c>IMVS_SetFilePathFromWindows</c>。</summary>
	public static int IMVS_SetFilePathFromWindows(IntPtr handle, IntPtr pInputData, string strParamName, uint nModuleID, IntPtr pData, ref int nDataLen) => throw KernelNotSupportedException.For(nameof(IMVS_SetFilePathFromWindows));

	/// <summary>未实现：原厂内核导出 <c>IMVS_GenerateFileToWindows</c>。</summary>
	public static int IMVS_GenerateFileToWindows(IntPtr handle, string strLocalPath, string strParamName, uint nModuleID, IntPtr pTempPath, bool bDelTempFile = true) => throw KernelNotSupportedException.For(nameof(IMVS_GenerateFileToWindows));

}
