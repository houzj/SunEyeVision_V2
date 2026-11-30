using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.ImageProcess;

public struct MVIMAGE
{
	public IntPtr pData;

	public uint nSize;

	public uint nWidth;

	public uint nHeight;

	public uint nPixelFormat;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
	public uint[] nReserved;
}
