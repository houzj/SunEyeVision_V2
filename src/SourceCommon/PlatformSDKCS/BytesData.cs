using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public struct BytesData
{
	public uint nDataLen;

	public IntPtr pData;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public int[] nReserved;
}
