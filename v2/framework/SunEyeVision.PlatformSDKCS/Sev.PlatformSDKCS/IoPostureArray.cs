using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

public struct IoPostureArray
{
	public int nValueNum;

	public Posture[] pValueArr;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
