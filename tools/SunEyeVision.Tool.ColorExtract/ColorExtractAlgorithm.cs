using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ColorExtract;

/// <summary>颜色抽取的检测区域（像素口径；Type 1 全图 / 2 矩形 / 3 圆环或扇形环）。</summary>
internal sealed class ColorExtractRoi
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

	public static ColorExtractRoi FullFrame()
	{
		return new ColorExtractRoi { Type = 1 };
	}
}

/// <summary>
/// 一个颜色范围条目（原厂 <c>ColorExtractList</c> 序列化字段：
/// C1High,C1Low,C2High,C2Low,C3High,C3Low,ColorTypes,IsColorInversion,IsChecked）。
/// </summary>
internal sealed class ColorExtractRange
{
	/// <summary>1 RGB / 2 HSV / 3 HSI（RangeInfo.ColorTypes）。</summary>
	public int ColorSpace = 1;

	public int C1Low;

	public int C1High = 255;

	public int C2Low;

	public int C2High = 255;

	public int C3Low;

	public int C3High = 255;

	public bool Inverted;

	public bool Enabled = true;
}

/// <summary>颜色抽取参数快照（IMVSColorExtractModuAlgorithm.xml + 参数页 InputColorRange）。</summary>
internal sealed class ColorExtractOptions
{
	public bool AreaLimitEnable;

	public double AreaLimitLow = 1;

	public double AreaLimitHigh = 9999999;

	public List<ColorExtractRange> Ranges = new List<ColorExtractRange>();
}

/// <summary>颜色抽取结果：二值输出图 + 总面积 + 面积判据 + 检测区域几何。</summary>
internal sealed class ColorExtractOutcome
{
	public ImageData OutputImage;

	public long TotalArea;

	public bool Passed;

	public ColorExtractRoi Roi;
}

/// <summary>
/// 颜色抽取算法（原厂颜色处理/颜色抽取）。
///
/// 证据：帮助 GUID-C0B99F55-AEA1-47A2-8A8E-FCAEA4F4D8D9
/// （以彩色图像为输入，按指定颜色空间 RGB/HSV/HSI 的三通道阈值抽取目标区域，
/// 输出仅含目标区域的二值图：目标 255、其它 0，并输出目标区域总面积；
/// 多个颜色范围取并集，仅勾选（使能）的范围参与；颜色反转为该范围颜色集合的补集）、
/// IMVSColorExtractModuAlgorithm.xml（AreaLimitEnable=False、AreaLimitLow=1、AreaLimitHigh=9999999、
/// InputColorRange 默认 255,0,255,0,255,0,1,0,1）、
/// IMVSColorExtractModuAlgorithmTab.xml（ROI 形状 Box/SectorRing/Sector；结果显示页面积判据）、
/// RangeInfo.cs:576-579（条目序列化顺序）与 ColorExtractList.cs:383-461（解析顺序）。
/// 通道换算与颜色测量/颜色转换同口径：H 按 0~255 缩放，S/V/I 0~255，
/// 逐像素四舍五入到整字节后再与上下限比较（ColorMeasureAlgorithm.ToChannels）。
/// 色相通道（HSV/HSI 的通道一）支持上下限首尾相接（C1High &lt; C1Low 时按 [low,255]∪[0,high] 判定，
/// 依据 RangeInfo.SetColor:428-433 对换向色相的取中值处理）。
/// </summary>
internal static class ColorExtractAlgorithm
{
	public const uint Mono8PixelFormat = 17301505u;

	private const int TargetValue = 255;

	/// <summary>
	/// 解析参数页写入的 <c>InputColorRange</c>（多条以 '#' 分隔，每条 9 个逗号分隔字段）。
	/// 原厂原生库在范围数为 0 时报 "At least one extraction range is required"（MVDColorExtractCpp.dll 字符串），
	/// 因此空值/格式错误直接报错，不静默产出全黑图。
	/// </summary>
	public static List<ColorExtractRange> ParseRanges(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException("颜色抽取未配置颜色范围（InputColorRange 为空）：请在运行参数页添加颜色范围。");
		}

		string[] parts = text.Split('#');
		List<ColorExtractRange> ranges = new List<ColorExtractRange>(parts.Length);
		for (int index = 0; index < parts.Length; index++)
		{
			string[] fields = parts[index].Split(',');
			if (fields.Length != 9)
			{
				throw new InvalidOperationException(
					$"颜色抽取第 {index} 个颜色范围格式无效（应为 9 个字段：C1High,C1Low,C2High,C2Low,C3High,C3Low,颜色空间,颜色反转,使能）：{parts[index]}");
			}

			ColorExtractRange range = new ColorExtractRange
			{
				C1High = ParseField(fields, index, 0, "C1High"),
				C1Low = ParseField(fields, index, 1, "C1Low"),
				C2High = ParseField(fields, index, 2, "C2High"),
				C2Low = ParseField(fields, index, 3, "C2Low"),
				C3High = ParseField(fields, index, 4, "C3High"),
				C3Low = ParseField(fields, index, 5, "C3Low"),
				ColorSpace = ParseField(fields, index, 6, "ColorTypes")
			};

			if (range.ColorSpace < 1 || range.ColorSpace > 3)
			{
				throw new InvalidOperationException($"颜色抽取第 {index} 个颜色范围的颜色空间 {range.ColorSpace} 不受支持（原厂取值 1 RGB / 2 HSV / 3 HSI）。");
			}

			range.Inverted = ParseFlag(fields, index, 7, "IsColorInversion");
			range.Enabled = ParseFlag(fields, index, 8, "IsChecked");
			ranges.Add(range);
		}
		return ranges;
	}

	public static ColorExtractOutcome Run(ImageData source, ColorExtractRoi roi,
		IReadOnlyList<(float[] Xs, float[] Ys)> blindAreas, ColorExtractOptions options)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (roi == null)
		{
			throw new ArgumentNullException(nameof(roi));
		}
		if (blindAreas == null)
		{
			throw new ArgumentNullException(nameof(blindAreas));
		}
		if (options == null || options.Ranges == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (source.PixelFormat != System.Windows.Media.PixelFormats.Rgb24)
		{
			throw new NotSupportedException($"颜色抽取需要 RGB 彩色图像（输入像素格式 {source.PixelFormat}）");
		}

		int width = source.Width;
		int height = source.Height;
		if (source.ImageBuffer.Length < width * height * 3)
		{
			throw new InvalidOperationException($"颜色抽取输入缓冲长度 {source.ImageBuffer.Length} 小于 {width}×{height}×3");
		}

		bool needHsv = false;
		bool needHsi = false;
		foreach (ColorExtractRange range in options.Ranges)
		{
			if (!range.Enabled)
			{
				continue;
			}
			needHsv |= range.ColorSpace == 2;
			needHsi |= range.ColorSpace == 3;
		}

		byte[] output = new byte[width * height];
		long totalArea = 0;
		int minX = 0;
		int maxX = width - 1;
		int minY = 0;
		int maxY = height - 1;
		if (roi.Type != 1)
		{
			GetBounds(roi, width, height, out minX, out maxX, out minY, out maxY);
		}

		byte[] buffer = source.ImageBuffer;
		for (int y = minY; y <= maxY; y++)
		{
			for (int x = minX; x <= maxX; x++)
			{
				if (!Contains(roi, x, y) || InsideAnyPolygon(blindAreas, x + 0.5, y + 0.5))
				{
					continue;
				}

				int pixel = y * width + x;
				byte r = buffer[pixel * 3];
				byte g = buffer[pixel * 3 + 1];
				byte b = buffer[pixel * 3 + 2];

				double[] rgb = { r, g, b };
				double[] hsv = null;
				double[] hsi = null;
				bool selected = false;
				foreach (ColorExtractRange range in options.Ranges)
				{
					if (!range.Enabled)
					{
						continue;
					}

					double[] channels;
					if (range.ColorSpace == 1)
					{
						channels = rgb;
					}
					else if (range.ColorSpace == 2)
					{
						hsv = hsv ?? ToHsv(r, g, b);
						channels = hsv;
					}
					else
					{
						hsi = hsi ?? ToHsi(r, g, b);
						channels = hsi;
					}

					// 色相通道（HSV/HSI 通道一）允许下限高于上限，表示首尾相接的圆形区间。
					bool match = InRange(ToChannelByte(channels[0]), range.C1Low, range.C1High, range.ColorSpace != 1)
						&& InRange(ToChannelByte(channels[1]), range.C2Low, range.C2High, false)
						&& InRange(ToChannelByte(channels[2]), range.C3Low, range.C3High, false);
					if (range.Inverted)
					{
						match = !match;
					}
					if (match)
					{
						selected = true;
						break;
					}
				}

				if (selected)
				{
					output[pixel] = TargetValue;
					totalArea++;
				}
			}
		}

		return new ColorExtractOutcome
		{
			OutputImage = new ImageData
			{
				ImageBuffer = output,
				Size = output.Length,
				Width = width,
				Height = height,
				PixelFormat = System.Windows.Media.PixelFormats.Gray8,
				DetailedPixelFormat = Mono8PixelFormat
			},
			TotalArea = totalArea,
			Passed = Judge(options, totalArea),
			Roi = roi
		};
	}

	private static bool Judge(ColorExtractOptions options, long totalArea)
	{
		if (!options.AreaLimitEnable)
		{
			return true;
		}
		return totalArea >= options.AreaLimitLow && totalArea <= options.AreaLimitHigh;
	}

	private static bool InRange(int value, int low, int high, bool wrapAround)
	{
		if (wrapAround && high < low)
		{
			return value >= low || value <= high;
		}
		return value >= low && value <= high;
	}

	private static int ParseField(string[] fields, int rangeIndex, int fieldIndex, string fieldName)
	{
		if (!int.TryParse(fields[fieldIndex], NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException($"颜色抽取第 {rangeIndex} 个颜色范围的 {fieldName} 无法解析：{fields[fieldIndex]}");
		}
		if (value < 0 || value > 255)
		{
			throw new InvalidOperationException($"颜色抽取第 {rangeIndex} 个颜色范围的 {fieldName} 取值 {value} 超出通道范围 0~255。");
		}
		return value;
	}

	private static bool ParseFlag(string[] fields, int rangeIndex, int fieldIndex, string fieldName)
	{
		string text = fields[fieldIndex];
		if (text == "0")
		{
			return false;
		}
		if (text == "1")
		{
			return true;
		}
		throw new InvalidOperationException($"颜色抽取第 {rangeIndex} 个颜色范围的 {fieldName} 取值无效（应为 0 或 1）：{text}");
	}

	private static double[] ToHsv(byte r, byte g, byte b)
	{
		double max = Math.Max(r, Math.Max(g, b));
		double min = Math.Min(r, Math.Min(g, b));
		double delta = max - min;
		return new[]
		{
			Hue(r, g, b, max, delta) * 255.0 / 360.0,
			max <= 0.0 ? 0.0 : delta / max * 255.0,
			max
		};
	}

	private static double[] ToHsi(byte r, byte g, byte b)
	{
		double max = Math.Max(r, Math.Max(g, b));
		double min = Math.Min(r, Math.Min(g, b));
		double delta = max - min;
		double intensity = (r + g + b) / 3.0;
		return new[]
		{
			Hue(r, g, b, max, delta) * 255.0 / 360.0,
			intensity <= 0.0 ? 0.0 : (1.0 - min / intensity) * 255.0,
			intensity
		};
	}

	private static double Hue(byte r, byte g, byte b, double max, double delta)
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

	private static void GetBounds(ColorExtractRoi roi, int width, int height, out int minX, out int maxX, out int minY, out int maxY)
	{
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

	private static bool Contains(ColorExtractRoi roi, int x, int y)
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

	private static bool InsideAnyPolygon(IReadOnlyList<(float[] Xs, float[] Ys)> areas, double x, double y)
	{
		foreach ((float[] xs, float[] ys) in areas)
		{
			if (InsidePolygon(xs, ys, x, y))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>射线法判定像素中心是否落在屏蔽区多边形内（原厂屏蔽区为填充多边形）。</summary>
	private static bool InsidePolygon(float[] xs, float[] ys, double x, double y)
	{
		bool inside = false;
		int count = xs.Length;
		for (int i = 0, j = count - 1; i < count; j = i++)
		{
			if ((ys[i] > y) != (ys[j] > y)
				&& x < (xs[j] - xs[i]) * (y - ys[i]) / (ys[j] - ys[i]) + xs[i])
			{
				inside = !inside;
			}
		}
		return inside;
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
