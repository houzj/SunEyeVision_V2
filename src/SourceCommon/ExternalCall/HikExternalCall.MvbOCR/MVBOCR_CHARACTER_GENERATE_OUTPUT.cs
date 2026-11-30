using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.MvbOCR;

public struct MVBOCR_CHARACTER_GENERATE_OUTPUT
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 320)]
	public MVBOCR_CHARACTER_DATA[] generate_data;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 320)]
	public int[] generate_label;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 320)]
	public MVBOCR_CHARACTER_FIELD_TYPE[] generate_field;

	public int generate_num;
}
