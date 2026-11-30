using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class PixelImage
{
	public ImageBaseData_V2 Image;

	public List<ClassInfo> Info;

	public PixelImage()
	{
		Image = new ImageBaseData_V2();
		Info = new List<ClassInfo>();
	}
}
