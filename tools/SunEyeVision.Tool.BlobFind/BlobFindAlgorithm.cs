using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.BlobFind;

/// <summary>
/// 斑点查找算法（原厂 Location/IMVSBlobFindModu）。
///
/// 原厂算法在原生 <c>IMVSBlobFindModu.dll</c> → <c>MVDBlobFindCpp.dll</c> → <c>MVD_Algorithm.dll</c>
/// （自研库，无 HALCON 引用，不可反编译），本实现按参数语义 + 原厂帮助逐项重建：
/// 取图 → ROI/掩膜/屏蔽区 → 阈值二值化 → 孔洞填充 → 连通域 → 特征计算 → 特征筛选 →
/// 排序/截断 → 结果打包。
///
/// 特征定义（帮助「Blob分析」GUID-F5B9D37D-90C6-45DE-8880-DADBE017C0CC）：
/// 圆形度 = S / (π·d²)，d 为质心到轮廓点最大距离（:341-345，与原厂一致，非 HALCON 的 4πS/P²）；
/// 矩形度 = S / 最小外接矩形面积（:350-353）；质心偏移 = 质心到最小外接矩形中心距离（:354-361）；
/// 轴比 = 短轴/长轴（:362-367）；长/短轴 = 最小外接矩形长/短边（:325-336）。
/// </summary>
public static class BlobFindAlgorithm
{
	public const uint Mono8DetailedPixelFormat = 17301505u;

	public static BlobFindOutcome Run(ImageData image, ImageData mask, IReadOnlyList<BlobRoi> rois,
		IReadOnlyList<(float[] Xs, float[] Ys)> blindAreas, BlobFindOptions options)
	{
		EnsureMono8(image);
		Validate(options);
		using HObject himage = ToHImage(image);
		using HObject domain = BuildDomain(rois, image.Width, image.Height);
		using HObject effective = BuildEffectiveDomain(himage, domain, mask, blindAreas, image.Width, image.Height);

		using HObject binaryRaw = Binarize(himage, effective, options);
		using HObject binaryClipped = Intersect(binaryRaw, effective);
		using HObject binary = FillHoles(binaryClipped, options.HoleMinArea);

		List<HObject> components = ConnectComponents(binary, options.Connectivity, image.Width, image.Height);
		HObject borderRegion = null;
		List<BlobItem> items = new List<BlobItem>(components.Count);
		List<HObject> keptRegions = new List<HObject>();
		try
		{
			if (options.MaxOutPixelNumEnable)
			{
				HOperatorSet.ErosionRectangle1(effective, out HObject eroded, 3, 3);
				using (eroded)
				{
					HOperatorSet.Difference(effective, eroded, out borderRegion);
				}
			}

			for (int i = 0; i < components.Count; i++)
			{
				HObject region = components[i];
				// 所有权移出 components：命中则转交 keptRegions，丢弃则就地释放。
				components[i] = null;
				try
				{
					if (options.MaxOutPixelNumEnable)
					{
						double outPixels = RegionArea(Intersect(region, borderRegion));
						if (outPixels > options.MaxOutPixelNum)
						{
							region.Dispose();
							continue;
						}
					}

					BlobItem item = ComputeBlob(region, himage, options);
					if (!PassesSelection(item, options))
					{
						region.Dispose();
						continue;
					}
					items.Add(item);
					keptRegions.Add(region);
				}
				catch
				{
					region.Dispose();
					throw;
				}
			}

			SortBlobs(items, options);
			if (options.FindNum > 0 && items.Count > options.FindNum)
			{
				for (int i = options.FindNum; i < items.Count; i++)
				{
					keptRegions[i].Dispose();
				}
				keptRegions.RemoveRange(options.FindNum, keptRegions.Count - options.FindNum);
				items.RemoveRange(options.FindNum, items.Count - options.FindNum);
			}

			if (options.MaxAreaInnerRectNum > 0)
			{
				// 原厂只对排序后的前 N 个 Blob 计算最大内接矩形（探针 N=1..10 均只填前 N 项）。
				int innerCount = Math.Min(options.MaxAreaInnerRectNum, items.Count);
				for (int i = 0; i < innerCount; i++)
				{
					ComputeInscribedBox(items[i], keptRegions[i]);
				}
			}

			using HObject union = UnionAll(keptRegions);
			BlobFindOutcome outcome = new BlobFindOutcome();
			outcome.Blobs.AddRange(items);
			outcome.TotalArea = items.Sum(item => item.Area);
			outcome.ModuStatus = Judge(items, outcome.TotalArea, options);
			outcome.OutputMask = RegionToMono8(keptRegions.Count == 0 ? null : union, image.Width, image.Height);
			outcome.BinaryImage = options.BinaryImageEnable
				? RegionToMono8(binary, image.Width, image.Height)
				: null;
			outcome.BlobImage = options.BolbImageEnable
				? PaintBlobs(image, keptRegions.Count == 0 ? null : union)
				: null;
			return outcome;
		}
		finally
		{
			borderRegion?.Dispose();
			foreach (HObject region in keptRegions)
			{
				region.Dispose();
			}
			// 循环中断时未处理完的连通域（已处理项在循环内被置 null 或已释放）。
			foreach (HObject component in components)
			{
				component?.Dispose();
			}
		}
	}

	/// <summary>参数范围校验。原厂 5/6 软阈值、SelectByHistInfo、MaxAreaInnerRectNum、ScoreLimit 已由原生探针取证并实现。</summary>
	private static void Validate(BlobFindOptions options)
	{
		if (options.ThresholdType < 1 || options.ThresholdType > 6)
		{
			throw new InvalidOperationException($"斑点查找阈值方式 {options.ThresholdType} 不在 1..6 范围内。");
		}
		if (options.Connectivity != 4 && options.Connectivity != 8)
		{
			throw new InvalidOperationException($"斑点查找连通性 {options.Connectivity} 无效：只支持 4 或 8。");
		}
		if (options.MaxAreaInnerRectNum < 0 || options.MaxAreaInnerRectNum > 10)
		{
			throw new InvalidOperationException($"斑点查找最大内接矩形输出数量 {options.MaxAreaInnerRectNum} 不在 0..10 范围内。");
		}
	}

	/// <summary>非 8 位输入显式拒绝（同批口径：16bit/彩色不静默降级）。</summary>
	private static void EnsureMono8(ImageData image)
	{
		if (image == null)
		{
			throw new InvalidOperationException("斑点查找未取到输入图像。");
		}
		if (image.PixelFormat.BitsPerPixel != 8 || image.ImageBuffer.Length != image.Width * image.Height)
		{
			throw new NotSupportedException(
				$"斑点查找当前仅支持 MONO8 图像，输入像素格式={image.PixelFormat}（协议值 {image.DetailedPixelFormat}）。");
		}
	}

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

	/// <summary>检测区域并集。无 ROI 条目时为整幅图（原厂 Full 默认头 [1][0]）。</summary>
	public static HObject BuildDomain(IReadOnlyList<BlobRoi> rois, int width, int height)
	{
		if (rois == null || rois.Count == 0)
		{
			HOperatorSet.GenRectangle1(out HObject full, 0, 0, height - 1, width - 1);
			return full;
		}
		HOperatorSet.GenEmptyRegion(out HObject union);
		try
		{
			foreach (BlobRoi roi in rois)
			{
				using HObject region = BuildRoiRegion(roi, width, height);
				HOperatorSet.Union2(union, region, out HObject merged);
				union.Dispose();
				union = merged;
			}
			return union;
		}
		catch
		{
			union.Dispose();
			throw;
		}
	}

	private static HObject BuildRoiRegion(BlobRoi roi, int width, int height)
	{
		if (roi.IsPolygon)
		{
			if (roi.PolygonXs == null || roi.PolygonYs == null || roi.PolygonXs.Length < 3)
			{
				throw new InvalidOperationException("斑点查找多边形 ROI 顶点不足 3 个。");
			}
			double[] rows = roi.PolygonYs.Select(y => (double)Math.Clamp(y, 0, height - 1)).ToArray();
			double[] cols = roi.PolygonXs.Select(x => (double)Math.Clamp(x, 0, width - 1)).ToArray();
			HOperatorSet.GenRegionPolygonFilled(out HObject polygon, new HTuple(rows), new HTuple(cols));
			return polygon;
		}
		if (roi.IsAnnulus)
		{
			return BuildAnnulus(roi);
		}
		if (!(roi.Width > 0) || !(roi.Height > 0))
		{
			throw new InvalidOperationException("斑点查找矩形 ROI 宽高无效。");
		}
		HOperatorSet.GenRectangle2(out HObject rect, roi.CenterY, roi.CenterX,
			-roi.AngleDegrees * Math.PI / 180d, roi.Width / 2d, roi.Height / 2d);
		return rect;
	}

	private static HObject BuildAnnulus(BlobRoi roi)
	{
		if (!(roi.OuterRadius > roi.InnerRadius) || roi.InnerRadius < 0)
		{
			throw new InvalidOperationException(
				$"斑点查找环形 ROI 无效：内半径 {roi.InnerRadius}、外半径 {roi.OuterRadius}。");
		}
		HOperatorSet.GenCircle(out HObject outer, roi.AnnulusCenterY, roi.AnnulusCenterX, roi.OuterRadius);
		try
		{
			double extend = roi.AngleExtend == 0 ? 360d : roi.AngleExtend;
			if (extend >= 360d)
			{
				if (roi.InnerRadius <= 0)
				{
					HObject fullCircle = outer;
					outer = null;
					return fullCircle;
				}
				HOperatorSet.GenCircle(out HObject inner, roi.AnnulusCenterY, roi.AnnulusCenterX, roi.InnerRadius);
				using (inner)
				{
					HOperatorSet.Difference(outer, inner, out HObject ring);
					return ring;
				}
			}
			HOperatorSet.GenCircleSector(out HObject sector, roi.AnnulusCenterY, roi.AnnulusCenterX,
				roi.OuterRadius, roi.StartAngle * Math.PI / 180d, extend * Math.PI / 180d);
			using (sector)
			{
				if (roi.InnerRadius > 0)
				{
					HOperatorSet.GenCircle(out HObject inner, roi.AnnulusCenterY, roi.AnnulusCenterX, roi.InnerRadius);
					using (inner)
					{
						HOperatorSet.Difference(outer, inner, out HObject ring);
						using (ring)
						{
							HOperatorSet.Intersection(ring, sector, out HObject result);
							return result;
						}
					}
				}
				HOperatorSet.Intersection(outer, sector, out HObject pie);
				return pie;
			}
		}
		finally
		{
			outer?.Dispose();
		}
	}

	/// <summary>有效检测域 = ROI − 屏蔽区，再与输入掩膜取交（掩膜非 0 为允许检测像素）。</summary>
	private static HObject BuildEffectiveDomain(HObject image, HObject domain, ImageData mask,
		IReadOnlyList<(float[] Xs, float[] Ys)> blindAreas, int width, int height)
	{
		HObject effective = Clone(domain);
		try
		{
			if (blindAreas != null && blindAreas.Count > 0)
			{
				using HObject blind = BuildBlindRegion(blindAreas, width, height);
				HOperatorSet.Difference(effective, blind, out HObject reduced);
				effective.Dispose();
				effective = reduced;
			}
			if (mask != null)
			{
				using HObject himask = ToHImage(mask);
				HOperatorSet.Threshold(himask, out HObject maskRegion, 1, 255);
				using (maskRegion)
				{
					HOperatorSet.Intersection(effective, maskRegion, out HObject clipped);
					effective.Dispose();
					effective = clipped;
				}
			}
			return effective;
		}
		catch
		{
			effective.Dispose();
			throw;
		}
	}

	private static HObject BuildBlindRegion(IReadOnlyList<(float[] Xs, float[] Ys)> areas, int width, int height)
	{
		HOperatorSet.GenEmptyRegion(out HObject union);
		try
		{
			foreach ((float[] xs, float[] ys) in areas)
			{
				if (xs == null || ys == null || xs.Length < 3 || xs.Length != ys.Length)
				{
					continue;
				}
				double[] rows = ys.Select(y => (double)Math.Clamp(y, 0, height - 1)).ToArray();
				double[] cols = xs.Select(x => (double)Math.Clamp(x, 0, width - 1)).ToArray();
				HOperatorSet.GenRegionPolygonFilled(out HObject polygon, new HTuple(rows), new HTuple(cols));
				using (polygon)
				{
					HOperatorSet.Union2(union, polygon, out HObject merged);
					union.Dispose();
					union = merged;
				}
			}
			return union;
		}
		catch
		{
			union.Dispose();
			throw;
		}
	}

	/// <summary>
	/// 阈值二值化（帮助 GUID-F5B9D37D...:130-189）：
	/// 1 已二值化（非 0 为前景）；2 单阈值（亮于背景 ≥Low，暗于背景 &lt;Low）；
	/// 3 双阈值；4 自动阈值（HALCON max_separability）。
	/// 5/6 软阈值（探针实测，artifacts/vm-evidence/blob-probe）：
	///   5 固定软阈值：过渡带 [LowSoftThreshold, HightSoftThreshold]，权重按像素灰度线性升到 255；
	///   6 相对软阈值：先按直方图百分位求过渡带，左尾 SoftLeftRatio%、右尾 SoftRightRatio% 被排除，
	///     低/高百分位 = 左尾 + SoftLowRatio/SoftHighRatio × 剩余区间；
	///   连通域判据取「权重 &gt; 0」的外沿：亮目标 Softness&gt;0 用低阈值、Softness=0 用高阈值；
	///   暗目标两种柔和度都取高阈值（探针 Polarity=1 实测）。
	/// 注：原厂在此分支把权重场本身作为 BinaryImage 输出；本实现二值图仍输出 0/255，Blob 集合与面积一致。
	/// </summary>
	private static HObject Binarize(HObject image, HObject domain, BlobFindOptions options)
	{
		int low = Math.Clamp(options.LowThreshold, 0, 255);
		int high = Math.Clamp(options.HightThreshold, 0, 255);
		switch (options.ThresholdType)
		{
			case 1:
				HOperatorSet.Threshold(image, out HObject already, 1, 255);
				return already;

			case 2:
				if (options.Polarity == 0)
				{
					HOperatorSet.Threshold(image, out HObject bright, low, 255);
					return bright;
				}
				HOperatorSet.Threshold(image, out HObject dark, 0, Math.Max(0, low - 1));
				return dark;

			case 3:
				if (low <= high)
				{
					HOperatorSet.Threshold(image, out HObject inside, low, high);
					return inside;
				}
				HOperatorSet.Threshold(image, out HObject below, 0, Math.Max(0, high - 1));
				try
				{
					HOperatorSet.Threshold(image, out HObject above, Math.Min(255, low + 1), 255);
					try
					{
						HOperatorSet.Union2(below, above, out HObject outside);
						return outside;
					}
					finally
					{
						above.Dispose();
					}
				}
				finally
				{
					below.Dispose();
				}

			case 4:
				try
				{
					HOperatorSet.BinaryThreshold(image, out HObject otsu, "max_separability",
						options.Polarity == 0 ? "light" : "dark", out HTuple _);
					return otsu;
				}
				catch (HOperatorException ex)
				{
					throw new InvalidOperationException(
						$"斑点查找自动阈值失败（图像灰度分布不足以自动分割，可能为单一灰度图）：{ex.Message}", ex);
				}

			default:
			{
				// 5/6 软阈值
				int softLow = Math.Clamp(options.LowSoftThreshold, 0, 255);
				int softHigh = Math.Clamp(options.HightSoftThreshold, 0, 255);
				if (options.ThresholdType == 6)
				{
					ComputeRelativeThresholds(image, domain, options, out softLow, out softHigh);
				}
				bool smooth = options.Softness > 0;
				if (options.Polarity == 0)
				{
					int start = smooth ? Math.Min(255, softLow + 1) : Math.Clamp(softHigh, 0, 255);
					HOperatorSet.Threshold(image, out HObject softBright, start, 255);
					return softBright;
				}
				HOperatorSet.Threshold(image, out HObject softDark, 0, Math.Max(0, softHigh - 1));
				return softDark;
			}
		}
	}

	/// <summary>相对软阈值：在 ROI/掩膜有效域上取灰度直方图，按尾部比例与低/高比例求百分位灰度。</summary>
	private static void ComputeRelativeThresholds(HObject image, HObject domain, BlobFindOptions options,
		out int lowThreshold, out int highThreshold)
	{
		lowThreshold = 0;
		highThreshold = 255;
		HOperatorSet.MinMaxGray(domain, image, 0, out HTuple minGray, out HTuple maxGray, out HTuple _);
		int minValue = 0;
		int maxValue = 255;
		using (minGray)
		using (maxGray)
		{
			minValue = (int)Math.Clamp(minGray.D, 0d, 255d);
			maxValue = (int)Math.Clamp(maxGray.D, 0d, 255d);
		}
		if (maxValue <= minValue)
		{
			lowThreshold = minValue;
			highThreshold = maxValue;
			return;
		}
		double span = maxValue - minValue + 1d;
		double left = Math.Clamp(options.SoftLeftRatio, 0, 100);
		double right = Math.Clamp(options.SoftRightRatio, 0, 100);
		double remain = Math.Max(0d, 100d - left - right);
		double lowPercent = Math.Clamp(left + options.SoftLowRatio * remain / 100d, 0d, 100d);
		double highPercent = Math.Clamp(left + options.SoftHighRatio * remain / 100d, 0d, 100d);
		lowThreshold = minValue + (int)Math.Floor(lowPercent / 100d * span);
		highThreshold = minValue + (int)Math.Floor(highPercent / 100d * span);
		lowThreshold = Math.Clamp(lowThreshold, 0, 255);
		highThreshold = Math.Clamp(highThreshold, 0, 255);
	}

	/// <summary>孔洞填充：孔洞面积 ≤ HoleMinArea 时并入 Blob（帮助 :282-285）。HoleMinArea=0 不填充。</summary>
	private static HObject FillHoles(HObject binary, int holeMinArea)
	{
		HObject result = Clone(binary);
		if (holeMinArea <= 0)
		{
			return result;
		}
		try
		{
			HOperatorSet.FillUp(binary, out HObject filled);
			using (filled)
			{
				HOperatorSet.Difference(filled, binary, out HObject holes);
				using (holes)
				{
					HOperatorSet.Connection(holes, out HObject holeParts);
					using (holeParts)
					{
						HOperatorSet.CountObj(holeParts, out HTuple count);
						for (int i = 1; i <= count.I; i++)
						{
							HOperatorSet.SelectObj(holeParts, out HObject hole, i);
							try
							{
								HOperatorSet.AreaCenter(hole, out HTuple area, out HTuple _, out HTuple _);
								using (area)
								{
									if (area.D <= holeMinArea)
									{
										HOperatorSet.Union2(result, hole, out HObject merged);
										result.Dispose();
										result = merged;
									}
								}
							}
							finally
							{
								hole.Dispose();
							}
						}
					}
				}
			}
			return result;
		}
		catch
		{
			result.Dispose();
			throw;
		}
	}

	/// <summary>连通域拆分：8 连通用 HALCON connection；4 连通用自研标号（HALCON connection 固定 8 连通）。</summary>
	public static List<HObject> ConnectComponents(HObject binary, int connectivity, int width, int height)
	{
		List<HObject> regions = new List<HObject>();
		if (connectivity == 8)
		{
			HOperatorSet.Connection(binary, out HObject connections);
			HOperatorSet.CountObj(connections, out HTuple count);
			for (int i = 1; i <= count.I; i++)
			{
				HOperatorSet.SelectObj(connections, out HObject region, i);
				regions.Add(region);
			}
			connections.Dispose();
			return regions;
		}
		int[] labels = Label4(binary, width, height, out int labelCount);
		if (labelCount == 0)
		{
			return regions;
		}
		GCHandle handle = GCHandle.Alloc(labels, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject labelImage, "int4", width, height, handle.AddrOfPinnedObject());
			using (labelImage)
			{
				for (int label = 1; label <= labelCount; label++)
				{
					HOperatorSet.Threshold(labelImage, out HObject region, label, label);
					regions.Add(region);
				}
			}
		}
		finally
		{
			handle.Free();
		}
		return regions;
	}

	/// <summary>4 连通标号（两次扫描 + 并查集），返回按行扫描序号压缩的标号图（0 为背景）。</summary>
	private static int[] Label4(HObject binary, int width, int height, out int labelCount)
	{
		HOperatorSet.RegionToBin(binary, out HObject binImage, 255, 0, width, height);
		byte[] buffer;
		HOperatorSet.GetImagePointer1(binImage, out HTuple pointer, out HTuple _, out HTuple w, out HTuple h);
		using (pointer)
		using (w)
		using (h)
		{
			int stride = w.I * h.I;
			buffer = new byte[stride];
			Marshal.Copy((IntPtr)pointer.L, buffer, 0, buffer.Length);
		}
		binImage.Dispose();

		int total = width * height;
		int[] labels = new int[total];
		int[] parent = new int[total];
		for (int i = 0; i < total; i++)
		{
			parent[i] = i;
		}
		for (int row = 0; row < height; row++)
		{
			for (int col = 0; col < width; col++)
			{
				int index = row * width + col;
				if (buffer[index] == 0)
				{
					continue;
				}
				int current = -1;
				if (col > 0 && buffer[index - 1] != 0)
				{
					current = Find(parent, labels[index - 1]);
				}
				if (row > 0 && buffer[index - width] != 0)
				{
					int up = Find(parent, labels[index - width]);
					if (current < 0)
					{
						current = up;
					}
					else
					{
						Union(parent, current, up);
						current = Find(parent, current);
					}
				}
				labels[index] = current < 0 ? index : current;
			}
		}
		int[] compact = new int[total];
		int next = 0;
		for (int i = 0; i < total; i++)
		{
			if (labels[i] == 0)
			{
				continue;
			}
			int root = Find(parent, labels[i]);
			if (compact[root] == 0)
			{
				compact[root] = ++next;
			}
			labels[i] = compact[root];
		}
		labelCount = next;
		return labels;
	}

	private static int Find(int[] parent, int value)
	{
		int root = value;
		while (parent[root] != root)
		{
			root = parent[root];
		}
		while (parent[value] != root)
		{
			int next = parent[value];
			parent[value] = root;
			value = next;
		}
		return root;
	}

	private static void Union(int[] parent, int a, int b)
	{
		int rootA = Find(parent, a);
		int rootB = Find(parent, b);
		if (rootA != rootB)
		{
			parent[Math.Max(rootA, rootB)] = Math.Min(rootA, rootB);
		}
	}

	/// <summary>逐 Blob 特征计算（字段与 BlobFindResult 逐项对应）。</summary>
	private static BlobItem ComputeBlob(HObject region, HObject image, BlobFindOptions options)
	{
		BlobItem item = new BlobItem();
		HOperatorSet.AreaCenter(region, out HTuple area, out HTuple row, out HTuple col);
		using (area)
		using (row)
		using (col)
		{
			item.Area = area.D;
			item.CentroidY = row.D;
			item.CentroidX = col.D;
		}

		HOperatorSet.Contlength(region, out HTuple perimeter);
		using (perimeter)
		{
			item.Perimeter = perimeter.D;
		}

		HOperatorSet.SmallestRectangle2(region, out HTuple boxRow, out HTuple boxCol,
			out HTuple phi, out HTuple length1, out HTuple length2);
		using (boxRow)
		using (boxCol)
		using (phi)
		using (length1)
		using (length2)
		{
			// HALCON 的 length1/2 是「像素中心」半边长，20 像素方块返回 9.5；原厂按像素占域计边（20），
			// 这里补 1 像素使矩形度对轴对齐矩形为 1（帮助 :350-353「矩形的矩形度为 1」）。
			double first = length1.D * 2d + 1d;
			double second = length2.D * 2d + 1d;
			double angle = RadToDeg(phi.D);
			if (first >= second)
			{
				item.LongAxis = first;
				item.ShortAxis = second;
			}
			else
			{
				item.LongAxis = second;
				item.ShortAxis = first;
				angle += 90d;
			}
			item.BoxWidth = item.LongAxis;
			item.BoxHeight = item.ShortAxis;
			item.BoxAngle = NormalizeAngle(angle);
			item.BoxCenterX = boxCol.D;
			item.BoxCenterY = boxRow.D;
		}

		HOperatorSet.SmallestRectangle1(region, out HTuple row1, out HTuple col1, out HTuple row2, out HTuple col2);
		using (row1)
		using (col1)
		using (row2)
		using (col2)
		{
			item.RectTop = row1.D;
			item.RectLeft = col1.D;
			item.RectBottom = row2.D;
			item.RectRight = col2.D;
			item.RectWidth = col2.D - col1.D + 1d;
			item.RectHeight = row2.D - row1.D + 1d;
			item.RectCenterX = (col1.D + col2.D) / 2d;
			item.RectCenterY = (row1.D + row2.D) / 2d;
		}

		// SelectByHistInfo=false 时原厂不计算灰度信息，三项恒 0；true 时对比度 = (Max-Min+1)/2
		// （探针：灰度区间 100..200 → 50.5，100..201 → 51，100..255 → 78）。
		if (options.SelectByHistInfo)
		{
			HOperatorSet.MinMaxGray(region, image, 0, out HTuple minGray, out HTuple maxGray, out HTuple _);
			using (minGray)
			using (maxGray)
			{
				item.MinGray = minGray.D;
				item.MaxGray = maxGray.D;
				// 灰度恒定时原厂 Contrast=0（探针 255/255 → 0），有跨度时 = (Max-Min+1)/2。
				item.Contrast = maxGray.D > minGray.D ? (maxGray.D - minGray.D + 1d) / 2d : 0d;
			}
		}

		HOperatorSet.GenContourRegionXld(region, out HObject contours, "border");
		using (contours)
		{
			HOperatorSet.CountObj(contours, out HTuple contourCount);
			for (int i = 1; i <= contourCount.I; i++)
			{
				HOperatorSet.SelectObj(contours, out HObject contour, i);
				try
				{
					HOperatorSet.GetContourXld(contour, out HTuple rows, out HTuple cols);
					using (rows)
					using (cols)
					{
						for (int p = 0; p < rows.Length; p++)
						{
							item.Contour.Add((cols[p].D, rows[p].D));
						}
					}
				}
				finally
				{
					contour.Dispose();
				}
			}
		}

		HOperatorSet.GetRegionPoints(region, out HTuple pointRows, out HTuple pointCols);
		using (pointRows)
		using (pointCols)
		{
			for (int p = 0; p < pointRows.Length; p++)
			{
				item.RegionPoints.Add((pointCols[p].D, pointRows[p].D));
			}
		}

		item.Circularity = ComputeCircularity(item);
		item.Rectangularity = item.LongAxis > 0 && item.ShortAxis > 0
			? Clamp01(item.Area / (item.LongAxis * item.ShortAxis))
			: 0d;
		item.AxisRatio = item.LongAxis > 0 ? item.ShortAxis / item.LongAxis : 0d;
		item.CenterBias = Math.Sqrt(
			(item.CentroidX - item.BoxCenterX) * (item.CentroidX - item.BoxCenterX)
			+ (item.CentroidY - item.BoxCenterY) * (item.CentroidY - item.BoxCenterY));

		HOperatorSet.EllipticAxis(region, out HTuple radiusA, out HTuple radiusB, out HTuple axisPhi);
		using (radiusA)
		using (radiusB)
		using (axisPhi)
		{
			item.AxisAngle = NormalizeAngle(RadToDeg(axisPhi.D));
		}
		item.Score = ComputeScore(item, options);
		return item;
	}

	/// <summary>
	/// Score 判据（原生探针取证，artifacts/vm-evidence/blob-probe）：
	/// 对每个「SelectByX=true 且 WeightX&gt;0」的特征，sim = 1 - |x-mid|/mid，mid=(Min+Max)/2，截断 0..1；
	/// Score = Σ(WeightX·sim) / Σ(WeightX)；无入选特征时 1。
	/// 权重是 0..100 的相对权值（探针：Area=100/Circularity=100 → 0.2866，50 → 0.2051，1 → 0.0468）。
	/// CenterBias 的区间固定为内核默认 0..10000（探针改 MaxCenterBias 不改变 Score）。
	/// </summary>
	private static double ComputeScore(BlobItem item, BlobFindOptions options)
	{
		double weighted = 0d;
		double totalWeight = 0d;
		void Include(bool selected, int weight, double min, double max, double value)
		{
			if (!selected || weight <= 0)
			{
				return;
			}
			double mid = (min + max) / 2d;
			if (mid <= 0d)
			{
				return;
			}
			double sim = 1d - Math.Abs(value - mid) / mid;
			weighted += weight * Clamp01(sim);
			totalWeight += weight;
		}
		Include(options.SelectByArea, options.AreaWeight, options.MinArea, options.MaxArea, item.Area);
		Include(options.SelectByPerimeter, options.PerimeterWeight, options.MinPerimeter, options.MaxPerimeter, item.Perimeter);
		Include(options.SelectByShortAxis, options.ShortAxisWeight, options.MinShortAxis, options.MaxShortAxis, item.ShortAxis);
		Include(options.SelectByLongAxis, options.LongAxisWeight, options.MinLongAxis, options.MaxLongAxis, item.LongAxis);
		Include(options.AxisRatioEnable, options.RatioWeight, options.MinAxisRatio, options.MaxAxisRatio, item.AxisRatio);
		Include(options.SelectByCircularuty, options.CircularityWeight, options.MinCircularity, options.MaxCircularity, item.Circularity);
		Include(options.SelectByRectangularity, options.RectangularityWeight, options.MinRectangularity, options.MaxRectangularity, item.Rectangularity);
		Include(options.SelectByCentraBias, options.CentraBiasWeight, 0d, 10000d, item.CenterBias);
		Include(options.SelectByBoxAngle, options.BoxAngleWeight, options.MinBoxAngle, options.MaxBoxAngle, item.BoxAngle);
		Include(options.SelectByRectWidth, options.RectWidthWeight, options.MinRectWidth, options.MaxRectWidth, item.RectWidth);
		Include(options.SelectByRectHeight, options.RectHeightWeight, options.MinRectHeight, options.MaxRectHeight, item.RectHeight);
		return totalWeight <= 0d ? 1d : Clamp01(weighted / totalWeight);
	}

	/// <summary>最大面积内接矩形：HALCON inner_rectangle1（轴对齐最大内接矩形），角度恒 0。
	/// 原厂内接框在 L 形上会给出超出区域的 40×40（近似/不保证严格内接），本实现取严格内接矩形。</summary>
	private static void ComputeInscribedBox(BlobItem item, HObject region)
	{
		HOperatorSet.InnerRectangle1(region, out HTuple row1, out HTuple col1, out HTuple row2, out HTuple col2);
		using (row1)
		using (col1)
		using (row2)
		using (col2)
		{
			if (row2.D < row1.D || col2.D < col1.D)
			{
				return;
			}
			item.InscribedCenterX = (col1.D + col2.D) / 2d;
			item.InscribedCenterY = (row1.D + row2.D) / 2d;
			item.InscribedWidth = col2.D - col1.D + 1d;
			item.InscribedHeight = row2.D - row1.D + 1d;
			item.InscribedAngle = 0d;
		}
	}

	/// <summary>圆形度 = S / (π·d²)，d = 质心到轮廓点最大距离（帮助 :341-345）。</summary>
	private static double ComputeCircularity(BlobItem item)
	{
		double maxDistance = 0d;
		foreach ((double x, double y) in item.Contour)
		{
			double dx = x - item.CentroidX;
			double dy = y - item.CentroidY;
			double distance = dx * dx + dy * dy;
			if (distance > maxDistance)
			{
				maxDistance = distance;
			}
		}
		if (maxDistance <= 0)
		{
			return 0d;
		}
		return Clamp01(item.Area / (Math.PI * maxDistance));
	}

	private static bool PassesSelection(BlobItem item, BlobFindOptions options)
	{
		if (options.ScoreLimitEnable
			&& (item.Score < options.ScoreLimitLow || item.Score > options.ScoreLimitHigh))
		{
			return false;
		}
		if (options.SelectByArea && (item.Area < options.MinArea || item.Area > options.MaxArea))
		{
			return false;
		}
		if (options.SelectByPerimeter && (item.Perimeter < options.MinPerimeter || item.Perimeter > options.MaxPerimeter))
		{
			return false;
		}
		if (options.SelectByShortAxis && (item.ShortAxis < options.MinShortAxis || item.ShortAxis > options.MaxShortAxis))
		{
			return false;
		}
		if (options.SelectByLongAxis && (item.LongAxis < options.MinLongAxis || item.LongAxis > options.MaxLongAxis))
		{
			return false;
		}
		if (options.SelectByCircularuty && (item.Circularity < options.MinCircularity || item.Circularity > options.MaxCircularity))
		{
			return false;
		}
		if (options.SelectByRectangularity && (item.Rectangularity < options.MinRectangularity || item.Rectangularity > options.MaxRectangularity))
		{
			return false;
		}
		if (options.SelectByCentraBias && (item.CenterBias < options.MinCenterBias || item.CenterBias > options.MaxCenterBias))
		{
			return false;
		}
		if (options.AxisRatioEnable && (item.AxisRatio < options.MinAxisRatio || item.AxisRatio > options.MaxAxisRatio))
		{
			return false;
		}
		if (options.SelectByBoxAngle && (item.BoxAngle < options.MinBoxAngle || item.BoxAngle > options.MaxBoxAngle))
		{
			return false;
		}
		if (options.SelectByRectWidth && (item.RectWidth < options.MinRectWidth || item.RectWidth > options.MaxRectWidth))
		{
			return false;
		}
		if (options.SelectByRectHeight && (item.RectHeight < options.MinRectHeight || item.RectHeight > options.MaxRectHeight))
		{
			return false;
		}
		return true;
	}

	private static void SortBlobs(List<BlobItem> items, BlobFindOptions options)
	{
		if (options.SortMode == 3)
		{
			return;
		}
		Func<BlobItem, double> key = options.SortFeature switch
		{
			2 => item => item.Perimeter,
			3 => item => item.Circularity,
			4 => item => item.Rectangularity,
			5 => item => item.CentroidX,
			6 => item => item.CentroidY,
			7 => item => item.BoxAngle,
			8 => item => item.BoxWidth,
			9 => item => item.BoxHeight,
			0xA => item => item.RectLeft,
			0xB => item => item.RectTop,
			0xC => item => item.AxisAngle,
			0xD => item => item.AxisRatio,
			_ => item => item.Area
		};
		if (options.SortMode == 1)
		{
			items.Sort((a, b) => key(a).CompareTo(key(b)));
		}
		else
		{
			items.Sort((a, b) => key(b).CompareTo(key(a)));
		}
	}

	/// <summary>模块状态判定：数量为 0 时仅 OKWhenNumIsZero 允许 OK（帮助 :413-414）。</summary>
	public static int Judge(IReadOnlyList<BlobItem> blobs, double totalArea, BlobFindOptions options)
	{
		if (blobs.Count == 0)
		{
			return options.OKWhenNumIsZero ? 1 : 0;
		}
		if (options.BlobNumLimitEnable
			&& (blobs.Count < options.BlobNumLimitLow || blobs.Count > options.BlobNumLimitHigh))
		{
			return 0;
		}
		if (options.BlobTotalAreaLimitEnable
			&& (totalArea < options.BlobTotalAreaLimitLow || totalArea > options.BlobTotalAreaLimitHigh))
		{
			return 0;
		}
		foreach (BlobItem item in blobs)
		{
			if (options.BlobAreaLimitEnable
				&& (item.Area < options.BlobAreaLimitLow || item.Area > options.BlobAreaLimitHigh))
			{
				return 0;
			}
			if (options.CentroidXLimitEnable
				&& (item.CentroidX < options.CentroidXLimitLow || item.CentroidX > options.CentroidXLimitHigh))
			{
				return 0;
			}
			if (options.CentroidYLimitEnable
				&& (item.CentroidY < options.CentroidYLimitLow || item.CentroidY > options.CentroidYLimitHigh))
			{
				return 0;
			}
			if (options.AngleLimitEnable && (item.BoxAngle < options.AngleLimitLow || item.BoxAngle > options.AngleLimitHigh))
			{
				return 0;
			}
			if (options.CenterXLimitEnable
				&& (item.BoxCenterX < options.CenterXLimitLow || item.BoxCenterX > options.CenterXLimitHigh))
			{
				return 0;
			}
			if (options.CenterYLimitEnable
				&& (item.BoxCenterY < options.CenterYLimitLow || item.BoxCenterY > options.CenterYLimitHigh))
			{
				return 0;
			}
			if (options.BoxWidthLimitEnable
				&& (item.BoxWidth < options.BoxWidthLimitLow || item.BoxWidth > options.BoxWidthLimitHigh))
			{
				return 0;
			}
			if (options.BoxHeightLimitEnable
				&& (item.BoxHeight < options.BoxHeightLimitLow || item.BoxHeight > options.BoxHeightLimitHigh))
			{
				return 0;
			}
			if (options.PerimeterLimitEnable
				&& (item.Perimeter < options.PerimeterLimitLow || item.Perimeter > options.PerimeterLimitHigh))
			{
				return 0;
			}
			if (options.LongAxisLimitEnable
				&& (item.LongAxis < options.LongAxisLimitLow || item.LongAxis > options.LongAxisLimitHigh))
			{
				return 0;
			}
			if (options.ShortAxisLimitEnable
				&& (item.ShortAxis < options.ShortAxisLimitLow || item.ShortAxis > options.ShortAxisLimitHigh))
			{
				return 0;
			}
			if (options.CircularityLimitEnable
				&& (item.Circularity < options.CircularityLimitLow || item.Circularity > options.CircularityLimitHigh))
			{
				return 0;
			}
			if (options.RectangularityLimitEnable
				&& (item.Rectangularity < options.RectangularityLimitLow || item.Rectangularity > options.RectangularityLimitHigh))
			{
				return 0;
			}
		}
		return 1;
	}

	/// <summary>区域 → 0/255 MONO8 图；region 为 null 返回全 0 图（原厂掩膜按检测区域输出）。</summary>
	public static ImageData RegionToMono8(HObject region, int width, int height)
	{
		HObject source = region;
		bool cloned = false;
		if (source == null)
		{
			HOperatorSet.GenEmptyRegion(out source);
			cloned = true;
		}
		try
		{
			HOperatorSet.RegionToBin(source, out HObject image, 255, 0, width, height);
			try
			{
				HOperatorSet.GetImagePointer1(image, out HTuple pointer, out HTuple _, out HTuple w, out HTuple h);
				using (pointer)
				using (w)
				using (h)
				{
					int maskWidth = w.I;
					int maskHeight = h.I;
					byte[] buffer = new byte[maskWidth * maskHeight];
					Marshal.Copy((IntPtr)pointer.L, buffer, 0, buffer.Length);
					return new ImageData
					{
						ImageBuffer = buffer,
						Size = buffer.Length,
						Width = maskWidth,
						Height = maskHeight,
						PixelFormat = ImageData.GetPixelFormatByProtocol(ImageData.IMVS_PIX_MONO8),
						DetailedPixelFormat = Mono8DetailedPixelFormat
					};
				}
			}
			finally
			{
				image.Dispose();
			}
		}
		finally
		{
			if (cloned)
			{
				source.Dispose();
			}
		}
	}

	/// <summary>Blob 图像：输入图副本上把命中 Blob 像素置 255（输出约定，见报告「未取证」项）。</summary>
	private static ImageData PaintBlobs(ImageData image, HObject region)
	{
		ImageData mask = RegionToMono8(region, image.Width, image.Height);
		byte[] buffer = new byte[image.ImageBuffer.Length];
		Buffer.BlockCopy(image.ImageBuffer, 0, buffer, 0, buffer.Length);
		for (int i = 0; i < buffer.Length && i < mask.ImageBuffer.Length; i++)
		{
			if (mask.ImageBuffer[i] != 0)
			{
				buffer[i] = 255;
			}
		}
		return new ImageData
		{
			ImageBuffer = buffer,
			Size = buffer.Length,
			Width = image.Width,
			Height = image.Height,
			PixelFormat = ImageData.GetPixelFormatByProtocol(ImageData.IMVS_PIX_MONO8),
			DetailedPixelFormat = Mono8DetailedPixelFormat
		};
	}

	private static HObject UnionAll(IReadOnlyList<HObject> regions)
	{
		HOperatorSet.GenEmptyRegion(out HObject union);
		foreach (HObject region in regions)
		{
			HOperatorSet.Union2(union, region, out HObject merged);
			union.Dispose();
			union = merged;
		}
		return union;
	}

	public static HObject Clone(HObject region)
	{
		HOperatorSet.Union2(region, region, out HObject clone);
		return clone;
	}

	private static HObject Intersect(HObject left, HObject right)
	{
		HOperatorSet.Intersection(left, right, out HObject result);
		return result;
	}

	private static double RegionArea(HObject region)
	{
		using (region)
		{
			HOperatorSet.AreaCenter(region, out HTuple area, out HTuple _, out HTuple _);
			using (area)
			{
				return area.D;
			}
		}
	}

	private static double RadToDeg(double radians)
	{
		return radians * 180d / Math.PI;
	}

	/// <summary>角度归一到 (-180,180]（原厂夹具/角度口径）。</summary>
	public static double NormalizeAngle(double angle)
	{
		double value = angle;
		while (value > 180d)
		{
			value -= 360d;
		}
		while (value <= -180d)
		{
			value += 360d;
		}
		return value;
	}

	private static double Clamp01(double value)
	{
		if (value < 0d)
		{
			return 0d;
		}
		return value > 1d ? 1d : value;
	}
}
