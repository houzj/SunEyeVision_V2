using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using HalconDotNet;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Data;
using SunEyeVision.FeatureMatch.Ncc;
using SunEyeVision.ModuleControl;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.FeatureMatch.Halcon;

/// <summary>
/// 特征匹配建模引擎（HALCON 实现）。
///
/// 数据对齐：训练窗 ROI 由 FeatureMatchUI 绘制（本程序集不改其交互与语义），
/// 这里只把 <see cref="FeaturepatMatchDialogDataBase.ItemsData"/> 里的 ROI 转成 HALCON 区域：
/// - <see cref="IRectROI"/> → GenRectangle2（带角度）
/// - <see cref="ICircleROI"/> → GenCircle / 环形区域（MinRadius &gt; 0）
/// - <see cref="ISectorROI"/> → 环形区域 ∩ 扇形楔形多边形
/// - <see cref="IPolygonROI"/> → GenRegionPolygon
/// 坐标口径按平台合同 <see cref="INormalizedROI"/>：实现该标记的 ROI 存 0–1 归一化值，
/// 未实现的存像素值。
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
			GetDomainCenter(template, out double centerRow, out double centerColumn);

			// 灰度匹配（IMVSGrayMatchModuVA）走 NCC 模型族：模型字节是 NCC 容器，与形状模型不互通。
			// 该分支是本类新增的独立路径，PatE / Fast / Pyramid 三个既有分支未改。
			if (mode == FeatureMatchPatternMode.GrayVA)
			{
				data.ModelData = CreateNccPattern(template, data, options);
				return 0;
			}

			HTuple modelId = mode == FeatureMatchPatternMode.Pyramid
				? CreatePyramidModel(template, data as HPPyramidFeaturepatMatchDialogData, options)
				: CreatePatternModel(template, options);
			try
			{
				FillEdgePoints(data, modelId, centerRow, centerColumn);
				data.ModelData = SerializeModel(modelId);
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

	/// <summary>
	/// 常规特征模板（原厂 CreateDipolePatE）：训练窗没有金字塔层级/对比度设置，
	/// 这两项按 HALCON <c>"auto"</c>；angleStep/optimization/metric/minContrast 与金字塔分支
	/// 同源取运行页参数——极向是建模期参数，写死 <c>use_polarity</c> 会让运行页改极向不生效，
	/// 并与查找端 <c>find_shape_model</c> 的 metric 不一致（HALCON 直接报错）。
	/// </summary>
	private static HTuple CreatePatternModel(HObject template, FeatureMatchTrainOptions options)
	{
		BuildCommonTrainParams(options, out HTuple angleStep, out HTuple optimization,
			out string metric, out HTuple minContrast);
		HOperatorSet.CreateShapeModel(template, "auto", -Math.PI, 2 * Math.PI, angleStep,
			optimization, metric, "auto", minContrast, out HTuple modelId);
		return modelId;
	}

	/// <summary>
	/// 轮廓匹配模板（原厂 CreateDipolePyramid → HALCON 标准形状模型 <c>create_shape_model</c>）：
	/// 金字塔层数与对比度默认 <c>"auto"</c>（训练窗手动项给出具体值时按给定值），不做缩放搜索。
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
			// HALCON create_shape_model 的 numLevels 是「金字塔最大层数」单值
			// （libs/halcon/net/halcondotnetxl.xml:19985 "Maximum number of pyramid levels"）。
			// 传两值 [层数, -返回层] 会在本机 HALCON 报 #1401（控制参数 1 值数量错）。
			// 「返回层数」属于查找期参数（find_shape_model 的 numLevels 第二值），不参与建模。
			if (pyramid.PyramidScaleFlag == 0)
			{
				numLevels = new HTuple(pyramid.PyramidScaleLevel);
			}
			// 「对比度」手动即 HALCON 的 contrast：滞后阈值两项取同一值，
			// 「最小尺寸」手动时作为第三值（对象最小尺寸）。数量 1–3 均合法。
			if (pyramid.EdgeThresholdFlag == 0)
			{
				contrast = pyramid.ChainFlag == 0
					? new HTuple(pyramid.EdgeThreshold, pyramid.EdgeThreshold, pyramid.MinChainLen)
					: new HTuple(pyramid.EdgeThreshold);
			}
		}

		string metric;
		BuildCommonTrainParams(options, out HTuple angleStep, out HTuple optimization,
			out metric, out HTuple minContrast);

		HOperatorSet.CreateShapeModel(template, numLevels, -Math.PI, 2 * Math.PI, angleStep,
			optimization, metric, contrast, minContrast, out HTuple modelId);
		return modelId;
	}

	/// <summary>
	/// 两条建模分支共用的训练期参数：角度步长 / 优化档 / 极向(metric) / 最小对比度。
	/// 全部来自运行页参数快照（0 或 null = HALCON <c>"auto"</c>），校验不合法直接抛错。
	/// </summary>
	private static void BuildCommonTrainParams(FeatureMatchTrainOptions options,
		out HTuple angleStep, out HTuple optimization, out string metric, out HTuple minContrast)
	{
		if (options.AngleStepDegrees.HasValue && options.AngleStepDegrees.Value <= 0)
		{
			throw new InvalidOperationException($"建模失败：角度步长必须大于 0（当前 {options.AngleStepDegrees.Value} 度）");
		}
		if (options.MinContrast.HasValue && (options.MinContrast.Value < 1 || options.MinContrast.Value > 255))
		{
			throw new InvalidOperationException($"建模失败：最小对比度必须在 1–255（当前 {options.MinContrast.Value}）");
		}
		angleStep = options.AngleStepDegrees.HasValue
			? new HTuple(options.AngleStepDegrees.Value * Math.PI / 180.0)
			: new HTuple("auto");
		optimization = new HTuple(ToOptimization(options.Optimization));
		metric = ToMetric(options.Polarity);
		minContrast = options.MinContrast.HasValue ? new HTuple(options.MinContrast.Value) : new HTuple("auto");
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
		// 灰度匹配模型（本方 NCC 容器）不能按形状模型反序列化，先按容器头分流。
		if (HalconNccMatchModel.IsContainer(data))
		{
			HTuple nccModelId = HalconNccMatchModel.Deserialize(data, out _);
			HOperatorSet.ClearNccModel(nccModelId);
			target.ModelData = data;
			return true;
		}
		// 反序列化用于校验字节有效（模型句柄只在本次调用有效，持久化保存的是字节本身）。
		HTuple modelId = DeserializeModel(data);
		HOperatorSet.ClearShapeModel(modelId);
		target.ModelData = data;
		return true;
	}

	/// <summary>
	/// 灰度匹配的 NCC 建模（原厂 CreateGrayPatEVA 在本仓的等价实现）。
	///
	/// 与形状模型分支的差别：
	/// - 建模参数取 <see cref="FeatureMatchTrainOptions"/> 里的 NCC 专有项（金字塔自动/手动、模型角度、匹配极性）；
	/// - 模型字节是本方 NCC 容器（见 <see cref="HalconNccMatchModel"/>），不是 HALCON 形状模型字节；
	/// - NCC 模型没有轮廓，不写 PointsData（<c>FillEdgePoints</c> 只对形状模型有意义）。
	/// </summary>
	private static byte[] CreateNccPattern(HObject template, FeaturepatMatchDialogDataBase data,
		FeatureMatchTrainOptions options)
	{
		if (options.AngleStepDegrees.HasValue && options.AngleStepDegrees.Value <= 0)
		{
			throw new InvalidOperationException($"建模失败：角度步长必须大于 0（当前 {options.AngleStepDegrees.Value} 度）");
		}
		HalconNccMatchModel.NccTrainOptions ncc = new HalconNccMatchModel.NccTrainOptions
		{
			AutoPyramidLevel = options.NccAutoPyramidLevel,
			PyramidLevel = options.NccPyramidLevel,
			AngleStartDeg = options.NccAngleStartDegrees,
			AngleEndDeg = options.NccAngleEndDegrees,
			AngleStepDeg = options.AngleStepDegrees ?? new HalconNccMatchModel.NccTrainOptions().AngleStepDeg,
			MatchingPolarity = options.MatchingPolarity
		};
		// 原厂模板基准点（FixPointX/Y，像素）；两者都为 0 视为未设置，按区域重心。
		if (Math.Abs(data.FixPointX) > 1e-9 || Math.Abs(data.FixPointY) > 1e-9)
		{
			ncc.FixPointRow = data.FixPointY;
			ncc.FixPointColumn = data.FixPointX;
		}
		return HalconNccMatchModel.Create(template, ncc, out _);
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

	/// <summary>
	/// 单个 ROI → HALCON 区域。
	/// 训练窗可绘制的 ROI 共四类，分别实现 <see cref="IRectROI"/>、<see cref="ICircleROI"/>、
	/// <see cref="ISectorROI"/>、<see cref="IPolygonROI"/>（见 HPFeaturepatMatchDialogUI.cs:1540-1549）。
	/// 坐标口径以 <see cref="INormalizedROI"/> 为准：实现该标记的 ROI 存归一化值
	/// （X 相对宽、Y 相对高、宽/半径相对宽、高相对高，见 RectROI.cs:265-272、
	/// CircleROI.cs:164-170、PolygonROI.cs:252-267、SectorROI.cs:446-454），其余存像素值。
	/// </summary>
	private static HObject ToRegion(IROI item, int width, int height)
	{
		bool normalized = item is INormalizedROI;
		if (item is IRectROI rect)
		{
			Point center = ToPixel(rect.CenterPoint, normalized, width, height);
			double w = ToPixelX(rect.Width, normalized, width);
			double h = ToPixelY(rect.Height, normalized, height);
			// WPF 角度以度为单位、屏幕顺时针为正，与 HALCON (row, col) 下的 phi 同向。
			HOperatorSet.GenRectangle2(out HObject region, center.Y, center.X,
				rect.Angle * Math.PI / 180.0, w / 2.0, h / 2.0);
			return region;
		}
		if (item is ISectorROI sector)
		{
			return ToSectorRegion(sector, normalized, width, height);
		}
		if (item is ICircleROI circle)
		{
			Point center = ToPixel(circle.CenterPoint, normalized, width, height);
			double radius = ToPixelX(circle.Radius, normalized, width);
			double minRadius = ToPixelX(circle.MinRadius, normalized, width);
			return ToRingRegion(center, minRadius, radius);
		}
		if (item is IPolygonROI polygon && polygon.PolygonPoints != null && polygon.PolygonPoints.Count >= 3)
		{
			double[] rows = new double[polygon.PolygonPoints.Count];
			double[] cols = new double[polygon.PolygonPoints.Count];
			for (int i = 0; i < polygon.PolygonPoints.Count; i++)
			{
				Point p = ToPixel(polygon.PolygonPoints[i], normalized, width, height);
				rows[i] = p.Y;
				cols[i] = p.X;
			}
			HOperatorSet.GenRegionPolygon(out HObject region, new HTuple(rows), new HTuple(cols));
			return region;
		}
		// 未支持的 ROI 类型明确报错，不静默忽略（否则模型会漏掉该区域，训练结果错但看不出来）。
		throw new NotSupportedException($"暂不支持的 ROI 类型：{item.GetType().Name}（需要在 ROI→HALCON 对齐中补充）");
	}

	/// <summary>扇环：环形区域 ∩ 扇形楔形；HALCON 没有直接算子，用中心点＋外弧采样多边形求交。</summary>
	private static HObject ToSectorRegion(ISectorROI sector, bool normalized, int width, int height)
	{
		Point center = ToPixel(sector.CenterPoint, normalized, width, height);
		double radius = ToPixelX(sector.Radius, normalized, width);
		double minRadius = ToPixelX(sector.MinRadius, normalized, width);
		HObject ring = ToRingRegion(center, minRadius, radius);
		// AngleRange 取值为 (0,360]：360 表示整圈（起点＝终点），无需再切楔形。
		double sweep = sector.AngleRange;
		if (sweep <= 0.0)
		{
			ring.Dispose();
			throw new InvalidOperationException("扇形 ROI 的角度范围为 0，无法生成区域");
		}
		if (sweep >= 360.0)
		{
			return ring;
		}
		double start = sector.StartAngle * Math.PI / 180.0;
		double arc = sweep * Math.PI / 180.0;
		// 楔形半径外扩，保证楔形完全覆盖环形外沿，求交结果只由环形的角度范围决定。
		double cover = radius * 1.1 + 2.0;
		int steps = Math.Max(2, (int)Math.Ceiling(sweep / 2.0));
		double[] rows = new double[steps + 2];
		double[] cols = new double[steps + 2];
		rows[0] = center.Y;
		cols[0] = center.X;
		for (int i = 0; i <= steps; i++)
		{
			double angle = start + arc * i / steps;
			rows[i + 1] = center.Y + cover * Math.Sin(angle);
			cols[i + 1] = center.X + cover * Math.Cos(angle);
		}
		HOperatorSet.GenRegionPolygon(out HObject wedge, new HTuple(rows), new HTuple(cols));
		HOperatorSet.Intersection(ring, wedge, out HObject sectorRegion);
		ring.Dispose();
		wedge.Dispose();
		return sectorRegion;
	}

	/// <summary>圆 / 环：内半径 &gt; 0 时取内外圆差集，否则取实心圆。</summary>
	private static HObject ToRingRegion(Point center, double minRadius, double radius)
	{
		HOperatorSet.GenCircle(out HObject outer, center.Y, center.X, radius);
		if (!(minRadius > 0.0 && minRadius < radius))
		{
			return outer;
		}
		HOperatorSet.GenCircle(out HObject inner, center.Y, center.X, minRadius);
		HOperatorSet.Difference(outer, inner, out HObject ring);
		outer.Dispose();
		inner.Dispose();
		return ring;
	}

	/// <summary>ROI 坐标 → 像素：实现 <see cref="INormalizedROI"/> 的按宽高换算。</summary>
	private static Point ToPixel(Point p, bool normalized, int width, int height)
	{
		return normalized ? new Point(p.X * width, p.Y * height) : p;
	}

	/// <summary>ROI 横向长度 → 像素：归一口径相对图像宽（平台按 Width 归一化半径与宽度）。</summary>
	private static double ToPixelX(double value, bool normalized, int width)
	{
		return normalized ? value * width : value;
	}

	/// <summary>ROI 纵向长度 → 像素：归一口径相对图像高。</summary>
	private static double ToPixelY(double value, bool normalized, int height)
	{
		return normalized ? value * height : value;
	}

	/// <summary>
	/// 模型域的重心：HALCON 形状模型以建模时的域重心作参考点。
	/// <c>GetShapeModelContours</c> 返回的轮廓坐标相对该点，<c>FindShapeModel</c> 返回的
	/// row/column 也是该点在搜索图中的位置；<c>GetShapeModelOrigin</c> 默认只回报 (0,0)
	/// （它是相对默认参考点的偏移量），不能拿来当图像坐标。
	/// 实测：矩形域时重心等于外接框中心，多 ROI 合并出的不规则域时等于面积重心，
	/// 与 <c>AreaCenter</c> 结果一致。
	/// </summary>
	private static void GetDomainCenter(HObject template, out double centerRow, out double centerColumn)
	{
		HOperatorSet.GetDomain(template, out HObject domain);
		try
		{
			HOperatorSet.AreaCenter(domain, out HTuple area, out HTuple row, out HTuple column);
			using (area)
			{
				using (row)
				{
					using (column)
					{
						centerRow = row.D;
						centerColumn = column.D;
					}
				}
			}
		}
		finally
		{
			domain.Dispose();
		}
	}

	/// <summary>
	/// 把模型一级轮廓回填到训练窗的边点集合。
	/// 原厂同样是「建模算法写回 <c>PointsData</c>，训练窗统一绘制」（HPFeaturepatMatchDialogUI.cs:1738-1763 的
	/// <c>RefreshPoints</c> 只消费 PointsData，不自行推导轮廓），因此显示不另造一条链路。
	/// 轮廓坐标以模型域重心为原点，加上 <paramref name="centerRow"/>/<paramref name="centerColumn"/>
	/// 才落回训练图像的实际位置。
	/// </summary>
	private static void FillEdgePoints(FeaturepatMatchDialogDataBase data, HTuple modelId,
		double centerRow, double centerColumn)
	{
		HOperatorSet.GetShapeModelContours(out HObject contours, modelId, 1);
		try
		{
			HOperatorSet.CountObj(contours, out HTuple contourCount);
			int count;
			using (contourCount)
			{
				count = contourCount.I;
			}
			data.PointsData.Clear();
			for (int index = 1; index <= count; index++)
			{
				HOperatorSet.SelectObj(contours, out HObject contour, index);
				try
				{
					HOperatorSet.GetContourXld(contour, out HTuple rows, out HTuple columns);
					using (rows)
					{
						using (columns)
						{
							for (int i = 0; i < rows.Length; i++)
							{
								data.PointsData.Add(new MVBPATMATCH_EDGEPOINT_OUT
								{
									x = (float)(columns[i].D + centerColumn),
									y = (float)(rows[i].D + centerRow)
								});
							}
						}
					}
				}
				finally
				{
					contour.Dispose();
				}
			}
		}
		finally
		{
			contours.Dispose();
		}
	}

	/// <summary>
	/// 模型句柄 → 可持久化字节。
	/// HALCON 的 <c>SerializeShapeModel</c> 输出是「序列化项句柄」而不是整数元组
	/// （libs/halcon/net/halcondotnetxl.xml:38092-38096），因此按句柄取数据指针复制，
	/// 不能把句柄当数字逐项读出（会报 Implicit access to handle as number）。
	/// </summary>
	private static byte[] SerializeModel(HTuple modelId)
	{
		HOperatorSet.SerializeShapeModel(modelId, out HTuple item);
		try
		{
			HOperatorSet.GetSerializedItemPtr(item, out HTuple pointer, out HTuple size);
			using (pointer)
			{
				using (size)
				{
					int length = size.I;
					if (length <= 0)
					{
						throw new InvalidOperationException("形状模型序列化结果为空");
					}
					byte[] bytes = new byte[length];
					Marshal.Copy(pointer.IP, bytes, 0, length);
					return bytes;
				}
			}
		}
		finally
		{
			HOperatorSet.ClearSerializedItem(item);
			item.Dispose();
		}
	}

	/// <summary>可持久化字节 → 模型句柄；调用方负责 <see cref="HOperatorSet.ClearShapeModel"/>。</summary>
	private static HTuple DeserializeModel(byte[] data)
	{
		IntPtr buffer = Marshal.AllocHGlobal(data.Length);
		try
		{
			Marshal.Copy(data, 0, buffer, data.Length);
			using (HTuple pointer = new HTuple(buffer))
			{
				using (HTuple size = new HTuple(data.Length))
				{
					HOperatorSet.CreateSerializedItemPtr(pointer, size, "true", out HTuple item);
					try
					{
						HOperatorSet.DeserializeShapeModel(item, out HTuple modelId);
						return modelId;
					}
					finally
					{
						HOperatorSet.ClearSerializedItem(item);
						item.Dispose();
					}
				}
			}
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}
}
