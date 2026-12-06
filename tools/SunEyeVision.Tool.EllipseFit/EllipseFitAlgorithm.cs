using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.EllipseFit;

/// <summary>椭圆拟合参数（原厂 IMVSEllipseFitModuAlgorithm.xml 的键与默认值）。</summary>
internal sealed class EllipseFitOptions
{
	/// <summary>误差容忍度（像素）：大于该值的点不参与拟合。</summary>
	public double ErrorTolerance = 3.0;
}

/// <summary>椭圆拟合结果（像素口径：中心、长短半轴、长轴角度）。</summary>
internal sealed class EllipseFitResult
{
	public bool IsValid;

	public int InputCount;

	public double CenterX;

	public double CenterY;

	public double MajorRadius;

	public double MinorRadius;

	public double AngleDeg;

	public double Score;

	public int UsedCount;

	public int[] Used;
}

/// <summary>
/// 椭圆拟合算法（原厂图形生成/椭圆拟合）。
///
/// 证据：帮助 GUID-9231C445-0536-4EC9-8DD8-B6A72033BC9B（至少 5 点、误差容忍度语义与结果定义）、
/// IMVSEllipseFitModuAlgorithm.xml（ErrorTolerance 默认 3、范围 1~200）。
/// 原厂拟合核心在原生引擎内部，公式未公开；本实现采用 Halir-Flusser 直接最小二乘椭圆拟合
/// （4AC-B²&gt;0 约束），并按误差容忍度迭代剔除离群点。
/// 误差按“沿该点径向到椭圆边界的距离”估算：d·|1 - 1/ρ|（ρ 为归一化半径），单位为像素。
/// </summary>
internal static class EllipseFitAlgorithm
{
	public const int MinPointCount = 5;

	private const int MaxTrimIterations = 10;

	public static EllipseFitResult Run(double[] xs, double[] ys, EllipseFitOptions options)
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
		EllipseFitResult result = new EllipseFitResult
		{
			InputCount = count,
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

		EllipseParameters parameters = null;
		for (int iter = 0; iter < MaxTrimIterations && active.Count >= MinPointCount; iter++)
		{
			if (!TryFit(xs, ys, active, out EllipseParameters candidate))
			{
				return result;
			}
			parameters = candidate;

			double tolerance = options.ErrorTolerance > 0.0 ? options.ErrorTolerance : double.MaxValue;
			List<int> remaining = new List<int>(active.Count);
			int removed = 0;
			for (int i = 0; i < active.Count; i++)
			{
				int index = active[i];
				if (removed < active.Count - MinPointCount && Distance(candidate, xs[index], ys[index]) > tolerance)
				{
					removed++;
					continue;
				}
				remaining.Add(index);
			}
			if (removed == 0)
			{
				break;
			}
			active.Clear();
			active.AddRange(remaining);
		}

		if (parameters == null)
		{
			return result;
		}

		double sumSquared = 0.0;
		for (int i = 0; i < active.Count; i++)
		{
			int index = active[i];
			double distance = Distance(parameters, xs[index], ys[index]);
			sumSquared += distance * distance;
			result.Used[index] = 1;
		}
		result.UsedCount = active.Count;
		result.Score = Math.Sqrt(sumSquared / active.Count);
		result.CenterX = parameters.CenterX;
		result.CenterY = parameters.CenterY;
		result.MajorRadius = parameters.MajorRadius;
		result.MinorRadius = parameters.MinorRadius;
		result.AngleDeg = parameters.AngleDeg;
		result.IsValid = true;
		return result;
	}

	private static bool TryFit(double[] xs, double[] ys, List<int> active, out EllipseParameters parameters)
	{
		parameters = null;
		int n = active.Count;
		double meanX = 0.0;
		double meanY = 0.0;
		for (int i = 0; i < n; i++)
		{
			meanX += xs[active[i]];
			meanY += ys[active[i]];
		}
		meanX /= n;
		meanY /= n;

		// 归一化到单位量级，避免病态（Halir-Flusser 推荐做法）。
		double scale = 0.0;
		for (int i = 0; i < n; i++)
		{
			scale = Math.Max(scale, Math.Max(Math.Abs(xs[active[i]] - meanX), Math.Abs(ys[active[i]] - meanY)));
		}
		if (scale <= 1e-12)
		{
			return false;
		}

		double[] s1 = new double[9];
		double[] s2 = new double[9];
		double[] s3 = new double[9];
		for (int i = 0; i < n; i++)
		{
			int index = active[i];
			double u = (xs[index] - meanX) / scale;
			double v = (ys[index] - meanY) / scale;
			double[] d1 = { u * u, u * v, v * v };
			double[] d2 = { u, v, 1.0 };
			for (int row = 0; row < 3; row++)
			{
				for (int column = 0; column < 3; column++)
				{
					s1[row * 3 + column] += d1[row] * d1[column];
					s2[row * 3 + column] += d1[row] * d2[column];
					s3[row * 3 + column] += d2[row] * d2[column];
				}
			}
		}

		// T = -S3⁻¹·S2ᵀ，按列解线性方程组。
		double[] t = new double[9];
		for (int column = 0; column < 3; column++)
		{
			// 第 column 列 = -S3⁻¹·(S2ᵀ 的第 column 列) = -S3⁻¹·(S2 的第 column 行)ᵀ。
			double[] rhs = { -s2[column * 3 + 0], -s2[column * 3 + 1], -s2[column * 3 + 2] };
			if (!Solve3(s3, rhs, out double[] solution))
			{
				return false;
			}
			t[0 * 3 + column] = solution[0];
			t[1 * 3 + column] = solution[1];
			t[2 * 3 + column] = solution[2];
		}

		double[] m = new double[9];
		for (int row = 0; row < 3; row++)
		{
			for (int column = 0; column < 3; column++)
			{
				double sum = s1[row * 3 + column];
				for (int k = 0; k < 3; k++)
				{
					sum += s2[row * 3 + k] * t[k * 3 + column];
				}
				m[row * 3 + column] = sum;
			}
		}

		// C⁻¹·M 的特征向量（C 为 4AC-B²=1 约束矩阵）。
		double[] e = new double[9];
		for (int column = 0; column < 3; column++)
		{
			e[0 * 3 + column] = 0.5 * m[2 * 3 + column];
			e[1 * 3 + column] = -m[1 * 3 + column];
			e[2 * 3 + column] = 0.5 * m[0 * 3 + column];
		}

		if (!TryEigenVectors(e, out List<double[]> vectors))
		{
			return false;
		}

		double[] a = null;
		foreach (double[] candidate in vectors)
		{
			double constraint = 4.0 * candidate[0] * candidate[2] - candidate[1] * candidate[1];
			if (constraint > 1e-12)
			{
				a = candidate;
				break;
			}
		}
		if (a == null)
		{
			return false;
		}

		double[] b = new double[3];
		for (int row = 0; row < 3; row++)
		{
			b[row] = t[row * 3] * a[0] + t[row * 3 + 1] * a[1] + t[row * 3 + 2] * a[2];
		}

		double conicA = a[0];
		double conicB = a[1];
		double conicC = a[2];
		double conicD = b[0];
		double conicE = b[1];
		double conicF = b[2];
		double determinant = 4.0 * conicA * conicC - conicB * conicB;
		if (Math.Abs(determinant) < 1e-12)
		{
			return false;
		}

		double centerU = (conicB * conicE - 2.0 * conicC * conicD) / determinant;
		double centerV = (conicB * conicD - 2.0 * conicA * conicE) / determinant;
		double constant = conicA * centerU * centerU + conicB * centerU * centerV + conicC * centerV * centerV
			+ conicD * centerU + conicE * centerV + conicF;
		if (constant >= 0.0)
		{
			return false;
		}

		double delta = Math.Sqrt((conicA - conicC) * (conicA - conicC) + conicB * conicB);
		double lambda1 = 0.5 * (conicA + conicC + delta);
		double lambda2 = 0.5 * (conicA + conicC - delta);
		if (Math.Abs(lambda1) < 1e-12 || Math.Abs(lambda2) < 1e-12 || lambda1 * lambda2 <= 0.0)
		{
			return false;
		}

		double semi1Squared = -constant / lambda1;
		double semi2Squared = -constant / lambda2;
		if (semi1Squared <= 0.0 || semi2Squared <= 0.0)
		{
			return false;
		}
		double semi1 = Math.Sqrt(semi1Squared);
		double semi2 = Math.Sqrt(semi2Squared);

		double referenceLambda = semi1 >= semi2 ? lambda1 : lambda2;
		double axisX = conicB / 2.0;
		double axisY = referenceLambda - conicA;
		if (Math.Abs(axisX) < 1e-12 && Math.Abs(axisY) < 1e-12)
		{
			axisX = 1.0;
		}
		double majorAngle = Math.Atan2(axisY, axisX);

		parameters = new EllipseParameters
		{
			CenterX = meanX + centerU * scale,
			CenterY = meanY + centerV * scale,
			MajorRadius = Math.Max(semi1, semi2) * scale,
			MinorRadius = Math.Min(semi1, semi2) * scale,
			AngleDeg = NormalizeAxisAngle(majorAngle * 180.0 / Math.PI),
			AxisX = Math.Cos(majorAngle),
			AxisY = Math.Sin(majorAngle)
		};
		return parameters.MajorRadius > 0.0 && parameters.MinorRadius > 0.0;
	}

	/// <summary>沿该点径向到椭圆边界的距离估计：d·|1 - 1/ρ|，ρ 为归一化半径。</summary>
	private static double Distance(EllipseParameters parameters, double x, double y)
	{
		double u = x - parameters.CenterX;
		double v = y - parameters.CenterY;
		double distance = Math.Sqrt(u * u + v * v);
		if (distance < 1e-12)
		{
			return parameters.MinorRadius;
		}
		double along = u * parameters.AxisX + v * parameters.AxisY;
		double across = -u * parameters.AxisY + v * parameters.AxisX;
		double a = parameters.MajorRadius;
		double b = parameters.MinorRadius;
		double rho = Math.Sqrt((along * along) / (a * a) + (across * across) / (b * b));
		if (rho < 1e-12)
		{
			return distance;
		}
		return Math.Abs(distance - distance / rho);
	}

	private static double NormalizeAxisAngle(double degrees)
	{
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

	private static bool TryEigenVectors(double[] matrix, out List<double[]> vectors)
	{
		vectors = new List<double[]>();
		double a = -(matrix[0] + matrix[4] + matrix[8]);
		double b = matrix[0] * matrix[4] + matrix[4] * matrix[8] + matrix[0] * matrix[8]
			- matrix[1] * matrix[3] - matrix[5] * matrix[7] - matrix[2] * matrix[6];
		double c = -(matrix[0] * (matrix[4] * matrix[8] - matrix[5] * matrix[7])
			- matrix[1] * (matrix[3] * matrix[8] - matrix[5] * matrix[6])
			+ matrix[2] * (matrix[3] * matrix[7] - matrix[4] * matrix[6]));

		double[] roots = CubicRoots(a, b, c);
		foreach (double lambda in roots)
		{
			double[] vector = NullSpace(matrix, lambda);
			if (vector == null)
			{
				continue;
			}
			double norm = Math.Sqrt(vector[0] * vector[0] + vector[1] * vector[1] + vector[2] * vector[2]);
			if (norm < 1e-12)
			{
				continue;
			}
			vector[0] /= norm;
			vector[1] /= norm;
			vector[2] /= norm;
			vectors.Add(vector);
		}
		return vectors.Count > 0;
	}

	/// <summary>解 λ³ + a·λ² + b·λ + c = 0 的实根。</summary>
	private static double[] CubicRoots(double a, double b, double c)
	{
		double p = b - a * a / 3.0;
		double q = 2.0 * a * a * a / 27.0 - a * b / 3.0 + c;
		double discriminant = q * q / 4.0 + p * p * p / 27.0;
		if (discriminant > 0.0)
		{
			double sqrt = Math.Sqrt(discriminant);
			double u = Math.Cbrt(-q / 2.0 + sqrt);
			double v = Math.Cbrt(-q / 2.0 - sqrt);
			return new[] { u + v - a / 3.0 };
		}
		if (Math.Abs(discriminant) < 1e-12)
		{
			double u = Math.Cbrt(-q / 2.0);
			return new[] { 2.0 * u - a / 3.0, -u - a / 3.0, -u - a / 3.0 };
		}
		double radius = Math.Sqrt(-p * p * p / 27.0);
		double angle = Math.Acos(Math.Clamp(-q / (2.0 * radius), -1.0, 1.0));
		double m = 2.0 * Math.Sqrt(-p / 3.0);
		return new[]
		{
			m * Math.Cos(angle / 3.0) - a / 3.0,
			m * Math.Cos((angle + 2.0 * Math.PI) / 3.0) - a / 3.0,
			m * Math.Cos((angle + 4.0 * Math.PI) / 3.0) - a / 3.0
		};
	}

	/// <summary>取 (M - λI) 的零空间向量：用两行叉积，取模长最大的一组。</summary>
	private static double[] NullSpace(double[] matrix, double lambda)
	{
		double[] r0 = { matrix[0] - lambda, matrix[1], matrix[2] };
		double[] r1 = { matrix[3], matrix[4] - lambda, matrix[5] };
		double[] r2 = { matrix[6], matrix[7], matrix[8] - lambda };

		double[] best = null;
		double bestNorm = 0.0;
		foreach ((double[] first, double[] second) in new[] { (r0, r1), (r0, r2), (r1, r2) })
		{
			double[] cross = Cross(first, second);
			double norm = cross[0] * cross[0] + cross[1] * cross[1] + cross[2] * cross[2];
			if (norm > bestNorm)
			{
				bestNorm = norm;
				best = cross;
			}
		}
		return bestNorm < 1e-20 ? null : best;
	}

	private static double[] Cross(double[] first, double[] second)
	{
		return new[]
		{
			first[1] * second[2] - first[2] * second[1],
			first[2] * second[0] - first[0] * second[2],
			first[0] * second[1] - first[1] * second[0]
		};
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
}

/// <summary>椭圆几何参数（像素口径，长轴角度按图像坐标系顺时针为正）。</summary>
internal sealed class EllipseParameters
{
	public double CenterX;

	public double CenterY;

	public double MajorRadius;

	public double MinorRadius;

	public double AngleDeg;

	public double AxisX;

	public double AxisY;
}
