using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_LINE_F
{
	public MVD_POINT_F stPointStart;

	public MVD_POINT_F stPointEnd;

	public float fAngle;
}
