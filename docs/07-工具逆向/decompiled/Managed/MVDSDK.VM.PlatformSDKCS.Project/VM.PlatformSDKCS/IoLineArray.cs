using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public struct IoLineArray
{
	public int nValueNum;

	public Line[] pValueArr;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
