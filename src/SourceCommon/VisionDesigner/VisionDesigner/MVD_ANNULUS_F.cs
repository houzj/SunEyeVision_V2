using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_ANNULUS_F
{
	public MVD_POINT_F stCenter;

	public float fInnerRadius;

	public float fOuterRadius;

	public float fStartAngle;

	public float fAngleExtend;
}
