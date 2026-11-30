using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public struct InputStringData
{
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
	public string strValue;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
	public byte[] strReserved;
}
