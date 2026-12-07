using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.MultiLabelFilter;

/// <summary>
/// 多标签筛选算法（原厂拆分组合/多标签筛选）。
///
/// 证据：帮助 GUID-2DFB7F80-1E6E-4466-9757-D963044BC119
/// （「将输入图像中指定像素列表的像素值设置为 255，其余设置为 0」；
///  DL 实例分割示例中列表为 0 时，类别 1/2/3 → 0、背景 0 → 255，与规则一致）。
/// 输入按 Mono8 单通道处理，标签值超出 0~255 直接报错，不做截断。
/// </summary>
internal static class MultiLabelFilterAlgorithm
{
	public const byte WhiteValue = 255;

	public const byte BlackValue = 0;

	public const int MaxLabelValue = 255;

	public static ImageData Run(ImageData source, int[] classIndices)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (classIndices == null)
		{
			throw new ArgumentNullException(nameof(classIndices));
		}

		bool[] keep = new bool[MaxLabelValue + 1];
		for (int i = 0; i < classIndices.Length; i++)
		{
			int value = classIndices[i];
			if (value < 0 || value > MaxLabelValue)
			{
				throw new NotSupportedException($"多标签筛选类别编号 {value} 超出 Mono8 取值范围 0~{MaxLabelValue}");
			}
			keep[value] = true;
		}

		int width = source.Width;
		int height = source.Height;
		byte[] output = new byte[width * height];
		byte[] input = source.ImageBuffer;
		for (int i = 0; i < output.Length; i++)
		{
			output[i] = keep[input[i]] ? WhiteValue : BlackValue;
		}

		return new ImageData
		{
			ImageBuffer = output,
			Width = width,
			Height = height,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = 17301505u
		};
	}
}
