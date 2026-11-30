using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_ANNULUS_I
{
	public MVD_POINT_I stCenter;

	public int fInnerRadius;

	public int fOuterRadius;

	public float fStartAngle;

	public float fAngleExtend;
}
