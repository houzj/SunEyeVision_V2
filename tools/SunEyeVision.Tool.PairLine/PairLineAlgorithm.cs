using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.PairLine;

/// <summary>像素坐标点（X=列、Y=行）。</summary>
public sealed class PairLinePoint
{
	public PairLinePoint(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }

	public double Y { get; }
}

/// <summary>一条拟合直线段（起点 + 终点 + 角度，图像坐标顺时针为正）。</summary>
public sealed class PairLineLine
{
	public PairLineLine(double startX, double startY, double endX, double endY, double angleDegrees)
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

/// <summary>平行线查找的检测区（像素；角度为宽度轴，顺时针为正）。</summary>
public sealed class PairLineBox
{
	public PairLineBox(double centerX, double centerY, double width, double height, double angleDegrees)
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

/// <summary>单个测量矩形（像素）。</summary>
public sealed class PairLineCaliper
{
	public PairLineCaliper(double centerX, double centerY, double projectionLength, double searchLength, double angleDegrees)
	{
		CenterX = centerX;
		CenterY = centerY;
		ProjectionLength = projectionLength;
		SearchLength = searchLength;
		AngleDegrees = angleDegrees;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double ProjectionLength { get; }

	public double SearchLength { get; }

	/// <summary>直线走向（检测区长轴）。</summary>
	public double AngleDegrees { get; }
}

/// <summary>一次平行线查找的输入参数（键名与 IMVSPairLineModuAlgorithm.xml 声明一致）。</summary>
public sealed class PairLineOptions
{
	/// <summary>边缘对类型：1=最宽、2=最窄、3=最强、4=最弱、5=第一对、6=最后一对、7=最接近、8=最不接近
	/// （artifacts/decompile/Location-PairLine/IMVSPairLineModuCs.decompiled.cs:143-177）。</summary>
	public int EdgeType { get; set; }

	/// <summary>边缘0极性：1=黑到白、2=白到黑、3=两者（decompiled.cs:182-199）。</summary>
	public int Edge0Polarity { get; set; }

	/// <summary>边缘1极性：1=黑到白、2=白到黑、3=两者（decompiled.cs:201-218）。</summary>
	public int Edge1Polarity { get; set; }

	/// <summary>边缘阈值（Algorithm.xml:23-26 默认 15）。</summary>
	public int EdgeStrength { get; set; }

	/// <summary>卡尺数量，范围 [2,1000]（decompiled.cs:650；Algorithm.xml:27-30 默认 20）。</summary>
	public int CaliperNum { get; set; }

	/// <summary>理想线宽（像素），范围 [1,10000]（decompiled.cs:651；Algorithm.xml:31-34 默认 10）。</summary>
	public int IdeaWidth { get; set; }

	/// <summary>两线角度容差（度），范围 [0,180]（decompiled.cs:652；Algorithm.xml:35-38 默认 1）。</summary>
	public int AngleTol { get; set; }

	public int RejectNum { get; set; }

	public int RejectDist { get; set; }

	public int KernelSize { get; set; }

	/// <summary>投影宽度（像素），范围 [1,100]（decompiled.cs:655；Algorithm.xml:51-54 默认 5）。</summary>
	public int ProjectLen { get; set; }

	public int FitInitType { get; set; }

	public int FitFun { get; set; }

	public bool LineWidthLimitEnable { get; set; }

	public double LineWidthLimitLow { get; set; }

	public double LineWidthLimitHigh { get; set; }

	public bool Angle0LimitEnable { get; set; }

	public double Angle0LimitLow { get; set; }

	public double Angle0LimitHigh { get; set; }

	public bool Angle1LimitEnable { get; set; }

	public double Angle1LimitLow { get; set; }

	public double Angle1LimitHigh { get; set; }
}

/// <summary>模块输出（原厂 PairLineResult 的端口字段）。</summary>
public sealed class PairLineOutcome
{
	public int Status { get; set; }

	public PairLineLine Line0 { get; set; }

	public PairLineLine Line1 { get; set; }

	public PairLineLine MidLine { get; set; }

	/// <summary>线宽（像素）：选中边缘对的间距均值。</summary>
	public double LineWidth { get; set; }

	public List<PairLinePoint> Points0 { get; } = new List<PairLinePoint>();

	public List<PairLinePoint> Points1 { get; } = new List<PairLinePoint>();
}

/// <summary>
/// 平行线查找（原厂 Location/IMVSPairLineModu）：检测区长轴布卡尺，每个卡尺取一对边缘 →
/// 两条边缘线 + 中线 + 线宽。
///
/// 证据：
///   · 端口与输出名：modules/Location/IMVSPairLineModu/IMVSPairLineModu.xml；
///   · 参数默认值：IMVSPairLineModuAlgorithm.xml（EdgeType=3、Edge0/1Polarity=3、CaliperNum=20、
///     ProjectLen=5、EdgeStrength=15、KernelSize=2、RejectDist=5、FitInitType=2、FitFun=2、
///     IdeaWidth=10、AngleTol=1）；
///   · 枚举值：托管参数类 decompiled.cs:143-241；
///   · 执行顺序：原生 ProcessAlg 依次 SetImage → SetRoi → SetMask → Run → GetResult（REA 取证）；
///   · 长轴布点沿用已交付直线查找的矩形→直线换算口径（LineFindModule.cs:246-266）。
///
/// HALCON 对标说明（差异清单登记）：原厂内部为 MVD 卡尺 SDK；本方用 measure_pos 取全部边缘，
/// 按极性配对，再按 EdgeType 选一对；phi = -(长轴角度+90°)。
/// </summary>
public static class PairLineAlgorithm
{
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
				$"平行线查找只支持黑白 8 位（Mono8）输入，当前像素格式 {image.DetailedPixelFormat}；请先转换为 Mono8。");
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

	public static PairLineOutcome Run(ImageData image, PairLineBox box, PairLineOptions options,
		Func<double, double, bool> isBlindArea)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (box == null)
		{
			throw new ArgumentNullException(nameof(box));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (!(box.Width > 0) || !(box.Height > 0))
		{
			throw new InvalidOperationException("平行线查找检测区域宽高必须大于 0：请先绘制检测区域。");
		}

		PairLineOutcome outcome = new PairLineOutcome();
		List<PairLinePoint> points0;
		List<PairLinePoint> points1;
		List<double> widths;
		HObject himage = ToHImage(image);
		try
		{
			MeasurePairs(himage, image, box, options, isBlindArea, out points0, out points1, out widths);
		}
		finally
		{
			himage.Dispose();
		}
		outcome.Points0.AddRange(points0);
		outcome.Points1.AddRange(points1);
		if (points0.Count < 2)
		{
			outcome.Status = 0;
			return outcome;
		}
		outcome.LineWidth = widths.Average();
		outcome.Line0 = ExtendToBoxExtent(FitWithRejection(points0, options), box, image.Width, image.Height);
		outcome.Line1 = ExtendToBoxExtent(FitWithRejection(points1, options), box, image.Width, image.Height);
		List<PairLinePoint> midPoints = new List<PairLinePoint>(points0.Count);
		for (int i = 0; i < points0.Count; i++)
		{
			midPoints.Add(new PairLinePoint((points0[i].X + points1[i].X) / 2d, (points0[i].Y + points1[i].Y) / 2d));
		}
		outcome.MidLine = ExtendToBoxExtent(FitWithRejection(midPoints, options), box, image.Width, image.Height);
		outcome.Status = Judge(options, outcome) ? 1 : 0;
		return outcome;
	}

	/// <summary>检测区长轴等分卡尺（宽≥高用角度，否则角度+90°）。</summary>
	internal static List<PairLineCaliper> BuildCalipers(PairLineBox box, int caliperNum, double projectLen)
	{
		if (caliperNum < 2)
		{
			throw new InvalidOperationException($"卡尺数量必须不小于 2：{caliperNum}");
		}
		bool longIsWidth = box.Width >= box.Height;
		double angle = box.AngleDegrees + (longIsWidth ? 0d : 90d);
		double length = longIsWidth ? box.Width : box.Height;
		double search = longIsWidth ? box.Height : box.Width;
		double projection = Math.Max(0.5, projectLen);
		double radians = angle * Math.PI / 180d;
		double dirX = Math.Cos(radians);
		double dirY = Math.Sin(radians);
		List<PairLineCaliper> calipers = new List<PairLineCaliper>(caliperNum);
		for (int i = 0; i < caliperNum; i++)
		{
			double t = (i + 1d) / (caliperNum + 1d);
			double offset = (t - 0.5d) * length;
			calipers.Add(new PairLineCaliper(
				box.CenterX + dirX * offset,
				box.CenterY + dirY * offset,
				projection,
				search,
				angle));
		}
		return calipers;
	}

	private static void MeasurePairs(HObject himage, ImageData image, PairLineBox box, PairLineOptions options,
		Func<double, double, bool> isBlindArea, out List<PairLinePoint> points0, out List<PairLinePoint> points1,
		out List<double> widths)
	{
		points0 = new List<PairLinePoint>();
		points1 = new List<PairLinePoint>();
		widths = new List<double>();
		double threshold = Math.Max(1, options.EdgeStrength);
		double sigma = Math.Max(0.4, options.KernelSize / 2d);
		List<PairLineCaliper> calipers = BuildCalipers(box, options.CaliperNum, options.ProjectLen);
		foreach (PairLineCaliper caliper in calipers)
		{
			double radians = caliper.AngleDegrees * Math.PI / 180d;
			double normalX = -Math.Sin(radians);
			double normalY = Math.Cos(radians);
			double searchHalf = Math.Max(0.5, caliper.SearchLength / 2d);
			double clampedSigma = Math.Clamp(sigma, 0.4, Math.Max(0.4, (caliper.SearchLength - 1) / 6d));
			double phi = -(caliper.AngleDegrees + 90d) * Math.PI / 180d;
			HOperatorSet.GenMeasureRectangle2(caliper.CenterY, caliper.CenterX, phi,
				searchHalf, Math.Max(0.5, caliper.ProjectionLength / 2d), image.Width, image.Height, "bilinear", out HTuple measure);
			try
			{
				HOperatorSet.MeasurePos(himage, measure, clampedSigma, threshold, "all", "all",
					out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple distances);
				try
				{
					int count = rows.Length;
					List<Edge> edges = new List<Edge>(count);
					double[] rowArray = rows.DArr;
					double[] columnArray = columns.DArr;
					double[] amplitudeArray = amplitudes.DArr;
					for (int at = 0; at < count; at++)
					{
						double x = columnArray[at];
						double y = rowArray[at];
						if (isBlindArea != null && isBlindArea(x, y))
						{
							continue;
						}
						edges.Add(new Edge(
							(x - caliper.CenterX) * normalX + (y - caliper.CenterY) * normalY,
							amplitudeArray[at],
							new PairLinePoint(x, y)));
					}
					edges.Sort((a, b) => a.Offset.CompareTo(b.Offset));
					if (!SelectPair(edges, options.Edge0Polarity, options.Edge1Polarity, options.EdgeType,
						options.IdeaWidth, out int first, out int second))
					{
						continue;
					}
					points0.Add(edges[first].Point);
					points1.Add(edges[second].Point);
					widths.Add(edges[second].Offset - edges[first].Offset);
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
	}

	/// <summary>
	/// 选一对边缘：Edge0 在搜索方向前、Edge1 在后，极性按各自参数过滤且必须相反（构成一条边对）。
	/// 选法按 EdgeType（decompiled.cs:143-177）：最宽/最窄/最强/最弱/第一对/最后一对/最接近/最不接近理想线宽。
	/// </summary>
	internal static bool SelectPair(List<Edge> edges, int polarity0, int polarity1, int edgeType, int ideaWidth,
		out int first, out int second)
	{
		first = -1;
		second = -1;
		double best = double.NaN;
		for (int i = 0; i < edges.Count; i++)
		{
			if (!Matches(edges[i].Polarity, polarity0))
			{
				continue;
			}
			for (int j = i + 1; j < edges.Count; j++)
			{
				if (!Matches(edges[j].Polarity, polarity1) || edges[j].Polarity == edges[i].Polarity)
				{
					continue;
				}
				double distance = edges[j].Offset - edges[i].Offset;
				if (!(distance > 0))
				{
					continue;
				}
				double score;
				switch (edgeType)
				{
					case 1: score = distance; break;
					case 2: score = -distance; break;
					case 3: score = Math.Abs(edges[i].Amplitude) + Math.Abs(edges[j].Amplitude); break;
					case 4: score = -(Math.Abs(edges[i].Amplitude) + Math.Abs(edges[j].Amplitude)); break;
					case 5: score = -edges[i].Offset; break;
					case 6: score = edges[j].Offset; break;
					case 7: score = -Math.Abs(distance - ideaWidth); break;
					case 8: score = Math.Abs(distance - ideaWidth); break;
					default: throw new InvalidOperationException($"边缘对类型取值无效：{edgeType}");
				}
				if (first < 0 || score > best)
				{
					best = score;
					first = i;
					second = j;
				}
			}
		}
		return first >= 0;
	}

	private static bool Matches(int polarity, int configured)
	{
		return configured == 3 || polarity == configured;
	}

	/// <summary>剔除 + 拟合（与已交付直线查找同口径：剔除距离 + 每轮剔除点数，最多三轮）。</summary>
	internal static FitResult FitWithRejection(List<PairLinePoint> edges, PairLineOptions options)
	{
		List<int> kept = Enumerable.Range(0, edges.Count).ToList();
		FitResult fit = default;
		for (int attempt = 0; ; attempt++)
		{
			if (kept.Count < 2)
			{
				throw new InvalidOperationException("剔除后剩余边缘点不足，无法拟合直线。");
			}
			PairLinePoint[] points = kept.Select(index => edges[index]).ToArray();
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

	private static FitResult FitLine(IReadOnlyList<PairLinePoint> edges, PairLineOptions options)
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

	/// <summary>把拟合直线延伸到检测区长轴两端（同 LineFind ExtendToRoiExtent 口径）。</summary>
	internal static PairLineLine ExtendToBoxExtent(FitResult fit, PairLineBox box, int imageWidth, int imageHeight)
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
			return new PairLineLine(fit.StartX, fit.StartY, fit.EndX, fit.EndY, fit.AngleDegrees);
		}
		double fitDirX = fitDx / fitLength;
		double fitDirY = fitDy / fitLength;
		double denominator = fitDirX * dirX + fitDirY * dirY;
		if (Math.Abs(denominator) < 1e-6)
		{
			return new PairLineLine(fit.StartX, fit.StartY, fit.EndX, fit.EndY, fit.AngleDegrees);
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
		return new PairLineLine(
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

	internal static bool Judge(PairLineOptions options, PairLineOutcome outcome)
	{
		if (options.LineWidthLimitEnable
			&& (outcome.LineWidth < options.LineWidthLimitLow || outcome.LineWidth > options.LineWidthLimitHigh))
		{
			return false;
		}
		if (options.Angle0LimitEnable
			&& (outcome.Line0.AngleDegrees < options.Angle0LimitLow || outcome.Line0.AngleDegrees > options.Angle0LimitHigh))
		{
			return false;
		}
		if (options.Angle1LimitEnable
			&& (outcome.Line1.AngleDegrees < options.Angle1LimitLow || outcome.Line1.AngleDegrees > options.Angle1LimitHigh))
		{
			return false;
		}
		double difference = Math.Abs(NormalizeAngle(outcome.Line1.AngleDegrees - outcome.Line0.AngleDegrees));
		if (difference > options.AngleTol)
		{
			return false;
		}
		return true;
	}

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

	/// <summary>单个卡尺内的边缘。</summary>
	internal readonly struct Edge
	{
		public Edge(double offset, double amplitude, PairLinePoint point)
		{
			Offset = offset;
			Amplitude = amplitude;
			Point = point;
		}

		/// <summary>沿搜索方向的带符号距离。</summary>
		public double Offset { get; }

		public double Amplitude { get; }

		/// <summary>极性：1=黑到白、2=白到黑（同 measure_pos 振幅符号）。</summary>
		public int Polarity => Amplitude >= 0 ? 1 : 2;

		public PairLinePoint Point { get; }
	}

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
