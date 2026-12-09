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

	/// <summary>本次边缘对连线上的平均灰度（气泡灰度合格阈值比较，VM 手册 13.5.5）。</summary>
	public double AverageGray;

	/// <summary>本次边缘对连线上相邻采样点灰度差 &gt; BubbleChangeThresh 的次数（灰度突变个数）。</summary>
	public int GrayMutations;

	public bool Found;
}

/// <summary>
/// 边缘对连线灰度采样：沿 edge0→edge1 等距取点（双线性/整数取整），
/// 用于气泡缺陷（平均灰度 + 灰度突变次数）与灰度辅助检测评分。
/// 口径来源：VM 用户手册 13.5.5「气泡缺陷检测」——平均灰度指边缘点对连线上所有点的灰度均值。
/// </summary>
internal static class EdgePairGraySampler
{
	public const int DefaultSampleCount = 9;

	public static double[] SampleLine(HObject image, int width, int height, double x0, double y0,
		double x1, double y1, int count)
	{
		if (count < 2)
		{
			count = 2;
		}
		double[] samples = new double[count];
		for (int at = 0; at < count; at++)
		{
			double t = (double)at / (count - 1);
			double x = x0 + (x1 - x0) * t;
			double y = y0 + (y1 - y0) * t;
			int column = Math.Clamp((int)Math.Round(x, MidpointRounding.AwayFromZero), 0, width - 1);
			int row = Math.Clamp((int)Math.Round(y, MidpointRounding.AwayFromZero), 0, height - 1);
			HOperatorSet.GetGrayval(image, row, column, out HTuple value);
			using (value)
			{
				samples[at] = value.D;
			}
		}
		return samples;
	}

	public static double Average(double[] samples)
	{
		double sum = 0;
		foreach (double sample in samples)
		{
			sum += sample;
		}
		return samples.Length == 0 ? 0 : sum / samples.Length;
	}

	public static int Mutations(double[] samples, int threshold)
	{
		int count = 0;
		for (int at = 1; at < samples.Length; at++)
		{
			if (Math.Abs(samples[at] - samples[at - 1]) > threshold)
			{
				count++;
			}
		}
		return count;
	}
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
/// 灰度/气泡判据（证据：defect-probe 探针 + VM 用户手册 13.5.5）：
/// <list type="bullet">
/// <item>气泡：连线平均灰度超出模型灰度 [BubbleLowOffset%, BubbleHighOffset%] 且
/// 相邻采样灰度突变次数 &gt; BubbleGrayChangeNum 记为候选，连续候选卡尺个数 &gt; BubbleLen 判 type 10。</item>
/// <item>GrayTrackEnable：模型灰度评分（平均灰度 + 五点半邻域各 0.5，后续候选 ×0.8）。</item>
/// <item>GrayTrackDistol：0=不修正；&gt;0 时把偏离邻域中位数超过该值的孤立点拉回趋势。</item>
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
				Reference1Status = reference.Reference1Status,
				ReferenceGray = reference.ReferenceGray,
				ReferenceGraySamples = (double[])reference.ReferenceGraySamples.Clone(),
				HasReferenceGray = reference.HasReferenceGray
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

		if (options.GrayTrackDistol > 0)
		{
			CorrectInterferencePoints(runtimeCalipers, hits, options.GrayTrackDistol);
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
		// GrayTrackEnable / GrayTrackDistol / BubbleEnable 的判据已由 MVDEdgePairFlawInspCpp.dll
		// 探针与 VM 手册 13.5.5 取到（artifacts/vm-evidence/defect-probe），不再拒绝。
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

		// 气泡缺陷（VM 手册 13.5.5）：
		// 平均灰度 = 边缘对连线上等距采样均值；灰度突变 = 相邻采样点灰度差 > BubbleChangeThresh。
		// 候选卡尺 = 平均灰度超出模型灰度的 [BubbleLowOffset%, BubbleHighOffset%]
		//           且 突变次数 > BubbleGrayChangeNum（探针实测两者取交集：
		//           defect-probe pairg120 只有灰度越界、无突变 → 无气泡；
		//           pairsg200 有突变、灰度在范围内 → 无气泡；pairsg100 两者都满足 → type 10）。
		// 连续候选卡尺个数 > BubbleLen 才落成气泡缺陷（stripelocal：6 个候选，len 5 命中 / len 8 不命中）。
		if (options.BubbleEnable)
		{
			bool[] bubbleCandidate = new bool[hits.Count];
			double lowRatio = Math.Max(0, options.BubbleLowOffset);
			double highRatio = Math.Max(0, options.BubbleHighOffset);
			for (int index = 0; index < hits.Count; index++)
			{
				EdgePairFlawCaliper caliper = calipers[index];
				if (!hits[index].Found || !caliper.HasReferenceGray)
				{
					continue;
				}
				double modelGray = Math.Max(1d, caliper.ReferenceGray);
				double ratio = hits[index].AverageGray / modelGray * 100d;
				bool grayOutOfRange = ratio < lowRatio || ratio > highRatio;
				bool mutated = hits[index].GrayMutations > options.BubbleGrayChangeNum;
				bubbleCandidate[index] = grayOutOfRange && mutated;
			}
			int indexBubble = 0;
			while (indexBubble < hits.Count)
			{
				if (!bubbleCandidate[indexBubble])
				{
					indexBubble++;
					continue;
				}
				int start = indexBubble;
				int end = indexBubble;
				while (end + 1 < hits.Count && bubbleCandidate[end + 1])
				{
					end++;
				}
				if (end - start + 1 > options.BubbleLen)
				{
					for (int mark = start; mark <= end; mark++)
					{
						category[mark] = DefectTypeBubble;
					}
				}
				indexBubble = end + 1;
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
				int grayBest = -1;
				double grayBestScore = double.MinValue;
				bool useGray = options.GrayTrackEnable && reference.HasReferenceGray;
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
					if (useGray)
					{
						double score = ScorePairByGray(gray, imageWidth, imageHeight,
							column0.DArr[at], row0.DArr[at], column1.DArr[at], row1.DArr[at], reference);
						score *= Math.Pow(0.8, at);
						if (score > grayBestScore)
						{
							grayBestScore = score;
							grayBest = at;
						}
					}
					if (best < 0 || IsBetterPair(options, intraDistance.DArr, amplitude0.DArr,
						amplitude1.DArr, at, best))
					{
						best = at;
					}
				}
				if (useGray && grayBest >= 0)
				{
					best = grayBest;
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

				double[] line = EdgePairGraySampler.SampleLine(gray, imageWidth, imageHeight,
					edge0X, edge0Y, edge1X, edge1Y, EdgePairGraySampler.DefaultSampleCount);
				return new EdgePairHit
				{
					CaliperIndex = index,
					Edge0X = edge0X,
					Edge0Y = edge0Y,
					Edge1X = edge1X,
					Edge1Y = edge1Y,
					Width = intraDistance.DArr[best],
					AverageGray = EdgePairGraySampler.Average(line),
					GrayMutations = EdgePairGraySampler.Mutations(line, options.BubbleChangeThresh),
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

	/// <summary>
	/// 灰度辅助检测的边缘对评分（VM 手册 13.5.5「灰度辅助检测」）：
	/// 基于模型边缘对灰度信息评分，平均灰度与灰度邻域各占 0.5，后续候选权重依次递减 20%。
	/// 本实现：avgScore=1-|候选连线均值−模型连线均值|/255；
	/// 邻域评分=1−五个对应采样点灰度差均值/255；总分=(avg+邻域)/2。
	/// </summary>
	private static double ScorePairByGray(HObject gray, int width, int height,
		double x0, double y0, double x1, double y1, EdgePairFlawCaliper reference)
	{
		double[] samples = EdgePairGraySampler.SampleLine(gray, width, height, x0, y0, x1, y1, 5);
		double average = EdgePairGraySampler.Average(samples);
		double averageScore = Math.Clamp(1d - Math.Abs(average - reference.ReferenceGray) / 255d, 0d, 1d);
		double difference = 0;
		for (int at = 0; at < 5; at++)
		{
			difference += Math.Abs(samples[at] - reference.ReferenceGraySamples[at]);
		}
		double neighborhoodScore = Math.Clamp(1d - difference / 5d / 255d, 0d, 1d);
		return (averageScore + neighborhoodScore) / 2d;
	}

	/// <summary>
	/// 追踪容忍（[0,100]，0=不做修正）：与 EdgeFlaw 同口径——把偏离邻域（±4 卡尺）
	/// 中心偏差中位数超过 Distol 的孤立干扰点拉回趋势位置（探针 defect-probe outliers12/20：
	/// Distol=10 修正 12/20px 孤立偏移，Distol=25 不修正；连续 5 卡尺整体偏移不修正）。
	/// </summary>
	private static void CorrectInterferencePoints(List<EdgePairFlawCaliper> calipers,
		List<EdgePairHit> hits, int tolerance)
	{
		List<double> deviations = new List<double>(hits.Count);
		foreach (EdgePairHit hit in hits)
		{
			deviations.Add(hit.Deviation);
		}
		for (int index = 0; index < hits.Count; index++)
		{
			EdgePairHit hit = hits[index];
			if (!hit.Found)
			{
				continue;
			}
			List<double> neighbors = new List<double>();
			for (int at = Math.Max(0, index - 4); at <= Math.Min(hits.Count - 1, index + 4); at++)
			{
				if (at != index && hits[at].Found)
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
			if (Math.Abs(hit.Deviation - median) <= tolerance)
			{
				continue;
			}
			double delta = median - hit.Deviation;
			double radians = calipers[index].AngleDeg * Math.PI / 180d;
			double normalX = -Math.Sin(radians);
			double normalY = Math.Cos(radians);
			hit.Edge0X += normalX * delta;
			hit.Edge0Y += normalY * delta;
			hit.Edge1X += normalX * delta;
			hit.Edge1Y += normalY * delta;
			hit.MidX += normalX * delta;
			hit.MidY += normalY * delta;
			hit.Deviation = median;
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
