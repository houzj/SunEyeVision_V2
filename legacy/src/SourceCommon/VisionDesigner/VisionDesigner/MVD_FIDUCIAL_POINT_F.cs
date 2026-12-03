using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_FIDUCIAL_POINT_F
{
	public MVD_POINT_F stPosition;

	public float fAngle;

	public float fScaleX;

	public float fScaleY;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
	public int[] nReserved;

	public MVD_FIDUCIAL_POINT_F(MVD_POINT_F point, float angle)
	{
		stPosition = point;
		fAngle = angle;
		fScaleX = 1f;
		fScaleY = 1f;
		nReserved = new int[6];
	}

	public MVD_FIDUCIAL_POINT_F(MVD_POINT_F point, float angle, float scaleX, float scaleY)
	{
		stPosition = point;
		fAngle = angle;
		fScaleX = scaleX;
		fScaleY = scaleY;
		nReserved = new int[6];
	}
}
