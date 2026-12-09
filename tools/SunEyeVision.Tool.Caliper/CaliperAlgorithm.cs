using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.Caliper;

/// <summary>像素坐标点（X=列、Y=行）。</summary>
public sealed class CaliperPoint
{
	public CaliperPoint(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }

	public double Y { get; }
}

/// <summary>一条边缘在卡尺投影宽度方向上的线段（起点 + 终点 + 角度）。</summary>
public sealed class CaliperSegment
{
	public CaliperSegment(double startX, double startY, double endX, double endY, double angleDegrees)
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
}

/// <summary>扇环（像素半径、度；起角 + 跨度）。</summary>
public sealed class CaliperArc
{
	public CaliperArc(double centerX, double centerY, double innerRadius, double outerRadius,
		double startAngleDegrees, double angleExtentDegrees)
	{
		CenterX = centerX;
		CenterY = centerY;
		InnerRadius = innerRadius;
		OuterRadius = outerRadius;
		StartAngleDegrees = startAngleDegrees;
		AngleExtentDegrees = angleExtentDegrees;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double InnerRadius { get; }

	public double OuterRadius { get; }

	public double StartAngleDegrees { get; }

	public double AngleExtentDegrees { get; }
}

/// <summary>
/// 矩形卡尺（像素坐标）：中心、宽（ROI 宽度轴上的长度）、高（ROI 高度轴上的长度）、角度（宽度轴，图像坐标顺时针为正）。
/// 原厂 RoiBox 口径：中心/宽高为归一化值，角度为度（framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/RoiBox.cs:14-24）。
/// </summary>
public sealed class CaliperBox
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

/// <summary>
/// 扇环卡尺（像素半径、度）。原厂 ROI 选择 "Sector" 与 SectorRing 同序列化为 ROI_TYPE_ANNULUS
/// （framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/ROISelecter.cs:2119-2124），
/// 归一化存储为 中心 ÷ 图像宽高、半径 ÷ 图像宽（同 CircleEdgePairInspModule.ReadParamAnnulus）。
/// </summary>
public sealed class CaliperAnnulus
{
	public CaliperAnnulus(double centerX, double centerY, double innerRadius, double outerRadius,
		double startAngleDegrees, double angleExtentDegrees)
	{
		CenterX = centerX;
		CenterY = centerY;
		InnerRadius = innerRadius;
		OuterRadius = outerRadius;
		StartAngleDegrees = startAngleDegrees;
		AngleExtentDegrees = angleExtentDegrees;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double InnerRadius { get; }

	public double OuterRadius { get; }

	public double StartAngleDegrees { get; }

	public double AngleExtentDegrees { get; }
}

/// <summary>检测区域：矩形（含全屏）或扇环。</summary>
public sealed class CaliperRegion
{
	private CaliperRegion()
	{
	}

	public CaliperBox Box { get; private set; }

	public CaliperAnnulus Annulus { get; private set; }

	public bool IsSector => Annulus != null;

	public static CaliperRegion FromBox(CaliperBox box)
	{
		return new CaliperRegion { Box = box ?? throw new ArgumentNullException(nameof(box)) };
	}

	public static CaliperRegion FromAnnulus(CaliperAnnulus annulus)
	{
		return new CaliperRegion { Annulus = annulus ?? throw new ArgumentNullException(nameof(annulus)) };
	}
}

/// <summary>
/// 评分曲线（原厂 Contrast / Grayscale / ContrastPair 共用同一形态）。
///
/// 证据（IMVSCaliperModuAlgorithmTab.xml）：
///   · ContrastDrop 0x0=Rise(递增)/0x1=Drop(递减)（:351-373），描述「Contrast Score, determines score curve type of [x0,xc]」。
///   · ContrastX0「starting point」(:374-385)、ContrastX1「midpoint」(:386-397)、ContrastXC「ending point」(:398-409)。
///   · ContrastY0「Lowest Score」/ContrastY1「Highest Score」，范围 [0,100]（:421-444）。
/// 实现口径：把特征值线性映射到 [Y0,Y1]；Drop 时反向。X1（中点）在出厂默认里等于 X0
/// （ContrastX0=0、ContrastX1=0、ContrastXC=255，IMVSCaliperModuAlgorithm.xml:143-146/364-378/176-178），
/// 无法从证据确定其独立作用，本实现不参与计算并在交付报告登记为未映射项。
/// </summary>
public sealed class CaliperScoreCurve
{
	public double X0 { get; set; }

	public double X1 { get; set; }

	public double XC { get; set; }

	public double Y0 { get; set; }

	public double Y1 { get; set; }

	public bool Drop { get; set; }

	/// <summary>按曲线把特征值映射到分数（区间外取端点值）。</summary>
	public double Evaluate(double feature)
	{
		double low = Math.Min(X0, XC);
		double high = Math.Max(X0, XC);
		double atLow = Drop ? Y1 : Y0;
		double atHigh = Drop ? Y0 : Y1;
		if (feature <= low)
		{
			return atLow;
		}
		if (feature >= high)
		{
			return atHigh;
		}
		double ratio = high - low <= 0 ? 1d : (feature - low) / (high - low);
		return atLow + (atHigh - atLow) * ratio;
	}
}

/// <summary>一次卡尺测边的输入参数（键名与 IMVSCaliperModuAlgorithm.xml 声明一致，共 98 项中的已迁移子集）。</summary>
public sealed class CaliperOptions
{
	/// <summary>边缘模式：1=单边缘、2=边缘对（CaliperParam.cs:13-26；AlgorithmTab.xml:37-124 枚举 0x1/0x2）。</summary>
	public int EdgeMode { get; set; }

	/// <summary>边缘0极性：1=黑到白、2=白到黑、3=任意（CaliperParam.cs:28-45；AlgorithmTab.xml:147-174）。</summary>
	public int EdgePolarity { get; set; }

	/// <summary>边缘1极性：1=黑到白、2=白到黑、3=任意（CaliperParam.cs:47-64；AlgorithmTab.xml:175-203）。</summary>
	public int Edge1Polarity { get; set; }

	/// <summary>边缘对最大宽度，范围 [1,10000]，默认 10（Algorithm.xml:308-310；AlgorithmTab.xml:204-215）。</summary>
	public int EdgePairWidth { get; set; }

	/// <summary>最大结果数，范围 [1,1000]，默认 1（Algorithm.xml:312-314；AlgorithmTab.xml:216-226）。</summary>
	public int Maximum { get; set; }

	/// <summary>排序方式：0=分数降序、1=分数升序、2=方向正向、3=方向逆向（CaliperParam.cs:66-87；AlgorithmTab.xml:227-260）。</summary>
	public int SortType { get; set; }

	/// <summary>投影方向：0=沿矩形宽（Left to Right）、1=沿矩形高（Top to Bottom）（CaliperParam.cs:239-253；AlgorithmTab.xml:1693-1727）。</summary>
	public int ProjectionType { get; set; }

	/// <summary>边缘阈值，范围 [0,255]，默认 15（CaliperParam.cs:91-94；Algorithm.xml:299-302）。</summary>
	public int ContrastTH { get; set; }

	/// <summary>滤波尺寸（半宽），范围 [1,50]，默认 2（CaliperParam.cs:86-89；Algorithm.xml:279-282）。</summary>
	public int HalfKernelSize { get; set; }

	public bool NumLimitEnable { get; set; }

	public int NumLimitLow { get; set; }

	public int NumLimitHigh { get; set; }

	public bool EdgeWidthLimitEnable { get; set; }

	public double EdgeWidthLimitLow { get; set; }

	public double EdgeWidthLimitHigh { get; set; }

	public bool Edge0PointXLimitEnable { get; set; }

	public double Edge0PointXLimitLow { get; set; }

	public double Edge0PointXLimitHigh { get; set; }

	public bool Edge0PointYLimitEnable { get; set; }

	public double Edge0PointYLimitLow { get; set; }

	public double Edge0PointYLimitHigh { get; set; }

	public bool Edge1PointXLimitEnable { get; set; }

	public double Edge1PointXLimitLow { get; set; }

	public double Edge1PointXLimitHigh { get; set; }

	public bool Edge1PointYLimitEnable { get; set; }

	public double Edge1PointYLimitLow { get; set; }

	public double Edge1PointYLimitHigh { get; set; }

	/// <summary>对比度评分开关（默认 True，AlgorithmTab.xml:261-284）。关闭时分数回落到梯度归一化值。</summary>
	public bool ContrastEnable { get; set; }

	/// <summary>对比度评分曲线（ContrastX0/X1/XC/Y0/Y1/Drop）。</summary>
	public CaliperScoreCurve ContrastCurve { get; set; }

	/// <summary>灰度评分开关（默认 False，AlgorithmTab.xml:445-488）。</summary>
	public bool GrayscaleEnable { get; set; }

	/// <summary>灰度评分曲线（GrayscaleX0/X1/XC/Y0/Y1/Drop）。</summary>
	public CaliperScoreCurve GrayscaleCurve { get; set; }

	/// <summary>边缘对对比度评分开关（默认 False，AlgorithmTab.xml:306-350）。</summary>
	public bool ContrastPairEnable { get; set; }
}

/// <summary>一条卡尺结果（单边缘模式只用 Edge0 字段；边缘对模式同时填 Edge1 与 PairWidth）。</summary>
public sealed class CaliperEdge
{
	public CaliperPoint Point0 { get; set; }

	public CaliperSegment Segment0 { get; set; }

	public CaliperArc Arc0 { get; set; }

	public CaliperPoint Point1 { get; set; }

	public CaliperSegment Segment1 { get; set; }

	public CaliperArc Arc1 { get; set; }

	/// <summary>分数（0..100，口径见 CaliperScoreCurve）。</summary>
	public double Score { get; set; }

	/// <summary>边缘0极性：1=黑到白、2=白到黑。</summary>
	public int Polarity0 { get; set; }

	/// <summary>边缘1极性：1=黑到白、2=白到黑。</summary>
	public int Polarity1 { get; set; }

	/// <summary>边缘0沿搜索方向的带符号距离（像素）。</summary>
	public double Bias0 { get; set; }

	/// <summary>边缘1沿搜索方向的带符号距离（像素）。</summary>
	public double Bias1 { get; set; }

	/// <summary>边缘对宽度（像素；单边缘模式为 0）。</summary>
	public double PairWidth { get; set; }

	/// <summary>边缘对扇环（仅扇环 ROI + 边缘对模式）。</summary>
	public CaliperArc PairArc { get; set; }

	/// <summary>状态：1=通过全部启用的判据，0=被任一限值剔除。</summary>
	public int Status { get; set; }

	/// <summary>梯度幅值（0..255），仅用于边缘对对比度评分，不对外发布。</summary>
	internal double Amplitude { get; set; }
}

/// <summary>模块输出。</summary>
public sealed class CaliperOutcome
{
	/// <summary>模块状态：1=有结果且全部通过判据与数量范围，0=否则。</summary>
	public int Status { get; set; }

	public List<CaliperEdge> Edges { get; } = new List<CaliperEdge>();

	/// <summary>通过判据的结果个数。</summary>
	public int ValidCount { get; set; }

	/// <summary>检测区域（用于 ROI 输出端口；扇环时为外接矩形）。</summary>
	public CaliperBox DetectBox { get; set; }
}

/// <summary>
/// 卡尺测边（原厂 Location/IMVSCaliperModu，多边缘 / 边缘对）。
///
/// 托管反编译证据根：artifacts/decompile/Location-Caliper/IMVSCaliperModuCs/（ilspycmd 生成）。
///   · 参数类与枚举：CaliperParam.cs:13-253（EdgeMode 1/2、EdgePolarity 1/2/3、Edge1Polarity 1/2/3、
///     SortType 0..3、ContrastDrop/GrayscaleDrop/PositionDrop/... 0=Rise/1=Drop、ProjectionType 0/1）。
///   · 参数构造与范围：CaliperParam.cs:1930-2039（HalfKernelSize [1,50]、ContrastTH [0,255]、
///     EdgePairWidth [1,10000]、Maximum [1,1000]、NumLimit* / EdgeWidthLimit* / EdgePoint*Limit* 99999）。
///   · 结果字段：CaliperResult.cs:17-112（27 个顶层输出，Edge0/Edge1 双边缘 + 直线 + 圆弧 + ROI）。
///   · 默认值：IMVSCaliperModuAlgorithm.xml 逐项（交付报告对照表）。
///   · 显隐/联动：IMVSCaliperModuAlgorithmTab.xml:37-124（EdgeMode=2 才出现 Edge1Polarity / EdgePairWidth /
///     ContrastPairEnable / PositionNorm* / Size* / EdgeWidthLimit* / Edge1Point* 判据）。
///
/// 实现口径（HALCON 适配，非原厂算子移植）：
///   · 一个测量矩形 <c>gen_measure_rectangle2</c>：剖面沿 ProjectionType 指定的 ROI 轴，长度＝该轴边长；
///     投影宽度＝另一轴边长；`measure_pos` 一次取该剖面全部边缘。
///   · 扇环 ROI 按单个径向卡尺处理：卡尺中心在中半径、扫查方向为扇环中角、剖面长度＝外半径-内半径、
///     投影宽度＝中半径处弧长（原厂扇环多卡尺布局无取证，已在交付报告登记缺口）。
///   · 分数＝评分曲线（Contrast / Grayscale，默认对比度曲线 0..255 → 0..100）。
///   · 边缘对＝相邻两条边按 EdgePairWidth 上限配对（EdgeWidthFind 同口径），Edge0/Edge1 极性分别过滤。
/// </summary>
public static class CaliperAlgorithm
{
	/// <summary>分数归一化分母：8 位灰度梯度幅值上限。</summary>
	private const double GradientScale = 255.0;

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
				$"卡尺工具只支持黑白 8 位（Mono8）输入，当前像素格式 {image.DetailedPixelFormat}；请先转换为 Mono8。");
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
	/// 执行卡尺测边：一个卡尺剖面取全部边缘 → 分数/极性/偏差 → （边缘对模式）配对 → 排序/上限 → 限值判定 → 数量判定。
	/// 输入缺失、参数越界直接报错，不静默返回空结果冒充成功。
	/// </summary>
	public static CaliperOutcome Run(ImageData image, CaliperRegion region, CaliperOptions options)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (region == null)
		{
			throw new ArgumentNullException(nameof(region));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (options.EdgeMode != 1 && options.EdgeMode != 2)
		{
			throw new NotSupportedException(
				$"卡尺工具边缘模式 {options.EdgeMode} 不受支持（原厂 1=单边缘、2=边缘对）");
		}
		if (options.EdgePolarity != 1 && options.EdgePolarity != 2 && options.EdgePolarity != 3)
		{
			throw new NotSupportedException(
				$"卡尺工具边缘0极性 {options.EdgePolarity} 不受支持（原厂 1=黑到白、2=白到黑、3=两者）");
		}
		if (options.Edge1Polarity != 1 && options.Edge1Polarity != 2 && options.Edge1Polarity != 3)
		{
			throw new NotSupportedException(
				$"卡尺工具边缘1极性 {options.Edge1Polarity} 不受支持（原厂 1=黑到白、2=白到黑、3=两者）");
		}
		if (options.ProjectionType != 0 && options.ProjectionType != 1)
		{
			throw new NotSupportedException(
				$"卡尺工具投影方向 {options.ProjectionType} 不受支持（原厂 0=左到右、1=上到下）");
		}
		if (options.SortType < 0 || options.SortType > 3)
		{
			throw new NotSupportedException(
				$"卡尺工具排序方式 {options.SortType} 不受支持（原厂 0=分数降序、1=分数升序、2=方向正向、3=方向逆向）");
		}
		CaliperProfile profile = CaliperProfile.Create(region, options.ProjectionType);

		CaliperOutcome outcome = new CaliperOutcome { DetectBox = profile.BoundingBox };
		List<CaliperEdge> raw = Measure(image, profile, options);
		if (options.EdgeMode == 1 && options.EdgePolarity != 3)
		{
			raw = raw.Where(e => e.Polarity0 == options.EdgePolarity).ToList();
		}
		List<CaliperEdge> results = options.EdgeMode == 2 ? BuildPairs(raw, options) : raw;

		results = Sort(results, options.SortType);
		int maximum = options.Maximum <= 0 ? 1 : options.Maximum;
		if (results.Count > maximum)
		{
			results.RemoveRange(maximum, results.Count - maximum);
		}

		int valid = 0;
		foreach (CaliperEdge edge in results)
		{
			edge.Status = PassesLimits(edge, options) ? 1 : 0;
			if (edge.Status == 1)
			{
				valid++;
			}
			outcome.Edges.Add(edge);
		}
		outcome.ValidCount = valid;

		bool pass = results.Count > 0 && valid == results.Count;
		if (pass && options.NumLimitEnable)
		{
			pass = results.Count >= options.NumLimitLow && results.Count <= options.NumLimitHigh;
		}
		outcome.Status = pass ? 1 : 0;
		return outcome;
	}

	/// <summary>卡尺剖面几何：中心、扫查角、剖面半长、投影半宽、扇环参考（扇环 ROI 用）。</summary>
	private sealed class CaliperProfile
	{
		public double CenterX { get; private set; }

		public double CenterY { get; private set; }

		/// <summary>扫查角（度，图像坐标顺时针为正；与 RoiBox.fAngle 同口径）。</summary>
		public double ScanAngleDegrees { get; private set; }

		public double ProfileHalf { get; private set; }

		public double ProjectionHalf { get; private set; }

		public CaliperAnnulus Annulus { get; private set; }

		public CaliperBox BoundingBox { get; private set; }

		public static CaliperProfile Create(CaliperRegion region, int projectionType)
		{
			if (region.IsSector)
			{
				CaliperAnnulus annulus = region.Annulus;
				if (!(annulus.InnerRadius > 0) || !(annulus.OuterRadius > annulus.InnerRadius))
				{
					throw new InvalidOperationException(
						$"卡尺工具检测区域无效：内半径 {annulus.InnerRadius}、外半径 {annulus.OuterRadius}（外半径必须大于内半径）");
				}
				double extent = annulus.AngleExtentDegrees;
				if (Math.Abs(extent) < 1e-6)
				{
					throw new InvalidOperationException("卡尺工具检测区域无效：扇环角度跨度为 0（参数页未绘制扇区）");
				}
				double midRadius = (annulus.InnerRadius + annulus.OuterRadius) / 2d;
				double midAngle = annulus.StartAngleDegrees + extent / 2d;
				double radians = midAngle * Math.PI / 180d;
				double halfArc = Math.Abs(midRadius * extent * Math.PI / 180d / 2d);
				return new CaliperProfile
				{
					CenterX = annulus.CenterX + midRadius * Math.Cos(radians),
					CenterY = annulus.CenterY + midRadius * Math.Sin(radians),
					ScanAngleDegrees = midAngle,
					ProfileHalf = (annulus.OuterRadius - annulus.InnerRadius) / 2d,
					ProjectionHalf = Math.Max(0.5, halfArc),
					Annulus = annulus,
					BoundingBox = new CaliperBox(annulus.CenterX, annulus.CenterY,
						2d * annulus.OuterRadius, 2d * annulus.OuterRadius, 0d)
				};
			}

			CaliperBox box = region.Box;
			if (!(box.Width > 0) || !(box.Height > 0))
			{
				throw new InvalidOperationException(
					$"卡尺工具检测区域无效：宽 {box.Width}、高 {box.Height}（原厂 ROI 为整幅图/矩形/扇环，宽高必须为正）");
			}
			bool scanAlongHeight = projectionType == 1;
			return new CaliperProfile
			{
				CenterX = box.CenterX,
				CenterY = box.CenterY,
				ScanAngleDegrees = scanAlongHeight ? box.AngleDegrees + 90d : box.AngleDegrees,
				ProfileHalf = (scanAlongHeight ? box.Height : box.Width) / 2d,
				ProjectionHalf = (scanAlongHeight ? box.Width : box.Height) / 2d,
				Annulus = null,
				BoundingBox = box
			};
		}
	}

	/// <summary>在一个卡尺剖面里取全部边缘（剖面方向＝扫查方向，投影宽度＝垂直方向）。</summary>
	private static List<CaliperEdge> Measure(ImageData image, CaliperProfile profile, CaliperOptions options)
	{
		double scanAngle = profile.ScanAngleDegrees;
		// 一律取全部极性：单边缘模式的极性过滤在 Run 里做（要保留真实极性数值），
		// 边缘对模式需要同时拿到 Edge0/Edge1 两种极性的边（原厂 EdgePolarity 与 Edge1Polarity 分别过滤）。
		string transition = "all";
		double threshold = Math.Clamp(options.ContrastTH, 1, 255);
		double sigma = Math.Clamp(Math.Max(0.4, options.HalfKernelSize), 0.4,
			Math.Max(0.4, (2d * profile.ProfileHalf - 1) / 6d));
		double phi = -scanAngle * Math.PI / 180d;
		double radians = scanAngle * Math.PI / 180d;
		double perpX = -Math.Sin(radians);
		double perpY = Math.Cos(radians);
		// 投影宽度轴 = 扫查方向的正交轴（矩形宽轴 vs 高轴两种投影都适用；线段角度按 (-180,180] 归一）。
		double perpAngle = NormalizeAngle(scanAngle - 90d);

		List<CaliperEdge> edges = new List<CaliperEdge>();
		HObject himage = ToHImage(image);
		try
		{
			HOperatorSet.GenMeasureRectangle2(profile.CenterY, profile.CenterX, phi,
				Math.Max(0.5, profile.ProfileHalf), Math.Max(0.5, profile.ProjectionHalf),
				image.Width, image.Height, "bilinear", out HTuple measure);
			try
			{
				HOperatorSet.MeasurePos(himage, measure, sigma, threshold, transition, "all",
					out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple distances);
				try
				{
					// measure_pos 无边缘时返回空元组（HTupleVoid），此时取 DArr 会抛 HTupleAccessException。
					int count = rows.Length;
					if (count > 0)
					{
						double[] rowArray = rows.DArr;
						double[] columnArray = columns.DArr;
						double[] amplitudeArray = amplitudes.DArr;

						for (int at = 0; at < count; at++)
						{
							double pointX = columnArray[at];
							double pointY = rowArray[at];
							double amplitude = Math.Abs(amplitudeArray[at]);
							CaliperEdge edge = new CaliperEdge
							{
								Point0 = new CaliperPoint(pointX, pointY),
								Segment0 = new CaliperSegment(
									pointX - perpX * profile.ProjectionHalf,
									pointY - perpY * profile.ProjectionHalf,
									pointX + perpX * profile.ProjectionHalf,
									pointY + perpY * profile.ProjectionHalf,
									perpAngle),
								Polarity0 = amplitudeArray[at] >= 0 ? 1 : 2,
								// 偏差＝边缘点沿扫查方向相对卡尺中心的带符号距离（不依赖 HALCON 的 distance 输出，
								// 配对与「方向正向」排序都以此为准）。
								Bias0 = (pointX - profile.CenterX) * Math.Cos(radians) + (pointY - profile.CenterY) * Math.Sin(radians),
								Amplitude = amplitude,
								Score = Score(amplitude, image, pointX, pointY, options),
								Status = 1
							};
							if (profile.Annulus != null)
							{
								edge.Arc0 = BuildArc(profile, pointX, pointY);
							}
							edges.Add(edge);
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
		}
		finally
		{
			himage.Dispose();
		}
		// measure_pos 按剖面顺序返回（沿扫查方向递增），配对与「方向正向」排序都依赖该顺序。
		return edges.OrderBy(e => e.Bias0).ToList();
	}

	/// <summary>扇环 ROI 的边缘结果：在检出半径处、按卡尺角度跨度生成扇环描述（原厂 Annulus0/1 口径）。</summary>
	private static CaliperArc BuildArc(CaliperProfile profile, double pointX, double pointY)
	{
		CaliperAnnulus annulus = profile.Annulus;
		double radius = Math.Sqrt(
			(pointX - annulus.CenterX) * (pointX - annulus.CenterX) +
			(pointY - annulus.CenterY) * (pointY - annulus.CenterY));
		double angle = Math.Atan2(pointY - annulus.CenterY, pointX - annulus.CenterX) * 180d / Math.PI;
		double halfArc = radius <= 1e-6 ? 0d : profile.ProjectionHalf / radius * 180d / Math.PI;
		return new CaliperArc(annulus.CenterX, annulus.CenterY, radius, radius,
			NormalizeAngle(angle - halfArc), 2d * halfArc);
	}

	/// <summary>
	/// 边缘对：相邻两条边按 EdgePairWidth 上限配对（EdgeWidthFind 同口径），Edge0/Edge1 极性分别过滤，
	/// 已配对的两条边不再参与后续配对。
	/// </summary>
	internal static List<CaliperEdge> BuildPairs(List<CaliperEdge> edges, CaliperOptions options)
	{
		List<CaliperEdge> pairs = new List<CaliperEdge>();
		int index = 0;
		while (index + 1 < edges.Count)
		{
			CaliperEdge first = edges[index];
			CaliperEdge second = edges[index + 1];
			double width = second.Bias0 - first.Bias0;
			bool polarityOk = (options.EdgePolarity == 3 || first.Polarity0 == options.EdgePolarity)
				&& (options.Edge1Polarity == 3 || second.Polarity0 == options.Edge1Polarity);
			if (polarityOk && width > 0 && width <= Math.Max(1, options.EdgePairWidth))
			{
				CaliperEdge pair = new CaliperEdge
				{
					Point0 = first.Point0,
					Segment0 = first.Segment0,
					Arc0 = first.Arc0,
					Point1 = second.Point0,
					Segment1 = second.Segment0,
					Arc1 = second.Arc0,
					Polarity0 = first.Polarity0,
					Polarity1 = second.Polarity0,
					Bias0 = first.Bias0,
					Bias1 = second.Bias0,
					PairWidth = width,
					Amplitude = Math.Min(first.Amplitude, second.Amplitude),
					Score = Math.Min(first.Score, second.Score),
					Status = 1
				};
				if (options.ContrastPairEnable)
				{
					// ContrastPairEnable 与 ContrastEnable 共用同一组曲线参数（AlgorithmTab.xml:306-350 的 Setter 指向
					// ContrastDrop/X0/X1/XC/Y），特征值取两条边里较小的梯度幅值。
					CaliperScoreCurve curve = options.ContrastCurve
						?? new CaliperScoreCurve { X0 = 0, XC = 255, Y0 = 0, Y1 = 100 };
					pair.Score = Math.Min(pair.Score, curve.Evaluate(pair.Amplitude));
				}
				pairs.Add(pair);
				index += 2;
				continue;
			}
			index++;
		}
		return pairs;
	}

	/// <summary>结果排序（原厂 SortType 0..3，CaliperParam.cs:66-87）。</summary>
	internal static List<CaliperEdge> Sort(List<CaliperEdge> edges, int sortType)
	{
		switch (sortType)
		{
			case 0:
				return edges.OrderByDescending(e => e.Score).ToList();
			case 1:
				return edges.OrderBy(e => e.Score).ToList();
			case 2:
				return edges.OrderBy(e => e.Bias0).ToList();
			case 3:
				return edges.OrderByDescending(e => e.Bias0).ToList();
			default:
				throw new NotSupportedException(
					$"卡尺工具排序方式 {sortType} 不受支持（原厂 0=分数降序、1=分数升序、2=方向正向、3=方向逆向）");
		}
	}

	/// <summary>
	/// 判据：数量范围在 Run 末尾统一判定；这里逐结果判定宽度范围与 Edge0/Edge1 点 X/Y 范围。
	/// 证据：AlgorithmTab.xml:1786-2105（EdgeWidthLimit / Edge0PointX|YLimit / Edge1PointX|YLimit），
	/// 且 Edge1 组只在 EdgeMode=2 可见（:37-124）。
	/// </summary>
	internal static bool PassesLimits(CaliperEdge edge, CaliperOptions options)
	{
		if (!Within(edge.Point0.X, options.Edge0PointXLimitEnable, options.Edge0PointXLimitLow, options.Edge0PointXLimitHigh))
		{
			return false;
		}
		if (!Within(edge.Point0.Y, options.Edge0PointYLimitEnable, options.Edge0PointYLimitLow, options.Edge0PointYLimitHigh))
		{
			return false;
		}
		if (edge.Point1 == null)
		{
			return true;
		}
		if (!Within(edge.Point1.X, options.Edge1PointXLimitEnable, options.Edge1PointXLimitLow, options.Edge1PointXLimitHigh))
		{
			return false;
		}
		if (!Within(edge.Point1.Y, options.Edge1PointYLimitEnable, options.Edge1PointYLimitLow, options.Edge1PointYLimitHigh))
		{
			return false;
		}
		return Within(edge.PairWidth, options.EdgeWidthLimitEnable, options.EdgeWidthLimitLow, options.EdgeWidthLimitHigh);
	}

	private static bool Within(double value, bool enable, double low, double high)
	{
		return !enable || (value >= low && value <= high);
	}

	/// <summary>
	/// 分数：Contrast 曲线作用在梯度幅值上（默认曲线 0→0、255→100，Algorithm.xml:316-378），
	/// Grayscale 开关打开时再与灰度曲线取小。
	/// </summary>
	private static double Score(double amplitude, ImageData image, double x, double y, CaliperOptions options)
	{
		CaliperScoreCurve contrast = options.ContrastCurve ?? new CaliperScoreCurve { X0 = 0, XC = 255, Y0 = 0, Y1 = 100 };
		double score = options.ContrastEnable
			? contrast.Evaluate(amplitude)
			: Math.Clamp(amplitude / GradientScale, 0d, 1d) * 100d;
		if (options.GrayscaleEnable)
		{
			CaliperScoreCurve gray = options.GrayscaleCurve ?? new CaliperScoreCurve { X0 = 0, XC = 255, Y0 = 0, Y1 = 100 };
			score = Math.Min(score, gray.Evaluate(GrayAt(image, x, y)));
		}
		return Math.Clamp(score, 0d, 100d);
	}

	/// <summary>取像素灰度（边缘点取整到最近像素）。</summary>
	private static double GrayAt(ImageData image, double x, double y)
	{
		int column = (int)Math.Round(x, MidpointRounding.AwayFromZero);
		int row = (int)Math.Round(y, MidpointRounding.AwayFromZero);
		if (column < 0 || column >= image.Width || row < 0 || row >= image.Height)
		{
			return 0d;
		}
		GCHandle handle = GCHandle.Alloc(image.ImageBuffer, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject himage, "byte", image.Width, image.Height, handle.AddrOfPinnedObject());
			try
			{
				HOperatorSet.GetGrayval(himage, row, column, out HTuple value);
				try
				{
					return value.Length == 0 ? 0d : value.D;
				}
				finally
				{
					value.Dispose();
				}
			}
			finally
			{
				himage.Dispose();
			}
		}
		finally
		{
			handle.Free();
		}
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
