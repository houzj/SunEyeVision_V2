using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public struct StringDataArray
{
	public int nValueNum;

	public StringData[] astStringVal;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
