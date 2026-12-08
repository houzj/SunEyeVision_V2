using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ShadeCorrect;

/// <summary>输入 ROI（像素中心 / 像素宽高 / 角度，角度按原厂口径顺时针为正）。</summary>
internal readonly struct RoiRect
{
	public RoiRect(double centerX, double centerY, double width, double height, double angleDeg)
		: this(centerX, centerY, width, height, angleDeg, false, 0, 0, 0, 0)
	{
	}

	private RoiRect(double centerX, double centerY, double width, double height, double angleDeg,
		bool isAnnulus, double innerRadius, double outerRadius, double startAngleDeg, double angleExtentDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDeg = angleDeg;
		IsAnnulus = isAnnulus;
		InnerRadius = innerRadius;
		OuterRadius = outerRadius;
		StartAngleDeg = startAngleDeg;
		AngleExtentDeg = angleExtentDeg;
	}

	/// <summary>
	/// 扇环 ROI（圆心/内外半径像素、角度为度）。口径同原厂 IMVSBinaryModu.dll
	/// FUN_18001bed0 @0x18001bed0：圆心与外半径必填，内半径缺省 0、起始角缺省 0（归一到 ±180）、张角缺省 360。
	/// </summary>
	public static RoiRect CreateAnnulus(double centerX, double centerY, double innerRadius, double outerRadius,
		double startAngleDeg, double angleExtentDeg)
	{
		return new RoiRect(centerX, centerY, 0, 0, 0, true, innerRadius, outerRadius, startAngleDeg, angleExtentDeg);
	}

	public double CenterX { get; }
	public double CenterY { get; }
	public double Width { get; }
	public double Height { get; }
	public double AngleDeg { get; }
	public bool IsAnnulus { get; }
	public double InnerRadius { get; }
	public double OuterRadius { get; }
	public double StartAngleDeg { get; }
	public double AngleExtentDeg { get; }
	public bool IsFullImage => !IsAnnulus && (Width <= 0 || Height <= 0);
}

/// <summary>阴影校正参数快照（一次执行内不变）。</summary>
internal sealed class ShadeOptions
{
	public int Ratio;     // 滤波尺寸 1 ~ 50
	public int Gain;      // 增益 0 ~ 100
	public int Offset;    // 亮度校正补偿 0 ~ 255
	public int Noise;     // 噪声 0 ~ 255
	public int Direction; // 1 X 2 Y 3 XY
}

/// <summary>
/// 阴影校正（原厂 ImageProcessing/IMVSShadeCorrectModu）。
///
/// 原厂行为见帮助 Applications/Help/CH/GUID-C00A3C02-8891-45C5-9DC2-E338668F23AD.html：
/// 1) 背景图用均值滤波计算：方向 X 时窗口 (滤波尺寸,1)、Y 时 (1,滤波尺寸)、XY 时 (尺寸,尺寸)；
/// 2) 差值图逐像素公式（帮助图 3 / 图 4 原文）：
///    src(i,j) &gt; back(i,j) 时 Dst = gain * (src - back - noise) + offset，
///    src(i,j) &lt; back(i,j) 时 Dst = gain * (src - back + noise) + offset；
/// 3) 噪声是“干扰像素灰度阈值，低于该值的像素灰度置 0”，所以结果统一截断到 0~255。
/// 参数键与原生 dll 字符串一致：Ratio / Gain / Offset / Noise / Direction。
///
/// 实现说明（本实现的选择，非原厂源码断言）：
/// 1) 帮助里的 gain 是乘性系数，界面参数 0~100 且默认 0 时不能直接当乘数（否则整图为常量），
///    这里取 gain = 1 + 增益/100；
/// 2) 均值滤波按“窗口起点 = 中心 - 尺寸/2、跨度 尺寸 像素、越界取最近像素”实现；
/// 3) 只对检测区域内的像素做校正，区域外保留原图（输出图像与掩膜一致）。
/// </summary>
internal static class ShadeCorrectAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static ImageData Run(ImageData source, ShadeOptions options, Func<int, int, bool> inRegion)
	{
		if (source?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"阴影校正当前只迁移了 Mono8 输入（输入像素格式 {source.DetailedPixelFormat}）");
		}
		if (options.Ratio < 1)
		{
			throw new InvalidOperationException($"阴影校正滤波尺寸非法：{options.Ratio}");
		}

		int width = source.Width;
		int height = source.Height;
		byte[] sourceBuffer = source.ImageBuffer;
		double[] background = Background(sourceBuffer, width, height, options);

		byte[] result = (byte[])sourceBuffer.Clone();
		double gain = 1.0 + options.Gain / 100.0;
		double noise = options.Noise;
		double offset = options.Offset;
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				if (!inRegion(x, y))
				{
					continue;
				}
				double src = sourceBuffer[row + x];
				double back = background[row + x];
				double value = src > back
					? gain * (src - back - noise) + offset
					: gain * (src - back + noise) + offset;
				result[row + x] = ClampToByte(value);
			}
		}

		return new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = result,
			Size = result.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	/// <summary>背景图：按方向做可分离均值滤波（X 横向、Y 纵向、XY 双向）。</summary>
	private static double[] Background(byte[] source, int width, int height, ShadeOptions options)
	{
		int size = options.Ratio;
		bool horizontal = options.Direction == 1 || options.Direction == 3;
		bool vertical = options.Direction == 2 || options.Direction == 3;
		double[] current = new double[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			current[i] = source[i];
		}
		if (horizontal)
		{
			double[] next = new double[source.Length];
			for (int y = 0; y < height; y++)
			{
				MeanRow(current, next, y * width, width, size);
			}
			current = next;
		}
		if (vertical)
		{
			double[] next = new double[source.Length];
			double[] column = new double[height];
			double[] filtered = new double[height];
			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					column[y] = current[y * width + x];
				}
				MeanRow(column, filtered, 0, height, size);
				for (int y = 0; y < height; y++)
				{
					next[y * width + x] = filtered[y];
				}
			}
			current = next;
		}
		return current;
	}

	private static void MeanRow(double[] source, double[] target, int offset, int length, int size)
	{
		double sum = 0;
		int start = -(size / 2);
		for (int i = start; i < start + size; i++)
		{
			sum += source[offset + Math.Clamp(i, 0, length - 1)];
		}
		for (int x = 0; x < length; x++)
		{
			target[offset + x] = sum / size;
			int add = Math.Min(x + size - size / 2, length - 1);
			int remove = Math.Max(x - size / 2, 0);
			sum += source[offset + add] - source[offset + remove];
		}
	}

	private static byte ClampToByte(double value)
	{
		double rounded = Math.Round(value);
		if (rounded < 0)
		{
			return 0;
		}
		if (rounded > 255)
		{
			return 255;
		}
		return (byte)rounded;
	}
}
