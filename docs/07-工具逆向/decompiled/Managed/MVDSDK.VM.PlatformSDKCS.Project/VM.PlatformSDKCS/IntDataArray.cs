using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public struct IntDataArray
{
	public int nValueNum;

	public int[] pIntVal;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
