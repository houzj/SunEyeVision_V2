using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.LineFind;

/// <summary>卡尺框：中心、宽（沿基线）、高（搜索长度）、角度（度，图像坐标顺时针为正）。</summary>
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

/// <summary>一次直线查找的输入参数（键名与 LineFindAlgorithm.xml 的 24 项一一对应）。</summary>
internal sealed class LineFindOptions
{
	public int FindMode { get; set; }

	public int EdgePolarity { get; set; }

	public int EdgeStrength { get; set; }

	public int KernelSize { get; set; }

	public int RayNum { get; set; }

	public bool RevertFindOrient { get; set; }

	public bool AngleNormalization { get; set; }

	public bool LineAngleEnable { get; set; }

	public double ExpectAngle { get; set; }

	public double RotateTolerance { get; set; }

	public int RejectNum { get; set; }

	public int RejectDist { get; set; }

	public int RegionWidth { get; set; }

	public int InitType { get; set; }

	public int FitFun { get; set; }

	public bool FitPointsLimitEnable { get; set; }

	public int FitPointsLimitLow { get; set; }

	public int FitPointsLimitHigh { get; set; }

	public bool AngleLimitEnable { get; set; }

	public double AngleLimitLow { get; set; }

	public double AngleLimitHigh { get; set; }

	public bool ScoreLimitEnable { get; set; }

	public double ScoreLimitLow { get; set; }

	public double ScoreLimitHigh { get; set; }
}

/// <summary>一次直线查找的结果（字段与 LineFindResult.cs 对齐，坐标用像素）。</summary>
internal sealed class LineFindOutcome
{
	public List<PointF> ContourPoints { get; } = new List<PointF>();

	public List<int> PointStatus { get; } = new List<int>();

	public List<CaliperBox> CaliperBoxes { get; } = new List<CaliperBox>();

	public List<CaliperBox> DetectCaliperBoxes { get; } = new List<CaliperBox>();

	public double StartX { get; set; }

	public double StartY { get; set; }

	public double EndX { get; set; }

	public double EndY { get; set; }

	public double AngleDegrees { get; set; }

	public double FitError { get; set; }

	public double DetectCenterX { get; set; }

	public double DetectCenterY { get; set; }

	public double DetectWidth { get; set; }

	public double DetectHeight { get; set; }

	public double DetectAngle { get; set; }

	public int KeptCount { get; set; }

	public bool Passed { get; set; }
}

/// <summary>
/// 直线查找算法：直线卡尺排布 → HALCON 卡尺求边 → 剔除超差点 → 直线拟合 → 判据。
///
/// 原厂算法在原生 <c>IMVSLineFindModu.dll</c>（IPP 自研库，不可反编译），本实现按参数语义等价重建：
/// 卡尺框沿 ROI 线段等分（比值 i/(N+1)）；每个卡尺的搜索方向垂直于基线，横向半宽取「Projection Width」；
/// 拟合用 HALCON <c>fit_line_contour_xld</c>，算法名映射见 <see cref="LineAlgorithm"/>。
/// 原生实现的亚像素插值、边缘挑选顺序与判据阈值属未确认项，见取证文档 §10.3。
/// </summary>
internal static class LineFindAlgorithm
{
	/// <summary>把 MONO8 图像数据转成 HALCON 图像；调用方负责释放。</summary>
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
	/// ROI 的归一化线卡尺转成像素坐标，并按卡尺数量排布卡尺框。
	/// 卡尺框沿基线宽度取「Projection Width」（原厂参数 RegionWidth，默认 5），
	/// 与测量矩形使用同一宽度口径（LineFindAlgorithmTab.xml:206-216）。
	/// 位置口径按原厂两端留边均分：卡尺中心 = 起点 + 全长 × (i+1)/(N+1)。
	/// 证据：①交互层 ROI 控件（原厂件逐行迁移）LineCaliperROI.DrawCaliper 的
	/// 排布步长 = (End−Start)/(CaliperNum+1)，即两端各留 1/(N+1) 空位；
	/// ②T3 实测原厂公式「卡尺高 = 距离÷21」（N=20 → ÷(N+1)）同口径；
	/// ③原厂两层（结果层/交互层）显示必然一致，故 native 输出与交互控件同口径。
	/// 旧口径 (i+0.5)/N 与交互层相差 ≈14.5px，即用户实测的两层卡尺错开。
	/// 旧注释「MVDLineFind.Net 全区 ROI 输出 (i+0.5)×64」待原厂实机复核（§遗留）。
	/// </summary>
	public static List<CaliperBox> BuildCaliperBoxes(RoiLineCaliper roi, int imageWidth, int imageHeight,
		int rayNum, double projectionWidth)
	{
		double startX = roi.fStartX * imageWidth;
		double startY = roi.fStartY * imageHeight;
		double endX = roi.fEndX * imageWidth;
		double endY = roi.fEndY * imageHeight;
		double boxHeight = roi.fHeight * imageHeight;

		double dx = endX - startX;
		double dy = endY - startY;
		double length = Math.Sqrt(dx * dx + dy * dy);
		if (!(length > 0))
		{
			throw new InvalidOperationException("直线查找的起点与终点重合，无法排布卡尺。");
		}
		if (!(boxHeight > 0))
		{
			throw new InvalidOperationException("直线卡尺的卡尺高无效，无法排布卡尺。");
		}
		if (rayNum < 2)
		{
			throw new InvalidOperationException($"卡尺数量必须大于等于 2，当前 {rayNum}。");
		}

		double angleDegrees = Math.Atan2(dy, dx) * 180d / Math.PI;
		var boxes = new List<CaliperBox>(rayNum);
		for (int index = 0; index < rayNum; index++)
		{
			double ratio = (index + 1) / (rayNum + 1.0);
			boxes.Add(new CaliperBox(startX + dx * ratio, startY + dy * ratio, projectionWidth, boxHeight, angleDegrees));
		}
		return boxes;
	}

	/// <summary>检测区域（原厂 ROI 输出）：线卡尺的中点、长度与卡尺高。</summary>
	public static void GetDetectionRect(RoiLineCaliper roi, int imageWidth, int imageHeight,
		out double centerX, out double centerY, out double width, out double height, out double angleDegrees)
	{
		double startX = roi.fStartX * imageWidth;
		double startY = roi.fStartY * imageHeight;
		double endX = roi.fEndX * imageWidth;
		double endY = roi.fEndY * imageHeight;
		double dx = endX - startX;
		double dy = endY - startY;
		centerX = (startX + endX) / 2d;
		centerY = (startY + endY) / 2d;
		width = Math.Sqrt(dx * dx + dy * dy);
		height = roi.fHeight * imageHeight;
		angleDegrees = Math.Atan2(dy, dx) * 180d / Math.PI;
	}

	public static LineFindOutcome Run(ImageData image, RoiLineCaliper roi, LineFindOptions options,
		Func<double, double, bool> isBlindArea = null)
	{
		List<CaliperBox> boxes = BuildCaliperBoxes(roi, image.Width, image.Height, options.RayNum,
			Math.Max(1, options.RegionWidth));
		using HObject himage = ToHImage(image);
		var edges = MeasureEdges(himage, boxes, options, image.Width, image.Height);
		if (isBlindArea != null)
		{
			// 屏蔽区“不进行检测”：落在屏蔽多边形内的边缘点不参与拟合。
			edges.RemoveAll(point => isBlindArea(point.X, point.Y));
		}
		if (edges.Count < 2)
		{
			throw new InvalidOperationException(
				$"只找到 {edges.Count} 个边缘点，无法拟合直线：请检查边缘阈值/极性/卡尺位置。");
		}

		FitResult fit = FitWithRejection(edges, options, out List<int> kept);
		fit = ExtendToRoiExtent(fit, roi, image.Width, image.Height);
		var outcome = new LineFindOutcome
		{
			StartX = fit.StartX,
			StartY = fit.StartY,
			EndX = fit.EndX,
			EndY = fit.EndY,
			AngleDegrees = fit.AngleDegrees,
			FitError = fit.Error,
			KeptCount = kept.Count
		};
		GetDetectionRect(roi, image.Width, image.Height,
			out double centerX, out double centerY, out double width, out double height, out double angle);
		outcome.DetectCenterX = centerX;
		outcome.DetectCenterY = centerY;
		outcome.DetectWidth = width;
		outcome.DetectHeight = height;
		outcome.DetectAngle = angle;

		outcome.CaliperBoxes.AddRange(boxes);
		// 有边缘点且未被剔除的卡尺 = 检测到的卡尺框。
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

		outcome.Passed = Judge(options, outcome.AngleDegrees, outcome.FitError, outcome.KeptCount);
		return outcome;
	}

	private static List<PointF> MeasureEdges(HObject image, List<CaliperBox> boxes, LineFindOptions options,
		int imageWidth, int imageHeight)
	{
		string transition = options.EdgePolarity switch
		{
			1 => "positive",
			2 => "negative",
			3 => "all",
			_ => throw new InvalidOperationException($"边缘极性取值无效：{options.EdgePolarity}")
		};
		double threshold = Math.Max(1, options.EdgeStrength);
		double sigma = Math.Max(0.4, options.KernelSize / 2d);
		double projectionHalfWidth = Math.Max(0.5, options.RegionWidth / 2d);

		var points = new List<PointF>(boxes.Count);
		foreach (CaliperBox box in boxes)
		{
			double radians = box.AngleDegrees * Math.PI / 180d;
			double normalX = -Math.Sin(radians);
			double normalY = Math.Cos(radians);
			double searchHalfLength = Math.Max(0.5, box.Height / 2d);
			double clampedSigma = Math.Clamp(sigma, 0.4, Math.Max(0.4, (box.Height - 1) / 6d));

			// 方向口径（实测 HALCON measure_pos 行为，不是按文档字面推断）：
			// 剖面沿测量矩形的 phi 方向、长度＝2*length1；length2 是垂直剖面的半宽。
			// 搜索方向＝宽轴 +90°（图像坐标顺时针为正），HALCON 取负，故 phi = -(angle + 90°)。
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
					double[] offsetArray = new double[count];
					for (int at = 0; at < count; at++)
					{
						offsetArray[at] = (columnArray[at] - box.CenterX) * normalX + (rowArray[at] - box.CenterY) * normalY;
					}
					int pick = Pick(options.FindMode, options.RevertFindOrient, amplitudeArray, offsetArray, count);
					if (pick < 0)
					{
						continue;
					}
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

	private static int Pick(int findMode, bool revert, double[] amplitudes, double[] offsets, int count)
	{
		switch (findMode)
		{
			case 1:
				return IndexOfMax(amplitudes, count);
			case 2:
				return revert ? count - 1 : 0;
			case 3:
				return revert ? 0 : count - 1;
			case 4:
				return IndexOfNearest(offsets, count);
			default:
				throw new InvalidOperationException($"边缘类型取值无效：{findMode}");
		}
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

	private static int IndexOfNearest(double[] values, int count)
	{
		int best = 0;
		for (int index = 1; index < count; index++)
		{
			if (Math.Abs(values[index]) < Math.Abs(values[best]))
			{
				best = index;
			}
		}
		return best;
	}

	/// <summary>剔除 + 拟合：按「剔除距离」挑超差点、按「剔除点数」限制每轮条数（0＝不限），最多三轮。</summary>
	private static FitResult FitWithRejection(List<PointF> edges, LineFindOptions options, out List<int> kept)
	{
		kept = Enumerable.Range(0, edges.Count).ToList();
		FitResult fit = default;
		for (int attempt = 0; ; attempt++)
		{
			if (kept.Count < 2)
			{
				throw new InvalidOperationException("剔除后剩余边缘点不足，无法拟合直线。");
			}
			PointF[] points = kept.Select(index => edges[index]).ToArray();
			fit = FitLine(points, options);
			if (attempt >= 2)
			{
				break;
			}
			double dx = fit.EndX - fit.StartX;
			double dy = fit.EndY - fit.StartY;
			double length = Math.Sqrt(dx * dx + dy * dy);
			if (!(length > 0))
			{
				break;
			}
			double normalX = -dy / length;
			double normalY = dx / length;
			var over = new List<(int Index, double Residual)>();
			for (int at = 0; at < points.Length; at++)
			{
				double residual = Math.Abs((points[at].X - fit.StartX) * normalX + (points[at].Y - fit.StartY) * normalY);
				if (residual > options.RejectDist)
				{
					over.Add((kept[at], residual));
				}
			}
			int take = options.RejectNum == 0 ? over.Count : Math.Min(options.RejectNum, over.Count);
			take = Math.Min(take, kept.Count - 2);
			if (take <= 0)
			{
				break;
			}
			foreach ((int Index, double _) in over.OrderByDescending(item => item.Residual).Take(take))
			{
				kept.Remove(Index);
			}
		}

		double angle = fit.AngleDegrees;
		if (options.AngleNormalization && angle <= -90d)
		{
			angle += 180d;
		}
		else if (options.AngleNormalization && angle > 90d)
		{
			angle -= 180d;
		}
		return new FitResult(fit.StartX, fit.StartY, fit.EndX, fit.EndY, angle, fit.Error);
	}

	/// <summary>
	/// 直线拟合：用 HALCON <c>fit_line_contour_xld</c>。算法名映射按本方既有实现固定：
	/// 初始拟合 1=全局 algebraic、2=局部 geometric；拟合方式 2/3 落 huber/tukey。
	/// </summary>
	private static FitResult FitLine(IReadOnlyList<PointF> edges, LineFindOptions options)
	{
		double cx = edges.Average(edge => edge.X);
		double cy = edges.Average(edge => edge.Y);
		string algorithm = LineAlgorithm(options.InitType, options.FitFun);
		using var rows = new HTuple(edges.Select(edge => edge.Y - cy).ToArray());
		using var columns = new HTuple(edges.Select(edge => edge.X - cx).ToArray());
		HOperatorSet.GenContourPolygonXld(out HObject contour, rows, columns);
		using (contour)
		{
			HOperatorSet.FitLineContourXld(contour, algorithm, -1, 0, 3, 2.0,
				out HTuple rowBegin, out HTuple columnBegin, out HTuple rowEnd, out HTuple columnEnd,
				out HTuple normalRow, out HTuple normalColumn, out HTuple distance);
			try
			{
				if (normalRow.Length != 1 || normalColumn.Length != 1 || distance.Length != 1)
				{
					throw new InvalidOperationException($"{algorithm} 未返回唯一的直线方程。");
				}
				double norm = Math.Sqrt(normalRow.D * normalRow.D + normalColumn.D * normalColumn.D);
				if (!double.IsFinite(norm) || norm < 1e-12 || !double.IsFinite(distance.D))
				{
					throw new InvalidOperationException($"{algorithm} 返回了无效的直线方程。");
				}
				double nx = normalColumn.D / norm;
				double ny = normalRow.D / norm;
				double offset = distance.D / norm;
				double error = Math.Sqrt(edges.Average(edge =>
				{
					double residual = (edge.X - cx) * nx + (edge.Y - cy) * ny - offset;
					return residual * residual;
				}));
				double startX = cx + columnBegin.D;
				double startY = cy + rowBegin.D;
				double endX = cx + columnEnd.D;
				double endY = cy + rowEnd.D;
				if (!double.IsFinite(error) || (startX == endX && startY == endY))
				{
					throw new InvalidOperationException($"{algorithm} 返回了退化的直线段。");
				}
				double angle = Math.Atan2(endY - startY, endX - startX) * 180d / Math.PI;
				return new FitResult(startX, startY, endX, endY, angle, error);
			}
			finally
			{
				rowBegin.Dispose();
				columnBegin.Dispose();
				rowEnd.Dispose();
				columnEnd.Dispose();
				normalRow.Dispose();
				normalColumn.Dispose();
				distance.Dispose();
			}
		}
	}

	/// <summary>
	/// 把拟合出的直线延伸到 ROI 全长：原厂算法输出的直线起终点是 ROI 起终点在拟合直线上的截点，
	/// 不是首末边缘点。实测 MVDLineFind.Net 默认全区 ROI（1280×960）输出直线
	/// 起点 X=0、终点 X=1279，而首末边缘点并不在图像边缘。
	/// 截点取「过 ROI 端点、垂直于 ROI 走向的平面」与拟合直线的交点；全屏 ROI 的右/下边界
	/// 归一化到 1.0 即像素 W/H，原厂输出落在像素范围 [0,W-1]×[0,H-1]（终点 1279=W-1），
	/// 因此再把截点沿途裁剪到像素边界，直线走向不变。
	/// </summary>
	private static FitResult ExtendToRoiExtent(FitResult fit, RoiLineCaliper roi, int imageWidth, int imageHeight)
	{
		double roiStartX = roi.fStartX * imageWidth;
		double roiStartY = roi.fStartY * imageHeight;
		double roiEndX = roi.fEndX * imageWidth;
		double roiEndY = roi.fEndY * imageHeight;
		double roiDx = roiEndX - roiStartX;
		double roiDy = roiEndY - roiStartY;
		double roiLength = Math.Sqrt(roiDx * roiDx + roiDy * roiDy);
		double fitDx = fit.EndX - fit.StartX;
		double fitDy = fit.EndY - fit.StartY;
		double fitLength = Math.Sqrt(fitDx * fitDx + fitDy * fitDy);
		if (!(roiLength > 0) || !(fitLength > 0))
		{
			return fit;
		}
		double dirX = roiDx / roiLength;
		double dirY = roiDy / roiLength;
		double fitDirX = fitDx / fitLength;
		double fitDirY = fitDy / fitLength;
		double denominator = fitDirX * dirX + fitDirY * dirY;
		if (Math.Abs(denominator) < 1e-6)
		{
			// 拟合直线与 ROI 走向垂直：无法用 ROI 端点截取，保持拟合得到的线段。
			return fit;
		}
		double startT = ((roiStartX - fit.StartX) * dirX + (roiStartY - fit.StartY) * dirY) / denominator;
		double endT = ((roiEndX - fit.StartX) * dirX + (roiEndY - fit.StartY) * dirY) / denominator;
		double lowT = double.NegativeInfinity;
		double highT = double.PositiveInfinity;
		if (!ClipToPixelRange(fit.StartX, fitDirX, imageWidth - 1, ref lowT, ref highT)
			|| !ClipToPixelRange(fit.StartY, fitDirY, imageHeight - 1, ref lowT, ref highT))
		{
			throw new InvalidOperationException("拟合直线不在图像像素范围内，无法给出端点。");
		}
		startT = Math.Min(Math.Max(startT, lowT), highT);
		endT = Math.Min(Math.Max(endT, lowT), highT);
		return new FitResult(
			fit.StartX + fitDirX * startT,
			fit.StartY + fitDirY * startT,
			fit.StartX + fitDirX * endT,
			fit.StartY + fitDirY * endT,
			fit.AngleDegrees,
			fit.Error);
	}

	/// <summary>把直线参数 t 的可行范围收紧到某一轴的像素区间 [0, max]（方向分量为 0 时只检查原点）。</summary>
	private static bool ClipToPixelRange(double origin, double direction, double max, ref double low, ref double high)
	{
		if (Math.Abs(direction) < 1e-9)
		{
			return origin >= 0 && origin <= max;
		}
		double first = (0 - origin) / direction;
		double second = (max - origin) / direction;
		if (first > second)
		{
			double temp = first;
			first = second;
			second = temp;
		}
		low = Math.Max(low, first);
		high = Math.Min(high, second);
		return low <= high;
	}

	private static string LineAlgorithm(int initType, int fitFun)
	{
		switch (fitFun)
		{
			case 1:
				return initType == 1 ? "algebraic" : "geometric";
			case 2:
				return "huber";
			case 3:
				return "tukey";
			default:
				throw new InvalidOperationException($"拟合方式取值无效：{fitFun}");
		}
	}

	private static bool Judge(LineFindOptions options, double angle, double fitError, int keptCount)
	{
		if (options.FitPointsLimitEnable && (keptCount < options.FitPointsLimitLow || keptCount > options.FitPointsLimitHigh))
		{
			return false;
		}
		if (options.AngleLimitEnable && (angle < options.AngleLimitLow || angle > options.AngleLimitHigh))
		{
			return false;
		}
		if (options.ScoreLimitEnable && (fitError < options.ScoreLimitLow || fitError > options.ScoreLimitHigh))
		{
			return false;
		}
		if (options.LineAngleEnable && AngleDifference(angle, options.ExpectAngle) > options.RotateTolerance)
		{
			return false;
		}
		return true;
	}

	private static double AngleDifference(double left, double right)
	{
		return Math.Abs(((left - right) % 360d + 540d) % 360d - 180d);
	}

	private readonly struct FitResult
	{
		public FitResult(double startX, double startY, double endX, double endY, double angleDegrees, double error)
		{
			StartX = startX;
			StartY = startY;
			EndX = endX;
			EndY = endY;
			AngleDegrees = angleDegrees;
			Error = error;
		}

		public double StartX { get; }

		public double StartY { get; }

		public double EndX { get; }

		public double EndY { get; }

		public double AngleDegrees { get; }

		public double Error { get; }
	}
}
