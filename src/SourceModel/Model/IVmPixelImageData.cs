namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 像素分类信息接口
/// </summary>
public interface IVmPixelImageData
{
	/// <summary>
	/// 像素信息
	/// </summary>
	IVmImageData ImageData { get; }

	/// <summary>
	/// 分类信息
	/// </summary>
	IVmClassInfo[] ClassInfo { get; }
}
