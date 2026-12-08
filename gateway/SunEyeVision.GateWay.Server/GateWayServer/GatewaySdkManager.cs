using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

public class GatewaySdkManager
{
	private static readonly GatewaySdkManager _Instance;

	private bool _paramSeted;

	private delegateResultCallBack DeviceResultCallBack;

	private delegateRecvEventCallBack EventReceiveCallBack;

	public delegateEventCallBack EventStatusCallBack;

	public bool bLoadFinished;

	public bool bSaveFinished;

	private bool IsInitSdk;

	public static GatewaySdkManager Instance => _Instance;

	public bool ParamSeted
	{
		get
		{
			return _paramSeted;
		}
		set
		{
			if (_paramSeted != value)
			{
				_paramSeted = value;
				ParamsStateChanged?.Invoke(_paramSeted);
			}
		}
	}

	public event Action<int, int, byte[]> DeviceReceiveDataEevnt;

	public event Action<int, string, int, GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[]> EventReceiveDataEvent;

	public event Action<GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS[]> EventReceiveDataAnalysis;

	public event Action<GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS[]> SendReceiveData;

	public event Action<int, object> EventStatusEvent;

	public event Action<bool> ParamsStateChanged;

	static GatewaySdkManager()
	{
		_Instance = new GatewaySdkManager();
	}

	public int Init(bool isSev = false)
	{
		if (IsInitSdk)
		{
			LogHelper.objLog.Info("gateway is init");
			return 0;
		}
		int num = 0;
		try
		{
			int firstAvailablePort = GetFirstAvailablePort();
			if (firstAvailablePort < 0)
			{
				return -1;
			}
			num = GW_Prox_Init(firstAvailablePort);
			if (num != 0)
			{
				LogHelper.objLog.Error("网关代理初始化失败,错误码:" + num);
				return num;
			}
			if (InitSDK(firstAvailablePort) == 0)
			{
				IsInitSdk = true;
			}
			LogHelper.objLog.Info("网关Sdk初始化成功");
			DeviceResultCallBack = Instance_DeviceResultCallBack;
			num = NativeMethods.GW_PF_SetResultCallback(DeviceResultCallBack, IntPtr.Zero);
			if (num != 0)
			{
				LogHelper.objLog.Error("设置数据回调函数,错误码:" + num);
			}
			EventReceiveCallBack = Instance_EventDataCallBack;
			num = NativeMethods.GW_PF_SetRecvEventCalBack(EventReceiveCallBack, IntPtr.Zero);
			if (num != 0)
			{
				LogHelper.objLog.Error("设置数据回调函数,错误码:" + num);
			}
			EventStatusCallBack = Instance_EventStatusCallBack;
			num = NativeMethods.GW_PF_SetEventCalBack(EventStatusCallBack, IntPtr.Zero);
			if (num != 0)
			{
				LogHelper.objLog.Error("设置数据回调函数,错误码:" + num);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("网关初始化异常," + ex.ToString());
			num = -1;
			throw ex;
		}
		return num;
	}

	public int InitSDK(int nPort, string strIP = "127.0.0.1", bool isSev = false)
	{
		if (IsInitSdk)
		{
			LogHelper.objLog.Info("gateway is init");
			return 0;
		}
		int num = 0;
		try
		{
			num = GW_Sdk_Init(isSev, strIP, nPort);
			if (num != 0)
			{
				LogHelper.objLog.Error("网关Sdk初始化失败,错误码:" + num);
				return num;
			}
			IsInitSdk = true;
			LogHelper.objLog.Info("网关Sdk初始化成功");
			DeviceResultCallBack = Instance_DeviceResultCallBack;
			num = NativeMethods.GW_PF_SetResultCallback(DeviceResultCallBack, IntPtr.Zero);
			if (num != 0)
			{
				LogHelper.objLog.Error("设置数据回调函数,错误码:" + num);
			}
			EventReceiveCallBack = Instance_EventDataCallBack;
			num = NativeMethods.GW_PF_SetRecvEventCalBack(EventReceiveCallBack, IntPtr.Zero);
			if (num != 0)
			{
				LogHelper.objLog.Error("设置数据回调函数,错误码:" + num);
			}
			EventStatusCallBack = Instance_EventStatusCallBack;
			num = NativeMethods.GW_PF_SetEventCalBack(EventStatusCallBack, IntPtr.Zero);
			if (num != 0)
			{
				LogHelper.objLog.Error("设置数据回调函数,错误码:" + num);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("网关初始化异常," + ex.ToString());
			num = -1;
			throw ex;
		}
		return num;
	}

	public int DeInitSDK()
	{
		if (!IsInitSdk)
		{
			LogHelper.objLog.Info("gateway is deinit");
			return 0;
		}
		int num = 0;
		try
		{
			num = GW_Sdk_DeInit();
			if (num != 0)
			{
				LogHelper.objLog.Error("网关Sdk反初始化失败,错误码:" + num);
			}
			IsInitSdk = false;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("网关sdk反初始化异常," + ex.ToString());
			num = -1;
		}
		return num;
	}

	public int DeInt()
	{
		if (!IsInitSdk)
		{
			LogHelper.objLog.Info("gateway is deinit");
			return 0;
		}
		int num = 0;
		try
		{
			LogHelper.objLog.Info("网关SDK反初始化开始");
			num = GW_Sdk_DeInit();
			LogHelper.objLog.Info("网关SDK反初始化结束");
			if (num != 0)
			{
				LogHelper.objLog.Error("网关Sdk反初始化失败,错误码:" + num);
			}
			LogHelper.objLog.Info("网关代理反初始化开始");
			num = NativeMethods.GP_DeInit();
			LogHelper.objLog.Info("网关代理反初始化结束");
			if (num != 0)
			{
				LogHelper.objLog.Error("网关代理反初始化失败,错误码:" + num);
			}
			IsInitSdk = false;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("网关反初始化异常," + ex.ToString());
			num = -1;
		}
		return num;
	}

	private void Instance_DeviceResultCallBack(int nModuleId, int nAddressId, IntPtr pRstData, int nRstDataLen, IntPtr pUserData)
	{
		if (DeviceReceiveDataEevnt != null && nRstDataLen > 0)
		{
			byte[] array = new byte[nRstDataLen];
			Marshal.Copy(pRstData, array, 0, nRstDataLen);
			DeviceReceiveDataEevnt(nModuleId, nAddressId, array);
		}
	}

	private void Instance_EventDataCallBack(int nRecvEventId, IntPtr pEventName, IntPtr pEventType, int nNum, IntPtr pData, IntPtr pUserData)
	{
		if (EventReceiveDataEvent != null && nNum > 0)
		{
			GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] array = new GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[nNum];
			int num = Marshal.SizeOf(typeof(GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE));
			for (int i = 0; i < nNum; i++)
			{
				array[i] = (GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE)Marshal.PtrToStructure(new IntPtr(pData.ToInt64() + i * num), typeof(GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE));
			}
			EventReceiveDataEvent(nRecvEventId, "", 1, array);
		}
	}

	private void Instance_EventStatusCallBack(GatewaySdkDefine.eEVENT_TYPE pEventType, IntPtr pData, IntPtr pUserData, int nDataLen)
	{
		if (EventStatusEvent == null || pEventType == GatewaySdkDefine.eEVENT_TYPE.EVENT_CLOSE_SOLUTION_START || pEventType == GatewaySdkDefine.eEVENT_TYPE.EVENT_CLOSE_SOLUTION_FINISHED)
		{
			return;
		}
		GatewaySdkDefine.EVENT_STATUS eVENT_STATUS = default;
		if (GatewaySdkDefine.eEVENT_TYPE.EVENT_CONNECT == pEventType || GatewaySdkDefine.eEVENT_TYPE.EVENT_DISCONNECT == pEventType)
		{
			eVENT_STATUS.nModuleId = (int)Marshal.PtrToStructure(pData, typeof(int));
		}
		else if (GatewaySdkDefine.eEVENT_TYPE.EVENT_LOAD_SOLUTION_FINISHED == pEventType)
		{
			eVENT_STATUS = new GatewaySdkDefine.EVENT_STATUS
			{
				stLoadParam = (GatewaySdkDefine.LOAD_SOLUTION_FINISHED_PARAM)Marshal.PtrToStructure(pData, typeof(GatewaySdkDefine.LOAD_SOLUTION_FINISHED_PARAM))
			};
		}
		else if (GatewaySdkDefine.eEVENT_TYPE.EVENT_SAVE_SOLUTION_FINISHED == pEventType)
		{
			eVENT_STATUS = new GatewaySdkDefine.EVENT_STATUS
			{
				stSaveParam = (GatewaySdkDefine.SAVE_SOLUTION_FINISHED_PARAM)Marshal.PtrToStructure(pData, typeof(GatewaySdkDefine.SAVE_SOLUTION_FINISHED_PARAM))
			};
		}
		else if ((GatewaySdkDefine.eEVENT_TYPE)15 == pEventType)
		{
			EventStatusEvent((int)pEventType, UTF8Marshaler.GetInstance("cookie").MarshalNativeToManaged(pData));
		}
		else
		{
			switch (pEventType)
			{
			case GatewaySdkDefine.eEVENT_TYPE.GW_EVENT_ANALYZE:
			{
				int num2 = Marshal.SizeOf(typeof(GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS));
				GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS[] array2 = new GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS[nDataLen / num2];
				for (int j = 0; j < array2.Length; j++)
				{
					array2[j] = (GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS)Marshal.PtrToStructure(new IntPtr(pData.ToInt64() + j * num2), typeof(GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS));
				}
				EventReceiveDataAnalysis?.Invoke(array2);
				break;
			}
			case GatewaySdkDefine.eEVENT_TYPE.GW_EVENT_SEND:
			{
				int num = Marshal.SizeOf(typeof(GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS));
				GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS[] array = new GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS[nDataLen / num];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = (GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS)Marshal.PtrToStructure(new IntPtr(pData.ToInt64() + i * num), typeof(GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS));
				}
				SendReceiveData?.Invoke(array);
				break;
			}
			}
		}
		EventStatusEvent((int)pEventType, eVENT_STATUS);
	}

	public int GW_Prox_Init(int nPort)
	{
		return NativeMethods.GP_Init(1, nPort, nPort + 1);
	}

	public int GW_Sdk_Init(bool isSev, string strIP, int nPort)
	{
		return NativeMethods.GW_PF_Init(isSev, strIP, nPort);
	}

	public int GW_Sdk_DeInit()
	{
		return NativeMethods.GW_PF_DeInit();
	}

	private bool CheckInit()
	{
		if (!IsInitSdk)
		{
			LogHelper.objLog.Info("gateway is deinit");
			return false;
		}
		return true;
	}

	public int GW_AddModule(string strName, string strDisplayName, ref uint nModuleID)
	{
		int num = NativeMethods.GW_PF_AddModule(strName, strDisplayName, ref nModuleID);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_AddModule:strName:{strName},strDisplayName:{strDisplayName},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_DeleteModule(int nModuleID)
	{
		int num = NativeMethods.GW_PF_DeleteModule((uint)nModuleID);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_DeleteModule:nModuleID:{nModuleID},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_UpdateModule(int nModuleID, string strDisplayName)
	{
		int num = NativeMethods.GW_PF_UpdateModule((uint)nModuleID, strDisplayName);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_UpdateModule:nModuleID:{nModuleID},strDisplayName:{strDisplayName},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_GetModuleInfo(uint nModuleID, ref GatewaySdkDefine.MODULE_INFO stModuleInfo)
	{
		int num = NativeMethods.GW_PF_GetModuleInfo(nModuleID, ref stModuleInfo);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_GetModuleInfo:nModuleID:{nModuleID},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		return num;
	}

	public int GW_AddModuleAddress(uint nModuleID, string addressName, ref int nAddressId)
	{
		int num = NativeMethods.GW_PF_AddModuleAddress(nModuleID, addressName, ref nAddressId);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_AddModuleAddress:nModuleID:{nModuleID},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_DeleteModuleAddress(uint nModuleID, uint nAddressId)
	{
		int num = NativeMethods.GW_PF_DeleteModuleAddress(nModuleID, nAddressId);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_DeleteModuleAddress:nModuleID:{nModuleID},nAddressId:{nAddressId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_SetModuleParam(int nModuleId, string paramKey, string paramValue, int nAddressId = -1)
	{
		GatewaySdkDefine.PARAM_VALUE_INFO_LIST moduleParamList = new GatewaySdkDefine.PARAM_VALUE_INFO_LIST
		{
			nParamNum = 1
		};
		GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO gW_PF_PARAM_VALUE_INFO = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(paramKey, 128),
			strParamValue = StringUtil.UTF8GetFixLenBytes(paramValue, 512)
		};
		moduleParamList.stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128];
		moduleParamList.stModuleParam[0] = gW_PF_PARAM_VALUE_INFO;
		int num = GW_SetModuleParams((uint)nModuleId, moduleParamList, nAddressId);
		if (num != 0)
		{
			LogHelper.objLog.Error($"SetParamValue:ModuleId:{nModuleId},Param:{paramKey},Value:{paramValue},AddressId:{nAddressId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_GetModuleParam(int nModuleId, string paramKey, ref string paramValue, int nAddressId = -1)
	{
		GatewaySdkDefine.PARAM_VALUE_INFO_LIST ModuleParamList = new GatewaySdkDefine.PARAM_VALUE_INFO_LIST
		{
			nParamNum = 1
		};
		GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO gW_PF_PARAM_VALUE_INFO = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(paramKey, 128)
		};
		ModuleParamList.stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128];
		ModuleParamList.stModuleParam[0] = gW_PF_PARAM_VALUE_INFO;
		int num = GW_GetModuleParamList((uint)nModuleId, ref ModuleParamList, nAddressId);
		if (num == 0)
		{
			paramValue = StringUtil.UTF8GetString(ModuleParamList.stModuleParam[0].strParamValue);
		}
		else
		{
			LogHelper.objLog.Error($"GetParamValue:ModuleId:{nModuleId},Param:{paramKey},AddressId:{nAddressId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		return num;
	}

	public int GW_SetModuleParams(uint nModuleId, GatewaySdkDefine.PARAM_VALUE_INFO_LIST ModuleParamList, int nAddressId = -1)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GatewaySdkDefine.PARAM_VALUE_INFO_LIST)));
		Marshal.StructureToPtr(ModuleParamList, intPtr, fDeleteOld: true);
		int result = NativeMethods.GW_PF_SetModuleParam(nModuleId, intPtr, nAddressId);
		Marshal.FreeHGlobal(intPtr);
		return result;
	}

	public int GW_GetModuleParamList(uint nModuleId, ref GatewaySdkDefine.PARAM_VALUE_INFO_LIST ModuleParamList, int nAddressId = -1)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(ModuleParamList));
		Marshal.StructureToPtr(ModuleParamList, intPtr, fDeleteOld: true);
		int result = NativeMethods.GW_PF_GetModuleParam(nModuleId, intPtr, nAddressId);
		ModuleParamList = (GatewaySdkDefine.PARAM_VALUE_INFO_LIST)Marshal.PtrToStructure(intPtr, typeof(GatewaySdkDefine.PARAM_VALUE_INFO_LIST));
		Marshal.FreeHGlobal(intPtr);
		return result;
	}

	public int GW_GetAllModuleParam(uint nModuleId, ref GatewaySdkDefine.PARAM_VALUE_INFO_LIST ModuleParamList, int nAddressId = -1)
	{
		IntPtr zero = IntPtr.Zero;
		zero = Marshal.AllocHGlobal(Marshal.SizeOf(ModuleParamList));
		Marshal.StructureToPtr(ModuleParamList, zero, fDeleteOld: true);
		int result = NativeMethods.GW_PF_GetAllParam(nModuleId, zero, nAddressId);
		ModuleParamList = (GatewaySdkDefine.PARAM_VALUE_INFO_LIST)Marshal.PtrToStructure(zero, typeof(GatewaySdkDefine.PARAM_VALUE_INFO_LIST));
		Marshal.FreeHGlobal(zero);
		return result;
	}

	public int GW_SendData(int nModuleId, string msg, int type = 2, int length = 0, int nAddressId = -1)
	{
		int num = -1;
		num = type switch
		{
			0 => NativeMethods.GW_PF_WriteInt((uint)nModuleId, (uint)nAddressId, length, msg), 
			1 => NativeMethods.GW_PF_WriteFloat((uint)nModuleId, (uint)nAddressId, length, msg), 
			_ => NativeMethods.GW_PF_WriteString((uint)nModuleId, nAddressId, msg), 
		};
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_SendData:ModuleId:{nModuleId},AddressId:{nAddressId},SendData:{msg},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		return num;
	}

	public int GW_SendByteData(int nModuleId, byte[] tempBytes, int nAddressId = -1)
	{
		IntPtr intPtr = IntPtr.Zero;
		int num = 0;
		try
		{
			if (tempBytes == null || tempBytes.Length == 0)
			{
				return -1;
			}
			int num2 = tempBytes.Length;
			intPtr = Marshal.AllocHGlobal(num2);
			Marshal.Copy(tempBytes, 0, intPtr, tempBytes.Length);
			num = NativeMethods.GW_PF_WriteBytes((uint)nModuleId, nAddressId, (uint)num2, intPtr);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_SendData:ModuleId:{nModuleId},AddressId:{nAddressId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GW_SendByteData is exception," + ex.ToString());
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(intPtr);
				intPtr = IntPtr.Zero;
			}
		}
		return num;
	}

	/// <summary>
	/// 浏览 OPC UA 节点的子节点（新增能力，非原厂对标；原厂网关无此命令）。
	/// 每项 <c>nodeId\tbrowseName\tnodeClass</c>，供地址空间树使用。
	/// </summary>
	public int GW_BrowseNodes(uint nModuleId, string strNodeId, ref string[] children, ref string error)
	{
		return SevGatewayRuntime.Instance.BrowseAddressNodes(nModuleId, strNodeId, out children, out error);
	}

	/// <summary>
	/// 读 OPC UA 节点元数据（新增能力，非原厂对标）：数据类型、是否数组、访问级别、显示名、描述。
	/// 供调试列表的类型/权限列与新建地址自动类型使用。
	/// </summary>
	public int GW_ReadNodeInfo(uint nModuleId, string strNodeId, ref int valueType, ref int arrayLength,
		ref string accessLevel, ref string displayName, ref string description, ref string error)
	{
		return SevGatewayRuntime.Instance.ReadOpcUaNodeInfo(nModuleId, strNodeId,
			out valueType, out arrayLength, out accessLevel, out displayName, out description, out error);
	}

	/// <summary>
	/// 按 NodeId 直接写值（调试用，新增能力）：不依赖地址记录。
	/// </summary>
	public int GW_WriteNodeByNodeId(uint nModuleId, string strNodeId, string strText,
		int valueType, int arrayLength, ref string error)
	{
		return SevGatewayRuntime.Instance.WriteOpcUaNodeByNodeId(nModuleId, strNodeId, strText,
			valueType, arrayLength, out error);
	}

	/// <summary>
	/// 按 NodeId 直接读值（调试用，新增能力）：返回格式化文本，不依赖地址记录。
	/// </summary>
	public int GW_ReadNodeByNodeId(uint nModuleId, string strNodeId, ref string text, ref string error)
	{
		return SevGatewayRuntime.Instance.ReadOpcUaNodeByNodeId(nModuleId, strNodeId, out text, out error);
	}

	public int GW_ReadData(uint nModuleId, uint nAddressId, int nSize, ref byte[] dataByte)
	{
		IntPtr intPtr = IntPtr.Zero;
		int num = 0;
		try
		{
			int nDataLength = 0;
			intPtr = Marshal.AllocHGlobal(10 * nSize);
			byte[] array = new byte[10 * nSize];
			Marshal.Copy(array, 0, intPtr, array.Length);
			uint nDataSize = Convert.ToUInt32(10 * nSize);
			num = NativeMethods.GW_PF_ReadData(nModuleId, nAddressId, nDataSize, ref nDataLength, intPtr);
			if (num == -536870894)
			{
				Marshal.FreeCoTaskMem(intPtr);
				intPtr = Marshal.AllocHGlobal(nDataLength);
				byte[] array2 = new byte[nDataLength];
				Marshal.Copy(array2, 0, intPtr, array2.Length);
				nDataSize = Convert.ToUInt32(nDataLength);
				num = NativeMethods.GW_PF_ReadData(nModuleId, nAddressId, nDataSize, ref nDataLength, intPtr);
			}
			if (num == 0)
			{
				if (dataByte.Length != nDataLength)
				{
					dataByte = new byte[nDataLength];
				}
				Marshal.Copy(intPtr, dataByte, 0, nDataLength);
				LogHelper.objLog.Error("GW_ReadData is success, Data Length:" + nDataLength);
			}
			else
			{
				LogHelper.objLog.Error("GW_ReadData is failed: ptr is NULL!");
			}
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("GW_SendByteData is exception," + ex.ToString());
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(intPtr);
				intPtr = IntPtr.Zero;
			}
		}
		return num;
	}

	public int GW_GetSvcSerialMode(ref string serialMode)
	{
		IntPtr intPtr = IntPtr.Zero;
		int num = 0;
		try
		{
			intPtr = Marshal.AllocHGlobal(16);
			int nDataLen = 0;
			num = NativeMethods.GW_PF_GetSvcSerialMode(intPtr, 16, ref nDataLen);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_GetSvcSerialMode:ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
			byte[] array = new byte[nDataLen];
			Marshal.Copy(intPtr, array, 0, nDataLen);
			serialMode = Encoding.UTF8.GetString(array);
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("GW_GetSvcSerialMode is exception," + ex.ToString());
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(intPtr);
				intPtr = IntPtr.Zero;
			}
		}
		return num;
	}

	public int GW_SetSvcSerialMode(string serialMode)
	{
		int num = NativeMethods.GW_PF_SetSvcSerialMode(serialMode);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_SetSvcSerialMode:serialMode:{serialMode},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_AddRecvEvent(string strRecvEventName, ref uint nRecvEventId)
	{
		int num = NativeMethods.GW_PF_AddRecvEvent(strRecvEventName, ref nRecvEventId);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_PF_AddRecvEvent:strName:{strRecvEventName},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_DeleteRecvEvent(int nRecvEventId)
	{
		int num = NativeMethods.GW_PF_DeleteRecvEvent((uint)nRecvEventId);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_PF_DeleteRecvEvent:nRecvEventId:{nRecvEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_SetRecvInfo(int nRecvEventId, GatewaySdkDefine.RECV_EVENT_PARAM eventInfo, int reply, string replySep)
	{
		int num = 0;
		try
		{
			GatewaySdkDefine.PARAM_VALUE_INFO_LIST moduleParamList = new GatewaySdkDefine.PARAM_VALUE_INFO_LIST
			{
				nParamNum = 10,
				stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128]
			};
			moduleParamList.stModuleParam[0].strParamName = GetBytes_UTF8(128u, "EventName");
			moduleParamList.stModuleParam[0].strParamValue = PadingBytes(512u, eventInfo.byEventName);
			moduleParamList.stModuleParam[1].strParamName = GetBytes_UTF8(128u, "EventType");
			ref GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO reference = ref moduleParamList.stModuleParam[1];
			int eRecvEventType = (int)eventInfo.eRecvEventType;
			reference.strParamValue = GetBytes_UTF8(512u, eRecvEventType.ToString());
			moduleParamList.stModuleParam[2].strParamName = GetBytes_UTF8(128u, "HandleType");
			ref GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO reference2 = ref moduleParamList.stModuleParam[2];
			eRecvEventType = (int)eventInfo.eHandleType;
			reference2.strParamValue = GetBytes_UTF8(512u, eRecvEventType.ToString());
			moduleParamList.stModuleParam[3].strParamName = GetBytes_UTF8(128u, "EventMark");
			moduleParamList.stModuleParam[3].strParamValue = PadingBytes(512u, eventInfo.byEventType);
			moduleParamList.stModuleParam[4].strParamName = GetBytes_UTF8(128u, "AnalysisSeparator");
			moduleParamList.stModuleParam[4].strParamValue = PadingBytes(512u, eventInfo.bySeparator);
			moduleParamList.stModuleParam[5].strParamName = GetBytes_UTF8(128u, "SelectDeviceID");
			moduleParamList.stModuleParam[5].strParamValue = GetBytes_UTF8(512u, eventInfo.nModuleId.ToString());
			moduleParamList.stModuleParam[6].strParamName = GetBytes_UTF8(128u, "SelectAddressID");
			moduleParamList.stModuleParam[6].strParamValue = GetBytes_UTF8(512u, eventInfo.nAddressId.ToString());
			moduleParamList.stModuleParam[7].strParamName = GetBytes_UTF8(128u, "CompareSize");
			moduleParamList.stModuleParam[7].strParamValue = GetBytes_UTF8(512u, eventInfo.nCompareSize.ToString());
			moduleParamList.stModuleParam[8].strParamName = GetBytes_UTF8(128u, "ReplyDevice");
			moduleParamList.stModuleParam[8].strParamValue = GetBytes_UTF8(512u, reply.ToString());
			moduleParamList.stModuleParam[9].strParamName = GetBytes_UTF8(128u, "ReplySeparator");
			moduleParamList.stModuleParam[9].strParamValue = GetBytes_UTF8(512u, replySep);
			num = GW_SetEventParams(nRecvEventId, moduleParamList);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GW_PF_SetRecvEventInputRule is exception," + ex.ToString());
			num = -1;
			throw ex;
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_GetRecvEventInfo(int nRecvEventId, ref GatewaySdkDefine.RECV_EVENT_PARAM pUpdateEventParam)
	{
		int num = 0;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GatewaySdkDefine.RECV_EVENT_PARAM)));
		try
		{
			num = 0;
			if (num == 0)
			{
				pUpdateEventParam = (GatewaySdkDefine.RECV_EVENT_PARAM)Marshal.PtrToStructure(intPtr, typeof(GatewaySdkDefine.RECV_EVENT_PARAM));
			}
			else
			{
				LogHelper.objLog.Error($"GW_PF_GetRecvEventInfo:nRecvEventId:{nRecvEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
			Marshal.FreeHGlobal(intPtr);
			return num;
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("GW_PF_GetRecvEventInfo is exception," + ex.ToString());
			throw ex;
		}
	}

	public int GW_SetRecvInputRule(int nRecvEventId, GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE[] inputRules)
	{
		if (inputRules == null)
		{
			return -1;
		}
		int num = 0;
		try
		{
			num = NativeMethods.GW_PF_SetRecvEventInputRule((uint)nRecvEventId, inputRules, inputRules.Length);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_SetRecvInputRule:nRecvEventId:{nRecvEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GW_PF_SetRecvEventInputRule is exception," + ex.ToString());
			num = -1;
			throw ex;
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_GetRecvInputRule(int nRecvEventId, ref GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE[] InputRuleList)
	{
		int num = -1;
		int num2 = Marshal.SizeOf(typeof(GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE));
		IntPtr intPtr = Marshal.AllocHGlobal(num2);
		try
		{
			int pRealNum = 0;
			num = NativeMethods.GW_PF_GetRecvEventInputRule((uint)nRecvEventId, intPtr, pRealNum, ref pRealNum);
			if (num != 0 && pRealNum > 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				intPtr = Marshal.AllocHGlobal(num2 * pRealNum);
				InputRuleList = new GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE[pRealNum];
				num = NativeMethods.GW_PF_GetRecvEventInputRule((uint)nRecvEventId, intPtr, pRealNum, ref pRealNum);
				if (num == 0)
				{
					for (int i = 0; i < pRealNum; i++)
					{
						InputRuleList[i] = (GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE)Marshal.PtrToStructure(new IntPtr(intPtr.ToInt64() + i * num2), typeof(GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE));
					}
				}
				else
				{
					LogHelper.objLog.Error($"GW_PF_GetRecvEventInputRule:nRecvEventId:{nRecvEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
				}
				Marshal.FreeHGlobal(intPtr);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"GW_PF_GetRecvEventOutputRule exception:{ex.ToString()}");
		}
		return num;
	}

	public int GW_SetRecvOutputRule(int nRecvEventId, GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[] outputRule)
	{
		int num = 0;
		try
		{
			num = NativeMethods.GW_PF_SetRecvEventOutputRule((uint)nRecvEventId, outputRule, outputRule.Length);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_PF_SetRecvEventOutputRule:nRecvEventId:{nRecvEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GW_PF_SetRecvEventOutputRule is exception," + ex.ToString());
			num = -1;
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_SetRecvInputByteRule(int nRecvEventId, GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE[] inputByteRule)
	{
		int num = 0;
		try
		{
			num = NativeMethods.GW_PF_SetRecvEventInputBytesParam((uint)nRecvEventId, inputByteRule, inputByteRule.Length);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_PF_SetRecvEventOutputRule:nRecvEventId:{nRecvEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GW_PF_SetRecvEventOutputRule is exception," + ex.ToString());
			num = -1;
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_GetRecvEventInputBytesParam(int nRecvEventId, ref GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE[] InputBytesRule)
	{
		int num = -1;
		int num2 = Marshal.SizeOf(typeof(GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE));
		IntPtr intPtr = Marshal.AllocHGlobal(num2);
		try
		{
			int pRealNum = 0;
			num = NativeMethods.GW_PF_GetRecvEventInputBytesParam((uint)nRecvEventId, intPtr, pRealNum, ref pRealNum);
			if (num != 0 && pRealNum > 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				intPtr = Marshal.AllocHGlobal(num2 * pRealNum);
				InputBytesRule = new GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE[pRealNum];
				num = NativeMethods.GW_PF_GetRecvEventInputBytesParam((uint)nRecvEventId, intPtr, pRealNum, ref pRealNum);
				if (num == 0)
				{
					for (int i = 0; i < pRealNum; i++)
					{
						InputBytesRule[i] = (GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE)Marshal.PtrToStructure(new IntPtr(intPtr.ToInt64() + i * num2), typeof(GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE));
					}
				}
				else
				{
					LogHelper.objLog.Error($"GW_PF_GetRecvEventInputBytesParam:nRecvEventId:{nRecvEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
				}
				Marshal.FreeHGlobal(intPtr);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"GW_PF_GetRecvEventOutputRule exception:{ex.ToString()}");
		}
		return num;
	}

	public int GW_SetRecvScript(int nRecvEventId, string scriptPath, ref GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[] outputRules)
	{
		if (string.IsNullOrEmpty(scriptPath))
		{
			return -1;
		}
		int num = GW_SetEventSingleParam(nRecvEventId, "SrciptPath", scriptPath);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_PF_SetRecvEventSrciptPath:nRecvEventId:{nRecvEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			return num;
		}
		string separator = "";
		num = GW_GetRecvEventOutputRule(nRecvEventId, ref separator, ref outputRules);
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_GetRecvEventSrciptPath(int nRecvEventId, ref string pReplySeparator)
	{
		int num = 0;
		try
		{
			num = GW_GetEventSingleParam(nRecvEventId, "SrciptPath", ref pReplySeparator);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_PF_GetRecvEventSrciptPath:nRecvEventId:{nRecvEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
				return num;
			}
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error($"GW_PF_GetRecvEventSrciptPath exception:{ex.ToString()}");
		}
		return num;
	}

	public int GW_GetRecvEventOutputRule(int nRecvEventId, ref string separator, ref GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[] outputRules)
	{
		int num = -1;
		int num2 = Marshal.SizeOf(typeof(GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE));
		IntPtr intPtr = Marshal.AllocHGlobal(num2);
		try
		{
			int pRealNum = 0;
			num = NativeMethods.GW_PF_GetRecvEventOutputRule((uint)nRecvEventId, intPtr, pRealNum, ref pRealNum);
			if (num != 0 && pRealNum > 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				intPtr = Marshal.AllocHGlobal(num2 * pRealNum);
				outputRules = new GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[pRealNum];
				num = NativeMethods.GW_PF_GetRecvEventOutputRule((uint)nRecvEventId, intPtr, pRealNum, ref pRealNum);
				if (num == 0)
				{
					for (int i = 0; i < pRealNum; i++)
					{
						outputRules[i] = (GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE)Marshal.PtrToStructure(new IntPtr(intPtr.ToInt64() + i * num2), typeof(GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE));
					}
				}
				else
				{
					LogHelper.objLog.Error($"GW_PF_GetRecvEventOutputRule:nRecvEventId:{nRecvEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
				}
				Marshal.FreeHGlobal(intPtr);
			}
			GW_GetEventSingleParam(nRecvEventId, "ReplySeparator", ref separator);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"GW_PF_GetRecvEventOutputRule exception:{ex.ToString()}");
		}
		return num;
	}

	public int GW_SetEventSingleParam(int eventID, string paramKey, string paramValue)
	{
		GatewaySdkDefine.PARAM_VALUE_INFO_LIST moduleParamList = new GatewaySdkDefine.PARAM_VALUE_INFO_LIST
		{
			nParamNum = 1,
			stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128]
		};
		moduleParamList.stModuleParam[0].strParamName = GetBytes_UTF8(128u, paramKey);
		moduleParamList.stModuleParam[0].strParamValue = GetBytes_UTF8(512u, paramValue);
		return GW_SetEventParams(eventID, moduleParamList);
	}

	public int GW_SetEventParams(int eventID, GatewaySdkDefine.PARAM_VALUE_INFO_LIST ModuleParamList)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(ModuleParamList));
		Marshal.StructureToPtr(ModuleParamList, intPtr, fDeleteOld: true);
		int result = NativeMethods.GW_PF_SetNormalParam((uint)eventID, intPtr);
		Marshal.FreeHGlobal(intPtr);
		return result;
	}

	public int GW_GetEventSingleParam(int eventID, string paramKey, ref string paramValue)
	{
		int num = 0;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			GatewaySdkDefine.PARAM_VALUE_INFO_LIST structure = default;
			intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
			structure.nParamNum = 1;
			structure.stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128];
			structure.stModuleParam[0].strParamName = GetBytes_UTF8(128u, paramKey);
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: true);
			num = NativeMethods.GW_PF_GetNormalParam(eventID, intPtr);
			if (num == 0)
			{
				paramValue = StringUtil.UTF8GetString(((GatewaySdkDefine.PARAM_VALUE_INFO_LIST)Marshal.PtrToStructure(intPtr, typeof(GatewaySdkDefine.PARAM_VALUE_INFO_LIST))).stModuleParam[0].strParamValue);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GW_GetEventSingleParam Error," + ex.ToString());
			num = -1;
			return num;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
		return num;
	}

	public int GW_AddSendEvent(string strSendEventName, ref uint nSendEventId)
	{
		int num = NativeMethods.GW_PF_AddSendEvent(strSendEventName, ref nSendEventId);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_PF_AddSendEvent:strName:{strSendEventName},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_DeleteSendEvent(int nSendEventId)
	{
		int num = NativeMethods.GW_PF_DeleteSendEvent((uint)nSendEventId);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_PF_DeleteSendEvent:nRecvEventId:{nSendEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_SetSendInfo(int nSendEventId, GatewaySdkDefine.SEND_EVENT_PARAM eventInfo)
	{
		int num = 0;
		try
		{
			GatewaySdkDefine.PARAM_VALUE_INFO_LIST moduleParamList = new GatewaySdkDefine.PARAM_VALUE_INFO_LIST
			{
				nParamNum = 5,
				stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128]
			};
			moduleParamList.stModuleParam[0].strParamName = GetBytes_UTF8(128u, "EventName");
			moduleParamList.stModuleParam[0].strParamValue = PadingBytes(512u, eventInfo.bySendEventName);
			moduleParamList.stModuleParam[1].strParamName = GetBytes_UTF8(128u, "EventType");
			ref GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO reference = ref moduleParamList.stModuleParam[1];
			int eSendEventType = (int)eventInfo.eSendEventType;
			reference.strParamValue = GetBytes_UTF8(512u, eSendEventType.ToString());
			moduleParamList.stModuleParam[2].strParamName = GetBytes_UTF8(128u, "HandleType");
			ref GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO reference2 = ref moduleParamList.stModuleParam[2];
			eSendEventType = (int)eventInfo.eHandleType;
			reference2.strParamValue = GetBytes_UTF8(512u, eSendEventType.ToString());
			moduleParamList.stModuleParam[3].strParamName = GetBytes_UTF8(128u, "SelectDeviceID");
			moduleParamList.stModuleParam[3].strParamValue = GetBytes_UTF8(512u, eventInfo.nModuleId.ToString());
			moduleParamList.stModuleParam[4].strParamName = GetBytes_UTF8(128u, "SelectAddressID");
			moduleParamList.stModuleParam[4].strParamValue = GetBytes_UTF8(512u, eventInfo.nAddressId.ToString());
			num = GW_SetEventParams(nSendEventId, moduleParamList);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GW_PF_UpdateSendEvent is exception," + ex.ToString());
			num = -1;
			throw ex;
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_GetSendEventInfo(int nRecvEventId, ref GatewaySdkDefine.SEND_EVENT_PARAM pUpdateEventParam)
	{
		return 0;
	}

	public int GW_SetSendInputRule(int nSendEventId, GatewaySdkDefine.SEND_EVENT_INPUT_RULE[] inputRules)
	{
		if (inputRules == null)
		{
			return -1;
		}
		int num = 0;
		try
		{
			num = NativeMethods.GW_PF_SetSendEventInputRule((uint)nSendEventId, inputRules, inputRules.Length);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_PF_SetSendEventInputRule:nSendEventId:{nSendEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GW_PF_SetRecvEventInputRule is exception," + ex.ToString());
			num = -1;
			throw ex;
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_SetSendOutputRule(int nSendEventId, GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE[] outputRule)
	{
		int num = 0;
		try
		{
			num = NativeMethods.GW_PF_SetSendEventOutputRule((uint)nSendEventId, outputRule, outputRule.Length);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_PF_SetSendEventOutputRule:nSendEventId:{nSendEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GW_PF_SetSendEventOutputRule is exception," + ex.ToString());
			num = -1;
		}
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_SetSendScript(int nSendEventId, string scriptPath, ref GatewaySdkDefine.SEND_EVENT_INPUT_RULE[] outputRules)
	{
		if (string.IsNullOrEmpty(scriptPath))
		{
			return -1;
		}
		int num = GW_SetEventSingleParam(nSendEventId, "SrciptPath", scriptPath);
		if (num != 0)
		{
			LogHelper.objLog.Error($"GW_PF_SetSendEventSrciptPath:nSendEventId:{nSendEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			return num;
		}
		string pDirectOutputSeparator = "";
		num = GW_GetSendEventInputRule(nSendEventId, ref pDirectOutputSeparator, ref outputRules);
		if (num == 0)
		{
			ParamSeted = true;
		}
		return num;
	}

	public int GW_GetSendEventSrciptPath(int nSendEventID, ref string pReplySeparator)
	{
		int num = 0;
		try
		{
			num = GW_GetEventSingleParam(nSendEventID, "SrciptPath", ref pReplySeparator);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_PF_GetRecvEventSrciptPath:nRecvEventId:{nSendEventID},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
				return num;
			}
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error($"GW_PF_GetSendEventSrciptPath exception:{ex.ToString()}");
		}
		return num;
	}

	public int GW_GetSendEventOutputRule(int nSendEventId, ref string separator, ref GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE[] outputRules)
	{
		int num = -1;
		int num2 = Marshal.SizeOf(typeof(GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE));
		IntPtr intPtr = Marshal.AllocHGlobal(num2);
		try
		{
			int pRealNum = 0;
			num = NativeMethods.GW_PF_GetSendEventOutputRule((uint)nSendEventId, intPtr, pRealNum, ref pRealNum);
			if (num != 0 && pRealNum > -1)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = Marshal.AllocHGlobal(num2 * pRealNum);
				outputRules = new GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE[pRealNum];
				num = NativeMethods.GW_PF_GetSendEventOutputRule((uint)nSendEventId, intPtr, pRealNum, ref pRealNum);
				if (num == 0)
				{
					for (int i = 0; i < pRealNum; i++)
					{
						outputRules[i] = (GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE)Marshal.PtrToStructure(new IntPtr(intPtr.ToInt64() + i * num2), typeof(GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE));
					}
				}
				else
				{
					LogHelper.objLog.Error($"GW_GetSendEventOutputRule:nRecvEventId:{nSendEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
				}
				Marshal.FreeHGlobal(intPtr);
			}
			GW_GetEventSingleParam(nSendEventId, "Separator", ref separator);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"GW_GetSendEventOutputRule exception:{ex.ToString()}");
		}
		return num;
	}

	public int GW_GetSendEventInputRule(int nSendEventId, ref string pDirectOutputSeparator, ref GatewaySdkDefine.SEND_EVENT_INPUT_RULE[] OutputRuleList)
	{
		int num = -1;
		int num2 = Marshal.SizeOf(typeof(GatewaySdkDefine.SEND_EVENT_INPUT_RULE));
		IntPtr intPtr = Marshal.AllocHGlobal(num2);
		try
		{
			int pRealNum = 0;
			num = NativeMethods.GW_PF_GetSendEventInputRule((uint)nSendEventId, intPtr, pRealNum, ref pRealNum);
			if (num != 0 && pRealNum > 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				intPtr = Marshal.AllocHGlobal(num2 * pRealNum);
				GatewaySdkDefine.SEND_EVENT_INPUT_RULE[] array = new GatewaySdkDefine.SEND_EVENT_INPUT_RULE[pRealNum];
				num = NativeMethods.GW_PF_GetSendEventInputRule((uint)nSendEventId, intPtr, pRealNum, ref pRealNum);
				if (num == 0)
				{
					for (int i = 0; i < pRealNum; i++)
					{
						IntPtr ptr = new IntPtr(intPtr.ToInt64() + i * Marshal.SizeOf(typeof(GatewaySdkDefine.SEND_EVENT_INPUT_RULE)));
						array[i] = (GatewaySdkDefine.SEND_EVENT_INPUT_RULE)Marshal.PtrToStructure(ptr, typeof(GatewaySdkDefine.SEND_EVENT_INPUT_RULE));
					}
					OutputRuleList = array;
				}
				else
				{
					LogHelper.objLog.Error($"GW_GetSendEventInputRule:nRecvEventId:{nSendEventId},ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
				}
				Marshal.FreeHGlobal(intPtr);
			}
			GW_GetEventSingleParam(nSendEventId, "Separator", ref pDirectOutputSeparator);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"GW_GetSendEventInputRule exception:{ex.ToString()}");
		}
		return num;
	}

	public int GW_SaveSolution(string savePath)
	{
		int num = -1;
		try
		{
			num = NativeMethods.GW_PF_SaveSolution(savePath);
			if (num != 0)
			{
				LogHelper.objLog.Error(string.Format("SaveSolution:SavePath:{0}", savePath, ErrorCodeInfo.GetErrorInfo(num)));
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GW_SaveSolution is exception," + ex.ToString());
		}
		return num;
	}

	public int GW_LoadSolution(string fileName)
	{
		int result = 0;
		try
		{
			result = NativeMethods.GW_PF_LoadSolution(fileName);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GW_LoadSolution is exception," + ex.ToString());
		}
		return result;
	}

	public int GetAllModules(ref GatewaySdkDefine.GW_PF_MODULE_INFO[] ModuleInfoList)
	{
		int num = 0;
		IntPtr zero = IntPtr.Zero;
		try
		{
			GatewaySdkDefine.GW_PF_MODULE_INFO structure = default;
			zero = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
			int num2 = 0;
			int nRealNum = 0;
			num = GW_GetAllModules(zero, num2, ref nRealNum);
			if (num != 0)
			{
				if (nRealNum <= 0 || nRealNum == num2)
				{
					Marshal.FreeHGlobal(zero);
					return num;
				}
				Marshal.FreeHGlobal(zero);
				zero = IntPtr.Zero;
				zero = Marshal.AllocHGlobal(Marshal.SizeOf(structure) * nRealNum);
				num2 = nRealNum;
				num = GW_GetAllModules(zero, num2, ref nRealNum);
			}
			GatewaySdkDefine.GW_PF_MODULE_INFO[] array = new GatewaySdkDefine.GW_PF_MODULE_INFO[num2];
			if (num == 0)
			{
				for (int i = 0; i < nRealNum; i++)
				{
					IntPtr ptr = new IntPtr(zero.ToInt64() + i * Marshal.SizeOf(typeof(GatewaySdkDefine.GW_PF_MODULE_INFO)));
					array[i] = (GatewaySdkDefine.GW_PF_MODULE_INFO)Marshal.PtrToStructure(ptr, typeof(GatewaySdkDefine.GW_PF_MODULE_INFO));
				}
			}
			Marshal.FreeHGlobal(zero);
			ModuleInfoList = array;
			return num;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GetAllModules Error," + ex.ToString());
			return -1;
		}
	}

	public int GetAllAddressInfo(int nModuleId, ref GatewaySdkDefine.ADDRESS_INFO[] AddressInfoList)
	{
		int num = 0;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			GatewaySdkDefine.ADDRESS_INFO structure = default;
			intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
			int num2 = 0;
			int nRealNum = 0;
			num = GW_GetAllAddressInfo(nModuleId, intPtr, num2, ref nRealNum);
			if (num != 0)
			{
				if (nRealNum <= 0 || nRealNum == num2)
				{
					return num;
				}
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure) * nRealNum);
				num2 = nRealNum;
				num = GW_GetAllAddressInfo(nModuleId, intPtr, num2, ref nRealNum);
			}
			GatewaySdkDefine.ADDRESS_INFO[] array = new GatewaySdkDefine.ADDRESS_INFO[num2];
			if (num == 0)
			{
				for (int i = 0; i < nRealNum; i++)
				{
					IntPtr ptr = new IntPtr(intPtr.ToInt64() + i * Marshal.SizeOf(typeof(GatewaySdkDefine.ADDRESS_INFO)));
					array[i] = (GatewaySdkDefine.ADDRESS_INFO)Marshal.PtrToStructure(ptr, typeof(GatewaySdkDefine.ADDRESS_INFO));
				}
			}
			AddressInfoList = array;
			return num;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GetAllAddressInfo Error," + ex.ToString());
			return -1;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public int GetEventId(int nEventTyp, ref GatewaySdkDefine.EVENT_ID pstEventIdList)
	{
		int num = 0;
		try
		{
			return NativeMethods.GW_PF_GetEventId(nEventTyp, ref pstEventIdList);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GetEventId Error," + ex.ToString());
			return -1;
		}
	}

	public int GetEventParamType(GatewaySdkDefine.EVENT_ID RecvEventIdList, int nEventType, ref Dictionary<int, Dictionary<string, string>> RecvParamList)
	{
		int num = 0;
		if (RecvEventIdList.nParamNum == 0 || RecvEventIdList.EventID == null)
		{
			return num;
		}
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			for (int i = 0; i < RecvEventIdList.nParamNum; i++)
			{
				GatewaySdkDefine.PARAM_VALUE_INFO_LIST structure = default;
				intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
				structure.nParamNum = 1;
				structure.stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128];
				structure.stModuleParam[0].strParamName = GetBytes_UTF8(128u, "HandleType");
				Marshal.StructureToPtr(structure, intPtr, fDeleteOld: true);
				num = NativeMethods.GW_PF_GetNormalParam(RecvEventIdList.EventID[i], intPtr);
				if (num == 0)
				{
					string text = StringUtil.UTF8GetString(((GatewaySdkDefine.PARAM_VALUE_INFO_LIST)Marshal.PtrToStructure(intPtr, typeof(GatewaySdkDefine.PARAM_VALUE_INFO_LIST))).stModuleParam[0].strParamValue);
					Dictionary<string, string> AllEventParam = new Dictionary<string, string>();
					if (text == "2")
					{
						GetAllEventParam(RecvEventIdList.EventID[i], nEventType, ref AllEventParam);
					}
					else
					{
						GetAllEventParam(RecvEventIdList.EventID[i], nEventType, ref AllEventParam);
					}
					RecvParamList.Add(RecvEventIdList.EventID[i], AllEventParam);
				}
			}
			return num;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GetRecvParamType Error," + ex.ToString());
			return -1;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public int GetAllEventParam(int nEventId, int nNodetype, ref Dictionary<string, string> AllEventParam)
	{
		int num = 0;
		string[] array = null;
		switch (nNodetype)
		{
		case 3:
			array = new string[7] { "EventName", "HandleType", "EventType", "SelectDeviceID", "SelectAddressID", "Separator", "SrciptPath" };
			break;
		case 2:
			array = new string[13]
			{
				"EventName", "HandleType", "EventType", "SelectDeviceID", "SelectAddressID", "EventMark", "AnalysisSeparator", "CompareSize", "ReplyDevice", "ReplySeparator",
				"SrciptPath", "AsciiToHex", "Logic"
			};
			break;
		case 4:
			array = new string[9] { "SelectDeviceID", "SelectAddressID", "HeartType", "Int0", "Int1", "String0", "String1", "Interval", "Enable" };
			break;
		}
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			GatewaySdkDefine.PARAM_VALUE_INFO_LIST structure = default;
			intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
			structure.nParamNum = array.Length;
			structure.stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128];
			for (int i = 0; i < array.Length; i++)
			{
				structure.stModuleParam[i].strParamName = GetBytes_UTF8(128u, array[i]);
			}
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: true);
			num = NativeMethods.GW_PF_GetNormalParam(nEventId, intPtr);
			if (num == 0)
			{
				structure = (GatewaySdkDefine.PARAM_VALUE_INFO_LIST)Marshal.PtrToStructure(intPtr, typeof(GatewaySdkDefine.PARAM_VALUE_INFO_LIST));
				for (int j = 0; j < array.Length; j++)
				{
					string value = StringUtil.UTF8GetString(structure.stModuleParam[j].strParamValue);
					string key = StringUtil.UTF8GetString(structure.stModuleParam[j].strParamName);
					AllEventParam.Add(key, value);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GetRecvParam Error," + ex.ToString());
			num = -1;
			return num;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
		return num;
	}

	public int GetAllHeartParam(GatewaySdkDefine.EVENT_ID HeartIdList, ref Dictionary<int, Dictionary<string, string>> HeartParamList)
	{
		int result = 0;
		if (HeartIdList.nParamNum == 0 || HeartIdList.EventID == null)
		{
			return result;
		}
		try
		{
			for (int i = 0; i < HeartIdList.nParamNum; i++)
			{
				Dictionary<string, string> AllEventParam = new Dictionary<string, string>();
				GetAllEventParam(HeartIdList.EventID[i], 4, ref AllEventParam);
				HeartParamList.Add(HeartIdList.EventID[i], AllEventParam);
			}
			return result;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GetRecvParamType Error," + ex.ToString());
			return -1;
		}
	}

	public int GetAllRecvEventInfo(ref GatewaySdkDefine.RECV_EVENT_PARAM[] RecvEventInfo)
	{
		int num = 0;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			GatewaySdkDefine.RECV_EVENT_PARAM structure = default;
			intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
			int num2 = 0;
			int nRealNum = 0;
			num = GW_GetAllRecvEventInfo(intPtr, num2, ref nRealNum);
			if (num != 0)
			{
				if (nRealNum <= 0 || nRealNum == num2)
				{
					return num;
				}
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure) * nRealNum);
				num2 = nRealNum;
				num = GW_GetAllRecvEventInfo(intPtr, num2, ref nRealNum);
			}
			GatewaySdkDefine.RECV_EVENT_PARAM[] array = new GatewaySdkDefine.RECV_EVENT_PARAM[num2];
			if (num == 0)
			{
				for (int i = 0; i < nRealNum; i++)
				{
					IntPtr ptr = new IntPtr(intPtr.ToInt64() + i * Marshal.SizeOf(typeof(GatewaySdkDefine.RECV_EVENT_PARAM)));
					array[i] = (GatewaySdkDefine.RECV_EVENT_PARAM)Marshal.PtrToStructure(ptr, typeof(GatewaySdkDefine.RECV_EVENT_PARAM));
				}
				RecvEventInfo = array;
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GetAllRecvEventInfo Error," + ex.ToString());
			num = -1;
			return num;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
		return num;
	}

	public int GetAllSendEventInfo(ref GatewaySdkDefine.SEND_EVENT_PARAM[] SendEventInfo)
	{
		int num = 0;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			GatewaySdkDefine.SEND_EVENT_PARAM structure = default;
			intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
			int num2 = 0;
			int nRealNum = 0;
			num = GW_GetAllSendEventInfo(intPtr, num2, ref nRealNum);
			if (num != 0)
			{
				if (nRealNum <= 0 || nRealNum == num2)
				{
					return num;
				}
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure) * nRealNum);
				num2 = nRealNum;
				num = GW_GetAllSendEventInfo(intPtr, num2, ref nRealNum);
			}
			GatewaySdkDefine.SEND_EVENT_PARAM[] array = new GatewaySdkDefine.SEND_EVENT_PARAM[num2];
			if (num == 0)
			{
				for (int i = 0; i < nRealNum; i++)
				{
					IntPtr ptr = new IntPtr(intPtr.ToInt64() + i * Marshal.SizeOf(typeof(GatewaySdkDefine.SEND_EVENT_PARAM)));
					array[i] = (GatewaySdkDefine.SEND_EVENT_PARAM)Marshal.PtrToStructure(ptr, typeof(GatewaySdkDefine.SEND_EVENT_PARAM));
				}
				SendEventInfo = array;
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("GetAllSendEventInfo Error," + ex.ToString());
			num = -1;
			return num;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
		return num;
	}

	public int GW_GetAllModules(IntPtr pArrayModuleInfo, int nArraySize, ref int nRealNum)
	{
		int num = 0;
		try
		{
			num = NativeMethods.GW_PF_GetAllModules(pArrayModuleInfo, nArraySize, ref nRealNum);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_PF_GetAllModules:,ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("GW_PF_GetAllModules Error," + ex.ToString());
		}
		return num;
	}

	public int GW_GetAllAddressInfo(int nModuleID, IntPtr pArrayAddressInfo, int nArraySize, ref int nRealNum)
	{
		int num = -1;
		try
		{
			num = NativeMethods.GW_PF_GetModuleAllAddressInfo(nModuleID, pArrayAddressInfo, nArraySize, ref nRealNum);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_GetAllAddressInfo:,ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("GW_GetAllAddressInfo Error," + ex.ToString());
		}
		return num;
	}

	public static int GW_PF_GetSerialList(byte[] pBuffer, int nBufferSize, ref int pDataLen)
	{
		int num = -1;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = Marshal.AllocHGlobal(pBuffer.Length);
			num = NativeMethods.GW_PF_GetSerialList(intPtr, nBufferSize, ref pDataLen);
			Marshal.Copy(intPtr, pBuffer, 0, pDataLen);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_PF_GetSvcSerialList:,ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("GW_PF_GetSvcSerialList Error," + ex.ToString());
		}
		Marshal.FreeHGlobal(intPtr);
		return num;
	}

	public static int GW_PF_GetGeneralLightList(bool bSync, byte[] pBuffer, int nBufferSize, ref int pDataLen)
	{
		int num = -1;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = Marshal.AllocHGlobal(pBuffer.Length);
			num = NativeMethods.GW_PF_GetGeneralLightList(bSync, intPtr, nBufferSize, ref pDataLen);
			Marshal.Copy(intPtr, pBuffer, 0, pDataLen);
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_PF_GetGeneralLightList:,ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("GW_PF_GetGeneralLightList Error," + ex.ToString());
		}
		Marshal.FreeHGlobal(intPtr);
		return num;
	}

	public int GW_GetAllRecvEventInfo(IntPtr pArrayRecvEventInfo, int nArraySize, ref int nRealNum)
	{
		int num = 0;
		try
		{
			num = 0;
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_PF_GetAllRecvEventInfo:,ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("GW_PF_GetAllRecvEventInfo Error," + ex.ToString());
		}
		return num;
	}

	public int GW_GetAllSendEventInfo(IntPtr pArrayRecvEventInfo, int nArraySize, ref int nRealNum)
	{
		int num = 0;
		try
		{
			num = 0;
			if (num != 0)
			{
				LogHelper.objLog.Error($"GW_PF_GetAllSendEventInfo:,ERR:{ErrorCodeInfo.GetErrorInfo(num)}");
			}
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("GW_PF_GetAllRecvEventInfo Error," + ex.ToString());
		}
		return num;
	}

	public int GW_AnotherSaveSolution(string filePath)
	{
		int num = 0;
		try
		{
			num = NativeMethods.GW_PF_SaveSolution(filePath);
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("GW_AnotherSaveSolution Error," + ex.ToString());
		}
		return num;
	}

	public int GW_CloseSolution()
	{
		int num = 0;
		try
		{
			num = NativeMethods.GW_PF_CloseSolution();
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("GW_CloseSolution Error," + ex.ToString());
		}
		return num;
	}

	public void SetHeartInfo(int nHeartId, GatewaySdkDefine.PARAM_VALUE_INFO_LIST moduleParamList)
	{
	}

	public int BytesToInt(byte[] bytes, int len, int offset)
	{
		int num = bytes[offset] & 0xFF;
		for (int i = 1; i < len; i++)
		{
			num |= (bytes[offset + i] & 0xFF) << 8 * i;
		}
		return num;
	}

	public static byte[] PadingBytes(uint bytesLen, byte[] bytesValue)
	{
		byte[] array = new byte[bytesLen];
		try
		{
			if (bytesValue != null)
			{
				Array.Copy(bytesValue, 0, array, 0, bytesValue.Length);
			}
		}
		catch
		{
		}
		return array;
	}

	public static byte[] GetBytes_UTF8(uint bytesLen, string strValue)
	{
		byte[] array = new byte[bytesLen];
		try
		{
			if (!string.IsNullOrEmpty(strValue))
			{
				byte[] bytes = Encoding.UTF8.GetBytes(strValue);
				Array.Copy(bytes, 0, array, 0, bytes.Length);
			}
		}
		catch
		{
		}
		return array;
	}

	public static bool PortIsAvailable(int port)
	{
		bool result = true;
		foreach (int item in PortIsUsed())
		{
			if (item == port)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public static IList PortIsUsed()
	{
		IPGlobalProperties iPGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
		IPEndPoint[] activeTcpListeners = iPGlobalProperties.GetActiveTcpListeners();
		IPEndPoint[] activeUdpListeners = iPGlobalProperties.GetActiveUdpListeners();
		TcpConnectionInformation[] activeTcpConnections = iPGlobalProperties.GetActiveTcpConnections();
		IList list = new ArrayList();
		IPEndPoint[] array = activeTcpListeners;
		foreach (IPEndPoint iPEndPoint in array)
		{
			list.Add(iPEndPoint.Port);
		}
		array = activeUdpListeners;
		foreach (IPEndPoint iPEndPoint2 in array)
		{
			list.Add(iPEndPoint2.Port);
		}
		TcpConnectionInformation[] array2 = activeTcpConnections;
		foreach (TcpConnectionInformation tcpConnectionInformation in array2)
		{
			list.Add(tcpConnectionInformation.LocalEndPoint.Port);
		}
		return list;
	}

	public static int GetFirstAvailablePort()
	{
		int num = 60000;
		for (int i = 6000; i < num; i++)
		{
			if (PortIsAvailable(i))
			{
				return i;
			}
		}
		return -1;
	}
}
