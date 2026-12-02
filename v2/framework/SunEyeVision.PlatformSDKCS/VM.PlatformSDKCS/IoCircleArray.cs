using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

public struct IoCircleArray
{
	public int nValueNum;

	public Circle[] pValueArr;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
