using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.BlobFindLabels;

/// <summary>
/// 标签斑点查找算法（原厂 Location/IMVSBlobFindLabelsModu）。
///
/// 原厂算法在 <c>IMVSBlobFindLabelsModu.dll</c> → <c>MVDMultiCategoryBlobFindCpp.dll</c> → <c>MVD_Algorithm.dll</c>
/// （自研库，不可反编译）。本实现按原厂帮助（GUID-30825B06-0A29-4B5D-B8D7-C4D873A04BA0）重建：
/// 「Blob标签分析直接在灰度图上处理；若若干像素点区域的平均灰度值相同且互不连通，
/// 判定为多个 Blob，类别标签的标签值相同」（帮助 :30-47）。即按类别灰度值分割灰度图 → 连通域 → 标签归属。
/// 其余特征定义与 Blob分析 同名参数一致（帮助 :124-130）。
/// </summary>
public static class BlobLabelsAlgorithm
{
	public const uint Mono8DetailedPixelFormat = 17301505u;

	private sealed class Entry
	{
		public BlobLabelsItem Item;
		public HObject Region;
		public int LabelGray;
	}

	public static BlobLabelsOutcome Run(ImageData image, ImageData mask, IReadOnlyList<BlobLabelsRoi> rois,
		IReadOnlyList<(float[] Xs, float[] Ys)> blindAreas, IReadOnlyList<BlobLabelsClass> classes,
		BlobLabelsOptions options)
	{
		EnsureMono8(image);
		Validate(options, classes);
		using HObject himage = ToHImage(image);
		using HObject domain = BuildDomain(rois, image.Width, image.Height);
		using HObject effective = BuildEffectiveDomain(domain, mask, blindAreas, image.Width, image.Height);

		HObject allBinary = null;
		HObject borderRegion = null;
		List<Entry> entries = new List<Entry>();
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

			foreach (BlobLabelsClass category in classes)
			{
				HOperatorSet.Threshold(himage, out HObject classPixels, category.GrayValue, category.GrayValue);
				using (classPixels)
				{
					HOperatorSet.Intersection(classPixels, effective, out HObject classRegion);
					if (allBinary == null)
					{
						allBinary = Clone(classRegion);
					}
					else
					{
						HOperatorSet.Union2(allBinary, classRegion, out HObject merged);
						allBinary.Dispose();
						allBinary = merged;
					}

					List<HObject> components = ConnectComponents(classRegion, options.Connectivity, image.Width, image.Height);
					classRegion.Dispose();
					try
					{
					for (int i = 0; i < components.Count; i++)
					{
						HObject region = components[i];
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
							BlobLabelsItem item = ComputeBlob(region, himage);
							item.ClassLabel = category.Name;
							item.LabelValue = category.GrayValue;
							if (!PassesSelection(item, category, options))
							{
								region.Dispose();
								continue;
							}
							entries.Add(new Entry { Item = item, Region = region, LabelGray = category.GrayValue });
						}
						catch
						{
							region.Dispose();
							throw;
						}
					}
					}
					finally
					{
						foreach (HObject component in components)
						{
							component?.Dispose();
						}
					}
				}
			}

			SortEntries(entries, options);
			if (options.FindNum > 0 && entries.Count > options.FindNum)
			{
				for (int i = options.FindNum; i < entries.Count; i++)
				{
					entries[i].Region.Dispose();
				}
				entries.RemoveRange(options.FindNum, entries.Count - options.FindNum);
			}

			using HObject union = UnionAll(entries.Select(e => e.Region).ToList());
			BlobLabelsOutcome outcome = new BlobLabelsOutcome();
			outcome.Blobs.AddRange(entries.Select(e => e.Item));
			outcome.TotalArea = outcome.Blobs.Sum(item => item.Area);
			outcome.ModuStatus = Judge(outcome.Blobs, outcome.TotalArea, options);
			outcome.OutputMask = RegionToMono8(entries.Count == 0 ? null : union, image.Width, image.Height);
			outcome.BinaryImage = allBinary == null ? null : RegionToMono8(allBinary, image.Width, image.Height);
			outcome.BlobImage = options.BolbImageEnable ? PaintBlobs(image, entries) : null;
			return outcome;
		}
		finally
		{
			allBinary?.Dispose();
			borderRegion?.Dispose();
			foreach (Entry entry in entries)
			{
				entry.Region.Dispose();
			}
		}
	}

	private static void Validate(BlobLabelsOptions options, IReadOnlyList<BlobLabelsClass> classes)
	{
		if (classes == null || classes.Count == 0)
		{
			throw new InvalidOperationException(
				"Blob标签分析未取到类别信息（ClassInfo.ClassName / ClassInfo.GrayValue）：原厂由前序 DL 分割模块提供成对的类别名称与灰度值。");
		}
		if (options.Connectivity != 4 && options.Connectivity != 8)
		{
			throw new InvalidOperationException($"Blob标签分析连通性 {options.Connectivity} 无效：只支持 4 或 8。");
		}
		if (options.OverlapRatio > 0)
		{
			throw new NotSupportedException($"Blob标签分析最小重叠比例={options.OverlapRatio} 尚未迁移：原厂重叠合并判据未取证。");
		}
	}

	/// <summary>非 8 位输入显式拒绝（同批口径：16bit/彩色不静默降级）。</summary>
	private static void EnsureMono8(ImageData image)
	{
		if (image == null)
		{
			throw new InvalidOperationException("Blob标签分析未取到输入图像。");
		}
		if (image.PixelFormat.BitsPerPixel != 8 || image.ImageBuffer.Length != image.Width * image.Height)
		{
			throw new NotSupportedException(
				$"Blob标签分析当前仅支持 MONO8 图像，输入像素格式={image.PixelFormat}（协议值 {image.DetailedPixelFormat}）。");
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

	public static HObject BuildDomain(IReadOnlyList<BlobLabelsRoi> rois, int width, int height)
	{
		if (rois == null || rois.Count == 0)
		{
			HOperatorSet.GenRectangle1(out HObject full, 0, 0, height - 1, width - 1);
			return full;
		}
		HOperatorSet.GenEmptyRegion(out HObject union);
		try
		{
			foreach (BlobLabelsRoi roi in rois)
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

	private static HObject BuildRoiRegion(BlobLabelsRoi roi, int width, int height)
	{
		if (roi.IsPolygon)
		{
			if (roi.PolygonXs == null || roi.PolygonYs == null || roi.PolygonXs.Length < 3)
			{
				throw new InvalidOperationException("Blob标签分析多边形 ROI 顶点不足 3 个。");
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
			throw new InvalidOperationException("Blob标签分析矩形 ROI 宽高无效。");
		}
		HOperatorSet.GenRectangle2(out HObject rect, roi.CenterY, roi.CenterX,
			-roi.AngleDegrees * Math.PI / 180d, roi.Width / 2d, roi.Height / 2d);
		return rect;
	}

	private static HObject BuildAnnulus(BlobLabelsRoi roi)
	{
		if (!(roi.OuterRadius > roi.InnerRadius) || roi.InnerRadius < 0)
		{
			throw new InvalidOperationException(
				$"Blob标签分析环形 ROI 无效：内半径 {roi.InnerRadius}、外半径 {roi.OuterRadius}。");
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

	private static HObject BuildEffectiveDomain(HObject domain, ImageData mask,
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

	private static BlobLabelsItem ComputeBlob(HObject region, HObject image)
	{
		BlobLabelsItem item = new BlobLabelsItem();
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
			// 同斑点查找：HALCON 半边长按像素中心计，补 1 像素使矩形度对轴对齐矩形为 1。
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
		return item;
	}

	private static double ComputeCircularity(BlobLabelsItem item)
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

	/// <summary>
	/// 面积筛选：标签面积使能与全局面积使能互斥（帮助 :111-114），标签级优先；
	/// 未配置 Min_/Max_ 的类别不做面积筛选（参数不存在即为原厂缺省不启用）。
	/// </summary>
	private static bool PassesSelection(BlobLabelsItem item, BlobLabelsClass category, BlobLabelsOptions options)
	{
		if (options.LabelWiseAreaSelectEnable)
		{
			if (category.HasAreaRange)
			{
				bool inside = item.Area >= category.MinArea && item.Area <= category.MaxArea;
				if (category.Inverse ? inside : !inside)
				{
					return false;
				}
			}
		}
		else if (options.SelectByArea && (item.Area < options.MinArea || item.Area > options.MaxArea))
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
		return true;
	}

	private static void SortEntries(List<Entry> entries, BlobLabelsOptions options)
	{
		if (options.SortMode == 3)
		{
			return;
		}
		Func<BlobLabelsItem, double> key = options.SortFeature switch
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
			entries.Sort((a, b) => key(a.Item).CompareTo(key(b.Item)));
		}
		else
		{
			entries.Sort((a, b) => key(b.Item).CompareTo(key(a.Item)));
		}
	}

	public static int Judge(IReadOnlyList<BlobLabelsItem> blobs, double totalArea, BlobLabelsOptions options)
	{
		if (blobs.Count == 0)
		{
			return 0;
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
		foreach (BlobLabelsItem item in blobs)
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

	/// <summary>Blob 图像：输入图副本上把每个命中 Blob 的像素置为其类别灰度值（标签可视化约定，见报告）。</summary>
	private static ImageData PaintBlobs(ImageData image, List<Entry> entries)
	{
		byte[] buffer = new byte[image.ImageBuffer.Length];
		Buffer.BlockCopy(image.ImageBuffer, 0, buffer, 0, buffer.Length);
		foreach (Entry entry in entries)
		{
			ImageData mask = RegionToMono8(entry.Region, image.Width, image.Height);
			byte value = (byte)Math.Clamp(entry.LabelGray, 0, 255);
			for (int i = 0; i < buffer.Length && i < mask.ImageBuffer.Length; i++)
			{
				if (mask.ImageBuffer[i] != 0)
				{
					buffer[i] = value;
				}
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
