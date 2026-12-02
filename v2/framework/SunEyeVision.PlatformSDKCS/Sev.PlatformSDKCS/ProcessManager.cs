using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using SunEyeVision.Util;
using SunEyeVision.ExternalCall.Common;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 流程管理
/// </summary>
public class ProcessManager
{
	/// <summary>
	/// 流程执行通知标志
	/// </summary>
	private bool[] mProcessRunFlag;

	/// <summary>
	/// 流程内模块是否执行正常标志
	/// </summary>
	public uint[] mProcedureNormalFlag;

	private const int MaxRunP2PFlagNum = 1024;

	/// <summary>
	/// 流程点对点执行标志
	/// </summary>
	private bool[] mProcessRunP2PFlag = new bool[1024];

	private uint mProcessRunP2PIndex = 0u;

	private uint NumOfRunP2PFlag = 0u;

	/// <summary>
	/// 导入流程通知标志
	/// </summary>
	private bool mWaitImportProcessFlag;

	/// <summary>
	/// 导入流程结束错误
	/// </summary>
	private int mnImportPrcErrorCode;

	/// <summary>
	/// 导入流程结果信息
	/// </summary>
	private ImvsSdkDefine.IMVS_SYNC_IMPORT_PROCESS_INFO mImportProcInfo;

	/// <summary>
	/// 流程注册
	/// </summary>
	public event ProcessRegisterCallBack OnProcessRegisterCallBack;

	/// <summary>
	/// 流程工作状态
	/// </summary>
	public event WorkStatusCallBack OnWorkStatusCallBack;

	/// <summary>
	/// 导入流程时通知获取界面数据
	/// </summary>
	public event ProcessImportUiDataCallBack OnProcessImportUiDataCallBack;

	/// <summary>
	/// 流程导出开始
	/// </summary>
	public event ProcessExportBeginCallBack OnProcessExportBeginCallBack;

	/// <summary>
	/// 流程导出进度
	/// </summary>
	public event ProcessExportProgressCallBack OnProcessExportProgressCallBack;

	/// <summary>
	/// 流程导出结束
	/// </summary>
	public event ProcessExportEndCallBack OnProcessExportEndCallBack;

	/// <summary>
	/// 流程导入开始
	/// </summary>
	public event ProcessImportBeginCallBack OnProcessImportBeginCallBack;

	/// <summary>
	/// 流程导入进度
	/// </summary>
	public event ProcessImportProgressCallBack OnProcessImportProgressCallBack;

	/// <summary>
	/// 流程导入结束
	/// </summary>
	public event ProcessImportEndCallBack OnProcessImportEndCallBack;

	/// <summary>
	/// 流程导入后重新分配ID
	/// </summary>
	public event ProcessImportGuidCallBack OnProcessImportGuidCallBack;

	/// <summary>
	/// 流程导入服务返回界面数据
	/// </summary>
	public event ProcessImportInterfaceFileCallBack OnProcessImportInterfaceFileCallBack;

	/// <summary>
	/// 流程导入忽略全局变量信息
	/// </summary>
	public event ProcessImportIgnoreGlobalVarCallBack OnProcessImportIgnoreGlobalVarCallBack;

	/// <summary>
	/// 流程运行状态回调
	/// </summary>
	public event ProcessExecuteStatusCallBack OnProcessExecuteStatusCallBack;

	/// <summary>
	/// 流程停止运行状态回调
	/// </summary>
	public event ModuleStopRunProcessStatusCallBack OnModuleStopRunProcessStatusCallBack;

	/// <summary>
	/// 流程连续运行状态回调
	/// </summary>
	public event ModuleStartContinuouslyProcessStatusCallBack OnModuleStartContinuouslyProcessStatusCallBack;

	public ProcessManager()
	{
		mProcessRunFlag = new bool[1000];
		mProcedureNormalFlag = new uint[1000];
		for (int i = 0; i < 1000; i++)
		{
			mProcedureNormalFlag[i] = 1u;
		}
		CSevObjectBase.OnProcessRegisterCallBack += GetProcessRegisterCallBackInfo;
		CSevObjectBase.OnWorkStatusCallBack += GetWorkStatusCallBackInfo;
		CSevObjectBase.OnProcessImportUiDataCallBack += GetProcessImportUiDataCallBackInfo;
		CSevObjectBase.OnProcessExportBeginCallBack += GetProcessExportBeginCallBackInfo;
		CSevObjectBase.OnProcessExportProgressCallBack += GetProcessExportProgressCallBackInfo;
		CSevObjectBase.OnProcessExportEndCallBack += GetProcessExportEndCallBackInfo;
		CSevObjectBase.OnProcessImportBeginCallBack += GetProcessImportBeginCallBackInfo;
		CSevObjectBase.OnProcessImportEndCallBack += GetProcessImportEndCallBackInfo;
		CSevObjectBase.OnProcessImportGuidCallBack += GetProcessImportGuidCallBackInfo;
		CSevObjectBase.OnProcessImportIgnoreGlobalVarCallBack += GetProcessImportIgnoreGlobalVarCallBackInfo;
		CSevObjectBase.OnProcessImportInterfaceFileCallBack += GetProcessImportInterfaceFileCallBackInfo;
		CSevObjectBase.OnProcessImportProgressCallBack += GetProcessImportProgressCallBackInfo;
		CSevObjectBase.OnProcessExecuteStatusCallBack += GetProcessExecuteStatusCallBack;
		CSevObjectBase.OnModuleStopRunProcessStatusCallBack += GetProcessStopRunStatusCallBack;
		CSevObjectBase.OnModuleStartContinuouslyProcessStatusCallBack += GetPorcessContinuouslyProcessStatusCallBack;
	}

	private void GetProcessExecuteStatusCallBack(ImvsSdkDefine.IMVS_PROC_CONTIEXECUTE_INFO_LIST processStatusInfo)
	{
		OnProcessExecuteStatusCallBack?.Invoke(processStatusInfo);
	}

	private void GetProcessExportBeginCallBackInfo(ImvsSdkDefine.IMVS_EXPORT_PROCESS_BEGIN_INFO processExportBeginInfo)
	{
		OnProcessExportBeginCallBack?.Invoke(processExportBeginInfo);
	}

	private void GetProcessExportProgressCallBackInfo(ImvsSdkDefine.IMVS_EXPORT_PROCESS_PROGRESS_INFO processExportProgressInfo)
	{
		OnProcessExportProgressCallBack?.Invoke(processExportProgressInfo);
	}

	private void GetProcessExportEndCallBackInfo(ImvsSdkDefine.IMVS_EXPORT_PROCESS_END_INFO processExportEndInfo)
	{
		OnProcessExportEndCallBack?.Invoke(processExportEndInfo);
	}

	private void GetProcessImportBeginCallBackInfo(ImvsSdkDefine.IMVS_IMPORT_PROCESS_BEGIN_INFO processImportBeginInfo)
	{
		OnProcessImportBeginCallBack?.Invoke(processImportBeginInfo);
	}

	private void GetProcessImportEndCallBackInfo(ImvsSdkDefine.IMVS_IMPORT_PROCESS_END_INFO processImportEndInfo)
	{
		OnProcessImportEndCallBack?.Invoke(processImportEndInfo);
		mImportProcInfo = default;
		mImportProcInfo.nProcID = processImportEndInfo.nProcessId;
		mImportProcInfo.strProcName = processImportEndInfo.strProcessName;
		mnImportPrcErrorCode = processImportEndInfo.nErrorCode;
		int num = (int)(processImportEndInfo.nProcessId - 10000);
		if (num >= 0 && num < 1000)
		{
			mProcedureNormalFlag[num] = 1u;
		}
		mWaitImportProcessFlag = true;
	}

	private void GetProcessImportGuidCallBackInfo(ImvsSdkDefine.IMVS_IMPORT_PROCESS_MODULE_ID_INFO_LIST processImportGuidInfoList)
	{
		OnProcessImportGuidCallBack?.Invoke(processImportGuidInfoList);
	}

	private void GetProcessImportIgnoreGlobalVarCallBackInfo(ImvsSdkDefine.IMVS_IMPORT_PROCESS_IGNOREGLOBALVAR_INFO processImportIgnoreGlobalVarInfo)
	{
		OnProcessImportIgnoreGlobalVarCallBack?.Invoke(processImportIgnoreGlobalVarInfo);
	}

	private void GetProcessImportInterfaceFileCallBackInfo(ImvsSdkDefine.IMVS_PROCESS_IMPORT_INTERFACE_FILE_INFO processImportInterfaceFileInfo)
	{
		OnProcessImportInterfaceFileCallBack?.Invoke(processImportInterfaceFileInfo);
	}

	private void GetProcessImportProgressCallBackInfo(ImvsSdkDefine.IMVS_IMPORT_PROCESS_PROGRESS_INFO processImportProgressInfo)
	{
		OnProcessImportProgressCallBack?.Invoke(processImportProgressInfo);
	}

	private void GetDataStatusCallBackInfo(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS statusInfo)
	{
		throw new NotImplementedException();
	}

	public ImvsSdkDefine.IMVS_SYNC_IMPORT_PROCESS_INFO? SyncImportProcess(string strPath, string strPassword, bool bIsOverrideGlobal, uint nIdAllocateWay)
	{
		mImportProcInfo = default;
		int num = -536870657;
		uint nIsIgnoreGlobal = 1u;
		if (bIsOverrideGlobal)
		{
			nIsIgnoreGlobal = 0u;
		}
		mnImportPrcErrorCode = 0;
		mWaitImportProcessFlag = false;
		num = ServerSDKAPI.IMVS_ImportProcess(CSevObjectBase.mhandle, strPath, strPassword, nIsIgnoreGlobal, nIdAllocateWay);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		SyncWaitor.Wait(ref mWaitImportProcessFlag);
		if (mnImportPrcErrorCode != 0)
		{
			SevCoreException ex2 = new SevCoreException(mnImportPrcErrorCode);
			throw ex2;
		}
		return mImportProcInfo;
	}

	public ImvsSdkDefine.IMVS_PROCESS_INFO SyncAddOneProcess(string strDisplayName)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_PROCESS_INFO stPrcInfo = default;
		num = ServerSDKAPI.IMVS_AddOneProcess(CSevObjectBase.mhandle, strDisplayName, ref stPrcInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return stPrcInfo;
	}

	public void DeleteOneProcess(uint nProcessId)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_DeleteOneProcess(CSevObjectBase.mhandle, nProcessId);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetProcessName(uint nProcessID, string strProcName)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetProcName(CSevObjectBase.mhandle, nProcessID, strProcName);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SyncExecuteOnce(uint nProcessID, string strCommand = null, bool bIsWait = true, bool bIsRespondToUI = true)
	{
		int num = -536870657;
		int num2 = (int)(nProcessID - 10000);
		if (num2 < 0 || num2 >= 1000)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		mProcessRunFlag[num2] = false;
		num = ServerSDKAPI.IMVS_ExecuteOnce_V30(CSevObjectBase.mhandle, nProcessID, strCommand);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (bIsWait)
		{
			SyncWaitor.PrecisionWait(ref mProcessRunFlag[num2], bIsRespondToUI);
		}
	}

	public void ExecuteOnceEX(uint nProcessID, string strCommand, ref uint nExecuteCount)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_ExecuteOnceEX_V30(CSevObjectBase.mhandle, nProcessID, strCommand, ref nExecuteCount);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SyncExecuteOnceP2P(uint nProcessID, uint nTimeout, bool bIsRespondToUI)
	{
		int num = -536870657;
		int num2 = (int)(nProcessID - 10000);
		if (num2 < 0 || num2 >= 1000)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		uint num3 = mProcessRunP2PIndex;
		mProcessRunP2PIndex++;
		if (mProcessRunP2PIndex >= 1024)
		{
			mProcessRunP2PIndex = 0u;
		}
		mProcessRunP2PFlag[num3] = false;
		NumOfRunP2PFlag++;
		num = ServerSDKAPI.IMVS_ExecuteOnce_V30(CSevObjectBase.mhandle, nProcessID, num3.ToString(), bIsP2P: true);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		SyncWaitor.PrecisionWait(mProcessRunP2PFlag, num3, nTimeout, bIsRespondToUI);
		NumOfRunP2PFlag--;
	}

	public void SyncExecuteOnceEX(uint nProcessID, string strCommand, ref uint nExecuteCount, bool bIsWait = true, bool bIsRespondToUI = true)
	{
		int num = -536870657;
		int num2 = (int)(nProcessID - 10000);
		if (num2 < 0 || num2 >= 1000)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		mProcessRunFlag[num2] = false;
		num = ServerSDKAPI.IMVS_PF_ExecuteOnceEX_V30(CSevObjectBase.mhandle, nProcessID, strCommand, ref nExecuteCount);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (bIsWait)
		{
			SyncWaitor.PrecisionWait(ref mProcessRunFlag[num2], bIsRespondToUI);
		}
	}

	public void SyncExecuteOnceGetEx(uint nProcessID)
	{
		int num = -536870657;
		int num2 = (int)(nProcessID - 10000);
		if (num2 < 0 || num2 >= 1000)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		mProcessRunFlag[num2] = false;
		num = ServerSDKAPI.IMVS_ExecuteOnce_V30(CSevObjectBase.mhandle, nProcessID);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		SyncWaitor.SyncWait(ref mProcessRunFlag[num2]);
	}

	public void ExecuteOnce(uint nProcessID)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExecuteOnce_V30(CSevObjectBase.mhandle, nProcessID);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void ContinousRunStart(uint nProcessID)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ContinousRunStart_V30(CSevObjectBase.mhandle, nProcessID);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void RefreshUIStopExecute(uint nProcessID)
	{
		bool isStopEnd = false;
		Task.Run(() =>
		{
			ServerSDKManager.serverSDKManager.mProcessManager.StopExecute(nProcessID);
			isStopEnd = true;
		});
		SyncWaitor.Wait(ref isStopEnd);
	}

	public void StopExecute(uint nProcessID)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_StopExecute_V30(CSevObjectBase.mhandle, nProcessID, 3u);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetContinousRunInterval(uint nProcessID, uint nMilliSecond)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetContinousRunInterval_V30(CSevObjectBase.mhandle, nProcessID, nMilliSecond);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
	}

	public void GetContinousRunInterval(uint nProcessID, ref uint nMilliSecond)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetProcContinousRunInterval(CSevObjectBase.mhandle, nProcessID, ref nMilliSecond);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO_LIST? GetModuleListInProcess(uint nProcessID)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST
		{
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[2064]
		};
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
		if (intPtr != IntPtr.Zero)
		{
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: false);
			num = ServerSDKAPI.IMVS_GetModuleListInProcess(CSevObjectBase.mhandle, nProcessID, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				SevCoreException ex = new SevCoreException(num);
				if (num != -536870142)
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

	public ImvsSdkDefine.IMVS_NODE_TREE_INFO? GetFirstLayerModuleTree(uint nObjectID, uint nObjectType)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_NODE_TREE_INFO structure = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_NODE_TREE_INFO)));
		if (intPtr != IntPtr.Zero)
		{
			num = ServerSDKAPI.IMVS_GetFirstLayerModuleTree(CSevObjectBase.mhandle, nObjectID, nObjectType, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				SevCoreException ex = new SevCoreException(num);
				throw ex;
			}
			ExternalCallHelper.PtrToStructure(intPtr, ref structure);
			return structure;
		}
		return null;
	}

	public ImvsSdkDefine.IMVS_NODE_TREE_INFO? GetFirstLayerModuleTreeEx(uint nObjectID)
	{
		int num = -536870657;
		uint nObjectType = 0u;
		if (nObjectID >= 10000 && nObjectID <= 10999)
		{
			nObjectType = 1u;
		}
		else if ((nObjectID >= 21000 && nObjectID <= 21999) || (nObjectID >= 101000 && nObjectID <= 105999))
		{
			nObjectType = 20u;
		}
		ImvsSdkDefine.IMVS_NODE_TREE_INFO structure = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_NODE_TREE_INFO)));
		if (intPtr != IntPtr.Zero)
		{
			num = ServerSDKAPI.IMVS_GetFirstLayerModuleTree(CSevObjectBase.mhandle, nObjectID, nObjectType, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				SevCoreException ex = new SevCoreException(num);
				throw ex;
			}
			ExternalCallHelper.PtrToStructure(intPtr, ref structure);
			return structure;
		}
		return null;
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

	public ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST? QueryModuleRunningState(uint[] nModuleId)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId = default;
		ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX structure = default;
		IntPtr pQueryModuStaInfoList = IntPtr.Zero;
		pastModuleId.anModuleId = new uint[2064];
		Array.Copy(nModuleId, pastModuleId.anModuleId, nModuleId.Length);
		pastModuleId.nNum = nModuleId.Length;
		num = ServerSDKAPI.IMVS_QueryModuleRunningState(CSevObjectBase.mhandle, ref pastModuleId, ref pQueryModuStaInfoList);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		if (pQueryModuStaInfoList != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pQueryModuStaInfoList, ref structure);
			ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST value = new ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST(structure);
			num = ServerSDKAPI.IMVS_ReleaseDynamicMemory(CSevObjectBase.mhandle, ImvsSdkDefine.IMVS_RELEASE_MEMORY_TYPE.RELEASE_MEMORY_STRUCT_MODU_STATUS_INFO_LIST, pQueryModuStaInfoList);
			if (num != 0)
			{
				SevCoreException ex2 = new SevCoreException(num);
				throw ex2;
			}
			pQueryModuStaInfoList = IntPtr.Zero;
			return value;
		}
		return null;
	}

	private void GetProcessRegisterCallBackInfo(ImvsSdkDefine.IMVS_PROCESS_INFO processInfo)
	{
		OnProcessRegisterCallBack?.Invoke(processInfo);
	}

	private void GetWorkStatusCallBackInfo(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS workStatuInfo)
	{
		if (workStatuInfo.nWorkStatus == 0)
		{
			int num = (int)(workStatuInfo.nProcessID - 10000);
			if (num >= 0 && num < 1000)
			{
				mProcedureNormalFlag[num] = workStatuInfo.nIsExecuteNormal;
				mProcessRunFlag[num] = true;
				if (NumOfRunP2PFlag != 0)
				{
					uint result = 0u;
					string s = Encoding.Default.GetString(workStatuInfo.strReCommand);
					if (uint.TryParse(s, out result) && result < 1024)
					{
						mProcessRunP2PFlag[result] = true;
					}
				}
			}
		}
		OnWorkStatusCallBack?.Invoke(workStatuInfo);
	}

	private void GetProcessImportUiDataCallBackInfo(ImvsSdkDefine.IMVS_IMPORT_PROCESS_GET_UIDATA_INFO processImportUiDataInfo)
	{
		OnProcessImportUiDataCallBack?.Invoke(processImportUiDataInfo);
	}

	public void SetProcRunParam(uint nProcessID, uint nStopAction)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetProcRunParam(CSevObjectBase.mhandle, nProcessID, nStopAction);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void GetProcRunParam(uint nProcessID, ref uint nStopAction)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetProcRunParam(CSevObjectBase.mhandle, nProcessID, ref nStopAction);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void ShieldProcess(uint nProcessID, uint nShieldFlag)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ShieldProcess(CSevObjectBase.mhandle, nProcessID, nShieldFlag);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void GetProcedureShieldGlobalCtrl(uint nProcessID, ref uint nShieldFlag)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetProcedureShieldGlobalCtrl(CSevObjectBase.mhandle, nProcessID, ref nShieldFlag);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void GetAllProcedureShieldState(ref uint nShieldFlag)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetAllProcedureShieldState(CSevObjectBase.mhandle, ref nShieldFlag);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetProcedureWaitTime(uint nProcessID, uint nWaitTime)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetProcedureWaitTime(CSevObjectBase.mhandle, nProcessID, nWaitTime);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public uint GetProcedureWaitTime(uint nProcessID)
	{
		uint nWaitTime = 0u;
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetProcedureWaitTime(CSevObjectBase.mhandle, nProcessID, ref nWaitTime);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return nWaitTime;
	}

	/// <summary>
	/// 通知流程更改输入输出
	/// </summary>
	/// <param name="stPrcIOInfoList"></param>
	public void SetGroupIO(ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST stPrcIOInfoList)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetProcedureIO(CSevObjectBase.mhandle, stPrcIOInfoList);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public string GetPrcVersion(string strPath, string strPassWord)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo = default;
		num = ServerSDKAPI.IMVS_GetPrcVersion(CSevObjectBase.mhandle, strPath, strPassWord, ref pstVersionInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return pstVersionInfo.strCurrentVesionInfo;
	}

	private void GetProcessStopRunStatusCallBack(ImvsSdkDefine.IMVS_STATUS_PROCESS_STOP_INFO statusInfo)
	{
		OnModuleStopRunProcessStatusCallBack?.Invoke(statusInfo);
	}

	private void GetPorcessContinuouslyProcessStatusCallBack(ImvsSdkDefine.IMVS_STATUS_PROCESS_START_CONTINUOUSLY_INFO statusInfo)
	{
		OnModuleStartContinuouslyProcessStatusCallBack?.Invoke(statusInfo);
	}

	public int AddContainerRelateModule(ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo)
	{
		int num = -536870657;
		return ServerSDKAPI.AddContainerRelateModule(CSevObjectBase.mhandle, ref pstRelateModuleInfo);
	}

	public int GetContainerRelateModule(ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo)
	{
		int num = -536870657;
		return ServerSDKAPI.GetContainerRelateModuleInfo(CSevObjectBase.mhandle, ref pstRelateModuleInfo);
	}
}
