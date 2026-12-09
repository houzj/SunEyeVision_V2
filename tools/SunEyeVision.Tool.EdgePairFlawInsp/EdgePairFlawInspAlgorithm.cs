using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.EdgePairFlawInsp;

/// <summary>
/// 参数快照（一次执行内不变）。默认值逐项来自原厂
/// IMVSEdgePairFlawInspModuAlgorithm.xml 与 MVDAlgorithmSDK CHM 参数表（见各字段注释）。
/// </summary>
internal sealed class EdgePairFlawInspOptions
{
	/// <summary>MaxFlawNum=500：Algorithm.xml:3-4；范围 [1,1000]（CHM 运行参数表）。</summary>
	public int MaxFlawNum = 500;

	/// <summary>CaliperHeight=50：Algorithm.xml:6-7；范围 [1,1500]（Cs.xml:36-40）。</summary>
	public int CaliperHeight = 50;

	/// <summary>CaliperWidth=5：Algorithm.xml:9-10；范围 [1,500]（Cs.xml:41-45）。</summary>
	public int CaliperWidth = 5;

	/// <summary>EdgePairIdealWidth=30：Algorithm.xml:12-13；范围 [1,20000]（Cs.xml:46-50）。</summary>
	public double EdgePairIdealWidth = 30;

	/// <summary>EdgeStrength=25：Algorithm.xml:15-16；范围 [1,255]（Cs.xml:51-55）。</summary>
	public int EdgeStrength = 25;

	/// <summary>LenThresh=2：Algorithm.xml:24-25；范围 [1,10000]（Cs.xml:111-115）。</summary>
	public int LenThresh = 2;

	/// <summary>OffsetThresh=50：Algorithm.xml:27-28；范围 [1,10000]（Cs.xml:136-140）。</summary>
	public int OffsetThresh = 50;

	/// <summary>EdgePairEdge0Polarity=3：Algorithm.xml:36-37；1 黑到白 / 2 白到黑 / 3 任意（Cs.xml:56-80）。</summary>
	public int EdgePairEdge0Polarity = 3;

	/// <summary>EdgePairEdge1Polarity=3：Algorithm.xml:39-40；枚举同上（Cs.xml:81-105）。</summary>
	public int EdgePairEdge1Polarity = 3;

	/// <summary>HalfKernelSize=1：Algorithm.xml:42-43；范围 [1,50]（Cs.xml:196-200）。</summary>
	public int HalfKernelSize = 1;

	/// <summary>WidthEnable=True：Algorithm.xml:50-52；宽度缺陷使能（Cs.xml:116-120）。</summary>
	public bool WidthEnable = true;

	/// <summary>WidthLowOffset=50：Algorithm.xml:53-56；范围 [1,500]（Cs.xml:121-125），语义「最小胶体宽度百分比」。</summary>
	public int WidthLowOffset = 50;

	/// <summary>WidthHighOffset=150：Algorithm.xml:57-58；范围 [1,500]（Cs.xml:126-130），语义「最大胶体宽度百分比」。</summary>
	public int WidthHighOffset = 150;

	/// <summary>OffsetEnable=True：Algorithm.xml:60-61；位置缺陷使能（Cs.xml:131-135）。</summary>
	public bool OffsetEnable = true;

	/// <summary>CrackEnable=True：Algorithm.xml:63-64；断裂缺陷使能（Cs.xml:141-145）。</summary>
	public bool CrackEnable = true;

	/// <summary>
	/// TrackEnable=True：Algorithm.xml:68-71。
	/// 语义只有一句「是否追踪断裂处边缘点」（CHM 运行参数表 FlawTrackEnable）；
	/// CHM 默认 0、Algorithm.xml 默认 True，两处冲突。本工具只把它接到优化轨迹输出
	/// （CalTrajPoint / CalTrajFlag 是否产出），见 <see cref="EdgePairFlawInspAlgorithm"/> 说明。
	/// </summary>
	public bool TrackEnable = true;

	/// <summary>GradEnable=False：Algorithm.xml:72-75；阶梯缺陷使能（Cs.xml:146-150）。</summary>
	public bool GradEnable;

	/// <summary>GradLen=2：Algorithm.xml:76-79；范围 [1,10000]（Cs.xml:156-160）。</summary>
	public int GradLen = 2;

	/// <summary>GradThresh=3：Algorithm.xml:80-83；范围 [1,10000]（Cs.xml:151-155）。</summary>
	public int GradThresh = 3;

	/// <summary>GrayTrackEnable=False：Algorithm.xml:84-87。</summary>
	public bool GrayTrackEnable;

	/// <summary>EdgePairFindMode=2：Algorithm.xml:88-91；1 最宽 / 2 最接近 / 3 最强最接近（Cs.xml:15-34）。</summary>
	public int EdgePairFindMode = 2;

	/// <summary>BubbleEnable=False：Algorithm.xml:92-95。</summary>
	public bool BubbleEnable;

	/// <summary>BubbleHighOffset=150：Algorithm.xml:96-99。</summary>
	public int BubbleHighOffset = 150;

	/// <summary>BubbleLowOffset=75：Algorithm.xml:100-103。</summary>
	public int BubbleLowOffset = 75;

	/// <summary>BubbleChangeThresh=25：Algorithm.xml:104-107。</summary>
	public int BubbleChangeThresh = 25;

	/// <summary>BubbleLen=0：Algorithm.xml:108-111。</summary>
	public int BubbleLen;

	/// <summary>BubbleGrayChangeNum=0：Algorithm.xml:112-115。</summary>
	public int BubbleGrayChangeNum;

	/// <summary>GrayTrackDistol=0：Algorithm.xml:116-119；范围 [0,100]（Cs.xml:201-205）。</summary>
	public int GrayTrackDistol;

	/// <summary>MidPointEnable=False：Algorithm.xml:193-196；中心点使能（Cs.xml:106-110）。</summary>
	public bool MidPointEnable;
}

/// <summary>
/// 单个卡尺的边缘对结果。状态口径为原厂结果端口语义：0 正常 / 1 缺陷
/// （EdgePairFlawInspCpp.h:498-513「状态0为正常，1为缺陷」）。
/// </summary>
internal sealed class EdgePairHit
{
	public int CaliperIndex;

	public double Edge0X;
	public double Edge0Y;
	public int Edge0Status;

	public double Edge1X;
	public double Edge1Y;
	public int Edge1Status;

	/// <summary>边缘对宽度（原厂 IEdgePairWidthInfo，EdgePairFlawInspCpp.h:88-133）。</summary>
	public double Width;

	public double MidX;
	public double MidY;

	/// <summary>边缘对中点相对训练参考中点的带符号法向偏差（像素，轨迹法向为正）。</summary>
	public double Deviation;

	public bool Found;
}

/// <summary>一段缺陷（连续卡尺聚合）。</summary>
internal sealed class EdgePairFlawRun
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

internal sealed class EdgePairFlawInspResultData
{
	public List<EdgePairFlawCaliper> Calipers = new List<EdgePairFlawCaliper>();

	public List<EdgePairHit> Hits = new List<EdgePairHit>();

	public List<double> Widths = new List<double>();

	public int WidthPairNum;

	public double MaxWidth;

	public double MinWidth;

	public double AvgWidth;

	public List<EdgePairFlawRun> Flaws = new List<EdgePairFlawRun>();
}

/// <summary>
/// 边缘对模型缺陷检测（原厂 DefectDetection/IMVSEdgePairFlawInspModu）。
///
/// 端口与参数见原厂包 IMVSEdgePairFlawInspModu.xml:26-58 / :60-184 与
/// IMVSEdgePairFlawInspModuAlgorithm.xml；本工具只消费 InputImage 与
/// Position Correction Info，检测几何全部来自训练模型（无 InputROI/InputMask）。
///
/// 执行链：
/// <list type="number">
/// <item>沿训练轨迹布卡尺（模型自带卡尺几何，宽高取运行参数）。</item>
/// <item>每卡尺 measure_pairs 求边缘对；按 EdgePairEdge0Polarity/EdgePairEdge1Polarity 过滤，
/// 按 EdgePairFindMode 挑选（1 最宽 = IntraDistance 最大 / 2 最接近 = 与理想宽度差最小 /
/// 3 最强最接近 = 最接近里幅度和最大，Cs.xml:15-34）。</item>
/// <item>宽度统计（MaxWidth/MinWidth/AvgWidth/EdgePairWidth，Cs.xml:236-260）。</item>
/// <item>判据：宽度区间 → 类型 1；位置偏移 → 2；阶梯 → 3；断裂 → 4。</item>
/// <item>聚合连续卡尺为缺陷并输出全部端口。</item>
/// </list>
///
/// 宽度判据口径：原厂两个偏移参数的中文名是「最小胶体宽度百分比」/「最大胶体宽度百分比」
/// （CHM 运行参数表 FlawWidthLowOffset / FlawWidthHighOffset，范围 [0,500]；
/// Cs.xml:121-130 写作「宽度合格比例，范围：[1,500]」），
/// 因此合格区间 = [理想宽度 × 下限% , 理想宽度 × 上限%]。
///
/// 缺陷类型取值（原厂枚举 _MVD_EDGEINSP_EDGE_PAIR_FLAW_TYPE__，
/// MVD_AlgoParamDefine.h:451-458）：1 宽度 / 2 位置偏移 / 3 阶梯 / 4 断裂 / 10 气泡。
/// 注意这与边缘模型缺陷检测（6/7/8/9，MVD_AlgoParamDefine.h:440-446）不是同一套值域。
///
/// 显式拒绝（原厂只给名词与范围，未取到判据口径，不猜）：
/// <list type="bullet">
/// <item>GrayTrackEnable（Cs.xml:191-195）：灰度辅助检测，无跟踪算法口径。</item>
/// <item>GrayTrackDistol≠0（Cs.xml:201-205）：追踪容忍，无窗口/邻域口径。</item>
/// <item>BubbleEnable（Cs.xml:161-165）及其四个气泡参数（Cs.xml:166-190）：只有名词/范围，
/// 无灰度突变与长度聚合口径。</item>
/// </list>
/// </summary>
internal static class EdgePairFlawInspAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	/// <summary>边缘对宽度缺陷（MVD_AlgoParamDefine.h:453）。</summary>
	public const int DefectTypeWidth = 1;

	/// <summary>边缘对位置偏移（MVD_AlgoParamDefine.h:454）。</summary>
	public const int DefectTypeOffset = 2;

	/// <summary>边缘对阶梯缺陷（MVD_AlgoParamDefine.h:455）。</summary>
	public const int DefectTypeGrad = 3;

	/// <summary>边缘对断裂缺陷（MVD_AlgoParamDefine.h:456）。</summary>
	public const int DefectTypeCrack = 4;

	/// <summary>边缘对气泡缺陷（MVD_AlgoParamDefine.h:457）：本工具未实现判据。</summary>
	public const int DefectTypeBubble = 10;

	public static EdgePairFlawInspResultData Run(ImageData image, EdgePairFlawInspModel model,
		EdgePairFlawInspOptions options)
	{
		if (image?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException(
				$"边缘对模型缺陷检测当前只迁移了 Mono8 输入（输入像素格式 {image.DetailedPixelFormat}）");
		}
		if (model == null)
		{
			throw new InvalidOperationException("边缘对模型缺陷检测没有模型：请先在训练页创建边缘对模型");
		}
		if (model.Calipers.Count == 0)
		{
			throw new InvalidOperationException("边缘对模型缺陷检测的模型卡尺为空：训练轨迹为空或训练未生成卡尺");
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (options.EdgePairIdealWidth <= 0 || double.IsNaN(options.EdgePairIdealWidth))
		{
			throw new InvalidOperationException(
				$"边缘对模型缺陷检测的理想宽度无效：{options.EdgePairIdealWidth}（原厂范围 [1,20000]）");
		}
		RejectUnsupportedOptions(options);

		double caliperWidth = Math.Clamp(options.CaliperWidth, 1, 500);
		// 卡尺高度下限取 3：measure 矩形半高为 1 时 HALCON 无法建核（与 EdgeFlaw 同一防御口径）。
		double caliperHeight = Math.Clamp(options.CaliperHeight, 3, 1500);
		// CaliperBox 输出本次执行实际使用的卡尺几何：中心/角度取训练模型，宽高取运行时参数。
		List<EdgePairFlawCaliper> runtimeCalipers = new List<EdgePairFlawCaliper>(model.Calipers.Count);
		foreach (EdgePairFlawCaliper reference in model.Calipers)
		{
			runtimeCalipers.Add(new EdgePairFlawCaliper
			{
				CenterX = reference.CenterX,
				CenterY = reference.CenterY,
				AngleDeg = reference.AngleDeg,
				Width = caliperWidth,
				Height = caliperHeight,
				Reference0X = reference.Reference0X,
				Reference0Y = reference.Reference0Y,
				Reference0Status = reference.Reference0Status,
				Reference1X = reference.Reference1X,
				Reference1Y = reference.Reference1Y,
				Reference1Status = reference.Reference1Status
			});
		}

		HObject gray = ToHImage(image);
		List<EdgePairHit> hits = new List<EdgePairHit>(runtimeCalipers.Count);
		try
		{
			for (int index = 0; index < runtimeCalipers.Count; index++)
			{
				hits.Add(MeasureCaliper(gray, image.Width, image.Height, runtimeCalipers[index],
					caliperWidth, caliperHeight, index, options));
			}
		}
		finally
		{
			gray.Dispose();
		}

		List<double> widths = new List<double>(hits.Count);
		foreach (EdgePairHit hit in hits)
		{
			if (hit.Found)
			{
				widths.Add(hit.Width);
			}
		}

		int[] category = Classify(runtimeCalipers, hits, options);
		for (int index = 0; index < hits.Count; index++)
		{
			int status = category[index] == 0 ? 0 : 1;
			hits[index].Edge0Status = status;
			hits[index].Edge1Status = status;
		}

		List<EdgePairFlawRun> runs = BuildRuns(runtimeCalipers, hits, category, caliperWidth, caliperHeight);
		List<EdgePairFlawRun> flaws = FilterRuns(runs, options);
		int maxFlawNum = Math.Max(1, options.MaxFlawNum);
		if (flaws.Count > maxFlawNum)
		{
			flaws.RemoveRange(maxFlawNum, flaws.Count - maxFlawNum);
		}

		EdgePairFlawInspResultData result = new EdgePairFlawInspResultData
		{
			Calipers = runtimeCalipers,
			Hits = hits,
			Widths = widths,
			WidthPairNum = widths.Count,
			Flaws = flaws
		};
		if (widths.Count > 0)
		{
			double max = double.MinValue;
			double min = double.MaxValue;
			double sum = 0;
			foreach (double width in widths)
			{
				max = Math.Max(max, width);
				min = Math.Min(min, width);
				sum += width;
			}
			result.MaxWidth = max;
			result.MinWidth = min;
			result.AvgWidth = sum / widths.Count;
		}
		return result;
	}

	private static void RejectUnsupportedOptions(EdgePairFlawInspOptions options)
	{
		if (options.GrayTrackEnable)
		{
			throw new NotSupportedException(
				"边缘对模型缺陷检测的「灰度辅助检测」(GrayTrackEnable) 尚未迁移：原厂只声明该项为布尔开关" +
				"（IMVSEdgePairFlawInspModuCs.xml:191-195），没有跟踪算法口径，按证据不足显式拒绝");
		}
		if (options.GrayTrackDistol != 0)
		{
			throw new NotSupportedException(
				"边缘对模型缺陷检测的「追踪容忍」(GrayTrackDistol) 尚未迁移：原厂只声明范围 [0,100]" +
				"（IMVSEdgePairFlawInspModuCs.xml:201-205），没有窗口/邻域口径，按证据不足显式拒绝");
		}
		if (options.BubbleEnable)
		{
			throw new NotSupportedException(
				"边缘对模型缺陷检测的「气泡缺陷检测」(BubbleEnable) 尚未迁移：原厂只声明开关与四个参数的" +
				"名称/范围（气泡灰度值上下限比例 [1,500]、突变阈值 [10,255]、缺陷长度 [0,10000]、" +
				"突变最大次数 [0,100]，IMVSEdgePairFlawInspModuCs.xml:161-190），没有灰度突变与长度聚合口径，" +
				"按证据不足显式拒绝");
		}
	}

	/// <summary>
	/// 逐卡尺判定：断裂（4，边缘对缺失）优先；宽度（1）优先于阶梯（3）与位置偏移（2）。
	/// 阶梯语义取「与训练参考中点的法向偏离超过 GradThresh 的连续段」，GradLen 为该段最小长度
	/// （Cs.xml:151-160：GradThresh=阶梯偏离高度、GradLen=最小阶梯长度）。
	/// </summary>
	private static int[] Classify(List<EdgePairFlawCaliper> calipers, List<EdgePairHit> hits,
		EdgePairFlawInspOptions options)
	{
		int[] category = new int[hits.Count];
		double lowWidth = options.EdgePairIdealWidth * Math.Max(0, options.WidthLowOffset) / 100d;
		double highWidth = options.EdgePairIdealWidth * Math.Max(0, options.WidthHighOffset) / 100d;

		for (int index = 0; index < hits.Count; index++)
		{
			EdgePairHit hit = hits[index];
			if (!hit.Found)
			{
				category[index] = options.CrackEnable ? DefectTypeCrack : 0;
				continue;
			}
			if (options.WidthEnable && (hit.Width < lowWidth || hit.Width > highWidth))
			{
				category[index] = DefectTypeWidth;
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
			while (index < hits.Count)
			{
				if (!hits[index].Found || Math.Abs(hits[index].Deviation) <= gradThreshold)
				{
					index++;
					continue;
				}
				int start = index;
				int end = index;
				while (end + 1 < hits.Count && hits[end + 1].Found &&
					Math.Abs(hits[end + 1].Deviation) > gradThreshold)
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

	private static double RunLength(List<EdgePairFlawCaliper> calipers, int start, int end)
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

	/// <summary>
	/// 单卡尺求边缘对：measure_pairs 取全部相邻边缘对，按边缘极性过滤后按查找类型挑选。
	/// 极性用扫描方向上两侧灰度比较判定（1 由黑到白 / 2 由白到黑），不依赖算子幅度符号约定。
	/// </summary>
	private static EdgePairHit MeasureCaliper(HObject gray, int imageWidth, int imageHeight,
		EdgePairFlawCaliper reference, double caliperWidth, double caliperHeight, int index,
		EdgePairFlawInspOptions options)
	{
		double phi = -(reference.AngleDeg + 90d) * Math.PI / 180d;
		double sigma = Math.Clamp(Math.Max(0.4, options.HalfKernelSize), 0.4,
			Math.Max(0.4, (caliperHeight - 1) / 6d));
		double threshold = Math.Clamp(options.EdgeStrength, 1, 255);

		HOperatorSet.GenMeasureRectangle2(reference.CenterY, reference.CenterX, phi,
			caliperHeight / 2d, caliperWidth / 2d, imageWidth, imageHeight, "bilinear", out HTuple measure);
		try
		{
			HOperatorSet.MeasurePairs(gray, measure, sigma, threshold, "all", "all",
				out HTuple row0, out HTuple column0, out HTuple amplitude0,
				out HTuple row1, out HTuple column1, out HTuple amplitude1,
				out HTuple intraDistance, out HTuple interDistance);
			using (row0)
			using (column0)
			using (amplitude0)
			using (row1)
			using (column1)
			using (amplitude1)
			using (intraDistance)
			using (interDistance)
			{
				int best = -1;
				int candidateCount = row0.Length;
				for (int at = 0; at < candidateCount; at++)
				{
					int polarity0 = PolarityAt(gray, imageWidth, imageHeight,
						column0.DArr[at], row0.DArr[at], reference.AngleDeg);
					int polarity1 = PolarityAt(gray, imageWidth, imageHeight,
						column1.DArr[at], row1.DArr[at], reference.AngleDeg);
					if (!PolarityMatches(options.EdgePairEdge0Polarity, polarity0) ||
						!PolarityMatches(options.EdgePairEdge1Polarity, polarity1))
					{
						continue;
					}
					if (best < 0 || IsBetterPair(options, intraDistance.DArr, amplitude0.DArr,
						amplitude1.DArr, at, best))
					{
						best = at;
					}
				}

				if (best < 0)
				{
					return NotFound(reference, index, options);
				}

				double edge0X = column0.DArr[best];
				double edge0Y = row0.DArr[best];
				double edge1X = column1.DArr[best];
				double edge1Y = row1.DArr[best];
				double midX = (edge0X + edge1X) / 2d;
				double midY = (edge0Y + edge1Y) / 2d;

				double radians = reference.AngleDeg * Math.PI / 180d;
				double referenceMidX = reference.CenterX;
				double referenceMidY = reference.CenterY;
				if (reference.Reference0Status == 1 && reference.Reference1Status == 1)
				{
					referenceMidX = (reference.Reference0X + reference.Reference1X) / 2d;
					referenceMidY = (reference.Reference0Y + reference.Reference1Y) / 2d;
				}
				double deviation = (midX - referenceMidX) * -Math.Sin(radians)
					+ (midY - referenceMidY) * Math.Cos(radians);

				return new EdgePairHit
				{
					CaliperIndex = index,
					Edge0X = edge0X,
					Edge0Y = edge0Y,
					Edge1X = edge1X,
					Edge1Y = edge1Y,
					Width = intraDistance.DArr[best],
					MidX = midX,
					MidY = midY,
					Deviation = deviation,
					Found = true
				};
			}
		}
		finally
		{
			HOperatorSet.CloseMeasure(measure);
			measure.Dispose();
		}
	}

	private static EdgePairHit NotFound(EdgePairFlawCaliper reference, int index,
		EdgePairFlawInspOptions options)
	{
		// 未找到边缘对：与 EdgeFlaw 口径一致，坐标退回卡尺中心，便于缺陷框定位。
		return new EdgePairHit
		{
			CaliperIndex = index,
			Edge0X = reference.CenterX,
			Edge0Y = reference.CenterY,
			Edge1X = reference.CenterX,
			Edge1Y = reference.CenterY,
			MidX = reference.CenterX,
			MidY = reference.CenterY,
			Width = 0,
			Deviation = 0,
			Found = false
		};
	}

	private static bool IsBetterPair(EdgePairFlawInspOptions options, double[] intraDistance,
		double[] amplitude0, double[] amplitude1, int candidate, int current)
	{
		switch (options.EdgePairFindMode)
		{
			case 1:
				// 最宽边缘对（Cs.xml:25-29）。
				return intraDistance[candidate] > intraDistance[current];
			case 2:
				// 最接近边缘对：与理想宽度差最小（Cs.xml:30-34）。
				return Math.Abs(intraDistance[candidate] - options.EdgePairIdealWidth) <
					Math.Abs(intraDistance[current] - options.EdgePairIdealWidth);
			case 3:
			{
				// 最强最接近边缘对：先比与理想宽度的差，再比两条边幅度之和。
				double candidateDelta = Math.Abs(intraDistance[candidate] - options.EdgePairIdealWidth);
				double currentDelta = Math.Abs(intraDistance[current] - options.EdgePairIdealWidth);
				if (Math.Abs(candidateDelta - currentDelta) > 1e-9)
				{
					return candidateDelta < currentDelta;
				}
				return Math.Abs(amplitude0[candidate]) + Math.Abs(amplitude1[candidate]) >
					Math.Abs(amplitude0[current]) + Math.Abs(amplitude1[current]);
			}
			default:
				throw new NotSupportedException(
					$"边缘对查找类型 {options.EdgePairFindMode} 不受支持（原厂 1 最宽 / 2 最接近 / 3 最强最接近）");
		}
	}

	private static bool PolarityMatches(int requested, int actual)
	{
		if (requested == 3 || actual == 0)
		{
			return true;
		}
		if (requested != 1 && requested != 2)
		{
			throw new NotSupportedException(
				$"边缘极性 {requested} 不受支持（原厂 1 黑到白 / 2 白到黑 / 3 任意）");
		}
		return requested == actual;
	}

	/// <summary>
	/// 判定边缘点的极性：沿卡尺扫描方向（轨迹法向，见 GenMeasureRectangle2 的 phi 取向）
	/// 在两侧各取 1.5 像素灰度，灰度升高为「由黑到白」(1)，降低为「由白到黑」(2)，
	/// 无差异返回 0（不参与极性过滤）。
	/// </summary>
	private static int PolarityAt(HObject gray, int imageWidth, int imageHeight, double x, double y,
		double trajectoryAngleDeg)
	{
		double radians = trajectoryAngleDeg * Math.PI / 180d;
		double normalX = -Math.Sin(radians);
		double normalY = Math.Cos(radians);
		const double Delta = 1.5;
		int beforeRow = Clamp(y - normalY * Delta, imageHeight);
		int beforeColumn = Clamp(x - normalX * Delta, imageWidth);
		int afterRow = Clamp(y + normalY * Delta, imageHeight);
		int afterColumn = Clamp(x + normalX * Delta, imageWidth);

		HOperatorSet.GetGrayval(gray, beforeRow, beforeColumn, out HTuple before);
		HOperatorSet.GetGrayval(gray, afterRow, afterColumn, out HTuple after);
		using (before)
		using (after)
		{
			double beforeValue = before.D;
			double afterValue = after.D;
			if (afterValue > beforeValue + 1d)
			{
				return 1;
			}
			if (beforeValue > afterValue + 1d)
			{
				return 2;
			}
			return 0;
		}
	}

	private static int Clamp(double value, int size)
	{
		int rounded = (int)Math.Round(value, MidpointRounding.AwayFromZero);
		if (rounded < 0)
		{
			return 0;
		}
		if (rounded > size - 1)
		{
			return size - 1;
		}
		return rounded;
	}

	private static List<EdgePairFlawRun> BuildRuns(List<EdgePairFlawCaliper> calipers,
		List<EdgePairHit> hits, int[] category, double caliperWidth, double caliperHeight)
	{
		List<EdgePairFlawRun> runs = new List<EdgePairFlawRun>();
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
			runs.Add(BuildRun(start, end, category[start], calipers, hits, caliperWidth, caliperHeight));
			at = end + 1;
		}
		return runs;
	}

	private static EdgePairFlawRun BuildRun(int start, int end, int type, List<EdgePairFlawCaliper> calipers,
		List<EdgePairHit> hits, double caliperWidth, double caliperHeight)
	{
		EdgePairFlawCaliper first = calipers[start];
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
			// 断裂段：边缘对缺失，缺陷框沿轨迹覆盖卡尺中心，沿法向覆盖卡尺搜索范围。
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
				EdgePairHit hit = hits[index];
				if (!hit.Found)
				{
					continue;
				}
				double u = (hit.MidX - originX) * directionX + (hit.MidY - originY) * directionY;
				double v = (hit.MidX - originX) * normalX + (hit.MidY - originY) * normalY;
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

		return new EdgePairFlawRun
		{
			CaliperStart = start,
			CaliperEnd = end,
			DefectType = type,
			CenterX = originX + directionX * uMid + normalX * vMid,
			CenterY = originY + directionY * uMid + normalY * vMid,
			Width = width,
			Height = height,
			AngleDeg = NormalizeBoxAngle(first.AngleDeg),
			Length = width
		};
	}

	/// <summary>长度过滤：LenThresh=缺陷长度阈值（Cs.xml:111-115）对全部类型生效。</summary>
	private static List<EdgePairFlawRun> FilterRuns(List<EdgePairFlawRun> runs,
		EdgePairFlawInspOptions options)
	{
		List<EdgePairFlawRun> kept = new List<EdgePairFlawRun>(runs.Count);
		double lengthThreshold = Math.Max(1, options.LenThresh);
		foreach (EdgePairFlawRun run in runs)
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
			HOperatorSet.GenImage1(out HObject himage, "byte", image.Width, image.Height,
				handle.AddrOfPinnedObject());
			return himage;
		}
		finally
		{
			handle.Free();
		}
	}
}
