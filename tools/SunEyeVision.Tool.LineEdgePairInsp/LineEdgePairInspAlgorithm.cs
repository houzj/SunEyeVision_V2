using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.LineEdgePairInsp;

/// <summary>图像平面上的点（像素中心口径，X=列、Y=行）。</summary>
internal readonly struct Point2D
{
	public Point2D(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }

	public double Y { get; }
}

/// <summary>直线段（原厂 Line 端口口径：起点 + 终点）。</summary>
internal readonly struct LineSegment
{
	public LineSegment(double startX, double startY, double endX, double endY)
	{
		StartX = startX;
		StartY = startY;
		EndX = endX;
		EndY = endY;
	}

	public double StartX { get; }

	public double StartY { get; }

	public double EndX { get; }

	public double EndY { get; }

	public double Length => Math.Sqrt((EndX - StartX) * (EndX - StartX) + (EndY - StartY) * (EndY - StartY));

	public double AngleDeg => Math.Atan2(EndY - StartY, EndX - StartX) * 180d / Math.PI;
}

/// <summary>矩形 ROI（像素中心、像素宽高、角度按原厂口径顺时针为正）。</summary>
internal readonly struct RoiBox
{
	public RoiBox(double centerX, double centerY, double width, double height, double angleDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDeg = angleDeg;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double Width { get; }

	public double Height { get; }

	public double AngleDeg { get; }
}

/// <summary>参数快照（键与原厂 IMVSLineEdgePairInspModuAlgorithm.xml 一致）。</summary>
internal sealed class LineEdgePairInspOptions
{
	public int FindMode;         // 1 最宽边缘对 / 2 最接近边缘对 / 3 最强最接近边缘对
	public int Edge0Polarity;    // 1 黑到白 / 2 白到黑 / 3 任意
	public int Edge1Polarity;
	public int HalfKernelSize;
	public int EdgeStrength;
	public int CaliperHeight;
	public int CaliperWidth;
	public int IdeaWidth;        // 理想宽度
	public int RoughMinDis;      // 宽度合格范围下限
	public int RoughMaxDis;      // 宽度合格范围上限
	public bool SizeEnable;
	public int RoughMinSize;
	public bool AreaEnable;
	public int RoughMinArea;
	public int CaliperNum;       // LineCaliperNum
	public int FitRejectNum;
	public int FitRejectDist;
	public int AngleTol;         // 容忍角度
	public int TrackDistTol;     // 追踪容忍角度（像素）
}

/// <summary>单个卡尺（宽=沿轨迹，高=剖面搜索长度）。</summary>
internal readonly struct CaliperPlacement
{
	public CaliperPlacement(double centerX, double centerY, double angleDeg, double width, double height)
	{
		CenterX = centerX;
		CenterY = centerY;
		AngleDeg = angleDeg;
		Width = width;
		Height = height;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double AngleDeg { get; }

	public double Width { get; }

	public double Height { get; }
}

/// <summary>单个卡尺上的边缘对（V 为沿剖面、相对卡尺中心的带符号偏移）。</summary>
internal sealed class PairHit
{
	public int CaliperIndex;
	public bool Has0;
	public double X0;
	public double Y0;
	public double V0;
	public double A0;
	public bool Has1;
	public double X1;
	public double Y1;
	public double V1;
	public double A1;

	public bool HasPair => Has0 && Has1;

	public double Width => Math.Abs(V1 - V0);

	public int Polarity0 => A0 >= 0 ? 1 : 2;

	public int Polarity1 => A1 >= 0 ? 1 : 2;
}

/// <summary>一段缺陷（连续卡尺聚合）。缺陷类型 6 位置偏移 / 8 断裂 / 9 阶梯差。</summary>
internal sealed class DefectRun
{
	public int CaliperStart;
	public int CaliperEnd;
	public int DefectType;
	public double CenterX;
	public double CenterY;
	public double Width;
	public double Height;
	public double AngleDeg;
	public double Length;
	public double Area;
}

/// <summary>宽度统计（对应原厂 DefectGeneralInfo / DefectGeneralInfos）。</summary>
internal sealed class WidthStatistics
{
	public bool HasData;
	public double MinWidth;
	public double MaxWidth;
	public double AverageWidth;
	public double ApproximateArea;
	public PairHit MinHit;
	public PairHit MaxHit;
	public int MinStatus;
	public int MaxStatus;
}

/// <summary>一次执行的完整结果。</summary>
internal sealed class LineEdgePairInspResultData
{
	public List<CaliperPlacement> Calipers = new List<CaliperPlacement>();
	public List<PairHit> Pairs = new List<PairHit>();
	public List<int> Edge0Status = new List<int>();
	public List<int> Edge1Status = new List<int>();
	public List<DefectRun> Flaws = new List<DefectRun>();
	public WidthStatistics Statistics = new WidthStatistics();
	public LineSegment StandardLine;
	public RoiBox DetectRoi;
}

/// <summary>
/// 直线对缺陷检测（原厂 DefectDetection/IMVSLineEdgePairInspModu）。
///
/// 行为依据（原厂帮助 Applications/Help/CH/GUID-F9F0D400-554B-4392-A9CD-71161AE8A5F3.html）：
/// 边缘查找类型＝最宽边缘对 / 最接近边缘对（与理想宽度最接近）/ 最强最接近边缘对；
/// 宽度合格范围 [RoughMinDis, RoughMaxDis] 内合格、超出即缺陷；缺陷尺寸＝沿轨迹长度、缺陷面积＝缺陷框面积；
/// 缺陷类型 6 边缘位置偏移 / 8 边缘断裂 / 9 边缘阶梯差（MVD_AlgoParamDefine.h:441-445；
/// 帮助明确本模块「缺陷类型」只列 6/8/9）。卡尺几何沿用仓内已验证的 CaliperMeasure 口径
/// （剖面沿 phi、length1=搜索半长、length2=沿轨迹半宽，phi = -(轨迹角+90°)）。
/// </summary>
internal static class LineEdgePairInspAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;
	private const int DefectTypeOffset = 6;
	private const int DefectTypeCrack = 8;
	private const int DefectTypeStep = 9;

	public static LineEdgePairInspResultData Run(ImageData image, LineSegment? standardLine1, LineSegment? standardLine2,
		RoiBox? roi, LineEdgePairInspOptions options, Func<double, double, bool> isBlindArea = null)
	{
		if (image?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"直线对缺陷检测当前只迁移了 Mono8 输入（输入像素格式 {image.DetailedPixelFormat}）");
		}

		LineSegment trajectory = standardLine1 ?? RoiToLine(roi);
		UnitDirection(trajectory, out double directionX, out double directionY, out double length);
		if (length < 1d)
		{
			throw new InvalidOperationException("直线对缺陷检测的检测轨迹长度为 0，请检查输入直线或 ROI");
		}

		double angleDeg = Math.Atan2(directionY, directionX) * 180d / Math.PI;
		int caliperCount = Math.Clamp(options.CaliperNum, 2, 1000);
		double caliperWidth = Math.Clamp(options.CaliperWidth, 1, 500);
		double caliperHeight = Math.Clamp(options.CaliperHeight, 3, 1500);
		List<CaliperPlacement> calipers = BuildCalipers(trajectory, directionX, directionY, length, angleDeg,
			caliperCount, caliperWidth, caliperHeight);

		HObject gray = ToHImage(image);
		List<PairHit> pairs = new List<PairHit>(calipers.Count);
		try
		{
			for (int index = 0; index < calipers.Count; index++)
			{
				pairs.Add(MeasureCaliper(gray, image.Width, image.Height, calipers[index], index, options));
			}
		}
		finally
		{
			gray.Dispose();
		}

		LineSegment line0;
		LineSegment line1;
		if (standardLine1.HasValue && standardLine2.HasValue)
		{
			line0 = standardLine1.Value;
			line1 = standardLine2.Value;
		}
		else
		{
			line0 = FitLine(pairs, true, options.FitRejectNum, options.FitRejectDist, trajectory);
			line1 = FitLine(pairs, false, options.FitRejectNum, options.FitRejectDist, trajectory);
		}

		// 容忍角度：两条拟合边缘直线相对轨迹方向的最大夹角，超过即视为阶梯差（缺陷类型 9）。
		double tilt = Math.Max(AngleDifference(line0.AngleDeg, trajectory.AngleDeg),
			AngleDifference(line1.AngleDeg, trajectory.AngleDeg));
		bool stepMode = tilt > options.AngleTol;

		NormalOf(trajectory, out double normalX, out double normalY);

		List<int> edge0Status = new List<int>(pairs.Count);
		List<int> edge1Status = new List<int>(pairs.Count);
		int[] category = new int[pairs.Count];
		for (int index = 0; index < pairs.Count; index++)
		{
			PairHit pair = pairs[index];
			// 轮廓点状态（原厂帮助：1 符合要求 / 0 不符合要求）：找到且落在剔除阈值内才计入拟合。
			double fitThreshold = Math.Max(1, options.FitRejectDist);
			edge0Status.Add(pair.Has0 && DistanceToLine(line0, pair.X0, pair.Y0) <= fitThreshold ? 1 : 0);
			edge1Status.Add(pair.Has1 && DistanceToLine(line1, pair.X1, pair.Y1) <= fitThreshold ? 1 : 0);

			if (!pair.HasPair)
			{
				// 边缘对缺失即断裂缺陷（8）；只找到一条视作该侧断裂，同样记 8。
				category[index] = DefectTypeCrack;
				continue;
			}
			double width = pair.Width;
			int type = 0;
			if (width < options.RoughMinDis || width > options.RoughMaxDis)
			{
				// 宽度超出合格范围：判据为相邻卡尺宽度突变量是否超过缺陷距离阈值 → 阶梯差（9），否则位置偏移（6）。
				double neighbourDelta = NeighbourWidthDelta(pairs, index, width);
				bool abrupt = !double.IsNaN(neighbourDelta) && neighbourDelta > options.RoughMinDis;
				type = stepMode || abrupt ? DefectTypeStep : DefectTypeOffset;
			}
			category[index] = type;
		}

		WidthStatistics statistics = ComputeStatistics(pairs, options, category, calipers);
		List<DefectRun> runs = BuildRuns(category, calipers, pairs, trajectory, normalX, normalY,
			caliperHeight, caliperWidth, options);
		List<DefectRun> flaws = FilterRuns(runs, options);
		if (isBlindArea != null)
		{
			// 屏蔽区“不进行检测”：缺陷中心落在屏蔽多边形内的缺陷不输出。
			flaws.RemoveAll(flaw => isBlindArea(flaw.CenterX, flaw.CenterY));
		}

		return new LineEdgePairInspResultData
		{
			Calipers = calipers,
			Pairs = pairs,
			Edge0Status = edge0Status,
			Edge1Status = edge1Status,
			Flaws = flaws,
			Statistics = statistics,
			StandardLine = trajectory,
			DetectRoi = roi ?? BoundingRoi(calipers)
		};
	}

	private static List<CaliperPlacement> BuildCalipers(LineSegment trajectory, double directionX, double directionY,
		double length, double angleDeg, int count, double width, double height)
	{
		List<CaliperPlacement> calipers = new List<CaliperPlacement>(count);
		double usable = Math.Max(0d, length - width);
		for (int index = 0; index < count; index++)
		{
			double along = count == 1 ? length / 2d : width / 2d + usable * index / (count - 1);
			calipers.Add(new CaliperPlacement(trajectory.StartX + directionX * along, trajectory.StartY + directionY * along,
				angleDeg, width, height));
		}
		return calipers;
	}

	private static PairHit MeasureCaliper(HObject gray, int imageWidth, int imageHeight,
		CaliperPlacement caliper, int index, LineEdgePairInspOptions options)
	{
		double threshold = Math.Clamp(options.EdgeStrength, 1, 255);
		double phi = -(caliper.AngleDeg + 90d) * Math.PI / 180d;
		double sigma = Math.Clamp(Math.Max(0.4, options.HalfKernelSize), 0.4, Math.Max(0.4, (caliper.Height - 1) / 6d));

		PairHit hit = new PairHit { CaliperIndex = index };
		HOperatorSet.GenMeasureRectangle2(caliper.CenterY, caliper.CenterX, phi,
			caliper.Height / 2d, caliper.Width / 2d, imageWidth, imageHeight, "bilinear", out HTuple measure);
		try
		{
			List<EdgeCandidate> edges0 = Measure(gray, measure, sigma, threshold, options.Edge0Polarity);
			List<EdgeCandidate> edges1 = Measure(gray, measure, sigma, threshold, options.Edge1Polarity);
			ResolveOffsets(edges0, caliper);
			ResolveOffsets(edges1, caliper);
			if (edges0.Count == 0 || edges1.Count == 0)
			{
				return hit;
			}
			EdgeCandidate? best0 = null;
			EdgeCandidate? best1 = null;
			double bestScore = double.MaxValue;
			double bestWidth = double.MinValue;
			foreach (EdgeCandidate first in edges0)
			{
				foreach (EdgeCandidate second in edges1)
				{
					if (second.Offset <= first.Offset)
					{
						continue;
					}
					double width = second.Offset - first.Offset;
					bool take;
					switch (options.FindMode)
					{
						case 1:
							take = width > bestWidth;
							break;
						case 2:
							take = Math.Abs(width - options.IdeaWidth) < bestScore;
							break;
						case 3:
							double score = Math.Abs(width - options.IdeaWidth);
							take = score < bestScore - 0.5
								|| (Math.Abs(score - bestScore) <= 0.5
									&& Math.Abs(first.Amplitude) + Math.Abs(second.Amplitude) > Strength(best0, best1));
							break;
						default:
							throw new NotSupportedException(
								$"边缘查找类型 {options.FindMode} 不受支持（原厂 1 最宽 / 2 最接近 / 3 最强最接近）");
					}
					if (take)
					{
						best0 = first;
						best1 = second;
						bestScore = Math.Abs(width - options.IdeaWidth);
						bestWidth = width;
					}
				}
			}
			if (!best0.HasValue || !best1.HasValue)
			{
				return hit;
			}
			hit.Has0 = true;
			hit.X0 = best0.Value.X;
			hit.Y0 = best0.Value.Y;
			hit.V0 = best0.Value.Offset;
			hit.A0 = best0.Value.Amplitude;
			hit.Has1 = true;
			hit.X1 = best1.Value.X;
			hit.Y1 = best1.Value.Y;
			hit.V1 = best1.Value.Offset;
			hit.A1 = best1.Value.Amplitude;
			return hit;
		}
		finally
		{
			HOperatorSet.CloseMeasure(measure);
			measure.Dispose();
		}
	}

	private static double Strength(EdgeCandidate? first, EdgeCandidate? second)
	{
		double strength = 0;
		if (first.HasValue)
		{
			strength += Math.Abs(first.Value.Amplitude);
		}
		if (second.HasValue)
		{
			strength += Math.Abs(second.Value.Amplitude);
		}
		return strength;
	}

	private readonly struct EdgeCandidate
	{
		public EdgeCandidate(double x, double y, double offset, double amplitude)
		{
			X = x;
			Y = y;
			Offset = offset;
			Amplitude = amplitude;
		}

		public double X { get; }

		public double Y { get; }

		public double Offset { get; }

		public double Amplitude { get; }
	}

	private static List<EdgeCandidate> Measure(HObject gray, HTuple measure, double sigma, double threshold, int polarity)
	{
		string transition = polarity switch
		{
			1 => "positive",
			2 => "negative",
			3 => "all",
			_ => throw new NotSupportedException($"边缘极性 {polarity} 不受支持（原厂 1 黑到白 / 2 白到黑 / 3 任意）")
		};
		HOperatorSet.MeasurePos(gray, measure, sigma, threshold, transition, "all",
			out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple distances);
		using (rows)
		using (columns)
		using (amplitudes)
		using (distances)
		{
			List<EdgeCandidate> edges = new List<EdgeCandidate>(rows.Length);
			// 无边缘时 MeasurePos 返回 HTupleVoid，其 DArr 会抛 HTupleAccessException，按 0 条候选处理。
			if (rows.Length == 0)
			{
				return edges;
			}
			double[] rowArray = rows.DArr;
			double[] columnArray = columns.DArr;
			double[] amplitudeArray = amplitudes.DArr;
			for (int at = 0; at < rows.Length; at++)
			{
				edges.Add(new EdgeCandidate(columnArray[at], rowArray[at], 0, amplitudeArray[at]));
			}
			return edges;
		}
	}

	/// <summary>把候选边缘的绝对坐标换算成沿剖面、相对卡尺中心的带符号偏移，并按剖面位置排序。</summary>
	private static void ResolveOffsets(List<EdgeCandidate> edges, CaliperPlacement caliper)
	{
		double radians = caliper.AngleDeg * Math.PI / 180d;
		double normalX = -Math.Sin(radians);
		double normalY = Math.Cos(radians);
		for (int at = 0; at < edges.Count; at++)
		{
			EdgeCandidate edge = edges[at];
			double offset = (edge.X - caliper.CenterX) * normalX + (edge.Y - caliper.CenterY) * normalY;
			edges[at] = new EdgeCandidate(edge.X, edge.Y, offset, edge.Amplitude);
		}
		edges.Sort((first, second) => first.Offset.CompareTo(second.Offset));
	}

	/// <summary>
	/// 相邻卡尺宽度突变量：取两侧相邻卡尺中与当前宽度差值的较大者。
	/// 只比单侧会让同一段连续异常内的卡尺各自比到不同的邻居，把一段缺陷拆成两段且类型不一致。
	/// </summary>
	private static double NeighbourWidthDelta(List<PairHit> pairs, int index, double width)
	{
		double delta = 0;
		bool found = false;
		if (index > 0 && pairs[index - 1].HasPair)
		{
			delta = Math.Max(delta, Math.Abs(width - pairs[index - 1].Width));
			found = true;
		}
		if (index + 1 < pairs.Count && pairs[index + 1].HasPair)
		{
			delta = Math.Max(delta, Math.Abs(width - pairs[index + 1].Width));
			found = true;
		}
		return found ? delta : double.NaN;
	}

	private static WidthStatistics ComputeStatistics(List<PairHit> pairs, LineEdgePairInspOptions options,
		int[] category, List<CaliperPlacement> calipers)
	{
		WidthStatistics statistics = new WidthStatistics();
		double sum = 0;
		int count = 0;
		foreach (PairHit pair in pairs)
		{
			if (!pair.HasPair)
			{
				continue;
			}
			double width = pair.Width;
			if (!statistics.HasData)
			{
				statistics.HasData = true;
				statistics.MinWidth = width;
				statistics.MaxWidth = width;
				statistics.MinHit = pair;
				statistics.MaxHit = pair;
			}
			else
			{
				if (width < statistics.MinWidth)
				{
					statistics.MinWidth = width;
					statistics.MinHit = pair;
				}
				if (width > statistics.MaxWidth)
				{
					statistics.MaxWidth = width;
					statistics.MaxHit = pair;
				}
			}
			sum += width;
			count++;
		}
		if (count > 0)
		{
			statistics.AverageWidth = sum / count;
		}
		statistics.MinStatus = statistics.MinHit == null ? 0 : category[statistics.MinHit.CaliperIndex] == 0 ? 1 : 0;
		statistics.MaxStatus = statistics.MaxHit == null ? 0 : category[statistics.MaxHit.CaliperIndex] == 0 ? 1 : 0;

		// 近似面积（帮助：「直线对之间生成的最小/最大宽度间距……近似面积总和」）：
		// 按每个缺陷卡尺贡献的宽度/断裂范围 × 相邻卡尺间距累加，未出现缺陷时为 0。
		double area = 0;
		for (int index = 0; index < pairs.Count; index++)
		{
			if (category[index] == 0)
			{
				continue;
			}
			double spacing = Spacing(calipers, index);
			PairHit pair = pairs[index];
			if (!pair.HasPair)
			{
				area += calipers[index].Height * spacing;
				continue;
			}
			double deviation = 0;
			if (pair.Width < options.RoughMinDis)
			{
				deviation = options.RoughMinDis - pair.Width;
			}
			else if (pair.Width > options.RoughMaxDis)
			{
				deviation = pair.Width - options.RoughMaxDis;
			}
			area += deviation * spacing;
		}
		statistics.ApproximateArea = area;
		return statistics;
	}

	private static double Spacing(List<CaliperPlacement> calipers, int index)
	{
		if (index > 0)
		{
			return Distance(calipers[index], calipers[index - 1]);
		}
		if (index + 1 < calipers.Count)
		{
			return Distance(calipers[index], calipers[index + 1]);
		}
		return 0;
	}

	private static double Distance(CaliperPlacement first, CaliperPlacement second)
	{
		double dx = first.CenterX - second.CenterX;
		double dy = first.CenterY - second.CenterY;
		return Math.Sqrt(dx * dx + dy * dy);
	}

	private static List<DefectRun> BuildRuns(int[] category, List<CaliperPlacement> calipers, List<PairHit> pairs,
		LineSegment reference, double normalX, double normalY, double caliperHeight, double caliperWidth,
		LineEdgePairInspOptions options)
	{
		UnitDirection(reference, out double directionX, out double directionY, out _);
		List<DefectRun> runs = new List<DefectRun>();
		int at = 0;
		while (at < category.Length)
		{
			if (category[at] == 0)
			{
				at++;
				continue;
			}
			int start = at;
			int end = at;
			int next = at + 1;
			while (next < category.Length)
			{
				if (category[next] == category[start])
				{
					end = next;
					next++;
					continue;
				}
				// 追踪容忍角度＝边缘追踪允许偏移的最大像素。
				if (Distance(calipers[next], calipers[end]) <= options.TrackDistTol)
				{
					next++;
					continue;
				}
				break;
			}
			runs.Add(BuildRun(start, end, category[start], pairs, reference, directionX, directionY,
				normalX, normalY, caliperHeight, caliperWidth));
			at = end + 1;
		}
		return runs;
	}

	private static DefectRun BuildRun(int start, int end, int type, List<PairHit> pairs, LineSegment reference,
		double directionX, double directionY, double normalX, double normalY, double caliperHeight, double caliperWidth)
	{
		double uMin = double.MaxValue;
		double uMax = double.MinValue;
		double vMin = double.MaxValue;
		double vMax = double.MinValue;

		if (type == DefectTypeCrack)
		{
			for (int index = start; index <= end; index++)
			{
				PairHit pair = pairs[index];
				AddPoint(pair.Has0 ? pair.X0 : pair.X1, pair.Has0 ? pair.Y0 : pair.Y1, reference,
					directionX, directionY, normalX, normalY, caliperWidth, ref uMin, ref uMax, ref vMin, ref vMax);
			}
			vMin = Math.Min(vMin, -caliperHeight / 2d);
			vMax = Math.Max(vMax, caliperHeight / 2d);
		}
		else
		{
			for (int index = start; index <= end; index++)
			{
				PairHit pair = pairs[index];
				if (!pair.HasPair)
				{
					continue;
				}
				AddPoint(pair.X0, pair.Y0, reference, directionX, directionY, normalX, normalY, 0,
					ref uMin, ref uMax, ref vMin, ref vMax);
				AddPoint(pair.X1, pair.Y1, reference, directionX, directionY, normalX, normalY, 0,
					ref uMin, ref uMax, ref vMin, ref vMax);
			}
		}
		if (uMin > uMax)
		{
			return null;
		}

		double uMid = (uMin + uMax) / 2d;
		double vMid = (vMin + vMax) / 2d;
		double width = Math.Max(uMax - uMin, 1e-6);
		double height = Math.Max(vMax - vMin, 1e-6);
		double angle = Math.Atan2(directionY, directionX) * 180d / Math.PI;
		return new DefectRun
		{
			CaliperStart = start,
			CaliperEnd = end,
			DefectType = type,
			CenterX = reference.StartX + directionX * uMid + normalX * vMid,
			CenterY = reference.StartY + directionY * uMid + normalY * vMid,
			Width = width,
			Height = height,
			AngleDeg = NormalizeBoxAngle(angle),
			Length = width,
			Area = width * height
		};
	}

	private static void AddPoint(double x, double y, LineSegment reference, double directionX, double directionY,
		double normalX, double normalY, double uPadding, ref double uMin, ref double uMax, ref double vMin, ref double vMax)
	{
		double u = (x - reference.StartX) * directionX + (y - reference.StartY) * directionY;
		double v = (x - reference.StartX) * normalX + (y - reference.StartY) * normalY;
		uMin = Math.Min(uMin, u - uPadding);
		uMax = Math.Max(uMax, u + uPadding);
		vMin = Math.Min(vMin, v);
		vMax = Math.Max(vMax, v);
	}

	private static List<DefectRun> FilterRuns(List<DefectRun> runs, LineEdgePairInspOptions options)
	{
		List<DefectRun> kept = new List<DefectRun>(runs.Count);
		foreach (DefectRun run in runs)
		{
			if (run == null)
			{
				continue;
			}
			if (options.SizeEnable && run.Length < options.RoughMinSize)
			{
				continue;
			}
			if (options.AreaEnable && run.Area < options.RoughMinArea)
			{
				continue;
			}
			kept.Add(run);
		}
		return kept;
	}

	private static LineSegment FitLine(List<PairHit> pairs, bool first, int rejectNum, int rejectDist, LineSegment fallback)
	{
		List<Point2D> points = new List<Point2D>(pairs.Count);
		foreach (PairHit pair in pairs)
		{
			bool has = first ? pair.Has0 : pair.Has1;
			if (!has)
			{
				continue;
			}
			points.Add(new Point2D(first ? pair.X0 : pair.X1, first ? pair.Y0 : pair.Y1));
		}
		if (points.Count < 2)
		{
			return fallback;
		}

		int removals = Math.Clamp(rejectNum, 0, Math.Max(0, points.Count - 2));
		double threshold = Math.Max(1, rejectDist);
		double centerX = 0;
		double centerY = 0;
		double angle = 0;
		for (int round = 0; round <= removals; round++)
		{
			TotalLeastSquares(points, out centerX, out centerY, out angle);
			if (round == removals || points.Count <= 2)
			{
				break;
			}
			double normalX = -Math.Sin(angle);
			double normalY = Math.Cos(angle);
			int worst = -1;
			double worstDistance = 0;
			for (int at = 0; at < points.Count; at++)
			{
				double distance = Math.Abs((points[at].X - centerX) * normalX + (points[at].Y - centerY) * normalY);
				if (distance > worstDistance)
				{
					worstDistance = distance;
					worst = at;
				}
			}
			if (worst < 0 || worstDistance <= threshold)
			{
				break;
			}
			points.RemoveAt(worst);
			if (points.Count < 2)
			{
				return fallback;
			}
		}

		double directionX = Math.Cos(angle);
		double directionY = Math.Sin(angle);
		double halfLength = Math.Max(fallback.Length, 1d) / 2d;
		return new LineSegment(centerX - directionX * halfLength, centerY - directionY * halfLength,
			centerX + directionX * halfLength, centerY + directionY * halfLength);
	}

	private static void TotalLeastSquares(List<Point2D> points, out double centerX, out double centerY, out double angle)
	{
		double sumX = 0;
		double sumY = 0;
		foreach (Point2D point in points)
		{
			sumX += point.X;
			sumY += point.Y;
		}
		centerX = sumX / points.Count;
		centerY = sumY / points.Count;
		double sxx = 0;
		double sxy = 0;
		double syy = 0;
		foreach (Point2D point in points)
		{
			double dx = point.X - centerX;
			double dy = point.Y - centerY;
			sxx += dx * dx;
			sxy += dx * dy;
			syy += dy * dy;
		}
		angle = 0.5 * Math.Atan2(2 * sxy, sxx - syy);
	}

	private static double DistanceToLine(LineSegment line, double x, double y)
	{
		double directionX = line.EndX - line.StartX;
		double directionY = line.EndY - line.StartY;
		double length = Math.Sqrt(directionX * directionX + directionY * directionY);
		if (length <= 0)
		{
			return double.MaxValue;
		}
		return Math.Abs((x - line.StartX) * (-directionY / length) + (y - line.StartY) * (directionX / length));
	}

	private static double AngleDifference(double first, double second)
	{
		double difference = Math.Abs(first - second) % 180d;
		return difference > 90d ? 180d - difference : difference;
	}

	private static LineSegment RoiToLine(RoiBox? roi)
	{
		if (!roi.HasValue)
		{
			throw new InvalidOperationException(
				"直线对缺陷检测未启用标准输入时必须连接矩形 ROI（InputROI：roicenterx/roicentery/roiwidth/roiheight/roiangle）");
		}
		RoiBox box = roi.Value;
		double radians = box.AngleDeg * Math.PI / 180d;
		double halfWidth = box.Width / 2d;
		double directionX = Math.Cos(radians);
		double directionY = Math.Sin(radians);
		return new LineSegment(box.CenterX - directionX * halfWidth, box.CenterY - directionY * halfWidth,
			box.CenterX + directionX * halfWidth, box.CenterY + directionY * halfWidth);
	}

	private static void UnitDirection(LineSegment line, out double directionX, out double directionY, out double length)
	{
		directionX = line.EndX - line.StartX;
		directionY = line.EndY - line.StartY;
		length = Math.Sqrt(directionX * directionX + directionY * directionY);
		if (length > 0)
		{
			directionX /= length;
			directionY /= length;
		}
	}

	private static void NormalOf(LineSegment line, out double normalX, out double normalY)
	{
		double radians = Math.Atan2(line.EndY - line.StartY, line.EndX - line.StartX);
		normalX = -Math.Sin(radians);
		normalY = Math.Cos(radians);
	}

	private static double NormalizeBoxAngle(double angleDeg)
	{
		double angle = angleDeg % 180d;
		if (angle < 0)
		{
			angle += 180d;
		}
		return angle;
	}

	private static RoiBox BoundingRoi(List<CaliperPlacement> calipers)
	{
		double minX = double.MaxValue;
		double maxX = double.MinValue;
		double minY = double.MaxValue;
		double maxY = double.MinValue;
		foreach (CaliperPlacement caliper in calipers)
		{
			double halfWidth = caliper.Width / 2d;
			double halfHeight = caliper.Height / 2d;
			double radians = caliper.AngleDeg * Math.PI / 180d;
			double cos = Math.Abs(Math.Cos(radians)) * halfWidth + Math.Abs(Math.Sin(radians)) * halfHeight;
			double sin = Math.Abs(Math.Sin(radians)) * halfWidth + Math.Abs(Math.Cos(radians)) * halfHeight;
			minX = Math.Min(minX, caliper.CenterX - cos);
			maxX = Math.Max(maxX, caliper.CenterX + cos);
			minY = Math.Min(minY, caliper.CenterY - sin);
			maxY = Math.Max(maxY, caliper.CenterY + sin);
		}
		return new RoiBox((minX + maxX) / 2d, (minY + maxY) / 2d, maxX - minX, maxY - minY, 0);
	}

	private static HObject ToHImage(ImageData image)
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
}
