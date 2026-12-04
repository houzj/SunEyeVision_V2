using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public struct ByteArrayData
{
	public uint nDataLen;

	public byte[] pData;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
