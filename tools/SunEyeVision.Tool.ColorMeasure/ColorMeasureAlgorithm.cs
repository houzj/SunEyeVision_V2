using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ColorMeasure;

/// <summary>颜色测量的 ROI（像素口径；Type 1 全图 / 2 矩形 / 3 圆环）。</summary>
internal sealed class ColorMeasureRoi
{
	public byte Type = 1;

	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double Angle;

	public double InnerRadius;

	public double OuterRadius;

	public double StartAngle;

	public double AngleExtend;

	public static ColorMeasureRoi FullFrame()
	{
		return new ColorMeasureRoi { Type = 1 };
	}
}

/// <summary>颜色测量结果（三通道按 C1/C2/C3 输出）。</summary>
internal sealed class ColorMeasureResult
{
	public int[] Min = new int[3];

	public int[] Max = new int[3];

	public double[] Mean = new double[3];

	public double[] Std = new double[3];

	public int[][] Histogram = new int[3][];

	public int PixelCount;
}

/// <summary>
/// 颜色测量算法（原厂颜色处理/颜色测量）。
///
/// 证据：帮助 GUID-F3570586-BF14-4F23-84B1-724F64AB0C75
/// （在指定颜色空间下统计 ROI 内三通道最小值、最大值、均值、标准差与直方图；支持 RGB/HSV/HSI）、
/// IMVSColorMeasureModuAlgorithmTab.xml（ColorSpace 1 RGB / 2 HSV / 3 HSI，C1~C3 限值控件）、
/// IMVSColorMeasureModu.xml（C1~C3 Min/Max 为 int、Mean/Std 为 float、Hist 为 int 数组）。
/// 输入为 Rgb24（字节序 R、G、B），按 ROI 内像素逐个换算通道值并四舍五入到 0~255 后统计；
/// 色相按 0~255 缩放，与颜色转换工具一致。限值判定影响的 ModuStatus 依赖平台模块级 NG 通路，本工具未实现。
/// </summary>
internal static class ColorMeasureAlgorithm
{
	public const int HistogramSize = 256;

	public static ColorMeasureResult Run(ImageData source, ColorMeasureRoi roi, int colorSpace)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (roi == null)
		{
			throw new ArgumentNullException(nameof(roi));
		}
		if (source.PixelFormat != System.Windows.Media.PixelFormats.Rgb24)
		{
			throw new NotSupportedException($"颜色测量需要 RGB 彩色图像（输入像素格式 {source.PixelFormat}）");
		}
		if (colorSpace < 1 || colorSpace > 3)
		{
			throw new NotSupportedException($"颜色测量颜色空间 {colorSpace} 不受支持（原厂取值 1~3）");
		}

		int width = source.Width;
		int height = source.Height;
		if (source.ImageBuffer.Length < width * height * 3)
		{
			throw new InvalidOperationException($"颜色测量输入缓冲长度 {source.ImageBuffer.Length} 小于 {width}×{height}×3");
		}

		ColorMeasureResult result = new ColorMeasureResult();
		for (int channel = 0; channel < 3; channel++)
		{
			result.Min[channel] = int.MaxValue;
			result.Max[channel] = int.MinValue;
			result.Histogram[channel] = new int[HistogramSize];
		}

		double[] sum = new double[3];
		double[] sumSquared = new double[3];

		GetBounds(roi, width, height, out int minX, out int maxX, out int minY, out int maxY);
		byte[] buffer = source.ImageBuffer;
		for (int y = minY; y <= maxY; y++)
		{
			for (int x = minX; x <= maxX; x++)
			{
				if (!Contains(roi, x, y))
				{
					continue;
				}
				int index = y * width + x;
				byte r = buffer[index * 3];
				byte g = buffer[index * 3 + 1];
				byte b = buffer[index * 3 + 2];
				ToChannels(r, g, b, colorSpace, out double c1, out double c2, out double c3);
				double[] values = { c1, c2, c3 };
				for (int channel = 0; channel < 3; channel++)
				{
					int value = ToChannelByte(values[channel]);
					result.Min[channel] = Math.Min(result.Min[channel], value);
					result.Max[channel] = Math.Max(result.Max[channel], value);
					result.Histogram[channel][value]++;
					sum[channel] += value;
					sumSquared[channel] += (double)value * value;
				}
				result.PixelCount++;
			}
		}

		for (int channel = 0; channel < 3; channel++)
		{
			if (result.PixelCount == 0)
			{
				result.Min[channel] = 0;
				result.Max[channel] = 0;
				continue;
			}
			double mean = sum[channel] / result.PixelCount;
			double variance = sumSquared[channel] / result.PixelCount - mean * mean;
			result.Mean[channel] = mean;
			result.Std[channel] = Math.Sqrt(Math.Max(0.0, variance));
		}
		return result;
	}

	private static void ToChannels(byte r, byte g, byte b, int colorSpace, out double c1, out double c2, out double c3)
	{
		if (colorSpace == 1)
		{
			c1 = r;
			c2 = g;
			c3 = b;
			return;
		}

		double max = Math.Max(r, Math.Max(g, b));
		double min = Math.Min(r, Math.Min(g, b));
		double delta = max - min;
		double hue = Hue(r, g, b, max, delta) * 255.0 / 360.0;
		if (colorSpace == 2)
		{
			c1 = hue;
			c2 = max <= 0.0 ? 0.0 : delta / max * 255.0;
			c3 = max;
			return;
		}

		double intensity = (r + g + b) / 3.0;
		c1 = hue;
		c2 = intensity <= 0.0 ? 0.0 : (1.0 - min / intensity) * 255.0;
		c3 = intensity;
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

	private static int ToChannelByte(double value)
	{
		if (value <= 0.0)
		{
			return 0;
		}
		if (value >= 255.0)
		{
			return 255;
		}
		return (int)Math.Round(value, MidpointRounding.AwayFromZero);
	}

	private static void GetBounds(ColorMeasureRoi roi, int width, int height, out int minX, out int maxX, out int minY, out int maxY)
	{
		if (roi.Type == 1)
		{
			minX = 0;
			maxX = width - 1;
			minY = 0;
			maxY = height - 1;
			return;
		}

		double radiusX;
		double radiusY;
		if (roi.Type == 2)
		{
			double radians = roi.Angle * Math.PI / 180.0;
			double cos = Math.Cos(radians);
			double sin = Math.Sin(radians);
			double halfWidth = Math.Abs(roi.Width) / 2.0;
			double halfHeight = Math.Abs(roi.Height) / 2.0;
			radiusX = Math.Abs(halfWidth * cos) + Math.Abs(halfHeight * sin);
			radiusY = Math.Abs(halfWidth * sin) + Math.Abs(halfHeight * cos);
		}
		else
		{
			double outer = Math.Abs(roi.OuterRadius);
			radiusX = outer;
			radiusY = outer;
		}

		minX = Math.Max(0, (int)Math.Floor(roi.CenterX - radiusX));
		maxX = Math.Min(width - 1, (int)Math.Ceiling(roi.CenterX + radiusX));
		minY = Math.Max(0, (int)Math.Floor(roi.CenterY - radiusY));
		maxY = Math.Min(height - 1, (int)Math.Ceiling(roi.CenterY + radiusY));
	}

	private static bool Contains(ColorMeasureRoi roi, int x, int y)
	{
		if (roi.Type == 1)
		{
			return true;
		}
		double dx = x - roi.CenterX;
		double dy = y - roi.CenterY;
		if (roi.Type == 2)
		{
			double radians = roi.Angle * Math.PI / 180.0;
			double cos = Math.Cos(radians);
			double sin = Math.Sin(radians);
			double halfWidth = Math.Abs(roi.Width) / 2.0;
			double halfHeight = Math.Abs(roi.Height) / 2.0;
			double along = dx * cos + dy * sin;
			double across = -dx * sin + dy * cos;
			return along >= -halfWidth && along < halfWidth && across >= -halfHeight && across < halfHeight;
		}

		double distance = Math.Sqrt(dx * dx + dy * dy);
		if (distance < roi.InnerRadius || distance > roi.OuterRadius)
		{
			return false;
		}
		double extend = roi.AngleExtend;
		if (extend >= 360.0 || extend <= 0.0)
		{
			return true;
		}
		double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
		double relative = NormalizeDegrees(angle - roi.StartAngle);
		return relative <= extend;
	}

	private static double NormalizeDegrees(double degrees)
	{
		degrees %= 360.0;
		if (degrees < 0.0)
		{
			degrees += 360.0;
		}
		return degrees;
	}
}
