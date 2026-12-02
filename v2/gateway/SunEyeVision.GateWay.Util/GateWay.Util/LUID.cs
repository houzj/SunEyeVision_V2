using System.Runtime.InteropServices;

namespace SunEyeVision.GateWay.Util;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct LUID
{
	public int LowPart;

	public int HighPart;
}
