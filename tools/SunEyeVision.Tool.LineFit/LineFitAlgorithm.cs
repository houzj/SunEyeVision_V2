using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.LineFit;

/// <summary>
/// 直线拟合参数（原厂 IMVSLineFitModuAlgorithm.xml 的键与默认值）。
/// InitType：1=全局法、2=局部最优；WeightFunc：1=最小二乘、2=Huber、3=Tukey。
/// </summary>
internal sealed class LineFitOptions
{
	public int InitType = 2;

	public int WeightFunc = 2;

	public int MaxIters = 20;

	public int RejectNum = 0;

	public double RejectDist = 5.0;
}

/// <summary>直线拟合结果（端口口径：起点/终点为像素坐标，角度按图像坐标系顺时针为正）。</summary>
internal sealed class LineFitResult
{
	public bool IsValid;

	public int InputCount;

	public double StartX;

	public double StartY;

	public double EndX;

	public double EndY;

	public double AngleDeg;

	public double Score;

	public int UsedCount;

	public double[] Dist;

	public int[] Used;
}

/// <summary>
/// 直线拟合算法（原厂图形生成/直线拟合）。
///
/// 证据：帮助 GUID-A1C670FC-95ED-4BA7-A305-A5A85CABA804（参数语义与结果定义）、
/// IMVSLineFitModuAlgorithm.xml（默认值与取值范围）、IMVSLineFitModuAlgorithmTab.xml（枚举取值）。
/// 原厂拟合核心在原生引擎内部，公式未公开；本实现按上述参数语义落地：
/// 初始拟合（全局最小二乘 / 局部窗口最优）→ 按权重函数迭代加权 → 按剔除距离剔除离群点
/// （剔除点数作为每轮剔除数量上限，0 表示不设上限）→ 角度稳定或达到最大迭代次数结束。
/// 角度按图像坐标系（y 向下）顺时针为正，归一到 (-90, 90]，与 AngleLimitLow=-90/AngleLimitHigh=90 一致。
/// </summary>
internal static class LineFitAlgorithm
{
	public const int MinPointCount = 2;

	public static LineFitResult Run(double[] xs, double[] ys, LineFitOptions options)
	{
		if (xs == null)
		{
			throw new ArgumentNullException(nameof(xs));
		}
		if (ys == null)
		{
			throw new ArgumentNullException(nameof(ys));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}

		int count = Math.Min(xs.Length, ys.Length);
		LineFitResult result = new LineFitResult
		{
			InputCount = count,
			Dist = new double[count],
			Used = new int[count]
		};

		List<int> active = new List<int>(count);
		for (int i = 0; i < count; i++)
		{
			if (double.IsFinite(xs[i]) && double.IsFinite(ys[i]))
			{
				active.Add(i);
			}
		}
		if (active.Count < MinPointCount)
		{
			return result;
		}

		double[] weight = new double[count];
		for (int i = 0; i < active.Count; i++)
		{
			weight[active[i]] = 1.0;
		}

		double angle = InitialAngle(xs, ys, active, options.InitType);
		double previousAngle = angle;
		int maxIter = Math.Max(1, options.MaxIters);
		for (int iter = 0; iter < maxIter && active.Count >= MinPointCount; iter++)
		{
			ComputeWeightedMoments(xs, ys, active, weight, out double meanX, out double meanY, out double sxx, out double syy, out double sxy);
			angle = MomentAngle(sxx, syy, sxy);

			double[] residual = new double[active.Count];
			for (int i = 0; i < active.Count; i++)
			{
				int index = active[i];
				residual[i] = Math.Abs(SignedDistance(xs[index] - meanX, ys[index] - meanY, angle));
			}

			int removed = RejectOutliers(active, residual, options);
			UpdateWeights(weight, active, residual, options.WeightFunc);

			if (removed == 0 && Math.Abs(angle - previousAngle) < 1e-9)
			{
				break;
			}
			previousAngle = angle;
		}

		ComputeWeightedMoments(xs, ys, active, weight, out double finalMeanX, out double finalMeanY, out double finalSxx, out double finalSyy, out double finalSxy);
		angle = MomentAngle(finalSxx, finalSyy, finalSxy);

		double sumSquared = 0.0;
		double minT = double.MaxValue;
		double maxT = double.MinValue;
		double cos = Math.Cos(angle);
		double sin = Math.Sin(angle);
		for (int i = 0; i < active.Count; i++)
		{
			int index = active[i];
			double dx = xs[index] - finalMeanX;
			double dy = ys[index] - finalMeanY;
			double distance = SignedDistance(dx, dy, angle);
			sumSquared += distance * distance;
			double t = dx * cos + dy * sin;
			minT = Math.Min(minT, t);
			maxT = Math.Max(maxT, t);
			result.Used[index] = 1;
		}
		result.UsedCount = active.Count;
		result.Score = Math.Sqrt(sumSquared / active.Count);
		result.IsValid = true;

		result.StartX = finalMeanX + minT * cos;
		result.StartY = finalMeanY + minT * sin;
		result.EndX = finalMeanX + maxT * cos;
		result.EndY = finalMeanY + maxT * sin;
		result.AngleDeg = NormalizeLineAngle(angle);

		for (int i = 0; i < count; i++)
		{
			if (!double.IsFinite(xs[i]) || !double.IsFinite(ys[i]))
			{
				continue;
			}
			if (result.IsValid)
			{
				result.Dist[i] = Math.Abs(SignedDistance(xs[i] - finalMeanX, ys[i] - finalMeanY, angle));
			}
		}
		return result;
	}

	/// <summary>
	/// 初始方向：全局法用全部有效点的总体最小二乘；
	/// 局部最优按输入顺序切窗，逐窗拟合后取中位残差最小的方向。
	/// </summary>
	private static double InitialAngle(double[] xs, double[] ys, List<int> active, int initType)
	{
		double[] weight = new double[xs.Length];
		for (int i = 0; i < active.Count; i++)
		{
			weight[active[i]] = 1.0;
		}
		ComputeWeightedMoments(xs, ys, active, weight, out _, out _, out double sxx, out double syy, out double sxy);
		double globalAngle = MomentAngle(sxx, syy, sxy);
		if (initType != 2 || active.Count < 4)
		{
			return globalAngle;
		}

		int window = Math.Max(MinPointCount, active.Count / 4);
		int step = Math.Max(1, window / 2);
		double bestAngle = globalAngle;
		double bestMedian = double.MaxValue;
		for (int start = 0; start + window <= active.Count; start += step)
		{
			List<int> slice = active.GetRange(start, window);
			ComputeWeightedMoments(xs, ys, slice, weight, out double meanX, out double meanY, out double sx, out double sy, out double sxyLocal);
			double candidate = MomentAngle(sx, sy, sxyLocal);
			if (Math.Abs(NormalizeLineAngle(candidate - globalAngle)) > 45.0 * Math.PI / 180.0)
			{
				continue;
			}
			double[] residual = new double[active.Count];
			for (int i = 0; i < active.Count; i++)
			{
				int index = active[i];
				residual[i] = Math.Abs(SignedDistance(xs[index] - meanX, ys[index] - meanY, candidate));
			}
			double median = Median(residual);
			if (median < bestMedian)
			{
				bestMedian = median;
				bestAngle = candidate;
			}
		}
		return bestAngle;
	}

	private static void ComputeWeightedMoments(double[] xs, double[] ys, List<int> active, double[] weight,
		out double meanX, out double meanY, out double sxx, out double syy, out double sxy)
	{
		double sumW = 0.0;
		double sumX = 0.0;
		double sumY = 0.0;
		for (int i = 0; i < active.Count; i++)
		{
			int index = active[i];
			double w = weight[index] > 0.0 ? weight[index] : 0.0;
			sumW += w;
			sumX += w * xs[index];
			sumY += w * ys[index];
		}
		if (sumW <= 0.0)
		{
			sumW = active.Count;
			sumX = 0.0;
			sumY = 0.0;
			for (int i = 0; i < active.Count; i++)
			{
				sumX += xs[active[i]];
				sumY += ys[active[i]];
			}
		}
		meanX = sumX / sumW;
		meanY = sumY / sumW;
		sxx = 0.0;
		syy = 0.0;
		sxy = 0.0;
		for (int i = 0; i < active.Count; i++)
		{
			int index = active[i];
			double w = weight[index] > 0.0 ? weight[index] : 0.0;
			double dx = xs[index] - meanX;
			double dy = ys[index] - meanY;
			sxx += w * dx * dx;
			syy += w * dy * dy;
			sxy += w * dx * dy;
		}
	}

	private static double MomentAngle(double sxx, double syy, double sxy)
	{
		return 0.5 * Math.Atan2(2.0 * sxy, sxx - syy);
	}

	/// <summary>按剔除距离剔除离群点，最多剔到只剩最少点数；剔除点数 &gt;0 时作为每轮剔除数量上限。</summary>
	private static int RejectOutliers(List<int> active, double[] residual, LineFitOptions options)
	{
		int allowed = active.Count - MinPointCount;
		if (allowed <= 0 || options.RejectDist <= 0.0)
		{
			return 0;
		}
		int cap = options.RejectNum > 0 ? options.RejectNum : int.MaxValue;
		int limit = Math.Min(allowed, cap);
		if (limit <= 0)
		{
			return 0;
		}

		List<int> candidates = new List<int>();
		for (int i = 0; i < active.Count; i++)
		{
			if (residual[i] > options.RejectDist)
			{
				candidates.Add(i);
			}
		}
		if (candidates.Count == 0)
		{
			return 0;
		}
		candidates.Sort((a, b) => residual[b].CompareTo(residual[a]));
		int removeCount = Math.Min(candidates.Count, limit);
		List<int> remaining = new List<int>(active.Count - removeCount);
		int cursor = 0;
		for (int i = 0; i < active.Count; i++)
		{
			if (cursor < removeCount && i == candidates[cursor])
			{
				cursor++;
				continue;
			}
			remaining.Add(active[i]);
		}
		active.Clear();
		active.AddRange(remaining);
		return removeCount;
	}

	/// <summary>按权重函数更新权重：尺度用残差的中位绝对偏差（MAD）估计。</summary>
	private static void UpdateWeights(double[] weight, List<int> active, double[] residual, int weightFunc)
	{
		for (int i = 0; i < active.Count; i++)
		{
			weight[active[i]] = 1.0;
		}
		if (weightFunc == 1 || active.Count < 3)
		{
			return;
		}

		double median = Median(residual);
		double[] deviations = new double[active.Count];
		for (int i = 0; i < active.Count; i++)
		{
			deviations[i] = Math.Abs(residual[i] - median);
		}
		double sigma = 1.4826 * Median(deviations);
		if (sigma < 1e-6)
		{
			return;
		}

		if (weightFunc == 2)
		{
			double k = 1.345 * sigma;
			for (int i = 0; i < active.Count; i++)
			{
				double r = Math.Abs(residual[i] - median);
				weight[active[i]] = r <= k ? 1.0 : k / r;
			}
			return;
		}
		if (weightFunc == 3)
		{
			double c = 4.685 * sigma;
			for (int i = 0; i < active.Count; i++)
			{
				double r = Math.Abs(residual[i] - median);
				weight[active[i]] = r <= c ? Math.Pow(1.0 - (r / c) * (r / c), 2.0) : 0.0;
			}
		}
	}

	private static double SignedDistance(double dx, double dy, double angle)
	{
		return -dx * Math.Sin(angle) + dy * Math.Cos(angle);
	}

	private static double NormalizeLineAngle(double angle)
	{
		double degrees = angle * 180.0 / Math.PI;
		degrees %= 180.0;
		if (degrees <= -90.0)
		{
			degrees += 180.0;
		}
		else if (degrees > 90.0)
		{
			degrees -= 180.0;
		}
		return degrees;
	}

	private static double Median(double[] values)
	{
		double[] copy = (double[])values.Clone();
		Array.Sort(copy);
		int n = copy.Length;
		if (n == 0)
		{
			return 0.0;
		}
		return (n & 1) == 1 ? copy[n / 2] : 0.5 * (copy[n / 2 - 1] + copy[n / 2]);
	}
}
