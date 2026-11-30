using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 二进制数据类型
/// </summary>
public struct BytesData
{
	public uint nDataLen;

	public IntPtr pData;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public int[] nReserved;
}
