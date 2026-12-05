using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.GlobalScript.Methods;

/// <summary>
/// 脚本侧平台 API（原厂 <c>VM.GlobalScript.Methods.PlatformSDKApi</c>）。
///
/// 接线保持原厂原样：类名、方法名、参数与调用顺序都不改，脚本宿主与用户脚本照旧调用。
/// 只替换最末端的实现——原厂这里逐个 <c>[DllImport(".\\iMVS-6000PlatformSDK.dll")]</c>，
/// 本产品不引用原厂原生库，改为调用本产品同名的 <c>IMVS_*</c> 托管入口（NativeMethods / ImvsPlatformSDK_API）。
/// 结构布局与原厂一致的类型，按字段复制后转调，不做语义裁剪。
/// </summary>
public class PlatformSDKApi
{
	/// <summary>
	/// 创建平台句柄（原厂 IMVS_CreateHandle）。
	/// 原厂脚本是独立进程，按客户端通信地址自建句柄连主进程；
	/// 本产品脚本宿主与平台同进程，句柄直接复用主进程句柄，不建立第二条连接。
	/// </summary>
	public static int IMVS_CreateHandle(ref IntPtr handle, ref PlatformSDKDefine.IMVS_PLATFORM_BASIC_INFO pstPlatformBasicInfo)
	{
		handle = CSevObjectBase.mhandle;
		return handle == IntPtr.Zero ? SevPlatformHost.ModuleNotSupported : SevPlatformHost.Ok;
	}

	/// <summary>销毁句柄（原厂 IMVS_DestroyHandle）。句柄归属主进程，脚本只借用，不销毁。</summary>
	public static int IMVS_DestroyHandle(IntPtr handle, uint nTakeoverType = 0u)
	{
		return handle == IntPtr.Zero ? SevPlatformHost.ParamNotExist : SevPlatformHost.Ok;
	}

	/// <summary>
	/// 设置主进程 REP 通信地址（原厂 IMVS_SetVmRepAddr4GlobalScript）。
	/// 同进程调用无需通信地址，保留接线并确认句柄有效。
	/// </summary>
	public static int IMVS_SetVmRepAddr4GlobalScript(IntPtr handle, string strVMRepAddr)
	{
		return handle == IntPtr.Zero ? SevPlatformHost.ParamNotExist : SevPlatformHost.Ok;
	}

	/// <summary>模块准备（原厂 IMVS_MakeModulesPrepared）。</summary>
	public static int IMVS_MakeModulesPrepared(IntPtr handle, IntPtr pstCamPicInfoList)
	{
		return NativeMethods.IMVS_MakeModulesPrepared(handle, pstCamPicInfoList);
	}

	/// <summary>模块准备·自执行版（原厂 IMVS_MakeModulesPreparedBySelfRun）。</summary>
	public static int IMVS_MakeModulesPreparedBySelfRun(IntPtr handle, IntPtr pstCamPicInfoList)
	{
		return NativeMethods.IMVS_MakeModulesPreparedBySelfRun(handle, pstCamPicInfoList);
	}

	/// <summary>方案级执行一次（原厂 IMVS_PF_ExecuteOnce）。</summary>
	public static int IMVS_PF_ExecuteOnce(IntPtr handle, string strCommand)
	{
		return ImvsPlatformSDK_API.IMVS_PF_ExecuteOnce_CS(handle, strCommand);
	}

	/// <summary>模块结果上报开关（原厂 IMVS_SetReportModuleResult_V2）。</summary>
	public static int IMVS_SetReportModuleResult_V2(IntPtr handle, PlatformSDKDefine.E_REPORT_RESULT_TYPE nMode, uint nModuId, bool bIsEnable)
	{
		return NativeMethods.IMVS_SetReportModuleResult_V2(
			handle, (ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE)nMode, nModuId, bIsEnable);
	}

	/// <summary>脚本上报数据（原厂 IMVS_ReportData），经后端转给平台脚本上报回调。</summary>
	public static int IMVS_ReportData(IntPtr handle, IntPtr pData, uint nDataLen)
	{
		return SevPlatformHost.ReportGlobalScriptData(pData, nDataLen);
	}

	/// <summary>读二进制参数（原厂 IMVS_GetBinaryData）。两侧结构布局一致，按字段复制。</summary>
	public static int IMVS_GetBinaryData(IntPtr handle, uint nModuleID, ref PlatformSDKDefine.IMVS_GET_BINARY_DATA_INFO strValue, uint nRecvWaitTime)
	{
		ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO target = new ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO
		{
			strName = strValue.strName,
			nBinaryDataMallocSize = strValue.nBinaryDataMallocSize,
			pBinaryData = strValue.pBinaryData,
			nBinaryLength = strValue.nBinaryLength,
			nReserved = strValue.nReserved
		};
		int result = NativeMethods.IMVS_GetBinaryData(handle, nModuleID, ref target, nRecvWaitTime);
		strValue.nBinaryLength = target.nBinaryLength;
		return result;
	}

	/// <summary>写二进制参数（原厂 IMVS_SetBinaryData）。</summary>
	public static int IMVS_SetBinaryData(IntPtr handle, uint nModuleID, ref PlatformSDKDefine.IMVS_SET_BINARY_DATA_INFO strValue, uint nRecvWaitTime)
	{
		ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO target = new ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO
		{
			strName = strValue.strName,
			pBinaryData = strValue.pBinaryData,
			nBinaryLenth = strValue.nBinaryLenth,
			nReserved = strValue.nReserved
		};
		return NativeMethods.IMVS_SetBinaryData(handle, nModuleID, ref target, nRecvWaitTime);
	}

	/// <summary>读二进制参数长度（原厂 IMVS_GetBinaryLength）。</summary>
	public static int IMVS_GetBinaryLength(IntPtr handle, uint nModuleID, ref PlatformSDKDefine.IMVS_GET_BINARY_LENGTH_INFO strValue, uint nRecvWaitTime)
	{
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO target = new ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO
		{
			strName = strValue.strName,
			nBinaryLength = strValue.nBinaryLength,
			nReserved = strValue.nReserved
		};
		int result = NativeMethods.IMVS_GetBinaryLength(handle, nModuleID, ref target, nRecvWaitTime);
		strValue.nBinaryLength = target.nBinaryLength;
		return result;
	}
}
