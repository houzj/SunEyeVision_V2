using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.UtilSpace;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct LUID
{
	public int LowPart;

	public int HighPart;
}
