namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 3D图像接口
/// </summary>
public interface IVm3DImageData
{
	/// <summary>
	/// 图像类型
	/// </summary>
	int ImageMode { get; }

	/// <summary>
	/// 深度图数据
	/// </summary>
	IVmRangeImageData RangeImageData { get; }
}
