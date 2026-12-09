using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.MultiLineFind;

/// <summary>检测区域（像素；角度为宽度轴，图像坐标顺时针为正）。</summary>
public sealed class MultiLineFindBox
{
	public MultiLineFindBox(double centerX, double centerY, double width, double height, double angleDegrees)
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

/// <summary>一次多直线查找的输入参数（键名与 IMVSMultiLineFindModuAlgorithm.xml 声明一致）。</summary>
public sealed class MultiLineFindOptions
{
	/// <summary>滤波核半宽，范围 [1,50]（AlgorithmTab.xml:40-50，默认 2）。</summary>
	public int GradientFieldSize { get; set; }

	/// <summary>投影长度，范围 [3,100]（AlgorithmTab.xml:51-61，默认 10）。</summary>
	public int ProjectionLength { get; set; }

	/// <summary>绝对边缘阈值，范围 [0,255]（AlgorithmTab.xml:62-72，默认 5）。</summary>
	public int EdgeThreshold { get; set; }

	/// <summary>相对边缘阈值，范围 [0,100]（AlgorithmTab.xml:73-83，默认 0）。</summary>
	public int NormalContrast { get; set; }

	/// <summary>直线边缘极性：1=由黑到白、2=由白到黑、3=任意（同一条线可有两种极性）、
	/// 4=黑到白或白到黑（同一条线只有一种极性）
	/// （IMVSMultiLineFindModuAlgorithmTab.xml:84-117，默认 1）。</summary>
	public int EdgePolarity { get; set; }

	/// <summary>边缘角度容忍，范围 [0,90]（AlgorithmTab.xml:118-128，默认 15/20，见实现注释）。</summary>
	public int EdgeAngleTolerance { get; set; }

	/// <summary>边缘距离容忍，范围 [0,100]（AlgorithmTab.xml:129-139，默认 1）。</summary>
	public int EdgeDistTolerance { get; set; }

	/// <summary>多线最大条数，范围 [1,1000]（AlgorithmTab.xml:140-150，默认 2）。</summary>
	public int LineMaxNum { get; set; }

	/// <summary>覆盖率阈值，范围 [0,100]（AlgorithmTab.xml:151-161，默认 50/10，见实现注释）。</summary>
	public int LineCoverage { get; set; }

	/// <summary>旋转角度容忍，范围 [0,90]（AlgorithmTab.xml:162-172，默认 10）。</summary>
	public int LineRotationTolerance { get; set; }

	/// <summary>拟合方式：1=最小二乘、2=huber、3=tukey（AlgorithmTab.xml:173-200，默认 2）。</summary>
	public int LineFitFun { get; set; }

	/// <summary>排序类型：1=得分（内群点数降序）、2=ROI 方向、3=ROI 反方向
	/// （AlgorithmTab.xml:201-228，默认 1）。</summary>
	public int SortType { get; set; }

	/// <summary>边缘点数限制最大值，范围 [1,9999999]（AlgorithmTab.xml:229-240，默认 5000）。</summary>
	public int EdgesNumMax { get; set; }

	public bool EdgePointsNumLimitEnable { get; set; }

	public int EdgePointsNumLimitLow { get; set; }

	public int EdgePointsNumLimitHigh { get; set; }

	public bool LineNumLimitEnable { get; set; }

	public int LineNumLimitLow { get; set; }

	public int LineNumLimitHigh { get; set; }
}

/// <summary>一个边缘点（原厂 MultiLineFindResult 的 EdgesInfo 字段）。</summary>
public sealed class MultiLineFindEdge
{
	public double X { get; set; }

	public double Y { get; set; }

	/// <summary>相对所属直线法向的极性：1=由黑到白、2=由白到黑；未归线时为 0。</summary>
	public int Polarity { get; set; }

	/// <summary>梯度幅值（0..255 标度）。</summary>
	public double Magnitude { get; set; }

	/// <summary>梯度方向（度，图像坐标顺时针为正）。</summary>
	public double Orientation { get; set; }

	/// <summary>到所属直线的带符号距离；未归线时为 0。</summary>
	public double Dist { get; set; }

	/// <summary>1=归入输出直线；0=未被任何输出直线接受。</summary>
	public int Status { get; set; }

	/// <summary>投影区域索引（按 ProjectionLength 把 ROI 宽度轴分条）。</summary>
	public int CaliperIndex { get; set; }

	/// <summary>所属直线索引；-1 表示未归线。</summary>
	public int LineIndex { get; set; } = -1;
}

/// <summary>一条输出直线（原厂 MultiLineFindResult 的 LinesInfo / Line* 字段）。</summary>
public sealed class MultiLineFindLine
{
	public double StartX { get; set; }

	public double StartY { get; set; }

	public double EndX { get; set; }

	public double EndY { get; set; }

	public double AngleDegrees { get; set; }

	public double FitError { get; set; }

	public double Intensity { get; set; }

	public double CoverageScore { get; set; }

	public int InliersNum { get; set; }

	public int LineIndex { get; set; }

	/// <summary>直线到图像原点的有符号距离（排序用）。</summary>
	public double Rho { get; set; }
}

/// <summary>模块输出（原厂 MultiLineFindResult 的端口字段）。</summary>
public sealed class MultiLineFindOutcome
{
	public int Status { get; set; }

	public List<MultiLineFindLine> Lines { get; } = new List<MultiLineFindLine>();

	public List<MultiLineFindEdge> Edges { get; } = new List<MultiLineFindEdge>();
}

/// <summary>
/// 多直线查找（原厂 Location/IMVSMultiLineFindModu）：
/// 在矩形检测区内做亚像素边缘提取 → 轮廓切分直线段 → 按角度/距离合并成多条约直线 →
/// 拟合（LS/Huber/Tukey）→ 按得分或 Rho 排序 → 输出直线与全部边缘点。
///
/// 证据：
///   · 端口：modules/Location/IMVSMultiLineFindModu/IMVSMultiLineFindModu.xml:31-168；
///   · 参数默认值：IMVSMultiLineFindModuAlgorithm.xml（GradientFieldSize=2、ProjectionLength=10、
///     EdgeThreshold=5、NormalContrast=0、EdgePolarity=1、EdgeAngleTolerance=20、EdgeDistTolerance=1、
///     LineMaxNum=2、LineCoverage=10、LineRotationTolerance=10、LineFitFun=2、SortType=1、EdgesNumMax=5000）；
///   · 枚举/范围/显隐：IMVSMultiLineFindModuAlgorithmTab.xml:40-240、249-356；
///   · 原生入口：IMVSMultiLineFindModu.dll 字符串 <c>IMVSLineFindAlg_Process</c>、
///     <c>CreateMultiLineFindToolInstance</c>；MVDMultiLineFindCpp.dll 的
///     <c>Only rectangle as ROI supported</c> / <c>MaskImg</c>；
///   · 角度/距离/覆盖率/排序语义：托管枚举 decompiled.cs:135-191，
///     参数注释 decompiled.cs:247-529。
///
/// 实现注释（与 AlgorithmTab 的 CurValue 差异）：
///   本框架按 Algorithm.xml 的 DefaultValue 先写入参数表（SevModule.ApplyDefaultParams），
///   因此新模块 EdgeAngleTolerance=20、LineCoverage=10；AlgorithmTab 的 CurValue 15/50 只在
///   参数页显示层出现，不覆盖运行值。工具从 Params 读取，故以 20/10 为准。
///
/// HALCON 对标说明（差异登记）：原厂内部为 MVD 多直线 SDK；本方用 gauss 平滑 + canny 亚像素边缘，
/// 以 segment_contours_xld 切直线段，再用角度/距离聚类，最后用 fit_line_contour_xld 拟合。
/// 覆盖率按「投影长度分箱的覆盖比例 × 100」计算；EdgePolarity 的 Mixed/Either 按
/// decompiled.cs:141-152 的注释语义实现。
/// </summary>
public static class MultiLineFindAlgorithm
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
				$"多直线查找只支持黑白 8 位（Mono8）输入，当前像素格式 {image.DetailedPixelFormat}；请先转换为 Mono8。");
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

	public static MultiLineFindOutcome Run(ImageData image, MultiLineFindBox box, MultiLineFindOptions options,
		List<(float[] Xs, float[] Ys)> blindAreas)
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
			throw new InvalidOperationException("多直线查找检测区域宽高必须大于 0：请先绘制检测区域。");
		}
		if (options.GradientFieldSize < 1 || options.GradientFieldSize > 50)
		{
			throw new InvalidOperationException($"多直线查找滤波核半宽超出范围 [1,50]：{options.GradientFieldSize}");
		}
		if (options.ProjectionLength < 3 || options.ProjectionLength > 100)
		{
			throw new InvalidOperationException($"多直线查找投影长度超出范围 [3,100]：{options.ProjectionLength}");
		}
		if (options.LineMaxNum < 1 || options.LineMaxNum > 1000)
		{
			throw new InvalidOperationException($"多直线查找最大条数超出范围 [1,1000]：{options.LineMaxNum}");
		}
		if (options.EdgesNumMax < 1)
		{
			throw new InvalidOperationException($"多直线查找边缘点数上限必须不小于 1：{options.EdgesNumMax}");
		}
		if (options.EdgePolarity < 1 || options.EdgePolarity > 4)
		{
			throw new InvalidOperationException($"多直线查找边缘极性取值无效：{options.EdgePolarity}");
		}

		blindAreas = blindAreas ?? new List<(float[] Xs, float[] Ys)>();
		MultiLineFindOutcome outcome = new MultiLineFindOutcome();
		using HObject himage = ToHImage(image);
		using HObject region = BuildDetectRegion(image.Width, image.Height, box, blindAreas);
		using HObject reduced = region == null ? null : Reduce(himage, region);
		HObject work = reduced ?? himage;
		double sigma = Math.Max(0.4, options.GradientFieldSize / 2d);
		using HObject smoothed = Smooth(work, sigma);
		using HObject gradientX = Derivate(smoothed, sigma, "x");
		using HObject gradientY = Derivate(smoothed, sigma, "y");
		double low = Math.Max(0.5, options.EdgeThreshold / 2d);
		double high = Math.Max(low + 1d, options.EdgeThreshold);
		HOperatorSet.EdgesSubPix(smoothed, out HObject contours, "canny", Math.Clamp(sigma, 0.4, 5.0), low, high);
		using (contours)
		{
			int contourCount = contours.CountObj();
			int totalPoints = CountContourPoints(contours, contourCount);
			int step = Math.Max(1, (int)Math.Ceiling(totalPoints / (double)options.EdgesNumMax));
			List<Segment> segments = new List<Segment>();
			int pointIndex = 0;
			for (int index = 1; index <= contourCount; index++)
			{
				using HObject contour = contours.SelectObj(index);
				ReadContourEdges(contour, smoothed, gradientX, gradientY, box, options, blindAreas, step, ref pointIndex, outcome.Edges);
				ReadContourSegments(contour, smoothed, gradientX, gradientY, image.Width, image.Height, options, segments);
			}
			List<Group> groups = GroupSegments(segments, options);
			BuildLines(image, smoothed, gradientX, gradientY, options, groups, outcome);
		}

		Judge(options, outcome);
		return outcome;
	}

	private static int CountContourPoints(HObject contours, int contourCount)
	{
		int total = 0;
		for (int index = 1; index <= contourCount; index++)
		{
			using HObject contour = contours.SelectObj(index);
			HOperatorSet.GetContourXld(contour, out HTuple rows, out HTuple columns);
			using (rows)
			using (columns)
			{
				total += rows.Length;
			}
		}
		return total;
	}

	private static void ReadContourEdges(HObject contour, HObject image, HObject gradientX, HObject gradientY,
		MultiLineFindBox box, MultiLineFindOptions options, List<(float[] Xs, float[] Ys)> blindAreas,
		int step, ref int pointIndex, List<MultiLineFindEdge> edges)
	{
		HOperatorSet.GetContourXld(contour, out HTuple rows, out HTuple columns);
		using (rows)
		using (columns)
		{
			int count = rows.Length;
			if (count == 0)
			{
				return;
			}
			using HTuple grayX = ReadGray(gradientX, rows, columns);
			using HTuple grayY = ReadGray(gradientY, rows, columns);
			double radians = box.AngleDegrees * Math.PI / 180d;
			double axisX = Math.Cos(radians);
			double axisY = Math.Sin(radians);
			for (int i = 0; i < count; i++, pointIndex++)
			{
				if (pointIndex % step != 0)
				{
					continue;
				}
				double x = columns[i].D;
				double y = rows[i].D;
				if (IsInAnyPolygon(x, y, blindAreas))
				{
					continue;
				}
				double gx = grayX[i].D;
				double gy = grayY[i].D;
				double magnitude = Math.Sqrt(gx * gx + gy * gy);
				if (magnitude < options.EdgeThreshold)
				{
					continue;
				}
				if (options.NormalContrast > 0 && magnitude < options.NormalContrast / 100d * 255d)
				{
					continue;
				}
				double across = (x - box.CenterX) * axisX + (y - box.CenterY) * axisY;
				int caliperIndex = (int)Math.Floor((across + box.Width / 2d) / options.ProjectionLength);
				caliperIndex = Math.Clamp(caliperIndex, 0, Math.Max(0, (int)Math.Ceiling(box.Width / options.ProjectionLength) - 1));
				edges.Add(new MultiLineFindEdge
				{
					X = x,
					Y = y,
					Magnitude = Math.Min(255d, magnitude),
					Orientation = Math.Atan2(gy, gx) * 180d / Math.PI,
					CaliperIndex = caliperIndex,
					Status = 0,
					LineIndex = -1
				});
			}
		}
	}

	private static void ReadContourSegments(HObject contour, HObject image, HObject gradientX, HObject gradientY,
		int imageWidth, int imageHeight, MultiLineFindOptions options, List<Segment> segments)
	{
		double maxLineDist = Math.Max(1d, options.EdgeDistTolerance);
		HOperatorSet.SegmentContoursXld(contour, out HObject split, "lines", 5, maxLineDist, maxLineDist * 2d);
		using (split)
		{
			int count = split.CountObj();
			for (int index = 1; index <= count; index++)
			{
				using HObject part = split.SelectObj(index);
				HOperatorSet.GetContourXld(part, out HTuple partRows, out HTuple partColumns);
				using (partRows)
				using (partColumns)
				{
					if (partRows.Length < 2)
					{
						continue;
					}
				}
				HOperatorSet.FitLineContourXld(part, LineAlgorithm(options.LineFitFun), -1, 0, 3, 2.0,
					out HTuple rowBegin, out HTuple columnBegin, out HTuple rowEnd, out HTuple columnEnd,
					out HTuple normalRow, out HTuple normalColumn, out HTuple distance);
				try
				{
					if (rowBegin.Length != 1 || columnBegin.Length != 1 || rowEnd.Length != 1 || columnEnd.Length != 1)
					{
						continue;
					}
					double startX = columnBegin.D;
					double startY = rowBegin.D;
					double endX = columnEnd.D;
					double endY = rowEnd.D;
					double length = Math.Sqrt((endX - startX) * (endX - startX) + (endY - startY) * (endY - startY));
					if (length < options.ProjectionLength)
					{
						continue;
					}
					double angle = NormalizeLineAngle(Math.Atan2(endY - startY, endX - startX) * 180d / Math.PI);
					double radians = angle * Math.PI / 180d;
					double normalX = -Math.Sin(radians);
					double normalY = Math.Cos(radians);
					double middleX = (startX + endX) / 2d;
					double middleY = (startY + endY) / 2d;
					int polarity = ReadPolarity(image, imageWidth, imageHeight, middleX, middleY, normalX, normalY);
					if (options.EdgePolarity == 1 && polarity != 1)
					{
						continue;
					}
					if (options.EdgePolarity == 2 && polarity != 2)
					{
						continue;
					}
					double magnitude = ReadMagnitude(gradientX, gradientY, imageWidth, imageHeight, middleX, middleY);
					segments.Add(new Segment
					{
						StartX = startX,
						StartY = startY,
						EndX = endX,
						EndY = endY,
						MiddleX = middleX,
						MiddleY = middleY,
						AngleDegrees = angle,
						NormalX = normalX,
						NormalY = normalY,
						Length = length,
						Polarity = polarity,
						Magnitude = magnitude
					});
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
	}

	private static int ReadPolarity(HObject image, int imageWidth, int imageHeight, double x, double y, double normalX, double normalY)
	{
		double nearX = Math.Clamp(x - normalX * 2d, 0d, imageWidth - 1d);
		double nearY = Math.Clamp(y - normalY * 2d, 0d, imageHeight - 1d);
		double farX = Math.Clamp(x + normalX * 2d, 0d, imageWidth - 1d);
		double farY = Math.Clamp(y + normalY * 2d, 0d, imageHeight - 1d);
		HOperatorSet.GetGrayval(image, new HTuple(nearY), new HTuple(nearX), out HTuple nearGray);
		using (nearGray)
		{
			HOperatorSet.GetGrayval(image, new HTuple(farY), new HTuple(farX), out HTuple farGray);
			using (farGray)
			{
				return nearGray.D <= farGray.D ? 1 : 2;
			}
		}
	}

	private static double ReadMagnitude(HObject gradientX, HObject gradientY, int imageWidth, int imageHeight, double x, double y)
	{
		double clampedX = Math.Clamp(x, 0d, imageWidth - 1d);
		double clampedY = Math.Clamp(y, 0d, imageHeight - 1d);
		HOperatorSet.GetGrayval(gradientX, new HTuple(clampedY), new HTuple(clampedX), out HTuple grayX);
		using (grayX)
		{
			HOperatorSet.GetGrayval(gradientY, new HTuple(clampedY), new HTuple(clampedX), out HTuple grayY);
			using (grayY)
			{
				return Math.Min(255d, Math.Sqrt(grayX.D * grayX.D + grayY.D * grayY.D));
			}
		}
	}

	private static HTuple ReadGray(HObject image, HTuple rows, HTuple columns)
	{
		HOperatorSet.GetGrayval(image, rows, columns, out HTuple values);
		return values;
	}

	/// <summary>
	/// 直线段聚类：按长度降序取种子；角度差 ≤ LineRotationTolerance 且中点到当前线距离 ≤ EdgeDistTolerance
	/// 的段并入同一组。EdgePolarity=4（Either）时同一条线只允许一种极性（decompiled.cs:150-152）。
	/// </summary>
	internal static List<Group> GroupSegments(List<Segment> segments, MultiLineFindOptions options)
	{
		List<Segment> remaining = segments.OrderByDescending(segment => segment.Length).ToList();
		List<Group> groups = new List<Group>();
		while (remaining.Count > 0)
		{
			Segment seed = remaining[0];
			remaining.RemoveAt(0);
			Group group = new Group(seed.Polarity);
			group.Segments.Add(seed);
			LineEquation line = FitSegments(group.Segments);
			bool added = true;
			while (added)
			{
				added = false;
				for (int i = remaining.Count - 1; i >= 0; i--)
				{
					Segment candidate = remaining[i];
					if (options.EdgePolarity == 4 && candidate.Polarity != group.Polarity)
					{
						continue;
					}
					if (AngleDifference(candidate.AngleDegrees, line.AngleDegrees) > options.LineRotationTolerance)
					{
						continue;
					}
					if (Math.Abs(line.Distance(candidate.MiddleX, candidate.MiddleY)) > options.EdgeDistTolerance)
					{
						continue;
					}
					group.Segments.Add(candidate);
					remaining.RemoveAt(i);
					line = FitSegments(group.Segments);
					added = true;
				}
			}
			groups.Add(group);
		}
		return groups;
	}

	private static void BuildLines(ImageData image, HObject smoothed, HObject gradientX, HObject gradientY,
		MultiLineFindOptions options, List<Group> groups, MultiLineFindOutcome outcome)
	{
		List<MultiLineFindLine> candidates = new List<MultiLineFindLine>();
		Dictionary<MultiLineFindLine, List<CandidateEdge>> candidateEdges =
			new Dictionary<MultiLineFindLine, List<CandidateEdge>>();
		foreach (Group group in groups)
		{
			LineEquation line = FitSegments(group.Segments);
			List<int> indices = new List<int>();
			for (int i = 0; i < outcome.Edges.Count; i++)
			{
				MultiLineFindEdge edge = outcome.Edges[i];
				if (Math.Abs(line.Distance(edge.X, edge.Y)) > options.EdgeDistTolerance)
				{
					continue;
				}
				double normalAngle = line.AngleDegrees + 90d;
				if (AngleDifference(edge.Orientation, normalAngle) > options.EdgeAngleTolerance)
				{
					continue;
				}
				if (options.EdgePolarity == 4 && PolarityForLine(edge, line) != group.Polarity)
				{
					continue;
				}
				indices.Add(i);
			}
			if (indices.Count < 2)
			{
				continue;
			}
			FitResult fit = FitEdges(outcome.Edges, indices, options.LineFitFun);
			if (fit == null)
			{
				continue;
			}
			double coverage = ComputeCoverage(outcome.Edges, indices, fit, options.ProjectionLength);
			if (coverage < options.LineCoverage)
			{
				continue;
			}
			double intensity = indices.Average(index => outcome.Edges[index].Magnitude);
			MultiLineFindLine resultLine = new MultiLineFindLine
			{
				StartX = fit.StartX,
				StartY = fit.StartY,
				EndX = fit.EndX,
				EndY = fit.EndY,
				AngleDegrees = fit.AngleDegrees,
				FitError = fit.Error,
				Intensity = intensity,
				CoverageScore = coverage,
				InliersNum = indices.Count,
				Rho = fit.NormalX * fit.CenterX + fit.NormalY * fit.CenterY
			};
			candidates.Add(resultLine);
			candidateEdges[resultLine] = indices
				.Select(index => new CandidateEdge
				{
					EdgeIndex = index,
					Distance = Math.Abs(fit.Distance(outcome.Edges[index].X, outcome.Edges[index].Y)),
					Line = fit
				})
				.ToList();
		}

		SortLines(candidates, options.SortType);
		int take = Math.Min(options.LineMaxNum, candidates.Count);
		for (int i = 0; i < take; i++)
		{
			MultiLineFindLine line = candidates[i];
			line.LineIndex = i;
			outcome.Lines.Add(line);
			foreach (CandidateEdge candidate in candidateEdges[line])
			{
				MultiLineFindEdge edge = outcome.Edges[candidate.EdgeIndex];
				if (edge.Status == 1)
				{
					continue;
				}
				edge.Status = 1;
				edge.LineIndex = i;
				edge.Dist = candidate.Distance;
				edge.Polarity = PolarityForLine(edge, candidate.Line);
			}
		}
	}

	/// <summary>排序：1=内群点数降序；2=Rho 升序；3=Rho 降序（AlgorithmTab.xml:201-228）。</summary>
	internal static void SortLines(List<MultiLineFindLine> lines, int sortType)
	{
		switch (sortType)
		{
			case 1:
				lines.Sort((left, right) =>
				{
					int byInliers = right.InliersNum.CompareTo(left.InliersNum);
					return byInliers != 0 ? byInliers : right.CoverageScore.CompareTo(left.CoverageScore);
				});
				break;
			case 2:
				lines.Sort((left, right) => left.Rho.CompareTo(right.Rho));
				break;
			case 3:
				lines.Sort((left, right) => right.Rho.CompareTo(left.Rho));
				break;
			default:
				throw new InvalidOperationException($"多直线查找排序类型取值无效：{sortType}");
		}
	}

	/// <summary>
	/// 输出判定：边缘点数量/直线数量范围（同族卡尺工具 LimitJudge 口径）。
	/// 证据：IMVSMultiLineFindModu.dll 字符串 <c>CIMVSMVMultiLineFindModu::LimitJudge</c> 对应的
	/// <c>CIMVSMultiLineFindModu::LimitJudge</c>；参数范围 AlgorithmTab.xml:249-356。
	/// </summary>
	internal static void Judge(MultiLineFindOptions options, MultiLineFindOutcome outcome)
	{
		bool pass = outcome.Lines.Count > 0;
		if (pass && options.EdgePointsNumLimitEnable)
		{
			pass = outcome.Edges.Count >= options.EdgePointsNumLimitLow && outcome.Edges.Count <= options.EdgePointsNumLimitHigh;
		}
		if (pass && options.LineNumLimitEnable)
		{
			pass = outcome.Lines.Count >= options.LineNumLimitLow && outcome.Lines.Count <= options.LineNumLimitHigh;
		}
		outcome.Status = pass ? 1 : 0;
	}

	private static double ComputeCoverage(List<MultiLineFindEdge> edges, List<int> indices, FitResult fit, int projectionLength)
	{
		double min = double.PositiveInfinity;
		double max = double.NegativeInfinity;
		HashSet<int> bins = new HashSet<int>();
		foreach (int index in indices)
		{
			MultiLineFindEdge edge = edges[index];
			double projection = (edge.X - fit.CenterX) * fit.DirectionX + (edge.Y - fit.CenterY) * fit.DirectionY;
			min = Math.Min(min, projection);
			max = Math.Max(max, projection);
			bins.Add((int)Math.Floor(projection / projectionLength));
		}
		double length = max - min;
		if (!(length > 0))
		{
			return 0;
		}
		int expected = Math.Max(1, (int)Math.Ceiling(length / projectionLength));
		return Math.Min(100d, 100d * bins.Count / expected);
	}

	private static FitResult FitEdges(List<MultiLineFindEdge> edges, List<int> indices, int fitFun)
	{
		double[] rows = indices.Select(index => edges[index].Y).ToArray();
		double[] columns = indices.Select(index => edges[index].X).ToArray();
		using HTuple rowTuple = new HTuple(rows);
		using HTuple columnTuple = new HTuple(columns);
		HOperatorSet.GenContourPolygonXld(out HObject contour, rowTuple, columnTuple);
		using (contour)
		{
			HOperatorSet.FitLineContourXld(contour, LineAlgorithm(fitFun), -1, 0, 3, 2.0,
				out HTuple rowBegin, out HTuple columnBegin, out HTuple rowEnd, out HTuple columnEnd,
				out HTuple normalRow, out HTuple normalColumn, out HTuple distance);
			try
			{
				if (rowBegin.Length != 1 || normalRow.Length != 1)
				{
					return null;
				}
				double centerX = columns.Average();
				double centerY = rows.Average();
				double angle = NormalizeLineAngle(Math.Atan2(rowEnd.D - rowBegin.D, columnEnd.D - columnBegin.D) * 180d / Math.PI);
				double radians = angle * Math.PI / 180d;
				double normalX = -Math.Sin(radians);
				double normalY = Math.Cos(radians);
				double offset = normalX * centerX + normalY * centerY;
				double error = Math.Sqrt(rows.Select((row, i) =>
				{
					double delta = normalX * columns[i] + normalY * row - offset;
					return delta * delta;
				}).Average());
				double directionX = Math.Cos(radians);
				double directionY = Math.Sin(radians);
				double[] projections = rows.Select((row, i) => (columns[i] - centerX) * directionX + (row - centerY) * directionY).ToArray();
				double min = projections.Min();
				double max = projections.Max();
				return new FitResult
				{
					StartX = centerX + directionX * min,
					StartY = centerY + directionY * min,
					EndX = centerX + directionX * max,
					EndY = centerY + directionY * max,
					AngleDegrees = angle,
					NormalX = normalX,
					NormalY = normalY,
					CenterX = centerX,
					CenterY = centerY,
					DirectionX = directionX,
					DirectionY = directionY,
					Offset = offset,
					Error = error
				};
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

	private static LineEquation FitSegments(List<Segment> segments)
	{
		double sumX = 0;
		double sumY = 0;
		double count = 0;
		foreach (Segment segment in segments)
		{
			sumX += segment.StartX + segment.EndX;
			sumY += segment.StartY + segment.EndY;
			count += 2;
		}
		double centerX = sumX / count;
		double centerY = sumY / count;
		double sxx = 0;
		double sxy = 0;
		double syy = 0;
		foreach (Segment segment in segments)
		{
			Accumulate(segment.StartX, segment.StartY, centerX, centerY, ref sxx, ref sxy, ref syy);
			Accumulate(segment.EndX, segment.EndY, centerX, centerY, ref sxx, ref sxy, ref syy);
		}
		double angle = 0.5 * Math.Atan2(2 * sxy, sxx - syy) * 180d / Math.PI;
		angle = NormalizeLineAngle(angle);
		double radians = angle * Math.PI / 180d;
		double normalX = -Math.Sin(radians);
		double normalY = Math.Cos(radians);
		return new LineEquation
		{
			CenterX = centerX,
			CenterY = centerY,
			AngleDegrees = angle,
			NormalX = normalX,
			NormalY = normalY,
			Offset = normalX * centerX + normalY * centerY
		};
	}

	private static void Accumulate(double x, double y, double centerX, double centerY,
		ref double sxx, ref double sxy, ref double syy)
	{
		double dx = x - centerX;
		double dy = y - centerY;
		sxx += dx * dx;
		sxy += dx * dy;
		syy += dy * dy;
	}

	internal static double AngleDifference(double left, double right)
	{
		double difference = Math.Abs(left - right) % 180d;
		return difference > 90d ? 180d - difference : difference;
	}

	internal static double NormalizeLineAngle(double angle)
	{
		double value = angle % 180d;
		if (value < -90d)
		{
			value += 180d;
		}
		else if (value >= 90d)
		{
			value -= 180d;
		}
		return value;
	}

	private static int PolarityForLine(MultiLineFindEdge edge, FitResult line)
	{
		double radians = edge.Orientation * Math.PI / 180d;
		double gx = Math.Cos(radians);
		double gy = Math.Sin(radians);
		return gx * line.NormalX + gy * line.NormalY >= 0 ? 1 : 2;
	}

	private static int PolarityForLine(MultiLineFindEdge edge, LineEquation line)
	{
		double radians = edge.Orientation * Math.PI / 180d;
		double gx = Math.Cos(radians);
		double gy = Math.Sin(radians);
		return gx * line.NormalX + gy * line.NormalY >= 0 ? 1 : 2;
	}

	private static string LineAlgorithm(int fitFun)
	{
		switch (fitFun)
		{
			case 1:
				return "algebraic";
			case 2:
				return "huber";
			case 3:
				return "tukey";
			default:
				throw new InvalidOperationException($"多直线查找拟合方式取值无效：{fitFun}");
		}
	}

	private static HObject Reduce(HObject image, HObject region)
	{
		HOperatorSet.ReduceDomain(image, region, out HObject reduced);
		return reduced;
	}

	private static HObject Smooth(HObject image, double sigma)
	{
		HOperatorSet.SmoothImage(image, out HObject smoothed, "gauss", sigma);
		return smoothed;
	}

	private static HObject Derivate(HObject image, double sigma, string direction)
	{
		HOperatorSet.DerivateGauss(image, out HObject derivative, sigma, direction);
		return derivative;
	}

	internal static HObject BuildDetectRegion(int imageWidth, int imageHeight, MultiLineFindBox box,
		List<(float[] Xs, float[] Ys)> blindAreas)
	{
		bool hasBlindAreas = blindAreas != null && blindAreas.Count > 0;
		bool fullImage = box.Width >= imageWidth - 0.5 && box.Height >= imageHeight - 0.5
			&& Math.Abs(box.AngleDegrees) < 1e-6;
		if (fullImage && !hasBlindAreas)
		{
			return null;
		}
		HObject region;
		if (fullImage)
		{
			HOperatorSet.GenRectangle1(out region, 0, 0, imageHeight - 1, imageWidth - 1);
		}
		else
		{
			double radians = box.AngleDegrees * Math.PI / 180d;
			double cos = Math.Cos(radians);
			double sin = Math.Sin(radians);
			double halfWidth = box.Width / 2d;
			double halfHeight = box.Height / 2d;
			double[] dx = { -halfWidth, halfWidth, halfWidth, -halfWidth };
			double[] dy = { -halfHeight, -halfHeight, halfHeight, halfHeight };
			double[] rows = new double[4];
			double[] columns = new double[4];
			for (int i = 0; i < 4; i++)
			{
				columns[i] = box.CenterX + dx[i] * cos - dy[i] * sin;
				rows[i] = box.CenterY + dx[i] * sin + dy[i] * cos;
			}
			HOperatorSet.GenRegionPolygonFilled(out region, new HTuple(rows), new HTuple(columns));
		}
		try
		{
			if (hasBlindAreas)
			{
				foreach ((float[] xs, float[] ys) in blindAreas)
				{
					if (xs.Length < 3 || xs.Length != ys.Length)
					{
						continue;
					}
					double[] polygonRows = ys.Select(value => (double)value).ToArray();
					double[] polygonColumns = xs.Select(value => (double)value).ToArray();
					HOperatorSet.GenRegionPolygonFilled(out HObject blindRegion, new HTuple(polygonRows), new HTuple(polygonColumns));
					try
					{
						HOperatorSet.Difference(region, blindRegion, out HObject remain);
						region.Dispose();
						region = remain;
					}
					finally
					{
						blindRegion.Dispose();
					}
				}
			}
			return region;
		}
		catch
		{
			region.Dispose();
			throw;
		}
	}

	internal static bool IsInAnyPolygon(double x, double y, List<(float[] Xs, float[] Ys)> areas)
	{
		if (areas == null)
		{
			return false;
		}
		foreach ((float[] xs, float[] ys) in areas)
		{
			if (xs == null || ys == null || xs.Length < 3 || xs.Length != ys.Length)
			{
				continue;
			}
			bool inside = false;
			for (int i = 0, j = xs.Length - 1; i < xs.Length; j = i++)
			{
				if ((ys[i] > y) != (ys[j] > y)
					&& x < (xs[j] - xs[i]) * (y - ys[i]) / (ys[j] - ys[i]) + xs[i])
				{
					inside = !inside;
				}
			}
			if (inside)
			{
				return true;
			}
		}
		return false;
	}

	internal sealed class Segment
	{
		public double StartX { get; set; }

		public double StartY { get; set; }

		public double EndX { get; set; }

		public double EndY { get; set; }

		public double MiddleX { get; set; }

		public double MiddleY { get; set; }

		public double AngleDegrees { get; set; }

		public double NormalX { get; set; }

		public double NormalY { get; set; }

		public double Length { get; set; }

		public int Polarity { get; set; }

		public double Magnitude { get; set; }
	}

	internal sealed class Group
	{
		public Group(int polarity)
		{
			Polarity = polarity;
		}

		public List<Segment> Segments { get; } = new List<Segment>();

		public int Polarity { get; }
	}

	internal sealed class LineEquation
	{
		public double CenterX { get; set; }

		public double CenterY { get; set; }

		public double AngleDegrees { get; set; }

		public double NormalX { get; set; }

		public double NormalY { get; set; }

		public double Offset { get; set; }

		public double Distance(double x, double y)
		{
			return NormalX * x + NormalY * y - Offset;
		}
	}

	internal sealed class FitResult
	{
		public double StartX { get; set; }

		public double StartY { get; set; }

		public double EndX { get; set; }

		public double EndY { get; set; }

		public double AngleDegrees { get; set; }

		public double NormalX { get; set; }

		public double NormalY { get; set; }

		public double CenterX { get; set; }

		public double CenterY { get; set; }

		public double DirectionX { get; set; }

		public double DirectionY { get; set; }

		public double Offset { get; set; }

		public double Error { get; set; }

		public double Distance(double x, double y)
		{
			return NormalX * x + NormalY * y - Offset;
		}
	}

	private sealed class CandidateEdge
	{
		public int EdgeIndex { get; set; }

		public double Distance { get; set; }

		public FitResult Line { get; set; }
	}
}
