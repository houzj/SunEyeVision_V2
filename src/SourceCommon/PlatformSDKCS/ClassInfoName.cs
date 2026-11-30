using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 类别信息名称
/// </summary>
public class ClassInfoName
{
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string ClassName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string GrayValueName;

	public ClassInfoName()
	{
		ClassName = "ClassName";
		GrayValueName = "GrayValue";
	}
}
