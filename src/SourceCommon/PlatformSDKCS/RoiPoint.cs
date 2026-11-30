using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 点ROI(归一化数据)
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RoiPoint
{
	public float fX;

	public float fY;
}
