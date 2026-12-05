using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using HalconDotNet;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Data;
using SunEyeVision.ModuleControl;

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
	public int CreatePattern(object modelData, FeatureMatchPatternMode mode)
	{
		if (!(modelData is FeaturepatMatchDialogDataBase data))
		{
			throw new ArgumentException($"建模数据必须是 {nameof(FeaturepatMatchDialogDataBase)}", nameof(modelData));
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

			HOperatorSet.CreateShapeModel(template, "auto", -Math.PI, 2 * Math.PI, "auto", "auto",
				"use_polarity", "auto", "auto", out HTuple modelId);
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
		// 界面侧的矩形 ROI（如覆盖 ROI SevCoverRoiParameter）走 IRectROI，成员与 IRectangle 相同。
		// 原厂由平台把界面 ROI 转成算法侧的 ROI 结构再交给算法；这里直接按接口取几何量。
		if (item is SunEyeVision.Controls.RenderInterface.IRectROI rectRoi)
		{
			Point center = Align(rectRoi.CenterPoint, width, height);
			double w = AlignLength(rectRoi.Width, width, height);
			double h = AlignLength(rectRoi.Height, width, height);
			if (w <= 0 || h <= 0)
			{
				return null;
			}
			HOperatorSet.GenRectangle2(out HObject region, center.Y, center.X,
				rectRoi.Angle * Math.PI / 180.0, w / 2.0, h / 2.0);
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
