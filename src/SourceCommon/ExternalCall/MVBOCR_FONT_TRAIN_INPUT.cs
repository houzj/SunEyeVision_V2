using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.MvbOCR;

public struct MVBOCR_FONT_TRAIN_INPUT
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public MVBOCR_CHARACTER_DATA[] train_instance;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public int[] train_label;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public MVBOCR_CHARACTER_FIELD_TYPE[] train_field;

	public int train_num;

	public IntPtr pre_trained_font;
}
