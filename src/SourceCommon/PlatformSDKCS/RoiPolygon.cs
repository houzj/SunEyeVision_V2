using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 多边形ROI(归一化数据)
/// 获取或设置ROI时 根据实际点数传递数据长度
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RoiPolygon
{
	public byte bRoiType;

	public byte bVersion;

	public uint nVertexNum;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
	public RoiPoint[] stVertexPoints;
}
