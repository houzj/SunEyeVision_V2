using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.LineFindGroup;

/// <summary>一个直线查找子项的检测参数（对应 AlgorithmTab.xml 内嵌“直线查找”页的可见项，键名 <c>参数名_子项Hash</c>）。</summary>
public sealed class LineFindGroupSubOptions
{
	/// <summary>边缘类型：1 最强、2 第一、3 最后、4 最接近中点（IMVSLineFindGroupModuAlgorithmTab.xml:50-83）。</summary>
	public int FindMode { get; set; } = 1;

	/// <summary>边缘极性：1 由暗到亮、2 由亮到暗、3 全部（同上 :107-134）。</summary>
	public int EdgePolarity { get; set; } = 3;

	/// <summary>边缘阈值（同上 :135-145，默认 5）。</summary>
	public int EdgeStrength { get; set; } = 5;

	/// <summary>平滑核（同上 :146-156，默认 1）。</summary>
	public int KernelSize { get; set; } = 1;

	/// <summary>卡尺数量（同上 :157-169，默认 6；ROI 自带卡尺数 ≥2 时以 ROI 为准）。</summary>
	public int RayNum { get; set; } = 6;

	/// <summary>投影宽度，即卡尺沿基线方向的宽度（同上 :219-229，默认 5）。</summary>
	public int RegionWidth { get; set; } = 5;
}

/// <summary>一个直线查找子项：子项名（Hash_模板名）+ 线卡尺 ROI + 检测参数。</summary>
public sealed class LineFindGroupItem
{
	public LineFindGroupItem(string name, RoiLineCaliper roi, LineFindGroupSubOptions options)
	{
		Name = name ?? string.Empty;
		Roi = roi;
		Options = options ?? new LineFindGroupSubOptions();
	}

	/// <summary>参数页列表项名，格式 <c>&lt;8位Hash&gt;_LineFind</c>（Cs:421-435）。</summary>
	public string Name { get; }

	/// <summary>子项线卡尺 ROI（UserBytesData <c>RoiType_&lt;Hash&gt;</c>，Cs:451-466）。</summary>
	public RoiLineCaliper Roi { get; }

	/// <summary>子项检测参数（UserStringData <c>&lt;参数名&gt;_&lt;Hash&gt;</c>，Cs:440-450）。</summary>
	public LineFindGroupSubOptions Options { get; }
}

/// <summary>组级 14 项拟合/判据参数（IMVSLineFindGroupModuAlgorithm.xml；默认值见 AlgorithmTab.xml:336-449）。</summary>
public sealed class LineFindGroupOptions
{
	/// <summary>每轮最多剔除的点数；0 = 剔除全部超差点（AlgorithmTab.xml:340-350，默认 0）。</summary>
	public int RejectNum { get; set; }

	/// <summary>超差距离阈值，像素（同 :351-361，默认 5）。</summary>
	public int RejectDist { get; set; } = 5;

	/// <summary>初始拟合：1 全局最优（ALS）、2 局部最优（LLS）（同 :385-406，默认 2）。</summary>
	public int InitType { get; set; } = 2;

	/// <summary>权重函数：1 最小二乘、2 Huber、3 Tukey（同 :407-434，默认 2）。</summary>
	public int WeightFunc { get; set; } = 2;

	/// <summary>最大迭代次数（同 :435-445，默认 20）。</summary>
	public int MaxIters { get; set; } = 20;

	public bool NumLimitEnable { get; set; }

	public int NumLimitLow { get; set; }

	public int NumLimitHigh { get; set; } = 100;

	public bool AngleLimitEnable { get; set; }

	public double AngleLimitLow { get; set; } = -180d;

	public double AngleLimitHigh { get; set; } = 180d;

	public bool ScoreLimitEnable { get; set; }

	public double ScoreLimitLow { get; set; }

	public double ScoreLimitHigh { get; set; } = 9999d;
}

/// <summary>拟合用的卡尺框（像素）。</summary>
public readonly struct LineFindGroupBox
{
	public LineFindGroupBox(double centerX, double centerY, double width, double height, double angleDegrees)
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

/// <summary>一条子项卡尺的检测边缘（带所属子项/卡尺序号，供合并拟合与结果显示）。</summary>
public sealed class LineFindGroupEdge
{
	public LineFindGroupEdge(double x, double y, int subItemIndex, int caliperIndex)
	{
		X = x;
		Y = y;
		SubItemIndex = subItemIndex;
		CaliperIndex = caliperIndex;
	}

	public double X { get; }

	public double Y { get; }

	public int SubItemIndex { get; }

	public int CaliperIndex { get; }

	public double Distance { get; internal set; }

	public bool Used { get; internal set; }
}

/// <summary>直线查找组合结果（输出端口：OutputLine/LineAngle/OutputFittingPoint/FitDist/FitUsedPoint/MinBoudingRect/DetectCaliperBox）。</summary>
public sealed class LineFindGroupOutcome
{
	public double StartX { get; set; }

	public double StartY { get; set; }

	public double EndX { get; set; }

	public double EndY { get; set; }

	/// <summary>直线角度，度，图像坐标顺时针为正，范围 (-180,180]。</summary>
	public double AngleDegrees { get; set; }

	/// <summary>拟合误差（内群点 RMS 残差），对应 LineFitScore。</summary>
	public double FitError { get; set; }

	public int FitStatus { get; set; }

	public int TotalPointCount => Edges.Count;

	public int UsedPointCount => Edges.Count(edge => edge.Used);

	public bool Passed { get; set; }

	/// <summary>所有子项检出的边缘点（供 OutputFittingPoint / FitDist / FitUsedPoint 按数组发布）。</summary>
	public List<LineFindGroupEdge> Edges { get; } = new List<LineFindGroupEdge>();

	/// <summary>每个子项的线卡尺检测区（供 MinBoudingRect 数组发布）。</summary>
	public List<LineFindGroupBox> MinBoundingRects { get; } = new List<LineFindGroupBox>();

	/// <summary>参与最终拟合的卡尺框（供 DetectCaliperBox 数组发布）。</summary>
	public List<LineFindGroupBox> DetectCaliperBoxes { get; } = new List<LineFindGroupBox>();
}

/// <summary>
/// 直线查找组合算法：逐个子项排布直线卡尺 → HALCON 卡尺求边 → 合并全部边缘点 →
/// 组级鲁棒直线拟合（剔除点数/剔除距离/初始拟合/权重函数/最大迭代）→ 组级判据。
///
/// 定性（只读调研已证实）：原厂 <c>IMVSLineFindGroupModuTool : VmModule</c>（反编译 Cs:348）不是
/// <c>VmModuleSet</c>，ToolItemInfo.xml 也没有 displayType；名字里的“组合”指多把直线卡尺的点集
/// 合并后整体拟合，不是嵌套子模块实例。
///
/// 原厂执行体在原生 <c>IMVSLineFindGroupModu.dll</c>（自研库，不可反编译），本实现按声明包的
/// 参数语义等价重建；算法细节（亚像素插值、边缘挑选顺序、输出端点的取段口径）属未确认项，
/// 见 <see cref="LineFindGroupAlgorithm.Run"/> 注释与交付报告。
/// </summary>
public static class LineFindGroupAlgorithm
{
	/// <summary>原厂 MONO8 协议值（与其他工具同一口径）。</summary>
	public const uint Mono8DetailedPixelFormat = 17301505u;

	/// <summary>单个子项最多 3 个（AddList_EdgeInspGroup.cs:120-127 对 IMVSLineFindGroupModu 硬限）。</summary>
	public const int MaxSubItemCount = 3;

	/// <summary>整体鲁棒拟合的最小点数。</summary>
	public const int MinimumPointCount = 2;

	public static LineFindGroupOutcome Run(ImageData image, IReadOnlyList<LineFindGroupItem> items,
		LineFindGroupOptions options)
	{
		if (image == null)
		{
			throw new InvalidOperationException("直线查找组合未取到输入图像。");
		}
		if (items == null || items.Count == 0)
		{
			throw new InvalidOperationException(
				"直线查找组合没有直线查找子项：参数页 LineFindGroupList 为空时没有可执行的卡尺。");
		}
		if (items.Count > MaxSubItemCount)
		{
			throw new InvalidOperationException(
				$"直线查找组合最多 {MaxSubItemCount} 个直线查找子项（当前 {items.Count} 个）：" +
				"原厂 AddList_EdgeInspGroup.DoAdd 在 IMVSLineFindGroupModu 下硬限 3 个。");
		}
		options ??= new LineFindGroupOptions();
		EnsureMono8(image);
		ValidateOptions(options);

		using HObject himage = ToHImage(image);
		List<LineFindGroupEdge> edges = new List<LineFindGroupEdge>();
		List<List<LineFindGroupBox>> caliperBoxesByItem = new List<List<LineFindGroupBox>>();
		for (int itemIndex = 0; itemIndex < items.Count; itemIndex++)
		{
			LineFindGroupItem item = items[itemIndex]
				?? throw new InvalidOperationException($"直线查找组合第 {itemIndex + 1} 个子项为空。");
			List<LineFindGroupBox> boxes = BuildCaliperBoxes(item, image.Width, image.Height);
			caliperBoxesByItem.Add(boxes);
			MeasureEdges(himage, item, boxes, image.Width, image.Height, itemIndex, edges);
		}

		if (edges.Count < MinimumPointCount)
		{
			throw new InvalidOperationException(
				$"直线查找组合只找到 {edges.Count} 个边缘点，无法拟合直线：" +
				"请检查子项 ROI、边缘阈值/极性/卡尺数量。");
		}

		FitResult fit = FitWithRejection(edges, options, out List<int> kept);
		fit = ExtendToRoiExtent(fit, items, image.Width, image.Height);

		double[] residuals = new double[edges.Count];
		for (int i = 0; i < edges.Count; i++)
		{
			residuals[i] = Math.Abs((edges[i].X - fit.BaseX) * fit.NormalX + (edges[i].Y - fit.BaseY) * fit.NormalY - fit.Offset);
		}
		var keptSet = new HashSet<int>(kept);
		for (int i = 0; i < edges.Count; i++)
		{
			edges[i].Distance = residuals[i];
			edges[i].Used = keptSet.Contains(i);
		}

		var outcome = new LineFindGroupOutcome
		{
			StartX = fit.StartX,
			StartY = fit.StartY,
			EndX = fit.EndX,
			EndY = fit.EndY,
			AngleDegrees = Math.Atan2(fit.EndY - fit.StartY, fit.EndX - fit.StartX) * 180d / Math.PI,
			FitError = fit.Error,
			// 1 = 拟合成功（原厂 LineFitStatus / MVD 结果状态口径：0 失败、1 成功）。
			FitStatus = 1
		};
		outcome.Edges.AddRange(edges);

		BuildMinBoundingRects(outcome, items, edges);
		BuildDetectCaliperBoxes(outcome, caliperBoxesByItem, edges);
		outcome.Passed = Judge(options, outcome.AngleDegrees, outcome.FitError, outcome.UsedPointCount);
		return outcome;
	}

	/// <summary>非 8 位输入显式拒绝（同批口径：16bit/彩色不静默降级）。</summary>
	private static void EnsureMono8(ImageData image)
	{
		if (image.PixelFormat.BitsPerPixel != 8 || image.ImageBuffer == null
			|| image.ImageBuffer.Length != image.Width * image.Height)
		{
			throw new NotSupportedException(
				$"直线查找组合当前仅支持 MONO8 图像，输入像素格式={image.PixelFormat}（协议值 {image.DetailedPixelFormat}）。");
		}
	}

	private static void ValidateOptions(LineFindGroupOptions options)
	{
		if (options.RejectNum < 0)
		{
			throw new InvalidOperationException($"直线查找组合参数 RejectNum={options.RejectNum} 越界（原厂范围 0..100）。");
		}
		if (options.RejectDist < 1)
		{
			throw new InvalidOperationException($"直线查找组合参数 RejectDist={options.RejectDist} 越界（原厂范围 1..1000）。");
		}
		if (options.InitType != 1 && options.InitType != 2)
		{
			throw new InvalidOperationException($"直线查找组合参数 InitType={options.InitType} 越界（1=全局最优、2=局部最优）。");
		}
		if (options.WeightFunc < 1 || options.WeightFunc > 3)
		{
			throw new InvalidOperationException($"直线查找组合参数 WeightFunc={options.WeightFunc} 越界（1=最小二乘、2=Huber、3=Tukey）。");
		}
		if (options.MaxIters < 1)
		{
			throw new InvalidOperationException($"直线查找组合参数 MaxIters={options.MaxIters} 越界（原厂范围 1..100）。");
		}
	}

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
	/// 子项线卡尺排布：卡尺中心 = 起点 + 全长 × (i+1)/(N+1)（与 LineFind 同一口径：
	/// 交互层 LineCaliperROI.DrawCaliper 的步长 = (End−Start)/(CaliperNum+1)）。
	/// 卡尺宽度取子项参数 RegionWidth（Projection Width），搜索长度取 ROI 的 fHeight。
	/// </summary>
	public static List<LineFindGroupBox> BuildCaliperBoxes(LineFindGroupItem item, int imageWidth, int imageHeight)
	{
		LineFindGroupSubOptions options = item.Options;
		RoiLineCaliper roi = item.Roi;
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
			throw new InvalidOperationException($"直线查找组合子项 {item.Name} 的 ROI 起点与终点重合，无法排布卡尺。");
		}
		if (!(boxHeight > 0))
		{
			throw new InvalidOperationException($"直线查找组合子项 {item.Name} 的卡尺高无效，无法排布卡尺。");
		}
		// 原厂 ProcessAlg 在 LineCaliper 分支用 ROI 自带卡尺数覆盖参数 RayNum（IMVSLineFindModu.dll:0x18001ebe0）；
		// 单 ROI 时 ROI 卡尺数 nNum 即卡尺数量，全屏 ROI 的 nNum=0 时保留参数默认值。
		int rayNum = roi.nNum >= 2 ? roi.nNum : options.RayNum;
		if (rayNum < 2)
		{
			throw new InvalidOperationException($"直线查找组合子项 {item.Name} 的卡尺数量必须大于等于 2，当前 {rayNum}。");
		}

		double angleDegrees = Math.Atan2(dy, dx) * 180d / Math.PI;
		var boxes = new List<LineFindGroupBox>(rayNum);
		for (int index = 0; index < rayNum; index++)
		{
			double ratio = (index + 1) / (rayNum + 1.0);
			boxes.Add(new LineFindGroupBox(startX + dx * ratio, startY + dy * ratio,
				Math.Max(1, options.RegionWidth), boxHeight, angleDegrees));
		}
		return boxes;
	}

	private static void MeasureEdges(HObject image, LineFindGroupItem item, List<LineFindGroupBox> boxes,
		int imageWidth, int imageHeight, int subItemIndex, List<LineFindGroupEdge> edges)
	{
		LineFindGroupSubOptions options = item.Options;
		string transition = options.EdgePolarity switch
		{
			1 => "positive",
			2 => "negative",
			3 => "all",
			_ => throw new InvalidOperationException(
				$"直线查找组合子项 {item.Name} 的边缘极性取值无效：{options.EdgePolarity}（原厂 1/2/3）。")
		};
		double threshold = Math.Max(1, options.EdgeStrength);
		double sigma = Math.Max(0.4, options.KernelSize / 2d);
		double projectionHalfWidth = Math.Max(0.5, options.RegionWidth / 2d);

		for (int caliperIndex = 0; caliperIndex < boxes.Count; caliperIndex++)
		{
			LineFindGroupBox box = boxes[caliperIndex];
			double radians = box.AngleDegrees * Math.PI / 180d;
			double normalX = -Math.Sin(radians);
			double normalY = Math.Cos(radians);
			double searchHalfLength = Math.Max(0.5, box.Height / 2d);
			double clampedSigma = Math.Clamp(sigma, 0.4, Math.Max(0.4, (box.Height - 1) / 6d));
			// 搜索方向＝宽轴 +90°；HALCON measure 的剖面沿 phi 方向，故 phi = -(angle + 90°)
			// （与 LineFindAlgorithm.MeasureEdges 实测口径一致）。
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
					int pick = Pick(options.FindMode, amplitudeArray, offsetArray, count);
					if (pick < 0)
					{
						continue;
					}
					edges.Add(new LineFindGroupEdge(columnArray[pick], rowArray[pick], subItemIndex, caliperIndex));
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

	private static int Pick(int findMode, double[] amplitudes, double[] offsets, int count)
	{
		switch (findMode)
		{
			case 1:
				return IndexOfMax(amplitudes, count);
			case 2:
				return 0;
			case 3:
				return count - 1;
			case 4:
				return IndexOfNearest(offsets, count);
			default:
				throw new InvalidOperationException($"直线查找组合子项边缘类型取值无效：{findMode}（原厂 1/2/3/4）。");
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

	/// <summary>
	/// 组级鲁棒拟合：每轮按 RejectDist 找超差点，按 RejectNum 限制单轮剔除数（0=全部），
	/// 最多迭代 MaxIters 次。权重函数映射 HALCON <c>fit_line_contour_xld</c> 的算法名：
	/// 1 最小二乘 → gauss，2 Huber，3 Tukey。
	///
	/// InitType（1 全局最优/ALS、2 局部最优/LLS）在本机 HALCON 运行时没有对应的算法名：
	/// 实测该运行时只接受 <c>gauss</c>/<c>huber</c>/<c>tukey</c>，<c>algebraic</c>/<c>geometric</c>
	/// 均返回 HALCON error #1301（Wrong value of control parameter 1）。
	/// 因此两种 InitType 都走 <c>gauss</c> 最小二乘，ALS/LLS 的差异属原厂自研实现内部细节，
	/// 不在本实现中伪造（交付报告登记为未验证项）。
	/// </summary>
	private static FitResult FitWithRejection(List<LineFindGroupEdge> edges, LineFindGroupOptions options,
		out List<int> kept)
	{
		kept = Enumerable.Range(0, edges.Count).ToList();
		if (kept.Count < MinimumPointCount)
		{
			throw new InvalidOperationException("直线查找组合剔除后剩余边缘点不足，无法拟合直线。");
		}
		FitResult fit = FitLine(kept.Select(index => edges[index]).ToArray(), options);
		for (int iteration = 0; iteration < options.MaxIters; iteration++)
		{
			LineFindGroupEdge[] points = kept.Select(index => edges[index]).ToArray();
			var over = new List<(int Index, double Residual)>();
			for (int at = 0; at < points.Length; at++)
			{
				double residual = Math.Abs((points[at].X - fit.BaseX) * fit.NormalX
					+ (points[at].Y - fit.BaseY) * fit.NormalY - fit.Offset);
				if (residual > options.RejectDist)
				{
					over.Add((kept[at], residual));
				}
			}
			int take = options.RejectNum == 0 ? over.Count : Math.Min(options.RejectNum, over.Count);
			take = Math.Min(take, kept.Count - MinimumPointCount);
			if (take <= 0)
			{
				break;
			}
			foreach ((int Index, double _) in over.OrderByDescending(item => item.Residual).Take(take))
			{
				kept.Remove(Index);
			}
			fit = FitLine(kept.Select(index => edges[index]).ToArray(), options);
		}
		return fit;
	}

	private static FitResult FitLine(IReadOnlyList<LineFindGroupEdge> points, LineFindGroupOptions options)
	{
		double cx = points.Average(point => point.X);
		double cy = points.Average(point => point.Y);
		string algorithm = LineAlgorithm(options.InitType, options.WeightFunc);
		// 参数位：max_num_points=-1（全部点）、clipping_end_points=0、iterations=MaxIters、clipping_factor=2.0。
		int iterations = Math.Max(1, options.MaxIters);
		using var rows = new HTuple(points.Select(point => point.Y - cy).ToArray());
		using var columns = new HTuple(points.Select(point => point.X - cx).ToArray());
		HOperatorSet.GenContourPolygonXld(out HObject contour, rows, columns);
		using (contour)
		{
			HOperatorSet.FitLineContourXld(contour, algorithm, -1, 0, iterations, 2.0,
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
				double error = Math.Sqrt(points.Average(point =>
				{
					double residual = (point.X - cx) * nx + (point.Y - cy) * ny - offset;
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
				return new FitResult(startX, startY, endX, endY, error, cx, cy, nx, ny, offset);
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

	private static string LineAlgorithm(int initType, int weightFunc)
	{
		// 两种 InitType（ALS/LLS）都只能落到 HALCON 的 gauss 最小二乘；见 FitWithRejection 注释。
		_ = initType;
		switch (weightFunc)
		{
			case 1:
				return "gauss";
			case 2:
				return "huber";
			case 3:
				return "tukey";
			default:
				throw new InvalidOperationException($"直线查找组合权重函数取值无效：{weightFunc}（原厂 1/2/3）。");
		}
	}

	/// <summary>
	/// 输出直线取段：把直线延伸到“全部子项 ROI 端点”的投影范围，再裁剪到图像像素范围。
	/// 这是 LineFind 单 ROI「延伸到 ROI 全长」口径的多子项推广；原厂组合模块的取段口径未取证，
	/// 属未确认项（交付报告已登记）。
	/// </summary>
	private static FitResult ExtendToRoiExtent(FitResult fit, IReadOnlyList<LineFindGroupItem> items,
		int imageWidth, int imageHeight)
	{
		double dx = fit.EndX - fit.StartX;
		double dy = fit.EndY - fit.StartY;
		double length = Math.Sqrt(dx * dx + dy * dy);
		if (!(length > 0))
		{
			return fit;
		}
		double dirX = dx / length;
		double dirY = dy / length;
		double baseX = fit.StartX;
		double baseY = fit.StartY;
		double tMin = double.PositiveInfinity;
		double tMax = double.NegativeInfinity;
		foreach (LineFindGroupItem item in items)
		{
			RoiLineCaliper roi = item.Roi;
			double[] xs = { roi.fStartX * imageWidth, roi.fEndX * imageWidth };
			double[] ys = { roi.fStartY * imageHeight, roi.fEndY * imageHeight };
			for (int i = 0; i < 2; i++)
			{
				double t = (xs[i] - baseX) * dirX + (ys[i] - baseY) * dirY;
				tMin = Math.Min(tMin, t);
				tMax = Math.Max(tMax, t);
			}
		}
		if (!double.IsFinite(tMin) || !double.IsFinite(tMax))
		{
			return fit;
		}
		double low = double.NegativeInfinity;
		double high = double.PositiveInfinity;
		if (!ClipToPixelRange(baseX, dirX, imageWidth - 1, ref low, ref high)
			|| !ClipToPixelRange(baseY, dirY, imageHeight - 1, ref low, ref high))
		{
			throw new InvalidOperationException("直线查找组合的拟合直线不在图像像素范围内，无法给出端点。");
		}
		double startT = Math.Max(tMin, low);
		double endT = Math.Min(tMax, high);
		if (endT - startT < 1e-6)
		{
			return fit;
		}
		double startX = baseX + dirX * startT;
		double startY = baseY + dirY * startT;
		double endX = baseX + dirX * endT;
		double endY = baseY + dirY * endT;
		// 输出方向固定为图像坐标的“从左到右 / 从上到下”，避免同一输入因点序不同输出反向。
		if (endX < startX || (Math.Abs(endX - startX) < 1e-9 && endY < startY))
		{
			(startX, endX) = (endX, startX);
			(startY, endY) = (endY, startY);
		}
		return fit.WithEndpoints(startX, startY, endX, endY);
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

	/// <summary>
	/// MinBoudingRect：每个子项“参与最终拟合”的点的最小外接矩形（HALCON smallest_rectangle2）。
	/// 结果类注释为“最小外接矩形”（Cs:600-602），Display 以 DetectROI 逐项显示（ArrayMatch），
	/// 因此按子项各给一项；原厂数组的逐项归属未取证，属未确认项。
	/// </summary>
	private static void BuildMinBoundingRects(LineFindGroupOutcome outcome, IReadOnlyList<LineFindGroupItem> items,
		IReadOnlyList<LineFindGroupEdge> edges)
	{
		for (int itemIndex = 0; itemIndex < items.Count; itemIndex++)
		{
			List<LineFindGroupEdge> used = edges.Where(edge => edge.SubItemIndex == itemIndex && edge.Used).ToList();
			if (used.Count == 0)
			{
				continue;
			}
			using var rows = new HTuple(used.Select(edge => edge.Y).ToArray());
			using var columns = new HTuple(used.Select(edge => edge.X).ToArray());
			try
			{
				HOperatorSet.GenRegionPoints(out HObject region, rows, columns);
				using (region)
				{
					HOperatorSet.SmallestRectangle2(region, out HTuple row, out HTuple column, out HTuple phi,
						out HTuple length1, out HTuple length2);
					try
					{
						outcome.MinBoundingRects.Add(new LineFindGroupBox(
							column.D,
							row.D,
							length1.D * 2d,
							length2.D * 2d,
							phi.D * 180d / Math.PI));
					}
					finally
					{
						row.Dispose();
						column.Dispose();
						phi.Dispose();
						length1.Dispose();
						length2.Dispose();
					}
				}
			}
			catch (HalconException)
			{
				// 单点/重合点无法求最小外接矩形：跳过该子项，不伪造矩形。
			}
		}
	}

	/// <summary>DetectCaliperBox：有边缘点进入最终内群的卡尺框（与 LineFind 的 DetectCaliperBox 口径一致）。</summary>
	private static void BuildDetectCaliperBoxes(LineFindGroupOutcome outcome,
		IReadOnlyList<List<LineFindGroupBox>> caliperBoxesByItem, IReadOnlyList<LineFindGroupEdge> edges)
	{
		var usedCaliperKeys = new HashSet<(int Item, int Caliper)>();
		foreach (LineFindGroupEdge edge in edges)
		{
			if (edge.Used)
			{
				usedCaliperKeys.Add((edge.SubItemIndex, edge.CaliperIndex));
			}
		}
		foreach ((int itemIndex, int caliperIndex) in usedCaliperKeys.OrderBy(key => key.Item).ThenBy(key => key.Caliper))
		{
			if (itemIndex >= 0 && itemIndex < caliperBoxesByItem.Count
				&& caliperIndex >= 0 && caliperIndex < caliperBoxesByItem[itemIndex].Count)
			{
				outcome.DetectCaliperBoxes.Add(caliperBoxesByItem[itemIndex][caliperIndex]);
			}
		}
	}

	private static bool Judge(LineFindGroupOptions options, double angle, double fitError, int usedCount)
	{
		if (options.NumLimitEnable && (usedCount < options.NumLimitLow || usedCount > options.NumLimitHigh))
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
		return true;
	}

	private readonly struct FitResult
	{
		public FitResult(double startX, double startY, double endX, double endY, double error,
			double baseX, double baseY, double normalX, double normalY, double offset)
		{
			StartX = startX;
			StartY = startY;
			EndX = endX;
			EndY = endY;
			Error = error;
			BaseX = baseX;
			BaseY = baseY;
			NormalX = normalX;
			NormalY = normalY;
			Offset = offset;
		}

		public double StartX { get; }

		public double StartY { get; }

		public double EndX { get; }

		public double EndY { get; }

		public double Error { get; }

		/// <summary>拟合时的坐标原点（点集质心），残差按 (P-Base)·N-Offset 计算。</summary>
		public double BaseX { get; }

		public double BaseY { get; }

		public double NormalX { get; }

		public double NormalY { get; }

		public double Offset { get; }

		public FitResult WithEndpoints(double startX, double startY, double endX, double endY)
		{
			return new FitResult(startX, startY, endX, endY, Error, BaseX, BaseY, NormalX, NormalY, Offset);
		}
	}
}
