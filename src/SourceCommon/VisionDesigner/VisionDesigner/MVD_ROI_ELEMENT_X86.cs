using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
[StructLayout(LayoutKind.Explicit, Size = 44)]
public struct MVD_ROI_ELEMENT_X86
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
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 44)]
	public byte[] stRoiMask;
}
