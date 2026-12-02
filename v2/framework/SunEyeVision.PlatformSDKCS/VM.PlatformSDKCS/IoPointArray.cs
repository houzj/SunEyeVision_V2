using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

public struct IoPointArray
{
	public int nValueNum;

	public PointF[] pValueArr;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
