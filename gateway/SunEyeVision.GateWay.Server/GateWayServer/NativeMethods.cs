using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 网关能力入口（界面进程侧）。
/// <para>
/// 原件这里是对两个原生库的 P/Invoke：<c>GW-PlatformSDK.dll</c>（55 个导出，其中 51 个
/// <c>GW_PF_*</c>）与 <c>GatewayProxy.dll</c>（27 个 <c>GP_*</c>）。现在 <c>GW-PlatformSDK</c> 的角色
/// 由 <see cref="SevGatewayRpcClient"/> 承担：每条 <c>GW_PF_*</c> 都变成「一行 JSON 请求 → 一行 JSON 应答」，
/// 引擎在服务端进程内（<see cref="SevGatewayEngine"/>），本进程不再持有任何引擎状态。
/// </para>
/// <para>
/// 方法签名与原件一致（含 <see cref="IntPtr"/> 缓冲区与 <c>Pack=1</c> 结构体），
/// 调用方 <c>GatewaySdkManager</c>/UI 零改动；定长结构体与缓冲区的 JSON 表达见
/// <see cref="SevGatewayWireCodec"/>。未迁移能力（串口模式、灯控枚举、方案关闭、外部规则）
/// 由服务端返回显式错误码并记录日志，不返回伪成功。
/// </para>
/// </summary>
public class NativeMethods
{
	#region 会话

	public static int GW_PF_Init(bool isSev, string pIp, int nPort)
	{
		// 原厂 isSev 表示「本端是否承担服务端职责」；引擎已固定在服务端进程，
		// 本端永远是客户端，isSev 只用于日志（GlobalCommunication 的 ThirdOwnr=1 会传 true）。
		LogHelper.objLog.Info($"[网关客户端] GW_PF_Init ip={pIp} port={nPort} isSev={isSev}（引擎在服务端进程）");
		return SevGatewayRpcClient.Instance.Connect(pIp, nPort);
	}

	public static int GW_PF_DeInit()
	{
		SevGatewayRpcClient.Instance.Disconnect();
		return 0;
	}

	public static int GW_PF_CloseSolution()
	{
		return Call(SevGatewayCommandTable.CodeOf("CloseSolution"), "CloseSolution", new JsonObject());
	}

	public static int GW_PF_LoadSolution(string pFilePath)
	{
		JsonObject args = new JsonObject { ["path"] = pFilePath };
		return Call(SevGatewayCommandTable.CodeOf("LoadSolution"), "LoadSolution", args);
	}

	public static int GW_PF_SaveSolution(string pFilePath)
	{
		JsonObject args = new JsonObject { ["path"] = pFilePath };
		return Call(SevGatewayCommandTable.CodeOf("SaveSolution"), "SaveSolution", args);
	}

	#endregion

	#region 模块

	public static int GW_PF_AddModule(string strName, string strDisplayName, ref uint nModuleID)
	{
		JsonObject args = new JsonObject
		{
			["name"] = strName,
			["displayName"] = strDisplayName
		};
		int code = Call(SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.AddModule), "AddModule", args, out JsonObject body);
		if (code == 0 && SevGatewayWire.TryGetInt(body, "moduleId", out int moduleId))
		{
			nModuleID = (uint)moduleId;
		}
		return code;
	}

	public static int GW_PF_UpdateModule(uint nModuleID, string strDisplayName)
	{
		JsonObject args = new JsonObject
		{
			["moduleId"] = (long)nModuleID,
			["displayName"] = strDisplayName
		};
		return Call(SevGatewayCommandTable.CodeOf("UpdateModule"), "UpdateModule", args);
	}

	public static int GW_PF_DeleteModule(uint nModuleID)
	{
		JsonObject args = new JsonObject { ["moduleId"] = (long)nModuleID };
		return Call(SevGatewayCommandTable.CodeOf("DeleteModule"), "DeleteModule", args);
	}

	public static int GW_PF_GetModuleInfo(uint nModuleID, ref GatewaySdkDefine.MODULE_INFO stModuleInfo)
	{
		JsonObject args = new JsonObject { ["moduleId"] = (long)nModuleID };
		int code = Call(SevGatewayCommandTable.CodeOf("GetModuleInfo"), "GetModuleInfo", args, out JsonObject body);
		if (code != 0)
		{
			return code;
		}
		JsonObject info = SevGatewayWire.GetObject(body, "info");
		if (info == null)
		{
			return SevGatewayWire.ErrorMalformedMessage;
		}
		stModuleInfo = SevGatewayWireCodec.FromNode<GatewaySdkDefine.MODULE_INFO>(info);
		return 0;
	}

	public static int GW_PF_GetAllModules(IntPtr pArrayModuleInfo, int nArraySize, ref int pRealNum)
	{
		JsonObject args = new JsonObject { ["arraySize"] = nArraySize };
		int code = Call(SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.GetAllModules), "GetAllModules", args, out JsonObject body);
		if (SevGatewayWire.TryGetInt(body, "realNum", out int realNum))
		{
			pRealNum = realNum;
		}
		if (code != 0)
		{
			// 两段式协议：缓冲区不足时只回条数，调用方扩容后二次调用。
			return code;
		}
		GatewaySdkDefine.GW_PF_MODULE_INFO[] items =
			ReadStructArray<GatewaySdkDefine.GW_PF_MODULE_INFO>(body, "items");
		WriteStructArray(items, pArrayModuleInfo, nArraySize);
		return 0;
	}

	#endregion

	#region 地址

	public static int GW_PF_AddModuleAddress(uint nModuleId, string pModuleAddressName, ref int nAddressId)
	{
		JsonObject args = new JsonObject
		{
			["moduleId"] = (long)nModuleId,
			["name"] = pModuleAddressName
		};
		int code = Call(SevGatewayCommandTable.CodeOf("AddModuleAddress"), "AddModuleAddress", args, out JsonObject body);
		if (code == 0 && SevGatewayWire.TryGetInt(body, "addressId", out int addressId))
		{
			nAddressId = addressId;
		}
		return code;
	}

	public static int GW_PF_DeleteModuleAddress(uint nModuleId, uint nAddressId)
	{
		JsonObject args = new JsonObject
		{
			["moduleId"] = (long)nModuleId,
			["addressId"] = (long)nAddressId
		};
		return Call(SevGatewayCommandTable.CodeOf("DeleteModuleAddress"), "DeleteModuleAddress", args);
	}

	public static int GW_PF_GetModuleAllAddressInfo(int nModuleId, IntPtr pArrayAsddressInfo, int nArraySize, ref int pRealNum)
	{
		JsonObject args = new JsonObject
		{
			["moduleId"] = nModuleId,
			["arraySize"] = nArraySize
		};
		int code = Call(SevGatewayCommandTable.CodeOf("GetModuleAllAddressInfo"), "GetModuleAllAddressInfo",
			args, out JsonObject body);
		if (SevGatewayWire.TryGetInt(body, "realNum", out int realNum))
		{
			pRealNum = realNum;
		}
		if (code != 0)
		{
			return code;
		}
		GatewaySdkDefine.ADDRESS_INFO[] items = ReadStructArray<GatewaySdkDefine.ADDRESS_INFO>(body, "items");
		WriteStructArray(items, pArrayAsddressInfo, nArraySize);
		return 0;
	}

	#endregion

	#region 参数

	public static int GW_PF_SetModuleParam(uint nModuleId, IntPtr pstModuleParamList, int nAddressId = -1)
	{
		JsonObject args = new JsonObject
		{
			["moduleId"] = (long)nModuleId,
			["addressId"] = nAddressId,
			["params"] = SevGatewayWireCodec.ToParamList(ReadParamList(pstModuleParamList))
		};
		return Call(SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.SetModuleParam), "SetModuleParam", args);
	}

	public static int GW_PF_GetModuleParam(uint nModuleId, IntPtr pstModuleParamList, int nAddressId = -1)
	{
		return ReadParamListRoundtrip("GetModuleParam", nModuleId, nAddressId, pstModuleParamList);
	}

	public static int GW_PF_GetAllParam(uint nModuleId, IntPtr pstModuleParamList, int nAddressId = -1)
	{
		return ReadParamListRoundtrip("GetAllParam", nModuleId, nAddressId, pstModuleParamList);
	}

	#endregion

	#region 数据面

	public static int GW_PF_WriteString(uint nModuleId, int nAddressId, string pStringContent)
	{
		JsonObject args = new JsonObject
		{
			["moduleId"] = (long)nModuleId,
			["addressId"] = nAddressId,
			["text"] = pStringContent
		};
		return Call(SevGatewayCommandTable.CodeOf("WriteString"), "WriteString", args);
	}

	public static int GW_PF_WriteInt(uint nModuleId, uint nAddressId, int nIntNum, string pIntContent)
	{
		return WriteNumber(nModuleId, nAddressId, nIntNum, pIntContent, SevGatewayCommandTable.WriteInt, "int");
	}

	public static int GW_PF_WriteFloat(uint nModuleId, uint nAddressId, int nIntNum, string pFloatContent)
	{
		// 原厂 WriteInt=2007、WriteFloat=2008 是两个独立组包函数（mov r9d,0x7d7 / 0x7d8）。
		return WriteNumber(nModuleId, nAddressId, nIntNum, pFloatContent, SevGatewayCommandTable.WriteFloat, "float");
	}

	public static int GW_PF_WriteBytes(uint nModuleId, int nAddressId, uint nDataLength, IntPtr pData)
	{
		if (pData == IntPtr.Zero || nDataLength == 0)
		{
			return SevGatewayRuntime.InvalidParam;
		}
		byte[] payload = new byte[nDataLength];
		Marshal.Copy(pData, payload, 0, (int)nDataLength);
		JsonObject args = new JsonObject
		{
			["moduleId"] = (long)nModuleId,
			["addressId"] = nAddressId,
			["data"] = Convert.ToBase64String(payload)
		};
		return Call(SevGatewayCommandTable.CodeOf("WriteBytes"), "WriteBytes", args);
	}

	public static int GW_PF_WriteBySendEvent(uint nSendEventId, IntPtr pArraySendEventValue, int nArraySize)
	{
		GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE[] values = Array.Empty<GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE>();
		if (pArraySendEventValue != IntPtr.Zero && nArraySize > 0)
		{
			// 入参是 SEND_EVENT_VALUE_SINGLE 数组（原厂 WriteSendEvent 的 param_2）。
			values = (GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE[])SevGatewayWireCodec.ReadArrayFromBuffer(
				typeof(GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE), pArraySendEventValue, nArraySize);
		}
		JsonObject args = new JsonObject
		{
			["eventId"] = (long)nSendEventId,
			["values"] = SevGatewayWireCodec.ToArrayNode(values)
		};
		return Call(SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.WriteBySendEvent), "WriteBySendEvent", args);
	}

	public static int GW_PF_ReadData(uint nModuleId, uint nAddressId, uint nDataSize, ref int nDataLength, IntPtr pData)
	{
		JsonObject args = new JsonObject
		{
			["moduleId"] = (long)nModuleId,
			["addressId"] = (int)nAddressId,
			["size"] = nDataSize > int.MaxValue ? int.MaxValue : (int)nDataSize
		};
		int code = Call(SevGatewayCommandTable.CodeOf("ReadData"), "ReadData", args, out JsonObject body);
		if (code != 0)
		{
			nDataLength = 0;
			return code;
		}
		string base64 = SevGatewayWire.GetString(body, "data");
		byte[] payload = string.IsNullOrEmpty(base64) ? Array.Empty<byte>() : Convert.FromBase64String(base64);
		if (payload.Length > 0 && pData != IntPtr.Zero)
		{
			int copy = (int)Math.Min((uint)payload.Length, nDataSize);
			Marshal.Copy(payload, 0, pData, copy);
			nDataLength = copy;
			return 0;
		}
		nDataLength = payload.Length;
		return 0;
	}

	#endregion

	#region 环境枚举

	public static int GW_PF_GetSerialList(IntPtr pBuffer, int nBufferSize, ref int pDataLen)
	{
		JsonObject args = new JsonObject { ["bufferSize"] = nBufferSize };
		int code = Call(SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.GetSerialList), "GetSerialList", args, out JsonObject body);
		if (code != 0)
		{
			pDataLen = 0;
			return code;
		}
		byte[] payload = Encoding.UTF8.GetBytes(SevGatewayWire.GetString(body, "text") ?? string.Empty);
		pDataLen = payload.Length;
		if (pBuffer != IntPtr.Zero && nBufferSize > 0)
		{
			Marshal.Copy(payload, 0, pBuffer, Math.Min(payload.Length, nBufferSize));
		}
		return 0;
	}

	public static int GW_PF_GetGeneralLightList(bool bSync, IntPtr pBuffer, int nBufferSize, ref int pDataLen)
	{
		JsonObject args = new JsonObject
		{
			["sync"] = bSync,
			["bufferSize"] = nBufferSize
		};
		int code = Call(SevGatewayCommandTable.CodeOf("GetGeneralLightList"), "GetGeneralLightList", args);
		pDataLen = 0;
		return code;
	}

	public static int GW_PF_SetSvcSerialMode(string szSerialMode)
	{
		JsonObject args = new JsonObject { ["mode"] = szSerialMode };
		return Call(SevGatewayCommandTable.CodeOf("SetSvcSerialMode"), "SetSvcSerialMode", args);
	}

	public static int GW_PF_GetSvcSerialMode(IntPtr pBuffer, int nBufferSize, ref int nDataLen)
	{
		JsonObject args = new JsonObject { ["bufferSize"] = nBufferSize };
		int code = Call(SevGatewayCommandTable.CodeOf("GetSvcSerialMode"), "GetSvcSerialMode", args);
		nDataLen = 0;
		return code;
	}

	#endregion

	#region 普通参数与数量事件

	public static int GW_PF_SetNormalParam(uint nRecvEventId, IntPtr pParamList)
	{
		JsonObject args = new JsonObject
		{
			["eventId"] = (long)nRecvEventId,
			["params"] = SevGatewayWireCodec.ToParamList(ReadParamList(pParamList))
		};
		return Call(SevGatewayCommandTable.CodeOf("SetNormalParam"), "SetNormalParam", args);
	}

	public static int GW_PF_GetNormalParam(int nEventId, IntPtr pstEventParamList)
	{
		JsonObject args = new JsonObject
		{
			["eventId"] = nEventId,
			["params"] = SevGatewayWireCodec.ToParamList(ReadParamList(pstEventParamList))
		};
		int code = Call(SevGatewayCommandTable.CodeOf("GetNormalParam"), "GetNormalParam",
			args, out JsonObject body);
		if (code != 0)
		{
			return code;
		}
		JsonObject list = SevGatewayWire.GetObject(body, "params");
		if (list == null || pstEventParamList == IntPtr.Zero)
		{
			return SevGatewayWire.ErrorMalformedMessage;
		}
		Marshal.StructureToPtr(SevGatewayWireCodec.FromParamList(list), pstEventParamList, false);
		return 0;
	}

	public static int GW_PF_GetEventId(int nEventTyp, ref GatewaySdkDefine.EVENT_ID pstEventIdList)
	{
		JsonObject args = new JsonObject { ["eventType"] = nEventTyp };
		int code = Call(SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.GetEventId), "GetEventId", args, out JsonObject body);
		if (code != 0)
		{
			return code;
		}
		JsonObject ids = SevGatewayWire.GetObject(body, "ids");
		if (ids == null)
		{
			return SevGatewayWire.ErrorMalformedMessage;
		}
		pstEventIdList = SevGatewayWireCodec.FromEventIdList(ids);
		return 0;
	}

	public static int GW_PF_AddHeart(ref int nHeartId)
	{
		int code = Call(SevGatewayCommandTable.CodeOf("AddHeart"), "AddHeart", new JsonObject(), out JsonObject body);
		if (code == 0 && SevGatewayWire.TryGetInt(body, "heartId", out int heartId))
		{
			nHeartId = heartId;
		}
		return code;
	}

	public static int GW_PF_DeleteHeart(int nHeartId)
	{
		JsonObject args = new JsonObject { ["heartId"] = nHeartId };
		return Call(SevGatewayCommandTable.CodeOf("DeleteHeart"), "DeleteHeart", args);
	}

	#endregion

	#region 接收事件

	public static int GW_PF_AddRecvEvent(string strRecvEventName, ref uint nRecvEventId)
	{
		JsonObject args = new JsonObject { ["name"] = strRecvEventName };
		int code = Call(SevGatewayCommandTable.CodeOf("AddRecvEvent"), "AddRecvEvent", args, out JsonObject body);
		if (code == 0 && SevGatewayWire.TryGetInt(body, "eventId", out int eventId))
		{
			nRecvEventId = (uint)eventId;
		}
		return code;
	}

	public static int GW_PF_DeleteRecvEvent(uint nRecvEventId)
	{
		JsonObject args = new JsonObject { ["eventId"] = (long)nRecvEventId };
		return Call(SevGatewayCommandTable.CodeOf("DeleteRecvEvent"), "DeleteRecvEvent", args);
	}

	public static int GW_PF_SetRecvEventInputRule(uint nRecvEventId, GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE[] pInputParam, int nArraySize)
	{
		return SetRuleArray("SetRecvEventInputRule", nRecvEventId, pInputParam, nArraySize);
	}

	public static int GW_PF_GetRecvEventInputRule(uint nRecvEventId, IntPtr pArrayInputParam, int nArraySize, ref int pRealNum)
	{
		return GetRuleArray<GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE>(
			"GetRecvEventInputRule", nRecvEventId, pArrayInputParam, nArraySize, ref pRealNum);
	}

	public static int GW_PF_SetRecvEventOutputRule(uint nRecvEventId, GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[] pArrayOutputParam, int nArraySize)
	{
		return SetRuleArray("SetRecvEventOutputRule", nRecvEventId, pArrayOutputParam, nArraySize);
	}

	public static int GW_PF_GetRecvEventOutputRule(uint nRecvEventId, IntPtr pArrayOutputRule, int nArraySize, ref int pRealNum)
	{
		return GetRuleArray<GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE>(
			"GetRecvEventOutputRule", nRecvEventId, pArrayOutputRule, nArraySize, ref pRealNum);
	}

	public static int GW_PF_GetRecvEventOutputExternalRule(uint nRecvEventId, IntPtr pArrayOutputRule, int nArraySize, ref int pRealNum)
	{
		pRealNum = 0;
		JsonObject args = new JsonObject { ["eventId"] = (long)nRecvEventId };
		return Call(SevGatewayCommandTable.CodeOf("GetRecvEventOutputExternalRule"),
			"GetRecvEventOutputExternalRule", args);
	}

	public static int GW_PF_SetRecvEventInputBytesParam(uint nRecvEventId, GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE[] pArrayInputBytesParam, int nArraySize)
	{
		return SetRuleArray("SetRecvEventInputBytesParam", nRecvEventId, pArrayInputBytesParam, nArraySize);
	}

	public static int GW_PF_GetRecvEventInputBytesParam(uint nRecvEventId, IntPtr pArrayInputBytesParam, int nArraySize, ref int pRealNum)
	{
		return GetRuleArray<GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE>(
			"GetRecvEventInputBytesParam", nRecvEventId, pArrayInputBytesParam, nArraySize, ref pRealNum);
	}

	#endregion

	#region 发送事件

	public static int GW_PF_AddSendEvent(string pSentEventName, ref uint nSendEventID)
	{
		JsonObject args = new JsonObject { ["name"] = pSentEventName };
		int code = Call(SevGatewayCommandTable.CodeOf("AddSendEvent"), "AddSendEvent", args, out JsonObject body);
		if (code == 0 && SevGatewayWire.TryGetInt(body, "eventId", out int eventId))
		{
			nSendEventID = (uint)eventId;
		}
		return code;
	}

	public static int GW_PF_DeleteSendEvent(uint nSendEventID)
	{
		JsonObject args = new JsonObject { ["eventId"] = (long)nSendEventID };
		return Call(SevGatewayCommandTable.CodeOf("DeleteSendEvent"), "DeleteSendEvent", args);
	}

	public static int GW_PF_GetSendEventSrciptPath(uint nSendEventID, ref byte bSeparator)
	{
		// 原厂该导出由 C++ 修饰（?GetSendEventSrciptPath@...），托管侧无调用者；服务端显式拒绝。
		JsonObject args = new JsonObject { ["eventId"] = (long)nSendEventID };
		return Call(SevGatewayCommandTable.CodeOf("GetSendEventSrciptPath"), "GetSendEventSrciptPath", args);
	}

	public static int GW_PF_SetSendEventInputRule(uint nSendEventID, GatewaySdkDefine.SEND_EVENT_INPUT_RULE[] pArrayInputParam, int nArraySize)
	{
		return SetRuleArray("SetSendEventInputRule", nSendEventID, pArrayInputParam, nArraySize);
	}

	public static int GW_PF_SetSendEventOutputRule(uint nSendEventID, GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE[] pArrayOutputParam, int nArraySize)
	{
		return SetRuleArray("SetSendEventOutputRule", nSendEventID, pArrayOutputParam, nArraySize);
	}

	public static int GW_PF_GetSendEventOutputRule(uint nSendEventID, IntPtr pArrayOutputParam, int nArraySize, ref int pRealNum)
	{
		return GetRuleArray<GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE>(
			"GetSendEventOutputRule", nSendEventID, pArrayOutputParam, nArraySize, ref pRealNum);
	}

	public static int GW_PF_GetSendEventInputRule(uint nSendEventID, IntPtr pArrayInputParam, int nArraySize, ref int pRealNum)
	{
		return GetRuleArray<GatewaySdkDefine.SEND_EVENT_INPUT_RULE>(
			"GetSendEventInputRule", nSendEventID, pArrayInputParam, nArraySize, ref pRealNum);
	}

	#endregion

	#region 回调与日志

	public static int GW_PF_SetResultCallback(delegateResultCallBack fResultCallback, IntPtr pUserData)
	{
		return SevGatewayRpcClient.Instance.SetResultCallback(fResultCallback, pUserData);
	}

	public static int GW_PF_SetEventCalBack(delegateEventCallBack pEventCallback, IntPtr pUserData)
	{
		return SevGatewayRpcClient.Instance.SetEventCallback(pEventCallback, pUserData);
	}

	public static int GW_PF_SetRecvEventCalBack(delegateRecvEventCallBack pRecvEventCallback, IntPtr pUserData)
	{
		return SevGatewayRpcClient.Instance.SetRecvEventCallback(pRecvEventCallback, pUserData);
	}

	public static int GW_PF_SetLogLevel(uint nLogLevel)
	{
		LogHelper.objLog.Info($"[网关客户端] 设置日志级别 {nLogLevel}（网关内部日志未迁移，仅记录）");
		return 0;
	}

	#endregion

	#region 内部工具

	/// <summary>
	/// 把托管结构数组按元素大小写入调用方分配的非托管缓冲区，返回真实条数。
	/// 元素类型取自数组本身，避免对每个规则结构各写一份复制代码。
	/// （纯内存编组工具，无 I/O；引擎侧规则回填与客户端规则回填共用。）
	/// </summary>
	internal static int CopyArrayToBuffer(Array source, IntPtr buffer, int arraySize, ref int realNum, int offset)
	{
		int total = source?.Length ?? 0;
		realNum = total;
		if (source == null || buffer == IntPtr.Zero || arraySize <= 0)
		{
			return 0;
		}
		Type elementType = source.GetType().GetElementType();
		int elementSize = Marshal.SizeOf(elementType);
		int count = Math.Min(total, arraySize);
		for (int i = 0; i < count; i++)
		{
			Marshal.StructureToPtr(source.GetValue(i), IntPtr.Add(buffer, offset + i * elementSize), false);
		}
		return 0;
	}

	private static int Call(int command, string operation, JsonObject args)
	{
		return Call(command, operation, args, out _);
	}

	private static int Call(int command, string operation, JsonObject args, out JsonObject body)
	{
		return SevGatewayRpcClient.Instance.Invoke(command, operation, args, out body);
	}

	private static int Call(string operation, string requestOperation, JsonObject args)
	{
		return Call(SevGatewayCommandTable.CodeOf(operation), operation, args);
	}

	private static int WriteNumber(uint moduleId, uint addressId, int count, string content, string operation, string kind)
	{
		JsonObject args = new JsonObject
		{
			["moduleId"] = (long)moduleId,
			["addressId"] = (long)addressId,
			["count"] = count,
			["text"] = content,
			["kind"] = kind
		};
		return Call(SevGatewayCommandTable.CodeOf(operation), operation, args);
	}

	private static int ReadParamListRoundtrip(string operation, uint moduleId, int addressId, IntPtr paramList)
	{
		JsonObject args = new JsonObject
		{
			["moduleId"] = (long)moduleId,
			["addressId"] = addressId,
			["params"] = SevGatewayWireCodec.ToParamList(ReadParamList(paramList))
		};
		int code = Call(SevGatewayCommandTable.CodeOf(operation), operation, args, out JsonObject body);
		if (code != 0)
		{
			return code;
		}
		JsonObject list = SevGatewayWire.GetObject(body, "params");
		if (list == null)
		{
			return SevGatewayWire.ErrorMalformedMessage;
		}
		if (paramList != IntPtr.Zero)
		{
			Marshal.StructureToPtr(SevGatewayWireCodec.FromParamList(list), paramList, false);
		}
		return 0;
	}

	private static GatewaySdkDefine.PARAM_VALUE_INFO_LIST ReadParamList(IntPtr paramList)
	{
		if (paramList == IntPtr.Zero)
		{
			return default;
		}
		return (GatewaySdkDefine.PARAM_VALUE_INFO_LIST)Marshal.PtrToStructure(
			paramList, typeof(GatewaySdkDefine.PARAM_VALUE_INFO_LIST));
	}

	private static int SetRuleArray(string operation, uint eventId, Array rules, int arraySize)
	{
		Array effective = rules;
		if (arraySize > 0 && rules != null && rules.Length > arraySize)
		{
			Array trimmed = Array.CreateInstance(rules.GetType().GetElementType(), arraySize);
			Array.Copy(rules, trimmed, arraySize);
			effective = trimmed;
		}
		JsonObject args = new JsonObject
		{
			["eventId"] = (long)eventId,
			["rules"] = SevGatewayWireCodec.ToArrayNode(effective)
		};
		return Call(SevGatewayCommandTable.CodeOf(operation), operation, args);
	}

	private static int GetRuleArray<T>(string operation, uint eventId, IntPtr buffer, int arraySize, ref int realNum)
		where T : struct
	{
		JsonObject args = new JsonObject
		{
			["eventId"] = (long)eventId,
			["arraySize"] = arraySize
		};
		int code = Call(SevGatewayCommandTable.CodeOf(operation), operation, args, out JsonObject body);
		if (SevGatewayWire.TryGetInt(body, "realNum", out int count))
		{
			realNum = count;
		}
		if (code != 0)
		{
			return code;
		}
		T[] values = ReadStructArray<T>(body, "rules");
		WriteStructArray(values, buffer, arraySize);
		return 0;
	}

	private static T[] ReadStructArray<T>(JsonObject body, string name) where T : struct
	{
		JsonArray node = SevGatewayWire.GetArray(body, name);
		return node == null ? Array.Empty<T>() : SevGatewayWireCodec.FromArrayNode<T>(node);
	}

	private static void WriteStructArray<T>(T[] values, IntPtr buffer, int arraySize) where T : struct
	{
		if (buffer == IntPtr.Zero || arraySize <= 0 || values == null || values.Length == 0)
		{
			return;
		}
		int elementSize = Marshal.SizeOf(typeof(T));
		SevGatewayWireCodec.WriteArrayToBuffer(values, elementSize, buffer, arraySize);
	}

	#endregion
}
