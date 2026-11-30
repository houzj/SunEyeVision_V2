using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public struct IoAnnulusArray
{
	public int nValueNum;

	public Annulus[] pValueArr;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
