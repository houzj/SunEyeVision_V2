using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public class MVD_IMAGE
{
	public MVD_IMAGE_FORMAT format;

	public int width;

	public int height;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public int[] step;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public IntPtr[] data;

	public MVD_IMAGE()
	{
		step = new int[4];
		data = new IntPtr[4];
	}
}
