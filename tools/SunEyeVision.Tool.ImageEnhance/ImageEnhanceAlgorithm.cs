using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageEnhance;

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

/// <summary>图像增强参数快照（一次执行内不变）。</summary>
internal sealed class EnhanceOptions
{
	public int EnhanceType;          // 1 锐化 2 对比度 3 Gamma 4 亮度校正
	public int SharpenStrength;      // 100 = 系数 1
	public int SharpenKernelSize;    // 锐化邻域大小
	public int ContrastFactor;       // 100 = 不调节
	public double Gamma;             // 0~10
	public int BrightGain;           // 0~100，0 = 不变
	public int BrightOffset;         // -255~255
}

/// <summary>
/// 图像增强（原厂 ImageProcessing/IMVSImageEnhanceModu）。
///
/// 原厂行为见帮助 Applications/Help/CH/GUID-A7167DA4-4180-4C28-99A6-C49B348FE5C5.html：
/// - 锐化：每点与邻域均值之差按锐化强度放大后加回原图（强度 100 = 系数 1，0 = 不锐化）。
/// - 对比度：以均值为中心放大波动幅度（系数 100 = 不调节，大于 100 增强、小于 100 减弱）。
/// - Gamma：归一化到 1 后按伽马曲线映射再反归一化（0~1 提亮暗部，1~4 压暗暗部）。
/// - 亮度校正：dst = src * gain + offset（帮助图 2 公式），参数增益 0 表示不变，故 gain = 1 + 增益/100。
/// 参数键与原生 dll 字符串一致：EnhanceType / SharpenStrength / SharpenKernelSize /
/// ContrastFactor / GammaVal / BrightGain / BrightOffset。
/// </summary>
internal static class ImageEnhanceAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static ImageData Run(ImageData source, EnhanceOptions options)
	{
		if (source?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"图像增强当前只迁移了 Mono8 输入（输入像素格式 {source.DetailedPixelFormat}）");
		}

		int width = source.Width;
		int height = source.Height;
		byte[] src = source.ImageBuffer;
		byte[] buffer = new byte[src.Length];
		switch (options.EnhanceType)
		{
			case 1:
			{
				double strength = options.SharpenStrength / 100.0;
				double[] mean = BoxMean(src, width, height, options.SharpenKernelSize);
				for (int i = 0; i < buffer.Length; i++)
				{
					buffer[i] = Clamp(src[i] + (src[i] - mean[i]) * strength);
				}
				break;
			}
			case 2:
			{
				double factor = options.ContrastFactor / 100.0;
				for (int i = 0; i < buffer.Length; i++)
				{
					buffer[i] = Clamp((src[i] - 128) * factor + 128);
				}
				break;
			}
			case 3:
			{
				double gamma = options.Gamma;
				for (int i = 0; i < buffer.Length; i++)
				{
					buffer[i] = Clamp(255.0 * Math.Pow(src[i] / 255.0, gamma));
				}
				break;
			}
			case 4:
			{
				double gain = 1.0 + options.BrightGain / 100.0;
				double offset = options.BrightOffset;
				for (int i = 0; i < buffer.Length; i++)
				{
					buffer[i] = Clamp(src[i] * gain + offset);
				}
				break;
			}
			default:
				throw new NotSupportedException($"图像增强类型 {options.EnhanceType} 不受支持（原厂取值 1..4）");
		}

		return new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	/// <summary>可分离盒式均值（边界复制），用于锐化的邻域均值。</summary>
	private static double[] BoxMean(byte[] src, int width, int height, int kernelSize)
	{
		int size = Math.Max(1, kernelSize);
		int radius = (size - 1) / 2;
		double[] horizontal = new double[src.Length];
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			long sum = 0;
			for (int x = -radius; x <= radius; x++)
			{
				sum += src[row + Math.Clamp(x, 0, width - 1)];
			}
			for (int x = 0; x < width; x++)
			{
				horizontal[row + x] = sum / (double)size;
				int add = Math.Clamp(x + radius + 1, 0, width - 1);
				int remove = Math.Clamp(x - radius, 0, width - 1);
				sum += src[row + add] - src[row + remove];
			}
		}
		double[] result = new double[src.Length];
		for (int x = 0; x < width; x++)
		{
			double sum = 0;
			for (int y = -radius; y <= radius; y++)
			{
				sum += horizontal[Math.Clamp(y, 0, height - 1) * width + x];
			}
			for (int y = 0; y < height; y++)
			{
				result[y * width + x] = sum / size;
				int add = Math.Clamp(y + radius + 1, 0, height - 1);
				int remove = Math.Clamp(y - radius, 0, height - 1);
				sum += horizontal[add * width + x] - horizontal[remove * width + x];
			}
		}
		return result;
	}

	private static byte Clamp(double value)
	{
		return (byte)Math.Clamp((int)Math.Round(value), 0, 255);
	}
}
