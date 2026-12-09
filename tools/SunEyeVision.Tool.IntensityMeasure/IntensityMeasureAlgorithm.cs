using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.IntensityMeasure;

/// <summary>
/// 检测区域（像素坐标）。类型编号沿用 ROI 条目首字节：
/// 1=全图、2=矩形、3=扇环、4=多边形（SevRoiCodec 的 RoiType 口径）。
/// 原厂 IMVSIntensityMeasureModuAlgorithmTab.xml:29 的 ROISelection 为
/// <c>Box SectorRing Polygon Sector</c>，:26 的 FullScreenEnable=True（即允许全屏）。
/// </summary>
public sealed class IntensityRoi
{
	/// <summary>全图（ROI_TYPE_IMAGE）。</summary>
	public const byte TypeFull = 1;

	/// <summary>矩形（ROI_TYPE_BOX）。</summary>
	public const byte TypeBox = 2;

	/// <summary>扇环（ROI_TYPE_ANNULUS；完整圆环时角度跨度 360）。</summary>
	public const byte TypeAnnulus = 3;

	/// <summary>多边形（ROI_TYPE_POLYGON）。</summary>
	public const byte TypePolygon = 4;

	public byte Type = TypeFull;

	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double Angle;

	public double InnerRadius;

	public double OuterRadius;

	public double StartAngle;

	public double AngleExtend;

	public float[] PolygonX = Array.Empty<float>();

	public float[] PolygonY = Array.Empty<float>();

	public static IntensityRoi FullFrame()
	{
		return new IntensityRoi { Type = TypeFull };
	}

	/// <summary>点是否落在区域内（矩形按角度旋转判定，扇环按半径 + 角度区间，多边形用射线法）。</summary>
	public bool Contains(double x, double y)
	{
		switch (Type)
		{
			case TypeFull:
				return true;
			case TypeBox:
				return ContainsBox(x, y);
			case TypeAnnulus:
				return ContainsAnnulus(x, y);
			case TypePolygon:
				return ContainsPolygon(x, y);
			default:
				throw new NotSupportedException($"亮度测量检测区域类型 {Type} 不受支持（全图/矩形/扇环/多边形）");
		}
	}

	private bool ContainsBox(double x, double y)
	{
		double dx = x - CenterX;
		double dy = y - CenterY;
		if (Math.Abs(Angle) > 1e-9)
		{
			double rad = -Angle * Math.PI / 180.0;
			double cos = Math.Cos(rad);
			double sin = Math.Sin(rad);
			double rx = dx * cos - dy * sin;
			double ry = dx * sin + dy * cos;
			dx = rx;
			dy = ry;
		}
		return Math.Abs(dx) <= Width / 2.0 && Math.Abs(dy) <= Height / 2.0;
	}

	private bool ContainsAnnulus(double x, double y)
	{
		double dx = x - CenterX;
		double dy = y - CenterY;
		double radius = Math.Sqrt(dx * dx + dy * dy);
		if (radius < InnerRadius || radius > OuterRadius)
		{
			return false;
		}
		double extend = AngleExtend <= 0 ? 360.0 : AngleExtend;
		if (extend >= 360.0)
		{
			return true;
		}
		double delta = NormalizeDegrees(Math.Atan2(dy, dx) * 180.0 / Math.PI - StartAngle);
		return delta <= extend;
	}

	private bool ContainsPolygon(double x, double y)
	{
		int count = Math.Min(PolygonX.Length, PolygonY.Length);
		if (count < 3)
		{
			return false;
		}
		bool inside = false;
		for (int i = 0, j = count - 1; i < count; j = i++)
		{
			double xi = PolygonX[i];
			double yi = PolygonY[i];
			double xj = PolygonX[j];
			double yj = PolygonY[j];
			if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi)
			{
				inside = !inside;
			}
		}
		return inside;
	}

	private static double NormalizeDegrees(double angle)
	{
		double value = angle % 360.0;
		if (value < 0)
		{
			value += 360.0;
		}
		return value;
	}
}

/// <summary>
/// 判据参数（键名与 IMVSIntensityMeasureModuAlgorithm.xml 一致）：
/// 最大值 / 最小值 / 均值 / 标准差 / 对比度 各一组「使能 + 下限 + 上限」。
/// 取值范围来自 IMVSIntensityMeasureModuAlgorithmTab.xml:65-314（Max/Min 为整数 0..255，
/// Mean/Std/Contrast 为浮点 0..255，步长 0.1）。
/// </summary>
public sealed class IntensityOptions
{
	public bool MaxValueLimitEnable { get; set; }

	public int MaxValueLimitLow { get; set; }

	public int MaxValueLimitHigh { get; set; }

	public bool MinValueLimitEnable { get; set; }

	public int MinValueLimitLow { get; set; }

	public int MinValueLimitHigh { get; set; }

	public bool MeanLimitEnable { get; set; }

	public double MeanLimitLow { get; set; }

	public double MeanLimitHigh { get; set; }

	public bool StdLimitEnable { get; set; }

	public double StdLimitLow { get; set; }

	public double StdLimitHigh { get; set; }

	public bool ContrastLimitEnable { get; set; }

	public double ContrastLimitLow { get; set; }

	public double ContrastLimitHigh { get; set; }
}

/// <summary>一次执行的统计结果与判定状态。</summary>
public sealed class IntensityOutcome
{
	/// <summary>区域内最小灰度（端口 LumMin，int）。</summary>
	public int LumMin;

	/// <summary>区域内最大灰度（端口 LumMax，int）。</summary>
	public int LumMax;

	/// <summary>区域内灰度均值（端口 LumMean，float）。</summary>
	public float LumMean;

	/// <summary>区域内灰度标准差（端口 LumStd，float）。</summary>
	public float LumStd;

	/// <summary>256 级灰度直方图（端口 LumHistogram，int 数组）。</summary>
	public int[] LumHistogram = new int[IntensityMeasureAlgorithm.HistogramSize];

	/// <summary>对比度（端口 HistContrast，float；暗/亮两部分均值之差）。</summary>
	public float HistContrast;

	/// <summary>参与统计的像素数。</summary>
	public int Count;

	/// <summary>模块状态：1 = 五组使能判据全部在范围内，0 = 任一越界。</summary>
	public int Status;

	/// <summary>检测区域掩膜（Mono8，区域内 255、区域外 0，尺寸与输入图像一致）。</summary>
	public byte[] Mask;

	public IntensityRoi Roi;

	public int MaskWidth;

	public int MaskHeight;
}

/// <summary>
/// 亮度测量（原厂 Measurement/IMVSIntensityMeasureModu）。
///
/// 原生证据（REA，IMVSIntensityMeasureModu.dll，SHA-256 774df5964a7dd770…）：
///   · 导出表：Init @0x18001e9a0、ProcessAlg @0x18001eb50、LimitJudge @0x18001efb0、
///     ProcessOutput @0x18001f200（<c>CIMVSIntensityMeasureModu</c>，参数结构 <c>_INT_MEASURE_MODU_OUTPUT</c>）。
///   · 结果字段与语义：包内 IMVSIntensityMeasureModuCs.xml:167-204（LumMin/LumMax/LumMean/LumStd/
///     LumHistogram/HistContrast/ROI/ROIAnnulus）；输出端口见 IMVSIntensityMeasureModu.xml:100-142。
///   · 判据：包内 IMVSIntensityMeasureModuAlgorithm.xml 的 15 个 ParamItem（5 组 × 使能/下限/上限），
///     标签与显隐见 IMVSIntensityMeasureModuAlgorithmTab.xml:45-314（Enable=False 时该组区间隐藏）。
///   · 统计口径沿用同族直方图工具已取证实现（tools/SunEyeVision.Tool.HistTool/HistToolAlgorithm.cs:254-274：
///     IMVSHistToolModu.dll LimitJudge @0x18001ef90、ProcessOutput @0x18001f290，MVD_Algorithm.dll 走 Intel IPP，
///     256 灰度级、对比度＝自动二值化暗/亮两部分均值之差）。本工具未逐位核对与直方图工具的统计差异。
///
/// 未取证项（已在交付报告登记）：中值/峰值不输出故不涉及；标准差取总体口径（分母 N）；
/// 对比度的自动二值化取 Otsu 阈值；区域为空时报错（不返回 0 冒充通过）。
/// </summary>
public static class IntensityMeasureAlgorithm
{
	public const int HistogramSize = 256;

	public const uint Mono8PixelFormat = 17301505u;

	/// <summary>浮点判据容差（同族判据实现口径 1.1920929e-07）。</summary>
	private const double FloatEpsilon = 1.1920929e-07;

	/// <summary>
	/// 统计检测区域内的灰度分布并判定。<paramref name="mask"/> 为可选的 Mono8 掩膜（非 0 参与统计），
	/// 与检测区域取交集（IMVSIntensityMeasureModu.xml:88-95 的 InputMask 端口）。
	/// </summary>
	public static IntensityOutcome Run(ImageData source, IntensityRoi roi, ImageData mask, IntensityOptions options)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (roi == null)
		{
			throw new ArgumentNullException(nameof(roi));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"亮度测量需要 Mono8 灰度图像（输入像素格式 {source.DetailedPixelFormat}）");
		}
		if (source.Width <= 0 || source.Height <= 0 || source.ImageBuffer.Length < source.Width * source.Height)
		{
			throw new InvalidOperationException(
				$"亮度测量输入图像尺寸与缓冲不匹配：{source.Width}x{source.Height}，缓冲 {source.ImageBuffer.Length} 字节");
		}

		int width = source.Width;
		int height = source.Height;
		bool useMask = mask != null && mask.ImageBuffer != null;
		if (useMask)
		{
			if (mask.DetailedPixelFormat != Mono8PixelFormat)
			{
				throw new NotSupportedException($"亮度测量掩膜需要 Mono8 图像（输入像素格式 {mask.DetailedPixelFormat}）");
			}
			if (mask.Width != width || mask.Height != height)
			{
				throw new InvalidOperationException(
					$"亮度测量掩膜尺寸与输入图像不一致：掩膜 {mask.Width}x{mask.Height}，图像 {width}x{height}");
			}
		}

		IntensityOutcome outcome = new IntensityOutcome
		{
			Roi = roi,
			Mask = new byte[width * height],
			MaskWidth = width,
			MaskHeight = height
		};

		long sum = 0;
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				if (!roi.Contains(x + 0.5, y + 0.5))
				{
					continue;
				}
				if (useMask && mask.ImageBuffer[row + x] == 0)
				{
					continue;
				}
				byte value = source.ImageBuffer[row + x];
				outcome.LumHistogram[value]++;
				outcome.Mask[row + x] = 255;
				outcome.Count++;
				sum += value;
			}
		}

		if (outcome.Count == 0)
		{
			throw new InvalidOperationException(
				$"亮度测量检测区域为空：区域类型 {roi.Type}，图像 {width}x{height}；请检查 ROI 与输入掩膜");
		}

		FillStatistics(outcome, sum);
		outcome.Status = Judge(outcome, options);
		return outcome;
	}

	private static void FillStatistics(IntensityOutcome outcome, long sum)
	{
		outcome.LumMin = FirstNonEmpty(outcome.LumHistogram, 0, 1);
		outcome.LumMax = FirstNonEmpty(outcome.LumHistogram, HistogramSize - 1, -1);

		double mean = (double)sum / outcome.Count;
		outcome.LumMean = (float)mean;
		double squares = 0;
		for (int i = 0; i < HistogramSize; i++)
		{
			int count = outcome.LumHistogram[i];
			if (count == 0)
			{
				continue;
			}
			double delta = i - mean;
			squares += count * delta * delta;
		}
		outcome.LumStd = (float)Math.Sqrt(squares / outcome.Count);
		outcome.HistContrast = (float)Contrast(outcome.LumHistogram, outcome.Count);
	}

	private static int FirstNonEmpty(int[] histogram, int start, int step)
	{
		for (int i = start; i >= 0 && i < HistogramSize; i += step)
		{
			if (histogram[i] > 0)
			{
				return i;
			}
		}
		return 0;
	}

	/// <summary>
	/// 对比度：Otsu 阈值把灰度分成暗/亮两部分，取两部分均值之差（同族直方图工具口径，
	/// 帮助页「对比度＝自动二值化分红暗两部分后两均值之差，范围 [0,255]」）。单一灰度时对比度为 0。
	/// </summary>
	private static double Contrast(int[] histogram, int count)
	{
		double total = count;
		double sumAll = 0;
		for (int i = 0; i < HistogramSize; i++)
		{
			sumAll += (double)i * histogram[i];
		}

		double sumDark = 0;
		double countDark = 0;
		double bestVariance = -1;
		int threshold = -1;
		for (int t = 0; t < HistogramSize - 1; t++)
		{
			countDark += histogram[t];
			sumDark += (double)t * histogram[t];
			if (countDark == 0)
			{
				continue;
			}
			double countLight = total - countDark;
			if (countLight == 0)
			{
				break;
			}
			double meanDark = sumDark / countDark;
			double meanLight = (sumAll - sumDark) / countLight;
			double variance = countDark * countLight * (meanLight - meanDark) * (meanLight - meanDark);
			if (variance > bestVariance)
			{
				bestVariance = variance;
				threshold = t;
			}
		}
		if (threshold < 0)
		{
			return 0;
		}

		double darkCount = 0;
		double darkSum = 0;
		double lightCount = 0;
		double lightSum = 0;
		for (int i = 0; i < HistogramSize; i++)
		{
			if (i <= threshold)
			{
				darkCount += histogram[i];
				darkSum += (double)i * histogram[i];
			}
			else
			{
				lightCount += histogram[i];
				lightSum += (double)i * histogram[i];
			}
		}
		if (darkCount == 0 || lightCount == 0)
		{
			return 0;
		}
		return lightSum / lightCount - darkSum / darkCount;
	}

	/// <summary>
	/// 五组判据（原厂 LimitJudge @0x18001efb0 的判定入口）：任一使能项越界返回 0，全部通过返回 1。
	/// 最大/最小值按整数比较，均值/标准差/对比度按浮点并带 ±1.1920929e-07 容差。
	/// </summary>
	public static int Judge(IntensityOutcome outcome, IntensityOptions options)
	{
		if (options.MaxValueLimitEnable
			&& (outcome.LumMax < options.MaxValueLimitLow || outcome.LumMax > options.MaxValueLimitHigh))
		{
			return 0;
		}
		if (options.MinValueLimitEnable
			&& (outcome.LumMin < options.MinValueLimitLow || outcome.LumMin > options.MinValueLimitHigh))
		{
			return 0;
		}
		if (options.MeanLimitEnable && OutsideFloat(outcome.LumMean, options.MeanLimitLow, options.MeanLimitHigh))
		{
			return 0;
		}
		if (options.StdLimitEnable && OutsideFloat(outcome.LumStd, options.StdLimitLow, options.StdLimitHigh))
		{
			return 0;
		}
		if (options.ContrastLimitEnable
			&& OutsideFloat(outcome.HistContrast, options.ContrastLimitLow, options.ContrastLimitHigh))
		{
			return 0;
		}
		return 1;
	}

	private static bool OutsideFloat(double value, double low, double high)
	{
		return value < low - FloatEpsilon || value > high + FloatEpsilon;
	}
}
