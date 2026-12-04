using System;

namespace HikExternalCall.MvbOCR;

public struct MVBOCR_CHARACTER_SEGMENT_OUTPUT
{
	public uint nCharNum;

	public IntPtr pCharList;

	public IntPtr pCharBoxList;
}
