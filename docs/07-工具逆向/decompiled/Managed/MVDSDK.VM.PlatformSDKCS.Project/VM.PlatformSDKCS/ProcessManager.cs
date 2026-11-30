using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Apps.Log;
using Hik.Util;
using HikExternalCall.Common;

namespace VM.PlatformSDKCS;

public class ProcessManager
{
	private bool[] mProcessRunFlag;

	private const int MaxRunP2PFlagNum = 1024;

	private bool[] mProcessRunP2PFlag = new bool[1024];

	private uint mProcessRunP2PIndex;

	private uint NumOfRunP2PFlag;

	private static List<uint> mSolProcStateList = new List<uint>();

	private bool mWaitImportProcessFlag;

	private int mnImportPrcErrorCode;

	private ImvsSdkDefine.IMVS_SYNC_IMPORT_PROCESS_INFO mImportProcInfo;

	private bool mbIsStart;

	public event ProcessRegisterCallBack OnProcessRegisterCallBack;

	public event WorkStatusCallBack OnWorkStatusCallBack;

	public event ProcessImportUiDataCallBack OnProcessImportUiDataCallBack;

	public event ProcessExportBeginCallBack OnProcessExportBeginCallBack;

	public event ProcessExportProgressCallBack OnProcessExportProgressCallBack;

	public event ProcessExportEndCallBack OnProcessExportEndCallBack;

	public event ProcessImportBeginCallBack OnProcessImportBeginCallBack;

	public event ProcessImportProgressCallBack OnProcessImportProgressCallBack;

	public event ProcessImportEndCallBack OnProcessImportEndCallBack;

	public event ProcessImportGuidCallBack OnProcessImportGuidCallBack;

	public event ProcessImportInterfaceFileCallBack OnProcessImportInterfaceFileCallBack;

	public event ProcessImportIgnoreGlobalVarCallBack OnProcessImportIgnoreGlobalVarCallBack;

	public event ProcessExecuteStatusCallBack OnProcessExecuteStatusCallBack;

	public event ModuleStopRunProcessStatusCallBack OnModuleStopRunProcessStatusCallBack;

	public event ModuleStartContinuouslyProcessStatusCallBack OnModuleStartContinuouslyProcessStatusCallBack;

	public ProcessManager()
	{
		mProcessRunFlag = new bool[1000];
		mSolProcStateList = new List<uint>();
		CVmObjectBase.OnProcessRegisterCallBack += GetProcessRegisterCallBackInfo;
		CVmObjectBase.OnWorkStatusCallBack += GetWorkStatusCallBackInfo;
		CVmObjectBase.OnProcessImportUiDataCallBack += GetProcessImportUiDataCallBackInfo;
		CVmObjectBase.OnProcessExportBeginCallBack += GetProcessExportBeginCallBackInfo;
		CVmObjectBase.OnProcessExportProgressCallBack += GetProcessExportProgressCallBackInfo;
		CVmObjectBase.OnProcessExportEndCallBack += GetProcessExportEndCallBackInfo;
		CVmObjectBase.OnProcessImportBeginCallBack += GetProcessImportBeginCallBackInfo;
		CVmObjectBase.OnProcessImportEndCallBack += GetProcessImportEndCallBackInfo;
		CVmObjectBase.OnProcessImportGuidCallBack += GetProcessImportGuidCallBackInfo;
		CVmObjectBase.OnProcessImportIgnoreGlobalVarCallBack += GetProcessImportIgnoreGlobalVarCallBackInfo;
		CVmObjectBase.OnProcessImportInterfaceFileCallBack += GetProcessImportInterfaceFileCallBackInfo;
		CVmObjectBase.OnProcessImportProgressCallBack += GetProcessImportProgressCallBackInfo;
		CVmObjectBase.OnProcessExecuteStatusCallBack += GetProcessExecuteStatusCallBack;
		CVmObjectBase.OnModuleStopRunProcessStatusCallBack += GetProcessStopRunStatusCallBack;
		CVmObjectBase.OnModuleStartContinuouslyProcessStatusCallBack += GetPorcessContinuouslyProcessStatusCallBack;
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
		num = ServerSDKAPI.IMVS_ImportProcess(CVmObjectBase.mhandle, strPath, strPassword, nIsIgnoreGlobal, nIdAllocateWay);
		if (num != 0)
		{
			throw new VmException(num);
		}
		SyncWaitor.Wait(ref mWaitImportProcessFlag);
		if (mnImportPrcErrorCode != 0)
		{
			throw new VmException(mnImportPrcErrorCode);
		}
		return mImportProcInfo;
	}

	public ImvsSdkDefine.IMVS_PROCESS_INFO SyncAddOneProcess(string strDisplayName)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_PROCESS_INFO stPrcInfo = default;
		num = ServerSDKAPI.IMVS_AddOneProcess(CVmObjectBase.mhandle, strDisplayName, ref stPrcInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return stPrcInfo;
	}

	public void DeleteOneProcess(uint nProcessId)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_DeleteOneProcess(CVmObjectBase.mhandle, nProcessId);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetProcessName(uint nProcessID, string strProcName)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetProcName(CVmObjectBase.mhandle, nProcessID, strProcName);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SyncExecuteOnce(uint nProcessID, string strCommand = null, bool bIsWait = true)
	{
		int num = -536870657;
		int num2 = (int)(nProcessID - 10000);
		if (num2 < 0 || num2 > 1000)
		{
			throw new VmException(-536870911);
		}
		mProcessRunFlag[num2] = false;
		num = ServerSDKAPI.IMVS_ExecuteOnce_V30(CVmObjectBase.mhandle, nProcessID, strCommand);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (bIsWait)
		{
			SyncWaitor.Wait(ref mProcessRunFlag[num2]);
		}
	}

	public void ExecuteOnceEX(uint nProcessID, string strCommand, ref uint nExecuteCount)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_ExecuteOnceEX_V30(CVmObjectBase.mhandle, nProcessID, strCommand, ref nExecuteCount);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SyncExecuteOnceP2P(uint nProcessID, uint nTimeout)
	{
		int num = -536870657;
		int num2 = (int)(nProcessID - 10000);
		if (num2 < 0 || num2 > 1000)
		{
			throw new VmException(-536870911);
		}
		uint num3 = mProcessRunP2PIndex;
		mProcessRunP2PIndex++;
		if (mProcessRunP2PIndex >= 1024)
		{
			mProcessRunP2PIndex = 0u;
		}
		mProcessRunP2PFlag[num3] = false;
		NumOfRunP2PFlag++;
		num = ServerSDKAPI.IMVS_ExecuteOnce_V30(CVmObjectBase.mhandle, nProcessID, num3.ToString(), bIsP2P: true);
		if (num != 0)
		{
			throw new VmException(num);
		}
		SyncWaitor.Wait(mProcessRunP2PFlag, num3, nTimeout);
		NumOfRunP2PFlag--;
	}

	public void SyncExecuteOnceEX(uint nProcessID, string strCommand, ref uint nExecuteCount, bool bIsWait = true)
	{
		int num = -536870657;
		int num2 = (int)(nProcessID - 10000);
		if (num2 < 0 || num2 > 1000)
		{
			throw new VmException(-536870911);
		}
		mProcessRunFlag[num2] = false;
		num = ServerSDKAPI.IMVS_PF_ExecuteOnceEX_V30(CVmObjectBase.mhandle, nProcessID, strCommand, ref nExecuteCount);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (bIsWait)
		{
			SyncWaitor.Wait(ref mProcessRunFlag[num2]);
		}
	}

	public void SyncExecuteOnceGetEx(uint nProcessID)
	{
		int num = -536870657;
		int num2 = (int)(nProcessID - 10000);
		if (num2 < 0 || num2 > 1000)
		{
			throw new VmException(-536870911);
		}
		mProcessRunFlag[num2] = false;
		num = ServerSDKAPI.IMVS_ExecuteOnce_V30(CVmObjectBase.mhandle, nProcessID);
		if (num != 0)
		{
			throw new VmException(num);
		}
		SyncWaitor.SyncWait(ref mProcessRunFlag[num2]);
	}

	public void ExecuteOnce(uint nProcessID)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExecuteOnce_V30(CVmObjectBase.mhandle, nProcessID);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void ContinousRunStart(uint nProcessID)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ContinousRunStart_V30(CVmObjectBase.mhandle, nProcessID);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void StopExecute(uint nProcessID)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_StopExecute_V30(CVmObjectBase.mhandle, nProcessID, 3u);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetContinousRunInterval(uint nProcessID, uint nMilliSecond)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetContinousRunInterval_V30(CVmObjectBase.mhandle, nProcessID, nMilliSecond);
		if (num != 0)
		{
			throw new VmException(num);
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
	}

	public void GetContinousRunInterval(uint nProcessID, ref uint nMilliSecond)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetProcContinousRunInterval(CVmObjectBase.mhandle, nProcessID, ref nMilliSecond);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO_LIST? GetModuleListInProcess(uint nProcessID)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST
		{
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[1024]
		};
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf((object)structure));
		if (intPtr != IntPtr.Zero)
		{
			Marshal.StructureToPtr((object)structure, intPtr, false);
			num = ServerSDKAPI.IMVS_GetModuleListInProcess(CVmObjectBase.mhandle, nProcessID, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				VmException ex = new VmException(num);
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

	public ImvsSdkDefine.IMVS_NODE_TREE_INFO? GetFirstLayerModuleTree(uint nObjectID, uint nObjectType)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_NODE_TREE_INFO structure = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_NODE_TREE_INFO)));
		if (intPtr != IntPtr.Zero)
		{
			num = ServerSDKAPI.IMVS_GetFirstLayerModuleTree(CVmObjectBase.mhandle, nObjectID, nObjectType, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				throw new VmException(num);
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
			num = ServerSDKAPI.IMVS_GetFirstLayerModuleTree(CVmObjectBase.mhandle, nObjectID, nObjectType, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				throw new VmException(num);
			}
			ExternalCallHelper.PtrToStructure(intPtr, ref structure);
			return structure;
		}
		return null;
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

	private void GetProcessRegisterCallBackInfo(ImvsSdkDefine.IMVS_PROCESS_INFO processInfo)
	{
		OnProcessRegisterCallBack?.Invoke(processInfo);
	}

	private void GetWorkStatusCallBackInfo(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS workStatuInfo)
	{
		if (workStatuInfo.nWorkStatus != 0)
		{
			mbIsStart = true;
			if (!mSolProcStateList.Contains(workStatuInfo.nProcessID))
			{
				mSolProcStateList.Add(workStatuInfo.nProcessID);
			}
		}
		else if (mbIsStart && mSolProcStateList.Contains(workStatuInfo.nProcessID))
		{
			try
			{
				mSolProcStateList.Remove(workStatuInfo.nProcessID);
			}
			catch (Exception ex)
			{
				LogHelper.Error("mSolProcStateList.Remove(" + workStatuInfo.nProcessID + ") throw Exception: " + ex.Message + ", StackTrace: " + ex.StackTrace);
				if (mSolProcStateList.Contains(workStatuInfo.nProcessID))
				{
					LogHelper.Error("mSolProcStateList Contains ProcessID: " + workStatuInfo.nProcessID);
				}
			}
			int num = (int)(workStatuInfo.nProcessID - 10000);
			if (num >= 0 && num < 1000)
			{
				mProcessRunFlag[num] = true;
				if (NumOfRunP2PFlag != 0)
				{
					uint result = 0u;
					if (uint.TryParse(Encoding.Default.GetString(workStatuInfo.strReCommand), out result) && result < 1024)
					{
						mProcessRunP2PFlag[result] = true;
					}
				}
			}
			if (mSolProcStateList.Count == 0)
			{
				mbIsStart = false;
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
		num = ServerSDKAPI.IMVS_SetProcRunParam(CVmObjectBase.mhandle, nProcessID, nStopAction);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GetProcRunParam(uint nProcessID, ref uint nStopAction)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetProcRunParam(CVmObjectBase.mhandle, nProcessID, ref nStopAction);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void ShieldProcess(uint nProcessID, uint nShieldFlag)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ShieldProcess(CVmObjectBase.mhandle, nProcessID, nShieldFlag);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GetProcedureShieldGlobalCtrl(uint nProcessID, ref uint nShieldFlag)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetProcedureShieldGlobalCtrl(CVmObjectBase.mhandle, nProcessID, ref nShieldFlag);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GetAllProcedureShieldState(ref uint nShieldFlag)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetAllProcedureShieldState(CVmObjectBase.mhandle, ref nShieldFlag);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetProcedureWaitTime(uint nProcessID, uint nWaitTime)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetProcedureWaitTime(CVmObjectBase.mhandle, nProcessID, nWaitTime);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public uint GetProcedureWaitTime(uint nProcessID)
	{
		uint nWaitTime = 0u;
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetProcedureWaitTime(CVmObjectBase.mhandle, nProcessID, ref nWaitTime);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return nWaitTime;
	}

	public void SetGroupIO(ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST stPrcIOInfoList)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetProcedureIO(CVmObjectBase.mhandle, stPrcIOInfoList);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public string GetPrcVersion(string strPath, string strPassWord)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo = default;
		num = ServerSDKAPI.IMVS_GetPrcVersion(CVmObjectBase.mhandle, strPath, strPassWord, ref pstVersionInfo);
		if (num != 0)
		{
			throw new VmException(num);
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
}
