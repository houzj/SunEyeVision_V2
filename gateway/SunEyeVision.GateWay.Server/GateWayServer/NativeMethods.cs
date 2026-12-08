using System;
using System.Runtime.InteropServices;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 网关能力入口。
/// <para>
/// 原件这里是对两个原生库的 P/Invoke：<c>GW-PlatformSDK.dll</c>（55 个导出，其中 51 个
/// <c>GW_PF_*</c>）与 <c>GatewayProxy.dll</c>（27 个 <c>GP_*</c>）。本产品改为整块托管实现，
/// 因此本类不再声明 <see cref="DllImportAttribute"/>，全部转发到 <see cref="SevGatewayRuntime"/>。
/// </para>
/// <para>
/// 已托管：初始化 / 模块 / 地址 / 参数 / 普通参数 / 事件增删与规则存储 / 回调登记。
/// 未托管：数据面（读写、收发事件）、传输层（串口/网卡枚举）、代理层 <c>GP_*</c>、
/// 设备驱动，统一走 <see cref="SevGatewayRuntime.ThrowNotMigrated"/>，不返回伪成功。
/// </para>
/// <para>
/// 方法签名与原件一致（含 <see cref="IntPtr"/> 缓冲区与 <c>Pack=1</c> 结构体），
/// 迁移期间调用方（<c>GatewaySdkManager</c>/UI）无需改动。
/// </para>
/// </summary>
public class NativeMethods
{
	#region 代理进程侧（原 GatewayProxy.dll）

	/// <summary>原件 <c>GatewayProxy.dll!GP_Init</c>：模块进程侧代理，绑定代理端口与发布端口。</summary>
	public static int GP_Init(byte i, int nPort, int nPubPort)
	{
		SevGatewayRuntime.ThrowNotMigrated("GateWayProxy.GP_Init");
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>原件 <c>GatewayProxy.dll!GP_DeInit</c>。</summary>
	public static int GP_DeInit()
	{
		SevGatewayRuntime.ThrowNotMigrated("GateWayProxy.GP_DeInit");
		return SevGatewayRuntime.InvalidParam;
	}

	#endregion

	#region 会话

	public static int GW_PF_Init(bool isSev, string pIp, int nPort)
	{
		return SevGatewayRuntime.Instance.Init(isSev, pIp, nPort);
	}

	public static int GW_PF_DeInit()
	{
		return SevGatewayRuntime.Instance.DeInit();
	}

	public static int GW_PF_CloseSolution()
	{
		SevGatewayRuntime.ThrowNotMigrated("GW_PF_CloseSolution");
		return SevGatewayRuntime.InvalidParam;
	}

	public static int GW_PF_LoadSolution(string pFilePath)
	{
		return SevGatewayRuntime.Instance.LoadSolution(pFilePath);
	}

	public static int GW_PF_SaveSolution(string pFilePath)
	{
		return SevGatewayRuntime.Instance.SaveSolution(pFilePath);
	}

	#endregion

	#region 模块

	public static int GW_PF_AddModule(string strName, string strDisplayName, ref uint nModuleID)
	{
		return SevGatewayRuntime.Instance.AddModule(strName, strDisplayName, ref nModuleID);
	}

	public static int GW_PF_UpdateModule(uint nModuleID, string strDisplayName)
	{
		return SevGatewayRuntime.Instance.UpdateModule(nModuleID, strDisplayName);
	}

	public static int GW_PF_DeleteModule(uint nModuleID)
	{
		return SevGatewayRuntime.Instance.DeleteModule(nModuleID);
	}

	public static int GW_PF_GetModuleInfo(uint nModuleID, ref GatewaySdkDefine.MODULE_INFO stModuleInfo)
	{
		return SevGatewayRuntime.Instance.GetModuleInfo(nModuleID, ref stModuleInfo);
	}

	public static int GW_PF_GetAllModules(IntPtr pArrayModuleInfo, int nArraySize, ref int pRealNum)
	{
		return SevGatewayRuntime.Instance.GetAllModules(pArrayModuleInfo, nArraySize, ref pRealNum);
	}

	#endregion

	#region 地址

	public static int GW_PF_AddModuleAddress(uint nModuleId, string pModuleAddressName, ref int nAddressId)
	{
		return SevGatewayRuntime.Instance.AddModuleAddress(nModuleId, pModuleAddressName, ref nAddressId);
	}

	public static int GW_PF_DeleteModuleAddress(uint nModuleId, uint nAddressId)
	{
		return SevGatewayRuntime.Instance.DeleteModuleAddress(nModuleId, nAddressId);
	}

	public static int GW_PF_GetModuleAllAddressInfo(int nModuleId, IntPtr pArrayAsddressInfo, int nArraySize, ref int pRealNum)
	{
		return SevGatewayRuntime.Instance.GetModuleAllAddressInfo(nModuleId, pArrayAsddressInfo, nArraySize, ref pRealNum);
	}

	#endregion

	#region 参数

	public static int GW_PF_SetModuleParam(uint nModuleId, IntPtr pstModuleParamList, int nAddressId = -1)
	{
		return SevGatewayRuntime.Instance.SetModuleParam(nModuleId, pstModuleParamList, nAddressId);
	}

	public static int GW_PF_GetModuleParam(uint nModuleId, IntPtr pstModuleParamList, int nAddressId = -1)
	{
		return SevGatewayRuntime.Instance.GetModuleParam(nModuleId, pstModuleParamList, nAddressId);
	}

	public static int GW_PF_GetAllParam(uint nModuleId, IntPtr pstModuleParamList, int nAddressId = -1)
	{
		return SevGatewayRuntime.Instance.GetAllParam(nModuleId, pstModuleParamList, nAddressId);
	}

	#endregion

	#region 数据面（未迁移）

	public static int GW_PF_WriteString(uint nModuleId, int nAddressId, string pStringContent)
	{
		return SevGatewayRuntime.Instance.WriteString(nModuleId, nAddressId, pStringContent);
	}

	public static int GW_PF_WriteInt(uint nModuleId, uint nAddressId, int nIntNum, string pIntContent)
	{
		return SevGatewayRuntime.Instance.WriteInt(nModuleId, nAddressId, nIntNum, pIntContent);
	}

	public static int GW_PF_WriteFloat(uint nModuleId, uint nAddressId, int nIntNum, string pFloatContent)
	{
		return SevGatewayRuntime.Instance.WriteFloat(nModuleId, nAddressId, nIntNum, pFloatContent);
	}

	public static int GW_PF_WriteBytes(uint nModuleId, int nAddressId, uint nDataLength, IntPtr pData)
	{
		return SevGatewayRuntime.Instance.WriteBytes(nModuleId, nAddressId, nDataLength, pData);
	}

	public static int GW_PF_WriteBySendEvent(uint nSendEventId, IntPtr pArraySendEventValue, int nArraySize)
	{
		if (pArraySendEventValue == IntPtr.Zero || nArraySize <= 0)
		{
			// 原厂 WriteSendEvent 对空值数组按参数错误返回（脚本分支 undefined 行为另计），不静默成功。
			return SevGatewayRuntime.Instance.WriteBySendEvent(nSendEventId, null, 0);
		}
		// 入参是 SEND_EVENT_VALUE_SINGLE 数组（原厂 WriteSendEvent 的 param_2，项长 0x2c8）。
		int stride = Marshal.SizeOf(typeof(GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE));
		GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE[] values =
			new GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE[nArraySize];
		for (int i = 0; i < nArraySize; i++)
		{
			values[i] = (GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE)Marshal.PtrToStructure(
				IntPtr.Add(pArraySendEventValue, i * stride),
				typeof(GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE));
		}
		return SevGatewayRuntime.Instance.WriteBySendEvent(nSendEventId, values, nArraySize);
	}

	public static int GW_PF_ReadData(uint nModuleId, uint nAddressId, uint nDataSize, ref int nDataLength, IntPtr pData)
	{
		return SevGatewayRuntime.Instance.ReadData(nModuleId, nAddressId, nDataSize, ref nDataLength, pData);
	}

	#endregion

	#region 环境枚举（未迁移）

	public static int GW_PF_GetSerialList(IntPtr pBuffer, int nBufferSize, ref int pDataLen)
	{
		return SevGatewayRuntime.Instance.GetSerialList(pBuffer, nBufferSize, ref pDataLen);
	}

	public static int GW_PF_GetGeneralLightList(bool bSync, IntPtr pBuffer, int nBufferSize, ref int pDataLen)
	{
		SevGatewayRuntime.ThrowNotMigrated("GW_PF_GetGeneralLightList");
		return SevGatewayRuntime.InvalidParam;
	}

	public static int GW_PF_SetSvcSerialMode(string szSerialMode)
	{
		SevGatewayRuntime.ThrowNotMigrated("GW_PF_SetSvcSerialMode");
		return SevGatewayRuntime.InvalidParam;
	}

	public static int GW_PF_GetSvcSerialMode(IntPtr pBuffer, int nBufferSize, ref int nDataLen)
	{
		SevGatewayRuntime.ThrowNotMigrated("GW_PF_GetSvcSerialMode");
		return SevGatewayRuntime.InvalidParam;
	}

	#endregion

	#region 普通参数与数量事件

	public static int GW_PF_SetNormalParam(uint nRecvEventId, IntPtr pParamList)
	{
		return SevGatewayRuntime.Instance.SetNormalParam(nRecvEventId, pParamList);
	}

	public static int GW_PF_GetNormalParam(int nEventId, IntPtr pstEventParamList)
	{
		return SevGatewayRuntime.Instance.GetNormalParam(nEventId, pstEventParamList);
	}

	public static int GW_PF_GetEventId(int nEventTyp, ref GatewaySdkDefine.EVENT_ID pstEventIdList)
	{
		return SevGatewayRuntime.Instance.GetEventId(nEventTyp, ref pstEventIdList);
	}

	public static int GW_PF_AddHeart(ref int nHeartId)
	{
		return SevGatewayRuntime.Instance.AddHeart(ref nHeartId);
	}

	public static int GW_PF_DeleteHeart(int nHeartId)
	{
		return SevGatewayRuntime.Instance.DeleteHeart(nHeartId);
	}

	#endregion

	#region 接收事件

	public static int GW_PF_AddRecvEvent(string strRecvEventName, ref uint nRecvEventId)
	{
		return SevGatewayRuntime.Instance.AddRecvEvent(strRecvEventName, ref nRecvEventId);
	}

	public static int GW_PF_DeleteRecvEvent(uint nRecvEventId)
	{
		return SevGatewayRuntime.Instance.DeleteRecvEvent(nRecvEventId);
	}

	public static int GW_PF_SetRecvEventInputRule(uint nRecvEventId, GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE[] pInputParam, int nArraySize)
	{
		return SevGatewayRuntime.Instance.SetRecvEventInputRule(nRecvEventId, pInputParam, nArraySize);
	}

	public static int GW_PF_GetRecvEventInputRule(uint nRecvEventId, IntPtr pArrayInputParam, int nArraySize, ref int pRealNum)
	{
		return SevGatewayRuntime.Instance.GetRecvEventInputRule(nRecvEventId, pArrayInputParam, nArraySize, ref pRealNum);
	}

	public static int GW_PF_SetRecvEventOutputRule(uint nRecvEventId, GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[] pArrayOutputParam, int nArraySize)
	{
		return SevGatewayRuntime.Instance.SetRecvEventOutputRule(nRecvEventId, pArrayOutputParam, nArraySize);
	}

	public static int GW_PF_GetRecvEventOutputRule(uint nRecvEventId, IntPtr pArrayOutputRule, int nArraySize, ref int pRealNum)
	{
		return SevGatewayRuntime.Instance.GetRecvEventOutputRule(nRecvEventId, pArrayOutputRule, nArraySize, ref pRealNum);
	}

	public static int GW_PF_GetRecvEventOutputExternalRule(uint nRecvEventId, IntPtr pArrayOutputRule, int nArraySize, ref int pRealNum)
	{
		SevGatewayRuntime.ThrowNotMigrated("GW_PF_GetRecvEventOutputExternalRule");
		return SevGatewayRuntime.InvalidParam;
	}

	public static int GW_PF_SetRecvEventInputBytesParam(uint nRecvEventId, GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE[] pArrayInputBytesParam, int nArraySize)
	{
		return SevGatewayRuntime.Instance.SetRecvEventInputBytesParam(nRecvEventId, pArrayInputBytesParam, nArraySize);
	}

	public static int GW_PF_GetRecvEventInputBytesParam(uint nRecvEventId, IntPtr pArrayInputBytesParam, int nArraySize, ref int pRealNum)
	{
		return SevGatewayRuntime.Instance.GetRecvEventInputBytesParam(nRecvEventId, pArrayInputBytesParam, nArraySize, ref pRealNum);
	}

	#endregion

	#region 发送事件

	public static int GW_PF_AddSendEvent(string pSentEventName, ref uint nSendEventID)
	{
		return SevGatewayRuntime.Instance.AddSendEvent(pSentEventName, ref nSendEventID);
	}

	public static int GW_PF_DeleteSendEvent(uint nSendEventID)
	{
		return SevGatewayRuntime.Instance.DeleteSendEvent(nSendEventID);
	}

	public static int GW_PF_GetSendEventSrciptPath(uint nSendEventID, ref byte bSeparator)
	{
		SevGatewayRuntime.ThrowNotMigrated("GW_PF_GetSendEventSrciptPath");
		return SevGatewayRuntime.InvalidParam;
	}

	public static int GW_PF_SetSendEventInputRule(uint nSendEventID, GatewaySdkDefine.SEND_EVENT_INPUT_RULE[] pArrayInputParam, int nArraySize)
	{
		return SevGatewayRuntime.Instance.SetSendEventInputRule(nSendEventID, pArrayInputParam, nArraySize);
	}

	public static int GW_PF_SetSendEventOutputRule(uint nSendEventID, GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE[] pArrayOutputParam, int nArraySize)
	{
		return SevGatewayRuntime.Instance.SetSendEventOutputRule(nSendEventID, pArrayOutputParam, nArraySize);
	}

	public static int GW_PF_GetSendEventOutputRule(uint nSendEventID, IntPtr pArrayOutputParam, int nArraySize, ref int pRealNum)
	{
		return SevGatewayRuntime.Instance.GetSendEventOutputRule(nSendEventID, pArrayOutputParam, nArraySize, ref pRealNum);
	}

	public static int GW_PF_GetSendEventInputRule(uint nSendEventID, IntPtr pArrayInputParam, int nArraySize, ref int pRealNum)
	{
		return SevGatewayRuntime.Instance.GetSendEventInputRule(nSendEventID, pArrayInputParam, nArraySize, ref pRealNum);
	}

	#endregion

	#region 回调与日志

	public static int GW_PF_SetResultCallback(delegateResultCallBack fResultCallback, IntPtr pUserData)
	{
		return SevGatewayRuntime.Instance.SetResultCallback(fResultCallback, pUserData);
	}

	public static int GW_PF_SetEventCalBack(delegateEventCallBack pEventCallback, IntPtr pUserData)
	{
		return SevGatewayRuntime.Instance.SetEventCallback(pEventCallback, pUserData);
	}

	public static int GW_PF_SetRecvEventCalBack(delegateRecvEventCallBack pRecvEventCallback, IntPtr pUserData)
	{
		return SevGatewayRuntime.Instance.SetRecvEventCallback(pRecvEventCallback, pUserData);
	}

	public static int GW_PF_SetLogLevel(uint nLogLevel)
	{
		LogHelper.objLog.Info($"[网关托管] 设置日志级别 {nLogLevel}（网关内部日志未迁移，仅记录）");
		return SevGatewayRuntime.Ok;
	}

	#endregion

	#region 结构数组写入工具

	/// <summary>
	/// 把托管结构数组按元素大小写入调用方分配的非托管缓冲区，返回真实条数。
	/// 元素类型取自数组本身，避免对每个规则结构各写一份复制代码。
	/// </summary>
	internal static int CopyArrayToBuffer(Array source, IntPtr buffer, int arraySize, ref int realNum, int offset)
	{
		int total = source?.Length ?? 0;
		realNum = total;
		if (source == null || buffer == IntPtr.Zero || arraySize <= 0)
		{
			return SevGatewayRuntime.Ok;
		}
		Type elementType = source.GetType().GetElementType();
		int elementSize = Marshal.SizeOf(elementType);
		int count = Math.Min(total, arraySize);
		for (int i = 0; i < count; i++)
		{
			Marshal.StructureToPtr(source.GetValue(i), buffer + offset + i * elementSize, false);
		}
		return SevGatewayRuntime.Ok;
	}

	#endregion
}
