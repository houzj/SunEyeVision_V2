using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 字符串信息
/// </summary>
public struct StringData
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
	public string strValue;
}
