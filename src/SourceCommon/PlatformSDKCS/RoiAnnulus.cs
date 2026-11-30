using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 圆环ROI(归一化数据)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RoiAnnulus
{
	public byte bRoiType;

	public byte bVersion;

	public RoiPoint stCenterPoint;

	public float fInnerRadius;

	public float fOuterRadius;

	public float fStartAngle;

	public float fEndAngle;
}
