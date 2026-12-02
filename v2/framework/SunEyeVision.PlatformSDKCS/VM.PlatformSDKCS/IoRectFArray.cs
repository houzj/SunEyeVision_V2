using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

public struct IoRectFArray
{
	public int nValueNum;

	public RectF[] pValueArr;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
