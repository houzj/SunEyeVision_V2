using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.MvbOCR;

public struct MVBOCR_CHARACTER_GENERATE_INPUT
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
	public MVBOCR_CHARACTER_DATA[] character_data;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
	public int[] character_label;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
	public MVBOCR_CHARACTER_FIELD_TYPE[] character_field;

	public int character_num;
}
