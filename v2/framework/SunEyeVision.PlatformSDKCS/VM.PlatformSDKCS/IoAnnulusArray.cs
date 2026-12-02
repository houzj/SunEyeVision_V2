using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

public struct IoAnnulusArray
{
	public int nValueNum;

	public Annulus[] pValueArr;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
