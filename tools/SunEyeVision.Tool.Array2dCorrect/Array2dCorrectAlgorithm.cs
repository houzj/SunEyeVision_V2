using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.Array2dCorrect;

/// <summary>输入 Box（像素口径：中心、宽高、角度）。</summary>
internal sealed class ArrayBox
{
	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double Angle;
}

/// <summary>二维阵列修正结果：修正框与行最小包围框。</summary>
internal sealed class ArrayCorrectResult
{
	public List<ArrayBox> FixedBoxes = new List<ArrayBox>();

	public List<ArrayBox> RowBoxes = new List<ArrayBox>();
}

/// <summary>
/// 二维阵列补齐与行最小包围。
///
/// 已取证（帮助页 GUID-140703C9 与模块包声明）：
/// - 阵列行数 = 拟合水平直线的最大条数，阵列列数 = 拟合垂直直线的最大条数；
/// - 每条水平线拟合要求中心点数至少为“阵列列数”的 0.5 倍，垂直线同理要求“阵列行数”的 0.5 倍；
/// - 水平/垂直直线两两求交得到修正后的目标中心，原目标尺寸保持不变；
/// - 同步输出每一行的最小包围 Box（同一行 Box 整合）。
///
/// 推算部分（原厂分组方式与拟合公式在原生 DLL 内，未公开，待真机对照）：
/// - 以输入 Box 角度均值建立阵列坐标系，行按 v 坐标、列按 u 坐标做一维 k-means（K=行/列数）分组；
/// - 行直线按 v = a·u + b、列直线按 u = c·v + d 做最小二乘；
/// - 修正框尺寸取阵列坐标系内最近的原始 Box 的宽高；
/// - 行最小包围为同一行修正框旋转矩形的并集。
/// </summary>
internal static class Array2dCorrectAlgorithm
{
	private const double DegToRad = Math.PI / 180.0;

	public static ArrayCorrectResult Run(IReadOnlyList<ArrayBox> boxes, int rows, int cols)
	{
		if (boxes == null || boxes.Count == 0)
		{
			throw new ArgumentException("二维阵列需要至少一个输入 Box");
		}
		if (rows < 1 || cols < 1)
		{
			throw new ArgumentException($"二维阵列行数/列数必须为正，实际 {rows}/{cols}");
		}
		if (boxes.Count < rows || boxes.Count < cols)
		{
			throw new InvalidOperationException($"二维阵列输入 Box 数 {boxes.Count} 少于行数 {rows} 或列数 {cols}，无法按阵列分组");
		}

		double baseAngle = MeanAngle(boxes);
		double cos = Math.Cos(baseAngle * DegToRad);
		double sin = Math.Sin(baseAngle * DegToRad);
		int n = boxes.Count;
		double[] u = new double[n];
		double[] v = new double[n];
		for (int i = 0; i < n; i++)
		{
			double dx = boxes[i].CenterX;
			double dy = boxes[i].CenterY;
			u[i] = cos * dx + sin * dy;
			v[i] = -sin * dx + cos * dy;
		}

		List<List<int>> rowGroups = Cluster(v, rows, cols * 0.5);
		List<List<int>> colGroups = Cluster(u, cols, rows * 0.5);
		if (rowGroups.Count == 0 || colGroups.Count == 0)
		{
			throw new InvalidOperationException($"二维阵列未能拟合出有效行列（输入 {n} 个 Box，需每行至少 {cols * 0.5:0.#} 个、每列至少 {rows * 0.5:0.#} 个中心点）");
		}

		double[][] rowLines = new double[rowGroups.Count][];
		for (int i = 0; i < rowGroups.Count; i++)
		{
			rowLines[i] = FitLine(u, v, rowGroups[i]);
		}
		double[][] colLines = new double[colGroups.Count][];
		for (int i = 0; i < colGroups.Count; i++)
		{
			colLines[i] = FitLine(v, u, colGroups[i]);
		}

		ArrayCorrectResult result = new ArrayCorrectResult();
		List<List<ArrayBox>> rowBoxes = new List<List<ArrayBox>>();
		for (int r = 0; r < rowLines.Length; r++)
		{
			rowBoxes.Add(new List<ArrayBox>());
			for (int c = 0; c < colLines.Length; c++)
			{
				double[] intersection = Intersect(rowLines[r], colLines[c]);
				ArrayBox nearest = NearestBox(boxes, u, v, intersection[0], intersection[1]);
				ArrayBox fixedBox = new ArrayBox
				{
					CenterX = cos * intersection[0] - sin * intersection[1],
					CenterY = sin * intersection[0] + cos * intersection[1],
					Width = nearest.Width,
					Height = nearest.Height,
					Angle = baseAngle
				};
				result.FixedBoxes.Add(fixedBox);
				rowBoxes[r].Add(fixedBox);
			}
		}

		foreach (List<ArrayBox> row in rowBoxes)
		{
			result.RowBoxes.Add(UnionBox(row, baseAngle));
		}
		return result;
	}

	/// <summary>一维 k-means 分组：按排序分位初始化，迭代重心；低于最少点数的组丢弃。</summary>
	private static List<List<int>> Cluster(double[] keyCoord, int k, double minCount)
	{
		int n = keyCoord.Length;
		int groupCount = Math.Min(k, n);
		int[] order = new int[n];
		for (int i = 0; i < n; i++)
		{
			order[i] = i;
		}
		Array.Sort(order, (a, b) => keyCoord[a].CompareTo(keyCoord[b]));

		double[] centers = new double[groupCount];
		for (int i = 0; i < groupCount; i++)
		{
			int index = (int)Math.Round((i + 0.5) * n / groupCount - 0.5);
			centers[i] = keyCoord[order[Math.Clamp(index, 0, n - 1)]];
		}

		int[] assignment = new int[n];
		for (int iteration = 0; iteration < 50; iteration++)
		{
			bool changed = false;
			for (int i = 0; i < n; i++)
			{
				int best = 0;
				double bestDistance = double.MaxValue;
				for (int g = 0; g < groupCount; g++)
				{
					double distance = Math.Abs(keyCoord[i] - centers[g]);
					if (distance < bestDistance)
					{
						bestDistance = distance;
						best = g;
					}
				}
				if (assignment[i] != best)
				{
					assignment[i] = best;
					changed = true;
				}
			}
			if (!changed)
			{
				break;
			}
			double[] sums = new double[groupCount];
			int[] counts = new int[groupCount];
			for (int i = 0; i < n; i++)
			{
				sums[assignment[i]] += keyCoord[i];
				counts[assignment[i]]++;
			}
			for (int g = 0; g < groupCount; g++)
			{
				if (counts[g] > 0)
				{
					centers[g] = sums[g] / counts[g];
				}
			}
		}

		List<List<int>> groups = new List<List<int>>();
		for (int g = 0; g < groupCount; g++)
		{
			List<int> members = new List<int>();
			for (int i = 0; i < n; i++)
			{
				if (assignment[i] == g)
				{
					members.Add(i);
				}
			}
			if (members.Count >= minCount)
			{
				groups.Add(members);
			}
		}
		return groups;
	}

	/// <summary>最小二乘直线 y = a·x + b。</summary>
	private static double[] FitLine(double[] x, double[] y, List<int> members)
	{
		double sx = 0, sy = 0, sxx = 0, sxy = 0;
		foreach (int index in members)
		{
			sx += x[index];
			sy += y[index];
			sxx += x[index] * x[index];
			sxy += x[index] * y[index];
		}
		double count = members.Count;
		double denominator = count * sxx - sx * sx;
		double scale = Math.Max(1.0, Math.Abs(sxx));
		if (Math.Abs(denominator) < 1e-9 * scale)
		{
			throw new InvalidOperationException("二维阵列存在退化直线（同一行/列中心点重合），无法求交点");
		}
		double a = (count * sxy - sx * sy) / denominator;
		double b = (sy - a * sx) / count;
		return new[] { a, b };
	}

	/// <summary>行直线 v = a·u + b 与列直线 u = c·v + d 的交点。</summary>
	private static double[] Intersect(double[] rowLine, double[] colLine)
	{
		double a = rowLine[0];
		double b = rowLine[1];
		double c = colLine[0];
		double d = colLine[1];
		double denominator = 1.0 - a * c;
		if (Math.Abs(denominator) < 1e-9)
		{
			throw new InvalidOperationException("二维阵列行直线与列直线平行，无法求交点");
		}
		double u = (c * b + d) / denominator;
		double v = a * u + b;
		return new[] { u, v };
	}

	private static ArrayBox NearestBox(IReadOnlyList<ArrayBox> boxes, double[] u, double[] v, double targetU, double targetV)
	{
		int best = 0;
		double bestDistance = double.MaxValue;
		for (int i = 0; i < boxes.Count; i++)
		{
			double du = u[i] - targetU;
			double dv = v[i] - targetV;
			double distance = du * du + dv * dv;
			if (distance < bestDistance)
			{
				bestDistance = distance;
				best = i;
			}
		}
		return boxes[best];
	}

	/// <summary>同一行修正框旋转矩形并集（阵列坐标系内取最小/最大边界）。</summary>
	private static ArrayBox UnionBox(List<ArrayBox> row, double angleDeg)
	{
		double cos = Math.Cos(angleDeg * DegToRad);
		double sin = Math.Sin(angleDeg * DegToRad);
		double minU = double.MaxValue, minV = double.MaxValue, maxU = double.MinValue, maxV = double.MinValue;
		foreach (ArrayBox box in row)
		{
			double halfW = box.Width / 2.0;
			double halfH = box.Height / 2.0;
			for (int corner = 0; corner < 4; corner++)
			{
				double localX = (corner & 1) == 0 ? -halfW : halfW;
				double localY = (corner & 2) == 0 ? -halfH : halfH;
				double dx = box.CenterX + cos * localX - sin * localY;
				double dy = box.CenterY + sin * localX + cos * localY;
				double u = cos * dx + sin * dy;
				double v = -sin * dx + cos * dy;
				minU = Math.Min(minU, u);
				maxU = Math.Max(maxU, u);
				minV = Math.Min(minV, v);
				maxV = Math.Max(maxV, v);
			}
		}
		double centerU = (minU + maxU) / 2.0;
		double centerV = (minV + maxV) / 2.0;
		return new ArrayBox
		{
			CenterX = cos * centerU - sin * centerV,
			CenterY = sin * centerU + cos * centerV,
			Width = maxU - minU,
			Height = maxV - minV,
			Angle = angleDeg
		};
	}

	private static double MeanAngle(IReadOnlyList<ArrayBox> boxes)
	{
		double sumSin = 0;
		double sumCos = 0;
		foreach (ArrayBox box in boxes)
		{
			double radians = box.Angle * DegToRad;
			sumSin += Math.Sin(radians);
			sumCos += Math.Cos(radians);
		}
		return Math.Atan2(sumSin, sumCos) / DegToRad;
	}
}
