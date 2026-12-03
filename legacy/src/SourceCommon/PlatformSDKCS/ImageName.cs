using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 图像信息名称
/// </summary>
public class ImageName
{
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string DataName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string WidthName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string HeightName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string PixelFormatName;

	public ImageName()
	{
		DataName = "InImage";
		WidthName = "InImageWidth";
		HeightName = "InImageHeight";
		PixelFormatName = "InImagePixelFormat";
	}
}
