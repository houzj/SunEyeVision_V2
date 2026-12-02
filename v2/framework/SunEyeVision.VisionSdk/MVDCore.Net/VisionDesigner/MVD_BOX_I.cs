using System;

namespace SunEyeVision.VisionSdk;

[Serializable]
public struct MVD_BOX_I
{
	public int nCenterX;

	public int nCenterY;

	public int nWidth;

	public int nHeight;

	public float fAngle;
}
