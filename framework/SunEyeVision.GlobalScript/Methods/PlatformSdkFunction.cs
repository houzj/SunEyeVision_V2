using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.GlobalScript.Methods;

public class PlatformSdkFunction
{
	public static PlatformSdkFunction _instance;

	private int nRunMode;

	public IntPtr m_operateHandle = IntPtr.Zero;

	public delegateOutputCallBack m_delegateDataCallBac;

	public Action<IntPtr, IntPtr> ResultCallBack;

	public delegateResExportCallBack m_delegateResExportCallBac;

	public Action<IntPtr, IntPtr> ExprotResultCallBack;

	public ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO_LIST stProcInfoList;

	public uint ScriptContinusExecuteInterval = 100u;

	public uint uGlobalScriptModuleID = 13000u;

	public uint uGlobalCommModuleID = 11000u;

	private string strGlobalVariablePrex = "GlobalScipt-";

	private string strGlobalCommunicateKey = "GlobalScriptPort_UDP";

	public event Action BeforeExecuteProcessContinusEvent;

	public static PlatformSdkFunction GetInstance()
	{
		if (_instance == null)
		{
			_instance = new PlatformSdkFunction();
		}
		return _instance;
	}

	public void SetRunMode(int nMode)
	{
		nRunMode = nMode;
	}

	public bool GetRunMode()
	{
		return nRunMode == 0;
	}

	public void InitPlatformSDKEx(string ipaddress, string repAdress, int serPid, IntPtr skdHandle)
	{
		try
		{
			if (!(m_operateHandle == IntPtr.Zero))
			{
				return;
			}
			if (skdHandle != IntPtr.Zero)
			{
				m_operateHandle = skdHandle;
				RegesiterResultBack();
				return;
			}
			LogHelper.objLog.Info("CreateHandle begin");
			PlatformSDKDefine.IMVS_PLATFORM_BASIC_INFO pstPlatformBasicInfo = default;
			try
			{
				if (string.IsNullOrEmpty(ipaddress) || ipaddress == "null")
				{
					pstPlatformBasicInfo.nPubIp = 0u;
					pstPlatformBasicInfo.nPubPort = 0;
				}
				else
				{
					string[] array = ipaddress.Split(':');
					if (array.Length != 2)
					{
						LogHelper.objLog.Error("ClientCommAddr explain error," + ipaddress);
						return;
					}
					pstPlatformBasicInfo.nPubIp = StringToInt(array[0]);
					pstPlatformBasicInfo.nPubPort = Convert.ToUInt16(array[1]);
				}
				if (string.IsNullOrEmpty(repAdress) || repAdress == "null")
				{
					pstPlatformBasicInfo.nServerRepIp = 0u;
					pstPlatformBasicInfo.nServerRepPort = 0;
				}
				else
				{
					string[] array2 = repAdress.Split(':');
					if (array2.Length != 2)
					{
						LogHelper.objLog.Error("ServerRepAddr explain error," + repAdress);
						return;
					}
					pstPlatformBasicInfo.nServerRepIp = StringToInt(array2[0]);
					pstPlatformBasicInfo.nServerRepPort = Convert.ToUInt16(array2[1]);
				}
				pstPlatformBasicInfo.nClientType = 1u;
				pstPlatformBasicInfo.nHandleType = 2u;
				pstPlatformBasicInfo.nServerProcID = serPid;
			}
			catch
			{
				LogHelper.objLog.Error("ClientCommAddr explain error," + ipaddress);
				return;
			}
			int num = PlatformSDKApi.IMVS_CreateHandle(ref m_operateHandle, ref pstPlatformBasicInfo);
			if (num != 0)
			{
				LogHelper.objLog.Error("IMVS_PF_CreateHandle_CS faild," + Convert.ToString(num, 16));
			}
			else
			{
				LogHelper.objLog.Info("IMVS_PF_CreateHandle_CS succeed");
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("InitPlatformSDK error," + ex.ToString());
			m_operateHandle = IntPtr.Zero;
		}
	}

	public void RegesiterResultBack()
	{
		IntPtr zero = IntPtr.Zero;
		m_delegateDataCallBac = delegateDataCallBack;
		int num = ImvsPlatformSDK_API.IMVS_PF_RegisterResultCallBack_P_CS(m_operateHandle, m_delegateDataCallBac, zero);
		if (num != 0)
		{
			LogHelper.objLog.Error("IMVS_PF_RegisterResultCallBack_P_CS faild," + Convert.ToString(num, 16));
		}
	}

	public void UnRegesitResultBack()
	{
		IntPtr zero = IntPtr.Zero;
		int num = ImvsPlatformSDK_API.IMVS_PF_RegisterResultCallBack_P_CS(m_operateHandle, null, zero);
		if (num != 0)
		{
			LogHelper.objLog.Error("IMVS_PF_RegisterResultCallBack_P_CS faild," + Convert.ToString(num, 16));
		}
	}

	public void RegesiterProcessResultBack()
	{
		m_delegateResExportCallBac = delegateProcessExportCallBack;
		int num = ImvsPlatformSDK_API.IMVS_PF_RegisterResultCallBack_V32_P_CS(m_operateHandle, m_delegateResExportCallBac, IntPtr.Zero, 0u);
		if (num != 0)
		{
			LogHelper.objLog.Error("IMVS_PF_RegisterResultCallBack_V32_P_CS faild," + Convert.ToString(num, 16));
		}
	}

	public void UnRegesiterProcessResultBack()
	{
		int num = ImvsPlatformSDK_API.IMVS_PF_RegisterResultCallBack_V32_P_CS(m_operateHandle, null, IntPtr.Zero, 0u);
		if (num != 0)
		{
			LogHelper.objLog.Error("IMVS_PF_RegisterResultCallBack_V32_P_CS faild," + Convert.ToString(num, 16));
		}
	}

	public void UinitSDK()
	{
		try
		{
			if (m_operateHandle != IntPtr.Zero)
			{
				UnRegesitResultBack();
				if (nRunMode == 0)
				{
					PlatformSDKApi.IMVS_DestroyHandle(m_operateHandle);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("UinitSDK faild," + ex.Message);
		}
		finally
		{
			m_operateHandle = IntPtr.Zero;
		}
	}

	public int SetVmRepAddr(string address)
	{
		try
		{
			if (m_operateHandle != IntPtr.Zero)
			{
				int num = PlatformSDKApi.IMVS_SetVmRepAddr4GlobalScript(m_operateHandle, address);
				if (num != 0)
				{
					LogHelper.objLog.Error("SetVmRepAddr errorCode: " + num);
				}
				return num;
			}
			return -536870902;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("SetVmRepAddr Error" + ex.Message);
		}
		return -536870657;
	}

	public int StopRunAllProcess()
	{
		if (m_operateHandle == IntPtr.Zero)
		{
			return -536870902;
		}
		int num = ImvsPlatformSDK_API.IMVS_PF_StopExecute_CS(m_operateHandle, 3u);
		if (num != 0)
		{
			LogHelper.objLog.Error("IMVS_PF_StopExecute_CS error," + num);
		}
		return num;
	}

	private int IMVS_MakeModulesPrepared(IntPtr handle, PlatformSDKDefine.IMVS_CAMERA_PIC_INFO_LIST stCameraInfoList)
	{
		PlatformSDKDefine.IMVS_CAMERA_PIC_INFO_LIST structure = new PlatformSDKDefine.IMVS_CAMERA_PIC_INFO_LIST
		{
			stCamPicInfoList = new PlatformSDKDefine.IMVS_CAMERA_PIC_INFO[256],
			nNum = stCameraInfoList.nNum,
			nIsAllModuRun = stCameraInfoList.nIsAllModuRun
		};
		int num = 0;
		if (stCameraInfoList.stCamPicInfoList != null && stCameraInfoList.nNum > 0)
		{
			for (num = 0; num < stCameraInfoList.nNum; num++)
			{
				structure.stCamPicInfoList[num] = stCameraInfoList.stCamPicInfoList[num];
			}
		}
		if (stCameraInfoList.nReserved != null)
		{
			for (num = 0; num < 4; num++)
			{
				structure.nReserved[num] = stCameraInfoList.nReserved[num];
			}
		}
		IntPtr intPtr = new IntPtr(0);
		intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(PlatformSDKDefine.IMVS_CAMERA_PIC_INFO_LIST)));
		Marshal.StructureToPtr(structure, intPtr, fDeleteOld: true);
		int result = PlatformSDKApi.IMVS_MakeModulesPreparedBySelfRun(handle, intPtr);
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		return result;
	}

	public int SilentlyExecuteOnce(int nSlientMode)
	{
		if (m_operateHandle == IntPtr.Zero)
		{
			return -536870902;
		}
		int num = IMVS_MakeModulesPrepared(stCameraInfoList: new PlatformSDKDefine.IMVS_CAMERA_PIC_INFO_LIST
		{
			nIsAllModuRun = nSlientMode
		}, handle: m_operateHandle);
		if (num != 0)
		{
			LogHelper.objLog.Error("IMVS_PF_MakeModulesPrepared_CS error," + num);
		}
		return num;
	}

	public int SetModuleResultReport(uint nModuleID, bool bEnable, int isAllEnable = -1)
	{
		if (m_operateHandle == IntPtr.Zero)
		{
			return -536870902;
		}
		PlatformSDKDefine.E_REPORT_RESULT_TYPE e_REPORT_RESULT_TYPE = PlatformSDKDefine.E_REPORT_RESULT_TYPE.REPORT_RESULT_TYPE_INVALID;
		int num = PlatformSDKApi.IMVS_SetReportModuleResult_V2(m_operateHandle, isAllEnable switch
		{
			0 => PlatformSDKDefine.E_REPORT_RESULT_TYPE.REPORT_RESULT_TYPE_NONE, 
			1 => PlatformSDKDefine.E_REPORT_RESULT_TYPE.REPORT_RESULT_TYPE_ALL, 
			_ => PlatformSDKDefine.E_REPORT_RESULT_TYPE.REPORT_RESULT_TYPE_PART, 
		}, nModuleID, bEnable);
		if (num != 0)
		{
			LogHelper.objLog.Error("IMVS_PF_MakeModulesPrepared_CS error," + num);
		}
		return num;
	}

	public bool GetAllProcess(ref ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO_LIST procInfoList)
	{
		try
		{
			procInfoList = default;
			procInfoList.astProcessInfo = new ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO[1000];
			if (ImvsPlatformSDK_API.IMVS_PF_GetAllProcessList_CS(m_operateHandle, ref procInfoList) != 0)
			{
				LogHelper.objLog.Error("IMVS_PF_GetAllProcessList_CS faild");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("IMVS_PF_GetAllProcessList_CS faild " + ex.Message);
			return false;
		}
	}

	public int GetGlobalVariable(string variableName, ref string variableValue)
	{
		if (m_operateHandle == IntPtr.Zero)
		{
			return -536870906;
		}
		if (string.IsNullOrEmpty(variableName))
		{
			return -536870911;
		}
		PlatformSDKDefine.IMVS_GET_BINARY_LENGTH_INFO strValue = new PlatformSDKDefine.IMVS_GET_BINARY_LENGTH_INFO
		{
			strName = UTF8GetFixLenBytes(strGlobalVariablePrex + variableName, 256)
		};
		int num = PlatformSDKApi.IMVS_GetBinaryLength(m_operateHandle, uGlobalScriptModuleID, ref strValue, 3000u);
		if (num != 0)
		{
			LogHelper.objLog.Error("GetGlobalVariable error ret " + num);
			return num;
		}
		uint nBinaryLength = strValue.nBinaryLength;
		IntPtr intPtr = Marshal.AllocHGlobal((int)nBinaryLength);
		PlatformSDKDefine.IMVS_GET_BINARY_DATA_INFO strValue2 = new PlatformSDKDefine.IMVS_GET_BINARY_DATA_INFO
		{
			strName = UTF8GetFixLenBytes(strGlobalVariablePrex + variableName, 256),
			pBinaryData = intPtr,
			nBinaryLength = nBinaryLength,
			nBinaryDataMallocSize = nBinaryLength
		};
		num = PlatformSDKApi.IMVS_GetBinaryData(m_operateHandle, uGlobalScriptModuleID, ref strValue2, 3000u);
		if (num == 0)
		{
			byte[] array = new byte[nBinaryLength];
			Marshal.Copy(intPtr, array, 0, (int)nBinaryLength);
			variableValue = Encoding.UTF8.GetString(array).TrimEnd(default(char));
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
		}
		if (num != 0)
		{
			LogHelper.objLog.Error("GetGlobalVariable error ret " + num);
			return num;
		}
		return 0;
	}

	public int SetGlobalVariable(string variableName, string variableValue)
	{
		if (m_operateHandle == IntPtr.Zero)
		{
			return -536870906;
		}
		if (string.IsNullOrEmpty(variableName))
		{
			return -536870911;
		}
		PlatformSDKDefine.IMVS_SET_BINARY_DATA_INFO strValue = default;
		byte[] array = UTF8GetBytesPadZero(variableValue);
		uint num = (uint)array.Length;
		IntPtr intPtr = Marshal.AllocHGlobal((int)num);
		Marshal.Copy(array, 0, intPtr, (int)num);
		strValue.pBinaryData = intPtr;
		strValue.nBinaryLenth = num;
		strValue.strName = UTF8GetFixLenBytes(strGlobalVariablePrex + variableName, 256);
		int num2 = PlatformSDKApi.IMVS_SetBinaryData(m_operateHandle, uGlobalScriptModuleID, ref strValue, 300u);
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
		}
		if (num2 != 0)
		{
			LogHelper.objLog.Error("SetGlobalVariable error ret " + num2);
			return num2;
		}
		return 0;
	}

	public int GetGlobalCommunicatePort(ref int localPort, ref int destPort)
	{
		if (m_operateHandle == IntPtr.Zero)
		{
			return -536870906;
		}
		if (string.IsNullOrEmpty(strGlobalCommunicateKey))
		{
			return -536870911;
		}
		string strValue = "";
		uint nStrValueSize = 512u;
		int num = ImvsPlatformSDK_API.IMVS_PF_GetParamValue_CS(m_operateHandle, uGlobalCommModuleID, strGlobalCommunicateKey, nStrValueSize, ref strValue);
		if (num != 0)
		{
			LogHelper.objLog.Error("GetGlobalCommunicatePort error ret " + num);
			return num;
		}
		if (strValue.Contains("local"))
		{
			string[] array = strValue.Split(';');
			if (array.Length == 2)
			{
				if (!int.TryParse(array[0].Substring(array[0].IndexOf(':') + 1), out destPort))
				{
					return -536870911;
				}
				if (!int.TryParse(array[1].Substring(array[1].IndexOf(':') + 1), out localPort))
				{
					return -536870911;
				}
				LogHelper.objLog.Info($"GetGlobalCommunicatePort succeed globalscript:{localPort},globalcom:{destPort}");
				return 0;
			}
			return -536870911;
		}
		return -536870911;
	}

	public int SetGlobalCommunicatePort(int port)
	{
		if (m_operateHandle == IntPtr.Zero)
		{
			return -536870906;
		}
		if (string.IsNullOrEmpty(strGlobalCommunicateKey))
		{
			return -536870911;
		}
		int num = ImvsPlatformSDK_API.IMVS_PF_SetParamValue_CS(m_operateHandle, uGlobalCommModuleID, strGlobalCommunicateKey, port.ToString());
		if (num != 0)
		{
			LogHelper.objLog.Error("SetGlobalCommunicatePort error ret " + num);
			return num;
		}
		return 0;
	}

	public int SendNormalData(byte[] bytes, int deceiveID, int addressID = -1, int dataType = 1, uint deceiveType = 1u)
	{
		try
		{
			if (m_operateHandle == IntPtr.Zero)
			{
				return -536870906;
			}
			if (bytes == null || bytes.Length == 0)
			{
				return -536870911;
			}
			ImvsSdkPFDefine.IMVS_PF_COMM_BINARY_DATA_INFO stCommBinaryData = new ImvsSdkPFDefine.IMVS_PF_COMM_BINARY_DATA_INFO
			{
				nDeviceId = deceiveID,
				nAddressId = addressID,
				nDataLenth = (uint)bytes.Length,
				nDataType = dataType,
				pData = Marshal.AllocHGlobal(bytes.Length)
			};
			Marshal.Copy(bytes, 0, stCommBinaryData.pData, bytes.Length);
			int result = ImvsPlatformSDK_API.IMVS_PF_SetBinaryData_CS(stBinaryDataInfo: new ImvsSdkPFDefine.IMVS_PF_SET_BINARY_DATA_INFO
			{
				nModuleType = deceiveType,
				stCommBinaryData = stCommBinaryData,
				stNormalBinaryData = default,
				nReserved = new uint[4]
			}, handle: m_operateHandle);
			// pData 由 AllocHGlobal 分配，必须用配对的 FreeHGlobal 释放（原 FreeCoTaskMem 属跨分配器释放）。
			Marshal.FreeHGlobal(stCommBinaryData.pData);
			return result;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("IMVS_PF_SetBinaryData_CS Error" + ex.Message);
		}
		return -536870657;
	}

	public void BeforeExecuteProcessContinus()
	{
		if (BeforeExecuteProcessContinusEvent != null)
		{
			BeforeExecuteProcessContinusEvent();
		}
	}

	public int ReportData(string msg)
	{
		try
		{
			int result = 0;
			if (string.IsNullOrEmpty(msg))
			{
				return result;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(msg);
			byte[] array = new byte[bytes.Length + 1];
			Array.Copy(bytes, array, bytes.Length);
			array[array.Length - 1] = 0;
			IntPtr intPtr = Marshal.AllocHGlobal(array.Length);
			Marshal.Copy(array, 0, intPtr, array.Length);
			result = PlatformSDKApi.IMVS_ReportData(m_operateHandle, intPtr, (uint)array.Length);
			Marshal.FreeHGlobal(intPtr);
			return result;
		}
		catch (Exception ex)
		{
			Debugger.Log(0, null, ex.ToString());
			return -1;
		}
	}

	private void delegateDataCallBack(IntPtr outputPlatformInfo, IntPtr puser)
	{
		try
		{
			ResultCallBack?.Invoke(outputPlatformInfo, puser);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("ResultCallBack is exception:" + ex.ToString());
		}
	}

	private void delegateProcessExportCallBack(IntPtr pInputStruct, IntPtr pUser)
	{
		if (ExprotResultCallBack != null)
		{
			ExprotResultCallBack(pInputStruct, pUser);
		}
	}

	private uint StringToInt(string ip)
	{
		char[] separator = new char[1] { '.' };
		string[] array = ip.Split(separator);
		return (uint.Parse(array[0]) << 24) | (uint.Parse(array[1]) << 16) | (uint.Parse(array[2]) << 8) | uint.Parse(array[3]);
	}

	private byte[] UTF8GetFixLenBytes(string str, int len)
	{
		byte[] array = new byte[len];
		byte[] bytes = Encoding.UTF8.GetBytes(str);
		Buffer.BlockCopy(bytes, 0, array, 0, Math.Min(bytes.Length, len));
		return array;
	}

	public static byte[] UTF8GetBytesPadZero(string str)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(str);
		byte[] array = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
		array[array.Length - 1] = 0;
		return array;
	}
}
