using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_POLYGON_F_V2
{
	public int nVertexNum;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
	public MVD_POINT_F[] stPoints;
}
