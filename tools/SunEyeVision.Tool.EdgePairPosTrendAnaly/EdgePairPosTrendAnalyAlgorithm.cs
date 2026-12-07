using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.EdgePairPosTrendAnaly;

/// <summary>边缘对趋势分析运行参数（键与 IMVSEdgePairPosTrendAnalyModuAlgorithm.xml 一致）。</summary>
internal sealed class EdgePairPosTrendOptions
{
	/// <summary>1 最宽 / 2 最窄 / 3 最强 / 4 最弱 / 5 第一个 / 6 最后一个 / 7 最接近 / 8 最不接近（FindModeEnum）。</summary>
	public int FindMode;

	/// <summary>1 从黑到白 / 2 从白到黑 / 3 任意（Edge0PolarityEnum）。</summary>
	public int Edge0Polarity;

	/// <summary>1 从黑到白 / 2 从白到黑 / 3 任意（Edge1PolarityEnum）。</summary>
	public int Edge1Polarity;

	public int HalfKernelSize;

	public int EdgeStrength;

	/// <summary>理想边缘宽度：仅 FindMode 7/8 使用。</summary>
	public int IdeaWid;

	public int CaliperCount;

	/// <summary>1 从上到下 / 2 从左到右（DetechOrientEnum）。</summary>
	public int DetechOrient;

	public int ProjectionLength;

	public int DistLow;

	public bool DistHighIsAutoEnable;

	public int DistHigh;

	/// <summary>中心点使能：关闭时不输出中点坐标（状态置 0）。</summary>
	public bool MidPointEnable;
}

/// <summary>像素坐标下的检测区域（矩形，可带角度；角度按图像坐标顺时针为正）。</summary>
internal readonly struct RoiRectPixels
{
	public RoiRectPixels(double centerX, double centerY, double width, double height, double angleDegrees)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDegrees = angleDegrees;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double Width { get; }

	public double Height { get; }

	public double AngleDegrees { get; }
}

/// <summary>结果点（像素坐标）。</summary>
internal readonly struct EdgePoint
{
	public EdgePoint(float x, float y)
	{
		X = x;
		Y = y;
	}

	public float X { get; }

	public float Y { get; }
}

/// <summary>一条边缘对（边缘 0 = 首边缘，边缘 1 = 尾边缘）。</summary>
internal readonly struct EdgePair
{
	public EdgePair(EdgePoint point0, EdgePoint point1, double distance, double score, double centerDistance,
		int polarity0, int polarity1)
	{
		Point0 = point0;
		Point1 = point1;
		Distance = distance;
		Score = score;
		CenterDistance = centerDistance;
		Polarity0 = polarity0;
		Polarity1 = polarity1;
	}

	public EdgePoint Point0 { get; }

	public EdgePoint Point1 { get; }

	/// <summary>两边缘点在扫描轴上的绝对距离。</summary>
	public double Distance { get; }

	/// <summary>边缘对得分（两边缘梯度幅值的均值）。</summary>
	public double Score { get; }

	/// <summary>边缘对中心在扫描轴上的位置（相对扫描起点，用于第一个/最后一个）。</summary>
	public double CenterDistance { get; }

	/// <summary>边缘 0 极性：1 从黑到白 / 2 从白到黑。</summary>
	public int Polarity0 { get; }

	/// <summary>边缘 1 极性：1 从黑到白 / 2 从白到黑。</summary>
	public int Polarity1 { get; }

	public double MiddleX => (Point0.X + Point1.X) / 2d;

	public double MiddleY => (Point0.Y + Point1.Y) / 2d;
}

/// <summary>一次边缘对趋势分析的完整结果（字段与原厂 EdgePairPosTrendAnalyResult 对齐）。</summary>
internal sealed class EdgePairPosTrendOutcome
{
	/// <summary>逐卡尺边缘 0（未找到时为 0,0，与查找状态 0 对应）。</summary>
	public List<EdgePoint> EdgePoints0 { get; } = new();

	public List<EdgePoint> EdgePoints1 { get; } = new();

	public List<EdgePoint> MiddlePoints { get; } = new();

	public List<int> MiddleStatus { get; } = new();

	public List<float> Scores { get; } = new();

	public List<int> Polarities0 { get; } = new();

	public List<int> Polarities1 { get; } = new();

	public List<float> Distances { get; } = new();

	/// <summary>逐卡尺边缘点查找状态：1 正常，0 该卡尺未找到边缘对。</summary>
	public List<int> SearchStatus { get; } = new();

	public int EdgePairNum { get; set; }

	public int EdgePairPosDetectCount { get; set; }

	public float EdgePairPosMinDistance { get; set; }

	public float EdgePairPosMaxDistance { get; set; }

	public float EdgePairPosAverageDistance { get; set; }

	public EdgePair MinDistPair { get; set; }

	public EdgePair MaxDistPair { get; set; }

	public int SelEdgePairPosCount { get; set; }

	public float SelEdgePairPosMinDistance { get; set; }

	public float SelEdgePairPosMaxDistance { get; set; }

	public float SelEdgePairPosAverageDistance { get; set; }

	public int CaliperCount { get; set; }
}

/// <summary>
/// 边缘对位置趋势分析（原厂 DefectDetection/IMVSEdgePairPosTrendAnalyModu）。
///
/// 行为依据（原厂帮助 Applications/Help/CH/GUID-DE66F05A-3DB8-4BB6-9E10-A731F76D1AFB.html：
/// 「模块原理 / 参数配置 / 模块结果」三节）：
/// 在 ROI 内按卡尺数量分布卡尺，每个卡尺取一个边缘点对（边缘 0 = 首边缘、边缘 1 = 尾边缘），
/// 得到每对的边缘距离；按「边缘类型」在每个卡尺内的候选点对中选一对，再按距离阈值筛出目标点对集，
/// 分别统计全点集与目标点集的最大/最小/平均距离，并输出最大/最小距离对应的点对。
/// 边缘类型语义（帮助原文）：最宽/最窄=间距最大/最小；最强/最弱=边缘对平均梯度最大/最小；
/// 第一个/最后一个=边缘对中心距搜索起点/终点最近；最接近/最不接近=与「理想边缘宽度」差异最小/最大。
/// 距离阈值规则（帮助原文）：低阈值 &lt; 高阈值时取「≥低 且 ≤高」；低阈值 ≥ 高阈值时取「&gt;低 或 &lt;高」。
///
/// 未取证（按语义实现，需实机对照）：
/// - 卡尺在 ROI 内的分布位置（本实现按 (i+0.5)/N 等分，与单边缘趋势分析一致，未见原件公式）；
/// - 同一卡尺内候选点对的构成（本实现：每个边缘 0 配其后最近的边缘 1）；
/// - EdgePairNum 与 EdgePairPosDetectCount 的区分（本实现：前者=输出槽位=卡尺数，后者=找到点对的卡尺数）；
/// - 边缘对得分取两边缘梯度幅值均值；
/// - 高阈值使能的自适应公式（模块层对该开关显式抛 NotSupportedException）；
/// - 模块状态 NG/OK 判据未公开，由执行引擎统一上报。
/// </summary>
internal static class EdgePairPosTrendAnalyAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static HObject ToHImage(ImageData image)
	{
		GCHandle handle = GCHandle.Alloc(image.ImageBuffer, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject himage, "byte", image.Width, image.Height, handle.AddrOfPinnedObject());
			return himage;
		}
		finally
		{
			handle.Free();
		}
	}

	public static EdgePairPosTrendOutcome Run(ImageData image, RoiRectPixels roi, EdgePairPosTrendOptions options)
	{
		if (image?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (image.PixelFormat.BitsPerPixel != 8 || image.ImageBuffer.Length != image.Width * image.Height)
		{
			throw new NotSupportedException(
				$"边缘对位置趋势分析当前只迁移了 Mono8 输入（输入像素格式 {image.PixelFormat}，协议值 {image.DetailedPixelFormat}）");
		}
		if (roi.Width <= 0 || roi.Height <= 0)
		{
			throw new InvalidOperationException($"边缘对位置趋势分析的检测区域尺寸无效：{roi.Width}×{roi.Height}");
		}
		if (options.DetechOrient != 1 && options.DetechOrient != 2)
		{
			throw new InvalidOperationException($"边缘查找方向取值无效：{options.DetechOrient}");
		}
		if (options.FindMode < 1 || options.FindMode > 8)
		{
			throw new InvalidOperationException($"边缘类型取值无效：{options.FindMode}");
		}
		string transition0 = ToTransition(options.Edge0Polarity, "边缘0极性");
		string transition1 = ToTransition(options.Edge1Polarity, "边缘1极性");

		int caliperCount = Math.Clamp(options.CaliperCount, 1, 1000);
		double caliperWidth = Math.Clamp(options.ProjectionLength, 1, 500);
		bool topToBottom = options.DetechOrient == 1;

		double radians = roi.AngleDegrees * Math.PI / 180d;
		double ux = Math.Cos(radians);
		double uy = Math.Sin(radians);
		double vx = -Math.Sin(radians);
		double vy = Math.Cos(radians);
		// 分布轴 = 卡尺排布方向；扫描轴 = 卡尺搜索方向（同时是距离基准方向）。
		double normX = topToBottom ? ux : vx;
		double normY = topToBottom ? uy : vy;
		double dirX = topToBottom ? vx : ux;
		double dirY = topToBottom ? vy : uy;
		double span = topToBottom ? roi.Width : roi.Height;
		double scanLength = topToBottom ? roi.Height : roi.Width;
		if (!(span > 0) || !(scanLength > 0))
		{
			throw new InvalidOperationException("边缘对位置趋势分析的卡尺分布轴或扫描轴长度为 0，请检查 ROI。");
		}
		// 距离基准：扫描起点所在的 ROI 边（从上到下 → 上边；从左到右 → 左边）。
		double baseX = roi.CenterX - dirX * scanLength / 2d;
		double baseY = roi.CenterY - dirY * scanLength / 2d;
		// 剖面方向：HALCON 的 Phi 按「行轴向上」的逆时针角解释，而扫描方向按图像坐标（行向下）给出，
		// 取 phi = -atan2(dirY, dirX) 才能让 transition 的 positive（沿剖面灰度升高）等于扫描方向上的
		// 「从黑到白」。与既有卡尺工具口径一致（LineEdgePairInspAlgorithm.cs:330 的 phi = -(角+90°)）。
		double phi = -Math.Atan2(dirY, dirX);
		double halfLength = Math.Max(0.5, scanLength / 2d);
		double halfWidth = Math.Max(0.5, caliperWidth / 2d);
		double sigma = Math.Max(0.4, options.HalfKernelSize / 2d);
		sigma = Math.Min(sigma, Math.Max(0.4, (scanLength - 1) / 6d));
		double threshold = Math.Max(1, options.EdgeStrength);

		var outcome = new EdgePairPosTrendOutcome { CaliperCount = caliperCount };
		List<double> distances = new List<double>(caliperCount);
		List<EdgePair> foundPairs = new List<EdgePair>(caliperCount);
		using HObject himage = ToHImage(image);
		for (int index = 0; index < caliperCount; index++)
		{
			double offset = (index + 0.5) / caliperCount * span;
			double centerX = roi.CenterX + normX * (offset - span / 2d);
			double centerY = roi.CenterY + normY * (offset - span / 2d);
			HOperatorSet.GenMeasureRectangle2(centerY, centerX, phi, halfLength, halfWidth,
				image.Width, image.Height, "bilinear", out HTuple measure);
			EdgePair pair;
			bool found;
			try
			{
				List<ScanEdge> edges0 = MeasureEdges(himage, measure, sigma, threshold, transition0, baseX, baseY, dirX, dirY);
				List<ScanEdge> edges1 = MeasureEdges(himage, measure, sigma, threshold, transition1, baseX, baseY, dirX, dirY);
				found = TrySelectPair(edges0, edges1, options, out pair);
			}
			finally
			{
				HOperatorSet.CloseMeasure(measure);
				measure.Dispose();
			}

			if (!found)
			{
				outcome.EdgePoints0.Add(new EdgePoint(0, 0));
				outcome.EdgePoints1.Add(new EdgePoint(0, 0));
				outcome.MiddlePoints.Add(new EdgePoint(0, 0));
				outcome.MiddleStatus.Add(0);
				outcome.Scores.Add(0f);
				outcome.Polarities0.Add(0);
				outcome.Polarities1.Add(0);
				outcome.Distances.Add(0f);
				outcome.SearchStatus.Add(0);
				continue;
			}

			outcome.EdgePoints0.Add(pair.Point0);
			outcome.EdgePoints1.Add(pair.Point1);
			if (options.MidPointEnable)
			{
				outcome.MiddlePoints.Add(new EdgePoint((float)pair.MiddleX, (float)pair.MiddleY));
				outcome.MiddleStatus.Add(1);
			}
			else
			{
				outcome.MiddlePoints.Add(new EdgePoint(0, 0));
				outcome.MiddleStatus.Add(0);
			}
			outcome.Scores.Add((float)pair.Score);
			outcome.Polarities0.Add(pair.Polarity0);
			outcome.Polarities1.Add(pair.Polarity1);
			outcome.Distances.Add((float)pair.Distance);
			outcome.SearchStatus.Add(1);
			distances.Add(pair.Distance);
			foundPairs.Add(pair);
		}

		outcome.EdgePairNum = caliperCount;
		outcome.EdgePairPosDetectCount = foundPairs.Count;
		if (foundPairs.Count > 0)
		{
			ComputeStats(foundPairs, out double min, out double max, out double average,
				out EdgePair minPair, out EdgePair maxPair);
			outcome.EdgePairPosMinDistance = (float)min;
			outcome.EdgePairPosMaxDistance = (float)max;
			outcome.EdgePairPosAverageDistance = (float)average;
			outcome.MinDistPair = minPair;
			outcome.MaxDistPair = maxPair;

			var selected = new List<double>(foundPairs.Count);
			foreach (EdgePair pair in foundPairs)
			{
				bool keep = options.DistLow < options.DistHigh
					? pair.Distance >= options.DistLow && pair.Distance <= options.DistHigh
					: pair.Distance > options.DistLow || pair.Distance < options.DistHigh;
				if (keep)
				{
					selected.Add(pair.Distance);
				}
			}
			outcome.SelEdgePairPosCount = selected.Count;
			if (selected.Count > 0)
			{
				double sum = 0;
				double selMin = selected[0];
				double selMax = selected[0];
				foreach (double distance in selected)
				{
					sum += distance;
					selMin = Math.Min(selMin, distance);
					selMax = Math.Max(selMax, distance);
				}
				outcome.SelEdgePairPosMinDistance = (float)selMin;
				outcome.SelEdgePairPosMaxDistance = (float)selMax;
				outcome.SelEdgePairPosAverageDistance = (float)(sum / selected.Count);
			}
		}
		return outcome;
	}

	/// <summary>沿扫描轴的单个边缘点（振幅带符号：正=沿扫描方向变亮，即从黑到白）。</summary>
	private readonly struct ScanEdge
	{
		public ScanEdge(double distance, double x, double y, double amplitude)
		{
			Distance = distance;
			X = x;
			Y = y;
			Amplitude = amplitude;
		}

		public double Distance { get; }

		public double X { get; }

		public double Y { get; }

		public double Amplitude { get; }

		/// <summary>1 从黑到白 / 2 从白到黑（振幅符号即梯度方向）。</summary>
		public int Polarity => Amplitude >= 0 ? 1 : 2;
	}

	/// <summary>按指定极性的 transition 扫描一个卡尺内的全部边缘点，按扫描方向距离升序返回。</summary>
	private static List<ScanEdge> MeasureEdges(HObject himage, HTuple measure, double sigma, double threshold,
		string transition, double baseX, double baseY, double dirX, double dirY)
	{
		HOperatorSet.MeasurePos(himage, measure, sigma, threshold, transition, "all",
			out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple profileDistances);
		try
		{
			int count = rows.Length;
			// 空 HTuple 的 DArr 会抛 HTupleAccessException，无边缘时按 0 条处理。
			if (count == 0)
			{
				return new List<ScanEdge>();
			}
			double[] rowArray = rows.DArr;
			double[] columnArray = columns.DArr;
			double[] amplitudeArray = amplitudes.DArr;
			var edges = new List<ScanEdge>(count);
			for (int at = 0; at < count; at++)
			{
				double distance = (columnArray[at] - baseX) * dirX + (rowArray[at] - baseY) * dirY;
				edges.Add(new ScanEdge(distance, columnArray[at], rowArray[at], amplitudeArray[at]));
			}
			edges.Sort((left, right) => left.Distance.CompareTo(right.Distance));
			return edges;
		}
		finally
		{
			rows.Dispose();
			columns.Dispose();
			amplitudes.Dispose();
			profileDistances.Dispose();
		}
	}

	/// <summary>
	/// 在一个卡尺内选出一个边缘点对：边缘 1 取边缘 0 之后最近的一条，再按「边缘类型」在候选点对中择优。
	/// </summary>
	private static bool TrySelectPair(List<ScanEdge> edges0, List<ScanEdge> edges1,
		EdgePairPosTrendOptions options, out EdgePair selected)
	{
		selected = default;
		var candidates = new List<EdgePair>();
		foreach (ScanEdge edge0 in edges0)
		{
			ScanEdge? next = null;
			foreach (ScanEdge edge1 in edges1)
			{
				if (edge1.Distance <= edge0.Distance)
				{
					continue;
				}
				if (next == null || edge1.Distance < next.Value.Distance)
				{
					next = edge1;
				}
			}
			if (next == null)
			{
				continue;
			}
			double distance = next.Value.Distance - edge0.Distance;
			// 振幅带符号：梯度幅值取绝对值再平均，否则一升一降的两条边缘会互相抵成 0。
			double score = (Math.Abs(edge0.Amplitude) + Math.Abs(next.Value.Amplitude)) / 2d;
			double center = (edge0.Distance + next.Value.Distance) / 2d;
			candidates.Add(new EdgePair(
				new EdgePoint((float)edge0.X, (float)edge0.Y),
				new EdgePoint((float)next.Value.X, (float)next.Value.Y),
				distance, score, center, edge0.Polarity, next.Value.Polarity));
		}
		if (candidates.Count == 0)
		{
			return false;
		}

		EdgePair best = candidates[0];
		double bestKey = SelectionKey(best, options);
		for (int at = 1; at < candidates.Count; at++)
		{
			double key = SelectionKey(candidates[at], options);
			if (key < bestKey)
			{
				best = candidates[at];
				bestKey = key;
			}
		}
		selected = best;
		return true;
	}

	/// <summary>「边缘类型」排序键：取最小者为选中点对（最强/最宽/最后一个等以负号翻转）。</summary>
	private static double SelectionKey(EdgePair pair, EdgePairPosTrendOptions options)
	{
		return options.FindMode switch
		{
			1 => -pair.Distance,
			2 => pair.Distance,
			3 => -pair.Score,
			4 => pair.Score,
			5 => pair.CenterDistance,
			6 => -pair.CenterDistance,
			7 => Math.Abs(pair.Distance - options.IdeaWid),
			8 => -Math.Abs(pair.Distance - options.IdeaWid),
			_ => throw new InvalidOperationException($"边缘类型取值无效：{options.FindMode}")
		};
	}

	private static string ToTransition(int polarity, string name)
	{
		return polarity switch
		{
			1 => "positive",
			2 => "negative",
			3 => "all",
			_ => throw new InvalidOperationException($"{name}取值无效：{polarity}")
		};
	}

	private static void ComputeStats(List<EdgePair> pairs,
		out double min, out double max, out double average,
		out EdgePair minPair, out EdgePair maxPair)
	{
		min = pairs[0].Distance;
		max = pairs[0].Distance;
		minPair = pairs[0];
		maxPair = pairs[0];
		double sum = 0;
		foreach (EdgePair pair in pairs)
		{
			sum += pair.Distance;
			if (pair.Distance < min)
			{
				min = pair.Distance;
				minPair = pair;
			}
			if (pair.Distance > max)
			{
				max = pair.Distance;
				maxPair = pair;
			}
		}
		average = sum / pairs.Count;
	}
}
