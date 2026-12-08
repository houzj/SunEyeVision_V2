using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.LineEdgeInsp;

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

/// <summary>参数快照（一次执行内不变，键与原厂 IMVSLineEdgeInspModuAlgorithm.xml 一致）。</summary>
internal sealed class LineEdgeInspOptions
{
	public int FindMode;            // 1 最强 / 2 第一条 / 3 最后一条
	public int EdgePolarity;        // 1 黑到白 / 2 白到黑 / 3 任意
	public int HalfKernelSize;      // 滤波尺寸 1..50
	public int EdgeStrength;        // 边缘阈值 1..255
	public int CaliperHeight;       // 卡尺高度（剖面搜索长度）1..1500
	public int CaliperWidth;        // 卡尺宽度（沿轨迹）1..500
	public int FlawPolarityEnable;  // 0 两侧 / 1 右下 / 2 左上
	public int RoughMinDis;         // 缺陷距离阈值
	public bool SizeEnable;
	public int RoughMinSize;
	public bool AreaEnable;
	public int RoughMinArea;
	public int CaliperNum;          // LineCaliperNum 2..1000
	public int FitRejectNum;        // 拟合剔除点数
	public int FitRejectDist;       // 拟合剔除阈值
	public int TrackDistTol;        // 追踪容忍度（像素）
}

/// <summary>单个卡尺（宽=沿轨迹，高=剖面搜索长度；角度=沿轨迹方向）。</summary>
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

/// <summary>
/// 卡尺结果点（每个卡尺一个）：<see cref="Found"/>=false 时坐标是卡尺中心点，
/// 对应原厂帮助「如果卡尺查找边缘点失败，则用卡尺中心点作为该边缘点」。
/// </summary>
internal readonly struct EdgeHit
{
	public EdgeHit(int caliperIndex, double x, double y, double offset, double amplitude, bool found)
	{
		CaliperIndex = caliperIndex;
		X = x;
		Y = y;
		Offset = offset;
		Amplitude = amplitude;
		Found = found;
	}

	public int CaliperIndex { get; }

	public double X { get; }

	public double Y { get; }

	/// <summary>沿剖面（轨迹法向，右下为正）相对卡尺中心的带符号偏移。</summary>
	public double Offset { get; }

	public double Amplitude { get; }

	public bool Found { get; }
}

/// <summary>一段缺陷（连续卡尺聚合）。</summary>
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

/// <summary>一次执行的完整结果。</summary>
internal sealed class LineEdgeInspResultData
{
	public List<CaliperPlacement> Calipers = new List<CaliperPlacement>();
	public List<EdgeHit> Edges = new List<EdgeHit>();
	public List<int> EdgeStatus = new List<int>();
	public List<int> CaliperStatus = new List<int>();
	public List<DefectRun> Flaws = new List<DefectRun>();
	public LineSegment StandardLine;
	public double StandardLineAngle;
	public RoiBox DetectRoi;
}

/// <summary>
/// 直线边缘缺陷检测（原厂 DefectDetection/IMVSLineEdgeInspModu）。
///
/// 行为依据（原厂帮助 Applications/Help/CH/GUID-5A6EF92F-F858-4134-A567-68D77CFB8465.html）：
/// 在基准边缘直线与检测 ROI 框的相交线段上均等分布 N 个卡尺；每个卡尺提取一个边缘点，
/// 查找失败用卡尺中心点代替（该点为断裂边缘点）；边缘点与基准直线距离超过缺陷距离阈值即偏移缺陷；
/// 连续断裂/偏移点分别聚类成断裂区/缺陷区；缺陷尺寸＝沿轨迹方向长度，缺陷面积＝缺陷框面积；
/// 缺陷类型 6 位置偏移 / 8 断裂 / 9 阶梯差（MVD_AlgoParamDefine.h:441-445）。
/// 卡尺几何与 HALCON 方向口径沿用仓内已验证的 legacy/src/SunEyeVision.HalAdapter/Runtime/CaliperMeasure.cs
/// （剖面沿 phi、length1=搜索半长、length2=沿轨迹半宽，phi = -(轨迹角+90°)）。
/// </summary>
internal static class LineEdgeInspAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;
	private const int DefectTypeOffset = 6;
	private const int DefectTypeCrack = 8;

	public static LineEdgeInspResultData Run(ImageData image, LineSegment? standardLine, RoiBox? roi,
		LineEdgeInspOptions options, Func<double, double, bool> isBlindArea = null)
	{
		if (image?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"直线边缘缺陷检测当前只迁移了 Mono8 输入（输入像素格式 {image.DetailedPixelFormat}）");
		}

		LineSegment trajectory = standardLine ?? RoiToLine(roi);
		UnitDirection(trajectory, out double directionX, out double directionY, out double length);
		if (length < 1d)
		{
			throw new InvalidOperationException("直线边缘缺陷检测的检测轨迹长度为 0，请检查输入直线或 ROI");
		}

		double angleDeg = Math.Atan2(directionY, directionX) * 180d / Math.PI;
		int caliperCount = Math.Clamp(options.CaliperNum, 2, 1000);
		double caliperWidth = Math.Clamp(options.CaliperWidth, 1, 500);
		double caliperHeight = Math.Clamp(options.CaliperHeight, 3, 1500);

		List<CaliperPlacement> calipers = BuildCalipers(trajectory, directionX, directionY, length, angleDeg,
			caliperCount, caliperWidth, caliperHeight);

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
				// 原厂：卡尺查找失败时用卡尺中心点作为该边缘点（视为断裂点）。
				CaliperPlacement caliper = calipers[index];
				edges.Add(new EdgeHit(index, caliper.CenterX, caliper.CenterY, 0, 0, false));
			}
		}
		finally
		{
			gray.Dispose();
		}

		// 标准线：标准输入直接用输入直线；否则由成功找到的边缘点鲁棒拟合（剔除点数/阈值来自参数）。
		LineSegment reference = standardLine ?? FitLine(edges, options.FitRejectNum, options.FitRejectDist, trajectory);
		NormalOf(reference, out double normalX, out double normalY);
		double referenceAngle = Math.Atan2(reference.EndY - reference.StartY, reference.EndX - reference.StartX) * 180d / Math.PI;

		List<int> edgeStatus = new List<int>(edges.Count);
		int[] category = new int[edges.Count]; // 0 正常 / 6 偏移 / 8 断裂
		for (int index = 0; index < edges.Count; index++)
		{
			EdgeHit hit = edges[index];
			edgeStatus.Add(hit.Found ? 1 : 0);
			if (!hit.Found)
			{
				// 断裂点的极性按卡尺中心相对基准线的位置判定（原厂图 4：轨迹右下为右，左上为左）。
				double side = (hit.X - reference.StartX) * normalX + (hit.Y - reference.StartY) * normalY;
				category[index] = PassesPolarity(side, options) ? DefectTypeCrack : 0;
				continue;
			}
			double deviation = (hit.X - reference.StartX) * normalX + (hit.Y - reference.StartY) * normalY;
			category[index] = PassesPolarity(deviation, options) && Math.Abs(deviation) > options.RoughMinDis
				? DefectTypeOffset
				: 0;
		}

		List<DefectRun> runs = BuildRuns(category, calipers, edges, reference, directionX, directionY,
			normalX, normalY, caliperHeight, caliperWidth, options);
		List<DefectRun> flaws = FilterRuns(runs, options);
		if (isBlindArea != null)
		{
			// 屏蔽区“不进行检测”：缺陷中心落在屏蔽多边形内的缺陷不输出。
			flaws.RemoveAll(flaw => isBlindArea(flaw.CenterX, flaw.CenterY));
		}

		List<int> caliperStatus = new List<int>(calipers.Count);
		for (int index = 0; index < calipers.Count; index++)
		{
			caliperStatus.Add(1); // 理想卡尺点创建状态：1 创建成功
		}

		return new LineEdgeInspResultData
		{
			Calipers = calipers,
			Edges = edges,
			EdgeStatus = edgeStatus,
			CaliperStatus = caliperStatus,
			Flaws = flaws,
			StandardLine = reference,
			StandardLineAngle = NormalizeBoxAngle(referenceAngle),
			DetectRoi = roi ?? BoundingRoi(calipers)
		};
	}

	private static bool PassesPolarity(double side, LineEdgeInspOptions options)
	{
		// 缺陷极性：0 两侧 / 1 右下 / 2 左上（轨迹法向为正即右下）。
		if (options.FlawPolarityEnable == 1)
		{
			return side > 0;
		}
		if (options.FlawPolarityEnable == 2)
		{
			return side < 0;
		}
		return true;
	}

	private static List<CaliperPlacement> BuildCalipers(LineSegment trajectory, double directionX, double directionY,
		double length, double angleDeg, int count, double width, double height)
	{
		List<CaliperPlacement> calipers = new List<CaliperPlacement>(count);
		double usable = Math.Max(0d, length - width);
		for (int index = 0; index < count; index++)
		{
			// 帮助原文：在基准直线与 ROI 框的相交线段上「均等分布 N 个卡尺」。
			// 首末卡尺贴住轨迹两端半个卡尺宽；默认参数（宽 5 / 数 20 / 轨迹 100px）得到 5px 间距。
			double along = count == 1 ? length / 2d : width / 2d + usable * index / (count - 1);
			double centerX = trajectory.StartX + directionX * along;
			double centerY = trajectory.StartY + directionY * along;
			calipers.Add(new CaliperPlacement(centerX, centerY, angleDeg, width, height));
		}
		return calipers;
	}

	private static EdgeHit? MeasureCaliper(HObject gray, int imageWidth, int imageHeight,
		CaliperPlacement caliper, int index, LineEdgeInspOptions options)
	{
		string transition = options.EdgePolarity switch
		{
			1 => "positive",
			2 => "negative",
			3 => "all",
			_ => throw new NotSupportedException($"边缘极性 {options.EdgePolarity} 不受支持（原厂 1 黑到白 / 2 白到黑 / 3 任意）")
		};
		double threshold = Math.Clamp(options.EdgeStrength, 1, 255);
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
				double radians = caliper.AngleDeg * Math.PI / 180d;
				double offset = (columnArray[pick] - caliper.CenterX) * -Math.Sin(radians)
					+ (rowArray[pick] - caliper.CenterY) * Math.Cos(radians);
				return new EdgeHit(index, columnArray[pick], rowArray[pick], offset, amplitudeArray[pick], true);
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
		LineSegment reference, double directionX, double directionY, double normalX, double normalY,
		double caliperHeight, double caliperWidth, LineEdgeInspOptions options)
	{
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
				// 追踪容忍度＝边缘追踪允许偏移的最大像素：相邻卡尺中心间距不超过该值可继续同一段。
				double gap = Distance(calipers[next], calipers[end]);
				if (gap <= options.TrackDistTol)
				{
					next++;
					continue;
				}
				break;
			}
			runs.Add(BuildRun(start, end, category[start], calipers, edges, reference, directionX, directionY,
				normalX, normalY, caliperHeight, caliperWidth));
			at = end + 1;
		}
		return runs;
	}

	private static double Distance(CaliperPlacement first, CaliperPlacement second)
	{
		double dx = first.CenterX - second.CenterX;
		double dy = first.CenterY - second.CenterY;
		return Math.Sqrt(dx * dx + dy * dy);
	}

	private static DefectRun BuildRun(int start, int end, int type, List<CaliperPlacement> calipers,
		List<EdgeHit> edges, LineSegment reference, double directionX, double directionY,
		double normalX, double normalY, double caliperHeight, double caliperWidth)
	{
		double uMin = double.MaxValue;
		double uMax = double.MinValue;
		double vMin = double.MaxValue;
		double vMax = double.MinValue;

		if (type == DefectTypeCrack)
		{
			// 断裂：失败卡尺以卡尺中心点作为边缘点；缺陷框沿法向覆盖卡尺搜索范围，便于显示与面积统计。
			for (int index = start; index <= end; index++)
			{
				EdgeHit hit = edges[index];
				double u = (hit.X - reference.StartX) * directionX + (hit.Y - reference.StartY) * directionY;
				uMin = Math.Min(uMin, u - caliperWidth / 2d);
				uMax = Math.Max(uMax, u + caliperWidth / 2d);
			}
			vMin = -caliperHeight / 2d;
			vMax = caliperHeight / 2d;
		}
		else
		{
			for (int index = start; index <= end; index++)
			{
				EdgeHit hit = edges[index];
				if (!hit.Found)
				{
					continue;
				}
				double u = (hit.X - reference.StartX) * directionX + (hit.Y - reference.StartY) * directionY;
				double v = (hit.X - reference.StartX) * normalX + (hit.Y - reference.StartY) * normalY;
				uMin = Math.Min(uMin, u);
				uMax = Math.Max(uMax, u);
				vMin = Math.Min(vMin, v);
				vMax = Math.Max(vMax, v);
			}
			if (uMin > uMax)
			{
				return null;
			}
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

	private static List<DefectRun> FilterRuns(List<DefectRun> runs, LineEdgeInspOptions options)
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

	private static LineSegment FitLine(List<EdgeHit> edges, int rejectNum, int rejectDist, LineSegment fallback)
	{
		List<Point2D> points = new List<Point2D>(edges.Count);
		foreach (EdgeHit hit in edges)
		{
			if (hit.Found)
			{
				points.Add(new Point2D(hit.X, hit.Y));
			}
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

	private static LineSegment RoiToLine(RoiBox? roi)
	{
		if (!roi.HasValue)
		{
			throw new InvalidOperationException(
				"直线边缘缺陷检测未启用标准输入时必须连接矩形 ROI（InputROI：roicenterx/roicentery/roiwidth/roiheight/roiangle）");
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
		// 图像坐标 Y 向下：轨迹方向 +90° 的法向（屏幕上偏右下）取 (-sin, cos)。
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
			double cos = Math.Abs(Math.Cos(caliper.AngleDeg * Math.PI / 180d)) * halfWidth
				+ Math.Abs(Math.Sin(caliper.AngleDeg * Math.PI / 180d)) * halfHeight;
			double sin = Math.Abs(Math.Sin(caliper.AngleDeg * Math.PI / 180d)) * halfWidth
				+ Math.Abs(Math.Cos(caliper.AngleDeg * Math.PI / 180d)) * halfHeight;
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
