using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_SIZE_F(int fWidth, int fHeight)
{
	public float fWidth = fWidth;

	public float fHeight = fHeight;
}
