using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_POINT_DF(double dfX, double dfY)
{
	public double dfX = dfX;

	public double dfY = dfY;
}
