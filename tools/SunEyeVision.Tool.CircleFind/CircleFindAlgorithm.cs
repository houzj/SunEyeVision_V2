using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.CircleFind;

/// <summary>卡尺框：中心、宽（沿切向）、高（沿径向的搜索长度）、角度（度，图像坐标顺时针为正）。</summary>
internal readonly struct CaliperBox
{
	public CaliperBox(double centerX, double centerY, double width, double height, double angleDegrees)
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

/// <summary>卡尺排布所在的环形搜索带（像素坐标）。</summary>
internal sealed class SearchAnnulus
{
	public double CenterX { get; init; }

	public double CenterY { get; init; }

	public double InnerRadius { get; init; }

	public double OuterRadius { get; init; }

	/// <summary>起始角（度，图像坐标顺时针为正）。</summary>
	public double StartAngle { get; init; }

	/// <summary>角度跨度（度，正值顺时针）；360 表示整圆。</summary>
	public double AngleExtend { get; init; }

	public double MidRadius => (InnerRadius + OuterRadius) / 2d;

	public double Band => OuterRadius - InnerRadius;
}

/// <summary>一次圆查找的输入参数（键名与 CircleFindAlgorithm.xml 声明一致）。</summary>
internal sealed class CircleFindOptions
{
	public int FindMode { get; set; }

	public int EdgePolarity { get; set; }

	public int EdgeThresh { get; set; }

	public int EdgeWidth { get; set; }

	public int RadNum { get; set; }

	public int RejectNum { get; set; }

	public bool CoarseDetectFlag { get; set; }

	public int CCDSampleScale { get; set; }

	public int CCDCircleThresh { get; set; }

	public int RejectDist { get; set; }

	public int ProLength { get; set; }

	public int InitType { get; set; }

	public int FitFun { get; set; }

	public bool RadiusLimitEnable { get; set; }

	public double RadiusLimitLow { get; set; }

	public double RadiusLimitHigh { get; set; }

	public bool CenterXLimitEnable { get; set; }

	public double CenterXLimitLow { get; set; }

	public double CenterXLimitHigh { get; set; }

	public bool CenterYLimitEnable { get; set; }

	public double CenterYLimitLow { get; set; }

	public double CenterYLimitHigh { get; set; }

	public bool FitErrorLimitEnable { get; set; }

	public double FitErrorLimitLow { get; set; }

	public double FitErrorLimitHigh { get; set; }

	public bool FitPointsLimitEnable { get; set; }

	public int FitPointsLimitLow { get; set; }

	public int FitPointsLimitHigh { get; set; }

	/// <summary>
	/// 运行参数页的半径搜索范围（MinRadius/MaxRadius，范围 [1,10000]）。
	/// 原厂 Algorithm.xml 把这两项注释掉（未声明默认值），即默认链不消费；
	/// 仅当用户在参数页写入后才参与初定位判据，未写入时为 null。
	/// </summary>
	public int? MinRadius { get; set; }

	public int? MaxRadius { get; set; }
}

/// <summary>一次圆查找的结果（字段与 CircleFindResult.cs 对齐，坐标用像素）。</summary>
internal sealed class CircleFindOutcome
{
	public List<PointF> ContourPoints { get; } = new List<PointF>();

	public List<int> PointStatus { get; } = new List<int>();

	public List<CaliperBox> CaliperBoxes { get; } = new List<CaliperBox>();

	public List<CaliperBox> DetectCaliperBoxes { get; } = new List<CaliperBox>();

	public double CircleCenterX { get; set; }

	public double CircleCenterY { get; set; }

	public double CircleRadius { get; set; }

	public double FitError { get; set; }

	public double DetectAnnulusCenterX { get; set; }

	public double DetectAnnulusCenterY { get; set; }

	public double DetectAnnulusInnerRadius { get; set; }

	public double DetectAnnulusOuterRadius { get; set; }

	public double DetectAnnulusStartAngle { get; set; }

	public double DetectAnnulusAngleExtend { get; set; }

	public int KeptCount { get; set; }

	public bool Passed { get; set; }
}

/// <summary>
/// 圆查找算法：搜索带内排布径向卡尺 → HALCON 卡尺求边 → 剔除超差点 → 圆拟合 → 判据。
///
/// 原厂算法在原生 <c>IMVSCircleFindModu.dll</c>（自研库，不可反编译），本实现按参数语义等价重建：
/// 卡尺沿环形带中径等分排布、搜索方向沿径向，卡尺切向宽度取「投影宽度」（ProLength，默认 5）；
/// 拟合用 HALCON <c>fit_circle_contour_xld</c>，算法名映射见 <see cref="CircleAlgorithm"/>。
/// 半径/距离归一化到像素的口径（除以图宽）、初定位（CoarseDetectFlag）的检测子算法、
/// 亚像素插值与边缘挑选顺序属未确认项，与直线查找同口径登记（取证文档 §10.3）。
/// </summary>
internal static class CircleFindAlgorithm
{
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

	/// <summary>
	/// 圆形卡尺 ROI（归一化）→ 像素搜索带。半径与带宽按图宽归一化还原（未确认口径），
	/// 角度按度；跨度 0 或起止角相等视为整圆。
	/// </summary>
	public static SearchAnnulus AnnulusFromRoi(RoiCircleCaliper roi, int imageWidth, int imageHeight)
	{
		double centerX = roi.fCenterX * imageWidth;
		double centerY = roi.fCenterY * imageHeight;
		double outer = roi.fOutterRadius * imageWidth;
		if (!(outer > 0))
		{
			throw new InvalidOperationException("圆形卡尺的外半径无效，无法排布卡尺。");
		}
		double band = roi.fHeight > 0 ? roi.fHeight * imageWidth : outer / 2d;
		double inner = Math.Max(1d, outer - band);
		double start = roi.fStartAngle;
		double extend = Math.Abs(roi.fEndAngle - roi.fStartAngle);
		if (extend < 1e-3)
		{
			extend = 360d;
		}
		return new SearchAnnulus
		{
			CenterX = centerX,
			CenterY = centerY,
			InnerRadius = inner,
			OuterRadius = outer,
			StartAngle = start,
			AngleExtend = extend
		};
	}

	/// <summary>
	/// 弧形卡尺 ROI（三点弧：起点/终点/半径）→ 像素搜索带。
	/// 圆心在起点-终点连线的垂直平分线上，距两端点 fRadius；走大弧/顺时针由 nLargeArc/nClockWise 决定。
	/// </summary>
	public static SearchAnnulus AnnulusFromSectorRoi(RoiSectorCaliper roi, int imageWidth, int imageHeight)
	{
		double startX = roi.fStartX * imageWidth;
		double startY = roi.fStartY * imageHeight;
		double endX = roi.fEndX * imageWidth;
		double endY = roi.fEndY * imageHeight;
		double radius = roi.fRadius * imageWidth;
		if (!(radius > 0))
		{
			throw new InvalidOperationException("弧形卡尺的半径无效，无法排布卡尺。");
		}
		double midX = (startX + endX) / 2d;
		double midY = (startY + endY) / 2d;
		double dx = endX - startX;
		double dy = endY - startY;
		double chord = Math.Sqrt(dx * dx + dy * dy);
		if (!(chord > 0))
		{
			throw new InvalidOperationException("弧形卡尺的起点与终点重合，无法确定圆心。");
		}
		if (chord > 2d * radius)
		{
			throw new InvalidOperationException($"弧形卡尺的半径 {radius:F1} 小于弦长一半 {chord / 2d:F1}，无法确定圆心。");
		}
		double half = Math.Sqrt(Math.Max(0d, radius * radius - (chord / 2d) * (chord / 2d)));
		double verticalX = -dy / chord;
		double verticalY = dx / chord;
		double centerX = midX + verticalX * half;
		double centerY = midY + verticalY * half;
		// nClockWise 选择圆心在弦的哪一侧（图像坐标顺时针为正）。
		if (roi.nClockWise == 0)
		{
			centerX = midX - verticalX * half;
			centerY = midY - verticalY * half;
		}
		double startAngle = Math.Atan2(startY - centerY, startX - centerX) * 180d / Math.PI;
		double endAngle = Math.Atan2(endY - centerY, endX - centerX) * 180d / Math.PI;
		double extend = NormalizeSpan(endAngle - startAngle, roi.nLargeArc != 0);
		double band = roi.fHeight > 0 ? roi.fHeight * imageWidth : radius / 2d;
		return new SearchAnnulus
		{
			CenterX = centerX,
			CenterY = centerY,
			InnerRadius = Math.Max(1d, radius - band),
			OuterRadius = radius,
			StartAngle = startAngle,
			AngleExtend = extend
		};
	}

	/// <summary>把角度差归一到 (0,720) 的有向跨度，按是否走大弧取 >180 或 <180 的解。</summary>
	private static double NormalizeSpan(double deltaDegrees, bool largeArc)
	{
		double delta = deltaDegrees % 360d;
		if (delta < 0)
		{
			delta += 360d;
		}
		if (largeArc && delta < 180d)
		{
			return delta + 360d;
		}
		if (!largeArc && delta == 0d)
		{
			return 360d;
		}
		return delta;
	}

	/// <summary>按卡尺数量沿中径等分排布卡尺框：位置 (i+0.5)/N，切向宽 ProLength，径向长为带宽。</summary>
	public static List<CaliperBox> BuildCaliperBoxes(SearchAnnulus annulus, int radNum, double projectionWidth)
	{
		if (!(annulus.Band > 0))
		{
			throw new InvalidOperationException("圆形搜索带厚度无效，无法排布卡尺。");
		}
		if (radNum < 3)
		{
			throw new InvalidOperationException($"卡尺数量必须大于等于 3，当前 {radNum}。");
		}
		var boxes = new List<CaliperBox>(radNum);
		for (int index = 0; index < radNum; index++)
		{
			double angle = annulus.StartAngle + annulus.AngleExtend * ((index + 0.5) / radNum);
			double radians = angle * Math.PI / 180d;
			boxes.Add(new CaliperBox(
				annulus.CenterX + annulus.MidRadius * Math.Cos(radians),
				annulus.CenterY + annulus.MidRadius * Math.Sin(radians),
				projectionWidth,
				annulus.Band,
				angle + 90d));
		}
		return boxes;
	}

	/// <summary>检测区域（原厂 ROIAnnulus 输出）：搜索带的圆心、内外径与角度范围。</summary>
	public static void GetDetectionAnnulus(SearchAnnulus annulus,
		out double centerX, out double centerY, out double inner, out double outer,
		out double startAngle, out double angleExtend)
	{
		centerX = annulus.CenterX;
		centerY = annulus.CenterY;
		inner = annulus.InnerRadius;
		outer = annulus.OuterRadius;
		startAngle = annulus.StartAngle;
		angleExtend = annulus.AngleExtend;
	}

	public static CircleFindOutcome Run(ImageData image, SearchAnnulus annulus, CircleFindOptions options,
		Func<double, double, bool> isBlindArea = null)
	{
		List<CaliperBox> boxes = BuildCaliperBoxes(annulus, options.RadNum, Math.Max(1, options.ProLength));
		using HObject himage = ToHImage(image);
		var edges = MeasureEdges(himage, boxes, options, image.Width, image.Height);
		if (isBlindArea != null)
		{
			// 屏蔽区“不进行检测”：落在屏蔽多边形内的边缘点不参与拟合。
			edges.RemoveAll(point => isBlindArea(point.X, point.Y));
		}
		if (edges.Count < 3)
		{
			throw new InvalidOperationException(
				$"只找到 {edges.Count} 个边缘点，无法拟合圆：请检查边缘阈值/极性/卡尺位置。");
		}

		List<int> kept = FitWithRejection(edges, options, out double centerX, out double centerY, out double radius, out double error);
		var outcome = new CircleFindOutcome
		{
			CircleCenterX = centerX,
			CircleCenterY = centerY,
			CircleRadius = radius,
			FitError = error,
			KeptCount = kept.Count
		};
		GetDetectionAnnulus(annulus,
			out double annulusCenterX, out double annulusCenterY, out double inner, out double outer,
			out double startAngle, out double extend);
		outcome.DetectAnnulusCenterX = annulusCenterX;
		outcome.DetectAnnulusCenterY = annulusCenterY;
		outcome.DetectAnnulusInnerRadius = inner;
		outcome.DetectAnnulusOuterRadius = outer;
		outcome.DetectAnnulusStartAngle = startAngle;
		outcome.DetectAnnulusAngleExtend = extend;

		outcome.CaliperBoxes.AddRange(boxes);
		foreach (int index in kept)
		{
			outcome.DetectCaliperBoxes.Add(boxes[Math.Min(index, boxes.Count - 1)]);
		}
		var keptSet = new HashSet<int>(kept);
		for (int index = 0; index < edges.Count; index++)
		{
			outcome.ContourPoints.Add(edges[index]);
			outcome.PointStatus.Add(keptSet.Contains(index) ? 1 : 0);
		}

		outcome.Passed = Judge(options, outcome);
		return outcome;
	}

	/// <summary>
	/// 初定位：全屏/矩形检测区域内自动找圆，返回其外接搜索带。
	/// 原厂初定位（CoarseDetectFlag/CCDSampleScale/CCDCircleThresh）的检测子算法属未确认项；
	/// 本实现按语义重建：按 CCDSampleScale 下采样 → Canny 亚像素边缘 → 圆形度筛选 → 取圆心距搜索带
	/// 中心（或图像中心）最近且半径在半径范围内的候选。CCDCircleThresh 越大敏感度越高，映射为
	/// 越低的 Canny 阈值（[1,1000] → 高阈值 [40,4]）。
	/// </summary>
	public static SearchAnnulus CoarseDetect(ImageData image, CircleFindOptions options,
		double? regionCenterX, double? regionCenterY, double? regionWidth, double? regionHeight, double? regionAngle)
	{
		int scale = Math.Clamp(Math.Max(1, options.CCDSampleScale), 1, 8);
		double highThreshold = Math.Clamp(40d - options.CCDCircleThresh / 25d, 2d, 40d);
		using HObject himage = ToHImage(image);
		int smallWidth = Math.Max(64, image.Width / scale);
		int smallHeight = Math.Max(64, image.Height / scale);
		HOperatorSet.ZoomImageSize(himage, out HObject small, smallWidth, smallHeight, "constant");
		using (small)
		{
			HOperatorSet.EdgesSubPix(small, out HObject contours, "canny", 1.1, highThreshold / 4d, highThreshold);
			using (contours)
			{
				HOperatorSet.SelectShapeXld(contours, out HObject circular, "circularity", "and",
					Math.Max(0.25, 0.9 - options.CCDCircleThresh / 1000d * 0.6), 1.0);
				using (circular)
				{
					int count = circular.CountObj();
					if (count == 0)
					{
						throw new InvalidOperationException(
							"初定位未找到圆形轮廓：请检查圆定位敏感度/下采样系数，或改用圆形卡尺 ROI。");
					}
					double focusX = regionCenterX ?? image.Width / 2d;
					double focusY = regionCenterY ?? image.Height / 2d;
					double bestScore = double.MaxValue;
					double bestX = 0, bestY = 0, bestR = 0;
					bool found = false;
					for (int index = 1; index <= count; index++)
					{
						using HObject candidate = circular.SelectObj(index);
						HOperatorSet.FitCircleContourXld(candidate, "algebraic", -1, 0, 0, 3, 2.0,
							out HTuple row, out HTuple column, out HTuple radius,
							out HTuple startPhi, out HTuple endPhi, out HTuple pointOrder);
						using (row)
						using (column)
						using (radius)
						using (startPhi)
						using (endPhi)
						using (pointOrder)
						{
							double candidateRadius = radius.D * scale;
							if (options.MinRadius.HasValue && candidateRadius < options.MinRadius.Value)
							{
								continue;
							}
							if (options.MaxRadius.HasValue && candidateRadius > options.MaxRadius.Value)
							{
								continue;
							}
							double candidateX = column.D * scale;
							double candidateY = row.D * scale;
							if (regionWidth.HasValue && regionWidth.Value > 0)
							{
								// 候选圆心必须落在矩形检测区域内（角度未参与粗判）。
								if (!IsInsideBox(candidateX, candidateY, focusX, focusY,
									regionWidth.Value, regionHeight ?? 0, regionAngle ?? 0))
								{
									continue;
								}
							}
							double score = Math.Abs(candidateX - focusX) + Math.Abs(candidateY - focusY);
							if (score < bestScore)
							{
								bestScore = score;
								bestX = candidateX;
								bestY = candidateY;
								bestR = candidateRadius;
								found = true;
							}
						}
					}
					if (!found)
					{
						throw new InvalidOperationException(
							"初定位未找到满足半径/区域条件的圆形轮廓：请检查半径范围或改用圆形卡尺 ROI。");
					}
					double band = Math.Max(12d, bestR * 0.2d);
					return new SearchAnnulus
					{
						CenterX = bestX,
						CenterY = bestY,
						InnerRadius = Math.Max(1d, bestR - band / 2d),
						OuterRadius = bestR + band / 2d,
						StartAngle = 0d,
						AngleExtend = 360d
					};
				}
			}
		}
	}

	private static bool IsInsideBox(double x, double y, double centerX, double centerY,
		double width, double height, double angleDegrees)
	{
		double radians = angleDegrees * Math.PI / 180d;
		double dx = x - centerX;
		double dy = y - centerY;
		double localX = dx * Math.Cos(radians) + dy * Math.Sin(radians);
		double localY = -dx * Math.Sin(radians) + dy * Math.Cos(radians);
		return Math.Abs(localX) <= width / 2d && (height <= 0 || Math.Abs(localY) <= height / 2d);
	}

	private static List<PointF> MeasureEdges(HObject image, List<CaliperBox> boxes, CircleFindOptions options,
		int imageWidth, int imageHeight)
	{
		string transition = options.EdgePolarity switch
		{
			1 => "positive",
			2 => "negative",
			3 => "all",
			_ => throw new InvalidOperationException($"边缘极性取值无效：{options.EdgePolarity}")
		};
		double threshold = Math.Max(1, options.EdgeThresh);
		double sigma = Math.Max(0.4, options.EdgeWidth / 2d);
		double projectionHalfWidth = Math.Max(0.5, options.ProLength / 2d);

		var points = new List<PointF>(boxes.Count);
		foreach (CaliperBox box in boxes)
		{
			double radians = box.AngleDegrees * Math.PI / 180d;
			double normalX = -Math.Sin(radians);
			double normalY = Math.Cos(radians);
			double searchHalfLength = Math.Max(0.5, box.Height / 2d);
			double clampedSigma = Math.Clamp(sigma, 0.4, Math.Max(0.4, (box.Height - 1) / 6d));

			// 与直线查找同一方向口径：剖面沿测量矩形 phi 方向、长度＝2*length1；
			// phi = -(angle + 90°)（图像坐标顺时针为正，HALCON 取负）。
			double phi = -(box.AngleDegrees + 90d) * Math.PI / 180d;
			HOperatorSet.GenMeasureRectangle2(box.CenterY, box.CenterX, phi,
				searchHalfLength, projectionHalfWidth, imageWidth, imageHeight, "bilinear", out HTuple measure);
			try
			{
				HOperatorSet.MeasurePos(image, measure, clampedSigma, threshold, transition, "all",
					out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple distances);
				try
				{
					int count = rows.Length;
					if (count == 0)
					{
						continue;
					}
					double[] rowArray = rows.DArr;
					double[] columnArray = columns.DArr;
					double[] amplitudeArray = amplitudes.DArr;
					int pick = options.FindMode switch
					{
						1 => IndexOfMax(amplitudeArray, count),
						2 => count - 1,
						3 => 0,
						_ => throw new InvalidOperationException($"边缘类型取值无效：{options.FindMode}")
					};
					points.Add(new PointF((float)columnArray[pick], (float)rowArray[pick]));
				}
				finally
				{
					rows.Dispose();
					columns.Dispose();
					amplitudes.Dispose();
					distances.Dispose();
				}
			}
			finally
			{
				HOperatorSet.CloseMeasure(measure);
				measure.Dispose();
			}
		}
		return points;
	}

	private static int IndexOfMax(double[] values, int count)
	{
		int best = 0;
		for (int index = 1; index < count; index++)
		{
			if (values[index] > values[best])
			{
				best = index;
			}
		}
		return best;
	}

	/// <summary>剔除 + 拟合：按「剔除距离」挑超差点、按「剔除点数」限制每轮条数（0＝不限），最多三轮。</summary>
	private static List<int> FitWithRejection(List<PointF> edges, CircleFindOptions options,
		out double centerX, out double centerY, out double radius, out double fitError)
	{
		var kept = Enumerable.Range(0, edges.Count).ToList();
		for (int attempt = 0; ; attempt++)
		{
			if (kept.Count < 3)
			{
				throw new InvalidOperationException("剔除后剩余边缘点不足，无法拟合圆。");
			}
			PointF[] points = kept.Select(index => edges[index]).ToArray();
			CircleFit fit = FitCircle(points, options);
			centerX = fit.CenterX;
			centerY = fit.CenterY;
			radius = fit.Radius;
			fitError = fit.Error;
			if (attempt >= 2)
			{
				break;
			}
			var over = new List<(int Index, double Residual)>();
			for (int at = 0; at < points.Length; at++)
			{
				double residual = Math.Abs(
					Math.Sqrt(Math.Pow(points[at].X - fit.CenterX, 2d) + Math.Pow(points[at].Y - fit.CenterY, 2d)) - fit.Radius);
				if (residual > options.RejectDist)
				{
					over.Add((kept[at], residual));
				}
			}
			int take = options.RejectNum == 0 ? over.Count : Math.Min(options.RejectNum, over.Count);
			take = Math.Min(take, kept.Count - 3);
			if (take <= 0)
			{
				break;
			}
			foreach ((int Index, double _) in over.OrderByDescending(item => item.Residual).Take(take))
			{
				kept.Remove(Index);
			}
		}
		return kept;
	}

	/// <summary>
	/// 圆拟合：用 HALCON <c>fit_circle_contour_xld</c>。
	/// 初始拟合 1=全局(ALS)→algebraic、2=局部(LLS)→geometric；拟合方式 2/3 落 ahuber/atukey。
	/// </summary>
	private static CircleFit FitCircle(IReadOnlyList<PointF> edges, CircleFindOptions options)
	{
		string algorithm = CircleAlgorithm(options.InitType, options.FitFun);
		using var rows = new HTuple(edges.Select(edge => (double)edge.Y).ToArray());
		using var columns = new HTuple(edges.Select(edge => (double)edge.X).ToArray());
		HOperatorSet.GenContourPolygonXld(out HObject contour, rows, columns);
		using (contour)
		{
			HOperatorSet.FitCircleContourXld(contour, algorithm, -1, 0, 0, 3, 2.0,
				out HTuple row, out HTuple column, out HTuple radius,
				out HTuple startPhi, out HTuple endPhi, out HTuple pointOrder);
			try
			{
				if (row.Length != 1 || column.Length != 1 || radius.Length != 1)
				{
					throw new InvalidOperationException($"{algorithm} 未返回唯一的圆方程。");
				}
				if (!double.IsFinite(row.D) || !double.IsFinite(column.D) || !(radius.D > 0))
				{
					throw new InvalidOperationException($"{algorithm} 返回了无效的圆方程。");
				}
				double error = Math.Sqrt(edges.Average(edge =>
				{
					double residual = Math.Sqrt(Math.Pow(edge.X - column.D, 2d) + Math.Pow(edge.Y - row.D, 2d)) - radius.D;
					return residual * residual;
				}));
				if (!double.IsFinite(error))
				{
					throw new InvalidOperationException($"{algorithm} 返回了无效的拟合误差。");
				}
				return new CircleFit(column.D, row.D, radius.D, error);
			}
			finally
			{
				row.Dispose();
				column.Dispose();
				radius.Dispose();
			}
		}
	}

	private static string CircleAlgorithm(int initType, int fitFun)
	{
		switch (fitFun)
		{
			case 1:
				return initType == 1 ? "algebraic" : "geometric";
			case 2:
				return "ahuber";
			case 3:
				return "atukey";
			default:
				throw new InvalidOperationException($"拟合方式取值无效：{fitFun}");
		}
	}

	private static bool Judge(CircleFindOptions options, CircleFindOutcome outcome)
	{
		if (options.RadiusLimitEnable && (outcome.CircleRadius < options.RadiusLimitLow || outcome.CircleRadius > options.RadiusLimitHigh))
		{
			return false;
		}
		if (options.CenterXLimitEnable && (outcome.CircleCenterX < options.CenterXLimitLow || outcome.CircleCenterX > options.CenterXLimitHigh))
		{
			return false;
		}
		if (options.CenterYLimitEnable && (outcome.CircleCenterY < options.CenterYLimitLow || outcome.CircleCenterY > options.CenterYLimitHigh))
		{
			return false;
		}
		if (options.FitErrorLimitEnable && (outcome.FitError < options.FitErrorLimitLow || outcome.FitError > options.FitErrorLimitHigh))
		{
			return false;
		}
		if (options.FitPointsLimitEnable && (outcome.KeptCount < options.FitPointsLimitLow || outcome.KeptCount > options.FitPointsLimitHigh))
		{
			return false;
		}
		return true;
	}

	private readonly struct CircleFit
	{
		public CircleFit(double centerX, double centerY, double radius, double error)
		{
			CenterX = centerX;
			CenterY = centerY;
			Radius = radius;
			Error = error;
		}

		public double CenterX { get; }

		public double CenterY { get; }

		public double Radius { get; }

		public double Error { get; }
	}
}
