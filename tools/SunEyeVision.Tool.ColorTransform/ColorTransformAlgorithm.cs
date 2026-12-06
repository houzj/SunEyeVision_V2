using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ColorTransform;

/// <summary>颜色转换参数快照（原厂 IMVSColorTransformModuAlgorithm.xml）。</summary>
internal sealed class ColorTransformOptions
{
	/// <summary>1 RGB→灰度 / 2 RGB→HSV / 3 RGB→HSI / 4 RGB→YUV。</summary>
	public int ColorTransformType = 1;

	/// <summary>灰度转换比例：1 通用 / 2 平均 / 3 最小 / 4 最大 / 5 自设比例 / 6 R / 7 B / 8 G / 9 无约束比例。</summary>
	public int Rgb2GrayType = 1;

	/// <summary>HSV/HSI/YUV 显示通道：0 第一 / 1 第二 / 2 第三。</summary>
	public int ShowChannel;

	/// <summary>自设比例的 R/G/B 整数权重（0~100）。</summary>
	public double RatioR = 1.0;

	public double RatioG = 1.0;

	public double RatioB = 1.0;

	/// <summary>无约束比例的浮点权重（-1000~1000）。</summary>
	public double RatioNsR = 0.33;

	public double RatioNsG = 0.33;

	public double RatioNsB = 0.33;
}

/// <summary>
/// 颜色转换算法（原厂颜色处理/颜色转换）。
///
/// 证据：帮助 GUID-4E31F1F1-DC1D-485F-BB8A-A1D8659FD887（灰度七种比例公式原文）、
/// IMVSColorTransformModuAlgorithmTab.xml（ColorTransformType 1~4、RGB2GrayType 1~9、ShowChannel 0~2 枚举；
/// 整数比例 0~100、浮点比例 -1000~1000）、IMVSColorTransformModuAlgorithm.xml（默认值）。
/// 输入为 Rgb24 缓冲，字节序 R、G、B（ImageSaveOpenCvHelper.cs:760-763 对 Rgb24 按 RGB→BGR 转换）。
/// HSV/HSI/YUV 为通用标准换算（帮助未给公式）：色相按 0~255 缩放，S/V/I/Y/U/V 均 0~255，
/// 与颜色测量通道限值 0~255（IMVSColorMeasureModuAlgorithm.xml C1/C2/C3 限值上限 255）一致。
/// </summary>
internal static class ColorTransformAlgorithm
{
	public const uint Mono8PixelFormat = 17301505u;

	public static ImageData Run(ImageData source, ColorTransformOptions options)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (source.PixelFormat != System.Windows.Media.PixelFormats.Rgb24)
		{
			throw new NotSupportedException($"颜色转换需要 RGB 彩色图像（输入像素格式 {source.PixelFormat}）");
		}

		int width = source.Width;
		int height = source.Height;
		int pixels = width * height;
		if (source.ImageBuffer.Length < pixels * 3)
		{
			throw new InvalidOperationException($"颜色转换输入缓冲长度 {source.ImageBuffer.Length} 小于 {width}×{height}×3");
		}

		byte[] output = new byte[pixels];
		byte[] input = source.ImageBuffer;
		switch (options.ColorTransformType)
		{
			case 1:
				ConvertToGray(input, output, pixels, options);
				break;
			case 2:
				ConvertToHsv(input, output, pixels, options.ShowChannel);
				break;
			case 3:
				ConvertToHsi(input, output, pixels, options.ShowChannel);
				break;
			case 4:
				ConvertToYuv(input, output, pixels, options.ShowChannel);
				break;
			default:
				throw new NotSupportedException($"颜色转换类型 {options.ColorTransformType} 不受支持（原厂取值 1~4）");
		}

		return new ImageData
		{
			ImageBuffer = output,
			Width = width,
			Height = height,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	private static void ConvertToGray(byte[] input, byte[] output, int pixels, ColorTransformOptions options)
	{
		for (int i = 0; i < pixels; i++)
		{
			double r = input[i * 3];
			double g = input[i * 3 + 1];
			double b = input[i * 3 + 2];
			double value;
			switch (options.Rgb2GrayType)
			{
				case 1:
					value = 0.299 * r + 0.587 * g + 0.114 * b;
					break;
				case 2:
					value = (r + g + b) / 3.0;
					break;
				case 3:
					value = Math.Min(r, Math.Min(g, b));
					break;
				case 4:
					value = Math.Max(r, Math.Max(g, b));
					break;
				case 5:
				{
					double sum = options.RatioR + options.RatioG + options.RatioB;
					if (sum <= 0.0)
					{
						throw new InvalidOperationException("颜色转换自设比例 R/G/B 权重之和为 0，无法换算");
					}
					value = (options.RatioR * r + options.RatioG * g + options.RatioB * b) / sum;
					break;
				}
				case 6:
					value = r;
					break;
				case 7:
					value = b;
					break;
				case 8:
					value = g;
					break;
				case 9:
					value = options.RatioNsR * r + options.RatioNsG * g + options.RatioNsB * b;
					break;
				default:
					throw new NotSupportedException($"颜色转换灰度比例 {options.Rgb2GrayType} 不受支持（原厂取值 1~9）");
			}
			output[i] = ToByte(value);
		}
	}

	/// <summary>RGB→HSV：色相 0~255（H/360×255），S、V 0~255。</summary>
	private static void ConvertToHsv(byte[] input, byte[] output, int pixels, int channel)
	{
		if (channel < 0 || channel > 2)
		{
			throw new NotSupportedException($"颜色转换显示通道 {channel} 不受支持（原厂取值 0~2）");
		}
		for (int i = 0; i < pixels; i++)
		{
			double r = input[i * 3];
			double g = input[i * 3 + 1];
			double b = input[i * 3 + 2];
			double max = Math.Max(r, Math.Max(g, b));
			double min = Math.Min(r, Math.Min(g, b));
			double delta = max - min;
			double value;
			if (channel == 0)
			{
				value = Hue(r, g, b, max, delta) * 255.0 / 360.0;
			}
			else if (channel == 1)
			{
				value = max <= 0.0 ? 0.0 : delta / max * 255.0;
			}
			else
			{
				value = max;
			}
			output[i] = ToByte(value);
		}
	}

	/// <summary>RGB→HSI：色相 0~255（H/360×255），S、I 0~255。</summary>
	private static void ConvertToHsi(byte[] input, byte[] output, int pixels, int channel)
	{
		if (channel < 0 || channel > 2)
		{
			throw new NotSupportedException($"颜色转换显示通道 {channel} 不受支持（原厂取值 0~2）");
		}
		for (int i = 0; i < pixels; i++)
		{
			double r = input[i * 3];
			double g = input[i * 3 + 1];
			double b = input[i * 3 + 2];
			double max = Math.Max(r, Math.Max(g, b));
			double min = Math.Min(r, Math.Min(g, b));
			double delta = max - min;
			double intensity = (r + g + b) / 3.0;
			double value;
			if (channel == 0)
			{
				value = Hue(r, g, b, max, delta) * 255.0 / 360.0;
			}
			else if (channel == 1)
			{
				value = intensity <= 0.0 ? 0.0 : (1.0 - min / intensity) * 255.0;
			}
			else
			{
				value = intensity;
			}
			output[i] = ToByte(value);
		}
	}

	/// <summary>RGB→YUV（BT.601）：Y、U、V 均 0~255，U/V 以 128 为零点。</summary>
	private static void ConvertToYuv(byte[] input, byte[] output, int pixels, int channel)
	{
		if (channel < 0 || channel > 2)
		{
			throw new NotSupportedException($"颜色转换显示通道 {channel} 不受支持（原厂取值 0~2）");
		}
		for (int i = 0; i < pixels; i++)
		{
			double r = input[i * 3];
			double g = input[i * 3 + 1];
			double b = input[i * 3 + 2];
			double value;
			if (channel == 0)
			{
				value = 0.299 * r + 0.587 * g + 0.114 * b;
			}
			else if (channel == 1)
			{
				value = -0.14713 * r - 0.28886 * g + 0.436 * b + 128.0;
			}
			else
			{
				value = 0.615 * r - 0.51499 * g - 0.10001 * b + 128.0;
			}
			output[i] = ToByte(value);
		}
	}

	private static double Hue(double r, double g, double b, double max, double delta)
	{
		if (delta <= 0.0)
		{
			return 0.0;
		}
		double hue;
		if (max == r)
		{
			hue = 60.0 * ((g - b) / delta);
		}
		else if (max == g)
		{
			hue = 60.0 * ((b - r) / delta + 2.0);
		}
		else
		{
			hue = 60.0 * ((r - g) / delta + 4.0);
		}
		if (hue < 0.0)
		{
			hue += 360.0;
		}
		return hue >= 360.0 ? hue - 360.0 : hue;
	}

	private static byte ToByte(double value)
	{
		if (value <= 0.0)
		{
			return 0;
		}
		if (value >= 255.0)
		{
			return 255;
		}
		return (byte)Math.Round(value, MidpointRounding.AwayFromZero);
	}
}
