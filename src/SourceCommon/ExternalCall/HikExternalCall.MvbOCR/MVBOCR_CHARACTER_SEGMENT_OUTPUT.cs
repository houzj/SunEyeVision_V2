using System;

namespace SunEyeVision.SourceCommon.ExternalCall.MvbOCR;

public struct MVBOCR_CHARACTER_SEGMENT_OUTPUT
{
	public uint nCharNum;

	public IntPtr pCharList;

	public IntPtr pCharBoxList;
}
