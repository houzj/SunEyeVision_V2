using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public class MVD_ALG_IMAGE
{
	public MVD_IMAGE_FORMAT format;

	public int width;

	public int height;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public int[] step;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public IntPtr[] vir_base;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public IntPtr[] phy_base;

	public MVD_ALG_IMAGE()
	{
		step = new int[4];
		vir_base = new IntPtr[4];
		phy_base = new IntPtr[4];
	}
}
