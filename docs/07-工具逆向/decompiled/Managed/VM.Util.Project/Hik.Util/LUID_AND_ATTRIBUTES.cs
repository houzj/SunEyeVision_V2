using System.Runtime.InteropServices;

namespace Hik.Util;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct LUID_AND_ATTRIBUTES
{
	public LUID pLuid;

	public int Attributes;
}
