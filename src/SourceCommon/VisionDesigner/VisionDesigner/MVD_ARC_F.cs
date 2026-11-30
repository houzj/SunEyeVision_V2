using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_ARC_F
{
	public MVD_POINT_F stCenter;

	public float radius;

	public float start_angle;

	public float angle_extend;
}
