using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_POLYGON_I
{
	public int nVertexNum;

	public IntPtr ptrVertexPoints;
}
