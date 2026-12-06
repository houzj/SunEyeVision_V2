using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.CircleFit;

/// <summary>
/// 圆拟合参数（原厂 IMVSCircleFitModuAlgorithm.xml 的键与默认值）。
/// InitType：1=全局法、2=局部最优；WeightFunc：1=最小二乘、2=Huber、3=Tukey。
/// </summary>
internal sealed class CircleFitOptions
{
	public int InitType = 2;

	public int WeightFunc = 2;

	public int MaxIters = 20;

	public int RejectNum = 0;

	public double RejectDist = 5.0;
}

/// <summary>圆拟合结果（像素口径：圆心与半径）。</summary>
internal sealed class CircleFitResult
{
	public bool IsValid;

	public int InputCount;

	public double CenterX;

	public double CenterY;

	public double Radius;

	public double Score;

	public int UsedCount;

	public double[] Dist;

	public int[] Used;
}

/// <summary>
/// 圆拟合算法（原厂图形生成/圆拟合）。
///
/// 证据：帮助 GUID-D2906374-C408-4ED7-A2C2-4848CF3B74D6（参数语义与结果定义）、
/// IMVSCircleFitModuAlgorithm.xml（默认值与取值范围）、IMVSCircleFitModuAlgorithmTab.xml（枚举取值）。
/// 原厂拟合核心在原生引擎内部，公式未公开；本实现按上述参数语义落地：
/// 代数最小二乘求初值 → 按权重函数迭代加权并做几何高斯-牛顿精化 →
/// 按剔除距离剔除离群点（剔除点数作为每轮剔除数量上限，0 为不设上限）→ 达到迭代上限或参数稳定结束。
/// 拟合结果按整圆输出：起始角度 0、角度范围 360；内径取 0（原厂结果显示按圆绘制，不读内径）。
/// </summary>
internal static class CircleFitAlgorithm
{
	public const int MinPointCount = 3;

	public static CircleFitResult Run(double[] xs, double[] ys, CircleFitOptions options)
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
		CircleFitResult result = new CircleFitResult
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

		if (!InitialFit(xs, ys, active, options.InitType, out double centerX, out double centerY, out double radius))
		{
			return result;
		}

		int maxIter = Math.Max(1, options.MaxIters);
		for (int iter = 0; iter < maxIter && active.Count >= MinPointCount; iter++)
		{
			double[] residual = new double[active.Count];
			double previousCenterX = centerX;
			double previousCenterY = centerY;
			double previousRadius = radius;

			Refine(xs, ys, active, weight, ref centerX, ref centerY, ref radius);

			for (int i = 0; i < active.Count; i++)
			{
				int index = active[i];
				residual[i] = Math.Abs(Math.Sqrt((xs[index] - centerX) * (xs[index] - centerX) + (ys[index] - centerY) * (ys[index] - centerY)) - radius);
			}

			int removed = RejectOutliers(active, residual, options);
			UpdateWeights(weight, active, residual, options.WeightFunc);

			double stable = Math.Abs(centerX - previousCenterX) + Math.Abs(centerY - previousCenterY) + Math.Abs(radius - previousRadius);
			if (removed == 0 && stable < 1e-9)
			{
				break;
			}
		}

		double sumSquared = 0.0;
		for (int i = 0; i < active.Count; i++)
		{
			int index = active[i];
			double distance = Math.Abs(Math.Sqrt((xs[index] - centerX) * (xs[index] - centerX) + (ys[index] - centerY) * (ys[index] - centerY)) - radius);
			sumSquared += distance * distance;
			result.Used[index] = 1;
		}
		result.UsedCount = active.Count;
		result.Score = Math.Sqrt(sumSquared / active.Count);
		result.CenterX = centerX;
		result.CenterY = centerY;
		result.Radius = radius;
		result.IsValid = double.IsFinite(centerX) && double.IsFinite(centerY) && double.IsFinite(radius) && radius > 0.0;

		for (int i = 0; i < count; i++)
		{
			if (!double.IsFinite(xs[i]) || !double.IsFinite(ys[i]))
			{
				continue;
			}
			result.Dist[i] = Math.Abs(Math.Sqrt((xs[i] - centerX) * (xs[i] - centerX) + (ys[i] - centerY) * (ys[i] - centerY)) - radius);
		}
		return result;
	}

	/// <summary>
	/// 初值：全局法用全部有效点的代数最小二乘；
	/// 局部最优按输入顺序切窗，逐窗代数拟合后取中位残差最小的圆。
	/// </summary>
	private static bool InitialFit(double[] xs, double[] ys, List<int> active, int initType, out double centerX, out double centerY, out double radius)
	{
		double[] weight = new double[xs.Length];
		for (int i = 0; i < active.Count; i++)
		{
			weight[active[i]] = 1.0;
		}
		if (!AlgebraicFit(xs, ys, active, weight, out centerX, out centerY, out radius))
		{
			return false;
		}
		if (initType != 2 || active.Count < 6)
		{
			return true;
		}

		int window = Math.Max(MinPointCount, active.Count / 4);
		int step = Math.Max(1, window / 2);
		double bestMedian = double.MaxValue;
		double bestCenterX = centerX;
		double bestCenterY = centerY;
		double bestRadius = radius;
		for (int start = 0; start + window <= active.Count; start += step)
		{
			List<int> slice = active.GetRange(start, window);
			if (!AlgebraicFit(xs, ys, slice, weight, out double cx, out double cy, out double r) || r <= 0.0)
			{
				continue;
			}
			double[] residual = new double[active.Count];
			for (int i = 0; i < active.Count; i++)
			{
				int index = active[i];
				residual[i] = Math.Abs(Math.Sqrt((xs[index] - cx) * (xs[index] - cx) + (ys[index] - cy) * (ys[index] - cy)) - r);
			}
			double median = Median(residual);
			if (median < bestMedian)
			{
				bestMedian = median;
				bestCenterX = cx;
				bestCenterY = cy;
				bestRadius = r;
			}
		}
		centerX = bestCenterX;
		centerY = bestCenterY;
		radius = bestRadius;
		return true;
	}

	/// <summary>加权代数最小二乘（Kasa）：对中心化坐标解 D/E/F，圆心 = 均值 - D/2、E/2。</summary>
	private static bool AlgebraicFit(double[] xs, double[] ys, List<int> active, double[] weight, out double centerX, out double centerY, out double radius)
	{
		centerX = 0.0;
		centerY = 0.0;
		radius = 0.0;
		double sumW = 0.0;
		double meanX = 0.0;
		double meanY = 0.0;
		for (int i = 0; i < active.Count; i++)
		{
			int index = active[i];
			double w = weight[index];
			sumW += w;
			meanX += w * xs[index];
			meanY += w * ys[index];
		}
		if (sumW <= 0.0)
		{
			return false;
		}
		meanX /= sumW;
		meanY /= sumW;

		double suu = 0.0;
		double suv = 0.0;
		double svv = 0.0;
		double rhsD = 0.0;
		double rhsE = 0.0;
		double constant = 0.0;
		for (int i = 0; i < active.Count; i++)
		{
			int index = active[i];
			double w = weight[index];
			double u = xs[index] - meanX;
			double v = ys[index] - meanY;
			double q = u * u + v * v;
			suu += w * u * u;
			suv += w * u * v;
			svv += w * v * v;
			rhsD -= w * u * q;
			rhsE -= w * v * q;
			constant += w * q;
		}

		double determinant = suu * svv - suv * suv;
		if (Math.Abs(determinant) < 1e-12)
		{
			return false;
		}
		double d = (rhsD * svv - rhsE * suv) / determinant;
		double e = (rhsE * suu - rhsD * suv) / determinant;
		double f = -constant / sumW;

		centerX = meanX - d / 2.0;
		centerY = meanY - e / 2.0;
		double squared = (d * d + e * e) / 4.0 - f;
		if (squared <= 0.0)
		{
			return false;
		}
		radius = Math.Sqrt(squared);
		return true;
	}

	/// <summary>几何高斯-牛顿精化：最小化加权径向残差平方和，步长按加权残差平方和决定是否衰减。</summary>
	private static void Refine(double[] xs, double[] ys, List<int> active, double[] weight, ref double centerX, ref double centerY, ref double radius)
	{
		double current = WeightedError(xs, ys, active, weight, centerX, centerY, radius);
		for (int inner = 0; inner < 5; inner++)
		{
			if (!TrySolveStep(xs, ys, active, weight, centerX, centerY, radius, out double stepX, out double stepY, out double stepR))
			{
				return;
			}
			if (!double.IsFinite(stepX) || !double.IsFinite(stepY) || !double.IsFinite(stepR))
			{
				return;
			}

			double factor = 1.0;
			bool improved = false;
			for (int attempt = 0; attempt < 5; attempt++)
			{
				double candidateX = centerX + factor * stepX;
				double candidateY = centerY + factor * stepY;
				double candidateR = radius + factor * stepR;
				if (candidateR > 0.0)
				{
					double error = WeightedError(xs, ys, active, weight, candidateX, candidateY, candidateR);
					if (error < current)
					{
						centerX = candidateX;
						centerY = candidateY;
						radius = candidateR;
						current = error;
						improved = true;
						break;
					}
				}
				factor *= 0.5;
			}
			if (!improved || Math.Abs(stepX) + Math.Abs(stepY) + Math.Abs(stepR) * factor < 1e-12)
			{
				return;
			}
		}
	}

	private static bool TrySolveStep(double[] xs, double[] ys, List<int> active, double[] weight,
		double centerX, double centerY, double radius, out double stepX, out double stepY, out double stepR)
	{
		stepX = 0.0;
		stepY = 0.0;
		stepR = 0.0;
		double[] matrix = new double[9];
		double[] vector = new double[3];
		for (int i = 0; i < active.Count; i++)
		{
			int index = active[i];
			double w = weight[index];
			if (w <= 0.0)
			{
				continue;
			}
			double dx = xs[index] - centerX;
			double dy = ys[index] - centerY;
			double distance = Math.Sqrt(dx * dx + dy * dy);
			if (distance < 1e-9)
			{
				continue;
			}
			double jx = -dx / distance;
			double jy = -dy / distance;
			double jr = -1.0;
			double residual = distance - radius;
			matrix[0] += w * jx * jx;
			matrix[1] += w * jx * jy;
			matrix[2] += w * jx * jr;
			matrix[4] += w * jy * jy;
			matrix[5] += w * jy * jr;
			matrix[8] += w * jr * jr;
			vector[0] -= w * jx * residual;
			vector[1] -= w * jy * residual;
			vector[2] -= w * jr * residual;
		}
		matrix[3] = matrix[1];
		matrix[6] = matrix[2];
		matrix[7] = matrix[5];
		if (!Solve3(matrix, vector, out double[] solution))
		{
			return false;
		}
		stepX = solution[0];
		stepY = solution[1];
		stepR = solution[2];
		return true;
	}

	private static double WeightedError(double[] xs, double[] ys, List<int> active, double[] weight, double centerX, double centerY, double radius)
	{
		double sum = 0.0;
		for (int i = 0; i < active.Count; i++)
		{
			int index = active[i];
			double w = weight[index];
			double dx = xs[index] - centerX;
			double dy = ys[index] - centerY;
			double residual = Math.Sqrt(dx * dx + dy * dy) - radius;
			sum += w * residual * residual;
		}
		return sum;
	}

	/// <summary>按剔除距离剔除离群点，最多剔到只剩最少点数；剔除点数 &gt;0 时作为每轮剔除数量上限。</summary>
	private static int RejectOutliers(List<int> active, double[] residual, CircleFitOptions options)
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

	private static bool Solve3(double[] matrix, double[] vector, out double[] solution)
	{
		solution = new double[3];
		double[,] a = new double[3, 4];
		for (int row = 0; row < 3; row++)
		{
			for (int column = 0; column < 3; column++)
			{
				a[row, column] = matrix[row * 3 + column];
			}
			a[row, 3] = vector[row];
		}
		for (int column = 0; column < 3; column++)
		{
			int pivot = column;
			for (int row = column + 1; row < 3; row++)
			{
				if (Math.Abs(a[row, column]) > Math.Abs(a[pivot, column]))
				{
					pivot = row;
				}
			}
			if (Math.Abs(a[pivot, column]) < 1e-12)
			{
				return false;
			}
			if (pivot != column)
			{
				for (int k = column; k < 4; k++)
				{
					double temp = a[column, k];
					a[column, k] = a[pivot, k];
					a[pivot, k] = temp;
				}
			}
			double divisor = a[column, column];
			for (int k = column; k < 4; k++)
			{
				a[column, k] /= divisor;
			}
			for (int row = 0; row < 3; row++)
			{
				if (row == column)
				{
					continue;
				}
				double factor = a[row, column];
				if (factor == 0.0)
				{
					continue;
				}
				for (int k = column; k < 4; k++)
				{
					a[row, k] -= factor * a[column, k];
				}
			}
		}
		solution[0] = a[0, 3];
		solution[1] = a[1, 3];
		solution[2] = a[2, 3];
		return true;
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
