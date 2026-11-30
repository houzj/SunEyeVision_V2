using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.GateWay.Server;

public class NativeMethods
{
	private const string sdkPath_x64 = "GW-PlatformSDK.dll";

	private const string proxyPath_x64 = "GatewayProxy.dll";

	[DllImport("GatewayProxy.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GP_Init(byte i, int nPort, int nPubPort);

	[DllImport("GatewayProxy.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GP_DeInit();

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_Init(bool isVM, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string pIp, int nPort);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_DeInit();

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_LoadSolution([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string pFilePath);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SaveSolution([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string pFilePath);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_AddModule([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string strName, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string strDisplayName, ref uint nModuleID);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_UpdateModule(uint nModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string strDisplayName);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_DeleteModule(uint nModuleID);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetModuleInfo(uint nModuleID, ref GatewaySdkDefine.MODULE_INFO stModuleInfo);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_AddModuleAddress(uint nModuleId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string pModuleAddressName, ref int nAddressId);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_DeleteModuleAddress(uint nModuleId, uint nAddressId);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetModuleAllAddressInfo(int nModuleId, IntPtr pArrayAsddressInfo, int nArraySize, ref int pRealNum);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetModuleParam(uint nModuleId, IntPtr pstModuleParamList, int nAddressId = -1);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetModuleParam(uint nModuleId, IntPtr pstModuleParamList, int nAddressId = -1);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetAllParam(uint nModuleId, IntPtr pstModuleParamList, int nAddressId = -1);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_WriteString(uint nModuleId, int nAddressId, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string pStringContent);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_WriteInt(uint nModuleId, uint nAddressId, int nIntNum, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string pIntContent);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_WriteFloat(uint nModuleId, uint nAddressId, int nIntNum, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string pFloatContent);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_WriteBytes(uint nModuleId, int nAddressId, uint nDataLength, IntPtr pData);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_ReadData(uint nModuleId, uint nAddressId, uint nDataSize, ref int nDataLength, IntPtr pData);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetAllModules(IntPtr pArrayModuleInfo, int nArraySize, ref int pRealNum);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetSerialList(IntPtr pBuffer, int nBufferSize, ref int pDataLen);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetGeneralLightList(bool bSync, IntPtr pBuffer, int nBufferSize, ref int pDataLen);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetNormalParam(uint nRecvEventId, IntPtr pParamList);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetNormalParam(int nEventId, IntPtr pstEventParamList);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_AddRecvEvent([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string strRecvEventName, ref uint nRecvEventId);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_DeleteRecvEvent(uint nRecvEventId);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetRecvEventInputRule(uint nRecvEventId, GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE[] pInputParam, int nArraySize);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetRecvEventInputRule(uint nRecvEventId, IntPtr pArrayInputParam, int nArraySize, ref int pRealNum);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetRecvEventOutputRule(uint nRecvEventId, GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[] pArrayOutputParam, int nArraySize);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetRecvEventOutputRule(uint nRecvEventId, IntPtr pArrayOutputRule, int nArraySize, ref int pRealNum);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetRecvEventOutputExternalRule(uint nRecvEventId, IntPtr pArrayOutputRule, int nArraySize, ref int pRealNum);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetRecvEventInputBytesParam(uint nRecvEventId, GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE[] pArrayInputBytesParam, int nArraySize);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetRecvEventInputBytesParam(uint nRecvEventId, IntPtr pArrayInputBytesParam, int nArraySize, ref int pRealNum);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_AddSendEvent([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string pSentEventName, ref uint nSendEventID);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_DeleteSendEvent(uint nSendEventID);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetSendEventSrciptPath(uint nSendEventID, ref byte bSeparator);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetSendEventInputRule(uint nSendEventID, GatewaySdkDefine.SEND_EVENT_INPUT_RULE[] pArrayInputParam, int nArraySize);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetSendEventOutputRule(uint nSendEventID, GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE[] pArrayOutputParam, int nArraySize);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetSendEventOutputRule(uint nSendEventID, IntPtr pArrayOutputParam, int nArraySize, ref int pRealNum);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetSendEventInputRule(uint nSendEventID, IntPtr pArrayInputParam, int nArraySize, ref int pRealNum);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetEventId(int nEventTyp, ref GatewaySdkDefine.EVENT_ID pstEventIdList);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_WriteBySendEvent(uint nSendEventId, IntPtr pArraySendEventValue, int nArraySize);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetLogLevel(uint nLogLevel);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetResultCallback(delegateResultCallBack fResultCallback, IntPtr pUserData);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetEventCalBack(delegateEventCallBack pEventCallback, IntPtr pUserData);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetRecvEventCalBack(delegateRecvEventCallBack pRecvEventCallback, IntPtr pUserData);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_CloseSolution();

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_AddHeart(ref int nHeartId);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_DeleteHeart(int nHeartId);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_SetSvcSerialMode([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "SunEyeVision.SourceCommon.GateWay.Server.UTF8Marshaler")] string szSerialMode);

	[DllImport("GW-PlatformSDK.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int GW_PF_GetSvcSerialMode(IntPtr pBuffer, int nBufferSize, ref int nDataLen);
}
