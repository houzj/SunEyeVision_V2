using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public struct ImageDataArray
{
	public int nValueNum;

	public ByteArrayData[] aImageVal;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
