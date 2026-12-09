using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.BoxMerge;

/// <summary>输入的单个 Box 与标签（像素口径，角度按图像坐标系顺时针为正）。</summary>
internal sealed class BoxMergeInput
{
	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double Angle;

	public string Label = string.Empty;
}

/// <summary>
/// Box 融合参数（原厂 IMVSBoxMergeModuAlgorithm.xml 的键与默认值）。
/// DxThresh/DyThresh=50 取模块声明（Algorithm.xml:12/:16）；内核 918 的 5 是内核 AlgorithmRoot 默认，
/// 服务端建参数表时读模块 Algorithm.xml 的 DefaultValue，运行默认以 50 为准。
/// </summary>
internal sealed class BoxMergeOptions
{
	/// <summary>融合依据：1 重叠率 / 2 Box 中心距离。</summary>
	public int MergeMethod = 1;

	/// <summary>重叠率阈值（百分比 1~100，IMVSBoxMergeModuAlgorithmTab.xml OverlapThresh）。</summary>
	public double OverlapThreshPercent = 50.0;

	/// <summary>X 向中心距阈值：模块声明默认 50（Algorithm.xml:12），不是内核 918 的 5。</summary>
	public double DxThresh = 50.0;

	/// <summary>Y 向中心距阈值：模块声明默认 50（Algorithm.xml:16），不是内核 918 的 5。</summary>
	public double DyThresh = 50.0;

	/// <summary>Box 融合类型：1 按缺陷优先级 / 2 按标签类别 / 3 无条件随机标签。</summary>
	public int BoxMergeType = 3;

	/// <summary>标签分割符：1 ","、2 ":"、3 ";"、4 "_"。</summary>
	public int SplitChar = 1;

	/// <summary>优先级排序：1 降序 / 2 升序（按标签优先级列表的排列方向解释）。</summary>
	public int PrioritySortType = 2;

	/// <summary>标签优先级列表原文（如 "A,B,C"）。</summary>
	public string FlawPriority = string.Empty;
}

/// <summary>融合后的 Box。</summary>
internal sealed class BoxMergeResult
{
	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double Angle;

	public string Label = string.Empty;
}

/// <summary>
/// Box 融合算法（原厂拆分组合/Box融合）。
///
/// 证据：帮助 GUID-67BAB956-79EC-4B8E-83DA-36C31957686F
/// （融合判据：重叠率 = 交集面积 / 较小 Box 面积；或 Box 中心 X/Y 方向距离；
///   合并后取多 Box 顶点的最小包围 Box 作为融合 Box；三种融合类型的标签规则）、
/// IMVSBoxMergeModuAlgorithmTab.xml（MergeMethod 1/2、BoxMergeType 1/2/3、SplitChar 1~4、
/// PrioritySortType 1 降序 / 2 升序、OverlapThresh 1~100 百分比、DxThresh/DyThresh 像素）。
/// 优先级列表方向为推断口径：升序时列表末尾优先级最高，降序时列表开头优先级最高。
/// 「无条件融合并随机输出标签」按随机取组内标签实现。
/// </summary>
internal static class BoxMergeAlgorithm
{
	public static List<BoxMergeResult> Run(IReadOnlyList<BoxMergeInput> boxes, BoxMergeOptions options)
	{
		if (boxes == null)
		{
			throw new ArgumentNullException(nameof(boxes));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}

		int count = boxes.Count;
		int[] parent = new int[count];
		for (int i = 0; i < count; i++)
		{
			parent[i] = i;
		}

		Dictionary<string, int> priority = ParsePriority(options);
		for (int i = 0; i < count; i++)
		{
			for (int j = i + 1; j < count; j++)
			{
				if (!CanMerge(boxes[i], boxes[j], options, priority))
				{
					continue;
				}
				Union(parent, i, j);
			}
		}

		Dictionary<int, List<int>> groups = new Dictionary<int, List<int>>();
		for (int i = 0; i < count; i++)
		{
			int root = Find(parent, i);
			if (!groups.TryGetValue(root, out List<int> members))
			{
				members = new List<int>();
				groups.Add(root, members);
			}
			members.Add(i);
		}

		List<BoxMergeResult> results = new List<BoxMergeResult>(groups.Count);
		foreach (KeyValuePair<int, List<int>> group in groups)
		{
			List<int> members = group.Value;
			members.Sort();
			BoxMergeResult merged = MergeGeometry(boxes, members);
			merged.Label = PickLabel(boxes, members, options, priority);
			results.Add(merged);
		}
		return results;
	}

	private static bool CanMerge(BoxMergeInput first, BoxMergeInput second, BoxMergeOptions options, Dictionary<string, int> priority)
	{
		if (options.BoxMergeType == 1)
		{
			if (string.IsNullOrEmpty(first.Label) || string.IsNullOrEmpty(second.Label))
			{
				return false;
			}
			if (!priority.ContainsKey(first.Label) || !priority.ContainsKey(second.Label))
			{
				return false;
			}
		}
		else if (options.BoxMergeType == 2)
		{
			if (string.IsNullOrEmpty(first.Label) || first.Label != second.Label)
			{
				return false;
			}
		}

		if (options.MergeMethod == 2)
		{
			return Math.Abs(first.CenterX - second.CenterX) <= options.DxThresh
				&& Math.Abs(first.CenterY - second.CenterY) <= options.DyThresh;
		}

		double areaFirst = Math.Abs(first.Width * first.Height);
		double areaSecond = Math.Abs(second.Width * second.Height);
		double smaller = Math.Min(areaFirst, areaSecond);
		if (smaller <= 0.0)
		{
			return false;
		}
		double intersection = IntersectionArea(Corners(first), Corners(second));
		double ratio = intersection / smaller * 100.0;
		return ratio >= options.OverlapThreshPercent;
	}

	private static BoxMergeResult MergeGeometry(IReadOnlyList<BoxMergeInput> boxes, List<int> members)
	{
		List<double[]> points = new List<double[]>(members.Count * 4);
		foreach (int index in members)
		{
			double[] corners = Corners(boxes[index]);
			for (int i = 0; i < corners.Length; i += 2)
			{
				points.Add(new[] { corners[i], corners[i + 1] });
			}
		}

		(double centerX, double centerY, double width, double height, double angle) = MinAreaBox(points);
		return new BoxMergeResult
		{
			CenterX = centerX,
			CenterY = centerY,
			Width = width,
			Height = height,
			Angle = angle
		};
	}

	private static string PickLabel(IReadOnlyList<BoxMergeInput> boxes, List<int> members, BoxMergeOptions options, Dictionary<string, int> priority)
	{
		if (options.BoxMergeType == 3)
		{
			List<string> labels = new List<string>();
			foreach (int index in members)
			{
				if (!string.IsNullOrEmpty(boxes[index].Label))
				{
					labels.Add(boxes[index].Label);
				}
			}
			if (labels.Count == 0)
			{
				return string.Empty;
			}
			return labels[Random.Shared.Next(labels.Count)];
		}
		if (options.BoxMergeType == 2)
		{
			return boxes[members[0]].Label;
		}

		string best = string.Empty;
		int bestRank = int.MinValue;
		foreach (int index in members)
		{
			string label = boxes[index].Label;
			if (!priority.TryGetValue(label, out int rank))
			{
				continue;
			}
			if (rank > bestRank)
			{
				bestRank = rank;
				best = label;
			}
		}
		return best;
	}

	private static Dictionary<string, int> ParsePriority(BoxMergeOptions options)
	{
		Dictionary<string, int> priority = new Dictionary<string, int>(StringComparer.Ordinal);
		char separator = SplitCharacter(options.SplitChar);
		string[] tokens = (options.FlawPriority ?? string.Empty).Split(separator);
		int rank = 0;
		for (int i = 0; i < tokens.Length; i++)
		{
			string token = tokens[i].Trim();
			if (token.Length == 0)
			{
				continue;
			}
			// 升序：列表末尾优先级最高；降序：列表开头优先级最高。
			int value = options.PrioritySortType == 2 ? rank : -rank;
			if (!priority.ContainsKey(token))
			{
				priority.Add(token, value);
			}
			rank++;
		}
		return priority;
	}

	internal static char SplitCharacter(int splitChar)
	{
		switch (splitChar)
		{
			case 1:
				return ',';
			case 2:
				return ':';
			case 3:
				return ';';
			case 4:
				return '_';
			default:
				throw new NotSupportedException($"Box 融合标签分割符 {splitChar} 不受支持（原厂取值 1~4）");
		}
	}

	private static int Find(int[] parent, int index)
	{
		while (parent[index] != index)
		{
			parent[index] = parent[parent[index]];
			index = parent[index];
		}
		return index;
	}

	private static void Union(int[] parent, int first, int second)
	{
		int rootFirst = Find(parent, first);
		int rootSecond = Find(parent, second);
		if (rootFirst != rootSecond)
		{
			parent[rootSecond] = rootFirst;
		}
	}

	/// <summary>Box 四个角点，平铺为 [x0,y0,x1,y1,x2,y2,x3,y3]（同一绕向）。</summary>
	internal static double[] Corners(BoxMergeInput box)
	{
		double radians = box.Angle * Math.PI / 180.0;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);
		double halfWidth = Math.Abs(box.Width) / 2.0;
		double halfHeight = Math.Abs(box.Height) / 2.0;
		double[][] local =
		{
			new[] { -halfWidth, -halfHeight },
			new[] { halfWidth, -halfHeight },
			new[] { halfWidth, halfHeight },
			new[] { -halfWidth, halfHeight }
		};
		double[] corners = new double[8];
		for (int i = 0; i < 4; i++)
		{
			double u = local[i][0];
			double v = local[i][1];
			corners[i * 2] = box.CenterX + u * cos - v * sin;
			corners[i * 2 + 1] = box.CenterY + u * sin + v * cos;
		}
		return corners;
	}

	/// <summary>两个旋转矩形的交集面积（Sutherland-Hodgman 裁剪 + 鞋带公式）。</summary>
	internal static double IntersectionArea(double[] first, double[] second)
	{
		List<double[]> polygon = new List<double[]>();
		for (int i = 0; i < first.Length; i += 2)
		{
			polygon.Add(new[] { first[i], first[i + 1] });
		}
		for (int i = 0; i < second.Length; i += 2)
		{
			int next = (i + 2) % second.Length;
			polygon = Clip(polygon, second[i], second[i + 1], second[next], second[next + 1]);
			if (polygon.Count == 0)
			{
				return 0.0;
			}
		}
		double area = 0.0;
		for (int i = 0; i < polygon.Count; i++)
		{
			double[] current = polygon[i];
			double[] next = polygon[(i + 1) % polygon.Count];
			area += current[0] * next[1] - next[0] * current[1];
		}
		return Math.Abs(area) / 2.0;
	}

	private static List<double[]> Clip(List<double[]> polygon, double startX, double startY, double endX, double endY)
	{
		List<double[]> output = new List<double[]>();
		if (polygon.Count == 0)
		{
			return output;
		}
		double edgeX = endX - startX;
		double edgeY = endY - startY;
		for (int i = 0; i < polygon.Count; i++)
		{
			double[] current = polygon[i];
			double[] next = polygon[(i + 1) % polygon.Count];
			double currentSide = edgeX * (current[1] - startY) - edgeY * (current[0] - startX);
			double nextSide = edgeX * (next[1] - startY) - edgeY * (next[0] - startX);
			bool currentInside = currentSide >= 0.0;
			bool nextInside = nextSide >= 0.0;
			if (currentInside)
			{
				output.Add(current);
			}
			if (currentInside != nextInside)
			{
				double denominator = currentSide - nextSide;
				if (Math.Abs(denominator) < 1e-12)
				{
					continue;
				}
				double t = currentSide / denominator;
				output.Add(new[]
				{
					current[0] + t * (next[0] - current[0]),
					current[1] + t * (next[1] - current[1])
				});
			}
		}
		return output;
	}

	/// <summary>点集最小包围 Box（凸包 + 旋转卡壳）：宽取长边、角度取长边与 X 轴夹角。</summary>
	internal static (double CenterX, double CenterY, double Width, double Height, double Angle) MinAreaBox(List<double[]> points)
	{
		List<double[]> hull = ConvexHull(points);
		if (hull.Count < 2)
		{
			throw new InvalidOperationException("Box 融合：融合组内没有有效顶点");
		}

		double bestArea = double.MaxValue;
		double bestCenterX = 0.0;
		double bestCenterY = 0.0;
		double bestWidth = 0.0;
		double bestHeight = 0.0;
		double bestAngle = 0.0;
		for (int i = 0; i < hull.Count; i++)
		{
			double[] origin = hull[i];
			double[] target = hull[(i + 1) % hull.Count];
			double dx = target[0] - origin[0];
			double dy = target[1] - origin[1];
			double length = Math.Sqrt(dx * dx + dy * dy);
			if (length < 1e-12)
			{
				continue;
			}
			double ux = dx / length;
			double uy = dy / length;
			double vx = -uy;
			double vy = ux;
			double minU = double.MaxValue;
			double maxU = double.MinValue;
			double minV = double.MaxValue;
			double maxV = double.MinValue;
			foreach (double[] point in hull)
			{
				double u = point[0] * ux + point[1] * uy;
				double v = point[0] * vx + point[1] * vy;
				minU = Math.Min(minU, u);
				maxU = Math.Max(maxU, u);
				minV = Math.Min(minV, v);
				maxV = Math.Max(maxV, v);
			}
			double area = (maxU - minU) * (maxV - minV);
			if (area >= bestArea)
			{
				continue;
			}
			bestArea = area;
			double midU = (minU + maxU) / 2.0;
			double midV = (minV + maxV) / 2.0;
			bestCenterX = ux * midU + vx * midV;
			bestCenterY = uy * midU + vy * midV;
			bestWidth = maxU - minU;
			bestHeight = maxV - minV;
			bestAngle = Math.Atan2(uy, ux) * 180.0 / Math.PI;
		}

		if (bestWidth < bestHeight)
		{
			double temp = bestWidth;
			bestWidth = bestHeight;
			bestHeight = temp;
			bestAngle += 90.0;
		}
		return (bestCenterX, bestCenterY, bestWidth, bestHeight, NormalizeAngle(bestAngle));
	}

	private static double NormalizeAngle(double degrees)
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

	private static List<double[]> ConvexHull(List<double[]> points)
	{
		List<double[]> sorted = new List<double[]>(points);
		sorted.Sort((a, b) => a[0] == b[0] ? a[1].CompareTo(b[1]) : a[0].CompareTo(b[0]));

		List<double[]> lower = new List<double[]>();
		foreach (double[] point in sorted)
		{
			while (lower.Count >= 2 && Cross(lower[lower.Count - 2], lower[lower.Count - 1], point) <= 0.0)
			{
				lower.RemoveAt(lower.Count - 1);
			}
			lower.Add(point);
		}

		List<double[]> upper = new List<double[]>();
		for (int i = sorted.Count - 1; i >= 0; i--)
		{
			double[] point = sorted[i];
			while (upper.Count >= 2 && Cross(upper[upper.Count - 2], upper[upper.Count - 1], point) <= 0.0)
			{
				upper.RemoveAt(upper.Count - 1);
			}
			upper.Add(point);
		}

		lower.RemoveAt(lower.Count - 1);
		upper.RemoveAt(upper.Count - 1);
		lower.AddRange(upper);
		return lower;
	}

	private static double Cross(double[] origin, double[] first, double[] second)
	{
		return (first[0] - origin[0]) * (second[1] - origin[1]) - (first[1] - origin[1]) * (second[0] - origin[0]);
	}
}
