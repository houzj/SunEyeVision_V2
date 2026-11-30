using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 字符串类型
/// </summary>
public struct InputStringData
{
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
	public string strValue;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
	public byte[] strReserved;
}
