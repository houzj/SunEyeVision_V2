using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public struct IoClassInfoArray
{
	public int nValueNum;

	public ClassInfo[] pValueArr;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
