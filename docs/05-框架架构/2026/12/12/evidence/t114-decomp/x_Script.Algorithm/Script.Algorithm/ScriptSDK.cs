using System;
using System.Runtime.InteropServices;

namespace Script.Algorithm;

public class ScriptSDK
{
	private const string DLLPath = "ShellSDK.dll";

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_SetObjectValue(IntPtr m_hOutput, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, int nValueType, int nIndex, IntPtr pValue, int nDataSize);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_SetImageValue(int nModuleID, IntPtr hOutput, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, IntPtr pValue, int nDataSize, int nShareMemoryUseCount);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_SetImageValueEx(int nModuleID, IntPtr hOutput, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, IntPtr pValue, int nDataSize, IntPtr pShareMapping, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szShareName);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_ReleaseImageMemory(int nModuleID);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_SetBasicArrayValue(IntPtr m_hOutput, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, int nValueType, IntPtr pValue, int nDataSize);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_SetIntValue(IntPtr m_hOutput, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, int nIndex, int nValue);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_SetFloatValue(IntPtr m_hOutput, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, int nIndex, float fValue);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetIntValue(IntPtr m_hInput, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, int nIndex, ref int nCount, ref int nValue);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetFloatValue(IntPtr m_hInput, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, int nIndex, ref int nCount, ref float fValue);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetObjectValue(IntPtr m_hInput, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, int nValueType, int nIndex, int nBufferLen, ref int nCount, IntPtr pBuffer, ref int nDataSize);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetObjectValueForModule(int nModuleID, int nSetModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, int nIndex, int nBufferLen, ref int nCount, IntPtr pBuffer, ref int nDataSize, ref int nType);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetModuleParamValue(int nModuleID, int nSetModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, int nBufferLen, IntPtr pBuffer, ref int nDataSize);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_SetObjectValueForModuleParams(int nModuleID, int nSetModuleID, int type, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string pValue);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_Logger(int nModuleID, int logLevel, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string pValue);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_ReportData(int nModuleID, int nType, int nRet);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_Init_Logger();

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetNodeNum(ref int nNodeNum);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetPointset(IntPtr m_hInput, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, int nBufferLen, IntPtr pBuffer, ref int nDataLen);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_SetPointset(IntPtr m_hOutput, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szName, IntPtr pData, int nDataLen);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_SetVarValue(int nModuleID, int nVarModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szVarName, IntPtr pBuffer, int nBufferLen);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetVarValue(int nModuleID, int nVarModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szVarName, int nBufferLen, IntPtr pBuffer, ref int pDataLen);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetVarSubIOInfo(int nVarModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szVarName, int nBufferLen, IntPtr pBuffer, ref int pDataLen);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetLocalVarModuleByID(int nModuleID, ref int nVarModuleID);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetVarIOValue(int nVarModuleID, int nSetModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szVarIOName, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szVarSubIOName, int nBufferLen, IntPtr pBuffer, ref int pDataLen);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_SetVarValueString(int nModuleID, int nVarModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szVarName, IntPtr pBuffer, int nBufferLen);

	[DllImport("ShellSDK.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int Shell_GetVarValueString(int nModuleID, int nVarModuleID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Script.Algorithm.UTF8Marshaler")] string szVarName, int nBufferLen, IntPtr pBuffer, ref int pDataLen);
}
