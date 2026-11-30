using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.MvbOCR;

public struct HKA_IMAGE
{
	public HKA_IMAGE_FORMAT format;

	public int width;

	public int height;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public int[] step;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public IntPtr[] data;
}
