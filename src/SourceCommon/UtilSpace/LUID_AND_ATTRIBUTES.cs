using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.UtilSpace;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct LUID_AND_ATTRIBUTES
{
	public LUID pLuid;

	public int Attributes;
}
