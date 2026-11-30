using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_RECT_I(int nX, int nY, int nWidth, int nHeight)
{
	public int nX = nX;

	public int nY = nY;

	public int nWidth = nWidth;

	public int nHeight = nHeight;
}
