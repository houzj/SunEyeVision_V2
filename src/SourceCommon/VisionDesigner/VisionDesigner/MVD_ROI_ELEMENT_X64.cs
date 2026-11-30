using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
[StructLayout(LayoutKind.Explicit, Size = 64)]
public struct MVD_ROI_ELEMENT_X64
{
	[FieldOffset(0)]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
	public byte[] stRectIRoi;

	[FieldOffset(0)]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
	public byte[] stBoxFRoi;

	[FieldOffset(0)]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
	public byte[] stCircleFRoi;

	[FieldOffset(0)]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
	public byte[] stAnnulusFRoi;

	[FieldOffset(0)]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
	public byte[] stPolygonIRoi;

	[FieldOffset(0)]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
	public byte[] stRoiMask;
}
