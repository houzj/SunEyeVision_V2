using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_LINE_I
{
	public MVD_POINT_I stPointStart;

	public MVD_POINT_I stPointEnd;

	public float fAngle;
}
