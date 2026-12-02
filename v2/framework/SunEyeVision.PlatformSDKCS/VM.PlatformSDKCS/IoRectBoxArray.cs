using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

public struct IoRectBoxArray
{
	public int nValueNum;

	public RectBox[] pValueArr;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
