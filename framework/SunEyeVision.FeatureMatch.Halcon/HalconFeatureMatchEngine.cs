using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using HalconDotNet;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Data;
using SunEyeVision.ModuleControl;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.FeatureMatch.Halcon;

/// <summary>
/// 特征匹配建模引擎（HALCON 实现）。
///
/// 数据对齐：原厂 ROI 由 FeatureMatchUI 绘制（本程序集不改其交互与语义），
/// 这里只把 <see cref="FeaturepatMatchDialogDataBase.ItemsData"/> 里的形状转成 HALCON 区域：
/// - <see cref="ICircle"/> → GenCircle
/// - <see cref="IRectangle"/> → GenRectangle2（带角度）
/// - <see cref="IPolygon"/> → GenRegionPolygon
/// 坐标口径：ROI 允许归一化（0–1）或像素两种，按最大坐标判定后统一换算成像素。
/// 建模参数按 HALCON 惯例取值：全角度范围（-π..π）、auto 金字塔层级、use_polarity 度量。
/// </summary>
public sealed class HalconFeatureMatchEngine : IFeatureMatchModelEngine
{
	/// <inheritdoc/>
	public int CreatePattern(object modelData, FeatureMatchPatternMode mode, FeatureMatchTrainOptions options)
	{
		if (!(modelData is FeaturepatMatchDialogDataBase data))
		{
			throw new ArgumentException($"建模数据必须是 {nameof(FeaturepatMatchDialogDataBase)}", nameof(modelData));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options), "建模参数快照不能为空");
		}
		ImageData image = data.CurImageDataA ?? throw new InvalidOperationException("没有用于建模的图像（CurImageData 为空）");

		HObject halconImage = ToHImage(image);
		HObject region = null;
		HObject reduced = null;
		try
		{
			region = BuildRegion(data.ItemsData, image.Width, image.Height);
			HObject template = halconImage;
			if (region != null)
			{
				HOperatorSet.ReduceDomain(halconImage, region, out reduced);
				template = reduced;
			}

			HTuple modelId = mode == FeatureMatchPatternMode.Pyramid
				? CreatePyramidModel(template, data as HPPyramidFeaturepatMatchDialogData, options)
				: CreatePatternModel(template);
			try
			{
				HOperatorSet.SerializeShapeModel(modelId, out HTuple serialized);
				data.ModelData = HTupleToBytes(serialized);
			}
			finally
			{
				HOperatorSet.ClearShapeModel(modelId);
			}
			return 0;
		}
		finally
		{
			reduced?.Dispose();
			region?.Dispose();
			halconImage.Dispose();
		}
	}

	/// <summary>常规特征模板（原厂 CreateDipolePatE）：全角度范围 + auto 金字塔。</summary>
	private static HTuple CreatePatternModel(HObject template)
	{
		HOperatorSet.CreateShapeModel(template, "auto", -Math.PI, 2 * Math.PI, "auto", "auto",
			"use_polarity", "auto", "auto", out HTuple modelId);
		return modelId;
	}

	/// <summary>
	/// 轮廓匹配模板（原厂 CreateDipolePyramid → HALCON 各向异性形状模型）：
	/// 用各向异性族统一「统一缩放」与「XY 分离缩放」两种模式，匹配端固定用 FindAnisoShapeModel，
	/// 建模与查找因此始终成对，不会出现「按普通模型建、按缩放模型找」这类 HALCON 直接报错的组合。
	///
	/// 角度范围固定 -180°..180°：训练窗没有角度项，运行页的角度可随时改；
	/// HALCON 要求查找范围落在建模范围内，固定全角后改角度就不必重训。
	/// </summary>
	private static HTuple CreatePyramidModel(HObject template, HPPyramidFeaturepatMatchDialogData pyramid,
		FeatureMatchTrainOptions options)
	{
		HTuple numLevels = "auto";
		HTuple contrast = "auto";
		if (pyramid != null)
		{
			// 原厂训练窗「金字塔尺度」手动模式：层数 + 返回层（HALCON 两值写法 = [最大层, -最低层]）。
			if (pyramid.PyramidScaleFlag == 0)
			{
				numLevels = new HTuple(pyramid.PyramidScaleLevel, -pyramid.PyramidScaleRLevel);
			}
			// 原厂训练窗「阈值模式」手动模式：边缘阈值就是 HALCON 的 contrast；
			// 链长手动时把最小链长作为 contrast 的第三个值（对象最小尺寸）。
			if (pyramid.EdgeThresholdFlag == 0)
			{
				contrast = pyramid.ChainFlag == 0
					? new HTuple(pyramid.EdgeThreshold, pyramid.EdgeThreshold, pyramid.MinChainLen)
					: new HTuple(pyramid.EdgeThreshold);
			}
		}

		double rMin;
		double rMax;
		double cMin;
		double cMax;
		if (options.RangeScaleType == 0)
		{
			rMin = options.ScaleStart;
			rMax = options.ScaleEnd;
			cMin = options.ScaleStart;
			cMax = options.ScaleEnd;
		}
		else
		{
			rMin = options.ScaleXStart;
			rMax = options.ScaleXEnd;
			cMin = options.ScaleYStart;
			cMax = options.ScaleYEnd;
		}
		ValidateScaleRange(rMin, rMax, "行方向（X）");
		ValidateScaleRange(cMin, cMax, "列方向（Y）");

		string metric = ToMetric(options.Polarity);

		// 运行页高级参数：未开（null）时按 HALCON 的 "auto"，行为与不暴露时一致。
		if (options.AngleStepDegrees.HasValue && options.AngleStepDegrees.Value <= 0)
		{
			throw new InvalidOperationException($"建模失败：角度步长必须大于 0（当前 {options.AngleStepDegrees.Value} 度）");
		}
		ValidateScaleStep(options.ScaleXStep, "行方向（X）缩放步长");
		ValidateScaleStep(options.ScaleYStep, "列方向（Y）缩放步长");
		if (options.MinContrast.HasValue && (options.MinContrast.Value < 1 || options.MinContrast.Value > 255))
		{
			throw new InvalidOperationException($"建模失败：最小对比度必须在 1–255（当前 {options.MinContrast.Value}）");
		}

		HTuple angleStep = options.AngleStepDegrees.HasValue
			? new HTuple(options.AngleStepDegrees.Value * Math.PI / 180.0)
			: new HTuple("auto");
		HTuple scaleRStep = options.ScaleXStep.HasValue ? new HTuple(options.ScaleXStep.Value) : new HTuple("auto");
		HTuple scaleCStep = options.ScaleYStep.HasValue ? new HTuple(options.ScaleYStep.Value) : new HTuple("auto");
		HTuple optimization = new HTuple(ToOptimization(options.Optimization));
		HTuple minContrast = options.MinContrast.HasValue ? new HTuple(options.MinContrast.Value) : new HTuple("auto");

		HOperatorSet.CreateAnisoShapeModel(template, numLevels, -Math.PI, 2 * Math.PI, angleStep,
			rMin, rMax, scaleRStep, cMin, cMax, scaleCStep, optimization, metric, contrast, minContrast,
			out HTuple modelId);
		return modelId;
	}

	/// <summary>优化档 → HALCON optimization 字符串；不接受未定义值。</summary>
	private static string ToOptimization(int optimization)
	{
		switch (optimization)
		{
			case 0:
				return "auto";
			case 1:
				return "none";
			case 2:
				return "point_reduction_low";
			case 3:
				return "point_reduction_medium";
			case 4:
				return "point_reduction_high";
			default:
				throw new InvalidOperationException($"优化档取值 {optimization} 不是支持的取值（0 自动 / 1 无 / 2 低 / 3 中 / 4 高）");
		}
	}

	/// <summary>缩放步长校验：给了就必须大于 0（null 表示 auto）。</summary>
	private static void ValidateScaleStep(double? step, string direction)
	{
		if (step.HasValue && step.Value <= 0)
		{
			throw new InvalidOperationException($"建模失败：{direction}必须大于 0（当前 {step.Value}）");
		}
	}

	/// <summary>极向（原厂 Polarity）→ HALCON metric；四个取值一一对应，不接受未定义值。</summary>
	private static string ToMetric(int polarity)
	{
		switch (polarity)
		{
			case 0:
				return "ignore_global_polarity";
			case 1:
				return "use_polarity";
			case 2:
				return "ignore_local_polarity";
			case 3:
				return "ignore_color_polarity";
			default:
				throw new InvalidOperationException($"极向取值 {polarity} 不是支持的取值（0 忽略全局 / 1 考虑 / 2 忽略局部 / 3 忽略颜色）");
		}
	}

	/// <summary>缩放范围校验：HALCON 要求 0 &lt; min ≤ max，且原厂控件只给到 0.1–10。</summary>
	private static void ValidateScaleRange(double min, double max, string direction)
	{
		if (min <= 0 || max <= 0)
		{
			throw new InvalidOperationException($"建模失败：{direction}缩放范围必须大于 0（当前 {min}–{max}）");
		}
		if (min > max)
		{
			throw new InvalidOperationException($"建模失败：{direction}缩放下限不能大于上限（当前 {min}–{max}）");
		}
	}

	/// <inheritdoc/>
	public bool CreatePatternByFeatureData(byte[] data, object modelData)
	{
		if (data == null || data.Length == 0)
		{
			throw new ArgumentException("模型数据为空", nameof(data));
		}
		if (!(modelData is FeaturepatMatchDialogDataBase target))
		{
			throw new ArgumentException($"建模数据必须是 {nameof(FeaturepatMatchDialogDataBase)}", nameof(modelData));
		}
		// 反序列化用于校验字节有效（模型句柄只在本次调用有效，持久化保存的是字节本身）。
		HTuple serialized = BytesToHTuple(data);
		HOperatorSet.DeserializeShapeModel(serialized, out HTuple modelId);
		HOperatorSet.ClearShapeModel(modelId);
		target.ModelData = data;
		return true;
	}

	/// <summary>把 MONO8 图像转成 HALCON 图像；调用方负责释放。</summary>
	private static HObject ToHImage(ImageData image)
	{
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("图像数据为空");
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
	/// 由原厂 ROI 集合构建 HALCON 区域：Sign != false 的并入，Sign == false 的扣除。
	/// 无有效 ROI 时返回 null（由 HALCON 用整幅图建模）。
	/// </summary>
	private static HObject BuildRegion(IEnumerable<IROI> items, int width, int height)
	{
		HObject union = null;
		HObject exclude = null;
		if (items == null)
		{
			return null;
		}
		foreach (IROI item in items)
		{
			bool included = !(item is IROISign sign) || sign.Sign != false;
			HObject shape = ToRegion(item, width, height);
			if (shape == null)
			{
				continue;
			}
			HObject merged;
			if (included)
			{
				if (union == null)
				{
					union = shape;
					continue;
				}
				HOperatorSet.Union2(union, shape, out merged);
				union.Dispose();
				shape.Dispose();
				union = merged;
			}
			else
			{
				if (exclude == null)
				{
					exclude = shape;
					continue;
				}
				HOperatorSet.Union2(exclude, shape, out merged);
				exclude.Dispose();
				shape.Dispose();
				exclude = merged;
			}
		}

		if (union != null && exclude != null)
		{
			HOperatorSet.Difference(union, exclude, out HObject diff);
			union.Dispose();
			exclude.Dispose();
			return diff;
		}
		exclude?.Dispose();
		return union;
	}

	/// <summary>单个 ROI → HALCON 区域；坐标先对齐到像素口径。</summary>
	private static HObject ToRegion(IROI item, int width, int height)
	{
		if (item is ICircle circle)
		{
			Point center = Align(circle.CenterPoint, width, height);
			double radius = AlignLength(circle.Radius, width, height);
			HOperatorSet.GenCircle(out HObject region, center.Y, center.X, radius);
			return region;
		}
		if (item is IRectangle rect)
		{
			Point center = Align(rect.CenterPoint, width, height);
			double w = AlignLength(rect.Width, width, height);
			double h = AlignLength(rect.Height, width, height);
			HOperatorSet.GenRectangle2(out HObject region, center.Y, center.X,
				rect.Angle * Math.PI / 180.0, w / 2.0, h / 2.0);
			return region;
		}
		if (item is IPolygon polygon && polygon.Points != null && polygon.Points.Count >= 3)
		{
			double[] rows = new double[polygon.Points.Count];
			double[] cols = new double[polygon.Points.Count];
			for (int i = 0; i < polygon.Points.Count; i++)
			{
				Point p = Align(polygon.Points[i], width, height);
				rows[i] = p.Y;
				cols[i] = p.X;
			}
			HOperatorSet.GenRegionPolygon(out HObject region, new HTuple(rows), new HTuple(cols));
			return region;
		}
		// 未支持的 ROI 类型明确报错，不静默忽略（否则模型会漏掉该区域，训练结果错但看不出来）。
		throw new NotSupportedException($"暂不支持的 ROI 类型：{item.GetType().Name}（需要在 ROI→HALCON 对齐中补充）");
	}

	/// <summary>坐标对齐：ROI 若为归一化值（0–1）则换算为像素。</summary>
	private static Point Align(Point p, int width, int height)
	{
		if (p.X <= 1.5 && p.Y <= 1.5 && width > 2 && height > 2)
		{
			return new Point(p.X * width, p.Y * height);
		}
		return p;
	}

	/// <summary>长度对齐：与坐标同一口径（归一化时按较长边换算）。</summary>
	private static double AlignLength(double value, int width, int height)
	{
		if (value <= 1.5 && width > 2 && height > 2)
		{
			return value * Math.Max(width, height);
		}
		return value;
	}

	private static byte[] HTupleToBytes(HTuple tuple)
	{
		byte[] result = new byte[tuple.Length];
		for (int i = 0; i < tuple.Length; i++)
		{
			result[i] = (byte)tuple[i].I;
		}
		return result;
	}

	private static HTuple BytesToHTuple(byte[] data)
	{
		int[] values = new int[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			values[i] = data[i];
		}
		return new HTuple(values);
	}
}
