using System;

namespace SunEyeVision.SourceCommon.ExternalCall.MvbOCR;

public struct MVBOCR_CHARACTER_SEGMENT_PROC_RESULT
{
	public HKA_SIZE_I img_size;

	public IntPtr normalize_data;

	public IntPtr binary_data;

	public IntPtr foreground_data;

	public IntPtr character_external_box;
}
