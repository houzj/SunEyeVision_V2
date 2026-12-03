using System;

namespace SunEyeVision.VisionSdk;

[Serializable]
public struct MVD_POINT_F(float fX, float fY)
{
	public float fX = fX;

	public float fY = fY;
}
