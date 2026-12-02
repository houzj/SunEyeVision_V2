namespace SunEyeVision.Core;

/// <summary>
/// 3D图像接口
/// </summary>
public interface ISev3DImageData
{
	/// <summary>
	/// 图像类型
	/// </summary>
	int ImageMode { get; }

	/// <summary>
	/// 深度图数据
	/// </summary>
	ISevRangeImageData RangeImageData { get; }
}
