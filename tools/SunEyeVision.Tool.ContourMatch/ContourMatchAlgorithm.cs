using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ContourMatch;

/// <summary>
/// 轮廓匹配算法（HALCON 链路，不经 CvEngine）。
///
/// 建模与匹配固定成对使用各向异性形状模型族：
/// 建模 <see cref="HOperatorSet.CreateAnisoShapeModel"/>，匹配 <see cref="HOperatorSet.FindAnisoShapeModel"/> /
/// <see cref="HOperatorSet.FindAnisoShapeModels"/>。HALCON 不允许「按某种方式建、按另一种方式找」，
/// 统一到一族就不会出现这类运行时错误；统一缩放只是行/列缩放范围相同的特例。
/// </summary>
internal sealed class ContourMatchAlgorithm
{
	/// <summary>把 MONO8 图像数据转成 HALCON 图像；调用方负责释放返回对象。</summary>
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

	/// <summary>
	/// 还原训练时保存的模型字节（<see cref="HOperatorSet.SerializeShapeModel"/> 的输出）。
	/// HALCON 的序列化产物是「序列化项句柄」，从字节还原须先按数据指针重建句柄再反序列化
	/// （libs/halcon/net/halcondotnetxl.xml:34552-34562、38082-38096）；
	/// 字节格式是本方 HALCON 序列化结果，不与原厂模型文件互通。
	/// </summary>
	public static HTuple DeserializeModel(byte[] data)
	{
		if (data == null || data.Length == 0)
		{
			throw new InvalidOperationException("模型数据为空，无法还原形状模板");
		}
		IntPtr buffer = Marshal.AllocHGlobal(data.Length);
		try
		{
			Marshal.Copy(data, 0, buffer, data.Length);
			using HTuple pointer = new HTuple(buffer);
			using HTuple size = new HTuple(data.Length);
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
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>在图像中查找单个模板，返回按分数排序的匹配结果。</summary>
	public static List<ContourMatchResult> Find(HObject image, HTuple modelId, ContourMatchSearch search)
	{
		ApplyTimeOut(modelId, search.TimeOutMs);
		HOperatorSet.FindAnisoShapeModel(image, modelId, search.AngleStartRad, search.AngleExtentRad,
			search.ScaleRMin, search.ScaleRMax, search.ScaleCMin, search.ScaleCMax,
			search.MinScore, search.MaxMatches, search.MaxOverlap, search.SubPixel, search.NumLevels,
			search.Greediness, out HTuple rows, out HTuple columns, out HTuple angles,
			out HTuple scaleRows, out HTuple scaleColumns, out HTuple scores);

		return ToResults(rows, columns, angles, scaleRows, scaleColumns, scores, null,
			new[] { MeasureModel(modelId) });
	}

	/// <summary>
	/// 一次匹配多个模板：跨模板的重叠抑制由 HALCON 按 maxOverlap 统一处理（原厂
	/// <c>UseMatchAllMode</c> + <c>MultiModelMaxOverlap</c> 的对应能力），返回结果带命中的模型序号。
	/// </summary>
	public static List<ContourMatchResult> FindMany(HObject image, HTuple[] modelIds, ContourMatchSearch search)
	{
		if (modelIds == null || modelIds.Length == 0)
		{
			throw new InvalidOperationException("多模板匹配至少需要一个模板");
		}
		foreach (HTuple modelId in modelIds)
		{
			ApplyTimeOut(modelId, search.TimeOutMs);
		}
		HOperatorSet.FindAnisoShapeModels(image, new HTuple(modelIds), search.AngleStartRad, search.AngleExtentRad,
			search.ScaleRMin, search.ScaleRMax, search.ScaleCMin, search.ScaleCMax,
			search.MinScore, search.MaxMatches, search.MaxOverlap, search.SubPixel, search.NumLevels,
			search.Greediness, out HTuple rows, out HTuple columns, out HTuple angles,
			out HTuple scaleRows, out HTuple scaleColumns, out HTuple scores, out HTuple modelIndex);

		ModelExtent[] extents = new ModelExtent[modelIds.Length];
		for (int i = 0; i < modelIds.Length; i++)
		{
			extents[i] = MeasureModel(modelIds[i]);
		}
		return ToResults(rows, columns, angles, scaleRows, scaleColumns, scores, modelIndex, extents);
	}

	/// <summary>
	/// 超时：HALCON 的时间限制通过模型参数设置（毫秒，0 = 不限），不是查找算子的形参。
	/// </summary>
	private static void ApplyTimeOut(HTuple modelId, int timeoutMs)
	{
		if (timeoutMs > 0)
		{
			HOperatorSet.SetShapeModelParam(modelId, "timeout", timeoutMs);
		}
	}

	/// <summary>
	/// 模型在参考尺度（1.0）下的外接框尺寸：结果框宽高 = 该尺寸 × 对应方向的匹配缩放。
	/// 多模板时各模板尺寸不同，取第一个仅为占位，调用方会按命中模型回填尺寸。
	/// </summary>
	private static ModelExtent MeasureModel(HTuple modelId)
	{
		HOperatorSet.GetShapeModelContours(out HObject contours, modelId, 1);
		try
		{
			HOperatorSet.SmallestRectangle1Xld(contours, out HTuple row1, out HTuple column1,
				out HTuple row2, out HTuple column2);
			return new ModelExtent
			{
				Width = Math.Abs(column2[0].D - column1[0].D),
				Height = Math.Abs(row2[0].D - row1[0].D)
			};
		}
		finally
		{
			contours.Dispose();
		}
	}

	private static List<ContourMatchResult> ToResults(HTuple rows, HTuple columns, HTuple angles,
		HTuple scaleRows, HTuple scaleColumns, HTuple scores, HTuple modelIndex, ModelExtent[] extents)
	{
		List<ContourMatchResult> results = new List<ContourMatchResult>();
		if (rows == null || rows.Length == 0)
		{
			return results;
		}
		for (int i = 0; i < rows.Length; i++)
		{
			double scaleRow = scaleRows[i].D;
			double scaleColumn = scaleColumns[i].D;
			int index = modelIndex == null ? 0 : modelIndex[i].I;
			ModelExtent extent = extents[index];
			results.Add(new ContourMatchResult
			{
				CenterX = columns[i].D,
				CenterY = rows[i].D,
				AngleDeg = (angles[i].D * 180.0) / Math.PI,
				Score = scores[i].D,
				// X（列方向）与 Y（行方向）分别对应原厂 MatchScaleX / MatchScaleY。
				ScaleX = scaleColumn,
				ScaleY = scaleRow,
				Scale = (scaleRow + scaleColumn) / 2.0,
				Width = extent.Width * scaleColumn,
				Height = extent.Height * scaleRow,
				ModelIndex = index
			});
		}
		return results;
	}

	/// <summary>模型参考尺度下的外接框（像素）。</summary>
	private readonly struct ModelExtent
	{
		public double Width { get; init; }

		public double Height { get; init; }
	}
}

/// <summary>
/// 单次匹配的查找参数，字段与 HALCON 查找算子形参一一对应，
/// 按原厂参数名取值后由此对象携带，不在算子调用处写死。
/// </summary>
internal sealed class ContourMatchSearch
{
	/// <summary>角度起点（度），对应 angleStart。</summary>
	public double AngleStartDeg { get; set; }

	/// <summary>角度终点（度），对应 angleStart + angleExtent。</summary>
	public double AngleEndDeg { get; set; }

	/// <summary>行方向（Y）最小缩放，对应 scaleRMin。</summary>
	public double ScaleRMin { get; set; } = 1.0;

	/// <summary>行方向（Y）最大缩放，对应 scaleRMax。</summary>
	public double ScaleRMax { get; set; } = 1.0;

	/// <summary>列方向（X）最小缩放，对应 scaleCMin。</summary>
	public double ScaleCMin { get; set; } = 1.0;

	/// <summary>列方向（X）最大缩放，对应 scaleCMax。</summary>
	public double ScaleCMax { get; set; } = 1.0;

	/// <summary>最小分数，对应 minScore。</summary>
	public double MinScore { get; set; } = 0.5;

	/// <summary>最多返回几个，对应 numMatches。</summary>
	public int MaxMatches { get; set; } = 1;

	/// <summary>结果最大重叠率（0–1），对应 maxOverlap。</summary>
	public double MaxOverlap { get; set; } = 0.5;

	/// <summary>亚像素精度，对应 subPixel。</summary>
	public string SubPixel { get; set; } = "least_squares";

	/// <summary>搜索金字塔层数，对应 numLevels（0 = 用模型全部层）。</summary>
	public int NumLevels { get; set; }

	/// <summary>搜索贪心度（0 稳/1 快），对应 greediness。</summary>
	public double Greediness { get; set; } = 0.9;

	/// <summary>单次匹配超时（毫秒，0 = 不限），对应模型的 timeout 参数。</summary>
	public int TimeOutMs { get; set; }

	/// <summary>角度起点（弧度）。</summary>
	public double AngleStartRad => (AngleStartDeg * Math.PI) / 180.0;

	/// <summary>角度范围（弧度）。</summary>
	public double AngleExtentRad => ((AngleEndDeg - AngleStartDeg) * Math.PI) / 180.0;
}

/// <summary>单次匹配结果（像素坐标、角度、分数、尺度，以及命中的模板槽位）。</summary>
internal sealed class ContourMatchResult
{
	/// <summary>命中的模型槽位号。</summary>
	public int ModelIndex = -1;

	/// <summary>命中的模型名；由调用方按槽位回填。</summary>
	public string ModelName = string.Empty;

	public double CenterX;
	public double CenterY;
	public double AngleDeg;
	public double Score;
	public double Scale;
	public double ScaleX;
	public double ScaleY;
	public double Width;
	public double Height;
}
