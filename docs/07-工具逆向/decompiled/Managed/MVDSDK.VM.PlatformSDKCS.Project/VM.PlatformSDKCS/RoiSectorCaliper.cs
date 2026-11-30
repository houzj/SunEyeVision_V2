using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RoiSectorCaliper
{
	public byte bRoiType;

	public byte bVersion;

	public float fStartX;

	public float fStartY;

	public float fEndX;

	public float fEndY;

	public float fRadius;

	public float fWidth;

	public float fHeight;

	public int nNum;

	public int nLargeArc;

	public int nClockWise;
}
