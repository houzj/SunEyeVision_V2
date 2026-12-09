using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.EllipseFind;

/// <summary>像素坐标点（X=列、Y=行）。</summary>
public sealed class EllipseFindPoint
{
	public EllipseFindPoint(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }

	public double Y { get; }
}

/// <summary>
/// 椭圆几何：中心、长轴半径（MajorRadius）、短轴半径（MinorRadius）、长轴角度（度，图像坐标顺时针为正）。
/// 端口口径见 IMVSEllipseFindModu.xml 的 OutputEllipse（OutputEllipseCenterX/Y、MajorRadius、MinorRadius、Angle）。
/// </summary>
public sealed class EllipseFindEllipse
{
	public EllipseFindEllipse(double centerX, double centerY, double majorRadius, double minorRadius, double angleDegrees)
	{
		CenterX = centerX;
		CenterY = centerY;
		MajorRadius = majorRadius;
		MinorRadius = minorRadius;
		AngleDegrees = angleDegrees;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double MajorRadius { get; }

	public double MinorRadius { get; }

	public double AngleDegrees { get; }
}

/// <summary>
/// 椭圆查找检测区域（像素坐标）：矩形 ROI，中心/宽高/角度。
/// 原厂 ROI 为矩形或整幅图（EllipseFindParam.cs:224 roiType "Full Box"；EllipseFindCpp.h:155 「ROI区域，默认值NULL(全区)，支持矩形」）。
/// </summary>
public sealed class EllipseFindBox
{
	public EllipseFindBox(double centerX, double centerY, double width, double height, double angleDegrees)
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

/// <summary>一次椭圆查找的输入参数（键名与 IMVSEllipseFindModuAlgorithm.xml 声明一致）。</summary>
public sealed class EllipseFindOptions
{
	/// <summary>查找模式：1=最佳 Best、2=最大 Largest、3=最小 Smallest（EllipseFindParam.cs:13-27；AlgorithmTab.xml:101-129）。</summary>
	public int EllipseFindMode { get; set; }

	/// <summary>边缘极性：1=黑到白、2=白到黑、3=两者（EllipseFindParam.cs:32-46；AlgorithmTab.xml:130-158）。</summary>
	public int EdgePolarity { get; set; }

	/// <summary>边缘阈值，范围 [1,255]（AlgorithmTab.xml:159-167）。</summary>
	public int EdgeThresh { get; set; }

	/// <summary>射线数量（卡尺数量），范围 [6,1000]（EllipseFindParam.cs:156-158；AlgorithmTab.xml:171-179）。</summary>
	public int RaysNum { get; set; }

	/// <summary>滤波尺寸，范围 [1,50]（EllipseFindParam.cs:171-173）。</summary>
	public int EdgeWidth { get; set; }

	/// <summary>内椭圆缩放系数，范围 [0.1,2]（EllipseFindCpp.h:29-35；AlgorithmTab.xml:75-86）。</summary>
	public double ScaleInside { get; set; }

	/// <summary>外椭圆缩放系数，范围 [0.1,2]（EllipseFindCpp.h:36-42；AlgorithmTab.xml:87-99）。</summary>
	public double ScaleOutside { get; set; }

	/// <summary>投影宽度，范围 [1,100]（AlgorithmTab.xml:232-243）。</summary>
	public int RegionWidth { get; set; }

	/// <summary>代数误差容忍度（像素），范围 [1,200]（EllipseFindCpp.h:83-89 GetFitError；AlgorithmTab.xml:244-256）。</summary>
	public double FitErrorTolerance { get; set; }
}

/// <summary>参与拟合的一个轮廓点。</summary>
public sealed class EllipseFindEdgePoint
{
	public EllipseFindEdgePoint(double x, double y, double score)
	{
		X = x;
		Y = y;
		Score = score;
	}

	public double X { get; }

	public double Y { get; }

	/// <summary>梯度幅值（0..1，按 255 归一化）。</summary>
	public double Score { get; }

	/// <summary>是否参与最终拟合：1=参与、0=被误差容忍度剔除（原厂 GetEdgePointStatus 0/1 口径，EllipseFindCpp.h:104-110）。</summary>
	public int Status { get; set; } = 1;
}

/// <summary>模块输出。</summary>
public sealed class EllipseFindOutcome
{
	/// <summary>模块状态：1=找到、0=未找到/拟合不达标。</summary>
	public int Status { get; set; }

	/// <summary>输出椭圆（未找到时为空对象，各字段 0）。</summary>
	public EllipseFindEllipse Ellipse { get; set; } = new EllipseFindEllipse(0, 0, 0, 0, 0);

	/// <summary>内外椭圆环 ROI（原厂 GetInsideEllipseRingROI / GetOutsideEllipseRingROI，EllipseFindCpp.h:111-125）。</summary>
	public List<EllipseFindEllipse> Ring { get; } = new List<EllipseFindEllipse>();

	/// <summary>轮廓点（检测到的边缘点，含被剔除者）。</summary>
	public List<EllipseFindEdgePoint> Points { get; } = new List<EllipseFindEdgePoint>();

	/// <summary>拟合误差（像素，参与拟合点的 RMS 代数偏差）。</summary>
	public double FitError { get; set; }
}

/// <summary>
/// 椭圆查找（原厂 Location/IMVSEllipseFindModu）。
///
/// 托管反编译证据根：artifacts/decompile/Location-EllipseFind/IMVSEllipseFindModuCs/（ilspycmd 生成，下文行号均指该目录）。
/// 参数语义证据：
///   · 默认值：IMVSEllipseFindModuAlgorithm.xml（EllipseFindMode=1、EdgePolarity=3、EdgeThresh=15、RaysNum=50、
///     EdgeWidth=5、ScaleInside=0.9、ScaleOutside=1.0、RegionWidth=5、FitErrorTolerance=3）。
///   · 取值范围：…AlgorithmTab.xml 的 MinValue/MaxValue；枚举值 EllipseFindMode/EdgePolarity 0x1..0x3。
///   · 缩放系数含义：「内椭圆缩放系数 / 外椭圆缩放系数」，范围 [0.1,2]（EllipseFindCpp.h:29-42）。
///   · 结果语义：GetFindStatus、GetEllipse、GetFitError、GetEdgePointNum、GetEdgePoint、
///     GetEdgePointStatus（0 不参与拟合 / 1 参与）、内外椭圆环 ROI（EllipseFindCpp.h:69-126）。
///
/// 实现口径（HALCON 适配，非原厂算子移植）：
///   · 搜索带＝以 ROI 矩形为基准的椭圆环：内边界＝ROI 半轴×ScaleInside，外边界＝ROI 半轴×ScaleOutside。
///   · 沿 RaysNum 条射线各布一个测量矩形（`gen_measure_rectangle2` + `measure_pos`），剖面沿径向、
///     投影宽度＝RegionWidth；每个射线按 EllipseFindMode 取一个边缘点。
///   · 拟合用 HALCON `fit_ellipse_contour_xld`（algebraic）；长轴角度由点集协方差求（图像坐标顺时针为正，
///     与显示层 RotateTransform 口径一致，不透传 HALCON 角度）。
///   · FitErrorTolerance 用作逐点剔除容差（最多 3 轮），最终 RMS 超过容差即判未找到。
///
/// 未取证项（见交付报告）：
///   · 原厂 FitError 的数值定义（本方取参与拟合点的像素 RMS 代数偏差）。
///   · 原厂「最佳/最大/最小」在单条射线上多边缘时的取舍顺序（本方：最佳=梯度最大、最大=离中心最远、最小=最近）。
/// </summary>
public static class EllipseFindAlgorithm
{
	/// <summary>原件使用的 π 常量（同族工具一致）。</summary>
	private const double Pi = 3.1415925;

	/// <summary>拟合所需最少点数（椭圆方程 5 个自由度）。</summary>
	private const int MinimumFitPoints = 5;

	/// <summary>逐点剔除最多迭代轮数。</summary>
	private const int RejectIterations = 3;

	/// <summary>把 8 位输入图像转成 HALCON 图像（同 LineFind/CircleFind 口径，byte 单通道）。</summary>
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
				$"椭圆查找只支持黑白 8 位（Mono8）输入，当前像素格式 {image.DetailedPixelFormat}；请先转换为 Mono8。");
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
	/// 执行椭圆查找：椭圆环上按射线取边 → 按模式挑选 → 拟合 → 逐点剔除 → 判定。
	/// 输入缺失、参数越界直接报错；未找到/拟合不达标返回 Status=0 的空结果（不抛异常）。
	/// </summary>
	public static EllipseFindOutcome Run(ImageData image, EllipseFindBox box, EllipseFindOptions options,
		Func<double, double, bool> isBlindArea = null)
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
		ValidateOptions(box, options);

		double halfWidth = box.Width / 2d;
		double halfHeight = box.Height / 2d;
		EllipseFindOutcome outcome = new EllipseFindOutcome();

		// 内外椭圆环（原厂 GetInside/GetOutsideEllipseRingROI）：中心与角度取 ROI，半轴按缩放系数放大。
		outcome.Ring.Add(new EllipseFindEllipse(box.CenterX, box.CenterY,
			halfWidth * options.ScaleInside, halfHeight * options.ScaleInside, box.AngleDegrees));
		outcome.Ring.Add(new EllipseFindEllipse(box.CenterX, box.CenterY,
			halfWidth * options.ScaleOutside, halfHeight * options.ScaleOutside, box.AngleDegrees));

		List<EllipseFindEdgePoint> points = Measure(image, box, options, isBlindArea);
		if (points.Count < MinimumFitPoints)
		{
			outcome.Status = 0;
			outcome.FitError = 0;
			outcome.Points.AddRange(points);
			return outcome;
		}

		outcome.Points.AddRange(points);
		EllipseFitResult? fit = Fit(points, options.FitErrorTolerance);
		if (fit == null)
		{
			outcome.Status = 0;
			outcome.FitError = 0;
			return outcome;
		}

		outcome.Status = 1;
		outcome.Ellipse = fit.Value.Ellipse;
		outcome.FitError = fit.Value.Error;
		return outcome;
	}

	private static void ValidateOptions(EllipseFindBox box, EllipseFindOptions options)
	{
		if (!(box.Width > 0) || !(box.Height > 0))
		{
			throw new InvalidOperationException(
				$"椭圆查找检测区域无效：宽 {box.Width}、高 {box.Height}（原厂 ROI 为矩形或全区）");
		}
		if (options.RaysNum < 6 || options.RaysNum > 1000)
		{
			throw new ArgumentOutOfRangeException(nameof(options), options.RaysNum,
				"椭圆查找射线数量超出原厂范围 [6,1000]（AlgorithmTab.xml:171-179）");
		}
		if (options.EdgeThresh < 1 || options.EdgeThresh > 255)
		{
			throw new ArgumentOutOfRangeException(nameof(options), options.EdgeThresh,
				"椭圆查找边缘阈值超出原厂范围 [1,255]（AlgorithmTab.xml:159-167）");
		}
		if (options.EdgeWidth < 1 || options.EdgeWidth > 50)
		{
			throw new ArgumentOutOfRangeException(nameof(options), options.EdgeWidth,
				"椭圆查找滤波尺寸超出原厂范围 [1,50]（EllipseFindParam.cs:171-173）");
		}
		if (options.RegionWidth < 1 || options.RegionWidth > 100)
		{
			throw new ArgumentOutOfRangeException(nameof(options), options.RegionWidth,
				"椭圆查找投影宽度超出原厂范围 [1,100]（AlgorithmTab.xml:232-243）");
		}
		if (!(options.ScaleInside >= 0.1) || !(options.ScaleInside <= 2.0))
		{
			throw new ArgumentOutOfRangeException(nameof(options), options.ScaleInside,
				"椭圆查找内椭圆缩放系数超出原厂范围 [0.1,2]（EllipseFindCpp.h:29-35）");
		}
		if (!(options.ScaleOutside >= 0.1) || !(options.ScaleOutside <= 2.0))
		{
			throw new ArgumentOutOfRangeException(nameof(options), options.ScaleOutside,
				"椭圆查找外椭圆缩放系数超出原厂范围 [0.1,2]（EllipseFindCpp.h:36-42）");
		}
		if (!(options.ScaleOutside > options.ScaleInside))
		{
			throw new InvalidOperationException(
				$"椭圆查找搜索环无效：内缩放 {options.ScaleInside} 不小于外缩放 {options.ScaleOutside}（环带宽度必须为正）");
		}
		if (options.FitErrorTolerance < 1 || options.FitErrorTolerance > 200)
		{
			throw new ArgumentOutOfRangeException(nameof(options), options.FitErrorTolerance,
				"椭圆查找误差容忍度超出原厂范围 [1,200]（AlgorithmTab.xml:244-256）");
		}
		if (options.EllipseFindMode < 1 || options.EllipseFindMode > 3)
		{
			throw new NotSupportedException(
				$"椭圆查找查找模式 {options.EllipseFindMode} 不受支持（原厂 1=最佳、2=最大、3=最小）");
		}
		if (options.EdgePolarity < 1 || options.EdgePolarity > 3)
		{
			throw new NotSupportedException(
				$"椭圆查找边缘极性 {options.EdgePolarity} 不受支持（原厂 1=黑到白、2=白到黑、3=两者）");
		}
	}

	/// <summary>椭圆环上均布射线，每个射线取一个边缘点。</summary>
	private static List<EllipseFindEdgePoint> Measure(ImageData image, EllipseFindBox box, EllipseFindOptions options,
		Func<double, double, bool> isBlindArea)
	{
		string transition = options.EdgePolarity switch
		{
			1 => "positive",
			2 => "negative",
			_ => "all"
		};
		double threshold = options.EdgeThresh;
		double sigma = Math.Clamp(Math.Max(0.4, options.EdgeWidth / 2d), 0.4, 20d);
		double projectionHalf = Math.Max(0.5, options.RegionWidth / 2d);
		double boxRadians = box.AngleDegrees * Pi / 180d;
		double cosBox = Math.Cos(boxRadians);
		double sinBox = Math.Sin(boxRadians);
		double halfWidth = box.Width / 2d;
		double halfHeight = box.Height / 2d;

		List<EllipseFindEdgePoint> points = new List<EllipseFindEdgePoint>(options.RaysNum);
		HObject himage = ToHImage(image);
		try
		{
			for (int ray = 0; ray < options.RaysNum; ray++)
			{
				double theta = 2d * Pi * ray / options.RaysNum;
				double cosTheta = Math.Cos(theta);
				double sinTheta = Math.Sin(theta);
				// ROI 坐标系内的内外椭圆点 → 按 ROI 角度旋到图像坐标。
				double innerLocalX = halfWidth * options.ScaleInside * cosTheta;
				double innerLocalY = halfHeight * options.ScaleInside * sinTheta;
				double outerLocalX = halfWidth * options.ScaleOutside * cosTheta;
				double outerLocalY = halfHeight * options.ScaleOutside * sinTheta;
				double innerX = box.CenterX + innerLocalX * cosBox - innerLocalY * sinBox;
				double innerY = box.CenterY + innerLocalX * sinBox + innerLocalY * cosBox;
				double outerX = box.CenterX + outerLocalX * cosBox - outerLocalY * sinBox;
				double outerY = box.CenterY + outerLocalX * sinBox + outerLocalY * cosBox;

				double centerX = (innerX + outerX) / 2d;
				double centerY = (innerY + outerY) / 2d;
				double profileHalf = Math.Max(0.5, Math.Sqrt(
					(outerX - innerX) * (outerX - innerX) + (outerY - innerY) * (outerY - innerY)) / 2d);
				double directionX = outerX - innerX;
				double directionY = outerY - innerY;
				double directionLength = Math.Sqrt(directionX * directionX + directionY * directionY);
				if (directionLength < 1e-9)
				{
					continue;
				}
				double angleDegrees = Math.Atan2(directionY, directionX) * 180d / Pi;
				// 与直线/圆查找同一口径：剖面沿 phi、长度＝2*length1；phi = -(角度)（图像坐标顺时针为正，HALCON 取负）。
				double phi = -angleDegrees * Pi / 180d;

				HOperatorSet.GenMeasureRectangle2(centerY, centerX, phi,
					profileHalf, projectionHalf, image.Width, image.Height, "bilinear", out HTuple measure);
				try
				{
					double clampedSigma = Math.Clamp(sigma, 0.4, Math.Max(0.4, (2d * profileHalf - 1) / 6d));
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
						int pick = PickEdge(options.EllipseFindMode, rowArray, columnArray, amplitudeArray, count,
							box.CenterX, box.CenterY);
						// 屏蔽区必须作用到算法输入（AGENTS.md 硬约束：区域不能只发布结果）：
						// 落在屏蔽多边形内的边缘点直接丢弃，不参与拟合。
						if (isBlindArea != null && isBlindArea(columnArray[pick], rowArray[pick]))
						{
							continue;
						}
						points.Add(new EllipseFindEdgePoint(columnArray[pick], rowArray[pick],
							Math.Clamp(Math.Abs(amplitudeArray[pick]) / 255d, 0d, 1d)));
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
		finally
		{
			himage.Dispose();
		}
		return points;
	}

	/// <summary>
	/// 单条射线多边缘时的取舍（原厂 EllipseFindMode）：1=最佳（梯度最大）、2=最大（离中心最远）、3=最小（最近）。
	/// 模式语义取自 AlgorithmTab.xml:101-129 的 Best/Largest/SMALLEST 三个枚举项。
	/// </summary>
	private static int PickEdge(int mode, double[] rows, double[] columns, double[] amplitudes, int count,
		double centerX, double centerY)
	{
		int pick = 0;
		switch (mode)
		{
			case 1:
				for (int at = 1; at < count; at++)
				{
					if (Math.Abs(amplitudes[at]) > Math.Abs(amplitudes[pick]))
					{
						pick = at;
					}
				}
				break;
			case 2:
			{
				double bestDistance = double.NegativeInfinity;
				for (int at = 0; at < count; at++)
				{
					double dx = columns[at] - centerX;
					double dy = rows[at] - centerY;
					double distance = dx * dx + dy * dy;
					if (distance > bestDistance)
					{
						bestDistance = distance;
						pick = at;
					}
				}
				break;
			}
			case 3:
			{
				double bestDistance = double.PositiveInfinity;
				for (int at = 0; at < count; at++)
				{
					double dx = columns[at] - centerX;
					double dy = rows[at] - centerY;
					double distance = dx * dx + dy * dy;
					if (distance < bestDistance)
					{
						bestDistance = distance;
						pick = at;
					}
				}
				break;
			}
			default:
				throw new NotSupportedException(
					$"椭圆查找查找模式 {mode} 不受支持（原厂 1=最佳、2=最大、3=最小）");
		}
		return pick;
	}

	/// <summary>拟合结果（椭圆 + 误差）。</summary>
	private readonly struct EllipseFitResult
	{
		public EllipseFitResult(EllipseFindEllipse ellipse, double error)
		{
			Ellipse = ellipse;
			Error = error;
		}

		public EllipseFindEllipse Ellipse { get; }

		public double Error { get; }
	}

	/// <summary>HALCON 拟合 + 按误差容忍度逐点剔除，返回 null 表示无可接受的椭圆。</summary>
	private static EllipseFitResult? Fit(List<EllipseFindEdgePoint> points, double tolerance)
	{
		List<EllipseFindEdgePoint> inliers = new List<EllipseFindEdgePoint>(points);
		EllipseFindEllipse ellipse = null;
		double error = 0;
		for (int iteration = 0; iteration < RejectIterations; iteration++)
		{
			if (inliers.Count < MinimumFitPoints)
			{
				return null;
			}
			if (!TryFitEllipse(inliers, out EllipseFindEllipse fitted))
			{
				return null;
			}
			ellipse = fitted;
			double[] deviations = inliers.Select(point => Deviation(point, fitted)).ToArray();
			error = Math.Sqrt(deviations.Select(value => value * value).Average());
			bool changed = false;
			List<EllipseFindEdgePoint> kept = new List<EllipseFindEdgePoint>(inliers.Count);
			for (int at = 0; at < inliers.Count; at++)
			{
				int status = deviations[at] <= tolerance ? 1 : 0;
				if (status != inliers[at].Status)
				{
					changed = true;
				}
				inliers[at].Status = status;
				if (status == 1)
				{
					kept.Add(inliers[at]);
				}
			}
			if (!changed)
			{
				break;
			}
			inliers = kept;
		}

		foreach (EllipseFindEdgePoint point in points)
		{
			if (!inliers.Contains(point))
			{
				point.Status = 0;
			}
		}
		if (inliers.Count < MinimumFitPoints || ellipse == null)
		{
			return null;
		}
		if (error > tolerance)
		{
			return null;
		}
		return new EllipseFitResult(ellipse, error);
	}

	/// <summary>用 HALCON fit_ellipse_contour_xld 拟合；长轴角度由点集协方差求（图像坐标顺时针为正）。</summary>
	private static bool TryFitEllipse(List<EllipseFindEdgePoint> points, out EllipseFindEllipse ellipse)
	{
		ellipse = null;
		using HTuple rows = new HTuple(points.Select(point => point.Y).ToArray());
		using HTuple columns = new HTuple(points.Select(point => point.X).ToArray());
		HOperatorSet.GenContourPolygonXld(out HObject contour, rows, columns);
		using (contour)
		{
			HOperatorSet.FitEllipseContourXld(contour, "algebraic", -1, 0, 0, 200, 3, 2.0,
				out HTuple row, out HTuple column, out HTuple phi, out HTuple radius1, out HTuple radius2,
				out HTuple startPhi, out HTuple endPhi, out HTuple pointOrder);
			try
			{
				if (row.Length != 1 || column.Length != 1 || radius1.Length != 1 || radius2.Length != 1)
				{
					return false;
				}
				double centerX = column.D;
				double centerY = row.D;
				double major = Math.Max(radius1.D, radius2.D);
				double minor = Math.Min(radius1.D, radius2.D);
				if (!double.IsFinite(centerX) || !double.IsFinite(centerY) || !(major > 0) || !(minor > 0))
				{
					return false;
				}
				double angle = MajorAxisAngle(points, centerX, centerY);
				ellipse = new EllipseFindEllipse(centerX, centerY, major, minor, angle);
				return true;
			}
			finally
			{
				row.Dispose();
				column.Dispose();
				phi.Dispose();
				radius1.Dispose();
				radius2.Dispose();
				startPhi.Dispose();
				endPhi.Dispose();
				pointOrder.Dispose();
			}
		}
	}

	/// <summary>
	/// 长轴角度（度，图像坐标顺时针为正，归一到 (-90,90]）：点集协方差主轴方向，避免透传 HALCON 角度口径
	/// （AGENTS.md「角度与框几何不许透传 HALCON 语义」）。
	/// </summary>
	private static double MajorAxisAngle(List<EllipseFindEdgePoint> points, double centerX, double centerY)
	{
		double sxx = 0;
		double syy = 0;
		double sxy = 0;
		foreach (EllipseFindEdgePoint point in points)
		{
			double dx = point.X - centerX;
			double dy = point.Y - centerY;
			sxx += dx * dx;
			syy += dy * dy;
			sxy += dx * dy;
		}
		double angle = 0.5 * Math.Atan2(2d * sxy, sxx - syy) * 180d / Pi;
		while (angle > 90d)
		{
			angle -= 180d;
		}
		while (angle <= -90d)
		{
			angle += 180d;
		}
		return angle;
	}

	/// <summary>点到椭圆的近似代数偏差（像素）：把点变换到单位圆后的径向偏差乘短轴半径。</summary>
	private static double Deviation(EllipseFindEdgePoint point, EllipseFindEllipse ellipse)
	{
		double radians = ellipse.AngleDegrees * Pi / 180d;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);
		double dx = point.X - ellipse.CenterX;
		double dy = point.Y - ellipse.CenterY;
		double u = (dx * cos + dy * sin) / ellipse.MajorRadius;
		double v = (-dx * sin + dy * cos) / ellipse.MinorRadius;
		double radius = Math.Sqrt(u * u + v * v);
		return Math.Abs(radius - 1d) * ellipse.MinorRadius;
	}
}
