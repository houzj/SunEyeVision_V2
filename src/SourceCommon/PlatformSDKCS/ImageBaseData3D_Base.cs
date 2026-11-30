namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class ImageBaseData3D_Base
{
	/// <summary>
	/// 图像类型（1:原始图 4:轮廓图 7:深度图）
	/// </summary>
	public int ImageMode { get; internal set; }

	public ImageBaseData3D_Base()
	{
		ImageMode = 7;
	}
}
