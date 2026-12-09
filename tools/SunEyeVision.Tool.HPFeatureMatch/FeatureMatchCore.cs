using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.FeatureMatch;

/// <summary>
/// 特征匹配公共算法链（HP / Fast 两个模块共用；Fast 工程以链接方式复用本文件）。
///
/// 匹配用 HALCON 形状模型族：
/// 常规路径 <see cref="HOperatorSet.FindShapeModel"/>；
/// 运行页尺度范围不是 [1,1] 时，先用模型自带轮廓 <see cref="HOperatorSet.CreateScaledShapeModelXld"/> /
/// <see cref="HOperatorSet.CreateAnisoShapeModelXld"/> 重建同形模型的缩放版本，再
/// <see cref="HOperatorSet.FindScaledShapeModel"/> / <see cref="HOperatorSet.FindAnisoShapeModel"/>。
/// 原厂模型是「支持尺度搜索的模型」，本仓训练窗产出的是标准形状模型（无缩放属性），
/// 因此缩放分支必须重建模型句柄；这是 HALCON 侧的能力差异，不是参数近似。
/// </summary>
internal static class FeatureMatchAlgorithm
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
	/// 与轮廓匹配同一口径：序列化项按数据指针重建句柄后再反序列化；字节格式为本方 HALCON 序列化结果，
	/// 不与原厂模型文件互通（原厂模型由原生算法自有格式保存）。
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

	/// <summary>
	/// 按模板轮廓重建缩放模型（等比例）。
	///
	/// 为什么不是 <c>create_scaled_shape_model_xld</c>：本机 HALCON 24.05 的 XLD 变体在
	/// metric 形参上直接报 #1309/#1312（"Wrong value of control parameter 9/12"），
	/// 全部合法 metric 字面量都被拒（实测）；图像变体 <c>create_scaled_shape_model</c> 正常。
	/// 因此这里把模型轮廓栅格化成一张「图案区域 = 255」的二值图，再用图像变体建缩放模型，
	/// 最后用 <c>set_shape_model_origin</c> 把参考点还原成原模型的参考点（该形参是相对重心的偏移）。
	/// 已知偏差：二值模板与灰度边缘存在半个像素级差异，实测同尺寸目标尺度约 0.9975（≈0.25%）。
	/// </summary>
	public static HTuple CreateScaledModel(HTuple modelId, FeatureMatchSearch search)
	{
		ModelProfile profile = ReadProfile(modelId);
		using RasterizedTemplate raster = RasterizeModelContours(modelId);
		HOperatorSet.CreateScaledShapeModel(raster.Image, 2,
			search.AngleStartRad, search.AngleExtentRad, "auto",
			search.ScaleMin, search.ScaleMax, ScaleStep,
			"auto", profile.Metric, "auto", 5, out HTuple scaled);
		try
		{
			HOperatorSet.SetShapeModelOrigin(scaled, raster.OriginRow, raster.OriginColumn);
			return scaled;
		}
		catch
		{
			HOperatorSet.ClearShapeModel(scaled);
			throw;
		}
	}

	/// <summary>按模板轮廓重建各向异性缩放模型（行/列分别给尺度范围），原理同 <see cref="CreateScaledModel"/>。</summary>
	public static HTuple CreateAnisoModel(HTuple modelId, FeatureMatchSearch search)
	{
		ModelProfile profile = ReadProfile(modelId);
		using RasterizedTemplate raster = RasterizeModelContours(modelId);
		HOperatorSet.CreateAnisoShapeModel(raster.Image, 2,
			search.AngleStartRad, search.AngleExtentRad, "auto",
			search.ScaleRowMin, search.ScaleRowMax, ScaleStep,
			search.ScaleColumnMin, search.ScaleColumnMax, ScaleStep,
			"auto", profile.Metric, "auto", 5, out HTuple aniso);
		try
		{
			HOperatorSet.SetShapeModelOrigin(aniso, raster.OriginRow, raster.OriginColumn);
			return aniso;
		}
		catch
		{
			HOperatorSet.ClearShapeModel(aniso);
			throw;
		}
	}

	/// <summary>
	/// 尺度步长：默认 "auto" 在二值模板上量化过粗（实测同尺寸目标落在 0.98），
	/// 显式 0.002 把量化误差压到 0.2% 以内。
	/// </summary>
	private const double ScaleStep = 0.002;

	/// <summary>
	/// 把模型轮廓栅格化成二值模板图：轮廓按「最小外接框 + 4 像素留白」平移到正坐标，
	/// 每条轮廓填充成区域后求并，再画成 255 的图案（背景 0）。
	/// 返回的 <see cref="RasterizedTemplate"/> 负责释放图像与临时对象。
	/// </summary>
	private static RasterizedTemplate RasterizeModelContours(HTuple modelId)
	{
		HOperatorSet.GetShapeModelOrigin(modelId, out HTuple originRow, out HTuple originColumn);
		HOperatorSet.GetShapeModelContours(out HObject contours, modelId, 1);
		try
		{
			HOperatorSet.SmallestRectangle1Xld(contours, out HTuple row1, out HTuple column1,
				out HTuple row2, out HTuple column2);
			int pad = 4;
			int width;
			int height;
			double translateRow;
			double translateColumn;
			try
			{
				width = (int)Math.Ceiling(column2[0].D - column1[0].D) + pad * 2 + 1;
				height = (int)Math.Ceiling(row2[0].D - row1[0].D) + pad * 2 + 1;
				translateRow = -row1[0].D + pad;
				translateColumn = -column1[0].D + pad;
			}
			finally
			{
				row1.Dispose();
				column1.Dispose();
				row2.Dispose();
				column2.Dispose();
			}
			HOperatorSet.HomMat2dIdentity(out HTuple identity);
			HOperatorSet.HomMat2dTranslate(identity, translateRow, translateColumn, out HTuple translate);
			HOperatorSet.AffineTransContourXld(contours, out HObject moved, translate);
			try
			{
				HObject region = null;
				try
				{
					HOperatorSet.CountObj(moved, out HTuple count);
					for (int index = 1; index <= count.I; index++)
					{
						HOperatorSet.SelectObj(moved, out HObject single, index);
						try
						{
							HOperatorSet.GenRegionContourXld(single, out HObject contourRegion, "filled");
							if (region == null)
							{
								// 第一条轮廓直接作为并集种子，所有权转移给 region，不能再在 finally 里释放。
								region = contourRegion;
							}
							else
							{
								try
								{
									HOperatorSet.Union2(region, contourRegion, out HObject union);
									region.Dispose();
									region = union;
								}
								finally
								{
									contourRegion.Dispose();
								}
							}
						}
						finally
						{
							single.Dispose();
						}
					}
					count.Dispose();
					if (region == null)
					{
						throw new InvalidOperationException("模板轮廓为空，无法重建缩放模型");
					}
					HOperatorSet.GenImageConst(out HObject background, "byte", width, height);
					try
					{
						HOperatorSet.PaintRegion(region, background, out HObject painted, 255, "fill");
						return new RasterizedTemplate(painted, originRow[0].D, originColumn[0].D);
					}
					finally
					{
						background.Dispose();
					}
				}
				finally
				{
					region?.Dispose();
				}
			}
			finally
			{
				moved.Dispose();
				translate.Dispose();
				identity.Dispose();
			}
		}
		finally
		{
			contours.Dispose();
		}
	}

	/// <summary>取模型的 metric 与最小对比度：重建缩放模型时必须与训练期一致，否则 HALCON 拒绝或分数异常。</summary>
	private static ModelProfile ReadProfile(HTuple modelId)
	{
		HOperatorSet.GetShapeModelParams(modelId, out HTuple numLevels, out HTuple angleStart,
			out HTuple angleExtent, out HTuple angleStep, out HTuple scaleMin, out HTuple scaleMax,
			out HTuple scaleStep, out HTuple metric, out HTuple minContrast);
		try
		{
			string metricText = metric != null && metric.Length > 0 ? metric.S : "use_polarity";
			// 最小对比度是重建期参数：原模型为 "auto" 时按同一字面量传回，保持与训练窗一致。
			HTuple contrast = minContrast != null && minContrast.Length > 0 && minContrast.Type == HTupleType.STRING
				? new HTuple(minContrast.S)
				: (minContrast != null && minContrast.Length > 0 ? new HTuple(minContrast.I) : new HTuple("auto"));
			return new ModelProfile(metricText, contrast);
		}
		finally
		{
			numLevels?.Dispose();
			angleStart?.Dispose();
			angleExtent?.Dispose();
			angleStep?.Dispose();
			scaleMin?.Dispose();
			scaleMax?.Dispose();
			scaleStep?.Dispose();
			metric?.Dispose();
			minContrast?.Dispose();
		}
	}

	/// <summary>在图像中查找单个模板（标准模型、无缩放）。</summary>
	public static List<FeatureMatchItem> Find(HObject image, HTuple modelId, FeatureMatchSearch search)
	{
		ApplyTimeOut(modelId, search.TimeOutMs);
		HOperatorSet.FindShapeModel(image, modelId, search.AngleStartRad, search.AngleExtentRad,
			search.MinScore, search.MaxMatches, search.MaxOverlap, search.SubPixel, search.NumLevels,
			search.Greediness, out HTuple rows, out HTuple columns, out HTuple angles, out HTuple scores);
		try
		{
			return ToResults(rows, columns, angles, null, null, scores);
		}
		finally
		{
			rows?.Dispose();
			columns?.Dispose();
			angles?.Dispose();
			scores?.Dispose();
		}
	}

	/// <summary>在图像中查找等比例缩放模型。</summary>
	public static List<FeatureMatchItem> FindScaled(HObject image, HTuple modelId, FeatureMatchSearch search)
	{
		ApplyTimeOut(modelId, search.TimeOutMs);
		HOperatorSet.FindScaledShapeModel(image, modelId, search.AngleStartRad, search.AngleExtentRad,
			search.ScaleMin, search.ScaleMax, search.MinScore, search.MaxMatches, search.MaxOverlap,
			search.SubPixel, search.NumLevels, search.Greediness,
			out HTuple rows, out HTuple columns, out HTuple angles, out HTuple scales, out HTuple scores);
		try
		{
			return ToResults(rows, columns, angles, scales, null, scores);
		}
		finally
		{
			rows?.Dispose();
			columns?.Dispose();
			angles?.Dispose();
			scales?.Dispose();
			scores?.Dispose();
		}
	}

	/// <summary>在图像中查找各向异性缩放模型（行尺度 = Y 方向，列尺度 = X 方向）。</summary>
	public static List<FeatureMatchItem> FindAniso(HObject image, HTuple modelId, FeatureMatchSearch search)
	{
		ApplyTimeOut(modelId, search.TimeOutMs);
		HOperatorSet.FindAnisoShapeModel(image, modelId, search.AngleStartRad, search.AngleExtentRad,
			search.ScaleRowMin, search.ScaleRowMax, search.ScaleColumnMin, search.ScaleColumnMax,
			search.MinScore, search.MaxMatches, search.MaxOverlap, search.SubPixel, search.NumLevels,
			search.Greediness, out HTuple rows, out HTuple columns, out HTuple angles,
			out HTuple scaleRow, out HTuple scaleColumn, out HTuple scores);
		try
		{
			return ToResults(rows, columns, angles, scaleColumn, scaleRow, scores);
		}
		finally
		{
			rows?.Dispose();
			columns?.Dispose();
			angles?.Dispose();
			scaleRow?.Dispose();
			scaleColumn?.Dispose();
			scores?.Dispose();
		}
	}

	/// <summary>
	/// 把模板轮廓按每条结果的位姿（缩放→旋转→平移）变换到图像坐标，写入 <see cref="FeatureMatchItem.Outline"/>，
	/// 并用这组点的最小外接矩形给出匹配框（与原厂「匹配框 = 框住匹配轮廓的最小矩形」同口径，
	/// 与轮廓匹配共用同一实现口径）。
	/// </summary>
	public static void AttachOutline(List<FeatureMatchItem> results, HTuple modelId, bool aniso)
	{
		if (results.Count == 0)
		{
			return;
		}
		HOperatorSet.GetShapeModelContours(out HObject contours, modelId, 1);
		try
		{
			foreach (FeatureMatchItem item in results)
			{
				double scaleRow = aniso ? item.ScaleY : item.Scale;
				double scaleColumn = aniso ? item.ScaleX : item.Scale;
				using HTuple hom = BuildHitTransform(item, scaleRow, scaleColumn);
				HOperatorSet.AffineTransContourXld(contours, out HObject transformed, hom);
				try
				{
					List<FeatureOutlinePoint> outline = ReadOutline(transformed, item.ModelListIndex);
					item.Outline = outline;
					if (outline.Count > 0)
					{
						(double centerX, double centerY, double width, double height, double angleDeg) =
							MinimumAreaBox(outline);
						item.BoxCenterX = centerX;
						item.BoxCenterY = centerY;
						item.Width = width;
						item.Height = height;
						item.BoxAngleDeg = angleDeg;
					}
				}
				finally
				{
					transformed.Dispose();
				}
			}
		}
		finally
		{
			contours.Dispose();
		}
	}

	/// <summary>
	/// 模型外接框（未变换），作为没有轮廓点时的兜底框尺寸；有命中轮廓时会被贴合轮廓的框覆盖。
	/// </summary>
	public static (double Width, double Height) MeasureModel(HTuple modelId)
	{
		HOperatorSet.GetShapeModelContours(out HObject contours, modelId, 1);
		try
		{
			HOperatorSet.SmallestRectangle1Xld(contours, out HTuple row1, out HTuple column1,
				out HTuple row2, out HTuple column2);
			try
			{
				return (Math.Abs(column2[0].D - column1[0].D), Math.Abs(row2[0].D - row1[0].D));
			}
			finally
			{
				row1.Dispose();
				column1.Dispose();
				row2.Dispose();
				column2.Dispose();
			}
		}
		finally
		{
			contours.Dispose();
		}
	}

	private static List<FeatureOutlinePoint> ReadOutline(HObject contourObjects, int listIndex)
	{
		HOperatorSet.CountObj(contourObjects, out HTuple count);
		List<FeatureOutlinePoint> points = new List<FeatureOutlinePoint>();
		try
		{
			for (int index = 1; index <= count.I; index++)
			{
				HOperatorSet.SelectObj(contourObjects, out HObject contour, index);
				try
				{
					HOperatorSet.GetContourXld(contour, out HTuple rows, out HTuple columns);
					try
					{
						for (int i = 0; i < columns.Length; i++)
						{
							points.Add(new FeatureOutlinePoint
							{
								X = (float)columns[i].D,
								Y = (float)rows[i].D,
								Score = 0f,
								Index = listIndex
							});
						}
					}
					finally
					{
						rows.Dispose();
						columns.Dispose();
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
			count.Dispose();
		}
		return points;
	}

	/// <summary>命中位姿：单位矩阵 → 尺度 → 旋转 → 平移（HALCON 官方 find_shape_model 示例的合成顺序）。</summary>
	private static HTuple BuildHitTransform(FeatureMatchItem item, double scaleRow, double scaleColumn)
	{
		HOperatorSet.HomMat2dIdentity(out HTuple identity);
		try
		{
			HOperatorSet.HomMat2dScale(identity, scaleColumn, scaleRow, 0, 0, out HTuple scaled);
			try
			{
				HOperatorSet.HomMat2dRotate(scaled, item.AngleDeg * Math.PI / 180.0, 0, 0, out HTuple rotated);
				try
				{
					HOperatorSet.HomMat2dTranslate(rotated, item.CenterY, item.CenterX, out HTuple translated);
					return translated;
				}
				finally
				{
					rotated.Dispose();
				}
			}
			finally
			{
				scaled.Dispose();
			}
		}
		finally
		{
			identity.Dispose();
		}
	}

	/// <summary>超时：HALCON 的时间限制通过模型参数设置（毫秒，0 = 不限），不是查找算子的形参。</summary>
	private static void ApplyTimeOut(HTuple modelId, int timeoutMs)
	{
		if (timeoutMs > 0)
		{
			HOperatorSet.SetShapeModelParam(modelId, "timeout", timeoutMs);
		}
	}

	private static List<FeatureMatchItem> ToResults(HTuple rows, HTuple columns, HTuple angles,
		HTuple scaleX, HTuple scaleY, HTuple scores)
	{
		List<FeatureMatchItem> results = new List<FeatureMatchItem>();
		if (rows == null || rows.Length == 0)
		{
			return results;
		}
		for (int i = 0; i < rows.Length; i++)
		{
			double sx = scaleX == null ? 1.0 : scaleX[i].D;
			double sy = scaleY == null ? 1.0 : scaleY[i].D;
			results.Add(new FeatureMatchItem
			{
				CenterX = columns[i].D,
				CenterY = rows[i].D,
				AngleDeg = (angles[i].D * 180.0) / Math.PI,
				Score = scores[i].D,
				ScaleX = sx,
				ScaleY = sy,
				Scale = FeatureMatchScaleMapper.ToSingleScale(sx, sy)
			});
		}
		return results;
	}

	/// <summary>
	/// 最小外接矩形：凸包 + 旋转卡壳，返回中心、宽高与较长边角度（顺时针为正、逆时针为负）。
	/// 与轮廓匹配同一实现（图像坐标 y 向下，atan2 即屏幕顺时针角）。
	/// </summary>
	internal static (double CenterX, double CenterY, double Width, double Height, double AngleDeg)
		MinimumAreaBox(List<FeatureOutlinePoint> points)
	{
		List<(double X, double Y)> hull = ConvexHull(points);
		if (hull.Count < 3)
		{
			double minX = double.MaxValue, minY = double.MaxValue;
			double maxX = double.MinValue, maxY = double.MinValue;
			foreach ((double X, double Y) point in hull)
			{
				minX = Math.Min(minX, point.X);
				maxX = Math.Max(maxX, point.X);
				minY = Math.Min(minY, point.Y);
				maxY = Math.Max(maxY, point.Y);
			}
			if (hull.Count == 0)
			{
				return (0, 0, 0, 0, 0);
			}
			return ((minX + maxX) / 2.0, (minY + maxY) / 2.0, maxX - minX, maxY - minY, 0.0);
		}

		double bestArea = double.MaxValue;
		double bestUx = 1, bestUy = 0;
		double bestMinU = 0, bestMaxU = 0, bestMinV = 0, bestMaxV = 0;
		for (int i = 0; i < hull.Count; i++)
		{
			(double X, double Y) a = hull[i];
			(double X, double Y) b = hull[(i + 1) % hull.Count];
			double dx = b.X - a.X;
			double dy = b.Y - a.Y;
			double edgeLength = Math.Sqrt(dx * dx + dy * dy);
			if (edgeLength < 1e-9)
			{
				continue;
			}
			double ux = dx / edgeLength;
			double uy = dy / edgeLength;
			double minU = double.MaxValue, maxU = double.MinValue;
			double minV = double.MaxValue, maxV = double.MinValue;
			foreach ((double X, double Y) point in hull)
			{
				double u = point.X * ux + point.Y * uy;
				double v = -point.X * uy + point.Y * ux;
				minU = Math.Min(minU, u);
				maxU = Math.Max(maxU, u);
				minV = Math.Min(minV, v);
				maxV = Math.Max(maxV, v);
			}
			double area = (maxU - minU) * (maxV - minV);
			if (area < bestArea)
			{
				bestArea = area;
				bestUx = ux;
				bestUy = uy;
				bestMinU = minU;
				bestMaxU = maxU;
				bestMinV = minV;
				bestMaxV = maxV;
			}
		}

		double centerU = (bestMinU + bestMaxU) / 2.0;
		double centerV = (bestMinV + bestMaxV) / 2.0;
		double centerX = centerU * bestUx - centerV * bestUy;
		double centerY = centerU * bestUy + centerV * bestUx;
		double width = bestMaxU - bestMinU;
		double height = bestMaxV - bestMinV;
		double angleDeg = Math.Atan2(bestUy, bestUx) * 180.0 / Math.PI;
		if (width < height)
		{
			double swap = width;
			width = height;
			height = swap;
			angleDeg += 90.0;
		}
		while (angleDeg > 90.0)
		{
			angleDeg -= 180.0;
		}
		while (angleDeg <= -90.0)
		{
			angleDeg += 180.0;
		}
		return (centerX, centerY, width, height, angleDeg);
	}

	private static List<(double X, double Y)> ConvexHull(List<FeatureOutlinePoint> points)
	{
		List<(double X, double Y)> sorted = new List<(double X, double Y)>(points.Count);
		foreach (FeatureOutlinePoint point in points)
		{
			sorted.Add((point.X, point.Y));
		}
		sorted.Sort((left, right) => left.X != right.X ? left.X.CompareTo(right.X) : left.Y.CompareTo(right.Y));

		List<(double X, double Y)> lower = new List<(double X, double Y)>();
		foreach ((double X, double Y) point in sorted)
		{
			while (lower.Count >= 2 && Cross(lower[lower.Count - 2], lower[lower.Count - 1], point) <= 0)
			{
				lower.RemoveAt(lower.Count - 1);
			}
			lower.Add(point);
		}

		List<(double X, double Y)> upper = new List<(double X, double Y)>();
		for (int i = sorted.Count - 1; i >= 0; i--)
		{
			(double X, double Y) point = sorted[i];
			while (upper.Count >= 2 && Cross(upper[upper.Count - 2], upper[upper.Count - 1], point) <= 0)
			{
				upper.RemoveAt(upper.Count - 1);
			}
			upper.Add(point);
		}

		lower.RemoveAt(lower.Count - 1);
		upper.RemoveAt(upper.Count - 1);
		lower.AddRange(upper);
		return lower;
	}

	private static double Cross((double X, double Y) a, (double X, double Y) b, (double X, double Y) c)
	{
		return (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
	}

	/// <summary>模型重建所需的训练期属性。</summary>
	private readonly struct ModelProfile
	{
		public ModelProfile(string metric, HTuple minContrast)
		{
			Metric = metric;
			MinContrast = minContrast;
		}

		public string Metric { get; }

		public HTuple MinContrast { get; }
	}

	/// <summary>栅格化后的模板图（二值 255/0）与原模型参考点（相对重心的偏移）。</summary>
	private sealed class RasterizedTemplate : IDisposable
	{
		public RasterizedTemplate(HObject image, double originRow, double originColumn)
		{
			Image = image;
			OriginRow = originRow;
			OriginColumn = originColumn;
		}

		public HObject Image { get; }

		public double OriginRow { get; }

		public double OriginColumn { get; }

		public void Dispose()
		{
			Image?.Dispose();
		}
	}

	/// <summary>
	/// 按原厂语义建立检测域并返回作用域后的图像：检测区域（ROI）内，挖掉屏蔽区，再与输入掩膜求交。
	/// 返回 null 表示整幅图（未绘制 ROI、无屏蔽区、无输入掩膜）。
	/// </summary>
	public static HObject ApplyDetectRegion(HObject image, int imageWidth, int imageHeight,
		double centerX, double centerY, double roiWidth, double roiHeight, double angleDeg,
		List<List<(double X, double Y)>> roiPolygons,
		List<List<(double X, double Y)>> blindPolygons,
		HObject maskRegion)
	{
		HObject region = BuildDetectRegion(imageWidth, imageHeight, centerX, centerY, roiWidth, roiHeight,
			angleDeg, roiPolygons, blindPolygons, maskRegion);
		if (region == null)
		{
			return null;
		}
		try
		{
			HOperatorSet.ReduceDomain(image, region, out HObject reduced);
			return reduced;
		}
		finally
		{
			region.Dispose();
		}
	}

	/// <summary>输出掩膜（<c>OutputMask.OutMask</c>）：检测域内 255、域外 0。</summary>
	public static ImageData BuildDetectMask(int imageWidth, int imageHeight,
		double centerX, double centerY, double roiWidth, double roiHeight, double angleDeg,
		List<List<(double X, double Y)>> roiPolygons,
		List<List<(double X, double Y)>> blindPolygons)
	{
		HObject region = BuildDetectRegion(imageWidth, imageHeight, centerX, centerY, roiWidth, roiHeight,
			angleDeg, roiPolygons, blindPolygons, null);
		byte[] buffer = new byte[imageWidth * imageHeight];
		if (region == null)
		{
			for (int i = 0; i < buffer.Length; i++)
			{
				buffer[i] = 255;
			}
		}
		else
		{
			try
			{
				HOperatorSet.RegionToBin(region, out HObject binary, 255, 0, imageWidth, imageHeight);
				try
				{
					HOperatorSet.GetImagePointer1(binary, out HTuple pointer, out HTuple type, out HTuple width, out HTuple height);
					Marshal.Copy(new IntPtr(pointer.L), buffer, 0, buffer.Length);
					pointer.Dispose();
					type.Dispose();
					width.Dispose();
					height.Dispose();
				}
				finally
				{
					binary.Dispose();
				}
			}
			finally
			{
				region.Dispose();
			}
		}
		return new ImageData
		{
			Width = imageWidth,
			Height = imageHeight,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = 17301505u
		};
	}

	/// <summary>检测域 region（检测区域 − 屏蔽区 ∩ 掩膜）；返回 null 表示整幅图。</summary>
	private static HObject BuildDetectRegion(int imageWidth, int imageHeight,
		double centerX, double centerY, double roiWidth, double roiHeight, double angleDeg,
		List<List<(double X, double Y)>> roiPolygons,
		List<List<(double X, double Y)>> blindPolygons,
		HObject maskRegion)
	{
		bool fullImage = roiPolygons.Count == 0
			&& roiWidth >= imageWidth - 0.5 && roiHeight >= imageHeight - 0.5
			&& Math.Abs(angleDeg) < 1e-6;
		if (fullImage && blindPolygons.Count == 0 && maskRegion == null)
		{
			return null;
		}

		HObject region;
		if (roiPolygons.Count > 0)
		{
			region = GenFilledPolygon(roiPolygons[0]);
		}
		else if (fullImage)
		{
			HOperatorSet.GenRectangle1(out region, 0, 0, imageHeight - 1, imageWidth - 1);
		}
		else
		{
			// 四角按图像坐标「顺时针为正」的角度算出，与参数页绘制/显示同一口径。
			double rad = angleDeg * Math.PI / 180.0;
			double cos = Math.Cos(rad);
			double sin = Math.Sin(rad);
			double halfWidth = roiWidth / 2.0;
			double halfHeight = roiHeight / 2.0;
			double[] dx = { -halfWidth, halfWidth, halfWidth, -halfWidth };
			double[] dy = { -halfHeight, -halfHeight, halfHeight, halfHeight };
			double[] rows = new double[4];
			double[] columns = new double[4];
			for (int i = 0; i < 4; i++)
			{
				columns[i] = centerX + dx[i] * cos - dy[i] * sin;
				rows[i] = centerY + dx[i] * sin + dy[i] * cos;
			}
			HOperatorSet.GenRegionPolygonFilled(out region, new HTuple(rows), new HTuple(columns));
		}

		try
		{
			foreach (List<(double X, double Y)> polygon in blindPolygons)
			{
				if (polygon.Count < 3)
				{
					continue;
				}
				HObject blindRegion = GenFilledPolygon(polygon);
				try
				{
					HOperatorSet.Difference(region, blindRegion, out HObject remain);
					region.Dispose();
					region = remain;
				}
				finally
				{
					blindRegion.Dispose();
				}
			}
			if (maskRegion != null)
			{
				HOperatorSet.Intersection(region, maskRegion, out HObject intersect);
				region.Dispose();
				region = intersect;
			}
			return region;
		}
		catch
		{
			region.Dispose();
			throw;
		}
	}

	/// <summary>像素点集 → 填充区域。</summary>
	private static HObject GenFilledPolygon(List<(double X, double Y)> polygon)
	{
		double[] rows = new double[polygon.Count];
		double[] columns = new double[polygon.Count];
		for (int i = 0; i < polygon.Count; i++)
		{
			rows[i] = polygon[i].Y;
			columns[i] = polygon[i].X;
		}
		HOperatorSet.GenRegionPolygonFilled(out HObject region, new HTuple(rows), new HTuple(columns));
		return region;
	}

	/// <summary>
	/// 校验运行页极向与模型训练期 metric 一致。
	/// 极向在 HALCON 里是建模期属性（<c>create_shape_model</c> 的 metric 参数，存进模型句柄），
	/// 运行页改值不会改变已训练模型的度量；不一致时匹配分数会整体漂移，
	/// 因此按「需要重新训练」显式报错，不静默沿用旧模型。
	/// 原厂极向只有两档：0 不考虑极性 / 1 考虑极性（反编译 HPFeatureMatchParam.PolarityEnum，:88-98）。
	/// </summary>
	public static void ValidateMetric(HTuple modelId, int polarity)
	{
		string expected = polarity switch
		{
			0 => "ignore_global_polarity",
			1 => "use_polarity",
			_ => throw new InvalidOperationException(
				$"极向取值 {polarity} 不是 HP/Fast 支持的取值（0 不考虑极性 / 1 考虑极性）")
		};
		HOperatorSet.GetShapeModelParams(modelId, out HTuple numLevels, out HTuple angleStart,
			out HTuple angleExtent, out HTuple angleStep, out HTuple scaleMin, out HTuple scaleMax,
			out HTuple scaleStep, out HTuple metric, out HTuple minContrast);
		try
		{
			string actual = metric != null && metric.Length > 0 ? metric.S : string.Empty;
			if (!string.Equals(actual, expected, StringComparison.Ordinal))
			{
				throw new InvalidOperationException(
					$"模板的训练极向（{actual}）与运行页极向（{expected}）不同；"
					+ "极向是建模期参数，请把极向改回或在训练窗重新训练模板");
			}
		}
		finally
		{
			numLevels?.Dispose();
			angleStart?.Dispose();
			angleExtent?.Dispose();
			angleStep?.Dispose();
			scaleMin?.Dispose();
			scaleMax?.Dispose();
			scaleStep?.Dispose();
			metric?.Dispose();
			minContrast?.Dispose();
		}
	}
}

/// <summary>
/// 单次匹配的查找参数：字段与 HALCON 查找算子形参一一对应，
/// 由运行页参数翻译而来（不在算子调用处写死）。
/// </summary>
internal sealed class FeatureMatchSearch
{
	public double AngleStartDeg { get; set; }

	public double AngleEndDeg { get; set; }

	public double MinScore { get; set; } = 0.5;

	public int MaxMatches { get; set; } = 1;

	/// <summary>结果最大重叠率（0–1）。</summary>
	public double MaxOverlap { get; set; } = 0.5;

	public string SubPixel { get; set; } = "least_squares";

	public int NumLevels { get; set; }

	public double Greediness { get; set; } = 0.9;

	public int TimeOutMs { get; set; }

	/// <summary>等比例尺度范围（区间内取端点；HALCON 的 scaleMin/scaleMax）。</summary>
	public double ScaleMin { get; set; } = 1.0;

	public double ScaleMax { get; set; } = 1.0;

	/// <summary>行方向（Y）尺度范围，仅各向异性搜索使用。</summary>
	public double ScaleRowMin { get; set; } = 1.0;

	public double ScaleRowMax { get; set; } = 1.0;

	/// <summary>列方向（X）尺度范围，仅各向异性搜索使用。</summary>
	public double ScaleColumnMin { get; set; } = 1.0;

	public double ScaleColumnMax { get; set; } = 1.0;

	public bool Aniso { get; set; }

	public double AngleStartRad => (AngleStartDeg * Math.PI) / 180.0;

	public double AngleExtentRad => ((AngleEndDeg - AngleStartDeg) * Math.PI) / 180.0;
}

/// <summary>单次匹配结果（像素坐标、角度、分数、尺度、匹配框与轮廓点）。</summary>
internal sealed class FeatureMatchItem
{
	/// <summary>命中的模型槽位号（回填 <c>MatchModelIndex</c>）。</summary>
	public int ModelIndex = -1;

	/// <summary>命中模型在本次匹配的模型遍历序号（轮廓点第 4 字段与 <c>ContourIndex</c> 同源）。</summary>
	public int ModelListIndex = -1;

	public string ModelName = string.Empty;

	public double CenterX;
	public double CenterY;
	public double AngleDeg;
	public double Score;
	public double Scale = 1.0;
	public double ScaleX = 1.0;
	public double ScaleY = 1.0;
	public double Width;
	public double Height;

	/// <summary>匹配框中心（原厂 MatchBoxCenterX/Y）：贴合轮廓的最小外接矩形中心。</summary>
	public double BoxCenterX;
	public double BoxCenterY;

	/// <summary>匹配框角度（原厂 MatchBoxAngle）：较长边到水平轴的角度，顺时针为正。</summary>
	public double BoxAngleDeg;

	public List<FeatureOutlinePoint> Outline = new List<FeatureOutlinePoint>();
}

/// <summary>匹配轮廓点（原厂点集：x、y、分数、模型遍历序号）。</summary>
internal struct FeatureOutlinePoint
{
	public float X;
	public float Y;
	public float Score;
	public int Index;
}

/// <summary>单条结果的限值（启用标志 + 区间），由运行页参数构造，纯数据、可单测。</summary>
public sealed class FeatureMatchLimit
{
	public FeatureMatchLimit(string name, bool enabled, double low, double high)
	{
		Name = name;
		Enabled = enabled;
		Low = low;
		High = high;
	}

	public string Name { get; }

	public bool Enabled { get; }

	public double Low { get; }

	public double High { get; }
}

/// <summary>
/// 尺度范围映射：把原厂「尺度范围类型 + 起止值」翻译成 HALCON 的尺度区间与搜索方式。
/// 纯逻辑，无 HALCON 依赖，供单测覆盖。
/// </summary>
public static class FeatureMatchScaleMapper
{
	/// <summary>原厂 RangeScaleType：0 = 尺度范围（单值），1 = 尺度范围 XY（行/列分别给）。</summary>
	public const int ScaleRange = 0;

	public const int ScaleRangeXY = 1;

	/// <summary>
	/// 生成尺度区间。等比例模式下 X/Y 区间与单值区间相同；
	/// 各向异性模式下 <paramref name="scaleXStart"/> 控制列（X）、<paramref name="scaleYStart"/> 控制行（Y）。
	/// 任一区间非法（低 ≤ 0、高 &lt; 低）都抛错，不静默纠正。
	/// </summary>
	public static FeatureMatchScaleRange Map(int rangeScaleType,
		double scaleStart, double scaleEnd,
		double scaleXStart, double scaleXEnd, double scaleYStart, double scaleYEnd)
	{
		if (rangeScaleType != ScaleRange && rangeScaleType != ScaleRangeXY)
		{
			throw new InvalidOperationException($"尺度范围类型 {rangeScaleType} 不是支持的取值（0 尺度范围 / 1 尺度范围 XY）");
		}
		FeatureMatchScaleRange range;
		if (rangeScaleType == ScaleRange)
		{
			range = new FeatureMatchScaleRange(false, scaleStart, scaleEnd, scaleStart, scaleEnd);
		}
		else
		{
			// 原厂 X 对应列方向、Y 对应行方向（HALCON scaleColumn / scaleRow）。
			range = new FeatureMatchScaleRange(true, scaleYStart, scaleYEnd, scaleXStart, scaleXEnd);
		}
		Validate("尺度范围", range.RowMin, range.RowMax);
		Validate("尺度范围", range.ColumnMin, range.ColumnMax);
		return range;
	}

	/// <summary>等比例模式下的单值区间（Fast 只有单值尺度范围）。</summary>
	public static FeatureMatchScaleRange MapSingle(double scaleStart, double scaleEnd)
	{
		Validate("尺度范围", scaleStart, scaleEnd);
		return new FeatureMatchScaleRange(false, scaleStart, scaleEnd, scaleStart, scaleEnd);
	}

	/// <summary>区间是否等价于 [1,1]（容差 1e-9）：等价时走普通查找，不重建缩放模型。</summary>
	public static bool IsIdentity(FeatureMatchScaleRange range)
	{
		return !range.Aniso
			&& Math.Abs(range.RowMin - 1.0) < 1e-9 && Math.Abs(range.RowMax - 1.0) < 1e-9;
	}

	/// <summary>
	/// 各向异性命中结果的单值尺度：取行、列尺度的几何平均（面积等效尺度）。
	/// 该换算在原厂只有行/列两个尺度输出（MatchScaleX/MatchScaleY）时无源码级口径，
	/// 这里给的是可复现的定义，报告里按「未取证」登记。
	/// </summary>
	public static double ToSingleScale(double scaleX, double scaleY)
	{
		if (Math.Abs(scaleX - scaleY) < 1e-12)
		{
			return scaleX;
		}
		return Math.Sqrt(scaleX * scaleY);
	}

	private static void Validate(string name, double low, double high)
	{
		if (low <= 0 || high < low)
		{
			throw new InvalidOperationException(
				$"{name}无效：{low.ToString("0.####", CultureInfo.InvariantCulture)}–{high.ToString("0.####", CultureInfo.InvariantCulture)}"
				+ "（要求 0 < 下限 ≤ 上限）");
		}
	}
}

/// <summary>尺度区间（行 = Y、列 = X），各向异性标志决定使用哪一个。</summary>
public readonly struct FeatureMatchScaleRange
{
	public FeatureMatchScaleRange(bool aniso, double rowMin, double rowMax, double columnMin, double columnMax)
	{
		Aniso = aniso;
		RowMin = rowMin;
		RowMax = rowMax;
		ColumnMin = columnMin;
		ColumnMax = columnMax;
	}

	public bool Aniso { get; }

	public double RowMin { get; }

	public double RowMax { get; }

	public double ColumnMin { get; }

	public double ColumnMax { get; }
}

/// <summary>
/// 模型槽位命令解析（原厂 <c>SelectedModule</c> 写「序号,0/1」一条字符串、
/// <c>ChooseSpareModelIndex</c> / <c>DeleteCandidateByIndex</c> 写序号文本）。
/// 纯逻辑，供单测覆盖；非法输入一律报错，不做猜测性纠正。
/// </summary>
public static class FeatureMatchSlotCommand
{
	/// <summary>解析槽位序号（非负整数）。</summary>
	public static int ParseIndex(string text, string command)
	{
		if (!int.TryParse((text ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int index)
			|| index < 0)
		{
			throw new InvalidOperationException($"模型命令 {command} 的索引无效：\"{text}\"");
		}
		return index;
	}

	/// <summary>解析「序号,0/1」形式的勾选命令。</summary>
	public static (int Index, bool Selected) ParseSelected(string value, int modelCount)
	{
		string[] parts = (value ?? string.Empty).Split(',');
		if (parts.Length != 2)
		{
			throw new InvalidOperationException($"模型选中命令格式无效：\"{value}\"（应为「序号,0/1」）");
		}
		int index = ParseIndex(parts[0], "SelectedModule");
		if (index >= modelCount)
		{
			throw new InvalidOperationException($"模型选中命令的序号 {index} 超出范围（当前 {modelCount} 个模型）");
		}
		string flag = parts[1].Trim();
		if (flag != "0" && flag != "1")
		{
			throw new InvalidOperationException($"模型选中命令的勾选值无效：\"{value}\"（应为 0 或 1）");
		}
		return (index, flag == "1");
	}
}

/// <summary>
/// 限值判定与排序（原厂 <c>LimitJudge</c> / <c>UpdateMatchResult</c> 的可单测部分）。
/// 比较口径：float 字段逐项比较，容差 1.1920929e-07（与轮廓匹配同一实现口径）。
/// </summary>
internal static class FeatureMatchJudge
{
	public const float Epsilon = 1.1920929e-07f;

	public static bool Within(float value, FeatureMatchLimit limit)
	{
		if (!limit.Enabled)
		{
			return true;
		}
		return !(value < (float)limit.Low - Epsilon || (float)limit.High + Epsilon < value);
	}

	/// <summary>逐条判定：任一启用且越界即该条 NG。</summary>
	public static bool[] Evaluate(IList<FeatureMatchItem> results, IList<FeatureMatchLimit> limits)
	{
		bool[] statuses = new bool[results.Count];
		for (int i = 0; i < results.Count; i++)
		{
			FeatureMatchItem item = results[i];
			bool passed = true;
			foreach (FeatureMatchLimit limit in limits)
			{
				float value = ReadValue(item, limit.Name);
				if (!Within(value, limit))
				{
					passed = false;
					break;
				}
			}
			statuses[i] = passed;
		}
		return statuses;
	}

	private static float ReadValue(FeatureMatchItem item, string name)
	{
		switch (name)
		{
			case "Angle":
				return (float)item.BoxAngleDeg;
			case "Scale":
				return (float)item.Scale;
			case "ScaleX":
				return (float)item.ScaleX;
			case "ScaleY":
				return (float)item.ScaleY;
			case "Score":
				return (float)item.Score;
			case "MatchPointX":
				return (float)item.CenterX;
			case "MatchPointY":
				return (float)item.CenterY;
			case "BoxPointX":
				return (float)item.BoxCenterX;
			case "BoxPointY":
				return (float)item.BoxCenterY;
			default:
				throw new InvalidOperationException($"未定义的限值项：{name}");
		}
	}

	/// <summary>个数限值（整数无容差）：启用且 count 越界即模块 NG。</summary>
	public static bool CountWithin(int count, bool enabled, int low, int high)
	{
		return !enabled || !(count < low || high < count);
	}

	/// <summary>全部条目通过。</summary>
	public static bool AllPassed(bool[] statuses)
	{
		for (int i = 0; i < statuses.Length; i++)
		{
			if (!statuses[i])
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// 模块判定：个数限值 与 逐条判定 的与；<paramref name="okWhenNumIsZero"/> 为真时 0 个命中不算失败。
	/// </summary>
	public static bool ModuleOk(int count, bool countWithin, bool[] statuses, bool okWhenNumIsZero)
	{
		bool numberOk = count > 0 || okWhenNumIsZero;
		return numberOk && countWithin && AllPassed(statuses);
	}

	/// <summary>
	/// 排序（原厂 SortType：2 分数降序 / 3 角度降序 / 4 X 升序 / 5 Y 升序 / 6 X 后 Y 升序 / 7 Y 后 X 升序）。
	/// </summary>
	public static void Sort(List<FeatureMatchItem> results, int sortType)
	{
		switch (sortType)
		{
			case 2:
				results.Sort((a, b) => b.Score.CompareTo(a.Score));
				break;
			case 3:
				results.Sort((a, b) => b.AngleDeg.CompareTo(a.AngleDeg));
				break;
			case 4:
				results.Sort((a, b) => a.BoxCenterX.CompareTo(b.BoxCenterX));
				break;
			case 5:
				results.Sort((a, b) => a.BoxCenterY.CompareTo(b.BoxCenterY));
				break;
			case 6:
				results.Sort((a, b) => a.BoxCenterX != b.BoxCenterX
					? a.BoxCenterX.CompareTo(b.BoxCenterX)
					: a.BoxCenterY.CompareTo(b.BoxCenterY));
				break;
			case 7:
				results.Sort((a, b) => a.BoxCenterY != b.BoxCenterY
					? a.BoxCenterY.CompareTo(b.BoxCenterY)
					: a.BoxCenterX.CompareTo(b.BoxCenterX));
				break;
			default:
				throw new InvalidOperationException($"排序方式 {sortType} 不是支持的取值（2–7）");
		}
	}
}
