using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public struct StringData
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
	public string strValue;
}
