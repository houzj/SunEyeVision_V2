namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class ImageBaseData3D_V2 : ImageBaseData3D_Base
{
	/// <summary>
	/// 深度图像数据
	/// </summary>
	public RangeImageBaseData_V2 RangeImageData { get; internal set; }

	public ImageBaseData3D_V2()
	{
		RangeImageData = null;
	}

	public ImageBaseData3D_V2(int imageMode, RangeImageBaseData_V2 rangeImageData)
	{
		ImageMode = imageMode;
		RangeImageData = rangeImageData;
	}
}
