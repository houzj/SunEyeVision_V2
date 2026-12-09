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
	public EdgeFlawHit(int caliperIndex, double x, double y, double deviation, bool found)
	{
		CaliperIndex = caliperIndex;
		X = x;
		Y = y;
		Deviation = deviation;
		Found = found;
	}

	public int CaliperIndex { get; }

	public double X { get; }

	public double Y { get; }

	/// <summary>相对训练参考边缘点的带符号法向偏差（像素，轨迹法向为正）。</summary>
	public double Deviation { get; }

	public bool Found { get; }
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
/// 显式拒绝（判据口径无原厂证据，不猜）：
/// <list type="bullet">
/// <item>GrayTrackEnable=灰度辅助检测（Cs.xml:115-119）：只有名词没有跟踪算法口径。</item>
/// <item>GrayTrackDistol=追踪容忍（Cs.xml:125-129）：只有范围 [0,100]，没有窗口/邻域口径。</item>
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
		RejectUnsupportedOptions(options);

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
				ReferenceStatus = reference.ReferenceStatus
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
		if (options.GrayTrackEnable)
		{
			throw new NotSupportedException(
				"边缘模型缺陷检测的「灰度辅助检测」(GrayTrackEnable) 尚未迁移：原厂只声明该项为布尔开关" +
				"（IMVSEdgeFlawInspModuCs.xml:115-119），没有跟踪算法口径，按证据不足显式拒绝");
		}
		if (options.GrayTrackDistol != 0)
		{
			throw new NotSupportedException(
				"边缘模型缺陷检测的「追踪容忍」(GrayTrackDistol) 尚未迁移：原厂只声明范围 [0,100]" +
				"（IMVSEdgeFlawInspModuCs.xml:125-129），没有窗口/邻域口径，按证据不足显式拒绝");
		}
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
				int pick = PickEdge(options.EdgePointFindMode, amplitudes.DArr, rows.Length);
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
