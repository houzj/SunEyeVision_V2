using System.Runtime.InteropServices;

namespace GateWay.Util;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct LUID
{
	public int LowPart;

	public int HighPart;
}
