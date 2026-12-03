using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_POINT_S(short sX, short sY)
{
	public short sX = sX;

	public short sY = sY;
}
