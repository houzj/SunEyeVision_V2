namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 3D图像源模块数据类型
/// </summary>
public enum ImageSource3DModuleType
{
	/// <summary>
	/// 轮廓仪深度图
	/// </summary>
	ProfileRangeImageData,
	/// <summary>
	/// RGBD深度图
	/// </summary>
	RGBDRangeImageData,
	/// <summary>
	/// 通用
	/// </summary>
	StereoImageData,
	/// <summary>
	/// 轮廓仪亮度图
	/// </summary>
	ProfileIntensityImageData,
	/// <summary>
	/// RGBDrgb图
	/// </summary>
	RGBDRgbImageData,
	/// <summary>
	/// 深度图属性
	/// </summary>
	RangeAttribute,
	/// <summary>
	/// RGBD属性
	/// </summary>
	RGBDInnerParam
}
