using System;
using System.Collections.Generic;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.Inspect;

/// <summary>单块比对结果（执行期坐标，像素）。</summary>
internal sealed class InspectBlock
{
	public InspectRect Rect;

	public double Score;
}

/// <summary>一次执行的完整结果。</summary>
internal sealed class InspectRunResult
{
	/// <summary>1 = OK，0 = NG（与原厂 InspectStatus 端口同口径）。</summary>
	public int InspectStatus;

	public string Label = "OK";

	/// <summary>最差块分数（即 InspectScore 输出）。</summary>
	public double Score = 1.0;

	/// <summary>本轮判定用的块分数阈值（InspectScore 参数值，供 DefectBox 逐块筛选）。</summary>
	public double NgThreshold = 0.5;

	public List<InspectBlock> Blocks = new List<InspectBlock>();

	public int DetectRoiNum => Blocks.Count;

	public InspectRect InspRoi;

	public int MatchStatus;

	public InspectRect MatchBox;

	public bool HasMatchBox;
}

/// <summary>
/// 缺陷检测 / 模板比对算法链。
///
/// 链路口径（按原厂声明与训练面板证据自洽推导，逐项写清依据与缺口）：
/// 1. 定位：模型带 NCC 模板时先做灰度匹配（IMVSInspectModuAlgorithmTab.xml:187-314 的 Match* 参数组；
///    训练面板由 FeaturepatMatchCompatible.cs:48-56 的托管 CreateModel 生成匹配模型 → 运行期语义等同
///    IMVSInspectModuDisplay.xml:25-36 的「Feature Match Box」）。
///    匹配极性（MatchPolarity）是 NCC 建模期属性，运行页与模型不一致时显式报错（沿用 NCC 既有口径）。
/// 2. 检测区域：模型训练 ROI 按匹配位姿搬到运行图；无定位模型/定位失败时用 InputROI
///    （IMVSInspectModu.xml:39-51），两者都没有显式报错。
/// 3. 分块：按 BlockNum / AutoBlockFlag 切块。「BlockNum」页签显示名「Min size of flaw」
///    （AlgorithmTab.xml:84-93，1..20），自动分块时页签把 BlockNum 归一到 6（:42-57），
///    因此块边长 = 最小缺陷尺寸（自动 = 6），块数 = 检测区域按此边长切分的格数 → 输出 DetectRoiNum。
/// 4. 比对：按 FeatureType（1 灰度 / 2 边缘 / 3 两者，:157-184）逐块与训练参考块比对得到 [0,1] 分数；
///    背景噪声抑制（BGNoiseRestrainType / RestrainThreshold，:94-145）实现为「差值死区」。
/// 5. 判定：InspectScore（:323-333，0.01..0.99）为块分数阈值；任一有效块低于阈值 → InspectStatus=0、
///    Label=NG，该块进 DefectBox；InspROI 输出全部参与比对的块框。
///
/// **明确的算法取舍（不是原厂逆向结论）**：
/// - 灰度比对用「死区绝对差」而不是 create_variation_model / compare_variation_model：原厂只在参数名/范围上留证
///   （FeatureType=Gray、InspectScore、RestrainThreshold），比对公式无证据；死区绝对差可解释、可测
///   （同图分数 1、注噪后按阈值单调下降），且与「最小缺陷尺寸」「噪声抑制」语义直接对应。
///   若后续取证到 variation model 的确切口径，替换点只在 <see cref="BlockScore"/>。
/// - 掩膜（模型训练掩膜与输入 InputMask）按「非 0 = 参与检测」解释；原厂二进制布局与极性均未取证。
/// - 尺度搜索只接受 1（NCC 模型不带尺度），其它取值显式拒绝。
/// </summary>
internal sealed class InspectAlgorithm
{
	public static InspectRunResult Run(
		ImageData image,
		InspectModel model,
		InspectOptions options,
		InspectRect? inputRoi,
		byte[] inputMask,
		int maskWidth,
		int maskHeight)
	{
		options.Validate();
		ValidateScaleOptions(options);
		if (image.DetailedPixelFormat != InspectImageOps.Mono8PixelFormat)
		{
			throw new NotSupportedException(
				$"缺陷检测只支持 Mono8 输入，当前像素格式 0x{image.DetailedPixelFormat:X}" +
				"（训练面板同样拒绝非 Gray8，InspectPanel.xaml.cs:228-232）");
		}

		InspectRunResult result = new InspectRunResult();
		using HObject gray = InspectImageOps.ToHImage(image);
		InspectRect detectRect = ResolveDetectRect(image, model, options, inputRoi, result);

		int patchWidth = model.RefWidth;
		int patchHeight = model.RefHeight;
		byte[] runPatched = InspectImageOps.SampleRect(gray, detectRect, ref patchWidth, ref patchHeight);
		using HObject patchObject = InspectImageOps.ToHImage(runPatched, patchWidth, patchHeight);
		using HObject refObject = InspectImageOps.ToHImage(model.RefPixels, model.RefWidth, model.RefHeight);

		byte[] mask = BuildMask(model, inputMask, maskWidth, maskHeight, detectRect);

		double factor = options.DownSampleFactor;
		using HObject runSized = factor >= 0.999
			? InspectImageOps.ToHImage(runPatched, patchWidth, patchHeight)
			: Zoom(patchObject, (int)Math.Round(patchWidth * factor), (int)Math.Round(patchHeight * factor));
		using HObject refSized = factor >= 0.999
			? InspectImageOps.ToHImage(model.RefPixels, model.RefWidth, model.RefHeight)
			: Zoom(refObject, (int)Math.Round(model.RefWidth * factor), (int)Math.Round(model.RefHeight * factor));

		byte[] runPixels = InspectImageOps.ReadBytes(runSized, out int width, out int height);
		byte[] refPixels = InspectImageOps.ReadBytes(refSized, out int refWidth, out int refHeight);
		if (refWidth != width || refHeight != height)
		{
			throw new InvalidOperationException(
				$"缺陷检测参考块与运行块尺寸不一致（参考 {refWidth}×{refHeight}，运行 {width}×{height}）");
		}
		byte[] maskSized = ResizeMask(mask, model.RefWidth, model.RefHeight, width, height);

		double[] refEdges = null;
		double[] runEdges = null;
		if (options.FeatureType == InspectFeatureType.Edge || options.FeatureType == InspectFeatureType.Both)
		{
			refEdges = EdgeMap(refSized, width, height);
			runEdges = EdgeMap(runSized, width, height);
		}

		ScoreBlocks(result, options, detectRect, runPixels, refPixels, refEdges, runEdges, maskSized, width, height);
		Aggregate(result, options);
		return result;
	}

	private static void ValidateScaleOptions(InspectOptions options)
	{
		bool scaleRequested = options.RangeScaleType != 0
			|| Math.Abs(options.MatchScaleStart - 1) > 1e-9 || Math.Abs(options.MatchScaleEnd - 1) > 1e-9
			|| Math.Abs(options.ScaleStart - 1) > 1e-9 || Math.Abs(options.ScaleEnd - 1) > 1e-9
			|| Math.Abs(options.ScaleXStart - 1) > 1e-9 || Math.Abs(options.ScaleXEnd - 1) > 1e-9
			|| Math.Abs(options.ScaleYStart - 1) > 1e-9 || Math.Abs(options.ScaleYEnd - 1) > 1e-9;
		if (scaleRequested)
		{
			throw new NotSupportedException(
				"缺陷检测的尺度搜索（MatchScale / RangeScaleType / ScaleX / ScaleY）尚未迁移：NCC 模型不带尺度，" +
				"请把尺度范围保持 [1,1]、RangeScaleType=0 后执行");
		}
	}

	private static InspectRect ResolveDetectRect(
		ImageData image,
		InspectModel model,
		InspectOptions options,
		InspectRect? inputRoi,
		InspectRunResult result)
	{
		if (model.HasMatchModel)
		{
			HTuple modelId = null;
			try
			{
				modelId = InspectImageOps.DeserializeNccModel(model.MatchModel);
				ValidateMetric(modelId, options.MatchPolarity);
				using HObject gray = InspectImageOps.ToHImage(image);
				HOperatorSet.FindNccModel(gray, modelId,
					options.MatchAngleStart * Math.PI / 180.0,
					(options.MatchAngleEnd - options.MatchAngleStart) * Math.PI / 180.0,
					options.MatchMinScore, 1, 0.5, "true", 0,
					out HTuple rows, out HTuple columns, out HTuple angles, out HTuple scores);
				try
				{
					if (rows.Length > 0)
					{
						double row = rows[0].D;
						double column = columns[0].D;
						double angle = angles[0].D * 180.0 / Math.PI;
						result.MatchStatus = 1;
						SetMatchBox(result, model, row, column, angle);
						return MapRoi(model, row, column, angle);
					}
					result.MatchStatus = 0;
				}
				finally
				{
					rows.Dispose();
					columns.Dispose();
					angles.Dispose();
					scores.Dispose();
				}
			}
			finally
			{
				modelId?.Dispose();
			}
		}

		if (inputRoi.HasValue && inputRoi.Value.Width > 0 && inputRoi.Value.Height > 0)
		{
			return inputRoi.Value;
		}
		throw new InvalidOperationException(
			model.HasMatchModel
				? "缺陷检测定位失败（MatchStatus=0）且没有可用的 InputROI：无法确定检测区域"
				: "缺陷检测模型没有定位模板，必须提供 InputROI（ROIBOX）作为检测区域");
	}

	private static void ValidateMetric(HTuple modelId, int matchingPolarity)
	{
		string expected = matchingPolarity == 1 ? "use_polarity" : "ignore_global_polarity";
		HOperatorSet.GetNccModelParams(modelId, out HTuple numLevels, out HTuple angleStart,
			out HTuple angleExtent, out HTuple angleStep, out HTuple metric);
		try
		{
			string actual = metric != null && metric.Length > 0 ? metric.S : string.Empty;
			if (!string.Equals(actual, expected, StringComparison.Ordinal))
			{
				throw new InvalidOperationException(
					$"定位模板训练时的匹配极性（{actual}）与运行页设置（{expected}）不同；匹配极性是建模期参数，" +
					"请把极性改回或在训练窗重新训练定位模型");
			}
		}
		finally
		{
			numLevels.Dispose();
			angleStart.Dispose();
			angleExtent.Dispose();
			angleStep.Dispose();
			metric.Dispose();
		}
	}

	/// <summary>训练 ROI 按匹配位姿搬到运行图：R(Δθ)(roiCenter - fixPoint) + matchPoint。</summary>
	private static InspectRect MapRoi(InspectModel model, double matchRow, double matchColumn, double matchAngleDeg)
	{
		double dx = model.RoiCenterX - model.FixPointX;
		double dy = model.RoiCenterY - model.FixPointY;
		double rad = matchAngleDeg * Math.PI / 180.0;
		double cosine = Math.Cos(rad);
		double sine = Math.Sin(rad);
		return new InspectRect(
			matchColumn + dx * cosine + dy * sine,
			matchRow - dx * sine + dy * cosine,
			model.RoiWidth,
			model.RoiHeight,
			model.RoiAngleDeg + matchAngleDeg);
	}

	private static void SetMatchBox(InspectRunResult result, InspectModel model, double row, double column, double angleDeg)
	{
		double rad = angleDeg * Math.PI / 180.0;
		double cosine = Math.Cos(rad);
		double sine = Math.Sin(rad);
		double offsetX = model.MatchOffsetColumn;
		double offsetY = model.MatchOffsetRow;
		result.MatchBox = new InspectRect(
			column + offsetX * cosine + offsetY * sine,
			row - offsetX * sine + offsetY * cosine,
			model.MatchBoxWidth,
			model.MatchBoxHeight,
			angleDeg);
		result.HasMatchBox = true;
	}

	/// <summary>
	/// 有效掩膜（参考块尺寸，非 0 = 参与检测）：训练掩膜与输入掩膜取交集。
	/// 输入掩膜按检测区域取样（最近邻），保证与运行块对齐。
	/// </summary>
	private static byte[] BuildMask(InspectModel model, byte[] inputMask, int maskWidth, int maskHeight, InspectRect detectRect)
	{
		byte[] mask = model.Mask != null && model.Mask.Length != 0 ? model.Mask : null;
		if (inputMask == null || inputMask.Length == 0)
		{
			return mask;
		}
		if (maskWidth <= 0 || maskHeight <= 0 || inputMask.Length != maskWidth * maskHeight)
		{
			throw new InvalidOperationException(
				$"InputMask 掩膜尺寸无效（{maskWidth}×{maskHeight}，{inputMask.Length} 字节）");
		}
		byte[] sampled = InspectImageOps.SampleRectNearest(inputMask, maskWidth, maskHeight,
			detectRect, model.RefWidth, model.RefHeight);
		if (mask == null)
		{
			return sampled;
		}
		for (int index = 0; index < mask.Length; index++)
		{
			if (sampled[index] == 0)
			{
				mask[index] = 0;
			}
		}
		return mask;
	}

	private static HObject Zoom(HObject source, int width, int height)
	{
		HOperatorSet.ZoomImageSize(source, out HObject resized, Math.Max(1, width), Math.Max(1, height), "bilinear");
		return resized;
	}

	private static byte[] ResizeMask(byte[] mask, int maskWidth, int maskHeight, int width, int height)
	{
		if (mask == null || mask.Length == 0)
		{
			return null;
		}
		if (width == maskWidth && height == maskHeight)
		{
			return mask;
		}
		using HObject maskImage = InspectImageOps.ToHImage(mask, maskWidth, maskHeight);
		HOperatorSet.ZoomImageSize(maskImage, out HObject zoomed, width, height, "nearest_neighbor");
		try
		{
			return InspectImageOps.ReadBytes(zoomed, out _, out _);
		}
		finally
		{
			zoomed.Dispose();
		}
	}

	private static double[] EdgeMap(HObject image, int width, int height)
	{
		HOperatorSet.SobelAmp(image, out HObject edges, "sum_abs", 3);
		try
		{
			byte[] bytes = InspectImageOps.ReadBytes(edges, out _, out _);
			double[] values = new double[width * height];
			for (int index = 0; index < values.Length; index++)
			{
				values[index] = bytes[index];
			}
			return values;
		}
		finally
		{
			edges.Dispose();
		}
	}

	/// <summary>
	/// 切块 + 逐块打分。块网格在小块尺寸上计算；块框按 1/factor 还原到运行图像素，
	/// 块中心经检测区域（可能带角度）映射回运行图。
	/// </summary>
	private static void ScoreBlocks(
		InspectRunResult result,
		InspectOptions options,
		InspectRect detectRect,
		byte[] runPixels,
		byte[] refPixels,
		double[] refEdges,
		double[] runEdges,
		byte[] mask,
		int width,
		int height)
	{
		int blockSize = Math.Max(1, (int)Math.Round(options.EffectiveBlockSize * options.DownSampleFactor));
		int columns = Math.Max(1, (int)Math.Ceiling(width / (double)blockSize));
		int rows = Math.Max(1, (int)Math.Ceiling(height / (double)blockSize));
		double scaleBack = 1.0 / options.DownSampleFactor;
		result.InspRoi = detectRect;

		for (int rowIndex = 0; rowIndex < rows; rowIndex++)
		{
			int y0 = rowIndex * blockSize;
			int y1 = Math.Min(height, y0 + blockSize);
			for (int columnIndex = 0; columnIndex < columns; columnIndex++)
			{
				int x0 = columnIndex * blockSize;
				int x1 = Math.Min(width, x0 + blockSize);
				if (x1 <= x0 || y1 <= y0)
				{
					continue;
				}
				int validPixels = 0;
				for (int y = y0; y < y1; y++)
				{
					int rowOffset = y * width;
					for (int x = x0; x < x1; x++)
					{
						if (mask == null || mask[rowOffset + x] != 0)
						{
							validPixels++;
						}
					}
				}
				if (validPixels == 0)
				{
					continue;
				}
				double score = BlockScore(options, runPixels, refPixels, refEdges, runEdges, mask, width, x0, y0, x1, y1);
				MapCenter(detectRect, width, height, (x0 + x1) * 0.5, (y0 + y1) * 0.5, out double centerX, out double centerY);
				result.Blocks.Add(new InspectBlock
				{
					Rect = new InspectRect(centerX, centerY, (x1 - x0) * scaleBack, (y1 - y0) * scaleBack, detectRect.AngleDeg),
					Score = score
				});
			}
		}

		if (result.Blocks.Count == 0)
		{
			throw new InvalidOperationException(
				"缺陷检测有效块为 0：掩膜把检测区域全部排除，或检测区域小于一个块（检查 InputMask / BlockNum）");
		}
	}

	/// <summary>小块坐标（轴对齐、已下采样）→ 运行图像素坐标（按检测区域角度旋转）。</summary>
	private static void MapCenter(InspectRect detectRect, int width, int height, double localX, double localY,
		out double centerX, out double centerY)
	{
		double dx = localX - width / 2.0;
		double dy = localY - height / 2.0;
		double rad = detectRect.AngleDeg * Math.PI / 180.0;
		double cosine = Math.Cos(rad);
		double sine = Math.Sin(rad);
		centerX = detectRect.CenterX + dx * cosine - dy * sine;
		centerY = detectRect.CenterY + dx * sine + dy * cosine;
	}

	private static double BlockScore(
		InspectOptions options,
		byte[] runPixels,
		byte[] refPixels,
		double[] refEdges,
		double[] runEdges,
		byte[] mask,
		int width,
		int x0,
		int y0,
		int x1,
		int y1)
	{
		double threshold = options.RestrainThreshold;
		if (options.BGNoiseRestrainType == 1)
		{
			// 自动：按参考块标准差估噪声（2σ，截到 [0.01,1]）。原厂「自动」内部口径未取证。
			double mean = 0;
			double square = 0;
			int samples = 0;
			for (int y = y0; y < y1; y++)
			{
				int rowOffset = y * width;
				for (int x = x0; x < x1; x++)
				{
					if (mask != null && mask[rowOffset + x] == 0)
					{
						continue;
					}
					double value = refPixels[rowOffset + x];
					mean += value;
					square += value * value;
					samples++;
				}
			}
			mean /= samples;
			double variance = Math.Max(0, square / samples - mean * mean);
			threshold = Math.Min(1.0, Math.Max(0.01, 2.0 * Math.Sqrt(variance) / 255.0));
		}

		double deadBand = threshold * 255.0;
		double denominator = Math.Max(1.0, 255.0 - deadBand);
		bool useGray = options.FeatureType == InspectFeatureType.Gray || options.FeatureType == InspectFeatureType.Both;
		bool useEdge = options.FeatureType == InspectFeatureType.Edge || options.FeatureType == InspectFeatureType.Both;

		double grayScore = 1.0;
		if (useGray)
		{
			double sum = 0;
			int count = 0;
			for (int y = y0; y < y1; y++)
			{
				int rowOffset = y * width;
				for (int x = x0; x < x1; x++)
				{
					int index = rowOffset + x;
					if (mask != null && mask[index] == 0)
					{
						continue;
					}
					sum += Math.Max(0, Math.Abs(runPixels[index] - refPixels[index]) - deadBand);
					count++;
				}
			}
			grayScore = count == 0 ? 1.0 : Clamp01(1.0 - sum / (count * denominator));
		}

		double edgeScore = 1.0;
		if (useEdge)
		{
			double sum = 0;
			int count = 0;
			for (int y = y0; y < y1; y++)
			{
				int rowOffset = y * width;
				for (int x = x0; x < x1; x++)
				{
					int index = rowOffset + x;
					if (mask != null && mask[index] == 0)
					{
						continue;
					}
					sum += Math.Max(0, Math.Abs(runEdges[index] - refEdges[index]) - deadBand);
					count++;
				}
			}
			edgeScore = count == 0 ? 1.0 : Clamp01(1.0 - sum / (count * denominator));
		}

		if (useGray && useEdge)
		{
			return Math.Min(grayScore, edgeScore);
		}
		return useGray ? grayScore : edgeScore;
	}

	private static void Aggregate(InspectRunResult result, InspectOptions options)
	{
		double minimum = 1.0;
		foreach (InspectBlock block in result.Blocks)
		{
			minimum = Math.Min(minimum, block.Score);
		}
		result.Score = minimum;
		result.NgThreshold = options.InspectScore;
		result.InspectStatus = minimum >= options.InspectScore ? 1 : 0;
		result.Label = result.InspectStatus == 1 ? "OK" : "NG";
	}

	private static double Clamp01(double value)
	{
		if (value < 0)
		{
			return 0;
		}
		return value > 1 ? 1 : value;
	}
}
