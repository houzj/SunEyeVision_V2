namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 3D图像基本数据
/// </summary>
public class ImageBaseData3D : ImageBaseData3D_Base
{
	/// <summary>
	/// 深度图像数据
	/// </summary>
	public RangeImageBaseData RangeImageData { get; internal set; }

	/// <summary>
	/// 原始图像数据
	/// </summary>
	public ImageBaseData OriginImageData { get; internal set; }

	/// <summary>
	/// 点云图像数据
	/// </summary>
	public RangeImageBaseData PointCloudImageData { get; internal set; }

	public ImageBaseData3D()
	{
		RangeImageData = null;
		OriginImageData = null;
		PointCloudImageData = null;
	}

	public ImageBaseData3D(int imageMode, RangeImageBaseData rangeImageData, ImageBaseData originImageData, RangeImageBaseData pointCloudImageData)
	{
		ImageMode = imageMode;
		RangeImageData = rangeImageData;
		OriginImageData = originImageData;
		PointCloudImageData = pointCloudImageData;
	}
}
