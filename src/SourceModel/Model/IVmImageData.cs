using System;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 图像数据接口
/// </summary>
public interface IVmImageData
{
	/// <summary>
	/// 图像宽度
	/// </summary>
	int Width { get; }

	/// <summary>
	/// 图像高度
	/// </summary>
	int Height { get; }

	/// <summary>
	/// 图像数据
	/// </summary>
	IntPtr Data { get; }

	/// <summary>
	/// 图像数据长度
	/// </summary>
	int DataLenth { get; }

	/// <summary>
	/// 图像像素格式
	/// </summary>
	int ImageFormat { get; }
}
