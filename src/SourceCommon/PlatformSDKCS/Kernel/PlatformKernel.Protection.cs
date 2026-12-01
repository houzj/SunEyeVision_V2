using System;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

/// <summary>
/// 方案校验与加密狗的占位实现。
/// </summary>
/// <remarks>
/// 用户决定（2026-12-01）：加密部分**先占位**，不接原厂实现，后续自研；
/// 占位必须保证“无密码、格式可读、不抛异常”，不能因为加密未做而阻塞启动或打开方案。
/// 因此这些导出统一按“无加密”返回：无密码、数据透传、无加密狗。
/// 占位不等于已实现加密能力，接入真实加密时替换本文件。
/// </remarks>
public static partial class PlatformKernel
{
	/// <summary>方案版本显示串（占位：不模拟原厂版本号）。</summary>
	private const string SolutionSchemaDisplay = "SunEyeVision-1";

	/// <summary>
	/// 校验方案文件（原厂 <c>SolutionManager.CheckSolution</c>，<c>SolutionManager.cs:352-361</c>）。
	/// 占位：返回“无密码”，格式标记按文件是否存在给出；文件不存在也返回成功，
	/// 让调用方按 <c>nValidFormat=0</c> 处理，而不是抛异常卡住启动。
	/// </summary>
	public static int IMVS_CheckSolution(string strPath, ref uint pnHasPwd, ref uint pnValidFormat)
	{
		pnHasPwd = 0u;
		pnValidFormat = string.IsNullOrEmpty(strPath) || !System.IO.File.Exists(strPath) ? 0u : 1u;
		return IMVS_OK;
	}

	/// <summary>
	/// 校验方案密码（<c>SolutionManager.CheckPassword</c>，<c>SolutionManager.cs:363-372</c>）。
	/// 占位：无密码校验，恒返回正确。
	/// </summary>
	public static int IMVS_CheckPassword(string strPath, string strPassWord, ref int pnIsCorrect)
	{
		pnIsCorrect = 1;
		return IMVS_OK;
	}

	/// <summary>
	/// 取方案版本（<c>SolutionManager.GetSolutionVersion</c>，<c>SolutionManager.cs:374-385</c>）。
	/// 占位：返回本方 schema 标识，不做原厂版本迁移判断。
	/// </summary>
	public static int IMVS_GetSolutionVersion(IntPtr handle, string strPath, string strPassWord, ref ImvsSdkDefine.IMVS_SOLUTION_VERSION_INFO pstSolutionVersionInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		pstSolutionVersionInfo = new ImvsSdkDefine.IMVS_SOLUTION_VERSION_INFO
		{
			strTargetSolutionInfo = SolutionSchemaDisplay,
			strCurrentSolutionInfo = SolutionSchemaDisplay,
			nReserved = new uint[4]
		};
		return IMVS_OK;
	}

	/// <summary>数据是否被加密狗加密（占位：未加密）。</summary>
	public static int IMVS_CheckDataEncryptByDongle(IntPtr handle, IntPtr pData, uint nDataLen, ref bool bIsEncrypted)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		bIsEncrypted = false;
		return IMVS_OK;
	}

	/// <summary>取加密狗密钥（占位：无密钥）。</summary>
	public static int IMVS_GetEncryptionFromDongle(IntPtr handle, IntPtr pKeyBuff, uint nBuffSize, ref bool bIsContainKey)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		bIsContainKey = false;
		return IMVS_OK;
	}

	/// <summary>加密（占位：原样透传，长度不变）。</summary>
	public static int IMVS_DataEncryptByDongle(IntPtr handle, IntPtr pDataIn, uint nDataLenIn, IntPtr pKeyBuff, IntPtr pDataOut, uint nDataSizeOut, ref uint nDataLenOut)
	{
		return CopyThrough(handle, pDataIn, nDataLenIn, pDataOut, nDataSizeOut, ref nDataLenOut);
	}

	/// <summary>解密（占位：原样透传，长度不变）。</summary>
	public static int IMVS_DataDecryptByDongle(IntPtr handle, IntPtr pDataIn, uint nDataLenIn, IntPtr pKeyBuff, IntPtr pDataOut, uint nDataSizeOut, ref uint nDataLenOut)
	{
		return CopyThrough(handle, pDataIn, nDataLenIn, pDataOut, nDataSizeOut, ref nDataLenOut);
	}

	/// <summary>取加密狗系列号（占位：0 表示无加密狗）。</summary>
	public static int IMVS_GetDongleSeries(IntPtr handle, ref int nDongleSeries)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		nDongleSeries = 0;
		return IMVS_OK;
	}

	/// <summary>加密狗授权检查（占位：视为已授权，不阻塞启动）。</summary>
	public static int IMVS_PF_GetDongleAuthority(IntPtr handle)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		return IMVS_OK;
	}

	/// <summary>取加密狗信息（占位：无加密狗）。</summary>
	public static int IMVS_GetDongleInfo()
	{
		return IMVS_OK;
	}

	/// <summary>生成上报用的加密狗信息（占位：中性值，不声称有授权）。</summary>
	public static int IMVS_MakeServerReportDongleInfo(IntPtr handle, ref ImvsSdkDefine.IMVS_DONGLE_INFO pstDongleInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		pstDongleInfo = new ImvsSdkDefine.IMVS_DONGLE_INFO
		{
			nDongleStatus = 0,
			strDongleType = StringUtil.UTF8GetFixLenBytes(string.Empty, 16),
			nCameraNum = 0,
			nRemainTime = 0,
			nDongleSeries = 0,
			strDongleSerialNo = StringUtil.UTF8GetFixLenBytes(string.Empty, 16),
			nSoftLanguage = 0,
			nReserved = new uint[3]
		};
		return IMVS_OK;
	}

	/// <summary>加解密占位的共用实现：原样拷贝输入到输出。</summary>
	private static int CopyThrough(IntPtr handle, IntPtr pDataIn, uint nDataLenIn, IntPtr pDataOut, uint nDataSizeOut, ref uint nDataLenOut)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if ((pDataIn == IntPtr.Zero && nDataLenIn > 0u) || pDataOut == IntPtr.Zero || nDataLenIn > nDataSizeOut)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (nDataLenIn > 0u)
		{
			byte[] buffer = new byte[nDataLenIn];
			Marshal.Copy(pDataIn, buffer, 0, (int)nDataLenIn);
			Marshal.Copy(buffer, 0, pDataOut, (int)nDataLenIn);
		}
		nDataLenOut = nDataLenIn;
		return IMVS_OK;
	}
}
