using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RoiPolygon
{
	public byte bRoiType;

	public byte bVersion;

	public uint nVertexNum;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
	public RoiPoint[] stVertexPoints;
}
