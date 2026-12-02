using System;

namespace SunEyeVision.Core;

/// <summary>
/// 深度图像接口
/// </summary>
public interface ISevRangeImageData
{
	/// <summary>
	/// 深度图像数据
	/// </summary>
	IntPtr RangeData { get; }

	/// <summary>
	/// 深度图像数据长度
	/// </summary>
	int RangeDataLenth { get; }

	/// <summary>
	/// 亮度图像数据
	/// </summary>
	ISevImageData IntensityImageData { get; }

	/// <summary>
	/// 深度图像宽度
	/// </summary>
	int RangeWidth { get; }

	/// <summary>
	/// 深度图像高度
	/// </summary>
	int RangeHeight { get; }

	/// <summary>
	/// 深度图像像素格式
	/// </summary>
	int RangeImageFormat { get; }

	/// <summary>
	/// X偏移量
	/// </summary>
	int Xoffset { get; }

	/// <summary>
	/// Y偏移量
	/// </summary>
	int Yoffset { get; }

	/// <summary>
	/// Z偏移量
	/// </summary>
	int Zoffset { get; }

	/// <summary>
	/// X比例
	/// </summary>
	float Xscale { get; }

	/// <summary>
	/// Y比例
	/// </summary>
	float Yscale { get; }

	/// <summary>
	/// Z比例
	/// </summary>
	float Zscale { get; }
}
