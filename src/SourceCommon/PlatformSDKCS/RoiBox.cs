using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 矩形ROI(归一化数据)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RoiBox
{
	public byte bRoiType;

	public byte bVersion;

	public float fCenterX;

	public float fCenterY;

	public float fWidth;

	public float fHeight;

	public float fAngle;
}
