using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 直线卡尺ROI(归一化数据)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RoiLineCaliper
{
	public byte bRoiType;

	public byte bVersion;

	public float fStartX;

	public float fStartY;

	public float fEndX;

	public float fEndY;

	public float fWidth;

	public float fHeight;

	public float fAngle;

	public int nNum;
}
