using System;

namespace SunEyeVision.SourceCommon.ExternalCall.MvbOCR;

public struct MVBOCR_CHARACTER_DATA
{
	public HKA_SIZE_I character_size;

	public IntPtr character_gray_data;

	public IntPtr character_binary_data;
}
