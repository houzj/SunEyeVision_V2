using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.RectFind;

/// <summary>像素坐标点（X=列、Y=行）。</summary>
public sealed class RectFindPoint
{
	public RectFindPoint(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }

	public double Y { get; }
}

/// <summary>一条拟合直线段（起点 + 终点 + 角度，图像坐标顺时针为正）。</summary>
public sealed class RectFindLine
{
	public RectFindLine(double startX, double startY, double endX, double endY, double angleDegrees)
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

/// <summary>矩形检测用的矩形（像素）。</summary>
public sealed class RectFindBox
{
	public RectFindBox(double centerX, double centerY, double width, double height, double angleDegrees)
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

/// <summary>四边检测区中的一条边。</summary>
public enum RectFindSide
{
	Up = 0,
	Down = 1,
	Left = 2,
	Right = 3
}

/// <summary>单个测量矩形（像素；AngleDegrees 为边的走向）。</summary>
public sealed class RectFindCaliper
{
	public RectFindCaliper(double centerX, double centerY, double projectionLength, double searchLength,
		double edgeAngle, double searchAngle)
	{
		CenterX = centerX;
		CenterY = centerY;
		ProjectionLength = projectionLength;
		SearchLength = searchLength;
		EdgeAngle = edgeAngle;
		SearchAngle = searchAngle;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double ProjectionLength { get; }

	public double SearchLength { get; }

	/// <summary>边走向（宽度轴 / 高度轴）。</summary>
	public double EdgeAngle { get; }

	/// <summary>剖面搜索方向（边的法向）。</summary>
	public double SearchAngle { get; }
}

/// <summary>一次矩形检测的输入参数（键名与 IMVSRectFindModuAlgorithm.xml 声明一致）。</summary>
public sealed class RectFindOptions
{
	/// <summary>边缘对类型：1=最宽、2=最窄、3=最强、4=最弱、5=第一对、6=最后一对、7=最接近、8=最不接近
	/// （artifacts/decompile/Location-RectFind/IMVSRectFindModuCs.decompiled.cs:143-179）。</summary>
	public int EdgeType { get; set; }

	/// <summary>上边缘极性：1=黑到白、2=白到黑、3=两者（decompiled.cs:182-196）。</summary>
	public int EdgeUpPolarity { get; set; }

	public int EdgeDownPolarity { get; set; }

	public int EdgeLeftPolarity { get; set; }

	public int EdgeRightPolarity { get; set; }

	/// <summary>边缘阈值（Algorithm.xml:35-38 默认 5）。</summary>
	public int EdgeStrength { get; set; }

	/// <summary>单边卡尺数量，范围 [2,1000]（decompiled.cs:827；Algorithm.xml:123-126 默认 30）。</summary>
	public int CaliperNum { get; set; }

	/// <summary>理想宽度（像素），范围 [1,10000]（decompiled.cs:828；Algorithm.xml:119-122 默认 10）。</summary>
	public int IdeaWidth { get; set; }

	/// <summary>理想高度（像素），范围 [1,10000]（decompiled.cs:829；Algorithm.xml:15-18 默认 10）。</summary>
	public int IdeaHeight { get; set; }

	/// <summary>滤波核半宽，范围 [1,50]（decompiled.cs:830；Algorithm.xml:103-106 默认 1）。</summary>
	public int KernelSize { get; set; }

	/// <summary>投影宽度（像素），范围 [1,100]（decompiled.cs:831；Algorithm.xml:19-22 默认 5）。</summary>
	public int ProjectLen { get; set; }

	public int RejectNum { get; set; }

	public int RejectDist { get; set; }

	public int FitInitType { get; set; }

	public int FitFun { get; set; }

	public bool AngleLimitEnable { get; set; }

	public double AngleLimitLow { get; set; }

	public double AngleLimitHigh { get; set; }

	public bool CenterXLimitEnable { get; set; }

	public double CenterXLimitLow { get; set; }

	public double CenterXLimitHigh { get; set; }

	public bool CenterYLimitEnable { get; set; }

	public double CenterYLimitLow { get; set; }

	public double CenterYLimitHigh { get; set; }

	public bool RectWidthLimitEnable { get; set; }

	public double RectWidthLimitLow { get; set; }

	public double RectWidthLimitHigh { get; set; }

	public bool RectHeightLimitEnable { get; set; }

	public double RectHeightLimitLow { get; set; }

	public double RectHeightLimitHigh { get; set; }
}

/// <summary>模块输出（原厂 RectFindResult 的端口字段）。</summary>
public sealed class RectFindOutcome
{
	public int Status { get; set; }

	public RectFindBox Rect { get; set; }

	/// <summary>参与拟合的边缘点（四边合并）。</summary>
	public List<RectFindPoint> Points { get; } = new List<RectFindPoint>();

	public RectFindLine UpLine { get; set; }

	public RectFindLine DownLine { get; set; }

	public RectFindLine LeftLine { get; set; }

	public RectFindLine RightLine { get; set; }
}

/// <summary>
/// 矩形检测（原厂 Location/IMVSRectFindModu）：四边各布一排卡尺求边 → 每边多条候选直线 →
/// 按边缘对类型选一条矩形 → 组装中心/宽/高/角度 → 限值判定。
///
/// 证据：
///   · 端口与输出名：modules/Location/IMVSRectFindModu/IMVSRectFindModu.xml；
///   · 参数默认值：IMVSRectFindModuAlgorithm.xml（EdgeType=3、四个极性=3、CaliperNum=30、
///     ProjectLen=5、EdgeStrength=5、KernelSize=1、RejectDist=5、FitInitType=2、FitFun=2、
///     IdeaWidth=10、IdeaHeight=10）；
///   · 枚举值：托管参数类 decompiled.cs:143-240；
///   · 执行顺序：原生 ProcessAlg 依次 SetImage → SetRoi → SetMask → Run → GetResult（REA 取证）。
///
/// HALCON 对标说明（差异清单登记）：原厂内部为 MVD 卡尺 SDK；本方把检测区四条边作为四组卡尺：
/// 上/下沿宽度轴等分、剖面沿高度轴；左/右沿高度轴等分、剖面沿宽度轴；
/// phi = -(剖面方向角)，measure_pos 取全部边缘后按序号跨卡尺组成候选直线。
/// </summary>
public static class RectFindAlgorithm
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
				$"矩形检测只支持黑白 8 位（Mono8）输入，当前像素格式 {image.DetailedPixelFormat}；请先转换为 Mono8。");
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

	public static RectFindOutcome Run(ImageData image, RectFindBox box, RectFindOptions options,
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
			throw new InvalidOperationException("矩形检测区域宽高必须大于 0：请先绘制检测区域。");
		}

		RectFindOutcome outcome = new RectFindOutcome();
		HObject himage = ToHImage(image);
		try
		{
			Candidate[] up = MeasureSide(himage, image, box, RectFindSide.Up, options.EdgeUpPolarity, options, isBlindArea);
			Candidate[] down = MeasureSide(himage, image, box, RectFindSide.Down, options.EdgeDownPolarity, options, isBlindArea);
			Candidate[] left = MeasureSide(himage, image, box, RectFindSide.Left, options.EdgeLeftPolarity, options, isBlindArea);
			Candidate[] right = MeasureSide(himage, image, box, RectFindSide.Right, options.EdgeRightPolarity, options, isBlindArea);
			if (up.Length == 0 || down.Length == 0 || left.Length == 0 || right.Length == 0)
			{
				outcome.Status = 0;
				return outcome;
			}

			RectCandidate bestRect = null;
			int order = 0;
			foreach (Candidate cup in up)
			{
				foreach (Candidate cdown in down)
				{
					foreach (Candidate cleft in left)
					{
						foreach (Candidate cright in right)
						{
							if (!TryBuildRect(cup, cdown, cleft, cright, out RectCandidate rect))
							{
								continue;
							}
							rect.Order = order++;
							if (IsBetter(options, rect, bestRect))
							{
								bestRect = rect;
							}
						}
					}
				}
			}
			if (bestRect == null)
			{
				outcome.Status = 0;
				return outcome;
			}

			outcome.Rect = new RectFindBox(bestRect.CenterX, bestRect.CenterY, bestRect.Width, bestRect.Height,
				bestRect.AngleDegrees);
			outcome.UpLine = bestRect.Up.Line;
			outcome.DownLine = bestRect.Down.Line;
			outcome.LeftLine = bestRect.Left.Line;
			outcome.RightLine = bestRect.Right.Line;
			outcome.Points.AddRange(bestRect.Up.Points);
			outcome.Points.AddRange(bestRect.Down.Points);
			outcome.Points.AddRange(bestRect.Left.Points);
			outcome.Points.AddRange(bestRect.Right.Points);
			outcome.Status = Judge(options, outcome.Rect) ? 1 : 0;
			return outcome;
		}
		finally
		{
			himage.Dispose();
		}
	}

	/// <summary>
	/// 一条边的卡尺布点：上/下沿宽度轴等分（剖面沿高度轴），左/右沿高度轴等分（剖面沿宽度轴）。
	/// 卡尺中心落在检测区对应边上，剖面跨边内外各半个检测区厚度。
	/// </summary>
	internal static List<RectFindCaliper> BuildCalipers(RectFindBox box, RectFindSide side, int caliperNum, double projectLen)
	{
		if (caliperNum < 2)
		{
			throw new InvalidOperationException($"卡尺数量必须不小于 2：{caliperNum}");
		}
		double angle = box.AngleDegrees * Math.PI / 180d;
		double ux = Math.Cos(angle);
		double uy = Math.Sin(angle);
		double vx = -Math.Sin(angle);
		double vy = Math.Cos(angle);
		double projection = Math.Max(0.5, projectLen);
		List<RectFindCaliper> calipers = new List<RectFindCaliper>(caliperNum);
		bool horizontalSide = side == RectFindSide.Up || side == RectFindSide.Down;
		double length = horizontalSide ? box.Width : box.Height;
		double search = horizontalSide ? box.Height : box.Width;
		double dirX;
		double dirY;
		double baseX;
		double baseY;
		double edgeAngle;
		double searchAngle;
		switch (side)
		{
			case RectFindSide.Up:
				baseX = box.CenterX - vx * box.Height / 2d;
				baseY = box.CenterY - vy * box.Height / 2d;
				dirX = ux;
				dirY = uy;
				edgeAngle = box.AngleDegrees;
				searchAngle = box.AngleDegrees - 90d;
				break;
			case RectFindSide.Down:
				baseX = box.CenterX + vx * box.Height / 2d;
				baseY = box.CenterY + vy * box.Height / 2d;
				dirX = ux;
				dirY = uy;
				edgeAngle = box.AngleDegrees;
				searchAngle = box.AngleDegrees + 90d;
				break;
			case RectFindSide.Left:
				baseX = box.CenterX - ux * box.Width / 2d;
				baseY = box.CenterY - uy * box.Width / 2d;
				dirX = vx;
				dirY = vy;
				edgeAngle = box.AngleDegrees + 90d;
				searchAngle = box.AngleDegrees + 180d;
				break;
			case RectFindSide.Right:
				baseX = box.CenterX + ux * box.Width / 2d;
				baseY = box.CenterY + uy * box.Width / 2d;
				dirX = vx;
				dirY = vy;
				edgeAngle = box.AngleDegrees + 90d;
				searchAngle = box.AngleDegrees;
				break;
			default:
				throw new InvalidOperationException($"矩形检测边序号无效：{(int)side}");
		}
		for (int i = 0; i < caliperNum; i++)
		{
			double t = (i + 1d) / (caliperNum + 1d);
			double offset = (t - 0.5d) * length;
			calipers.Add(new RectFindCaliper(
				baseX + dirX * offset,
				baseY + dirY * offset,
				projection,
				search,
				edgeAngle,
				NormalizeAngle(searchAngle)));
		}
		return calipers;
	}

	/// <summary>一条边：取全部边缘 → 按剖面偏移升序 → 跨卡尺按序号组成候选直线。</summary>
	private static Candidate[] MeasureSide(HObject himage, ImageData image, RectFindBox box, RectFindSide side,
		int polarity, RectFindOptions options, Func<double, double, bool> isBlindArea)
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
		List<RectFindCaliper> calipers = BuildCalipers(box, side, options.CaliperNum, options.ProjectLen);
		List<List<(double Offset, double Amplitude, RectFindPoint Point)>> perCaliper =
			new List<List<(double, double, RectFindPoint)>>();
		foreach (RectFindCaliper caliper in calipers)
		{
			double radians = caliper.SearchAngle * Math.PI / 180d;
			double normalX = Math.Cos(radians);
			double normalY = Math.Sin(radians);
			double searchHalf = Math.Max(0.5, caliper.SearchLength / 2d);
			double clampedSigma = Math.Clamp(sigma, 0.4, Math.Max(0.4, (caliper.SearchLength - 1) / 6d));
			double phi = -radians;
			HOperatorSet.GenMeasureRectangle2(caliper.CenterY, caliper.CenterX, phi,
				searchHalf, Math.Max(0.5, caliper.ProjectionLength / 2d), image.Width, image.Height, "bilinear", out HTuple measure);
			List<(double, double, RectFindPoint)> edges = new List<(double, double, RectFindPoint)>();
			try
			{
				HOperatorSet.MeasurePos(himage, measure, clampedSigma, threshold, transition, "all",
					out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple distances);
				try
				{
					int count = rows.Length;
					// 空 tuple（该卡尺没取到任何边缘）不能直接取 DArr：HALCON 返回 void tuple，
					// 访问 DArr 会抛 HTupleAccessException（同族 CaliperCorner 已按 count==0 跳过）。
					if (count > 0)
					{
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
							double offset = (x - caliper.CenterX) * normalX + (y - caliper.CenterY) * normalY;
							edges.Add((offset, Math.Abs(amplitudeArray[at]), new RectFindPoint(x, y)));
						}
					}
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
			edges.Sort((a, b) => a.Item1.CompareTo(b.Item1));
			perCaliper.Add(edges);
		}

		int maxOrdinal = perCaliper.Count == 0 ? 0 : perCaliper.Max(list => list.Count);
		List<Candidate> candidates = new List<Candidate>();
		for (int ordinal = 0; ordinal < maxOrdinal; ordinal++)
		{
			List<RectFindPoint> points = new List<RectFindPoint>();
			double amplitudeSum = 0;
			foreach (List<(double Offset, double Amplitude, RectFindPoint Point)> edges in perCaliper)
			{
				if (edges.Count > ordinal)
				{
					points.Add(edges[ordinal].Point);
					amplitudeSum += edges[ordinal].Amplitude;
				}
			}
			if (points.Count < 2)
			{
				continue;
			}
			try
			{
				FitResult fit = FitWithRejection(points, options);
				candidates.Add(new Candidate(new RectFindLine(fit.StartX, fit.StartY, fit.EndX, fit.EndY, fit.AngleDegrees),
					points, amplitudeSum / points.Count));
			}
			catch (InvalidOperationException)
			{
				// 单条候选线拟合失败不阻断其它候选；全部失败由调用方判 0。
			}
		}
		return candidates.ToArray();
	}

	/// <summary>四线组装矩形：上/下与左/右求四顶点，中心取四顶点均值，宽=左右线距，高=上下线距，角度=上边走向。</summary>
	internal static bool TryBuildRect(Candidate up, Candidate down, Candidate left, Candidate right, out RectCandidate rect)
	{
		rect = null;
		if (!TryIntersect(up.Line, left.Line, out double ulx, out double uly)
			|| !TryIntersect(up.Line, right.Line, out double urx, out double ury)
			|| !TryIntersect(down.Line, left.Line, out double dlx, out double dly)
			|| !TryIntersect(down.Line, right.Line, out double drx, out double dry))
		{
			return false;
		}
		double width = (Distance(left.Line, right.Line.StartX, right.Line.StartY)
			+ Distance(left.Line, right.Line.EndX, right.Line.EndY)) / 2d;
		double height = (Distance(up.Line, down.Line.StartX, down.Line.StartY)
			+ Distance(up.Line, down.Line.EndX, down.Line.EndY)) / 2d;
		if (!(width > 0) || !(height > 0))
		{
			return false;
		}
		double centerX = (ulx + urx + dlx + drx) / 4d;
		double centerY = (uly + ury + dly + dry) / 4d;
		double angle = NormalizeRightAngle(up.Line.AngleDegrees);
		rect = new RectCandidate(up, down, left, right, centerX, centerY, width, height, angle);
		return true;
	}

	/// <summary>边缘对类型选择（枚举语义见 decompiled.cs:143-179；IdeaWidth/IdeaHeight 用于最近/最不接近）。</summary>
	internal static bool IsBetter(RectFindOptions options, RectCandidate candidate, RectCandidate current)
	{
		if (current == null)
		{
			return true;
		}
		switch (options.EdgeType)
		{
			case 1:
				return candidate.Width > current.Width;
			case 2:
				return candidate.Width < current.Width;
			case 3:
				return candidate.Strength > current.Strength;
			case 4:
				return candidate.Strength < current.Strength;
			case 5:
				return candidate.Order < current.Order;
			case 6:
				return candidate.Order > current.Order;
			case 7:
				return IdealDistance(candidate, options) < IdealDistance(current, options);
			case 8:
				return IdealDistance(candidate, options) > IdealDistance(current, options);
			default:
				throw new InvalidOperationException($"边缘对类型取值无效：{options.EdgeType}");
		}
	}

	private static double IdealDistance(RectCandidate rect, RectFindOptions options)
	{
		return Math.Abs(rect.Width - options.IdeaWidth) + Math.Abs(rect.Height - options.IdeaHeight);
	}

	/// <summary>两点到直线（无限延长）的垂距。</summary>
	internal static double Distance(RectFindLine line, double x, double y)
	{
		double dx = line.DirectionX;
		double dy = line.DirectionY;
		double length = Math.Sqrt(dx * dx + dy * dy);
		if (!(length > 0))
		{
			return double.PositiveInfinity;
		}
		return Math.Abs((x - line.StartX) * (-dy / length) + (y - line.StartY) * (dx / length));
	}

	internal static bool TryIntersect(RectFindLine left, RectFindLine right, out double x, out double y)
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

	/// <summary>剔除 + 拟合（与已交付直线查找同口径：剔除距离 + 每轮剔除点数，最多三轮）。</summary>
	internal static FitResult FitWithRejection(List<RectFindPoint> edges, RectFindOptions options)
	{
		List<int> kept = Enumerable.Range(0, edges.Count).ToList();
		FitResult fit = default;
		for (int attempt = 0; ; attempt++)
		{
			if (kept.Count < 2)
			{
				throw new InvalidOperationException("剔除后剩余边缘点不足，无法拟合直线。");
			}
			RectFindPoint[] points = kept.Select(index => edges[index]).ToArray();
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

	private static FitResult FitLine(IReadOnlyList<RectFindPoint> edges, RectFindOptions options)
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

	internal static bool Judge(RectFindOptions options, RectFindBox rect)
	{
		if (options.AngleLimitEnable && (rect.AngleDegrees < options.AngleLimitLow || rect.AngleDegrees > options.AngleLimitHigh))
		{
			return false;
		}
		if (options.CenterXLimitEnable && (rect.CenterX < options.CenterXLimitLow || rect.CenterX > options.CenterXLimitHigh))
		{
			return false;
		}
		if (options.CenterYLimitEnable && (rect.CenterY < options.CenterYLimitLow || rect.CenterY > options.CenterYLimitHigh))
		{
			return false;
		}
		if (options.RectWidthLimitEnable && (rect.Width < options.RectWidthLimitLow || rect.Width > options.RectWidthLimitHigh))
		{
			return false;
		}
		if (options.RectHeightLimitEnable && (rect.Height < options.RectHeightLimitLow || rect.Height > options.RectHeightLimitHigh))
		{
			return false;
		}
		return true;
	}

	/// <summary>矩形角度归一到 (-90,90]（宽轴方向；同原厂矩形角度口径）。</summary>
	internal static double NormalizeRightAngle(double angle)
	{
		double value = angle % 180d;
		if (value <= -90d)
		{
			value += 180d;
		}
		else if (value > 90d)
		{
			value -= 180d;
		}
		return value;
	}

	private static double NormalizeAngle(double angle)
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

	/// <summary>一条边的候选直线（含参与点与平均对比度，用于边缘对强度选择）。</summary>
	internal sealed class Candidate
	{
		public Candidate(RectFindLine line, List<RectFindPoint> points, double strength)
		{
			Line = line;
			Points = points;
			Strength = strength;
		}

		public RectFindLine Line { get; }

		public List<RectFindPoint> Points { get; }

		/// <summary>参与点的平均边缘对比度（measure_pos 振幅绝对值均值）。</summary>
		public double Strength { get; }
	}

	/// <summary>四线矩形候选。</summary>
	internal sealed class RectCandidate
	{
		public RectCandidate(Candidate up, Candidate down, Candidate left, Candidate right,
			double centerX, double centerY, double width, double height, double angleDegrees)
		{
			Up = up;
			Down = down;
			Left = left;
			Right = right;
			CenterX = centerX;
			CenterY = centerY;
			Width = width;
			Height = height;
			AngleDegrees = angleDegrees;
		}

		public Candidate Up { get; }

		public Candidate Down { get; }

		public Candidate Left { get; }

		public Candidate Right { get; }

		public double CenterX { get; }

		public double CenterY { get; }

		public double Width { get; }

		public double Height { get; }

		public double AngleDegrees { get; }

		public int Order { get; set; }

		public double Strength => Up.Strength + Down.Strength + Left.Strength + Right.Strength;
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
