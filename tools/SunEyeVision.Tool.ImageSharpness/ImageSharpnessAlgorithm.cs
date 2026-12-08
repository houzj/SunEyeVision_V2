using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageSharpness;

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

/// <summary>清晰度评估参数快照（一次执行内不变）。</summary>
internal sealed class SharpnessOptions
{
	public int SharpnessMode; // 1 自相关 2 梯度平方
	public int NoiseLevel;    // 0 ~ 32，图像灰度噪声标准差
}

/// <summary>
/// 清晰度评估（原厂 ImageProcessing/IMVSImageSharpnessModu）。
///
/// 参数与取值范围取自原厂声明与引擎内嵌定义：
/// Applications/Module(sp)/x64/ImageProcessing/IMVSImageSharpnessModu/IMVSImageSharpnessModuAlgorithmTab.xml
/// （SharpnessMode 枚举 AutoCoreeMode=1 自相关 / SquaredGrad=2 梯度平方，默认 1；
/// NoiseLevel 整数 0~32，默认 0），以及 MVD_Algorithm.dll 内嵌 XML 的同名定义
/// （SharpnessMode AlgorithmIndex=0x70801、NoiseLevel=0x70802）。
/// 帮助 Applications/Help/CH/GUID-E4011A8D-934D-4542-B255-DDA0130FBF68.html 只给出用途与参数含义：
/// 自相关适合纹理较少、噪声不高的场景；梯度平方适合梯度信息丰富的场景；噪声等级表示图像灰度噪声标准差。
///
/// 数值公式未取得原厂源码级证据（算法在 MVD_Algorithm.dll 内部），以下为按参数语义的实现定义，
/// 不声称与原厂数值一致：
/// 1) 梯度平方：S = 平均( max(0, |∇I| - σ)² )，∇I 用中心差分；噪声等级 σ 作为幅值门限抑制噪声抬分；
/// 2) 自相关：S = ( Σ(I - I右邻)² - N·σ² ) / Σ I²，即 1 减相邻像素归一化自相关，噪声越大分数越低。
/// 两种模式都是数值越大越清晰，与帮助“数值越大代表越清晰”一致。
/// </summary>
internal static class ImageSharpnessAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static double Run(ImageData source, SharpnessOptions options, Func<int, int, bool> inRegion)
	{
		if (source?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"清晰度评估当前只迁移了 Mono8 输入（输入像素格式 {source.DetailedPixelFormat}）");
		}
		byte[] buffer = source.ImageBuffer;
		int width = source.Width;
		int height = source.Height;
		double noise = options.NoiseLevel;

		switch (options.SharpnessMode)
		{
			case 1:
				return Autocorrelation(buffer, width, height, inRegion, noise);
			case 2:
				return SquaredGradient(buffer, width, height, inRegion, noise);
			default:
				throw new NotSupportedException($"清晰度评估模式 {options.SharpnessMode} 不在自相关/梯度平方之内");
		}
	}

	private static double SquaredGradient(byte[] buffer, int width, int height, Func<int, int, bool> inRegion, double noise)
	{
		double sum = 0;
		long count = 0;
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				if (!inRegion(x, y))
				{
					continue;
				}
				double gx = (buffer[row + Math.Min(x + 1, width - 1)] - buffer[row + Math.Max(x - 1, 0)]) / 2.0;
				double gy = (buffer[Math.Min(y + 1, height - 1) * width + x] - buffer[Math.Max(y - 1, 0) * width + x]) / 2.0;
				double magnitude = Math.Sqrt(gx * gx + gy * gy) - noise;
				if (magnitude > 0)
				{
					sum += magnitude * magnitude;
				}
				count++;
			}
		}
		EnsureNotEmpty(count);
		return sum / count;
	}

	private static double Autocorrelation(byte[] buffer, int width, int height, Func<int, int, bool> inRegion, double noise)
	{
		double energy = 0;
		double difference = 0;
		long count = 0;
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				if (!inRegion(x, y))
				{
					continue;
				}
				double value = buffer[row + x];
				double right = buffer[row + Math.Min(x + 1, width - 1)];
				energy += value * value;
				double delta = value - right;
				difference += delta * delta;
				count++;
			}
		}
		EnsureNotEmpty(count);
		double score = (difference - count * noise * noise) / energy;
		return score > 0 ? score : 0;
	}

	private static void EnsureNotEmpty(long count)
	{
		if (count == 0)
		{
			throw new InvalidOperationException("清晰度评估检测区域内没有像素（ROI 超出图像范围）");
		}
	}
}
