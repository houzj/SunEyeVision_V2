using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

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
