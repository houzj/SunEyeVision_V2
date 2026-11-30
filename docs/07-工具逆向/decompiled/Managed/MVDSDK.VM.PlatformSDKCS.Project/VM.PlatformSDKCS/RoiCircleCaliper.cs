using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RoiCircleCaliper
{
	public byte bRoiType;

	public byte bVersion;

	public float fCenterX;

	public float fCenterY;

	public float fOutterRadius;

	public float fStartAngle;

	public float fEndAngle;

	public float fWidth;

	public float fHeight;

	public int nNum;
}
