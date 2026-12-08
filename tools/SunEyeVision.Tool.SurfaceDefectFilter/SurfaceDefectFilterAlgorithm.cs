using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.SurfaceDefectFilter;

/// <summary>表面缺陷滤波运行参数（键与原厂 Algorithm.xml / AlgorithmTab.xml 一致）。</summary>
internal sealed class SurfaceDefectOptions
{
	/// <summary>1 = 高精度（方向权重加权求和），2 = 快速（各方向响应取最大）。</summary>
	public int FilterMode;

	public int KernelWidth;

	public int KernelHeight;

	/// <summary>卷积核方向数，在 0~180° 均匀分布（帮助页“核的数量”）。</summary>
	public int KernelNumber;

	/// <summary>高斯标准差，参数为百分之一像素（默认 150 → 1.5px）。</summary>
	public int Sigma;

	public int Offset;

	/// <summary>0/30/60/90/120/150 度六个方向的权重，取值 -10~10。</summary>
	public double[] DirectionWeights;
}

/// <summary>
/// 表面缺陷滤波：按多个方向生成高斯型卷积核，滤波后综合各方向响应。
///
/// 已取证（帮助页 GUID-2F7D68CD 与模块包声明）：
/// - 前序为图像源，输出滤波响应图供 Blob 分析；
/// - 卷积核尺寸由“卷积核宽度/高度”决定，需大于最大缺陷尺寸；
/// - 核的数量为方向颗粒度，在 0~180° 均匀分布，一般 6；
/// - 标准差越大响应范围越大、越易受噪声影响；
/// - 偏移在整体滤波响应结果中减掉；
/// - 6 个方向权重（0/30/60/90/120/150°，-10~10）控制该方向对整体响应的作用；
/// - 滤波模式：高精度可按权重精确抑制/增强方向响应，快速模式耗时低但抑制不精确。
///
/// 推算部分（原厂卷积核公式与融合细节在原生 DLL 内，未公开，待真机对照）：
/// - 卷积核取“方向二阶高斯导数”（脊线检测核）：先做各向异性高斯平滑，再取方向 u 的二阶差分；
/// - 标准差按百分之一像素解释（150 → 1.5px）；核宽高决定平滑半径（宽/高各取一半）；
/// - 快速模式取各方向响应绝对值的最大值，高精度模式按 6 个方向权重线性插值后加权求和；
/// - 输出为 |响应| 减偏移后截断到 0~255 的灰度图。
/// </summary>
internal static class SurfaceDefectFilterAlgorithm
{
	private const double DegToRad = Math.PI / 180.0;

	/// <summary>
	/// 屏蔽区多边形内的滤波响应清零（只扫多边形外接框，奇偶射线法判定）。
	/// 原厂帮助对屏蔽区的定义是「图像中需屏蔽的 ROI 区域（不进行检测）」，
	/// 本工具输出的是滤波响应图，清零即下游 Blob 分析不会在其中检出缺陷。
	/// </summary>
	public static void ZeroBlindAreas(byte[] buffer, int width, int height,
		IReadOnlyList<(float[] Xs, float[] Ys)> areas)
	{
		foreach ((float[] xs, float[] ys) in areas)
		{
			double minX = xs[0];
			double maxX = xs[0];
			double minY = ys[0];
			double maxY = ys[0];
			for (int i = 1; i < xs.Length; i++)
			{
				minX = Math.Min(minX, xs[i]);
				maxX = Math.Max(maxX, xs[i]);
				minY = Math.Min(minY, ys[i]);
				maxY = Math.Max(maxY, ys[i]);
			}
			int x0 = Math.Max(0, (int)Math.Floor(minX));
			int x1 = Math.Min(width - 1, (int)Math.Ceiling(maxX));
			int y0 = Math.Max(0, (int)Math.Floor(minY));
			int y1 = Math.Min(height - 1, (int)Math.Ceiling(maxY));
			for (int y = y0; y <= y1; y++)
			{
				int row = y * width;
				for (int x = x0; x <= x1; x++)
				{
					if (IsInPolygon(x, y, xs, ys))
					{
						buffer[row + x] = 0;
					}
				}
			}
		}
	}

	/// <summary>奇偶射线法（与 HALCON select_region_point 的闭合多边形口径一致）。</summary>
	private static bool IsInPolygon(double x, double y, float[] xs, float[] ys)
	{
		bool inside = false;
		for (int i = 0, j = xs.Length - 1; i < xs.Length; j = i++)
		{
			if ((ys[i] > y) != (ys[j] > y) &&
				x < (xs[j] - xs[i]) * (y - ys[i]) / (ys[j] - ys[i]) + xs[i])
			{
				inside = !inside;
			}
		}
		return inside;
	}

	public static byte[] Run(byte[] image, int width, int height, SurfaceDefectOptions options, out double maxResponse)
	{
		if (image == null || image.Length < width * height)
		{
			throw new ArgumentException("表面缺陷滤波需要单通道灰度图");
		}
		int kernelWidth = Math.Clamp(options.KernelWidth, 3, 51);
		int kernelHeight = Math.Clamp(options.KernelHeight, 3, 51);
		int kernelNumber = Math.Clamp(options.KernelNumber, 1, 180);
		double sigma = Math.Clamp(options.Sigma, 10, 500) / 100.0;
		if (options.DirectionWeights == null || options.DirectionWeights.Length != 6)
		{
			throw new ArgumentException("表面缺陷滤波需要 0/30/60/90/120/150 六个方向权重");
		}
		if (options.FilterMode == 1)
		{
			double sumAbs = 0;
			foreach (double weight in options.DirectionWeights)
			{
				sumAbs += Math.Abs(weight);
			}
			if (sumAbs < 1e-9)
			{
				throw new InvalidOperationException("表面缺陷滤波高精度模式下六个方向权重全为 0，无法融合响应");
			}
		}
		else if (options.FilterMode != 2)
		{
			throw new NotSupportedException($"表面缺陷滤波模式 {options.FilterMode} 不受支持（原厂取值 1/2）");
		}

		double[] blurred = GaussianBlur(image, width, height, kernelWidth / 2, kernelHeight / 2, sigma);
		double[] response = new double[width * height];
		double[] single = new double[width * height];
		double[] weights = new double[kernelNumber];
		double weightSum = 0;
		for (int k = 0; k < kernelNumber; k++)
		{
			double angle = kernelNumber == 1 ? 0 : k * 180.0 / kernelNumber;
			weights[k] = InterpolateWeight(options.DirectionWeights, angle);
			weightSum += Math.Abs(weights[k]);
		}

		for (int k = 0; k < kernelNumber; k++)
		{
			double angle = kernelNumber == 1 ? 0 : k * 180.0 / kernelNumber;
			DirectionalSecondDerivative(blurred, width, height, angle, single);
			if (options.FilterMode == 2)
			{
				for (int i = 0; i < single.Length; i++)
				{
					double magnitude = Math.Abs(single[i]);
					if (magnitude > response[i])
					{
						response[i] = magnitude;
					}
				}
			}
			else
			{
				double scale = weightSum < 1e-9 ? 0 : weights[k] / weightSum;
				for (int i = 0; i < single.Length; i++)
				{
					response[i] += single[i] * scale;
				}
			}
		}

		byte[] output = new byte[width * height];
		maxResponse = 0;
		double offset = Math.Max(0, options.Offset);
		for (int i = 0; i < response.Length; i++)
		{
			double magnitude = options.FilterMode == 2 ? response[i] : Math.Abs(response[i]);
			if (magnitude > maxResponse)
			{
				maxResponse = magnitude;
			}
			double value = magnitude - offset;
			output[i] = value <= 0 ? (byte)0 : value >= 255 ? (byte)255 : (byte)Math.Round(value);
		}
		return output;
	}

	/// <summary>各向异性高斯平滑（可分离，半径由核宽高决定，σ 为高斯标准差）。</summary>
	private static double[] GaussianBlur(byte[] image, int width, int height, int radiusX, int radiusY, double sigma)
	{
		double[] kernelX = BuildGaussian(radiusX, sigma);
		double[] kernelY = BuildGaussian(radiusY, sigma);
		double[] horizontal = new double[width * height];
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				double sum = 0;
				for (int k = -radiusX; k <= radiusX; k++)
				{
					int sx = Math.Clamp(x + k, 0, width - 1);
					sum += image[row + sx] * kernelX[k + radiusX];
				}
				horizontal[row + x] = sum;
			}
		}

		double[] result = new double[width * height];
		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				double sum = 0;
				for (int k = -radiusY; k <= radiusY; k++)
				{
					int sy = Math.Clamp(y + k, 0, height - 1);
					sum += horizontal[sy * width + x] * kernelY[k + radiusY];
				}
				result[y * width + x] = sum;
			}
		}
		return result;
	}

	private static double[] BuildGaussian(int radius, double sigma)
	{
		double[] kernel = new double[radius * 2 + 1];
		double sum = 0;
		for (int i = -radius; i <= radius; i++)
		{
			double value = Math.Exp(-(i * i) / (2 * sigma * sigma));
			kernel[i + radius] = value;
			sum += value;
		}
		for (int i = 0; i < kernel.Length; i++)
		{
			kernel[i] /= sum;
		}
		return kernel;
	}

	/// <summary>
	/// 沿“缺陷方向 + 90°”的二阶差分 f(x+u) + f(x-u) - 2f(x)，双线性采样。
	/// 0° 权重对应水平走向缺陷（灰度沿 y 变化），90° 权重对应竖直走向缺陷。
	/// </summary>
	private static void DirectionalSecondDerivative(double[] image, int width, int height, double angleDeg, double[] destination)
	{
		double angle = angleDeg * DegToRad;
		double dx = -Math.Sin(angle);
		double dy = Math.Cos(angle);
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				double center = image[row + x];
				double forward = Sample(image, width, height, x + dx, y + dy);
				double backward = Sample(image, width, height, x - dx, y - dy);
				destination[row + x] = forward + backward - 2 * center;
			}
		}
	}

	private static double Sample(double[] image, int width, int height, double x, double y)
	{
		double clampedX = Math.Clamp(x, 0, width - 1);
		double clampedY = Math.Clamp(y, 0, height - 1);
		int x0 = (int)Math.Floor(clampedX);
		int y0 = (int)Math.Floor(clampedY);
		int x1 = Math.Min(x0 + 1, width - 1);
		int y1 = Math.Min(y0 + 1, height - 1);
		double fx = clampedX - x0;
		double fy = clampedY - y0;
		double top = image[y0 * width + x0] * (1 - fx) + image[y0 * width + x1] * fx;
		double bottom = image[y1 * width + x0] * (1 - fx) + image[y1 * width + x1] * fx;
		return top * (1 - fy) + bottom * fy;
	}

	/// <summary>0/30/60/90/120/150 六个锚点线性插值到任意角度（180° 周期）。</summary>
	private static double InterpolateWeight(double[] anchors, double angleDeg)
	{
		double angle = ((angleDeg % 180.0) + 180.0) % 180.0;
		double step = 30.0;
		int index = (int)Math.Floor(angle / step);
		double fraction = angle / step - index;
		double low = anchors[index % 6];
		double high = anchors[(index + 1) % 6];
		double value = low + (high - low) * fraction;
		return Math.Clamp(value, -10, 10);
	}
}
