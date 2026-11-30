using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_POINT_I(int nX, int nY)
{
	public int nX = nX;

	public int nY = nY;
}
