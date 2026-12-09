using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.EdgeFlawInsp;

/// <summary>
/// 参数快照（一次执行内不变，键与原厂 IMVSEdgeFlawInspModuAlgorithm.xml 一致）。
/// 默认值见该文件：MaxFlawNum=128:2-4、CaliperHeight=50:5-7、CaliperWidth=5:8-10、
/// EdgeStrength=25:11-13、LenThresh=2:14-16、OffsetThresh=50:17-19、EdgePointFindMode=1:20-22、
/// GrayTrackEnable=False:28-30、OffsetEnable=True:37-39、CrackEnable=True:40-42、GradEnable=False:43-45、
/// GradLen=2:48-50、GradThresh=3:51-53、GrayTrackDistol=0:55-58。
/// </summary>
internal sealed class EdgeFlawInspOptions
{
	public int MaxFlawNum = 128;

	public int CaliperHeight = 50;

	public int CaliperWidth = 5;

	public int EdgeStrength = 25;

	public int LenThresh = 2;

	public int OffsetThresh = 50;

	public int EdgePointFindMode = 1;

	public int EdgePointPolarity = 3;

	public int HalfKernelSize = 1;

	public bool OffsetEnable = true;

	public bool CrackEnable = true;

	public bool GradEnable;

	public int GradLen = 2;

	public int GradThresh = 3;

	public bool GrayTrackEnable;

	public int GrayTrackDistol;
}

/// <summary>单个卡尺的求边结果（失败时坐标置为卡尺中心点，与原厂「卡尺中心点作为边缘点」口径一致）。</summary>
internal readonly struct EdgeFlawHit
{
	public EdgeFlawHit(int caliperIndex, double x, double y, double deviation, bool found, double[] gray = null)
	{
		CaliperIndex = caliperIndex;
		X = x;
		Y = y;
		Deviation = deviation;
		Found = found;
		Gray = gray;
	}

	public int CaliperIndex { get; }

	public double X { get; }

	public double Y { get; }

	/// <summary>相对训练参考边缘点的带符号法向偏差（像素，轨迹法向为正）。</summary>
	public double Deviation { get; }

	public bool Found { get; }

	/// <summary>边缘两侧灰度采样：[0]=-1px [1]=-2px [2]=+1px [3]=+2px（轨迹法向）。</summary>
	public double[] Gray { get; }
}

/// <summary>
/// 边缘灰度采样（原厂「灰度辅助检测」的平均灰度/灰度邻域信息）：
/// 沿轨迹法向在边缘点 ±1、±2 像素处双线性取灰度，顺序固定为
/// [0]=-1px [1]=-2px [2]=+1px [3]=+2px（与训练模型 <c>ReferenceGray</c> 同序）。
/// </summary>
internal static class EdgeFlawGraySampler
{
	public static double[] Sample(HObject image, int width, int height, double x, double y,
		double normalX, double normalY)
	{
		double[] samples = new double[4];
		double[] offsets = { -1d, -2d, 1d, 2d };
		for (int at = 0; at < 4; at++)
		{
			double px = Math.Clamp(x + normalX * offsets[at], 0d, width - 1d);
			double py = Math.Clamp(y + normalY * offsets[at], 0d, height - 1d);
			HOperatorSet.GetGrayval(image, (int)Math.Round(py, MidpointRounding.AwayFromZero),
				(int)Math.Round(px, MidpointRounding.AwayFromZero), out HTuple value);
			using (value)
			{
				samples[at] = value.D;
			}
		}
		return samples;
	}
}

/// <summary>一段缺陷（连续卡尺聚合）。</summary>
internal sealed class EdgeFlawRun
{
	public int CaliperStart;

	public int CaliperEnd;

	public int DefectType;

	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double AngleDeg;

	public double Length;
}

internal sealed class EdgeFlawInspResultData
{
	public List<EdgeFlawCaliper> Calipers = new List<EdgeFlawCaliper>();

	public List<EdgeFlawHit> Edges = new List<EdgeFlawHit>();

	public List<int> EdgeStatus = new List<int>();

	public List<EdgeFlawRun> Flaws = new List<EdgeFlawRun>();
}

/// <summary>
/// 边缘模型缺陷检测（原厂 DefectDetection/IMVSEdgeFlawInspModu）。
///
/// 端口与参数见原厂包 IMVSEdgeFlawInspModu.xml / ...Algorithm.xml；本工具只消费 InputImage 与
/// Position Correction Info（xml:26-58），检测几何全部来自训练模型（无 InputROI/InputMask）。
///
/// 判据依据：
/// <list type="bullet">
/// <item>OffsetEnable=位置缺陷使能、OffsetThresh=位置偏移阈值（范围 [1,10000]）：IMVSEdgeFlawInspModuCs.xml:85-94。</item>
/// <item>CrackEnable=断裂缺陷使能、LenThresh=缺陷长度阈值（范围 [1,10000]）：Cs.xml:80-99。</item>
/// <item>GradEnable=阶梯缺陷使能、GradLen=最小阶梯长度、GradThresh=阶梯偏离高度（范围均 [1,10000]）：Cs.xml:100-114。</item>
/// <item>缺陷类型 6 边缘位置偏移 / 7 边缘凸起或凹坑 / 8 边缘断裂 / 9 边缘阶梯差：
/// MVD_AlgoParamDefine.h:369-377（_MVD_EDGEINSP_SINGLE_EDGE_FLAW_TYPE__）。本工具只产生 6/8/9，
/// 7 在原厂参数里没有对应开关，不产生。</item>
/// <item>EdgePointFindMode 1 最强 / 2 第一条 / 3 最后一条：Cs.xml:20-38；
/// EdgePointPolarity 1 黑到白 / 2 白到黑 / 3 任意：Cs.xml:45-64。</item>
/// </list>
///
/// 灰度辅助检测与追踪容忍（证据：defect-probe 探针 + VM 用户手册 13.5.4）：
/// <list type="bullet">
/// <item>GrayTrackEnable：按模型边缘灰度信息给卡尺输出的候选边评分，平均灰度与灰度邻域各占 0.5，
/// 后续候选权重依次递减 20%，取最高分（见 <see cref="PickByGrayTrack"/>）。</item>
/// <item>GrayTrackDistol：距离阈值，0=不修正；&gt;0 时把偏离邻域趋势超过该值的孤立干扰点拉回趋势
/// （见 <see cref="CorrectInterferencePoints"/>）。</item>
/// </list>
/// </summary>
internal static class EdgeFlawInspAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	private const int DefectTypeOffset = 6;

	private const int DefectTypeCrack = 8;

	private const int DefectTypeGrad = 9;

	public static EdgeFlawInspResultData Run(ImageData image, EdgeFlawInspModel model, EdgeFlawInspOptions options)
	{
		if (image?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException(
				$"边缘模型缺陷检测当前只迁移了 Mono8 输入（输入像素格式 {image.DetailedPixelFormat}）");
		}
		if (model == null)
		{
			throw new InvalidOperationException("边缘模型缺陷检测没有模型：请先在训练页创建边缘模型");
		}
		if (model.Calipers.Count == 0)
		{
			throw new InvalidOperationException("边缘模型缺陷检测的模型卡尺为空：训练轨迹为空或训练未生成卡尺");
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}

		double caliperWidth = Math.Clamp(options.CaliperWidth, 1, 500);
		double caliperHeight = Math.Clamp(options.CaliperHeight, 3, 1500);
		// CaliperBox 输出的是本次执行实际使用的卡尺几何：中心/角度取训练模型，宽高取运行时参数。
		List<EdgeFlawCaliper> runtimeCalipers = new List<EdgeFlawCaliper>(model.Calipers.Count);
		foreach (EdgeFlawCaliper reference in model.Calipers)
		{
			runtimeCalipers.Add(new EdgeFlawCaliper
			{
				CenterX = reference.CenterX,
				CenterY = reference.CenterY,
				AngleDeg = reference.AngleDeg,
				Width = caliperWidth,
				Height = caliperHeight,
				ReferenceX = reference.ReferenceX,
				ReferenceY = reference.ReferenceY,
				ReferenceStatus = reference.ReferenceStatus,
				ReferenceGray = (double[])reference.ReferenceGray.Clone(),
				HasReferenceGray = reference.HasReferenceGray
			});
		}

		HObject gray = ToHImage(image);
		List<EdgeFlawHit> edges = new List<EdgeFlawHit>(runtimeCalipers.Count);
		try
		{
			for (int index = 0; index < runtimeCalipers.Count; index++)
			{
				edges.Add(MeasureCaliper(gray, image.Width, image.Height, runtimeCalipers[index],
					caliperWidth, caliperHeight, index, options));
			}
		}
		finally
		{
			gray.Dispose();
		}

		List<int> edgeStatus = new List<int>(edges.Count);
		foreach (EdgeFlawHit hit in edges)
		{
			edgeStatus.Add(hit.Found ? 1 : 0);
		}

		if (options.GrayTrackDistol > 0)
		{
			CorrectInterferencePoints(runtimeCalipers, edges, options.GrayTrackDistol);
		}

		int[] category = Classify(runtimeCalipers, edges, options);
		List<EdgeFlawRun> runs = BuildRuns(runtimeCalipers, edges, category, caliperWidth, caliperHeight);
		List<EdgeFlawRun> flaws = FilterRuns(runs, options);
		if (flaws.Count > Math.Max(1, options.MaxFlawNum))
		{
			flaws.RemoveRange(Math.Max(1, options.MaxFlawNum), flaws.Count - Math.Max(1, options.MaxFlawNum));
		}

		return new EdgeFlawInspResultData
		{
			Calipers = runtimeCalipers,
			Edges = edges,
			EdgeStatus = edgeStatus,
			Flaws = flaws
		};
	}

	private static void RejectUnsupportedOptions(EdgeFlawInspOptions options)
	{
		// GrayTrackEnable / GrayTrackDistol 的判据已由 MVDEdgeFlawInspCpp.dll 探针取到
		// （artifacts/vm-evidence/defect-probe），不再拒绝；保留方法作为后续新增参数的挂点。
	}

	/// <summary>
	/// 逐卡尺判定：断裂（8）优先；阶梯（9，需整段长度 ≥ GradLen）优先于位置偏移（6）。
	/// 阶梯语义取「与训练参考边的法向偏离超过 GradThresh 的连续段」，GradLen 为该段最小长度
	/// （Cs.xml:100-114：GradThresh=阶梯偏离高度、GradLen=最小阶梯长度）。
	/// </summary>
	private static int[] Classify(List<EdgeFlawCaliper> calipers, List<EdgeFlawHit> edges, EdgeFlawInspOptions options)
	{
		int[] category = new int[edges.Count];
		for (int index = 0; index < edges.Count; index++)
		{
			EdgeFlawHit hit = edges[index];
			if (!hit.Found)
			{
				category[index] = options.CrackEnable ? DefectTypeCrack : 0;
				continue;
			}
			if (options.OffsetEnable && Math.Abs(hit.Deviation) > options.OffsetThresh)
			{
				category[index] = DefectTypeOffset;
			}
		}

		if (options.GradEnable)
		{
			int gradThreshold = Math.Max(1, options.GradThresh);
			int index = 0;
			while (index < edges.Count)
			{
				if (!edges[index].Found || Math.Abs(edges[index].Deviation) <= gradThreshold)
				{
					index++;
					continue;
				}
				int start = index;
				int end = index;
				while (end + 1 < edges.Count && edges[end + 1].Found &&
					Math.Abs(edges[end + 1].Deviation) > gradThreshold)
				{
					end++;
				}
				double length = RunLength(calipers, start, end);
				if (length >= Math.Max(1, options.GradLen))
				{
					for (int mark = start; mark <= end; mark++)
					{
						category[mark] = DefectTypeGrad;
					}
				}
				index = end + 1;
			}
		}

		return category;
	}

	private static double RunLength(List<EdgeFlawCaliper> calipers, int start, int end)
	{
		double sum = 0;
		for (int index = start; index < end; index++)
		{
			double dx = calipers[index + 1].CenterX - calipers[index].CenterX;
			double dy = calipers[index + 1].CenterY - calipers[index].CenterY;
			sum += Math.Sqrt(dx * dx + dy * dy);
		}
		return sum;
	}

	private static EdgeFlawHit MeasureCaliper(HObject gray, int imageWidth, int imageHeight, EdgeFlawCaliper reference,
		double caliperWidth, double caliperHeight, int index, EdgeFlawInspOptions options)
	{
		string transition = options.EdgePointPolarity switch
		{
			1 => "positive",
			2 => "negative",
			3 => "all",
			_ => throw new NotSupportedException(
				$"边缘极性 {options.EdgePointPolarity} 不受支持（原厂 1 黑到白 / 2 白到黑 / 3 任意）")
		};
		double threshold = Math.Clamp(options.EdgeStrength, 1, 255);
		double phi = -(reference.AngleDeg + 90d) * Math.PI / 180d;
		// 滤波尺寸→HALCON sigma 的换用仓内已验证口径（LineEdgeInspAlgorithm.cs:329-332）。
		double sigma = Math.Clamp(Math.Max(0.4, options.HalfKernelSize), 0.4,
			Math.Max(0.4, (caliperHeight - 1) / 6d));

		HOperatorSet.GenMeasureRectangle2(reference.CenterY, reference.CenterX, phi,
			caliperHeight / 2d, caliperWidth / 2d, imageWidth, imageHeight, "bilinear", out HTuple measure);
		try
		{
			HOperatorSet.MeasurePos(gray, measure, sigma, threshold, transition, "all",
				out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple distances);
			using (rows)
			using (columns)
			using (amplitudes)
			using (distances)
			{
				if (rows.Length == 0)
				{
					return new EdgeFlawHit(index, reference.CenterX, reference.CenterY, 0, false);
				}
				int pick = options.GrayTrackEnable && reference.HasReferenceGray
					? PickByGrayTrack(reference, columns.DArr, rows.DArr, rows.Length, imageWidth, imageHeight, gray)
					: PickEdge(options.EdgePointFindMode, amplitudes.DArr, rows.Length);
				double hitX = columns.DArr[pick];
				double hitY = rows.DArr[pick];
				double radians = reference.AngleDeg * Math.PI / 180d;
				// 法向 = 轨迹方向 +90°（图像 Y 向下），与 LineEdgeInsp 已验证口径一致。
				double deviation = (hitX - reference.ReferenceX) * -Math.Sin(radians)
					+ (hitY - reference.ReferenceY) * Math.Cos(radians);
				return new EdgeFlawHit(index, hitX, hitY, deviation, true);
			}
		}
		finally
		{
			HOperatorSet.CloseMeasure(measure);
			measure.Dispose();
		}
	}

	/// <summary>
	/// 灰度辅助检测的候选边评分（原厂 VM 手册 13.5.4「灰度辅助检测」）：
	/// 根据模型边缘灰度信息对卡尺输出的边缘评分，平均灰度与灰度邻域各占 0.5 权重，
	/// 后续边缘权重依次递减 20%，取最高分。<br/>
	/// 本实现：avgScore=1-|候选四采样均值−模型四采样均值|/255；
	/// 邻域评分=1−四个对应采样点灰度差的均值/255；总分=(avgScore+邻域分)/2×0.8^候选序号。
	/// 实测（defect-probe twogray 用例）：开启后从 305.5 的强错灰边改选 319.5 的正确灰边。
	/// </summary>
	private static int PickByGrayTrack(EdgeFlawCaliper reference, double[] columns, double[] rows,
		int count, int imageWidth, int imageHeight, HObject gray)
	{
		double radians = reference.AngleDeg * Math.PI / 180d;
		double normalX = -Math.Sin(radians);
		double normalY = Math.Cos(radians);
		double modelAverage = (reference.ReferenceGray[0] + reference.ReferenceGray[1]
			+ reference.ReferenceGray[2] + reference.ReferenceGray[3]) / 4d;
		int best = 0;
		double bestScore = double.MinValue;
		for (int at = 0; at < count; at++)
		{
			double[] samples = EdgeFlawGraySampler.Sample(gray, imageWidth, imageHeight,
				columns[at], rows[at], normalX, normalY);
			double average = (samples[0] + samples[1] + samples[2] + samples[3]) / 4d;
			double averageScore = Math.Clamp(1d - Math.Abs(average - modelAverage) / 255d, 0d, 1d);
			double difference = 0;
			for (int k = 0; k < 4; k++)
			{
				difference += Math.Abs(samples[k] - reference.ReferenceGray[k]);
			}
			double neighborhoodScore = Math.Clamp(1d - difference / 4d / 255d, 0d, 1d);
			double score = (averageScore + neighborhoodScore) / 2d * Math.Pow(0.8, at);
			if (score > bestScore)
			{
				bestScore = score;
				best = at;
			}
		}
		return best;
	}

	/// <summary>
	/// 追踪容忍（原厂值域 [0,100]，0=不做边缘点修正）：把明显偏离局部趋势的孤立干扰点
	/// 拉回趋势位置。探针实测（defect-probe outliers12/20）：单卡尺偏移 12/20px 在
	/// Distol=10 时被修正到参考位置，Distol=25 时不修正；3/6px 与连续 5 卡尺的整体偏移
	/// 不受影响，因此趋势取「邻域（±4 卡尺）偏离中位数」，只有残差 > Distol 才修正。
	/// </summary>
	private static void CorrectInterferencePoints(List<EdgeFlawCaliper> calipers, List<EdgeFlawHit> edges,
		int tolerance)
	{
		List<double> deviations = new List<double>(edges.Count);
		foreach (EdgeFlawHit hit in edges)
		{
			deviations.Add(hit.Deviation);
		}
		for (int index = 0; index < edges.Count; index++)
		{
			if (!edges[index].Found)
			{
				continue;
			}
			List<double> neighbors = new List<double>();
			for (int at = Math.Max(0, index - 4); at <= Math.Min(edges.Count - 1, index + 4); at++)
			{
				if (at != index && edges[at].Found)
				{
					neighbors.Add(deviations[at]);
				}
			}
			if (neighbors.Count < 2)
			{
				continue;
			}
			neighbors.Sort();
			double median = neighbors[neighbors.Count / 2];
			if (Math.Abs(deviations[index] - median) <= tolerance)
			{
				continue;
			}
			EdgeFlawCaliper caliper = calipers[index];
			double radians = caliper.AngleDeg * Math.PI / 180d;
			edges[index] = new EdgeFlawHit(index,
				caliper.ReferenceX + -Math.Sin(radians) * median,
				caliper.ReferenceY + Math.Cos(radians) * median, median, true);
		}
	}

	private static int PickEdge(int findMode, double[] amplitudes, int count)
	{
		switch (findMode)
		{
			case 1:
				int best = 0;
				for (int at = 1; at < count; at++)
				{
					if (Math.Abs(amplitudes[at]) > Math.Abs(amplitudes[best]))
					{
						best = at;
					}
				}
				return best;
			case 2:
				return 0;
			case 3:
				return count - 1;
			default:
				throw new NotSupportedException($"边缘类型 {findMode} 不受支持（原厂 1 最强 / 2 第一条 / 3 最后一条）");
		}
	}

	private static List<EdgeFlawRun> BuildRuns(List<EdgeFlawCaliper> calipers, List<EdgeFlawHit> edges,
		int[] category, double caliperWidth, double caliperHeight)
	{
		List<EdgeFlawRun> runs = new List<EdgeFlawRun>();
		int at = 0;
		while (at < category.Length)
		{
			if (category[at] == 0)
			{
				at++;
				continue;
			}
			int start = at;
			int end = at;
			while (end + 1 < category.Length && category[end + 1] == category[start])
			{
				end++;
			}
			runs.Add(BuildRun(start, end, category[start], calipers, edges, caliperWidth, caliperHeight));
			at = end + 1;
		}
		return runs;
	}

	private static EdgeFlawRun BuildRun(int start, int end, int type, List<EdgeFlawCaliper> calipers,
		List<EdgeFlawHit> edges, double caliperWidth, double caliperHeight)
	{
		EdgeFlawCaliper first = calipers[start];
		double radians = first.AngleDeg * Math.PI / 180d;
		double directionX = Math.Cos(radians);
		double directionY = Math.Sin(radians);
		double normalX = -Math.Sin(radians);
		double normalY = Math.Cos(radians);

		double originX = first.CenterX;
		double originY = first.CenterY;
		double uMin = double.MaxValue;
		double uMax = double.MinValue;
		double vMin = double.MaxValue;
		double vMax = double.MinValue;

		if (type == DefectTypeCrack)
		{
			// 断裂段：边缘点缺失，缺陷框沿轨迹覆盖卡尺中心，沿法向覆盖卡尺搜索范围。
			for (int index = start; index <= end; index++)
			{
				double u = (calipers[index].CenterX - originX) * directionX
					+ (calipers[index].CenterY - originY) * directionY;
				uMin = Math.Min(uMin, u - caliperWidth / 2d);
				uMax = Math.Max(uMax, u + caliperWidth / 2d);
			}
			vMin = -caliperHeight / 2d;
			vMax = caliperHeight / 2d;
		}
		else
		{
			for (int index = start; index <= end; index++)
			{
				EdgeFlawHit hit = edges[index];
				if (!hit.Found)
				{
					continue;
				}
				double u = (hit.X - originX) * directionX + (hit.Y - originY) * directionY;
				double v = (hit.X - originX) * normalX + (hit.Y - originY) * normalY;
				uMin = Math.Min(uMin, u);
				uMax = Math.Max(uMax, u);
				vMin = Math.Min(vMin, v);
				vMax = Math.Max(vMax, v);
			}
			if (uMin > uMax)
			{
				uMin = -caliperWidth / 2d;
				uMax = caliperWidth / 2d;
				vMin = -caliperHeight / 2d;
				vMax = caliperHeight / 2d;
			}
		}

		double width = Math.Max(uMax - uMin, Math.Max(1d, caliperWidth));
		double height = Math.Max(vMax - vMin, 1d);
		double uMid = (uMin + uMax) / 2d;
		double vMid = (vMin + vMax) / 2d;
		double angle = NormalizeBoxAngle(first.AngleDeg);

		return new EdgeFlawRun
		{
			CaliperStart = start,
			CaliperEnd = end,
			DefectType = type,
			CenterX = originX + directionX * uMid + normalX * vMid,
			CenterY = originY + directionY * uMid + normalY * vMid,
			Width = width,
			Height = height,
			AngleDeg = angle,
			Length = width
		};
	}

	/// <summary>
	/// 长度过滤：LenThresh=缺陷长度阈值（Cs.xml:80-83）对全部类型生效；
	/// 阶梯类型额外要求 ≥ GradLen（Cs.xml:110-114）。
	/// </summary>
	private static List<EdgeFlawRun> FilterRuns(List<EdgeFlawRun> runs, EdgeFlawInspOptions options)
	{
		List<EdgeFlawRun> kept = new List<EdgeFlawRun>(runs.Count);
		double lengthThreshold = Math.Max(1, options.LenThresh);
		foreach (EdgeFlawRun run in runs)
		{
			if (run.Length < lengthThreshold)
			{
				continue;
			}
			if (run.DefectType == DefectTypeGrad && run.Length < Math.Max(1, options.GradLen))
			{
				continue;
			}
			kept.Add(run);
		}
		return kept;
	}

	private static double NormalizeBoxAngle(double angleDeg)
	{
		double angle = angleDeg % 180d;
		if (angle < 0)
		{
			angle += 180d;
		}
		return angle;
	}

	private static HObject ToHImage(ImageData image)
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
}
