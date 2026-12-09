using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.EdgeWidthFind;

/// <summary>像素坐标点（X=列、Y=行）。</summary>
public sealed class EdgeWidthPoint
{
	public EdgeWidthPoint(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }

	public double Y { get; }
}

/// <summary>一条边缘在卡尺投影宽度方向上的线段（起点 + 终点 + 角度）。</summary>
public sealed class EdgeWidthLine
{
	public EdgeWidthLine(double startX, double startY, double endX, double endY, double angleDegrees)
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
/// 卡尺矩形（像素坐标）：中心、宽（ROI 宽度轴上的长度）、高（ROI 高度轴上的长度）、角度（宽度轴，顺时针为正）。
/// 原厂 RoiBox 口径：中心/宽高为归一化值，角度为度。
/// </summary>
public sealed class EdgeWidthBox
{
	public EdgeWidthBox(double centerX, double centerY, double width, double height, double angleDegrees)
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
/// 一次间距检测的输入参数（键名与 IMVSEdgeWidthFindModuAlgorithm.xml 完全一致，共 28 项）。
/// 枚举值来自 IMVSEdgeWidthFindModuAlgorithmTab.xml：
/// FindMode 0x1..0x9（:163-223）、SortType 0x0..0x3（:127-158）、FindOrient 0x1..0x2（:400-419）、
/// Edge0/1Polarity 0x1..0x3（:59-113）。
/// </summary>
public sealed class EdgeWidthOptions
{
	/// <summary>边缘对选择方式：1=最宽、2=最窄、3=最强、4=最弱、5=第一对、6=最后一对、7=最接近理想宽度、8=最远离理想宽度、9=全部。</summary>
	public int FindMode { get; set; }

	/// <summary>查找方向：1=从上到下、2=从左到右。</summary>
	public int FindOrient { get; set; }

	/// <summary>最小边缘分数，范围 [0,1.0]（AlgorithmTab:423-440）。</summary>
	public double MinScore { get; set; }

	/// <summary>最大结果数，范围 [1,1000]（AlgorithmTab:115-126）。</summary>
	public int Maximum { get; set; }

	/// <summary>边缘对宽度下限（Algorithm.xml:EdgeWidthLimitLow 默认 0.1）。</summary>
	public double EdgeWidthLimitLow { get; set; }

	/// <summary>边缘对宽度上限（Algorithm.xml:EdgeWidthLimitHigh 默认 99999）。</summary>
	public double EdgeWidthLimitHigh { get; set; }

	/// <summary>宽度判定开关（AlgorithmTab:496-514）。</summary>
	public bool EdgeWidthLimitEnable { get; set; }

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

	public bool NumLimitEnable { get; set; }

	public int NumLimitLow { get; set; }

	public int NumLimitHigh { get; set; }

	/// <summary>边缘 0（第一边）极性：1=黑到白、2=白到黑、3=任意（AlgorithmTab:59-86）。</summary>
	public int Edge0Polarity { get; set; }

	/// <summary>边缘 1（第二边）极性：1=黑到白、2=白到黑、3=任意（AlgorithmTab:87-113）。</summary>
	public int Edge1Polarity { get; set; }

	/// <summary>边缘阈值（对比度/梯度阈值），范围 [0,255]（AlgorithmTab:48-58）。</summary>
	public int ContrastTH { get; set; }

	/// <summary>滤波核半宽，范围 [1,50]（AlgorithmTab:37-47）。</summary>
	public int HalfKernelSize { get; set; }

	/// <summary>工艺参考宽度（AlgorithmTab:367-380，默认 10，范围 [1,10000]；用于最接近/最远离理想宽度）。</summary>
	public int IdeaWidth { get; set; }

	/// <summary>排序方式：0=分数降序、1=分数升序、2=方向正向、3=方向逆向（AlgorithmTab:127-158）。</summary>
	public int SortType { get; set; }
}

/// <summary>一对边缘（edge0 = 搜索方向上前一条边，edge1 = 后一条边）。</summary>
public sealed class EdgeWidthPair
{
	public EdgeWidthPoint Point0 { get; set; }

	public EdgeWidthPoint Point1 { get; set; }

	public EdgeWidthLine Line0 { get; set; }

	public EdgeWidthLine Line1 { get; set; }

	/// <summary>边缘对宽度（沿搜索方向的像素距离）。</summary>
	public double Width { get; set; }

	/// <summary>边缘对分数：两条边分数取小（判据与排序共用）。</summary>
	public double Score { get; set; }

	/// <summary>edge0 极性：1=黑到白、2=白到黑。</summary>
	public int Polarity0 { get; set; }

	/// <summary>edge1 极性：1=黑到白、2=白到黑。</summary>
	public int Polarity1 { get; set; }

	/// <summary>edge0 沿搜索方向的带符号距离。</summary>
	public double Bias0 { get; set; }

	/// <summary>edge1 沿搜索方向的带符号距离。</summary>
	public double Bias1 { get; set; }

	/// <summary>边缘对状态：1=宽度与两点 X/Y 限值全部通过，0=被任一限值剔除。</summary>
	public int Status { get; set; }
}

/// <summary>模块输出。</summary>
public sealed class EdgeWidthOutcome
{
	/// <summary>模块状态：1=存在通过判据的边缘对且数量在范围内，0=否则。</summary>
	public int Status { get; set; }

	public List<EdgeWidthPair> Pairs { get; } = new List<EdgeWidthPair>();

	/// <summary>通过限值判定的边缘对个数。</summary>
	public int ValidCount { get; set; }

	public EdgeWidthBox DetectBox { get; set; }
}

/// <summary>
/// 间距检测（原厂 Measurement/IMVSEdgeWidthFindModu）：一个卡尺剖面取全部边缘 → 相邻两条边缘配成边缘对
/// （edge0 前、edge1 后）→ 按 FindMode 选择、SortType 排序、Maximum 截断 → 宽度与两点 X/Y 限值判定。
///
/// 原生证据（REA，IMVSEdgeWidthFindModu.dll，SHA-256 fe7664426ac05a3d…）：
///   · 导出表：Init @0x18001ee10、LimitJudge @0x18001ef90、Process @0x18001f3b0、
///     ProcessAlg @0x18001f730、ProcessOutput @0x180020030（<c>CIMVSEDgeWidthModu</c>，参数结构
///     <c>_CALIPER_MODU_BUF</c>、输出结构 <c>_CALIPER_MODU_OUTPUT</c>）。
///   · 结果端口：IMVSEdgeWidthFindModu.xml:76-213（EdgeStatus/CaliperEdgeNum/CaliperEdgePairWidth/
///     CaliperEdgeScore/CaliperEdge0|1*/EdgePoint0|1/Line0|1*/Annulus0|1*/Edge Annular Result/ROI）。
///   · 参数：IMVSEdgeWidthFindModuAlgorithm.xml 28 项默认值；枚举与取值范围见 AlgorithmTab（见各属性注释）。
///   · 边缘测量口径与同族卡尺一致（tools/SunEyeVision.Tool.CaliperEdge/CaliperEdgeAlgorithm.cs:152-174：
///     gen_measure_rectangle2 + measure_pos(all)，分数＝|幅度|/255，极性＝梯度符号，Bias＝带符号距离）。
///
/// 未取证项（已登记差异）：
///   · FindMode 的 7/8（Nearest/Farthest）按「与 IdeaWidth 的差最小/最大」实现；
///     AlgorithmTab:207-217 的 DisplayName 为 Best/Worst Rectangularity（疑为本地化键复用），
///     语义待原生 ProcessAlg 逐行核对。
///   · 边缘对分数取两条边分数较小者；原厂按单边还是双边合成未取证。
///   · EdgeStatus 逐元素值域取 1=通过 / 0=被限值剔除（同族卡尺工具口径）。
///   · 环形/扇区 ROI（RoiType=SectorRing/Sector）的径向卡尺与 Annulus 结果语义未取证，执行时显式拒绝。
/// </summary>
public static class EdgeWidthFindAlgorithm
{
	/// <summary>分数归一化分母：8 位灰度梯度幅值上限。</summary>
	private const double ScoreScale = 255.0;

	/// <summary>
	/// 执行间距检测。<paramref name="blindAreas"/> 为屏蔽区多边形（归一化顶点 × 图像宽高后的像素坐标），
	/// 落在屏蔽区内的边缘点不参与配对。
	/// </summary>
	public static EdgeWidthOutcome Run(ImageData image, EdgeWidthBox box, List<(float[] Xs, float[] Ys)> blindAreas,
		EdgeWidthOptions options)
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
				$"间距检测检测区域无效：宽 {box.Width}、高 {box.Height}（原厂 ROI 为矩形，宽高必须为正）");
		}
		if (options.Edge0Polarity != 1 && options.Edge0Polarity != 2 && options.Edge0Polarity != 3)
		{
			throw new NotSupportedException(
				$"间距检测 Edge0 极性 {options.Edge0Polarity} 不受支持（原厂 1=黑到白、2=白到黑、3=任意）");
		}
		if (options.Edge1Polarity != 1 && options.Edge1Polarity != 2 && options.Edge1Polarity != 3)
		{
			throw new NotSupportedException(
				$"间距检测 Edge1 极性 {options.Edge1Polarity} 不受支持（原厂 1=黑到白、2=白到黑、3=任意）");
		}
		if (options.FindMode < 1 || options.FindMode > 9)
		{
			throw new NotSupportedException(
				$"间距检测边缘对选择方式 {options.FindMode} 不受支持（原厂 1..9）");
		}
		if (options.FindOrient != 1 && options.FindOrient != 2)
		{
			throw new NotSupportedException(
				$"间距检测查找方向 {options.FindOrient} 不受支持（原厂 1=从上到下、2=从左到右）");
		}

		EdgeWidthOutcome outcome = new EdgeWidthOutcome { DetectBox = box };

		bool scanAlongHeight = options.FindOrient == 1;
		double scanAngle = scanAlongHeight ? box.AngleDegrees + 90d : box.AngleDegrees;
		double profileHalf = (scanAlongHeight ? box.Height : box.Width) / 2d;
		double projectionHalf = (scanAlongHeight ? box.Width : box.Height) / 2d;

		Measurement measured = Measure(image, box, options, scanAngle, profileHalf, projectionHalf, blindAreas);
		List<EdgeWidthPair> pairs = Pair(measured, options);
		List<EdgeWidthPair> picked = Pick(pairs, options);
		picked = Sort(picked, options.SortType);

		int maximum = options.Maximum <= 0 ? 1 : options.Maximum;
		if (picked.Count > maximum)
		{
			picked.RemoveRange(maximum, picked.Count - maximum);
		}

		int valid = 0;
		foreach (EdgeWidthPair pair in picked)
		{
			pair.Status = JudgePair(pair, options) ? 1 : 0;
			if (pair.Status == 1)
			{
				valid++;
			}
			outcome.Pairs.Add(pair);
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

	/// <summary>单条卡尺边缘候选（沿搜索方向的带符号距离 Bias）。</summary>
	private readonly struct Candidate
	{
		public Candidate(double x, double y, double bias, double score, int polarity)
		{
			X = x;
			Y = y;
			Bias = bias;
			Score = score;
			Polarity = polarity;
		}

		public double X { get; }

		public double Y { get; }

		public double Bias { get; }

		public double Score { get; }

		public int Polarity { get; }
	}

	/// <summary>一次剖面测量结果：按 Bias 升序的边缘候选 + 投影方向几何（用于生成边缘线段）。</summary>
	private sealed class Measurement
	{
		public List<Candidate> Candidates = new List<Candidate>();

		public double PerpX;

		public double PerpY;

		public double PerpHalf;

		public double PerpAngle;
	}

	/// <summary>在一个卡尺矩形里取全部边缘，按 MinScore 与屏蔽区过滤。</summary>
	private static Measurement Measure(ImageData image, EdgeWidthBox box, EdgeWidthOptions options,
		double scanAngle, double profileHalf, double projectionHalf, List<(float[] Xs, float[] Ys)> blindAreas)
	{
		double threshold = Math.Clamp(options.ContrastTH, 1, 255);
		double sigma = Math.Clamp(Math.Max(0.4, options.HalfKernelSize), 0.4,
			Math.Max(0.4, (2d * profileHalf - 1) / 6d));
		// 与同族卡尺同一方向口径：剖面沿测量矩形 phi、长度＝2*length1；phi = -(角度)（图像坐标顺时针为正，HALCON 取负）。
		double phi = -scanAngle * Math.PI / 180d;
		double radians = scanAngle * Math.PI / 180d;
		double minScore = Math.Clamp(options.MinScore, 0d, 1d);

		Measurement measured = new Measurement
		{
			PerpX = -Math.Sin(radians),
			PerpY = Math.Cos(radians),
			PerpHalf = projectionHalf,
			PerpAngle = NormalizeAngle(scanAngle + 90d)
		};
		HObject himage = ToHImage(image);
		try
		{
			HOperatorSet.GenMeasureRectangle2(box.CenterY, box.CenterX, phi,
				Math.Max(0.5, profileHalf), Math.Max(0.5, projectionHalf),
				image.Width, image.Height, "bilinear", out HTuple measure);
			try
			{
				HOperatorSet.MeasurePos(himage, measure, sigma, threshold, "all", "all",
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
						double score = Math.Clamp(Math.Abs(amplitudeArray[at]) / ScoreScale, 0d, 1d);
						if (score < minScore)
						{
							continue;
						}
						double pointX = columnArray[at];
						double pointY = rowArray[at];
						if (InBlindArea(pointX, pointY, blindAreas))
						{
							continue;
						}
						measured.Candidates.Add(new Candidate(pointX, pointY, distanceArray[at], score,
							amplitudeArray[at] >= 0 ? 1 : 2));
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

		measured.Candidates.Sort((left, right) => left.Bias.CompareTo(right.Bias));
		return measured;
	}

	/// <summary>
	/// 相邻两条边缘配对：edge0 匹配 Edge0Polarity、edge1 匹配 Edge1Polarity 且 Bias 更大（搜索方向后方）。
	/// 配对口径（原厂 ProcessAlg 0x18001f730 未逐行核对，按卡尺剖面「相邻两跳变」实现）。
	/// </summary>
	private static List<EdgeWidthPair> Pair(Measurement measured, EdgeWidthOptions options)
	{
		List<EdgeWidthPair> pairs = new List<EdgeWidthPair>();
		List<Candidate> candidates = measured.Candidates;
		for (int i = 0; i + 1 < candidates.Count; i++)
		{
			Candidate first = candidates[i];
			Candidate second = candidates[i + 1];
			if (!MatchPolarity(first.Polarity, options.Edge0Polarity) || !MatchPolarity(second.Polarity, options.Edge1Polarity))
			{
				continue;
			}
			pairs.Add(new EdgeWidthPair
			{
				Point0 = new EdgeWidthPoint(first.X, first.Y),
				Point1 = new EdgeWidthPoint(second.X, second.Y),
				Line0 = BuildLine(first, measured),
				Line1 = BuildLine(second, measured),
				Width = Math.Abs(second.Bias - first.Bias),
				Score = Math.Min(first.Score, second.Score),
				Polarity0 = first.Polarity,
				Polarity1 = second.Polarity,
				Bias0 = first.Bias,
				Bias1 = second.Bias
			});
		}
		return pairs;
	}

	private static EdgeWidthLine BuildLine(Candidate candidate, Measurement measured)
	{
		return new EdgeWidthLine(
			candidate.X - measured.PerpX * measured.PerpHalf,
			candidate.Y - measured.PerpY * measured.PerpHalf,
			candidate.X + measured.PerpX * measured.PerpHalf,
			candidate.Y + measured.PerpY * measured.PerpHalf,
			measured.PerpAngle);
	}

	private static bool MatchPolarity(int edgePolarity, int required)
	{
		return required == 3 || edgePolarity == required;
	}

	/// <summary>
	/// 边缘对选择（原厂 FindMode 1..9）：1 最宽、2 最窄、3 最强（分数最高）、4 最弱（分数最低）、
	/// 5 第一对（Bias 最小）、6 最后一对（Bias 最大）、7 与 IdealWidth 最接近、8 与 IdealWidth 最远、9 全部。
	/// </summary>
	internal static List<EdgeWidthPair> Pick(List<EdgeWidthPair> pairs, EdgeWidthOptions options)
	{
		if (pairs.Count == 0)
		{
			return new List<EdgeWidthPair>();
		}
		switch (options.FindMode)
		{
			case 1:
				return new List<EdgeWidthPair> { Best(pairs, pair => pair.Width, true) };
			case 2:
				return new List<EdgeWidthPair> { Best(pairs, pair => pair.Width, false) };
			case 3:
				return new List<EdgeWidthPair> { Best(pairs, pair => pair.Score, true) };
			case 4:
				return new List<EdgeWidthPair> { Best(pairs, pair => pair.Score, false) };
			case 5:
				return new List<EdgeWidthPair> { Best(pairs, pair => pair.Bias0, false) };
			case 6:
				return new List<EdgeWidthPair> { Best(pairs, pair => pair.Bias0, true) };
			case 7:
				return new List<EdgeWidthPair> { Best(pairs, pair => Math.Abs(pair.Width - options.IdeaWidth), false) };
			case 8:
				return new List<EdgeWidthPair> { Best(pairs, pair => Math.Abs(pair.Width - options.IdeaWidth), true) };
			default:
				return new List<EdgeWidthPair>(pairs);
		}
	}

	private static EdgeWidthPair Best(List<EdgeWidthPair> pairs, Func<EdgeWidthPair, double> selector, bool maximum)
	{
		EdgeWidthPair best = pairs[0];
		double bestValue = selector(best);
		foreach (EdgeWidthPair pair in pairs)
		{
			double value = selector(pair);
			if (maximum ? value > bestValue : value < bestValue)
			{
				best = pair;
				bestValue = value;
			}
		}
		return best;
	}

	/// <summary>结果排序（原厂 SortType 0..3）：0 分数降序、1 分数升序、2 方向正向（Bias 升序）、3 方向逆向。</summary>
	internal static List<EdgeWidthPair> Sort(List<EdgeWidthPair> pairs, int sortType)
	{
		switch (sortType)
		{
			case 0:
				return pairs.OrderByDescending(pair => pair.Score).ToList();
			case 1:
				return pairs.OrderBy(pair => pair.Score).ToList();
			case 2:
				return pairs.OrderBy(pair => pair.Bias0).ToList();
			case 3:
				return pairs.OrderByDescending(pair => pair.Bias0).ToList();
			default:
				throw new NotSupportedException(
					$"间距检测排序方式 {sortType} 不受支持（原厂 0=分数降序、1=分数升序、2=方向正向、3=方向逆向）");
		}
	}

	/// <summary>单对判据：宽度区间 + edge0/edge1 两点 X/Y 区间，任一启用项越界即 0。</summary>
	internal static bool JudgePair(EdgeWidthPair pair, EdgeWidthOptions options)
	{
		if (options.EdgeWidthLimitEnable
			&& (pair.Width < options.EdgeWidthLimitLow || pair.Width > options.EdgeWidthLimitHigh))
		{
			return false;
		}
		if (options.Edge0PointXLimitEnable
			&& (pair.Point0.X < options.Edge0PointXLimitLow || pair.Point0.X > options.Edge0PointXLimitHigh))
		{
			return false;
		}
		if (options.Edge0PointYLimitEnable
			&& (pair.Point0.Y < options.Edge0PointYLimitLow || pair.Point0.Y > options.Edge0PointYLimitHigh))
		{
			return false;
		}
		if (options.Edge1PointXLimitEnable
			&& (pair.Point1.X < options.Edge1PointXLimitLow || pair.Point1.X > options.Edge1PointXLimitHigh))
		{
			return false;
		}
		if (options.Edge1PointYLimitEnable
			&& (pair.Point1.Y < options.Edge1PointYLimitLow || pair.Point1.Y > options.Edge1PointYLimitHigh))
		{
			return false;
		}
		return true;
	}

	/// <summary>点是否落在任一屏蔽区多边形内（射线法，顶点为像素坐标）。</summary>
	internal static bool InBlindArea(double x, double y, List<(float[] Xs, float[] Ys)> blindAreas)
	{
		if (blindAreas == null || blindAreas.Count == 0)
		{
			return false;
		}
		foreach ((float[] xs, float[] ys) in blindAreas)
		{
			int count = Math.Min(xs?.Length ?? 0, ys?.Length ?? 0);
			if (count < 3)
			{
				continue;
			}
			bool inside = false;
			for (int i = 0, j = count - 1; i < count; j = i++)
			{
				if ((ys[i] > y) != (ys[j] > y) && x < (xs[j] - xs[i]) * (y - ys[i]) / (ys[j] - ys[i]) + xs[i])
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

	/// <summary>把 8 位输入图像转成 HALCON 图像（byte 单通道，同族卡尺工具口径）。</summary>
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

	/// <summary>角度归一到 (-180,180]。</summary>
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
