using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.QuadrangleFind;

/// <summary>像素坐标点（X=列、Y=行）。</summary>
public sealed class QuadrangleFindPoint
{
	public QuadrangleFindPoint(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }

	public double Y { get; }
}

/// <summary>一条直线（起点 + 终点，图像坐标；角度按起点→终点方向，单位度）。</summary>
public sealed class QuadrangleFindLine
{
	public QuadrangleFindLine(double startX, double startY, double endX, double endY)
	{
		StartX = startX;
		StartY = startY;
		EndX = endX;
		EndY = endY;
		AngleDegrees = QuadrangleFindAlgorithm.NormalizeAngle(
			Math.Atan2(endY - startY, endX - startX) * 180d / Math.PI);
	}

	public double StartX { get; }

	public double StartY { get; }

	public double EndX { get; }

	public double EndY { get; }

	public double AngleDegrees { get; }
}

/// <summary>
/// 矩形检测区（像素坐标）：中心、宽、高、角度（宽轴，图像坐标顺时针为正）。
/// 原厂 RoiBox 口径：二进制里存归一化值、角度为度（framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/RoiBox.cs:9-24）。
/// </summary>
public sealed class QuadrangleFindBox
{
	public QuadrangleFindBox(double centerX, double centerY, double width, double height, double angleDegrees)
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

/// <summary>
/// 单条边的卡尺参数（键名与 IMVSQuadrangleFindModuAlgorithm.xml 逐项一致）。
/// 枚举值证据：QuadrangleFindParam.cs:13-296（FindMode 1=最强/2=第一条/3=最后一条、
/// EdgePolarity 1=黑到白/2=白到黑/3=任意、InitType 1=全局 ALS/2=局部 LLS、FitFun 1=最小二乘/2=huber/3=tukey），
/// 默认值证据见 QuadrangleFindParam.cs 的类注释。
/// </summary>
public sealed class QuadrangleFindLineOptions
{
	/// <summary>边缘类型：1=最强、2=第一条、3=最后一条（QuadrangleFindParam.cs:13-27）。</summary>
	public int FindMode { get; set; }

	/// <summary>边缘极性：1=黑到白、2=白到黑、3=任意（QuadrangleFindParam.cs:32-46）。</summary>
	public int EdgePolarity { get; set; }

	/// <summary>边缘阈值（对比度），范围 [1,255]，默认 15（QuadrangleFindParam.cs:459-472）。</summary>
	public int EdgeThreshold { get; set; }

	/// <summary>滤波尺寸（半宽），范围 [1,50]，默认 2（QuadrangleFindParam.cs:474-487）。</summary>
	public int KernelSize { get; set; }

	/// <summary>卡尺数量，范围 [2,1000]，默认 20（QuadrangleFindParam.cs:489-502）。</summary>
	public int CaliperNum { get; set; }

	/// <summary>剔除点数，范围 [0,998]，默认 0（QuadrangleFindParam.cs:504-517）。</summary>
	public int RejectNum { get; set; }

	/// <summary>剔除距离，范围 [1,1000]，默认 5（QuadrangleFindParam.cs:519-532）。</summary>
	public int RejectDist { get; set; }

	/// <summary>投影宽度（卡尺沿边方向的平均宽度），范围 [1,100]，默认 5（QuadrangleFindParam.cs:534-547）。</summary>
	public int RegionWidth { get; set; }

	/// <summary>初始拟合：1=全局 ALS、2=局部 LLS，默认 2（QuadrangleFindParam.cs:549-562）。</summary>
	public int InitType { get; set; }

	/// <summary>拟合方式：1=最小二乘、2=huber、3=tukey，默认 2（QuadrangleFindParam.cs:564-577）。</summary>
	public int FitFun { get; set; }
}

/// <summary>模块参数（4 组线参数 + 判据）。</summary>
public sealed class QuadrangleFindOptions
{
	/// <summary>4 条边的卡尺参数（ROI1..ROI4 ↔ 直线1..直线4）。</summary>
	public QuadrangleFindLineOptions[] Lines { get; set; } = new QuadrangleFindLineOptions[4];

	/// <summary>中心点 X 判断开关，默认 False（Algorithm.xml:183-186）。</summary>
	public bool CentralPointXLimitEnable { get; set; }

	public double CentralPointXLimitLow { get; set; } = -99999d;

	public double CentralPointXLimitHigh { get; set; } = 99999d;

	/// <summary>中心点 Y 判断开关，默认 False（Algorithm.xml:195-198）。</summary>
	public bool CentralPointYLimitEnable { get; set; }

	public double CentralPointYLimitLow { get; set; } = -99999d;

	public double CentralPointYLimitHigh { get; set; } = 99999d;

	/// <summary>直线1..4角度判断开关与范围（默认 0 关闭、-180..180；Algorithm.xml:207-254）。</summary>
	public bool[] AngleLimitEnable { get; set; } = new bool[4];

	public double[] AngleLimitLow { get; set; } = { -180d, -180d, -180d, -180d };

	public double[] AngleLimitHigh { get; set; } = { 180d, 180d, 180d, 180d };
}

/// <summary>单条边的检测与拟合结果。</summary>
public sealed class QuadrangleFindLineResult
{
	/// <summary>直线状态：1=拟合成功且（如启用）角度判据通过，0=失败/不通过。</summary>
	public int Status { get; set; }

	/// <summary>拟合直线（Status=0 时为 null）。</summary>
	public QuadrangleFindLine Line { get; set; }

	/// <summary>直线角度（度；Status=0 时为 0，同原厂结果对象零初始化口径）。</summary>
	public double Angle { get; set; }

	/// <summary>拟合误差（保留点残差均方根，像素）。</summary>
	public double FitError { get; set; }

	/// <summary>轮廓点（每个卡尺最多一个：找到边缘的点）。</summary>
	public List<QuadrangleFindPoint> Points { get; } = new List<QuadrangleFindPoint>();

	/// <summary>每个卡尺的状态：1=点保留、0=未找到边缘或被剔除（长度=卡尺数量）。</summary>
	public int[] PointStatus { get; set; } = Array.Empty<int>();
}

/// <summary>模块输出。</summary>
public sealed class QuadrangleFindOutcome
{
	/// <summary>模块状态：1=四边形成立且判据全通过，0=否则（原厂 ModuStatus 端口）。</summary>
	public int Status { get; set; }

	/// <summary>4 条边的结果（顺序同 ROI1..ROI4）。</summary>
	public QuadrangleFindLineResult[] Lines { get; } = new QuadrangleFindLineResult[4];

	/// <summary>4 个顶点：顶点i = 直线i 与直线(i+1) 的交点（i=1..4，4 的下一条为 1）。</summary>
	public QuadrangleFindPoint[] Vertices { get; set; }

	/// <summary>临边夹角 1..4（度，顶点处内角，0..180）。</summary>
	public double[] LineIntersectionAngles { get; set; } = new double[4];

	/// <summary>对角线 1（顶点1→顶点3）、对角线 2（顶点2→顶点4）。</summary>
	public QuadrangleFindLine DiagonalLine1 { get; set; }

	public QuadrangleFindLine DiagonalLine2 { get; set; }

	/// <summary>中点线 1（边1中点→边3中点）、中点线 2（边2中点→边4中点）。</summary>
	public QuadrangleFindLine MedianLine1 { get; set; }

	public QuadrangleFindLine MedianLine2 { get; set; }

	/// <summary>对角线交点。</summary>
	public QuadrangleFindPoint DiagonalLineIntersection { get; set; }

	/// <summary>中点线交点（恒等于 4 顶点质心）。</summary>
	public QuadrangleFindPoint MedianLineIntersection { get; set; }

	/// <summary>中心点（4 顶点质心，与中点线交点重合）。</summary>
	public QuadrangleFindPoint CentralPoint { get; set; }

	/// <summary>检测区域（顺序同 ROI1..ROI4）。</summary>
	public QuadrangleFindBox[] Boxes { get; set; }
}

/// <summary>
/// 四边形查找（原厂 Location/IMVSQuadrangleFindModu，4 个矩形检测区 → 4 条边 → 四边形）。
///
/// 托管反编译证据根：artifacts/decompile/Location-QuadrangleFind/IMVSQuadrangleFindModuCs/（ilspycmd 生成）。
///   · 参数类与枚举：QuadrangleFindParam.cs:13-1366（4 组 10 项链参数、18 项判据、roiName=RoiType）。
///   · 结果字段：QuadrangleFindResult.cs:17-386（62 个顶层输出对应的 56 个字段 + 零初始化口径）。
///   · 默认值 / 枚举 / 显隐：IMVSQuadrangleFindModuAlgorithm.xml 逐项、IMVSQuadrangleFindModuAlgorithmTab.xml:1006-1248（LineChoose 页签切换）。
///   · ROI：QuadrangleFindRoiManager.cs:50-69（4 个矩形，Roi{i}CenterX/Y/Width/Height/Angle）、
///     AlgorithmTab.xml:25-34（ROISelection=QuadraBox）。
///
/// 实现口径（HALCON 适配，非原厂算子移植）：
///   · 每条边一个检测矩形：卡尺沿检测区长轴均布 CaliperNum 个，剖面沿短轴（搜索方向），
///     剖面半长 = 短边/2、投影半宽 = RegionWidth/2，`gen_measure_rectangle2` + `measure_pos` 取全部边缘。
///   · 每个卡尺按「边缘类型」挑一条：1=最强（|幅值|最大）、2=第一条（Distance 最小）、3=最后一条（Distance 最大）。
///   · 剔除：按「剔除距离」找超差点、按「剔除点数」（0=不限）限制每轮剔除条数，最多三轮；被剔除点状态置 0。
///   · 拟合：`fit_line_contour_xld`（FitFun 1=最小二乘按 InitType 取 algebraic/geometric、2=huber、3=tukey），
///     误差 = 保留点残差均方根。
///   · 几何：顶点i=直线i∩直线(i+1)（相邻序号，见 QuadrangleFindModule 的缺口登记）；
///     对角线=对顶点连线；中点线=对边中点连线；两中点线的交点恒等于 4 顶点质心。
/// </summary>
public static class QuadrangleFindAlgorithm
{
	/// <summary>Mono8 协议码（ImageData.IMVS_PIX_MONO8）。</summary>
	internal const uint Mono8PixelFormat = 17301505u;

	/// <summary>剔除重拟合轮数上限（同 CaliperCorner 的剔除闭环）。</summary>
	private const int MaxRejectRounds = 3;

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
				$"四边形查找工具只支持黑白 8 位（Mono8）输入，当前像素格式 {image.DetailedPixelFormat}；请先转换为 Mono8。");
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

	/// <summary>
	/// 执行四边形查找：4 个检测区各自测边拟合 → 4 顶点 → 对角线/中点线/中心 → 判据。
	/// 输入缺失或参数越界直接报错，不静默返回空结果冒充成功。
	/// </summary>
	public static QuadrangleFindOutcome Run(ImageData image, IReadOnlyList<QuadrangleFindBox> boxes, QuadrangleFindOptions options)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (boxes == null || boxes.Count != 4)
		{
			throw new InvalidOperationException(
				$"四边形查找需要 4 个矩形检测区（原厂 ROISelection=QuadraBox），当前 {(boxes == null ? 0 : boxes.Count)} 个");
		}
		if (options.Lines == null || options.Lines.Length != 4)
		{
			throw new InvalidOperationException("四边形查找需要 4 组线参数（FindMode/EdgePolarity/... 各 4 组）");
		}
		QuadrangleFindOutcome outcome = new QuadrangleFindOutcome { Boxes = boxes.ToArray() };
		for (int index = 0; index < 4; index++)
		{
			ValidateLineOptions(options.Lines[index], index);
			if (!(boxes[index].Width > 0) || !(boxes[index].Height > 0))
			{
				throw new InvalidOperationException(
					$"四边形查找检测区 {index + 1} 无效：宽 {boxes[index].Width}、高 {boxes[index].Height}（必须为正）");
			}
			outcome.Lines[index] = new QuadrangleFindLineResult();
		}

		HObject himage = ToHImage(image);
		try
		{
			for (int index = 0; index < 4; index++)
			{
				outcome.Lines[index] = MeasureAndFit(himage, image.Width, image.Height, boxes[index], options.Lines[index]);
			}
		}
		finally
		{
			himage.Dispose();
		}

		BuildQuadrangle(outcome);
		Judge(outcome, options);
		return outcome;
	}

	private static void ValidateLineOptions(QuadrangleFindLineOptions options, int index)
	{
		if (options == null)
		{
			throw new InvalidOperationException($"四边形查找缺少第 {index + 1} 组线参数");
		}
		if (options.FindMode < 1 || options.FindMode > 3)
		{
			throw new NotSupportedException(
				$"四边形查找第 {index + 1} 条边边缘类型 {options.FindMode} 不受支持（原厂 1=最强、2=第一条、3=最后一条）");
		}
		if (options.EdgePolarity < 1 || options.EdgePolarity > 3)
		{
			throw new NotSupportedException(
				$"四边形查找第 {index + 1} 条边边缘极性 {options.EdgePolarity} 不受支持（原厂 1=黑到白、2=白到黑、3=任意）");
		}
		if (options.InitType < 1 || options.InitType > 2)
		{
			throw new NotSupportedException(
				$"四边形查找第 {index + 1} 条边初始拟合 {options.InitType} 不受支持（原厂 1=全局、2=局部）");
		}
		if (options.FitFun < 1 || options.FitFun > 3)
		{
			throw new NotSupportedException(
				$"四边形查找第 {index + 1} 条边拟合方式 {options.FitFun} 不受支持（原厂 1=最小二乘、2=huber、3=tukey）");
		}
		if (options.CaliperNum < 2)
		{
			throw new InvalidOperationException($"四边形查找第 {index + 1} 条边卡尺数量 {options.CaliperNum} 小于 2（原厂范围 [2,1000]）");
		}
		if (options.RegionWidth < 1)
		{
			throw new InvalidOperationException($"四边形查找第 {index + 1} 条边投影宽度 {options.RegionWidth} 小于 1（原厂范围 [1,100]）");
		}
		if (options.RejectDist < 1)
		{
			throw new InvalidOperationException($"四边形查找第 {index + 1} 条边剔除距离 {options.RejectDist} 小于 1（原厂范围 [1,1000]）");
		}
		if (options.RejectNum < 0)
		{
			throw new InvalidOperationException($"四边形查找第 {index + 1} 条边剔除点数 {options.RejectNum} 小于 0（原厂范围 [0,998]）");
		}
	}

	/// <summary>一条边：均布卡尺测边 → 剔除 → 拟合。</summary>
	private static QuadrangleFindLineResult MeasureAndFit(HObject himage, int imageWidth, int imageHeight,
		QuadrangleFindBox box, QuadrangleFindLineOptions options)
	{
		QuadrangleFindLineResult result = new QuadrangleFindLineResult();
		bool longIsWidth = box.Width >= box.Height;
		double longAngle = box.AngleDegrees + (longIsWidth ? 0d : 90d);
		double longLength = longIsWidth ? box.Width : box.Height;
		double shortLength = longIsWidth ? box.Height : box.Width;
		// 剖面（搜索）方向垂直于长轴；image 坐标下 gen_measure_rectangle2 的 Phi 取反（同 Caliper/LineFind 口径）。
		double profileAngle = NormalizeAngle(longAngle + 90d);
		double phi = -profileAngle * Math.PI / 180d;
		double profileRadians = profileAngle * Math.PI / 180d;
		double profileDirX = Math.Cos(profileRadians);
		double profileDirY = Math.Sin(profileRadians);
		double longRadians = longAngle * Math.PI / 180d;
		double dirX = Math.Cos(longRadians);
		double dirY = Math.Sin(longRadians);

		int caliperNum = options.CaliperNum;
		double halfProbe = Math.Max(0.5, shortLength / 2d);
		double projectionHalf = Math.Max(0.5, options.RegionWidth / 2d);
		double threshold = Math.Clamp(options.EdgeThreshold, 1, 255);
		double sigma = Math.Clamp(Math.Max(0.4, options.KernelSize), 0.4, Math.Max(0.4, (2d * halfProbe - 1) / 6d));
		string transition = options.EdgePolarity switch
		{
			1 => "positive",
			2 => "negative",
			_ => "all"
		};

		int[] status = new int[caliperNum];
		QuadrangleFindPoint[] detected = new QuadrangleFindPoint[caliperNum];
		for (int caliper = 0; caliper < caliperNum; caliper++)
		{
			double offset = ((caliper + 0.5) / caliperNum - 0.5) * longLength;
			double centerX = box.CenterX + dirX * offset;
			double centerY = box.CenterY + dirY * offset;
			HOperatorSet.GenMeasureRectangle2(centerY, centerX, phi, halfProbe, projectionHalf,
				imageWidth, imageHeight, "bilinear", out HTuple measure);
			try
			{
				HOperatorSet.MeasurePos(himage, measure, sigma, threshold, transition, "all",
					out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple distances);
				try
				{
					int count = rows.Length;
					if (count > 0)
					{
						double[] rowArray = rows.DArr;
						double[] columnArray = columns.DArr;
						double[] amplitudeArray = amplitudes.DArr;
						// 本机 HALCON 的 measure_pos 第 4 个输出（Distance）可能返回空元组，不依赖它：
						// 按边缘点相对卡尺中心在剖面方向上的投影自行计算带符号距离（同 Caliper 的 Bias 口径）。
						double[] distanceArray = new double[count];
						for (int at = 0; at < count; at++)
						{
							distanceArray[at] = (columnArray[at] - centerX) * profileDirX + (rowArray[at] - centerY) * profileDirY;
						}
						int picked = PickEdge(options.FindMode, amplitudeArray, distanceArray, count);
						detected[caliper] = new QuadrangleFindPoint(columnArray[picked], rowArray[picked]);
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
		}

		int found = detected.Count(point => point != null);
		result.PointStatus = new int[caliperNum];
		if (found < 2)
		{
			// 点数不足：直线状态 0，轮廓点为空（原厂结果对象零初始化口径，QuadrangleFindResult.cs:323-386）。
			return result;
		}

		List<int> kept = Enumerable.Range(0, caliperNum).Where(at => detected[at] != null).ToList();
		List<int> rejected = new List<int>();
		QuadrangleFitLine fit = default;
		for (int round = 0; ; round++)
		{
			if (kept.Count < 2)
			{
				break;
			}
			fit = FitLine(kept.Select(at => detected[at]).ToList(), options);
			if (round >= MaxRejectRounds - 1)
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
			List<(int Caliper, double Residual)> over = new List<(int Caliper, double Residual)>();
			foreach (int at in kept)
			{
				QuadrangleFindPoint point = detected[at];
				double residual = Math.Abs((point.X - fit.StartX) * normalX + (point.Y - fit.StartY) * normalY);
				if (residual > options.RejectDist)
				{
					over.Add((at, residual));
				}
			}
			int take = options.RejectNum == 0 ? over.Count : Math.Min(options.RejectNum, over.Count);
			take = Math.Min(take, kept.Count - 2);
			if (take <= 0)
			{
				break;
			}
			foreach ((int caliper, double _) in over.OrderByDescending(item => item.Residual).Take(take))
			{
				kept.Remove(caliper);
				rejected.Add(caliper);
			}
		}

		if (fit.EndX == fit.StartX && fit.EndY == fit.StartY)
		{
			return result;
		}
		result.Status = 1;
		result.Line = new QuadrangleFindLine(fit.StartX, fit.StartY, fit.EndX, fit.EndY);
		result.Angle = result.Line.AngleDegrees;
		result.FitError = fit.Error;
		foreach (int at in kept)
		{
			result.Points.Add(detected[at]);
			status[at] = 1;
		}
		result.PointStatus = status;
		return result;
	}

	/// <summary>
	/// 单个卡尺的边缘挑选（原厂「边缘类型」）：1=最强（|幅值|最大）、2=第一条（Distance 最小）、3=最后一条（Distance 最大）。
	/// 证据：QuadrangleFindParam.cs:13-27（FindMode0Enum Best/First/Last）。
	/// </summary>
	internal static int PickEdge(int findMode, double[] amplitudes, double[] distances, int count)
	{
		switch (findMode)
		{
			case 1:
				return IndexOfMax(amplitudes, count, absolute: true);
			case 2:
				return IndexOfMin(distances, count);
			case 3:
				return IndexOfMax(distances, count, absolute: false);
			default:
				throw new NotSupportedException(
					$"四边形查找边缘类型 {findMode} 不受支持（原厂 1=最强、2=第一条、3=最后一条）");
		}
	}

	private static int IndexOfMax(double[] values, int count, bool absolute)
	{
		int best = 0;
		for (int index = 1; index < count; index++)
		{
			double current = absolute ? Math.Abs(values[index]) : values[index];
			double incumbent = absolute ? Math.Abs(values[best]) : values[best];
			if (current > incumbent)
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

	/// <summary>拟合结果（起点/终点/均方根误差）。</summary>
	internal struct QuadrangleFitLine
	{
		public double StartX;
		public double StartY;
		public double EndX;
		public double EndY;
		public double Error;
	}

	/// <summary>
	/// 直线拟合：HALCON fit_line_contour_xld。算法名映射与已交付直线/卡尺角点工具一致：
	/// 拟合方式 1=最小二乘 → 初始拟合 1=algebraic / 2=geometric；2=huber；3=tukey。
	/// </summary>
	internal static QuadrangleFitLine FitLine(IReadOnlyList<QuadrangleFindPoint> points, QuadrangleFindLineOptions options)
	{
		if (points == null || points.Count < 2)
		{
			throw new InvalidOperationException("四边形查找拟合直线需要至少 2 个边缘点");
		}
		double centerX = points.Average(point => point.X);
		double centerY = points.Average(point => point.Y);
		string algorithm = LineAlgorithm(options.InitType, options.FitFun);
		using HTuple rows = new HTuple(points.Select(point => point.Y - centerY).ToArray());
		using HTuple columns = new HTuple(points.Select(point => point.X - centerX).ToArray());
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
				double normalX = normalColumn.D / norm;
				double normalY = normalRow.D / norm;
				double offset = distance.D / norm;
				double error = Math.Sqrt(points.Average(point =>
				{
					double residual = (point.X - centerX) * normalX + (point.Y - centerY) * normalY - offset;
					return residual * residual;
				}));
				return new QuadrangleFitLine
				{
					StartX = centerX + columnBegin.D,
					StartY = centerY + rowBegin.D,
					EndX = centerX + columnEnd.D,
					EndY = centerY + rowEnd.D,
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
				throw new NotSupportedException($"四边形查找拟合方式 {fitFun} 不受支持（原厂 1=最小二乘、2=huber、3=tukey）");
		}
	}

	/// <summary>四边形几何：4 顶点 → 临边夹角 / 对角线 / 中点线 / 交点 / 中心点。</summary>
	internal static void BuildQuadrangle(QuadrangleFindOutcome outcome)
	{
		if (outcome.Lines.Any(line => line == null || line.Status != 1 || line.Line == null))
		{
			return;
		}
		QuadrangleFindPoint[] vertices = new QuadrangleFindPoint[4];
		for (int index = 0; index < 4; index++)
		{
			QuadrangleFindLine current = outcome.Lines[index].Line;
			QuadrangleFindLine next = outcome.Lines[(index + 1) % 4].Line;
			if (!TryIntersect(current, next, out double x, out double y))
			{
				return;
			}
			vertices[index] = new QuadrangleFindPoint(x, y);
		}
		outcome.Vertices = vertices;
		for (int index = 0; index < 4; index++)
		{
			outcome.LineIntersectionAngles[index] = InteriorAngle(
				vertices[(index + 3) % 4], vertices[index], vertices[(index + 1) % 4]);
		}

		outcome.DiagonalLine1 = new QuadrangleFindLine(vertices[0].X, vertices[0].Y, vertices[2].X, vertices[2].Y);
		outcome.DiagonalLine2 = new QuadrangleFindLine(vertices[1].X, vertices[1].Y, vertices[3].X, vertices[3].Y);

		QuadrangleFindPoint middle12 = Midpoint(vertices[0], vertices[1]);
		QuadrangleFindPoint middle23 = Midpoint(vertices[1], vertices[2]);
		QuadrangleFindPoint middle34 = Midpoint(vertices[2], vertices[3]);
		QuadrangleFindPoint middle41 = Midpoint(vertices[3], vertices[0]);
		outcome.MedianLine1 = new QuadrangleFindLine(middle12.X, middle12.Y, middle34.X, middle34.Y);
		outcome.MedianLine2 = new QuadrangleFindLine(middle23.X, middle23.Y, middle41.X, middle41.Y);

		if (TryIntersect(outcome.DiagonalLine1, outcome.DiagonalLine2, out double diagonalX, out double diagonalY))
		{
			outcome.DiagonalLineIntersection = new QuadrangleFindPoint(diagonalX, diagonalY);
		}
		double centroidX = vertices.Average(point => point.X);
		double centroidY = vertices.Average(point => point.Y);
		// 两条中点线（牛顿线）恒交于 4 顶点质心，因此中点线交点和中心点是同一个点，无需另立定义。
		outcome.MedianLineIntersection = new QuadrangleFindPoint(centroidX, centroidY);
		outcome.CentralPoint = new QuadrangleFindPoint(centroidX, centroidY);
	}

	/// <summary>判据：直线1..4角度范围 → 每条线状态；中心点 X/Y 范围 → 模块状态。</summary>
	internal static void Judge(QuadrangleFindOutcome outcome, QuadrangleFindOptions options)
	{
		bool pass = outcome.Vertices != null;
		for (int index = 0; index < 4; index++)
		{
			QuadrangleFindLineResult line = outcome.Lines[index];
			if (line == null || line.Status != 1)
			{
				pass = false;
				continue;
			}
			bool angleOk = !options.AngleLimitEnable[index]
				|| (line.Angle >= options.AngleLimitLow[index] && line.Angle <= options.AngleLimitHigh[index]);
			if (!angleOk)
			{
				line.Status = 0;
			}
			pass &= angleOk;
		}
		if (outcome.CentralPoint == null)
		{
			pass = false;
		}
		else if (!Within(outcome.CentralPoint.X, options.CentralPointXLimitEnable, options.CentralPointXLimitLow, options.CentralPointXLimitHigh)
			|| !Within(outcome.CentralPoint.Y, options.CentralPointYLimitEnable, options.CentralPointYLimitLow, options.CentralPointYLimitHigh))
		{
			pass = false;
		}
		outcome.Status = pass ? 1 : 0;
	}

	internal static bool Within(double value, bool enable, double low, double high)
	{
		return !enable || (value >= low && value <= high);
	}

	internal static QuadrangleFindPoint Midpoint(QuadrangleFindPoint first, QuadrangleFindPoint second)
	{
		return new QuadrangleFindPoint((first.X + second.X) / 2d, (first.Y + second.Y) / 2d);
	}

	/// <summary>顶点处内角（度，0..180）：两边分别指向前一顶点和后一顶点。</summary>
	internal static double InteriorAngle(QuadrangleFindPoint previous, QuadrangleFindPoint current, QuadrangleFindPoint next)
	{
		double ax = previous.X - current.X;
		double ay = previous.Y - current.Y;
		double bx = next.X - current.X;
		double by = next.Y - current.Y;
		double lengthA = Math.Sqrt(ax * ax + ay * ay);
		double lengthB = Math.Sqrt(bx * bx + by * by);
		if (!(lengthA > 0) || !(lengthB > 0))
		{
			return 0d;
		}
		double cosine = Math.Clamp((ax * bx + ay * by) / (lengthA * lengthB), -1d, 1d);
		return Math.Acos(cosine) * 180d / Math.PI;
	}

	/// <summary>两直线（无限延长）交点；平行/退化返回 false。</summary>
	internal static bool TryIntersect(QuadrangleFindLine first, QuadrangleFindLine second, out double x, out double y)
	{
		x = 0d;
		y = 0d;
		double ax = first.EndX - first.StartX;
		double ay = first.EndY - first.StartY;
		double bx = second.EndX - second.StartX;
		double by = second.EndY - second.StartY;
		double denominator = ax * by - ay * bx;
		if (Math.Abs(denominator) < 1e-12)
		{
			return false;
		}
		double dx = second.StartX - first.StartX;
		double dy = second.StartY - first.StartY;
		double t = (dx * by - dy * bx) / denominator;
		x = first.StartX + ax * t;
		y = first.StartY + ay * t;
		return double.IsFinite(x) && double.IsFinite(y);
	}

	/// <summary>角度归一到 (-180,180]（同族几何工具口径）。</summary>
	internal static double NormalizeAngle(double angleDegrees)
	{
		double angle = angleDegrees;
		while (angle > 180d)
		{
			angle -= 360d;
		}
		while (angle <= -180d)
		{
			angle += 360d;
		}
		return angle;
	}
}
