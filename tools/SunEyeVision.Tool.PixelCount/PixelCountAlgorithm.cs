using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.PixelCount;

/// <summary>
/// 像素统计算法（原厂 Measurement/IMVSPixelCountModu，非 VA）。
/// 原厂算法体在原生 IMVSPixelCountModu.dll（自研库，不可反编译）；按 IVmPixelCount.h /
/// PixelCountCpp.h 的接口语义与 HALCON 后端等价重建：
///   - 低阈值≤灰度≤高阈值（LowThresh / HighThresh）的像素，落在检测区域内；
///   - GetPixelCount = 命中像素数；GetRatio = 命中数 / 检测区域面积；
///   - 输出掩膜（0/255）、按 BinaryEnable 输出二值图；
///   - 数量/比率判据由 CountLimitEnable / RatioLimitEnable 给出。
/// 仅支持 MONO8；POLYGON ROI 走屏蔽区多边形并集口径。
/// 原厂接口证据：IVmPixelCount.h:29/32/35（ROI/掩膜）、:57/:64（低/高阈值）、
/// :71/:78/:85（数量判据）、:92/:99/:106（比率判据）、:113（BinaryEnable）；
/// PixelCountCpp.h:30（GetPixelCount）、:37（GetRatio）、:145（Run）。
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
	public static HObject BuildRegion(CountRegion region)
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

	/// <summary>有效检测区域 = 检测区域 − 屏蔽区（SetMaskImage / ExternRoiType）。</summary>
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

	public static double RegionArea(HObject region)
	{
		HOperatorSet.AreaCenter(region, out HTuple area, out HTuple _, out HTuple _);
		using (area)
		{
			return area.Length == 1 ? area.D : 0d;
		}
	}

	/// <summary>执行统计：阈值命中 ∩ 检测区域 → 像素数 / 比率 → 掩膜 → 判据。</summary>
	public static PixelCountOutcome Run(HObject himage, HObject roiRegion, int lowThresh, int highThresh,
		CountRegion region, double regionArea, bool binaryEnable)
	{
		var outcome = new PixelCountOutcome();
		double area = regionArea > 0 ? regionArea : 1d;

		HOperatorSet.Threshold(himage, out HObject hit, lowThresh, highThresh);
		try
		{
			HOperatorSet.Intersection(hit, roiRegion, out HObject clipped);
			try
			{
				HOperatorSet.AreaCenter(clipped, out HTuple hitArea, out HTuple _, out HTuple _);
				using (hitArea)
				{
					outcome.PixelCount = hitArea.Length == 1 ? (int)hitArea.D : 0;
					outcome.Ratio = outcome.PixelCount / area;
				}
				// 输出掩膜 = 命中区域（0/255）。
				outcome.OutputMask = RenderMask(clipped, ImageWidth(himage), ImageHeight(himage));
				// 输出图像：BinaryEnable 时按 ROI 命中二值化（命中=255，其余=0），否则原样。
				if (binaryEnable)
				{
					outcome.OutputImage = RenderMask(clipped, ImageWidth(himage), ImageHeight(himage));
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
		return outcome;
	}

	private static int ImageWidth(HObject himage)
	{
		HOperatorSet.GetImageSize(himage, out HTuple w, out HTuple _);
		using (w) { return w.I; }
	}

	private static int ImageHeight(HObject himage)
	{
		HOperatorSet.GetImageSize(himage, out HTuple _, out HTuple h);
		using (h) { return h.I; }
	}

	/// <summary>区域 → 0/255 掩膜图（MONO8）。</summary>
	public static ImageData RenderMask(HObject region, int width, int height)
	{
		HOperatorSet.RegionToBin(region, out HObject maskImage, 255, 0, width, height);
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

	/// <summary>判据：数量/比率范围（原厂 CountLimit / RatioLimit）。</summary>
	public static bool Judge(bool countLimitEnable, int countLow, int countHigh,
		bool ratioLimitEnable, double ratioLow, double ratioHigh, int count, double ratio)
	{
		bool passed = true;
		if (countLimitEnable && (count < countLow || count > countHigh))
		{
			passed = false;
		}
		if (ratioLimitEnable && (ratio < ratioLow || ratio > ratioHigh))
		{
			passed = false;
		}
		return passed;
	}
}
