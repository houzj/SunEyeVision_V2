using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_RECT_F(float fX, float fY, float fWidth, float fHeight)
{
	public float fX = fX;

	public float fY = fY;

	public float fWidth = fWidth;

	public float fHeight = fHeight;
}
