using System;
using System.Runtime.InteropServices;
using System.Threading;
using Apps.Log;
using Hik.Util;
using HikExternalCall.Common;

namespace VM.PlatformSDKCS;

public class ModuleManager
{
	public enum ParamTypeEnum
	{
		IntType = 1,
		FloatType,
		StringType,
		ImageType,
		ChunkType,
		ByteType
	}

	private AutoResetEvent mWaitModuRegisterEvent = new AutoResetEvent(initialState: false);

	private AutoResetEvent mWaitMoveToGroupEvent = new AutoResetEvent(initialState: false);

	private bool[] mModuSelfExecuteFlag;

	private bool[] mComGroupSelfExecuteFlag;

	private bool[] mSinGroupSelfExecuteFlag;

	private bool[] mSinModuleSelfExecuteFlag;

	private bool[] mProcSelfExecuteFlag;

	private uint mSelfExecuteId;

	private static readonly object lockObj = new object();

	public bool ParamSeted { get; set; }

	public event ModuleRegisterCallBack OnModuleRegisterCallBack;

	public event ModuleResultExDataCallBack OnModuleResultCallBack;

	public event GroupExportBeginCallBack OnExportGroupBeginCallBack;

	public event GroupExportProcessCallBack OnExportGroupProcessCallBack;

	public event GroupExportEndCallBack OnExportGroupEndCallBack;

	public event GroupImportBeginCallBack OnImportGroupBeginCallBack;

	public event GroupImportProcessCallBack OnImportGroupProcessCallBack;

	public event GroupImportEndCallBack OnImportGroupEndCallBack;

	public event GroupImportGuidCallBack OnImportGroupGuidCallBack;

	public event GroupImportInterfaceFileCallBack OnImportGroupInterfaceFileCallBack;

	public event GroupImportUiDataCallBack OnImportGroupUiDataCallBack;

	public event ReportModuleStatusCallBack OnReportModuleStatusCallBack;

	public ModuleManager()
	{
		CVmObjectBase.OnModuleRegisterCallBack += GetModuleRegisterCallBackInfo;
		CVmObjectBase.OnModuleResultExCallBack += GetModuleResultCallBack;
		CVmObjectBase.OnGroupExportBeginCallBack += GetGroupExportBeginCallBack;
		CVmObjectBase.OnGroupExportProcessCallBack += GetGroupExportProcessCallBack;
		CVmObjectBase.OnGroupExportEndCallBack += GetGroupExportEndCallBack;
		CVmObjectBase.OnGroupImportBeginCallBack += GetGroupImportBeginCallBack;
		CVmObjectBase.OnGroupImportProcessCallBack += GetGroupImportProgressCallBack;
		CVmObjectBase.OnGroupImportEndCallBack += GetGroupImportEndCallBack;
		CVmObjectBase.OnGroupImportGuidCallBack += GetGroupImportGuidCallBack;
		CVmObjectBase.OnGroupImportInterfaceFileCallBack += GetGroupImportInterfaceFileCallBack;
		CVmObjectBase.OnGroupImportUiDataCallBack += GetGroupImportUiDataCallBackInfo;
		CVmObjectBase.OnReportModuleStatusCallBack += GetReportModuleStatusCallBackInfo;
		mModuSelfExecuteFlag = new bool[1024];
		mComGroupSelfExecuteFlag = new bool[1024];
		mSinGroupSelfExecuteFlag = new bool[1024];
		mSinModuleSelfExecuteFlag = new bool[1024];
		mProcSelfExecuteFlag = new bool[1024];
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO SyncAddOneModule(ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO stSyncAddModuInput)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo = default;
		num = ServerSDKAPI.IMVS_AddOneModule(CVmObjectBase.mhandle, ref stSyncAddModuInput, ref pstModuleInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return pstModuleInfo;
	}

	public void CloseOneModule(uint nModuleId)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_CloseOneModule(CVmObjectBase.mhandle, nModuleId);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void ConnectOneModule(uint nPreModuleId, uint nNextModuleId)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ConnectOneModule(CVmObjectBase.mhandle, nPreModuleId, nNextModuleId);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void DisConnectOneModule(uint nPreModuleId, uint nNextModuleId)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_DisConnectOneModule(CVmObjectBase.mhandle, nPreModuleId, nNextModuleId);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SubscribeResult(ImvsSdkDefine.IMVS_SUBSCRIBE_BASIC_INFO stSubInfo, ImvsSdkDefine.IMVS_PUBLISH_BASIC_INFO stPubInfo)
	{
		int num = -536870657;
		IntPtr subscribeResult = GetSubscribeResult(stSubInfo, stPubInfo);
		num = ServerSDKAPI.IMVS_SubscribeResultEx(CVmObjectBase.mhandle, subscribeResult);
		if (IntPtr.Zero != subscribeResult)
		{
			Marshal.FreeHGlobal(subscribeResult);
			subscribeResult = IntPtr.Zero;
		}
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void UnSubscribeResult(ImvsSdkDefine.IMVS_SUBSCRIBE_BASIC_INFO stSubInfo, ImvsSdkDefine.IMVS_PUBLISH_BASIC_INFO stPubInfo)
	{
		int num = -536870657;
		IntPtr subscribeResult = GetSubscribeResult(stSubInfo, stPubInfo);
		num = ServerSDKAPI.IMVS_UnSubscribeResultEx(CVmObjectBase.mhandle, subscribeResult);
		if (IntPtr.Zero != subscribeResult)
		{
			Marshal.FreeHGlobal(subscribeResult);
			subscribeResult = IntPtr.Zero;
		}
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	private static IntPtr GetSubscribeResult(ImvsSdkDefine.IMVS_SUBSCRIBE_BASIC_INFO stSubInfo, ImvsSdkDefine.IMVS_PUBLISH_BASIC_INFO stPubInfo)
	{
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO iMVS_SUBSCRIBE_INFO = new ImvsSdkDefine.IMVS_SUBSCRIBE_INFO
		{
			nSubModuleID = stSubInfo.nSubModuleID,
			strSubInput = StringUtil.UTF8GetFixLenBytes(stSubInfo.strParamName, 256),
			nPubModuleID = stPubInfo.nPubModuleID,
			strPubOutput = StringUtil.UTF8GetFixLenBytes(stPubInfo.strParamName, 256),
			nIsPubConstant = stPubInfo.nIsPubConstant,
			nIndexModuleID = stPubInfo.nIndexModuleID,
			strIndex = stPubInfo.strIndexContent,
			nIsIndexConstant = stPubInfo.nIsIndexConstant
		};
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_SUBSCRIBE_INFO)));
		Marshal.StructureToPtr((object)iMVS_SUBSCRIBE_INFO, intPtr, false);
		return intPtr;
	}

	public void SelfRun(uint nModuleId)
	{
		int num = ServerSDKAPI.IMVS_SelfExecuteOneModule(CVmObjectBase.mhandle, nModuleId);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SyncSelfRun(uint nModuleId)
	{
		mSelfExecuteId = nModuleId;
		uint num = nModuleId;
		bool flag = false;
		if (nModuleId <= 1024)
		{
			num = nModuleId;
			mModuSelfExecuteFlag[num] = false;
			flag = true;
		}
		if (nModuleId >= 10000 && nModuleId <= 10999)
		{
			num = nModuleId - 10000;
			mProcSelfExecuteFlag[num] = false;
			flag = true;
		}
		if (nModuleId >= 21000 && nModuleId <= 21999)
		{
			num = nModuleId - 21000;
			mComGroupSelfExecuteFlag[num] = false;
			flag = true;
		}
		if (nModuleId >= 101000 && nModuleId <= 105999)
		{
			num = nModuleId - 101000;
			mSinGroupSelfExecuteFlag[num] = false;
			flag = true;
		}
		if (nModuleId >= 110000 && nModuleId <= 119999)
		{
			num = nModuleId - 110000;
			mSinModuleSelfExecuteFlag[num] = false;
			flag = true;
		}
		if (!flag)
		{
			throw new VmException(-536870911);
		}
		int num2 = ServerSDKAPI.IMVS_SelfExecuteOneModule(CVmObjectBase.mhandle, nModuleId);
		if (num2 != 0)
		{
			throw new VmException(num2);
		}
		uint nModuleState = 0u;
		if (ServerSDKAPI.IMVS_GetModuleState(CVmObjectBase.mhandle, nModuleId, ref nModuleState) == 0 && nModuleState == 0)
		{
			throw new VmException(-536870905);
		}
		if (nModuleId <= 1024)
		{
			num = nModuleId;
			SyncWaitor.Wait(ref mModuSelfExecuteFlag[num]);
		}
		if (nModuleId >= 10000 && nModuleId <= 10999)
		{
			num = nModuleId - 10000;
			SyncWaitor.Wait(ref mProcSelfExecuteFlag[num]);
		}
		if (nModuleId >= 21000 && nModuleId <= 21999)
		{
			num = nModuleId - 21000;
			SyncWaitor.Wait(ref mComGroupSelfExecuteFlag[num]);
		}
		if (nModuleId >= 101000 && nModuleId <= 105999)
		{
			num = nModuleId - 101000;
			SyncWaitor.Wait(ref mSinGroupSelfExecuteFlag[num]);
		}
		if (nModuleId >= 110000 && nModuleId <= 119999)
		{
			num = nModuleId - 110000;
			SyncWaitor.Wait(ref mSinModuleSelfExecuteFlag[num]);
		}
	}

	public void SetModuDisplayName(uint nModuleID, string strDisplayName)
	{
		int num = ServerSDKAPI.IMVS_SetModuDisplayName(CVmObjectBase.mhandle, nModuleID, strDisplayName);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetDefaultParamList(uint nModuleID)
	{
		int num = ServerSDKAPI.IMVS_SetDefaultParamList(CVmObjectBase.mhandle, nModuleID);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void EnableModule(uint nModuleID, uint nEnableFlag)
	{
		int num = ServerSDKAPI.IMVS_EnableModule(CVmObjectBase.mhandle, nModuleID, nEnableFlag);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GetModuleState(uint nModuleID, ref uint nEnableFlag)
	{
		int num = ServerSDKAPI.IMVS_GetModuleState(CVmObjectBase.mhandle, nModuleID, ref nEnableFlag);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void ClearModuleHistoryResult(uint nModuleID)
	{
		int num = ServerSDKAPI.IMVS_ClearModuleHistoryResult(CVmObjectBase.mhandle, nModuleID);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	private void GetModuleRegisterCallBackInfo(ImvsSdkDefine.IMVS_MODULE_INFO moduleInfo)
	{
		OnModuleRegisterCallBack?.Invoke(moduleInfo);
	}

	public void GetModuleResultCallBack(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX moduleResInfo)
	{
		OnModuleResultCallBack?.Invoke(PreProData(moduleResInfo));
	}

	private void GetGroupExportBeginCallBack(ImvsSdkDefine.IMVS_EXPORT_GROUP_BEGIN_INFO exportGroupBeginInfo)
	{
		OnExportGroupBeginCallBack?.Invoke(exportGroupBeginInfo);
	}

	private void GetGroupExportEndCallBack(ImvsSdkDefine.IMVS_EXPORT_GROUP_END_INFO exportGroupEndInfo)
	{
		OnExportGroupEndCallBack?.Invoke(exportGroupEndInfo);
	}

	private void GetGroupExportProcessCallBack(ImvsSdkDefine.IMVS_EXPORT_GROUP_PROGRESS_INFO exportGroupProcessInfo)
	{
		OnExportGroupProcessCallBack?.Invoke(exportGroupProcessInfo);
	}

	private void GetGroupImportBeginCallBack(ImvsSdkDefine.IMVS_IMPORT_GROUP_BEGIN_INFO importGroupBeginInfo)
	{
		OnImportGroupBeginCallBack?.Invoke(importGroupBeginInfo);
	}

	private void GetGroupImportEndCallBack(ImvsSdkDefine.IMVS_IMPORT_GROUP_END_INFO importGroupEndInfo)
	{
		OnImportGroupEndCallBack?.Invoke(importGroupEndInfo);
	}

	private void GetGroupImportProgressCallBack(ImvsSdkDefine.IMVS_IMPORT_GROUP_PROGRESS_INFO groupImportProcessInfo)
	{
		OnImportGroupProcessCallBack?.Invoke(groupImportProcessInfo);
	}

	private void GetGroupImportGuidCallBack(ImvsSdkDefine.IMVS_GROUP_NEW_MODULEID_NAME_INFO_LIST groupImportGuidInfoList)
	{
		OnImportGroupGuidCallBack?.Invoke(groupImportGuidInfoList);
	}

	private void GetGroupImportInterfaceFileCallBack(ImvsSdkDefine.IMVS_GROUP_IMPORT_INTERFACE_FILE_INFO groupImportInterfaceFileInfo)
	{
		OnImportGroupInterfaceFileCallBack?.Invoke(groupImportInterfaceFileInfo);
	}

	private void GetGroupImportUiDataCallBackInfo(ImvsSdkDefine.IMVS_IMPORT_GROUP_GET_UIDATA_INFO groupImportUiDataInfo)
	{
		OnImportGroupUiDataCallBack?.Invoke(groupImportUiDataInfo);
	}

	private void GetReportModuleStatusCallBackInfo(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST reportModuleStatusInfo)
	{
		for (int i = 0; i < reportModuleStatusInfo.nNum; i++)
		{
			if (1 == reportModuleStatusInfo.pstModuleStatuInfo[i].bIsSelfRun)
			{
				uint nModuleID = reportModuleStatusInfo.pstModuleStatuInfo[i].nModuleID;
				uint num = nModuleID;
				if (nModuleID <= 1024)
				{
					num = nModuleID;
					mModuSelfExecuteFlag[num] = true;
				}
				if (nModuleID >= 10000 && nModuleID <= 10999)
				{
					num = nModuleID - 10000;
					mProcSelfExecuteFlag[num] = true;
				}
				if (nModuleID >= 21000 && nModuleID <= 21999)
				{
					num = nModuleID - 21000;
					mComGroupSelfExecuteFlag[num] = true;
				}
				if (nModuleID >= 101000 && nModuleID <= 105999)
				{
					num = nModuleID - 101000;
					mSinGroupSelfExecuteFlag[num] = true;
				}
				if (nModuleID >= 110000 && nModuleID <= 119999)
				{
					num = nModuleID - 110000;
					mSinModuleSelfExecuteFlag[num] = true;
				}
			}
		}
		OnReportModuleStatusCallBack?.Invoke(reportModuleStatusInfo);
	}

	private DateTime GetDateTime(long sec, int milliSec)
	{
		long ticks = sec * 10000000 + milliSec * 10000;
		TimeSpan value = new TimeSpan(ticks);
		return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1).Add(value));
	}

	public ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data PreProData(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX resultInfo)
	{
		ImvsSdkDefine.IMVS_MODULE_RESULT_RESERVED_INFO iMVS_MODULE_RESULT_RESERVED_INFO = default;
		iMVS_MODULE_RESULT_RESERVED_INFO = (ImvsSdkDefine.IMVS_MODULE_RESULT_RESERVED_INFO)Marshal.PtrToStructure(resultInfo.pstResultReservedInfo, typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_RESERVED_INFO));
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data resultInfoList = new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data
		{
			nStatus = resultInfo.nStatus,
			nErrorCode = resultInfo.nErrorCode,
			nCycleID = resultInfo.nCycleID,
			nModuleID = resultInfo.nModuleID,
			strPubAddress = resultInfo.strPubAddress,
			fModuleTime = resultInfo.fModuleTime,
			fAlgorithmTime = resultInfo.fAlgorithmTime,
			bInCycle = resultInfo.bInCycle,
			bIsSelfExecute = resultInfo.bIsSelfExecute,
			nExecuteCount = resultInfo.nExecuteCount,
			nResultNum = resultInfo.nResultNum,
			dtEndTime = GetDateTime(iMVS_MODULE_RESULT_RESERVED_INFO.nRstTime, iMVS_MODULE_RESULT_RESERVED_INFO.nMilliSec),
			pInfo = new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data[resultInfo.nResultNum]
		};
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX[] array = ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX>(resultInfo.pInfo, resultInfo.nResultNum);
		for (int i = 0; i < resultInfo.nResultNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX nativedata = array[i];
			resultInfoList.pInfo[i].strParamName = StringUtil.UTF8GetString(array[i].strParamName);
			NativeData2Data(nativedata, ref resultInfoList.pInfo[i], ref resultInfoList);
		}
		return resultInfoList;
	}

	public static Array GetValueFromServer(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data struResultInfo)
	{
		return struResultInfo.nParamType switch
		{
			1 => (Array)Array.ConvertAll(struResultInfo.pIntValue, (Converter<int, int?>)((int s) => s)), 
			2 => Array.ConvertAll(struResultInfo.pFloatValue, (Converter<float, float?>)((float s) => s)), 
			3 => struResultInfo.pStringValue, 
			4 => struResultInfo.pImageValue, 
			5 => struResultInfo.pChunkValue, 
			6 => struResultInfo.pByteValue, 
			_ => null, 
		};
	}

	private void LargeObject(ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX nativeData, ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data targetData, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data data, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data resultInfo)
	{
		if (targetData == null)
		{
			targetData = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
		}
		if (nativeData.nUseRealData == 0)
		{
			targetData.IsMemory = true;
			targetData.MemoryAddress = nativeData.strValue;
		}
		else
		{
			targetData.MemoryPtr = nativeData.pData;
			targetData.Size = (int)nativeData.nLen;
			targetData.FillData();
		}
	}

	private void NativeData2Data(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX nativedata, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data targeData, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data resultInfoList)
	{
		targeData.strParamName = StringUtil.UTF8GetString(nativedata.strParamName);
		targeData.nParamType = nativedata.nParamType;
		targeData.nValueNum = nativedata.nValueNum;
		targeData.nValueStatus = nativedata.nValueStatus;
		switch (targeData.nParamType)
		{
		case 1:
			if (nativedata.nValueStatus == 0)
			{
				int[] pIntValue = new int[1];
				targeData.pIntValue = pIntValue;
			}
			else
			{
				targeData.pIntValue = ExternalCallHelper.IntPtr2Ts<int>(nativedata.pIntValue, nativedata.nValueNum);
			}
			break;
		case 2:
			if (nativedata.nValueStatus == 0)
			{
				float[] pFloatValue = new float[1];
				targeData.pFloatValue = pFloatValue;
			}
			else
			{
				targeData.pFloatValue = ExternalCallHelper.IntPtr2Ts<float>(nativedata.pFloatValue, nativedata.nValueNum);
			}
			break;
		case 3:
		{
			if (nativedata.nValueStatus == 0)
			{
				ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array3 = new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[1];
				array3[0].strValue = "";
				targeData.pStringValue = array3;
				break;
			}
			ImvsSdkDefine.IMVS_MODULE_STRING_VALUE[] array4 = ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_STRING_VALUE>(nativedata.pStringValue, nativedata.nValueNum);
			targeData.pStringValue = new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[array4.Length];
			for (int k = 0; k < array4.Length; k++)
			{
				targeData.pStringValue[k].strValue = StringUtil.UTF8GetString(array4[k].strValue);
			}
			break;
		}
		case 4:
		{
			ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX[] array6 = ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX>(nativedata.pImageValue, nativedata.nValueNum);
			targeData.pImageValue = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[nativedata.nValueNum];
			for (int m = 0; m < nativedata.nValueNum; m++)
			{
				ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX nativeData2 = array6[m];
				targeData.pImageValue[m] = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
				LargeObject(nativeData2, targeData.pImageValue[m], ref targeData, ref resultInfoList);
			}
			break;
		}
		case 5:
		{
			ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX[] array5 = ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX>(nativedata.pChunkValue, nativedata.nValueNum);
			targeData.pChunkValue = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[nativedata.nValueNum];
			for (int l = 0; l < nativedata.nValueNum; l++)
			{
				ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX nativeData = array5[l];
				targeData.pChunkValue[l] = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
				LargeObject(nativeData, targeData.pChunkValue[l], ref targeData, ref resultInfoList);
			}
			break;
		}
		case 6:
		{
			ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX[] array = ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX>(nativedata.pByteValue, nativedata.nValueNum);
			targeData.pByteValue = new ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data[nativedata.nValueNum];
			for (int i = 0; i < nativedata.nValueNum; i++)
			{
				try
				{
					ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX iMVS_MODULE_BYTEDATA_VALUE_EX = array[i];
					byte[] array2 = new byte[iMVS_MODULE_BYTEDATA_VALUE_EX.nLen];
					Marshal.Copy(iMVS_MODULE_BYTEDATA_VALUE_EX.pData, array2, 0, array2.Length);
					string text = string.Empty;
					uint num = ((iMVS_MODULE_BYTEDATA_VALUE_EX.nLen > 4096) ? 4096u : iMVS_MODULE_BYTEDATA_VALUE_EX.nLen);
					for (int j = 0; j < num; j++)
					{
						text += array2[j].ToString("X2");
					}
					targeData.pByteValue[i].strValue = text;
				}
				catch (Exception)
				{
				}
			}
			break;
		}
		}
	}

	public void SetParamValue(uint nModuleId, string strParamName, string strParamValue, bool bThrowException = false)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetParamValue(CVmObjectBase.mhandle, nModuleId, strParamName, strParamValue);
		if (num != 0 && bThrowException)
		{
			throw new VmException(num);
		}
		LogHelper.Info($"设置参数:(ID){nModuleId} (参数名){strParamName} (参数值){strParamValue}");
		ParamSeted = true;
	}

	public void SetParamValueForImageSource(uint nModuleId, string strParamName, string strParamValue)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetParamValueForImageSource(CVmObjectBase.mhandle, nModuleId, strParamName, strParamValue);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GetParamValue(uint nModuleID, string strName, ref string strValue, bool bThrowException = false)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetParamValue(CVmObjectBase.mhandle, nModuleID, strName, ref strValue);
		if (num != 0 && bThrowException)
		{
			throw new VmException(num);
		}
	}

	public void SetUIParamValue(uint nObjectID, string strParamName, byte[] data, uint nRecvWaitTime = 10000u)
	{
		if (strParamName == "IsForbidden" && data != null)
		{
			uint nEnableFlag = ((!ExternalCallHelper.BytesToStruct<bool>(data, 0, data.Length)) ? 1u : 0u);
			EnableModule(nObjectID, nEnableFlag);
			return;
		}
		int num = -536870657;
		if (data != null && data.Length != 0)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(data.Length);
			Marshal.Copy(data, 0, intPtr, data.Length);
			num = ServerSDKAPI.IMVS_SetUIParamValue(CVmObjectBase.mhandle, nObjectID, strParamName, intPtr, (uint)data.Length, nRecvWaitTime);
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		else
		{
			try
			{
				DeleteUIParamValue(nObjectID, strParamName);
				num = 0;
			}
			catch (VmException ex)
			{
				num = ex.errorCode;
			}
		}
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public byte[] GetUIParamValueByKey(uint nObjectID, string strParamName)
	{
		int num = -536870657;
		IntPtr pData = IntPtr.Zero;
		uint nDataLen = 0u;
		byte[] array = null;
		lock (lockObj)
		{
			num = ServerSDKAPI.IMVS_GetUIParamValueByKey(CVmObjectBase.mhandle, nObjectID, strParamName, ref pData, ref nDataLen, 10000u);
			switch (num)
			{
			case -536870911:
				return null;
			default:
				throw new VmException(num);
			case 0:
				array = new byte[nDataLen];
				if (IntPtr.Zero != pData && array != null)
				{
					try
					{
						Marshal.Copy(pData, array, 0, (int)nDataLen);
					}
					catch (Exception)
					{
					}
				}
				break;
			}
		}
		return array;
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

	public ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO? GetModuleExportData(uint nModuleID, string strDisplayName, uint nWaitTime = 5u)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO structure = default;
		IntPtr pstModuExportData = IntPtr.Zero;
		num = ServerSDKAPI.IMVS_GetModuleExportData(CVmObjectBase.mhandle, nModuleID, strDisplayName, nWaitTime, ref pstModuExportData);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (pstModuExportData != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pstModuExportData, ref structure);
			return structure;
		}
		return null;
	}

	public ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO? GetExportMultiModuleData(ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleIdList, uint nWaitTime = 5u)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO structure = default;
		IntPtr pstModuExportData = IntPtr.Zero;
		num = ServerSDKAPI.IMVS_ExportMultiModuleData(CVmObjectBase.mhandle, ref stModuleIdList, nWaitTime, ref pstModuExportData);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (pstModuExportData != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pstModuExportData, ref structure);
			return structure;
		}
		return null;
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO ImportModuleDataEx(ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO stModuImportData)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo = default;
		num = ServerSDKAPI.IMVS_ImportModuleDataEx(CVmObjectBase.mhandle, stModuImportData, ref pstModuleInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return pstModuleInfo;
	}

	public ImvsSdkDefine.IMVS_IMPORT_RET_MODULE_INFO ImportMultiModuleData(ImvsSdkDefine.IMVS_IMPORT_MODULE_LIST_DATA_INFO stModuleImportData)
	{
		int num = -536870657;
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_IMPORT_MODULE_LIST_DATA_INFO)));
		Marshal.StructureToPtr((object)stModuleImportData, intPtr, true);
		IntPtr intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST)));
		IntPtr intPtr3 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_IMPORT_NODE_LIST)));
		ImvsSdkDefine.IMVS_IMPORT_RET_MODULE_INFO result = default;
		num = ServerSDKAPI.IMVS_ImportMultiModuleData(CVmObjectBase.mhandle, intPtr, intPtr2, intPtr3);
		if (num != 0)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			Marshal.FreeHGlobal(intPtr2);
			intPtr2 = IntPtr.Zero;
			Marshal.FreeHGlobal(intPtr3);
			intPtr3 = IntPtr.Zero;
			throw new VmException(num);
		}
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		ExternalCallHelper.PtrToStructure(intPtr2, ref result.stModuInfoList);
		ExternalCallHelper.PtrToStructure(intPtr3, ref result.stNodeInfoList);
		return result;
	}

	public ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO_LIST GetMultiModuleConnect(ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO_LIST structure = default;
		IntPtr pstModuConnectInfoList = IntPtr.Zero;
		num = ServerSDKAPI.IMVS_GetMultiModuleConnect(CVmObjectBase.mhandle, ref stModuleId, ref pstModuConnectInfoList);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (pstModuConnectInfoList != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pstModuConnectInfoList, ref structure);
		}
		return structure;
	}

	public ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST GetMultiModuleSubscribe(ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex structure = default;
		IntPtr pstModuSubInfoList = IntPtr.Zero;
		num = ServerSDKAPI.IMVS_GetMultiModuleSubscribe(CVmObjectBase.mhandle, ref stModuleId, ref pstModuSubInfoList);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (pstModuSubInfoList != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pstModuSubInfoList, ref structure);
		}
		return new ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST(structure);
	}

	public ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST QueryModuleIOBeSubscribed(uint nModuleId, string strIOName)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex structure = default;
		IntPtr pstIOSubInfoList = IntPtr.Zero;
		num = ServerSDKAPI.IMVS_QueryIOBeSubscribed(CVmObjectBase.mhandle, nModuleId, strIOName, ref pstIOSubInfoList);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (pstIOSubInfoList != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pstIOSubInfoList, ref structure);
		}
		return new ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST(structure);
	}

	public void AddGroupSonModule(ImvsSdkDefine.IMVS_GROUP_MODULE_INFO stGroupModuInfo)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_AddGroupSonModule(CVmObjectBase.mhandle, stGroupModuInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void MoveToGroup(uint groupId, uint moduleId)
	{
		ImvsSdkDefine.IMVS_GROUP_MODULE_INFO pstGroupModuInfo = new ImvsSdkDefine.IMVS_GROUP_MODULE_INFO
		{
			nGroupId = groupId,
			nSonModuNum = 1,
			anModuleId = new uint[1024]
		};
		pstGroupModuInfo.anModuleId[0] = moduleId;
		pstGroupModuInfo.nReserved = new uint[4];
		int num = ServerSDKAPI.IMVS_AddGroupSonModule(CVmObjectBase.mhandle, pstGroupModuInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void RemoveGroupSonModule(uint groupId, uint sonId)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_GROUP_MODULE_INFO pstGroupModuInfo = new ImvsSdkDefine.IMVS_GROUP_MODULE_INFO
		{
			nGroupId = groupId,
			nSonModuNum = 1,
			anModuleId = new uint[1024]
		};
		pstGroupModuInfo.anModuleId[0] = sonId;
		pstGroupModuInfo.nReserved = new uint[4];
		num = ServerSDKAPI.IMVS_RemoveGroupSonModule(CVmObjectBase.mhandle, pstGroupModuInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void RemoveGroupSonModule(ImvsSdkDefine.IMVS_GROUP_MODULE_INFO stGroupModuInfo)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_RemoveGroupSonModule(CVmObjectBase.mhandle, stGroupModuInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void DeleteGroupModule(uint nGroupModuleID)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_DeleteGroupModule(CVmObjectBase.mhandle, nGroupModuleID);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void ExportGroupModule(uint nGroupId, uint nGroupLevel, string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExportGroupModule(CVmObjectBase.mhandle, nGroupId, nGroupLevel, strPath, strPassword);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SyncExportGroupModule(uint nGroupId, uint nGroupLevel, string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SyncExportGroupModule(CVmObjectBase.mhandle, nGroupId, nGroupLevel, strPath, strPassword);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void ImportGroupModule(uint nProcessID, uint nGroupID, string strPath, string strPassword, uint nIdAllocateWay)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ImportGroupModule(CVmObjectBase.mhandle, nProcessID, nGroupID, strPath, strPassword, nIdAllocateWay);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO ImportIndependentGroup(uint nProcessID, string strPath, string strPassword, uint nIdAllocateWay)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo = default;
		num = ServerSDKAPI.IMVS_ImportIndependentGroup(CVmObjectBase.mhandle, nProcessID, strPath, strPassword, nIdAllocateWay, ref pstModuleInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return pstModuleInfo;
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO SyncImportGroupModule(uint nProcessID, uint nGroupID, string strPath, string strPassword, uint nIdAllocateWay)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo = default;
		num = ServerSDKAPI.IMVS_SyncImportGroupModule(CVmObjectBase.mhandle, nProcessID, nGroupID, strPath, strPassword, nIdAllocateWay, ref pstModuleInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return pstModuleInfo;
	}

	public void StopCallBackModuResult(uint nModuleId)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_CtrlCallBackModuResult(CVmObjectBase.mhandle, nModuleId, 0u);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void EnableCallBackModuResult(uint nModuleId)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_CtrlCallBackModuResult(CVmObjectBase.mhandle, nModuleId, 1u);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void CopyModuleAlgParam(uint nSrcModuID, uint nDstModuID)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_CopyModuleAlgParam(CVmObjectBase.mhandle, nSrcModuID, nDstModuID);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void CopyModuleParam(uint nSrcModuID, uint nDstModuID)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_CopyModuleParam(CVmObjectBase.mhandle, nSrcModuID, nDstModuID);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public int GetBinaryData(uint moduleId, string paramName, ref byte[] data, uint recvTimeOut = 3000u)
	{
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue = new ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256)
		};
		int num = ServerSDKAPI.IMVS_GetBinaryLength(CVmObjectBase.mhandle, moduleId, ref strValue, recvTimeOut);
		if (num != 0)
		{
			return num;
		}
		if (strValue.nBinaryLength == 0)
		{
			return -536870911;
		}
		ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue2 = new ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256),
			nBinaryDataMallocSize = strValue.nBinaryLength,
			nBinaryLength = strValue.nBinaryLength
		};
		data = new byte[strValue.nBinaryLength];
		GCHandle gCHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			strValue2.pBinaryData = gCHandle.AddrOfPinnedObject();
			if (!gCHandle.IsAllocated)
			{
				return -536870911;
			}
			num = ServerSDKAPI.IMVS_GetBinaryData(CVmObjectBase.mhandle, moduleId, ref strValue2, recvTimeOut);
			if (num != 0)
			{
				data = null;
				return num;
			}
			gCHandle.Free();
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
		return 0;
	}

	public int GetBinaryDataForDataqueue(uint moduleId, int nMallocSize, string paramName, ref byte[] data, uint recvTimeOut = 3000u)
	{
		try
		{
			int num = -536870657;
			if (nMallocSize <= 0)
			{
				return -536870911;
			}
			ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue = new ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO
			{
				strName = StringUtil.UTF8GetFixLenBytes(paramName, 256),
				nBinaryDataMallocSize = (uint)nMallocSize,
				nBinaryLength = (uint)nMallocSize
			};
			data = new byte[nMallocSize];
			GCHandle gCHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			try
			{
				strValue.pBinaryData = gCHandle.AddrOfPinnedObject();
				if (!gCHandle.IsAllocated)
				{
					return -536870911;
				}
				num = ServerSDKAPI.IMVS_GetBinaryData(CVmObjectBase.mhandle, moduleId, ref strValue, recvTimeOut);
				if (num != 0)
				{
					data = null;
					return num;
				}
				gCHandle.Free();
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
		}
		catch (Exception)
		{
			return -536870910;
		}
		return 0;
	}

	public int GetBinaryData(uint moduleId, string paramName, out IntPtr data, uint recvTimeOut = 3000u)
	{
		data = IntPtr.Zero;
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue = new ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256)
		};
		if (ServerSDKAPI.IMVS_GetBinaryLength(CVmObjectBase.mhandle, moduleId, ref strValue, recvTimeOut) != 0)
		{
			return -536870911;
		}
		if (strValue.nBinaryLength == 0)
		{
			return -536870894;
		}
		ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue2 = new ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256),
			nBinaryDataMallocSize = strValue.nBinaryLength,
			nBinaryLength = strValue.nBinaryLength
		};
		data = Marshal.AllocHGlobal((int)strValue.nBinaryLength);
		strValue2.pBinaryData = data;
		if (ServerSDKAPI.IMVS_GetBinaryData(CVmObjectBase.mhandle, moduleId, ref strValue2, recvTimeOut) != 0)
		{
			return -536870911;
		}
		return (int)strValue.nBinaryLength;
	}

	public int SetBinaryData(uint moduleId, string paramName, IntPtr dataPtr, int len, uint recvTimeOut = 3000u)
	{
		ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO strValue = new ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO
		{
			pBinaryData = dataPtr,
			nBinaryLenth = (uint)len,
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256)
		};
		int num = ServerSDKAPI.IMVS_SetBinaryData(CVmObjectBase.mhandle, moduleId, ref strValue, recvTimeOut);
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int SetBinaryData(uint moduleId, string paramName, byte[] data, uint recvTimeOut = 3000u)
	{
		if (data == null)
		{
			return -536870911;
		}
		IntPtr intPtr = Marshal.AllocHGlobal(data.Length);
		Marshal.Copy(data, 0, intPtr, data.Length);
		int num = SetBinaryData(moduleId, paramName, intPtr, data.Length, recvTimeOut);
		Marshal.FreeHGlobal(intPtr);
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public ImvsSdkDefine.IMVS_MODULE_PARAM_LIST? GetParamList(uint nModuleID)
	{
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST iMVS_MODULE_PARAM_LIST = default;
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_PARAM_LIST)));
		if (IntPtr.Zero != intPtr)
		{
			Marshal.StructureToPtr((object)iMVS_MODULE_PARAM_LIST, intPtr, true);
			int num = -536870657;
			num = ServerSDKAPI.IMVS_GetParamList(CVmObjectBase.mhandle, nModuleID, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				throw new VmException(num);
			}
			iMVS_MODULE_PARAM_LIST = (ImvsSdkDefine.IMVS_MODULE_PARAM_LIST)Marshal.PtrToStructure(intPtr, typeof(ImvsSdkDefine.IMVS_MODULE_PARAM_LIST));
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			return iMVS_MODULE_PARAM_LIST;
		}
		return null;
	}

	public void SetParamList(uint nModuleID, ImvsSdkDefine.IMVS_MODULE_PARAM_LIST stParamList)
	{
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_PARAM_LIST)));
		if (IntPtr.Zero != intPtr)
		{
			Marshal.StructureToPtr((object)stParamList, intPtr, true);
			int num = ServerSDKAPI.IMVS_SetParamList(CVmObjectBase.mhandle, nModuleID, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				throw new VmException(num);
			}
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			return;
		}
		throw new VmException(-536870910);
	}

	public void SetGroupIO(ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST stGroupIOInfoList)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetGroupIO(CVmObjectBase.mhandle, stGroupIOInfoList);
		if (num != 0)
		{
			throw new VmException(num);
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

	public void CtrlCallBackModuResult(uint nModuleID, uint nCallbackStatus)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_CtrlCallBackModuResult(CVmObjectBase.mhandle, nModuleID, nCallbackStatus);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST FuzzyQueryUIParamValue(ImvsSdkDefine.IMVS_MODULE_ID_LIST astModuleId, string strParamName, bool bIsFuzzyQuery)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST structure = default;
		IntPtr pUiParamInfoList = IntPtr.Zero;
		num = ServerSDKAPI.IMVS_FuzzyQueryUIParamValue(CVmObjectBase.mhandle, ref astModuleId, strParamName, bIsFuzzyQuery, ref pUiParamInfoList);
		switch (num)
		{
		case -536870911:
			return structure;
		default:
			throw new VmException(num);
		case 0:
			if (pUiParamInfoList != IntPtr.Zero)
			{
				ExternalCallHelper.PtrToStructureWithoutFree(pUiParamInfoList, ref structure);
			}
			return structure;
		}
	}

	public void SetImageBufferNodeNum(uint nModuleId, uint nBufferNodeNum)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_SetImageBufferNodeNum(CVmObjectBase.mhandle, nModuleId, nBufferNodeNum);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void KeepModuleLastResult(uint nModuleId, bool bIsUnchanged)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_KeepModuleLastResult(CVmObjectBase.mhandle, nModuleId, bIsUnchanged);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetImageData(ImvsSdkDefine.IMVS_PF_INPUT_IMAGE_INFO stInputImageInfo)
	{
		int num = ServerSDKAPI.IMVS_PF_SetImageData(CVmObjectBase.mhandle, stInputImageInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_MODULE_STATE_LIST? GetMultiModuEnableState(ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_STATE_LIST pstModuStateInfo = new ImvsSdkDefine.IMVS_MODULE_STATE_LIST
		{
			astModuState = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO[1024]
		};
		num = ServerSDKAPI.IMVS_GetMultiModuEnableState(CVmObjectBase.mhandle, ref stModuleId, ref pstModuStateInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return pstModuStateInfo;
	}

	public string GetGroVersion(string strPath, string strPassWord)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo = default;
		num = ServerSDKAPI.IMVS_GetGroVersion(CVmObjectBase.mhandle, strPath, strPassWord, ref pstVersionInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return pstVersionInfo.strCurrentVesionInfo;
	}

	public ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST GetModuInputIOInfo(uint nModuId)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		IntPtr pstModuIOInfo = IntPtr.Zero;
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, nModuId, ref pstModuIOInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (pstModuIOInfo != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
			Marshal.FreeHGlobal(pstModuIOInfo);
			pstModuIOInfo = IntPtr.Zero;
			return structure;
		}
		return null;
	}

	public ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST GetModuOutputIOInfo(uint nModuId)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		IntPtr pstModuIOInfo = IntPtr.Zero;
		num = ServerSDKAPI.IMVS_GetModuOutputIOInfo(CVmObjectBase.mhandle, nModuId, 2u, ref pstModuIOInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (pstModuIOInfo != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
			Marshal.FreeHGlobal(pstModuIOInfo);
			pstModuIOInfo = IntPtr.Zero;
			return structure;
		}
		return null;
	}

	public ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST GetModuDisplayIOInfo(uint nModuId)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		IntPtr pstModuIOInfo = IntPtr.Zero;
		num = ServerSDKAPI.IMVS_GetModuOutputIOInfo(CVmObjectBase.mhandle, nModuId, 3u, ref pstModuIOInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (pstModuIOInfo != IntPtr.Zero)
		{
			ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
			Marshal.FreeHGlobal(pstModuIOInfo);
			pstModuIOInfo = IntPtr.Zero;
			return structure;
		}
		return null;
	}

	public void SetModuInputIOInfo(uint nObjectId, ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST stModuInfo)
	{
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)));
		if (IntPtr.Zero != intPtr)
		{
			Marshal.StructureToPtr((object)stModuInfo, intPtr, true);
			int num = ServerSDKAPI.IMVS_SetModuInputIOInfo(CVmObjectBase.mhandle, nObjectId, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				throw new VmException(num);
			}
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			return;
		}
		throw new VmException(-536870910);
	}

	public void SetModuOutputIOInfo(uint nObjectId, ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST stOutputInfo)
	{
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)));
		if (IntPtr.Zero != intPtr)
		{
			Marshal.StructureToPtr((object)stOutputInfo, intPtr, true);
			int num = ServerSDKAPI.IMVS_SetModuOutputIOInfo(CVmObjectBase.mhandle, nObjectId, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				throw new VmException(num);
			}
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			return;
		}
		throw new VmException(-536870910);
	}

	public void SetModuleParamBinding(ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST stModuleVarInfo)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetModuleParamBinding(CVmObjectBase.mhandle, stModuleVarInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void DelModuleParamBinding(ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO_LIST stModuleVarInfo)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_DelModuleParamBinding(CVmObjectBase.mhandle, stModuleVarInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST? GetModuleParamBindingList(uint nModuleId, int nIndex, int nQueNum)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST stModuleVarInfo = default;
		num = ServerSDKAPI.IMVS_GetModuleParamBindingList(CVmObjectBase.mhandle, nModuleId, nIndex, nQueNum, ref stModuleVarInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return stModuleVarInfo;
	}
}
