using System;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.ExternalCall.Common;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 原模块结果类 | The original module result class
/// </summary>
public class COriginalModuleResult : CModuleResultBase
{
	public uint nStatus { get; internal set; }

	public uint nErrorCode { get; internal set; }

	public uint nProcessID { get; internal set; }

	public uint nModuleID { get; internal set; }

	public float fModuleTime { get; internal set; }

	public float fAlgorithmTime { get; internal set; }

	public uint bInCycle { get; internal set; }

	public uint bIsSelfExecute { get; internal set; }

	public string strPubAddress { get; internal set; }

	public uint nExecuteCount { get; internal set; }

	public DateTime dtEndTime { get; internal set; }

	public int nResultNum { get; internal set; }

	public ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data[] astModuleResultInfo { get; internal set; }

	/// <summary>
	/// CH: 构造函数 | EN: The constructor function
	/// </summary>
	private COriginalModuleResult()
	{
	}

	/// <summary>
	/// CH: 构造函数 | EN: The constructor function
	/// </summary>
	public COriginalModuleResult(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX stModuleResult)
	{
		nStatus = stModuleResult.nStatus;
		nErrorCode = stModuleResult.nErrorCode;
		nProcessID = stModuleResult.nCycleID;
		nModuleID = stModuleResult.nModuleID;
		fModuleTime = stModuleResult.fModuleTime;
		fAlgorithmTime = stModuleResult.fAlgorithmTime;
		bInCycle = stModuleResult.bInCycle;
		bIsSelfExecute = stModuleResult.bIsSelfExecute;
		strPubAddress = stModuleResult.strPubAddress;
		nExecuteCount = stModuleResult.nExecuteCount;
		ImvsSdkDefine.IMVS_MODULE_RESULT_RESERVED_INFO iMVS_MODULE_RESULT_RESERVED_INFO = default;
		if (IntPtr.Zero != stModuleResult.pstResultReservedInfo)
		{
			iMVS_MODULE_RESULT_RESERVED_INFO = (ImvsSdkDefine.IMVS_MODULE_RESULT_RESERVED_INFO)Marshal.PtrToStructure(stModuleResult.pstResultReservedInfo, typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_RESERVED_INFO));
			dtEndTime = GetDateTime(iMVS_MODULE_RESULT_RESERVED_INFO.nRstTime, iMVS_MODULE_RESULT_RESERVED_INFO.nMilliSec);
		}
		nResultNum = stModuleResult.nResultNum;
		astModuleResultInfo = new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data[nResultNum];
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX[] array = ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX>(stModuleResult.pInfo, stModuleResult.nResultNum);
		for (int i = 0; i < nResultNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX nativedata = array[i];
			astModuleResultInfo[i].strParamName = StringUtil.UTF8GetString(array[i].strParamName);
			NativeData2Data(nativedata, ref astModuleResultInfo[i]);
		}
	}

	private DateTime GetDateTime(long sec, int milliSec)
	{
		long ticks = sec * 10000000 + milliSec * 10000;
		TimeSpan value = new TimeSpan(ticks);
		return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1).Add(value));
	}

	/// <summary>
	/// c++大数据转为软件运行所需数据
	/// </summary>
	/// <param name="nativeData"></param>
	/// <param name="targetData"></param>
	private void LargeObject(ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX nativeData, ref ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data targetData)
	{
		if (targetData == null)
		{
			targetData = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
		}
		if (nativeData.nUseRealData == 0 || nativeData.nUseRealData == 2)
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
		targetData.MemoryType = nativeData.nUseRealData;
	}

	/// <summary>
	/// 将native数据转为软件运行数据
	/// </summary>
	/// <param name="nativedata"></param>
	/// <param name="targeData"></param>
	private void NativeData2Data(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX nativedata, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data targeData)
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
				LargeObject(nativeData2, ref targeData.pImageValue[m]);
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
				LargeObject(nativeData, ref targeData.pChunkValue[l]);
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
					targeData.pByteValue[i].hexValue = array2;
				}
				catch (Exception)
				{
				}
			}
			break;
		}
		case 7:
			if (nativedata.nValueStatus == 0)
			{
				double[] pDoubleValue = new double[1];
				targeData.pDoubleValue = pDoubleValue;
			}
			break;
		}
	}
}
