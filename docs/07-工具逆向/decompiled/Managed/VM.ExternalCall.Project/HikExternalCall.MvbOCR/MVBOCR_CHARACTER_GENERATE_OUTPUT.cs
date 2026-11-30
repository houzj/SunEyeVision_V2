using System.Runtime.InteropServices;

namespace HikExternalCall.MvbOCR;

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
