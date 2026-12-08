using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.CircleEdgePairInsp;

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

/// <summary>扇环 ROI（原厂 ROIANNULUS 端口口径：圆心、内外径、起始角、角度范围，角度顺时针为正、度）。</summary>
internal readonly struct AnnulusBox
{
	public AnnulusBox(double centerX, double centerY, double innerRadius, double outerRadius,
		double startAngleDeg, double angleExtentDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		InnerRadius = innerRadius;
		OuterRadius = outerRadius;
		StartAngleDeg = startAngleDeg;
		AngleExtentDeg = angleExtentDeg;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double InnerRadius { get; }

	public double OuterRadius { get; }

	public double StartAngleDeg { get; }

	public double AngleExtentDeg { get; }

	public double MidRadius => (InnerRadius + OuterRadius) / 2d;

	public bool IsFullRing => AngleExtentDeg <= 0 || AngleExtentDeg >= 359.9;
}

/// <summary>参数快照（键与原厂 IMVSCircleEdgePairInspModuAlgorithm.xml 一致）。</summary>
internal sealed class CircleEdgePairInspOptions
{
	public int FindMode;         // 1 最宽边缘对 / 2 最接近边缘对 / 3 最强最接近边缘对
	public int Edge0Polarity;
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
	public int CaliperNum;       // FitCaliperNum（卡尺数量）
	public int FitRejectNum;
	public int FitRejectDist;
	public int ConcentricTol;    // FitConcentricTol（两拟合圆同心容差 / 容忍角度）
	public int TrackDistTol;
}

/// <summary>单个卡尺（宽度方向=切向，高度方向=径向）。</summary>
internal readonly struct CaliperPlacement
{
	public CaliperPlacement(double centerX, double centerY, double angleDeg, double width, double height, double radialAngleDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		AngleDeg = angleDeg;
		Width = width;
		Height = height;
		RadialAngleDeg = radialAngleDeg;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double AngleDeg { get; }

	public double Width { get; }

	public double Height { get; }

	public double RadialAngleDeg { get; }
}

/// <summary>单个卡尺上的边缘对（半径为相对圆心、沿该卡尺方位角的实测半径）。</summary>
internal sealed class PairHit
{
	public int CaliperIndex;
	public double RadialAngleDeg;
	public bool Has0;
	public double X0;
	public double Y0;
	public double R0;
	public double A0;
	public bool Has1;
	public double X1;
	public double Y1;
	public double R1;
	public double A1;

	public bool HasPair => Has0 && Has1;

	public double Width => Math.Abs(R1 - R0);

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

/// <summary>拟合圆。</summary>
internal readonly struct FittedCircle
{
	public FittedCircle(double centerX, double centerY, double radius)
	{
		CenterX = centerX;
		CenterY = centerY;
		Radius = radius;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double Radius { get; }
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

/// <summary>轴对齐包围盒（检测区域输出用）。</summary>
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

/// <summary>一次执行的完整结果。</summary>
internal sealed class CircleEdgePairInspResultData
{
	public List<CaliperPlacement> Calipers = new List<CaliperPlacement>();
	public List<PairHit> Pairs = new List<PairHit>();
	public List<int> Edge0Status = new List<int>();
	public List<int> Edge1Status = new List<int>();
	public List<int> CaliperStatus = new List<int>();
	public List<DefectRun> Flaws = new List<DefectRun>();
	public WidthStatistics Statistics = new WidthStatistics();
	public List<FittedCircle> StandardCircles = new List<FittedCircle>();
	public List<AnnulusBox> StandardAnnuli = new List<AnnulusBox>();
	public AnnulusBox DetectAnnulus;
	public RoiBox DetectRoi;
}

/// <summary>
/// 圆弧对缺陷检测（原厂 DefectDetection/IMVSCircleEdgePairInspModu）。
///
/// 行为依据（原厂帮助 Applications/Help/CH/GUID-E04064AD-DBA2-4F7E-86C1-D82B9E6416A2.html）：
/// 查找「边缘点对」，宽度合格范围 [RoughMinDis, RoughMaxDis] 内合格、超出即缺陷；
/// 内部自行查找基准时「分别查找圆环外径圆和内径圆，并组成同心圆弧对」；缺陷尺寸＝沿轨迹长度、
/// 缺陷面积＝缺陷框面积；缺陷类型 6 位置偏移 / 8 断裂 / 9 阶梯差。
/// 卡尺用切向矩形剖面实现（原厂弧卡尺在窄宽度下的等价几何），方向口径沿用仓内已验证的 CaliperMeasure。
/// </summary>
internal static class CircleEdgePairInspAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;
	private const int DefectTypeOffset = 6;
	private const int DefectTypeCrack = 8;
	private const int DefectTypeStep = 9;

	public static CircleEdgePairInspResultData Run(ImageData image, AnnulusBox? standardAnnulus1,
		AnnulusBox? standardAnnulus2, AnnulusBox? roiAnnulus, CircleEdgePairInspOptions options,
		Func<double, double, bool> isBlindArea = null)
	{
		if (image?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"圆弧对缺陷检测当前只迁移了 Mono8 输入（输入像素格式 {image.DetailedPixelFormat}）");
		}
		AnnulusBox baseAnnulus = roiAnnulus ?? standardAnnulus1
			?? throw new InvalidOperationException(
				"圆弧对缺陷检测未启用标准输入时必须连接扇环 ROI（InputROIAnnulus：roiAnnulus*）");

		double searchRadius = baseAnnulus.MidRadius;
		double searchHeight = Math.Clamp(options.CaliperHeight, 3, 1500);
		if (standardAnnulus1.HasValue && standardAnnulus2.HasValue)
		{
			searchRadius = (standardAnnulus1.Value.MidRadius + standardAnnulus2.Value.MidRadius) / 2d;
			searchHeight = Math.Max(searchHeight,
				Math.Abs(standardAnnulus2.Value.MidRadius - standardAnnulus1.Value.MidRadius) + searchHeight / 2d);
		}
		if (searchRadius < 1d)
		{
			throw new InvalidOperationException("圆弧对缺陷检测 ROI 中径无效，请检查扇环内外径");
		}

		int caliperCount = Math.Clamp(options.CaliperNum, 3, 1000);
		double caliperWidth = Math.Clamp(options.CaliperWidth, 1, 500);
		List<CaliperPlacement> calipers = BuildCalipers(baseAnnulus, searchRadius, caliperCount, caliperWidth, searchHeight);

		HObject gray = ToHImage(image);
		List<PairHit> pairs = new List<PairHit>(calipers.Count);
		try
		{
			for (int index = 0; index < calipers.Count; index++)
			{
				PairHit hit = MeasureCaliper(gray, image.Width, image.Height, calipers[index], index,
					baseAnnulus.CenterX, baseAnnulus.CenterY, options);
				pairs.Add(hit);
			}
		}
		finally
		{
			gray.Dispose();
		}

		FittedCircle circle0;
		FittedCircle circle1;
		bool concentricExceeded = false;
		if (standardAnnulus1.HasValue && standardAnnulus2.HasValue)
		{
			circle0 = new FittedCircle(standardAnnulus1.Value.CenterX, standardAnnulus1.Value.CenterY,
				standardAnnulus1.Value.MidRadius);
			circle1 = new FittedCircle(standardAnnulus2.Value.CenterX, standardAnnulus2.Value.CenterY,
				standardAnnulus2.Value.MidRadius);
			concentricExceeded = Math.Sqrt(
				(circle1.CenterX - circle0.CenterX) * (circle1.CenterX - circle0.CenterX)
				+ (circle1.CenterY - circle0.CenterY) * (circle1.CenterY - circle0.CenterY)) > options.ConcentricTol;
		}
		else
		{
			FittedCircle fallbackOuter = new FittedCircle(baseAnnulus.CenterX, baseAnnulus.CenterY, searchRadius);
			FittedCircle fallbackInner = new FittedCircle(baseAnnulus.CenterX, baseAnnulus.CenterY, searchRadius);
			circle0 = FitCircle(pairs, true, options.FitRejectNum, options.FitRejectDist, fallbackOuter);
			circle1 = FitCircle(pairs, false, options.FitRejectNum, options.FitRejectDist, fallbackInner);
			double centerDistance = Math.Sqrt(
				(circle1.CenterX - circle0.CenterX) * (circle1.CenterX - circle0.CenterX)
				+ (circle1.CenterY - circle0.CenterY) * (circle1.CenterY - circle0.CenterY));
			if (centerDistance > options.ConcentricTol)
			{
				concentricExceeded = true;
				double centerX = (circle0.CenterX + circle1.CenterX) / 2d;
				double centerY = (circle0.CenterY + circle1.CenterY) / 2d;
				circle0 = new FittedCircle(centerX, centerY, circle0.Radius);
				circle1 = new FittedCircle(centerX, centerY, circle1.Radius);
			}
		}

		double centerXFinal = (circle0.CenterX + circle1.CenterX) / 2d;
		double centerYFinal = (circle0.CenterY + circle1.CenterY) / 2d;
		double radius0Final = circle0.Radius - Distance(circle0.CenterX, circle0.CenterY, centerXFinal, centerYFinal);
		double radius1Final = circle1.Radius - Distance(circle1.CenterX, circle1.CenterY, centerXFinal, centerYFinal);

		int[] category = new int[pairs.Count];
		List<int> edge0Status = new List<int>(pairs.Count);
		List<int> edge1Status = new List<int>(pairs.Count);
		List<int> caliperStatus = new List<int>(pairs.Count);
		for (int index = 0; index < pairs.Count; index++)
		{
			PairHit pair = pairs[index];
			double fitThreshold = Math.Max(1, options.FitRejectDist);
			edge0Status.Add(pair.Has0 && Math.Abs(pair.R0 - radius0Final) <= fitThreshold ? 1 : 0);
			edge1Status.Add(pair.Has1 && Math.Abs(pair.R1 - radius1Final) <= fitThreshold ? 1 : 0);
			caliperStatus.Add(1);
			if (!pair.HasPair)
			{
				category[index] = DefectTypeCrack;
				continue;
			}
			double width = pair.Width;
			int type = 0;
			if (width < options.RoughMinDis || width > options.RoughMaxDis)
			{
				double neighbourDelta = NeighbourWidthDelta(pairs, index, width);
				bool abrupt = !double.IsNaN(neighbourDelta) && neighbourDelta > options.RoughMinDis;
				type = concentricExceeded || abrupt ? DefectTypeStep : DefectTypeOffset;
			}
			category[index] = type;
		}

		WidthStatistics statistics = ComputeStatistics(pairs, options, category, calipers, searchHeight);
		List<DefectRun> runs = BuildRuns(category, calipers, pairs, new FittedCircle(centerXFinal, centerYFinal, searchRadius),
			searchHeight, caliperWidth, options);
		List<DefectRun> flaws = FilterRuns(runs, options);
		if (isBlindArea != null)
		{
			// 屏蔽区“不进行检测”：缺陷中心落在屏蔽多边形内的缺陷不输出。
			flaws.RemoveAll(flaw => isBlindArea(flaw.CenterX, flaw.CenterY));
		}

		CircleEdgePairInspResultData result = new CircleEdgePairInspResultData
		{
			Calipers = calipers,
			Pairs = pairs,
			Edge0Status = edge0Status,
			Edge1Status = edge1Status,
			CaliperStatus = caliperStatus,
			Flaws = flaws,
			Statistics = statistics,
			DetectAnnulus = baseAnnulus,
			DetectRoi = BoundingRoi(baseAnnulus, searchHeight)
		};
		result.StandardCircles.Add(new FittedCircle(centerXFinal, centerYFinal, radius0Final));
		result.StandardCircles.Add(new FittedCircle(centerXFinal, centerYFinal, radius1Final));
		result.StandardAnnuli.Add(new AnnulusBox(centerXFinal, centerYFinal,
			Math.Max(0, radius0Final - searchHeight / 2d), radius0Final + searchHeight / 2d,
			baseAnnulus.StartAngleDeg, baseAnnulus.AngleExtentDeg));
		result.StandardAnnuli.Add(new AnnulusBox(centerXFinal, centerYFinal,
			Math.Max(0, radius1Final - searchHeight / 2d), radius1Final + searchHeight / 2d,
			baseAnnulus.StartAngleDeg, baseAnnulus.AngleExtentDeg));
		return result;
	}

	private static double Distance(double x0, double y0, double x1, double y1)
	{
		double dx = x1 - x0;
		double dy = y1 - y0;
		return Math.Sqrt(dx * dx + dy * dy);
	}

	private static List<CaliperPlacement> BuildCalipers(AnnulusBox annulus, double radius, int count,
		double width, double height)
	{
		List<CaliperPlacement> calipers = new List<CaliperPlacement>(count);
		double start = annulus.StartAngleDeg;
		double extent = annulus.IsFullRing ? 360d : annulus.AngleExtentDeg;
		double halfArc = Math.Min(extent / (count + 1), (width / 2d) / radius * 180d / Math.PI);
		for (int index = 0; index < count; index++)
		{
			double angle = annulus.IsFullRing
				? start + extent * index / count
				: start + halfArc + (extent - 2 * halfArc) * index / Math.Max(1, count - 1);
			double radians = angle * Math.PI / 180d;
			calipers.Add(new CaliperPlacement(annulus.CenterX + radius * Math.Cos(radians),
				annulus.CenterY + radius * Math.Sin(radians), angle + 90d, width, height, angle));
		}
		return calipers;
	}

	private static PairHit MeasureCaliper(HObject gray, int imageWidth, int imageHeight,
		CaliperPlacement caliper, int index, double centerX, double centerY, CircleEdgePairInspOptions options)
	{
		double threshold = Math.Clamp(options.EdgeStrength, 1, 255);
		double phi = -(caliper.AngleDeg + 90d) * Math.PI / 180d;
		double sigma = Math.Clamp(Math.Max(0.4, options.HalfKernelSize), 0.4, Math.Max(0.4, (caliper.Height - 1) / 6d));

		PairHit hit = new PairHit { CaliperIndex = index, RadialAngleDeg = caliper.RadialAngleDeg };
		HOperatorSet.GenMeasureRectangle2(caliper.CenterY, caliper.CenterX, phi,
			caliper.Height / 2d, caliper.Width / 2d, imageWidth, imageHeight, "bilinear", out HTuple measure);
		try
		{
			List<EdgeCandidate> edges0 = Measure(gray, measure, sigma, threshold, options.Edge0Polarity, caliper, centerX, centerY);
			List<EdgeCandidate> edges1 = Measure(gray, measure, sigma, threshold, options.Edge1Polarity, caliper, centerX, centerY);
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
					// 边缘点对要求两个不同的边缘点：偏移相同的候选是同一个边缘点被两次查找命中，
					// 不能组成宽度为 0 的「对」（否则「最接近理想宽度」会选中自配对）。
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
			hit.R0 = best0.Value.Radius;
			hit.A0 = best0.Value.Amplitude;
			hit.Has1 = true;
			hit.X1 = best1.Value.X;
			hit.Y1 = best1.Value.Y;
			hit.R1 = best1.Value.Radius;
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
		public EdgeCandidate(double x, double y, double offset, double amplitude, double radius)
		{
			X = x;
			Y = y;
			Offset = offset;
			Amplitude = amplitude;
			Radius = radius;
		}

		public double X { get; }

		public double Y { get; }

		public double Offset { get; }

		public double Amplitude { get; }

		public double Radius { get; }
	}

	private static List<EdgeCandidate> Measure(HObject gray, HTuple measure, double sigma, double threshold,
		int polarity, CaliperPlacement caliper, double centerX, double centerY)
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
			double radians = caliper.RadialAngleDeg * Math.PI / 180d;
			double radialX = Math.Cos(radians);
			double radialY = Math.Sin(radians);
			for (int at = 0; at < rows.Length; at++)
			{
				double offset = (columnArray[at] - caliper.CenterX) * radialX + (rowArray[at] - caliper.CenterY) * radialY;
				double radius = Distance(columnArray[at], rowArray[at], centerX, centerY);
				edges.Add(new EdgeCandidate(columnArray[at], rowArray[at], offset, amplitudeArray[at], radius));
			}
			edges.Sort((first, second) => first.Offset.CompareTo(second.Offset));
			return edges;
		}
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

	private static WidthStatistics ComputeStatistics(List<PairHit> pairs, CircleEdgePairInspOptions options,
		int[] category, List<CaliperPlacement> calipers, double searchHeight)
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
				area += searchHeight * spacing;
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
			return Distance(calipers[index].CenterX, calipers[index].CenterY, calipers[index - 1].CenterX, calipers[index - 1].CenterY);
		}
		if (index + 1 < calipers.Count)
		{
			return Distance(calipers[index].CenterX, calipers[index].CenterY, calipers[index + 1].CenterX, calipers[index + 1].CenterY);
		}
		return 0;
	}

	private static List<DefectRun> BuildRuns(int[] category, List<CaliperPlacement> calipers, List<PairHit> pairs,
		FittedCircle circle, double searchHeight, double caliperWidth, CircleEdgePairInspOptions options)
	{
		int count = category.Length;
		int offset = 0;
		for (int index = 0; index < count; index++)
		{
			if (category[index] == 0)
			{
				offset = index;
				break;
			}
		}

		List<DefectRun> runs = new List<DefectRun>();
		int at = 0;
		while (at < count)
		{
			int index = (offset + at) % count;
			if (category[index] == 0)
			{
				at++;
				continue;
			}
			int startAt = at;
			int endAt = at;
			int next = at + 1;
			while (next < count)
			{
				int nextIndex = (offset + next) % count;
				if (category[nextIndex] == category[index])
				{
					endAt = next;
					next++;
					continue;
				}
				if (Distance(calipers[(offset + next) % count].CenterX, calipers[(offset + next) % count].CenterY,
					calipers[(offset + endAt) % count].CenterX, calipers[(offset + endAt) % count].CenterY) <= options.TrackDistTol)
				{
					next++;
					continue;
				}
				break;
			}
			runs.Add(BuildRun((offset + startAt) % count, (offset + endAt) % count, category[index], calipers, pairs,
				circle, searchHeight, caliperWidth, offset, startAt, endAt, count));
			at = endAt + 1;
		}
		return runs;
	}

	private static DefectRun BuildRun(int start, int end, int type, List<CaliperPlacement> calipers, List<PairHit> pairs,
		FittedCircle circle, double searchHeight, double caliperWidth, int offset, int startAt, int endAt, int count)
	{
		double startAngle = calipers[start].RadialAngleDeg;
		double uMin = double.MaxValue;
		double uMax = double.MinValue;
		double vMin = double.MaxValue;
		double vMax = double.MinValue;

		for (int step = startAt; step <= endAt; step++)
		{
			int index = (offset + step) % count;
			double angle = calipers[index].RadialAngleDeg;
			double u = NormalizeDelta(angle - startAngle) * Math.PI / 180d * circle.Radius;
			if (type == DefectTypeCrack)
			{
				uMin = Math.Min(uMin, u - caliperWidth / 2d);
				uMax = Math.Max(uMax, u + caliperWidth / 2d);
				continue;
			}
			PairHit pair = pairs[index];
			if (!pair.HasPair)
			{
				continue;
			}
			uMin = Math.Min(uMin, u);
			uMax = Math.Max(uMax, u);
			vMin = Math.Min(vMin, Math.Min(pair.R0, pair.R1) - circle.Radius);
			vMax = Math.Max(vMax, Math.Max(pair.R0, pair.R1) - circle.Radius);
		}
		if (type == DefectTypeCrack)
		{
			vMin = -searchHeight / 2d;
			vMax = searchHeight / 2d;
		}
		if (uMin > uMax)
		{
			return null;
		}

		double uMid = (uMin + uMax) / 2d;
		double vMid = (vMin + vMax) / 2d;
		double width = Math.Max(uMax - uMin, 1e-6);
		double height = Math.Max(vMax - vMin, 1e-6);
		double midAngle = startAngle + uMid / circle.Radius * 180d / Math.PI;
		double midRadius = circle.Radius + vMid;
		double radians = midAngle * Math.PI / 180d;
		return new DefectRun
		{
			CaliperStart = start,
			CaliperEnd = end,
			DefectType = type,
			CenterX = circle.CenterX + midRadius * Math.Cos(radians),
			CenterY = circle.CenterY + midRadius * Math.Sin(radians),
			Width = width,
			Height = height,
			AngleDeg = NormalizeBoxAngle(midAngle + 90d),
			Length = width,
			Area = width * height
		};
	}

	private static double NormalizeDelta(double angleDeg)
	{
		double angle = angleDeg % 360d;
		if (angle > 180d)
		{
			angle -= 360d;
		}
		if (angle < -180d)
		{
			angle += 360d;
		}
		return angle;
	}

	private static List<DefectRun> FilterRuns(List<DefectRun> runs, CircleEdgePairInspOptions options)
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

	private static FittedCircle FitCircle(List<PairHit> pairs, bool first, int rejectNum, int rejectDist, FittedCircle fallback)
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
		if (points.Count < 3)
		{
			return fallback;
		}

		int removals = Math.Clamp(rejectNum, 0, Math.Max(0, points.Count - 3));
		double threshold = Math.Max(1, rejectDist);
		FittedCircle circle = fallback;
		for (int round = 0; round <= removals; round++)
		{
			if (!TryFitCircle(points, out circle))
			{
				return round == 0 ? fallback : circle;
			}
			if (round == removals || points.Count <= 3)
			{
				break;
			}
			int worst = -1;
			double worstDistance = 0;
			for (int at = 0; at < points.Count; at++)
			{
				double distance = Math.Abs(Distance(points[at].X, points[at].Y, circle.CenterX, circle.CenterY) - circle.Radius);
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
			if (points.Count < 3)
			{
				break;
			}
		}
		return circle;
	}

	/// <summary>Kasa 圆拟合：最小二乘解 x²+y²+Dx+Ey+F=0。</summary>
	private static bool TryFitCircle(List<Point2D> points, out FittedCircle circle)
	{
		double sxx = 0, sxy = 0, syy = 0, sx = 0, sy = 0, sz = 0, sxz = 0, syz = 0;
		int count = points.Count;
		foreach (Point2D point in points)
		{
			double z = point.X * point.X + point.Y * point.Y;
			sxx += point.X * point.X;
			sxy += point.X * point.Y;
			syy += point.Y * point.Y;
			sx += point.X;
			sy += point.Y;
			sz += z;
			sxz += point.X * z;
			syz += point.Y * z;
		}

		double a11 = sxx, a12 = sxy, a13 = sx;
		double a21 = sxy, a22 = syy, a23 = sy;
		double a31 = sx, a32 = sy, a33 = count;
		double b1 = -sxz, b2 = -syz, b3 = -sz;
		double det = a11 * (a22 * a33 - a23 * a32)
			- a12 * (a21 * a33 - a23 * a31)
			+ a13 * (a21 * a32 - a22 * a31);
		if (Math.Abs(det) < 1e-9)
		{
			circle = default;
			return false;
		}
		double d = (b1 * (a22 * a33 - a23 * a32)
			- a12 * (b2 * a33 - a23 * b3)
			+ a13 * (b2 * a32 - a22 * b3)) / det;
		double e = (a11 * (b2 * a33 - a23 * b3)
			- b1 * (a21 * a33 - a23 * a31)
			+ a13 * (a21 * b3 - b2 * a31)) / det;
		double f = (a11 * (a22 * b3 - b2 * a32)
			- a12 * (a21 * b3 - b2 * a31)
			+ b1 * (a21 * a32 - a22 * a31)) / det;

		double centerX = -d / 2d;
		double centerY = -e / 2d;
		double radiusSquared = centerX * centerX + centerY * centerY - f;
		if (radiusSquared <= 0)
		{
			circle = default;
			return false;
		}
		circle = new FittedCircle(centerX, centerY, Math.Sqrt(radiusSquared));
		return true;
	}

	private static RoiBox BoundingRoi(AnnulusBox annulus, double searchHeight)
	{
		double outer = annulus.OuterRadius + searchHeight / 2d;
		return new RoiBox(annulus.CenterX, annulus.CenterY, 2 * outer, 2 * outer, 0);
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
