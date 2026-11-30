using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public struct IoFixtureArray
{
	public int nValueNum;

	public Fixture[] pValueArr;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
