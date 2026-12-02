using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

public struct IoPixelImage
{
	public PixelImage pValueArr;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
