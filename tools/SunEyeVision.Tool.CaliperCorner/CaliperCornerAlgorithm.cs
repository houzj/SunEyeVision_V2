using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.CaliperCorner;

/// <summary>像素坐标点（X=列、Y=行）。</summary>
public sealed class CaliperCornerPoint
{
	public CaliperCornerPoint(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }

	public double Y { get; }
}

/// <summary>一条拟合直线段（起点 + 终点 + 角度，图像坐标顺时针为正）。</summary>
public sealed class CaliperCornerLine
{
	public CaliperCornerLine(double startX, double startY, double endX, double endY, double angleDegrees)
	{
		StartX = startX;
		StartY = startY;
		EndX = endX;
		EndY = endY;
		AngleDegrees = angleDegrees;
	}

	public double StartX { get; }

	public double StartY { get; }

	public double EndX { get; }

	public double EndY { get; }

	public double AngleDegrees { get; }

	public double DirectionX => EndX - StartX;

	public double DirectionY => EndY - StartY;
}

/// <summary>
/// 卡尺矩形（像素坐标）：中心、宽（ROI 宽度轴）、高（ROI 高度轴）、角度（宽度轴，顺时针为正）。
/// 原厂 RoiBox 口径：中心/宽高为归一化值，角度为度
/// （framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/RoiBox.cs:14-24）。
/// </summary>
public sealed class CaliperCornerBox
{
	public CaliperCornerBox(double centerX, double centerY, double width, double height, double angleDegrees)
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

/// <summary>单个测量矩形（像素坐标；AngleDegrees 为直线走向，剖面沿其 +90° 方向）。</summary>
public sealed class CaliperCornerCaliper
{
	public CaliperCornerCaliper(double centerX, double centerY, double length, double searchLength, double angleDegrees)
	{
		CenterX = centerX;
		CenterY = centerY;
		Length = length;
		SearchLength = searchLength;
		AngleDegrees = angleDegrees;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double Length { get; }

	public double SearchLength { get; }

	public double AngleDegrees { get; }
}

/// <summary>一次边缘交点的输入参数（键名与 IMVSCaliperCornerModuAlgorithm.xml 声明一致）。</summary>
public sealed class CaliperCornerOptions
{
	/// <summary>边缘1类型：1=最强、2=第一条、3=最后一条
	/// （artifacts/decompile/Location-CaliperCorner/...decompiled.cs:100-137）。</summary>
	public int Edge0Type { get; set; }

	/// <summary>边缘1极性：1=黑到白、2=白到黑、3=两者（decompiled.cs:119-136）。</summary>
	public int Edge0Polarity { get; set; }

	/// <summary>边缘2类型：1=最强、2=第一条、3=最后一条（decompiled.cs:138-175）。</summary>
	public int Edge1Type { get; set; }

	/// <summary>边缘2极性：1=黑到白、2=白到黑、3=两者（decompiled.cs:157-174）。</summary>
	public int Edge1Polarity { get; set; }

	/// <summary>边缘阈值（Algorithm.xml:47-50 默认 5）。</summary>
	public int EdgeStrength { get; set; }

	/// <summary>卡尺数量，范围 [2,1000]（decompiled.cs:596；Algorithm.xml:91-94 默认 30）。</summary>
	public int CaliperNum { get; set; }

	/// <summary>滤波核半宽，范围 [1,50]（decompiled.cs:597；Algorithm.xml:75-78 默认 1）。</summary>
	public int KernelSize { get; set; }

	/// <summary>投影宽度（像素），范围 [1,100]（decompiled.cs:598；Algorithm.xml:15-18 默认 5）。</summary>
	public int ProjectLen { get; set; }

	/// <summary>超差点剔除条数上限，0=不限（Algorithm.xml:63-66 默认 0）。</summary>
	public int RejectNum { get; set; }

	/// <summary>超差距离（像素），范围 [1,1000]（decompiled.cs:600；Algorithm.xml:11-14 默认 5）。</summary>
	public int RejectDist { get; set; }

	/// <summary>初始拟合：1=全局、2=局部（decompiled.cs:176-189；Algorithm.xml:35-38 默认 2）。</summary>
	public int FitInitType { get; set; }

	/// <summary>拟合方式：1=最小二乘、2=huber、3=tukey（decompiled.cs:191-209；Algorithm.xml:43-46 默认 2）。</summary>
	public int FitFun { get; set; }

	public bool CornerPointXLimitEnable { get; set; }

	public double CornerPointXLimitLow { get; set; }

	public double CornerPointXLimitHigh { get; set; }

	public bool CornerPointYLimitEnable { get; set; }

	public double CornerPointYLimitLow { get; set; }

	public double CornerPointYLimitHigh { get; set; }

	public bool CornerAngleLimitEnable { get; set; }

	public double CornerAngleLimitLow { get; set; }

	public double CornerAngleLimitHigh { get; set; }
}

/// <summary>模块输出（原厂 CaliperCornerResult 的端口字段）。</summary>
public sealed class CaliperCornerOutcome
{
	/// <summary>1=找到交点且通过限值，0=失败。</summary>
	public int Status { get; set; }

	public CaliperCornerPoint CornerPoint { get; set; }

	/// <summary>两直线的交角（度；线1 走向到线2 走向的带符号夹角，归一到 (-180,180]）。</summary>
	public double CornerAngle { get; set; }

	public CaliperCornerLine Line1 { get; set; }

	public CaliperCornerLine Line2 { get; set; }

	public List<CaliperCornerPoint> Points1 { get; } = new List<CaliperCornerPoint>();

	public List<CaliperCornerPoint> Points2 { get; } = new List<CaliperCornerPoint>();
}

/// <summary>
/// 边缘交点（原厂 Location/IMVSCaliperCornerModu）：两个矩形检测区各自沿长轴布卡尺求边 → 拟合直线 →
/// 两直线交点 / 交角。
///
/// 证据：
///   · 端口与输出名：modules/Location/IMVSCaliperCornerModu/IMVSCaliperCornerModu.xml:98-160；
///   · 参数默认值：IMVSCaliperCornerModuAlgorithm.xml（Edge0Type=1、Edge1Type=1、CaliperNum=30、
///     ProjectLen=5、EdgeStrength=5、KernelSize=1、RejectDist=5、FitInitType=2、FitFun=2）；
///   · 枚举值：托管参数类 decompiled.cs:100-209；
///   · 执行顺序：原生 ProcessAlg 依次 SetImage → SetRoi(卡尺集合) → SetMask → Run → GetResult
///     （IMVSCaliperCornerModu.dll ?ProcessAlg@...，REA 取证）。
///   · 长轴布点沿用本方已交付直线查找的矩形→直线换算口径（tools/SunEyeVision.Tool.LineFind/LineFindModule.cs:246-266）。
///
/// HALCON 对标说明（差异清单登记）：原厂内部为 MVD 卡尺 SDK，HALCON 用 gen_measure_rectangle2 +
/// measure_pos 等价；卡尺沿检测区长轴 i/(N+1) 等分、剖面沿短轴，phi = -(角度+90°)。
/// </summary>
public static class CaliperCornerAlgorithm
{
	private const double ScoreScale = 255d;

	/// <summary>Mono8 协议码（ImageData.IMVS_PIX_MONO8）。</summary>
	private const uint Mono8PixelFormat = 17301505u;

	public static HObject ToHImage(ImageData image)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		// framework 的 GetPixelFormatByProtocol 会把未知协议码折叠成 Gray8，16bit/彩色只能从 DetailedPixelFormat 分辨：
		// 本工具只迁移了 Mono8 链路，非 Mono8 显式拒绝，不能按 8 位把 2/3 字节每像素的缓冲静默截断。
		if (image.DetailedPixelFormat != 0 && image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException(
				$"边缘交点只支持黑白 8 位（Mono8）输入，当前像素格式 {image.DetailedPixelFormat}；请先转换为 Mono8。");
		}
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

	/// <summary>执行：两检测区求边拟合 → 交点/交角 → 限值判定。</summary>
	public static CaliperCornerOutcome Run(ImageData image, CaliperCornerBox box1, CaliperCornerBox box2,
		CaliperCornerOptions options, Func<double, double, bool> isBlindArea)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (box1 == null || box2 == null)
		{
			throw new ArgumentNullException(nameof(box1));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (!(box1.Width > 0) || !(box1.Height > 0) || !(box2.Width > 0) || !(box2.Height > 0))
		{
			throw new InvalidOperationException("边缘交点检测区域宽高必须大于 0：请先绘制两个检测框。");
		}

		CaliperCornerOutcome outcome = new CaliperCornerOutcome();
		HObject himage = ToHImage(image);
		try
		{
			List<CaliperCornerPoint> points1 = MeasureLine(himage, image, box1, options.Edge0Type,
				options.Edge0Polarity, options, isBlindArea);
			List<CaliperCornerPoint> points2 = MeasureLine(himage, image, box2, options.Edge1Type,
				options.Edge1Polarity, options, isBlindArea);
			outcome.Points1.AddRange(points1);
			outcome.Points2.AddRange(points2);
			if (points1.Count < 2 || points2.Count < 2)
			{
				outcome.Status = 0;
				return outcome;
			}

			FitResult fit1 = FitWithRejection(points1, options);
			FitResult fit2 = FitWithRejection(points2, options);
			CaliperCornerLine line1 = ExtendToBoxExtent(fit1, box1, image.Width, image.Height);
			CaliperCornerLine line2 = ExtendToBoxExtent(fit2, box2, image.Width, image.Height);
			outcome.Line1 = line1;
			outcome.Line2 = line2;

			if (!TryIntersect(line1, line2, out double x, out double y))
			{
				outcome.Status = 0;
				return outcome;
			}
			outcome.CornerPoint = new CaliperCornerPoint(x, y);
			outcome.CornerAngle = NormalizeAngle(line2.AngleDegrees - line1.AngleDegrees);
			outcome.Status = Judge(options, x, y, outcome.CornerAngle) ? 1 : 0;
			return outcome;
		}
		finally
		{
			himage.Dispose();
		}
	}

	/// <summary>
	/// 检测区长轴等分卡尺：i/(N+1) 布点；宽≥高时直线走向=角度，否则=角度+90°（同 LineFind 换算）。
	/// 剖面长度=短边全长，投影宽度=ProjectLen（像素）。
	/// </summary>
	internal static List<CaliperCornerCaliper> BuildCalipers(CaliperCornerBox box, int caliperNum, double projectLen)
	{
		if (caliperNum < 2)
		{
			throw new InvalidOperationException($"卡尺数量必须不小于 2：{caliperNum}");
		}
		bool longIsWidth = box.Width >= box.Height;
		double lineAngle = box.AngleDegrees + (longIsWidth ? 0d : 90d);
		double length = longIsWidth ? box.Width : box.Height;
		double search = longIsWidth ? box.Height : box.Width;
		double projection = Math.Max(0.5, projectLen);
		double radians = lineAngle * Math.PI / 180d;
		double dirX = Math.Cos(radians);
		double dirY = Math.Sin(radians);
		List<CaliperCornerCaliper> calipers = new List<CaliperCornerCaliper>(caliperNum);
		for (int i = 0; i < caliperNum; i++)
		{
			double t = (i + 1d) / (caliperNum + 1d);
			double offset = (t - 0.5d) * length;
			calipers.Add(new CaliperCornerCaliper(
				box.CenterX + dirX * offset,
				box.CenterY + dirY * offset,
				projection,
				search,
				lineAngle));
		}
		return calipers;
	}

	/// <summary>一个检测区：逐卡尺取一条边缘 → 盲区过滤 → 点集。</summary>
	private static List<CaliperCornerPoint> MeasureLine(HObject himage, ImageData image, CaliperCornerBox box,
		int edgeType, int polarity, CaliperCornerOptions options, Func<double, double, bool> isBlindArea)
	{
		string transition = polarity switch
		{
			1 => "positive",
			2 => "negative",
			3 => "all",
			_ => throw new InvalidOperationException($"边缘极性取值无效：{polarity}")
		};
		double threshold = Math.Max(1, options.EdgeStrength);
		double sigma = Math.Max(0.4, options.KernelSize / 2d);
		List<CaliperCornerCaliper> calipers = BuildCalipers(box, options.CaliperNum, options.ProjectLen);
		List<CaliperCornerPoint> points = new List<CaliperCornerPoint>(calipers.Count);
		foreach (CaliperCornerCaliper caliper in calipers)
		{
			double radians = caliper.AngleDegrees * Math.PI / 180d;
			double normalX = -Math.Sin(radians);
			double normalY = Math.Cos(radians);
			double searchHalf = Math.Max(0.5, caliper.SearchLength / 2d);
			double clampedSigma = Math.Clamp(sigma, 0.4, Math.Max(0.4, (caliper.SearchLength - 1) / 6d));
			// 剖面沿测量矩形 phi 方向、长度=2*length1；搜索方向=宽轴 +90°，HALCON 取负。
			double phi = -(caliper.AngleDegrees + 90d) * Math.PI / 180d;
			HOperatorSet.GenMeasureRectangle2(caliper.CenterY, caliper.CenterX, phi,
				searchHalf, Math.Max(0.5, caliper.Length / 2d), image.Width, image.Height, "bilinear", out HTuple measure);
			try
			{
				HOperatorSet.MeasurePos(himage, measure, clampedSigma, threshold, transition, "all",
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
						offsetArray[at] = (columnArray[at] - caliper.CenterX) * normalX
							+ (rowArray[at] - caliper.CenterY) * normalY;
					}
					int pick = Pick(edgeType, amplitudeArray, offsetArray, count);
					if (pick < 0)
					{
						continue;
					}
					double x = columnArray[pick];
					double y = rowArray[pick];
					if (isBlindArea != null && isBlindArea(x, y))
					{
						continue;
					}
					points.Add(new CaliperCornerPoint(x, y));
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

	internal static int Pick(int edgeType, double[] amplitudes, double[] offsets, int count)
	{
		switch (edgeType)
		{
			case 1:
				return IndexOfMax(amplitudes, count);
			case 2:
				return IndexOfMin(offsets, count);
			case 3:
				return IndexOfMax(offsets, count);
			default:
				throw new InvalidOperationException($"边缘类型取值无效：{edgeType}");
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

	private static int IndexOfMin(double[] values, int count)
	{
		int best = 0;
		for (int index = 1; index < count; index++)
		{
			if (values[index] < values[best])
			{
				best = index;
			}
		}
		return best;
	}

	/// <summary>剔除 + 拟合：按「剔除距离」挑超差点、按「剔除点数」限制每轮条数（0＝不限），最多三轮。</summary>
	internal static FitResult FitWithRejection(List<CaliperCornerPoint> edges, CaliperCornerOptions options)
	{
		List<int> kept = Enumerable.Range(0, edges.Count).ToList();
		FitResult fit = default;
		for (int attempt = 0; ; attempt++)
		{
			if (kept.Count < 2)
			{
				throw new InvalidOperationException("剔除后剩余边缘点不足，无法拟合直线。");
			}
			CaliperCornerPoint[] points = kept.Select(index => edges[index]).ToArray();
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
			List<(int Index, double Residual)> over = new List<(int Index, double Residual)>();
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
		return fit;
	}

	/// <summary>
	/// 直线拟合：HALCON fit_line_contour_xld。算法名映射与已交付直线查找一致：
	/// 拟合方式 1=LS → 初始拟合 1=algebraic / 2=geometric；2=huber；3=tukey。
	/// </summary>
	private static FitResult FitLine(IReadOnlyList<CaliperCornerPoint> edges, CaliperCornerOptions options)
	{
		double cx = edges.Average(edge => edge.X);
		double cy = edges.Average(edge => edge.Y);
		string algorithm = LineAlgorithm(options.FitInitType, options.FitFun);
		using HTuple rows = new HTuple(edges.Select(edge => edge.Y - cy).ToArray());
		using HTuple columns = new HTuple(edges.Select(edge => edge.X - cx).ToArray());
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
	/// 把拟合直线延伸到检测区长轴两端：原厂输出直线起终点是检测区端点在该直线上的截点，
	/// 不是首末边缘点（同 LineFind ExtendToRoiExtent 口径）。截点再裁剪到像素范围。
	/// </summary>
	internal static CaliperCornerLine ExtendToBoxExtent(FitResult fit, CaliperCornerBox box, int imageWidth, int imageHeight)
	{
		bool longIsWidth = box.Width >= box.Height;
		double lineAngle = box.AngleDegrees + (longIsWidth ? 0d : 90d);
		double length = longIsWidth ? box.Width : box.Height;
		double radians = lineAngle * Math.PI / 180d;
		double dirX = Math.Cos(radians);
		double dirY = Math.Sin(radians);
		double roiStartX = box.CenterX - dirX * length / 2d;
		double roiStartY = box.CenterY - dirY * length / 2d;
		double roiEndX = box.CenterX + dirX * length / 2d;
		double roiEndY = box.CenterY + dirY * length / 2d;
		double fitDx = fit.EndX - fit.StartX;
		double fitDy = fit.EndY - fit.StartY;
		double fitLength = Math.Sqrt(fitDx * fitDx + fitDy * fitDy);
		if (!(fitLength > 0))
		{
			return new CaliperCornerLine(fit.StartX, fit.StartY, fit.EndX, fit.EndY, fit.AngleDegrees);
		}
		double fitDirX = fitDx / fitLength;
		double fitDirY = fitDy / fitLength;
		double denominator = fitDirX * dirX + fitDirY * dirY;
		if (Math.Abs(denominator) < 1e-6)
		{
			return new CaliperCornerLine(fit.StartX, fit.StartY, fit.EndX, fit.EndY, fit.AngleDegrees);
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
		return new CaliperCornerLine(
			fit.StartX + fitDirX * startT,
			fit.StartY + fitDirY * startT,
			fit.StartX + fitDirX * endT,
			fit.StartY + fitDirY * endT,
			fit.AngleDegrees);
	}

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

	/// <summary>两直线（无限延长）交点；平行/退化返回 false。</summary>
	internal static bool TryIntersect(CaliperCornerLine left, CaliperCornerLine right, out double x, out double y)
	{
		x = 0;
		y = 0;
		double d1x = left.DirectionX;
		double d1y = left.DirectionY;
		double d2x = right.DirectionX;
		double d2y = right.DirectionY;
		double denominator = d1x * d2y - d1y * d2x;
		if (Math.Abs(denominator) < 1e-9)
		{
			return false;
		}
		double t = ((right.StartX - left.StartX) * d2y - (right.StartY - left.StartY) * d2x) / denominator;
		x = left.StartX + d1x * t;
		y = left.StartY + d1y * t;
		return double.IsFinite(x) && double.IsFinite(y);
	}

	/// <summary>角度归一到 (-180,180]（同已交付工具夹具角度口径）。</summary>
	internal static double NormalizeAngle(double angle)
	{
		double value = angle % 360d;
		if (value <= -180d)
		{
			value += 360d;
		}
		else if (value > 180d)
		{
			value -= 360d;
		}
		return value;
	}

	internal static bool Judge(CaliperCornerOptions options, double x, double y, double angle)
	{
		if (options.CornerPointXLimitEnable && (x < options.CornerPointXLimitLow || x > options.CornerPointXLimitHigh))
		{
			return false;
		}
		if (options.CornerPointYLimitEnable && (y < options.CornerPointYLimitLow || y > options.CornerPointYLimitHigh))
		{
			return false;
		}
		if (options.CornerAngleLimitEnable && (angle < options.CornerAngleLimitLow || angle > options.CornerAngleLimitHigh))
		{
			return false;
		}
		return true;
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

	/// <summary>拟合结果（像素坐标）。</summary>
	internal readonly struct FitResult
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
