using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 图像数据类型
/// </summary>
public class PixelImage
{
	public ImageBaseData Image;

	public List<ClassInfo> Info;

	public PixelImage()
	{
		Image = new ImageBaseData();
		Info = new List<ClassInfo>();
	}
}
