using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.PixelCountVA;

/// <summary>
/// 像素统计算法：检测区域内按阈值范围逐条统计像素数与占比 → 输出 0/255 掩膜 → 判据。
///
/// 原厂算法在原生 <c>IMVSPixelCountModuVA.dll</c>（自研库，不可反编译），本实现按参数语义等价重建：
/// 每个阈值范围条目 i 统计「检测区域内满足 min_Threshold_i ≤ 灰度 ≤ max_Threshold_i」的像素数；
/// 掩膜 = 各条目命中像素并集（0/255）；比率 = 命中数 / 检测区域面积。
/// 仅支持 MONO8；彩色图像直接报错（原厂多通道阈值口径未取证，登记差异清单）。
/// </summary>
internal static class PixelCountAlgorithm
{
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

	/// <summary>构造检测区域（HALCON Region）。矩形（可带角度）或环形/扇形环。</summary>
	public static HObject BuildRegion(CountRegion region, int imageWidth, int imageHeight)
	{
		if (!region.IsAnnulus)
		{
			if (!(region.Width > 0) || !(region.Height > 0))
			{
				throw new InvalidOperationException("矩形检测区域宽高无效。");
			}
			HOperatorSet.GenRectangle2(out HObject rect, region.CenterY, region.CenterX,
				-region.AngleDegrees * Math.PI / 180d, region.Width / 2d, region.Height / 2d);
			return rect;
		}
		if (!(region.OuterRadius > region.InnerRadius) || !(region.InnerRadius >= 0))
		{
			throw new InvalidOperationException($"环形检测区域无效：内半径 {region.InnerRadius}、外半径 {region.OuterRadius}。");
		}
		// HALCON 无 gen_annulus 包装：环 = 外圆 − 内圆。
		HOperatorSet.GenCircle(out HObject outer, region.AnnulusCenterY, region.AnnulusCenterX, region.OuterRadius);
		try
		{
			if (region.AngleExtend >= 360d || region.AngleExtend <= 0d)
			{
				if (region.InnerRadius <= 0)
				{
					return outer;
				}
				HOperatorSet.GenCircle(out HObject inner, region.AnnulusCenterY, region.AnnulusCenterX, region.InnerRadius);
				try
				{
					HOperatorSet.Difference(outer, inner, out HObject ring);
					return ring;
				}
				finally
				{
					inner.Dispose();
				}
			}
			// 扇形环 = 环 ∩ 外径扇形。
			HOperatorSet.GenCircleSector(out HObject sector, region.AnnulusCenterY, region.AnnulusCenterX,
				region.OuterRadius, region.StartAngle * Math.PI / 180d, region.AngleExtend * Math.PI / 180d);
			using (sector)
			{
				if (region.InnerRadius > 0)
				{
					HOperatorSet.GenCircle(out HObject inner, region.AnnulusCenterY, region.AnnulusCenterX, region.InnerRadius);
					using (inner)
					{
						HOperatorSet.Difference(outer, inner, out HObject ring);
						try
						{
							HOperatorSet.Intersection(ring, sector, out HObject result);
							return result;
						}
						finally
						{
							ring.Dispose();
						}
					}
				}
				HOperatorSet.Intersection(outer, sector, out HObject pieResult);
				return pieResult;
			}
		}
		finally
		{
			outer.Dispose();
		}
	}

	/// <summary>
	/// 有效检测区域 = 检测区域 − 屏蔽区（原厂帮助：屏蔽区“代表图像中需屏蔽的 ROI 区域（不进行检测）”，
	/// 输出掩膜“根据检测区域和屏蔽区域计算”）。像素统计的数量与比率分母都按扣除后的区域计算。
	/// 无屏蔽区时返回检测区域的克隆，调用方统一按 using 释放。
	/// </summary>
	public static HObject SubtractBlindAreas(HObject roiRegion, List<(float[] Xs, float[] Ys)> areas, int width, int height)
	{
		if (areas.Count == 0)
		{
			HOperatorSet.Union2(roiRegion, roiRegion, out HObject clone);
			return clone;
		}
		using HObject blind = BuildBlindRegion(areas, width, height);
		HOperatorSet.Difference(roiRegion, blind, out HObject result);
		return result;
	}

	/// <summary>屏蔽区多边形并集区域（gen_region_polygon_filled 逐条并）。</summary>
	private static HObject BuildBlindRegion(List<(float[] Xs, float[] Ys)> areas, int width, int height)
	{
		HOperatorSet.GenEmptyRegion(out HObject union);
		foreach ((float[] xs, float[] ys) in areas)
		{
			double[] rows = new double[ys.Length];
			double[] cols = new double[xs.Length];
			for (int i = 0; i < xs.Length; i++)
			{
				rows[i] = Math.Clamp(ys[i], 0, height - 1);
				cols[i] = Math.Clamp(xs[i], 0, width - 1);
			}
			HOperatorSet.GenRegionPolygonFilled(out HObject polygon, new HTuple(rows), new HTuple(cols));
			try
			{
				HOperatorSet.Union2(union, polygon, out HObject merged);
				union.Dispose();
				union = merged;
			}
			finally
			{
				polygon.Dispose();
			}
		}
		return union;
	}

	/// <summary>检测区域面积（像素数）。</summary>
	public static double RegionArea(HObject region)
	{
		HOperatorSet.AreaCenter(region, out HTuple area, out HTuple _, out HTuple _);
		using (area)
		{
			if (area.Length != 1)
			{
				throw new InvalidOperationException("检测区域面积计算异常。");
			}
			return area.D;
		}
	}

	public static PixelCountOutcome Run(HObject himage, HObject roiRegion, IReadOnlyList<ThresholdRange> ranges,
		CountRegion region, double regionArea, Func<IReadOnlyList<int>, IReadOnlyList<double>, bool> judge)
	{
		var outcome = new PixelCountOutcome();
		double area = regionArea > 0 ? regionArea : 1d;
		HObject maskUnion = null;
		try
		{
			foreach (ThresholdRange range in ranges)
			{
				HOperatorSet.Threshold(himage, out HObject hit, range.Min, range.Max);
				try
				{
					HOperatorSet.Intersection(hit, roiRegion, out HObject clipped);
					try
					{
						HOperatorSet.AreaCenter(clipped, out HTuple hitArea, out HTuple _, out HTuple _);
						using (hitArea)
						{
							int count = hitArea.Length == 1 ? (int)hitArea.D : 0;
							outcome.Count.Add(count);
							outcome.Ratio.Add(count / area);
						}
						if (maskUnion == null)
						{
							// 克隆区域（无 CopyRegion 包装，Union2 自并实现）。
							HOperatorSet.Union2(clipped, clipped, out HObject clone);
							maskUnion = clone;
						}
						else
						{
							HOperatorSet.Union2(maskUnion, clipped, out HObject unioned);
							maskUnion.Dispose();
							maskUnion = unioned;
						}
					}
					finally
					{
						clipped.Dispose();
					}
				}
				finally
				{
					hit.Dispose();
				}
			}
		}
		finally
		{
			maskUnion?.Dispose();
		}

		if (region.IsAnnulus)
		{
			outcome.DetectAnnulusCenterX = region.AnnulusCenterX;
			outcome.DetectAnnulusCenterY = region.AnnulusCenterY;
			outcome.DetectAnnulusInnerRadius = region.InnerRadius;
			outcome.DetectAnnulusOuterRadius = region.OuterRadius;
			outcome.DetectAnnulusStartAngle = region.StartAngle;
			outcome.DetectAnnulusAngleExtend = region.AngleExtend;
			outcome.DetectCenterX = region.AnnulusCenterX;
			outcome.DetectCenterY = region.AnnulusCenterY;
			outcome.DetectWidth = region.OuterRadius * 2d;
			outcome.DetectHeight = region.OuterRadius * 2d;
			outcome.DetectAngle = 0d;
		}
		else
		{
			outcome.DetectCenterX = region.CenterX;
			outcome.DetectCenterY = region.CenterY;
			outcome.DetectWidth = region.Width;
			outcome.DetectHeight = region.Height;
			outcome.DetectAngle = region.AngleDegrees;
		}

		outcome.Passed = judge(outcome.Count, outcome.Ratio);
		return outcome;
	}

	/// <summary>命中像素并集 → 0/255 掩膜图（MONO8）。</summary>
	public static ImageData RenderMask(HObject maskUnion, int width, int height)
	{
		if (maskUnion == null)
		{
			return null;
		}
		HOperatorSet.RegionToBin(maskUnion, out HObject maskImage, 255, 0, width, height);
		try
		{
			HOperatorSet.GetImagePointer1(maskImage, out HTuple pointer, out HTuple _, out HTuple w, out HTuple h);
			using (pointer)
			using (w)
			using (h)
			{
				int maskWidth = w.I;
				int maskHeight = h.I;
				IntPtr bufferPtr = (IntPtr)pointer.L;
				byte[] buffer = new byte[maskWidth * maskHeight];
				Marshal.Copy(bufferPtr, buffer, 0, buffer.Length);
				return new ImageData
				{
					ImageBuffer = buffer,
					Size = buffer.Length,
					Width = maskWidth,
					Height = maskHeight,
					PixelFormat = ImageData.GetPixelFormatByProtocol(ImageData.IMVS_PIX_MONO8)
				};
			}
		}
		finally
		{
			maskImage.Dispose();
		}
	}

	/// <summary>判据：数量/比率范围（原厂 CountLimit/RatioLimit）。</summary>
	public static bool Judge(bool countLimitEnable, int countLow, int countHigh,
		bool ratioLimitEnable, double ratioLow, double ratioHigh,
		IReadOnlyList<int> counts, IReadOnlyList<double> ratios)
	{
		if (countLimitEnable)
		{
			foreach (int count in counts)
			{
				if (count < countLow || count > countHigh)
				{
					return false;
				}
			}
		}
		if (ratioLimitEnable)
		{
			foreach (double ratio in ratios)
			{
				if (ratio < ratioLow || ratio > ratioHigh)
				{
					return false;
				}
			}
		}
		return true;
	}
}
