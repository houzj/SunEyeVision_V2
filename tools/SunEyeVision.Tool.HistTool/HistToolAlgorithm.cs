using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.HistTool;

/// <summary>
/// 检测区域（像素坐标）。类型编号沿用 ROI 条目首字节：
/// 1=全图、2=矩形、3=扇环、4=多边形（SevRoiCodec 的 RoiType 口径）。
/// </summary>
public sealed class HistToolRoi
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

	public static HistToolRoi FullFrame()
	{
		return new HistToolRoi { Type = TypeFull };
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
				throw new NotSupportedException($"直方图检测区域类型 {Type} 不受支持（全图/矩形/扇环/多边形）");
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

	/// <summary>区域包围盒（多边形回填输出 ROI 端口时使用）。</summary>
	public (double CenterX, double CenterY, double Width, double Height) GetBounds()
	{
		if (Type != TypePolygon)
		{
			return (CenterX, CenterY, Width, Height);
		}
		int count = Math.Min(PolygonX.Length, PolygonY.Length);
		if (count == 0)
		{
			return (0, 0, 0, 0);
		}
		double minX = PolygonX[0];
		double maxX = PolygonX[0];
		double minY = PolygonY[0];
		double maxY = PolygonY[0];
		for (int i = 1; i < count; i++)
		{
			minX = Math.Min(minX, PolygonX[i]);
			maxX = Math.Max(maxX, PolygonX[i]);
			minY = Math.Min(minY, PolygonY[i]);
			maxY = Math.Max(maxY, PolygonY[i]);
		}
		return ((minX + maxX) / 2.0, (minY + maxY) / 2.0, maxX - minX, maxY - minY);
	}

	/// <summary>角度归一化到 [0,360)。</summary>
	public static double NormalizeDegrees(double angle)
	{
		double result = angle % 360.0;
		if (result < 0)
		{
			result += 360.0;
		}
		return result;
	}
}

/// <summary>8 组判据（默认值见 IMVSHistToolModuAlgorithm.xml；参数取值范围见 IMVSHistToolModuCs.xml）。</summary>
public sealed class HistToolOptions
{
	public bool CountLimitEnable;

	public int CountLimitLow;

	public int CountLimitHigh;

	public bool MaxValueLimitEnable;

	public int MaxValueLimitLow;

	public int MaxValueLimitHigh;

	public bool MinValueLimitEnable;

	public int MinValueLimitLow;

	public int MinValueLimitHigh;

	public bool MedianValueLimitEnable;

	public int MedianValueLimitLow;

	public int MedianValueLimitHigh;

	public bool ModeValueLimitEnable;

	public int ModeValueLimitLow;

	public int ModeValueLimitHigh;

	public bool MeanLimitEnable;

	public float MeanLimitLow;

	public float MeanLimitHigh;

	public bool StdLimitEnable;

	public float StdLimitLow;

	public float StdLimitHigh;

	public bool ContrastLimitEnable;

	public float ContrastLimitLow;

	public float ContrastLimitHigh;
}

/// <summary>直方图统计结果（对应原厂 IMVSHistToolModuCs 的 HistToolResult 与端口声明）。</summary>
public sealed class HistToolOutcome
{
	public int Count;

	public int LumMin;

	public int LumMax;

	public int LumMedian;

	public int LumMode;

	public float LumMean;

	public float LumStd;

	public float HistContrast;

	public int[] LumHistogram = new int[HistToolAlgorithm.HistogramSize];

	public int[] CumHistogram = new int[HistToolAlgorithm.HistogramSize];

	/// <summary>模块状态：1 = 8 组使能判据全部在范围内，0 = 任一越界。</summary>
	public int Status;

	/// <summary>检测区域掩膜（Mono8，区域内 255、区域外 0，尺寸与输入图像一致）。</summary>
	public byte[] Mask;

	public HistToolRoi Roi;

	public int MaskWidth;

	public int MaskHeight;
}

/// <summary>
/// 直方图算法（Mono8 图像的 256 级灰度统计 + 8 组判据）。
///
/// 口径证据：
/// - 判据顺序与逐项停止条件：IMVSHistToolModu.dll 0x18001ef90（LimitJudge）——
///   Count→Max→Min→Median→Mode→Mean→Std→Contrast，每项「使能 && (值 &lt; Low || High &lt; 值)」即 NG；
///   整数严格比较，浮点带 ±1.1920929e-07 容差。
/// - 输出字段与写入顺序：IMVSHistToolModu.dll 0x18001f290（ProcessOutput）——
///   Count / LumMin / LumMax / LumMedian / LumMode / LumMean / LumStd / HistContrast /
///   LumHistogram[256] / CumHistogram[256]；掩膜由 FUN_18001cb80（VmModule_OutputImageByName_Mvd）
///   以 OutMask/OutMaskWidth/OutMaskHeight/OutMaskPixelFormat 回填。
/// - 内核实现库：MVD_Algorithm.dll（52MB，handle 类型 0x19a）导入 Intel IPP
///   （ippiMean_8u_C1R / ippiCompare_8u_C1R / ippiAddC_8u_C1RSfs / ippiSubC_8u_C1RSfs）与 CRT 数学库，
///   未导入 HALCON。
/// - 语义定义：帮助页 GUID-BE952939-4965-43CA-AB2D-FF0B610A9904 —— 256 灰度级；
///   对比度 = 自动二值化分红暗两部分后两均值之差，范围 [0,255]。
///
/// 未取证项（按标准定义实现，待原生核对，不在代码里冒充原厂逐位一致）：
/// 中值取累计首次达到 N/2 的灰度级；峰值取计数最大且序号最小的灰度级；
/// 标准差按总体口径（分母 N）；对比度的自动二值化采用 Otsu 阈值。
/// </summary>
public static class HistToolAlgorithm
{
	public const int HistogramSize = 256;

	public const uint Mono8PixelFormat = 17301505u;

	/// <summary>浮点判据容差（原厂 LimitJudge 的 1.1920929e-07）。</summary>
	private const double FloatEpsilon = 1.1920929e-07;

	/// <summary>
	/// 统计直方图并给出判据结果。<paramref name="mask"/> 为可选的 Mono8 掩膜（非 0 参与统计），
	/// 与检测区域取交集。
	/// </summary>
	public static HistToolOutcome Run(ImageData source, HistToolRoi roi, ImageData mask, HistToolOptions options)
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
			throw new NotSupportedException($"直方图需要 Mono8 灰度图像（输入像素格式 {source.DetailedPixelFormat}）");
		}
		if (source.Width <= 0 || source.Height <= 0 || source.ImageBuffer.Length < source.Width * source.Height)
		{
			throw new InvalidOperationException(
				$"直方图输入图像尺寸与缓冲不匹配：{source.Width}x{source.Height}，缓冲 {source.ImageBuffer.Length} 字节");
		}

		int width = source.Width;
		int height = source.Height;
		bool useMask = mask != null && mask.ImageBuffer != null;
		if (useMask)
		{
			if (mask.DetailedPixelFormat != Mono8PixelFormat)
			{
				throw new NotSupportedException($"直方图掩膜需要 Mono8 图像（输入像素格式 {mask.DetailedPixelFormat}）");
			}
			if (mask.Width != width || mask.Height != height)
			{
				throw new InvalidOperationException(
					$"直方图掩膜尺寸与输入图像不一致：掩膜 {mask.Width}x{mask.Height}，图像 {width}x{height}");
			}
		}

		HistToolOutcome outcome = new HistToolOutcome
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

		FillCumulative(outcome);
		FillStatistics(outcome, sum, options);
		outcome.Status = Judge(outcome, options);
		return outcome;
	}

	private static void FillCumulative(HistToolOutcome outcome)
	{
		int running = 0;
		for (int i = 0; i < HistogramSize; i++)
		{
			running += outcome.LumHistogram[i];
			outcome.CumHistogram[i] = running;
		}
	}

	private static void FillStatistics(HistToolOutcome outcome, long sum, HistToolOptions options)
	{
		if (outcome.Count == 0)
		{
			outcome.LumMin = 0;
			outcome.LumMax = 0;
			outcome.LumMedian = 0;
			outcome.LumMode = 0;
			outcome.LumMean = 0f;
			outcome.LumStd = 0f;
			outcome.HistContrast = 0f;
			return;
		}

		outcome.LumMin = FirstNonEmpty(outcome.LumHistogram, 0, 1);
		outcome.LumMax = FirstNonEmpty(outcome.LumHistogram, HistogramSize - 1, -1);
		outcome.LumMedian = Median(outcome.CumHistogram, outcome.Count);
		outcome.LumMode = Mode(outcome.LumHistogram);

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

	/// <summary>中值：累计计数首次达到 N/2 的灰度级（N 为区域内像素数）。</summary>
	private static int Median(int[] cumulative, int count)
	{
		int half = count / 2;
		for (int i = 0; i < HistogramSize; i++)
		{
			if (cumulative[i] >= half)
			{
				return i;
			}
		}
		return HistogramSize - 1;
	}

	/// <summary>峰值：计数最大且序号最小的灰度级。</summary>
	private static int Mode(int[] histogram)
	{
		int best = 0;
		for (int i = 1; i < HistogramSize; i++)
		{
			if (histogram[i] > histogram[best])
			{
				best = i;
			}
		}
		return best;
	}

	/// <summary>
	/// 对比度：Otsu 阈值把灰度分成暗/亮两部分，取两部分均值之差（帮助页语义，范围 [0,255]）。
	/// 单一灰度或无法分割时对比度为 0。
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
	/// 8 组判据（原厂 0x18001ef90 的顺序）：任一使能项越界返回 0，全部通过返回 1。
	/// 数量/最大值/最小值/中值/峰值用整数严格比较；均值/标准差/对比度用浮点并带 ±1.1920929e-07 容差。
	/// </summary>
	public static int Judge(HistToolOutcome outcome, HistToolOptions options)
	{
		if (options.CountLimitEnable && (outcome.Count < options.CountLimitLow || outcome.Count > options.CountLimitHigh))
		{
			return 0;
		}
		if (options.MaxValueLimitEnable && (outcome.LumMax < options.MaxValueLimitLow || outcome.LumMax > options.MaxValueLimitHigh))
		{
			return 0;
		}
		if (options.MinValueLimitEnable && (outcome.LumMin < options.MinValueLimitLow || outcome.LumMin > options.MinValueLimitHigh))
		{
			return 0;
		}
		if (options.MedianValueLimitEnable && (outcome.LumMedian < options.MedianValueLimitLow || outcome.LumMedian > options.MedianValueLimitHigh))
		{
			return 0;
		}
		if (options.ModeValueLimitEnable && (outcome.LumMode < options.ModeValueLimitLow || outcome.LumMode > options.ModeValueLimitHigh))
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
		if (options.ContrastLimitEnable && OutsideFloat(outcome.HistContrast, options.ContrastLimitLow, options.ContrastLimitHigh))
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
