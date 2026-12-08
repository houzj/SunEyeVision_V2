using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.CircleEdgeInsp;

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

/// <summary>参数快照（键与原厂 IMVSCircleEdgeInspModuAlgorithm.xml 一致）。</summary>
internal sealed class CircleEdgeInspOptions
{
	public int FindMode;
	public int EdgePolarity;
	public int HalfKernelSize;
	public int EdgeStrength;
	public int CaliperHeight;
	public int CaliperWidth;
	public int FlawPolarityEnable;  // 0 两侧 / 1 外侧（右下） / 2 内侧（左上）
	public int RoughMinDis;
	public bool SizeEnable;
	public int RoughMinSize;
	public bool AreaEnable;
	public int RoughMinArea;
	public int CaliperNum;          // CircleCaliperNum
	public int FitRejectNum;
	public int FitRejectDist;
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

	/// <summary>卡尺宽轴（切向）角度。</summary>
	public double AngleDeg { get; }

	public double Width { get; }

	public double Height { get; }

	/// <summary>卡尺在圆上的方位角（径向方向）。</summary>
	public double RadialAngleDeg { get; }
}

/// <summary>卡尺结果点：Found=false 时坐标是卡尺中心点（原厂：查找失败用卡尺中心点代替）。</summary>
internal readonly struct EdgeHit
{
	public EdgeHit(int caliperIndex, double x, double y, double radialOffset, double amplitude, bool found)
	{
		CaliperIndex = caliperIndex;
		X = x;
		Y = y;
		RadialOffset = radialOffset;
		Amplitude = amplitude;
		Found = found;
	}

	public int CaliperIndex { get; }

	public double X { get; }

	public double Y { get; }

	/// <summary>沿径向、相对卡尺中心的带符号偏移（向外为正）。</summary>
	public double RadialOffset { get; }

	public double Amplitude { get; }

	public bool Found { get; }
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

/// <summary>拟合圆（标准圆）。</summary>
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

/// <summary>一次执行的完整结果。</summary>
internal sealed class CircleEdgeInspResultData
{
	public List<CaliperPlacement> Calipers = new List<CaliperPlacement>();
	public List<EdgeHit> Edges = new List<EdgeHit>();
	public List<int> EdgeStatus = new List<int>();
	public List<int> CaliperStatus = new List<int>();
	public List<DefectRun> Flaws = new List<DefectRun>();
	public FittedCircle StandardCircle;
	public AnnulusBox StandardAnnulus;
	public AnnulusBox DetectAnnulus;
	public RoiBox DetectRoi;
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

/// <summary>
/// 圆弧边缘缺陷检测（原厂 DefectDetection/IMVSCircleEdgeInspModu）。
///
/// 行为依据（原厂帮助 Applications/Help/CH/GUID-DB197B8C-60C1-4D7E-8BA6-C7D7A5419C21.html）：
/// 在 ROI 内环形分布 N 个卡尺（卡尺高度=扫描区域高度、卡尺宽度=稳定边缘的宽度、卡尺间距=相邻卡尺像素间距），
/// 每个卡尺沿径向取一个边缘点；边缘点与拟合圆比较，径向距离超过缺陷距离阈值即偏移缺陷；
/// 查找失败视为断裂；缺陷尺寸＝沿轨迹长度、缺陷面积＝缺陷框面积；缺陷类型 6 位置偏移 / 8 断裂 / 9 阶梯差。
/// 卡尺用矩形剖面实现（局部切向矩形＝原厂弧卡尺在窄宽度下的等价几何），
/// 方向口径沿用仓内已验证的 legacy/src/SunEyeVision.HalAdapter/Runtime/CaliperMeasure.cs。
/// </summary>
internal static class CircleEdgeInspAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;
	private const int DefectTypeOffset = 6;
	private const int DefectTypeCrack = 8;

	public static CircleEdgeInspResultData Run(ImageData image, AnnulusBox? standardAnnulus, AnnulusBox? roiAnnulus,
		CircleEdgeInspOptions options, Func<double, double, bool> isBlindArea = null)
	{
		if (image?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"圆弧边缘缺陷检测当前只迁移了 Mono8 输入（输入像素格式 {image.DetailedPixelFormat}）");
		}
		AnnulusBox annulus = standardAnnulus ?? roiAnnulus
			?? throw new InvalidOperationException(
				"圆弧边缘缺陷检测未启用标准输入时必须连接扇环 ROI（InputROIAnnulus：roiAnnulus*）");

		double radius = annulus.MidRadius;
		if (radius < 1d)
		{
			throw new InvalidOperationException($"圆弧边缘缺陷检测 ROI 中径无效：内径 {annulus.InnerRadius}、外径 {annulus.OuterRadius}");
		}

		int caliperCount = Math.Clamp(options.CaliperNum, 3, 1000);
		double caliperWidth = Math.Clamp(options.CaliperWidth, 1, 500);
		double caliperHeight = Math.Clamp(options.CaliperHeight, 3, 1500);
		List<CaliperPlacement> calipers = BuildCalipers(annulus, radius, caliperCount, caliperWidth, caliperHeight);

		HObject gray = ToHImage(image);
		List<EdgeHit> edges = new List<EdgeHit>(calipers.Count);
		try
		{
			for (int index = 0; index < calipers.Count; index++)
			{
				EdgeHit? hit = MeasureCaliper(gray, image.Width, image.Height, calipers[index], index, options);
				if (hit.HasValue)
				{
					edges.Add(hit.Value);
					continue;
				}
				CaliperPlacement caliper = calipers[index];
				edges.Add(new EdgeHit(index, caliper.CenterX, caliper.CenterY, 0, 0, false));
			}
		}
		finally
		{
			gray.Dispose();
		}

		FittedCircle circle = standardAnnulus.HasValue
			? new FittedCircle(annulus.CenterX, annulus.CenterY, radius)
			: FitCircle(edges, options.FitRejectNum, options.FitRejectDist, new FittedCircle(annulus.CenterX, annulus.CenterY, radius));

		List<int> edgeStatus = new List<int>(edges.Count);
		List<int> caliperStatus = new List<int>(calipers.Count);
		int[] category = new int[edges.Count];
		for (int index = 0; index < edges.Count; index++)
		{
			EdgeHit hit = edges[index];
			edgeStatus.Add(hit.Found ? 1 : 0);
			caliperStatus.Add(1);
			double dx = hit.X - circle.CenterX;
			double dy = hit.Y - circle.CenterY;
			double deviation = Math.Sqrt(dx * dx + dy * dy) - circle.Radius;
			if (!hit.Found)
			{
				category[index] = PassesPolarity(deviation, options) ? DefectTypeCrack : 0;
				continue;
			}
			category[index] = PassesPolarity(deviation, options) && Math.Abs(deviation) > options.RoughMinDis
				? DefectTypeOffset
				: 0;
		}

		List<DefectRun> runs = BuildRuns(category, calipers, edges, circle, caliperHeight, caliperWidth, annulus, options);
		List<DefectRun> flaws = FilterRuns(runs, options);
		if (isBlindArea != null)
		{
			// 屏蔽区“不进行检测”：缺陷中心落在屏蔽多边形内的缺陷不输出。
			flaws.RemoveAll(flaw => isBlindArea(flaw.CenterX, flaw.CenterY));
		}

		AnnulusBox detectAnnulus = annulus;
		AnnulusBox standardAnnulusOutput = new AnnulusBox(circle.CenterX, circle.CenterY,
			Math.Max(0, circle.Radius - caliperHeight / 2d), circle.Radius + caliperHeight / 2d,
			annulus.StartAngleDeg, annulus.AngleExtentDeg);

		return new CircleEdgeInspResultData
		{
			Calipers = calipers,
			Edges = edges,
			EdgeStatus = edgeStatus,
			CaliperStatus = caliperStatus,
			Flaws = flaws,
			StandardCircle = circle,
			StandardAnnulus = standardAnnulusOutput,
			DetectAnnulus = detectAnnulus,
			DetectRoi = BoundingRoi(detectAnnulus, caliperHeight)
		};
	}

	private static bool PassesPolarity(double deviation, CircleEdgeInspOptions options)
	{
		// 缺陷极性：沿检测框方向看，轨迹右侧为外侧（径向增大），左侧为内侧。
		if (options.FlawPolarityEnable == 1)
		{
			return deviation > 0;
		}
		if (options.FlawPolarityEnable == 2)
		{
			return deviation < 0;
		}
		return true;
	}

	private static List<CaliperPlacement> BuildCalipers(AnnulusBox annulus, double radius, int count,
		double width, double height)
	{
		List<CaliperPlacement> calipers = new List<CaliperPlacement>(count);
		double start = annulus.StartAngleDeg;
		double extent = annulus.IsFullRing ? 360d : annulus.AngleExtentDeg;
		// 半弧宽（度）：卡尺宽沿圆周量取，换算成角度。
		double halfArc = Math.Min(extent / (count + 1), (width / 2d) / radius * 180d / Math.PI);
		for (int index = 0; index < count; index++)
		{
			double angle = annulus.IsFullRing
				? start + extent * index / count
				: start + halfArc + (extent - 2 * halfArc) * index / Math.Max(1, count - 1);
			double radians = angle * Math.PI / 180d;
			double centerX = annulus.CenterX + radius * Math.Cos(radians);
			double centerY = annulus.CenterY + radius * Math.Sin(radians);
			calipers.Add(new CaliperPlacement(centerX, centerY, angle + 90d, width, height, angle));
		}
		return calipers;
	}

	private static EdgeHit? MeasureCaliper(HObject gray, int imageWidth, int imageHeight,
		CaliperPlacement caliper, int index, CircleEdgeInspOptions options)
	{
		string transition = options.EdgePolarity switch
		{
			1 => "positive",
			2 => "negative",
			3 => "all",
			_ => throw new NotSupportedException($"边缘极性 {options.EdgePolarity} 不受支持（原厂 1 黑到白 / 2 白到黑 / 3 任意）")
		};
		double threshold = Math.Clamp(options.EdgeStrength, 1, 255);
		// 剖面沿径向：宽轴（切向）角 +90°。
		double phi = -(caliper.AngleDeg + 90d) * Math.PI / 180d;
		double sigma = Math.Clamp(Math.Max(0.4, options.HalfKernelSize), 0.4, Math.Max(0.4, (caliper.Height - 1) / 6d));

		HOperatorSet.GenMeasureRectangle2(caliper.CenterY, caliper.CenterX, phi,
			caliper.Height / 2d, caliper.Width / 2d, imageWidth, imageHeight, "bilinear", out HTuple measure);
		try
		{
			HOperatorSet.MeasurePos(gray, measure, sigma, threshold, transition, "all",
				out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple distances);
			using (rows)
			using (columns)
			using (amplitudes)
			using (distances)
			{
				int count = rows.Length;
				if (count == 0)
				{
					return null;
				}
				double[] rowArray = rows.DArr;
				double[] columnArray = columns.DArr;
				double[] amplitudeArray = amplitudes.DArr;
				int pick = PickEdge(options.FindMode, amplitudeArray, count);
				double radians = caliper.RadialAngleDeg * Math.PI / 180d;
				double radialOffset = (columnArray[pick] - caliper.CenterX) * Math.Cos(radians)
					+ (rowArray[pick] - caliper.CenterY) * Math.Sin(radians);
				return new EdgeHit(index, columnArray[pick], rowArray[pick], radialOffset, amplitudeArray[pick], true);
			}
		}
		finally
		{
			HOperatorSet.CloseMeasure(measure);
			measure.Dispose();
		}
	}

	private static int PickEdge(int findMode, double[] amplitudes, int count)
	{
		switch (findMode)
		{
			case 1:
				int best = 0;
				for (int at = 1; at < count; at++)
				{
					if (Math.Abs(amplitudes[at]) > Math.Abs(amplitudes[best]))
					{
						best = at;
					}
				}
				return best;
			case 2:
				return 0;
			case 3:
				return count - 1;
			default:
				throw new NotSupportedException($"边缘类型 {findMode} 不受支持（原厂 1 最强 / 2 第一条 / 3 最后一条）");
		}
	}

	private static List<DefectRun> BuildRuns(int[] category, List<CaliperPlacement> calipers, List<EdgeHit> edges,
		FittedCircle circle, double caliperHeight, double caliperWidth, AnnulusBox annulus,
		CircleEdgeInspOptions options)
	{
		// 环形数组：从一个正常卡尺开始排，避免缺陷在 0 号卡尺处被拆成两段。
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
				if (ArcDistance(calipers[(offset + next) % count], calipers[(offset + endAt) % count]) <= options.TrackDistTol)
				{
					next++;
					continue;
				}
				break;
			}
			runs.Add(BuildRun((offset + startAt) % count, (offset + endAt) % count, category[index], calipers, edges,
				circle, caliperHeight, caliperWidth, annulus, offset, startAt, endAt, count));
			at = endAt + 1;
		}
		return runs;
	}

	private static double ArcDistance(CaliperPlacement first, CaliperPlacement second)
	{
		double dx = first.CenterX - second.CenterX;
		double dy = first.CenterY - second.CenterY;
		return Math.Sqrt(dx * dx + dy * dy);
	}

	private static DefectRun BuildRun(int start, int end, int type, List<CaliperPlacement> calipers, List<EdgeHit> edges,
		FittedCircle circle, double caliperHeight, double caliperWidth, AnnulusBox annulus,
		int offset, int startAt, int endAt, int count)
	{
		// 用「相对起始卡尺的序号」计算角度跨度，天然处理环形跨界。
		double startAngle = calipers[start].RadialAngleDeg;
		double uMin = double.MaxValue;
		double uMax = double.MinValue;
		double vMin = double.MaxValue;
		double vMax = double.MinValue;

		for (int step = startAt; step <= endAt; step++)
		{
			int index = (offset + step) % count;
			EdgeHit hit = edges[index];
			double angle = calipers[index].RadialAngleDeg;
			double delta = NormalizeDelta(angle - startAngle);
			double u = delta * Math.PI / 180d * circle.Radius;
			if (type == DefectTypeCrack)
			{
				uMin = Math.Min(uMin, u - caliperWidth / 2d);
				uMax = Math.Max(uMax, u + caliperWidth / 2d);
			}
			else
			{
				if (!hit.Found)
				{
					continue;
				}
				uMin = Math.Min(uMin, u);
				uMax = Math.Max(uMax, u);
				vMin = Math.Min(vMin, hit.RadialOffset);
				vMax = Math.Max(vMax, hit.RadialOffset);
			}
		}
		if (type == DefectTypeCrack)
		{
			vMin = -caliperHeight / 2d;
			vMax = caliperHeight / 2d;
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

	private static List<DefectRun> FilterRuns(List<DefectRun> runs, CircleEdgeInspOptions options)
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

	private static FittedCircle FitCircle(List<EdgeHit> edges, int rejectNum, int rejectDist, FittedCircle fallback)
	{
		List<Point2D> points = new List<Point2D>(edges.Count);
		foreach (EdgeHit hit in edges)
		{
			if (hit.Found)
			{
				points.Add(new Point2D(hit.X, hit.Y));
			}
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
				double dx = points[at].X - circle.CenterX;
				double dy = points[at].Y - circle.CenterY;
				double distance = Math.Abs(Math.Sqrt(dx * dx + dy * dy) - circle.Radius);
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

	private static RoiBox BoundingRoi(AnnulusBox annulus, double caliperHeight)
	{
		double outer = annulus.OuterRadius + caliperHeight / 2d;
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
