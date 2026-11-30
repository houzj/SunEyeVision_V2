using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RoiPoint
{
	public float fX;

	public float fY;
}
