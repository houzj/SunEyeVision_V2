using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public struct FloatDataArray
{
	public int nValueNum;

	public float[] pFloatVal;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
