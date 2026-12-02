namespace SunEyeVision.Core;

/// <summary>
/// 像素分类信息接口
/// </summary>
public interface ISevPixelImageData
{
	/// <summary>
	/// 像素信息
	/// </summary>
	ISevImageData ImageData { get; }

	/// <summary>
	/// 分类信息
	/// </summary>
	ISevClassInfo[] ClassInfo { get; }
}
