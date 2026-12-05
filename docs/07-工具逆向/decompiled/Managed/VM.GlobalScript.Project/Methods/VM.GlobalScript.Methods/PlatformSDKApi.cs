using System;
using System.Runtime.InteropServices;

namespace VM.GlobalScript.Methods;

public class PlatformSDKApi
{
	private const string ThirdPath = "..\\PublicFile\\x64\\iMVS-6000PlatformSDK.dll";

	private const string CurrenPath = ".\\iMVS-6000PlatformSDK.dll";

	private const string DLLPath = ".\\iMVS-6000PlatformSDK.dll";

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_CreateHandle(ref IntPtr handle, ref PlatformSDKDefine.IMVS_PLATFORM_BASIC_INFO pstPlatformBasicInfo);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_DestroyHandle(IntPtr handle, uint nTakeoverType = 0u);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetVmRepAddr4GlobalScript(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.GlobalScript.Methods.UTF8Marshaler")] string strVMRepAddr);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_MakeModulesPrepared(IntPtr handle, IntPtr pstCamPicInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_MakeModulesPreparedBySelfRun(IntPtr handle, IntPtr pstCamPicInfoList);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_PF_ExecuteOnce(IntPtr handle, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "VM.GlobalScript.Methods.UTF8Marshaler")] string strCommand);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetReportModuleResult_V2(IntPtr handle, PlatformSDKDefine.E_REPORT_RESULT_TYPE nMode, uint nModuId, bool bIsEnable);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_ReportData(IntPtr handle, IntPtr pData, uint nDataLen);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetBinaryData(IntPtr handle, uint nModuleID, ref PlatformSDKDefine.IMVS_GET_BINARY_DATA_INFO strValue, uint nRecvWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_SetBinaryData(IntPtr handle, uint nModuleID, ref PlatformSDKDefine.IMVS_SET_BINARY_DATA_INFO strValue, uint nRecvWaitTime);

	[DllImport(".\\iMVS-6000PlatformSDK.dll")]
	public static extern int IMVS_GetBinaryLength(IntPtr handle, uint nModuleID, ref PlatformSDKDefine.IMVS_GET_BINARY_LENGTH_INFO strValue, uint nRecvWaitTime);
}
