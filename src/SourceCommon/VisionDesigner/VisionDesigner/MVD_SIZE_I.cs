using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_SIZE_I(int nWidth, int nHeight)
{
	public int nWidth = nWidth;

	public int nHeight = nHeight;
}
