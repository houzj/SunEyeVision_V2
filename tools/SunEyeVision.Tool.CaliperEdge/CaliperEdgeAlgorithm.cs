using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.CaliperEdge;

/// <summary>像素坐标点（X=列、Y=行）。</summary>
public sealed class CaliperEdgePoint
{
	public CaliperEdgePoint(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }

	public double Y { get; }
}

/// <summary>一条检测到的边缘在卡尺投影宽度方向上的线段（起点 + 终点）。</summary>
public sealed class CaliperEdgeLine
{
	public CaliperEdgeLine(double startX, double startY, double endX, double endY, double angleDegrees)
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

/// <summary>
/// 卡尺几何（像素坐标）：中心、宽（ROI 宽度轴上的长度）、高（ROI 高度轴上的长度）、角度（宽度轴，顺时针为正）。
/// 原厂 RoiBox 口径：中心/宽高为归一化值，角度为度（framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/RoiBox.cs:14-24）。
/// </summary>
public sealed class CaliperEdgeBox
{
	public CaliperEdgeBox(double centerX, double centerY, double width, double height, double angleDegrees)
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

/// <summary>一次卡尺测边的输入参数（键名与 IMVSCaliperEdgeModuAlgorithm.xml 声明一致）。</summary>
public sealed class CaliperEdgeOptions
{
	/// <summary>边缘选择方式：1=按强度 Best、2=从前往后 First、3=从后往前 Last、4=所有 All
	/// （CaliperEdgeParam.cs:32-51，AlgorithmTab 枚举值 0x1..0x4）。</summary>
	public int FindMode { get; set; }

	/// <summary>边缘极性：1=黑到白、2=白到黑、3=两者（CaliperEdgeParam.cs:13-27）。</summary>
	public int EdgePolarity { get; set; }

	/// <summary>最大结果数，范围 [1,1000]（AlgorithmTab.xml:137-146）。</summary>
	public int Maximum { get; set; }

	/// <summary>排序方式：0=分数降序、1=分数升序、2=方向正向、3=方向逆向（CaliperEdgeParam.cs:55-72）。</summary>
	public int SortType { get; set; }

	/// <summary>查找方向：1=从上到下、2=从左到右（CaliperEdgeParam.cs:78-86）。</summary>
	public int FindOrient { get; set; }

	/// <summary>最小边缘分数，范围 [0,1.0]（AlgorithmTab.xml:226-234）。</summary>
	public double MinScore { get; set; }

	/// <summary>边缘阈值（对比度/梯度阈值），范围 [0,255]（CaliperEdgeParam.cs:154-156）。</summary>
	public int ContrastTH { get; set; }

	/// <summary>滤波核半宽，范围 [1,50]（CaliperEdgeParam.cs:139-141）。</summary>
	public int HalfKernelSize { get; set; }

	public bool NumLimitEnable { get; set; }

	public int NumLimitLow { get; set; }

	public int NumLimitHigh { get; set; }

	public bool EdgePointXLimitEnable { get; set; }

	public double EdgePointXLimitLow { get; set; }

	public double EdgePointXLimitHigh { get; set; }

	public bool EdgePointYLimitEnable { get; set; }

	public double EdgePointYLimitLow { get; set; }

	public double EdgePointYLimitHigh { get; set; }
}

/// <summary>一条卡尺边缘结果。</summary>
public sealed class CaliperEdgeEdge
{
	public CaliperEdgePoint Point { get; set; }

	public CaliperEdgeLine Line { get; set; }

	/// <summary>边缘分数（0..1，梯度幅值按 255 归一化）。</summary>
	public double Score { get; set; }

	/// <summary>边缘极性：1=黑到白、2=白到黑。</summary>
	public int Polarity { get; set; }

	/// <summary>边缘位置（沿搜索方向的带符号距离，像素）。</summary>
	public double Bias { get; set; }

	/// <summary>边缘状态：1=通过 X/Y 限值判定，0=被限值剔除。</summary>
	public int Status { get; set; }
}

/// <summary>模块输出。</summary>
public sealed class CaliperEdgeOutcome
{
	/// <summary>模块状态：1=成功、0=失败。</summary>
	public int Status { get; set; }

	public List<CaliperEdgeEdge> Edges { get; } = new List<CaliperEdgeEdge>();

	/// <summary>参与数量判定/结果的边缘个数（X/Y 限值剔除后）。</summary>
	public int ValidCount { get; set; }
}

/// <summary>
/// 卡尺测边（原厂 Location/IMVSCaliperEdgeModu）。
///
/// 托管反编译证据根：artifacts/decompile/Location-CaliperEdge/IMVSCaliperEdgeModuCs/（ilspycmd 生成，下文行号均指该目录）。
/// 参数语义证据：
///   · 默认值：IMVSCaliperEdgeModuAlgorithm.xml 的 ParamItem/DefaultValue（见交付报告对照表）。
///   · 枚举值：托管参数类 CaliperEdgeParam.cs:13-86（EdgePolarity 1/2/3、FindMode 1..4、SortType 0..3、FindOrient 1/2）。
///   · 显隐条件：IMVSCaliperEdgeModuAlgorithmTab.xml:87-130 —— FindMode=All(0x4) 才触发 Maximum / SortType 可见。
///   · 边缘阈值/滤波核/最大结果数语义：MVD 算法 SDK 文档「卡尺工具（Caliper）」运行参数表
///     （MVDAlgorithmSDK/Documentations 算子SDK 开发指南 V4.4.1：ContrastTH=边缘阈值、HalfKernelSize=滤波核半宽、
///     Maximum=最大结果数 [1,1000]、EdgePolarity 黑到白/白到黑/两种）。
///
/// 实现口径（HALCON 适配，非原厂算子移植）：
///   · 单个测量矩形 <c>gen_measure_rectangle2</c>：剖面沿 FindOrient 指定的 ROI 轴，长度＝该轴边长；
///     投影宽度＝另一轴边长；`measure_pos` 一次取该剖面全部边缘。
///   · 分数＝梯度幅值/255（MinScore 声明范围 [0,1]），极性＝梯度符号（正=黑到白）。
///   · Bias＝HALCON 返回的沿剖面带符号距离。
///   · 每条边缘在投影宽度方向生成一条线段（LineStartPoint/LineEndPoint/LineAngle）。
///
/// 未取证项（见交付报告）：
///   · EdgeStatus 逐元素值域（本方取 1=通过限值 / 0=被 X/Y 限值剔除）。
///   · 数量判定失败时原厂 ModuStatus 的取值传播顺序（本方取「无限值内边缘或数量越界即 0」）。
/// </summary>
public static class CaliperEdgeAlgorithm
{
	/// <summary>原件使用的 π 常量（同族几何与卡尺工具一致）。</summary>
	private const double Pi = 3.1415925;

	/// <summary>分数归一化分母：8 位灰度梯度幅值上限。</summary>
	private const double ScoreScale = 255.0;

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
				$"卡尺测边只支持黑白 8 位（Mono8）输入，当前像素格式 {image.DetailedPixelFormat}；请先转换为 Mono8。");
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
	/// 执行卡尺测边：一个测量矩形取全部边缘 → 分数/极性/偏差 → 选择/排序/上限 → X/Y 限值 → 数量判定。
	/// 输入缺失、参数越界直接报错，不静默返回空结果冒充成功。
	/// </summary>
	public static CaliperEdgeOutcome Run(ImageData image, CaliperEdgeBox box, CaliperEdgeOptions options)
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
			throw new InvalidOperationException(
				$"卡尺测边检测区域无效：宽 {box.Width}、高 {box.Height}（原厂 ROI 为矩形或全屏，宽高必须为正）");
		}
		if (options.EdgePolarity != 1 && options.EdgePolarity != 2 && options.EdgePolarity != 3)
		{
			throw new NotSupportedException(
				$"卡尺测边边缘极性 {options.EdgePolarity} 不受支持（原厂 1=黑到白、2=白到黑、3=两者）");
		}
		if (options.FindMode != 1 && options.FindMode != 2 && options.FindMode != 3 && options.FindMode != 4)
		{
			throw new NotSupportedException(
				$"卡尺测边边缘选择方式 {options.FindMode} 不受支持（原厂 1=按强度、2=从前往后、3=从后往前、4=所有）");
		}
		if (options.FindOrient != 1 && options.FindOrient != 2)
		{
			throw new NotSupportedException(
				$"卡尺测边查找方向 {options.FindOrient} 不受支持（原厂 1=从上到下、2=从左到右）");
		}

		bool scanAlongHeight = options.FindOrient == 1;
		double scanAngle = scanAlongHeight ? box.AngleDegrees + 90d : box.AngleDegrees;
		double profileHalf = (scanAlongHeight ? box.Height : box.Width) / 2d;
		double projectionHalf = (scanAlongHeight ? box.Width : box.Height) / 2d;

		List<CaliperEdgeEdge> raw = Measure(image, box, options, scanAngle, profileHalf, projectionHalf);
		double minScore = Math.Clamp(options.MinScore, 0d, 1d);
		List<CaliperEdgeEdge> filtered = raw.Where(e => e.Score >= minScore).ToList();

		List<CaliperEdgeEdge> picked = Pick(filtered, options);
		picked = Sort(picked, options.SortType);
		int maximum = options.Maximum <= 0 ? 1 : options.Maximum;
		if (picked.Count > maximum)
		{
			picked.RemoveRange(maximum, picked.Count - maximum);
		}

		CaliperEdgeOutcome outcome = new CaliperEdgeOutcome();
		int valid = 0;
		foreach (CaliperEdgeEdge edge in picked)
		{
			bool insideX = !options.EdgePointXLimitEnable
				|| (edge.Point.X >= options.EdgePointXLimitLow && edge.Point.X <= options.EdgePointXLimitHigh);
			bool insideY = !options.EdgePointYLimitEnable
				|| (edge.Point.Y >= options.EdgePointYLimitLow && edge.Point.Y <= options.EdgePointYLimitHigh);
			edge.Status = insideX && insideY ? 1 : 0;
			if (edge.Status == 1)
			{
				valid++;
			}
			outcome.Edges.Add(edge);
		}
		outcome.ValidCount = valid;

		bool pass = valid > 0;
		if (pass && options.NumLimitEnable)
		{
			pass = valid >= options.NumLimitLow && valid <= options.NumLimitHigh;
		}
		outcome.Status = pass ? 1 : 0;
		return outcome;
	}

	/// <summary>在一个测量矩形里取全部边缘（剖面方向＝扫描方向，投影宽度＝垂直方向）。</summary>
	private static List<CaliperEdgeEdge> Measure(ImageData image, CaliperEdgeBox box, CaliperEdgeOptions options,
		double scanAngle, double profileHalf, double projectionHalf)
	{
		string transition = options.EdgePolarity switch
		{
			1 => "positive",
			2 => "negative",
			_ => "all"
		};
		double threshold = Math.Clamp(options.ContrastTH, 1, 255);
		double sigma = Math.Clamp(Math.Max(0.4, options.HalfKernelSize), 0.4,
			Math.Max(0.4, (2d * profileHalf - 1) / 6d));
		// 与直线查找同一方向口径：剖面沿测量矩形 phi、长度＝2*length1；phi = -(角度)（图像坐标顺时针为正，HALCON 取负）。
		double phi = -scanAngle * Math.PI / 180d;
		double radians = scanAngle * Math.PI / 180d;
		double perpX = -Math.Sin(radians);
		double perpY = Math.Cos(radians);
		double perpAngle = NormalizeAngle(scanAngle + 90d);

		List<CaliperEdgeEdge> edges = new List<CaliperEdgeEdge>();
		HObject himage = ToHImage(image);
		try
		{
			HOperatorSet.GenMeasureRectangle2(box.CenterY, box.CenterX, phi,
				Math.Max(0.5, profileHalf), Math.Max(0.5, projectionHalf),
				image.Width, image.Height, "bilinear", out HTuple measure);
			try
			{
				HOperatorSet.MeasurePos(himage, measure, sigma, threshold, transition, "all",
					out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple distances);
				try
				{
					int count = rows.Length;
					double[] rowArray = rows.DArr;
					double[] columnArray = columns.DArr;
					double[] amplitudeArray = amplitudes.DArr;
					double[] distanceArray = distances.DArr;
					for (int at = 0; at < count; at++)
					{
						double pointX = columnArray[at];
						double pointY = rowArray[at];
						double amplitude = amplitudeArray[at];
						edges.Add(new CaliperEdgeEdge
						{
							Point = new CaliperEdgePoint(pointX, pointY),
							Line = new CaliperEdgeLine(
								pointX - perpX * projectionHalf,
								pointY - perpY * projectionHalf,
								pointX + perpX * projectionHalf,
								pointY + perpY * projectionHalf,
								perpAngle),
							Score = Math.Clamp(Math.Abs(amplitude) / ScoreScale, 0d, 1d),
							Polarity = amplitude >= 0 ? 1 : 2,
							Bias = distanceArray[at],
							Status = 1
						});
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
		return edges;
	}

	/// <summary>
	/// 边缘选择（原厂 FindMode）：1=按强度取最强者、2=从前往后取第一条、3=从后往前取最后一条、4=全部。
	/// 「前往后」以搜索方向的带符号距离（Bias）为准：起点在负方向。
	/// </summary>
	internal static List<CaliperEdgeEdge> Pick(List<CaliperEdgeEdge> edges, CaliperEdgeOptions options)
	{
		if (edges.Count == 0)
		{
			return new List<CaliperEdgeEdge>();
		}
		switch (options.FindMode)
		{
			case 1:
			{
				CaliperEdgeEdge best = edges[0];
				foreach (CaliperEdgeEdge edge in edges)
				{
					if (edge.Score > best.Score)
					{
						best = edge;
					}
				}
				return new List<CaliperEdgeEdge> { best };
			}
			case 2:
			{
				CaliperEdgeEdge first = edges[0];
				foreach (CaliperEdgeEdge edge in edges)
				{
					if (edge.Bias < first.Bias)
					{
						first = edge;
					}
				}
				return new List<CaliperEdgeEdge> { first };
			}
			case 3:
			{
				CaliperEdgeEdge last = edges[0];
				foreach (CaliperEdgeEdge edge in edges)
				{
					if (edge.Bias > last.Bias)
					{
						last = edge;
					}
				}
				return new List<CaliperEdgeEdge> { last };
			}
			default:
				return new List<CaliperEdgeEdge>(edges);
		}
	}

	/// <summary>结果排序（原厂 SortType 0..3，见 CaliperEdgeParam.cs:55-72）。</summary>
	internal static List<CaliperEdgeEdge> Sort(List<CaliperEdgeEdge> edges, int sortType)
	{
		switch (sortType)
		{
			case 0:
				return edges.OrderByDescending(e => e.Score).ToList();
			case 1:
				return edges.OrderBy(e => e.Score).ToList();
			case 2:
				return edges.OrderBy(e => e.Bias).ToList();
			case 3:
				return edges.OrderByDescending(e => e.Bias).ToList();
			default:
				throw new NotSupportedException(
					$"卡尺测边排序方式 {sortType} 不受支持（原厂 0=分数降序、1=分数升序、2=方向正向、3=方向逆向）");
		}
	}

	/// <summary>角度归一到 (-180,180]（同族几何工具口径）。</summary>
	private static double NormalizeAngle(double angleDegrees)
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
