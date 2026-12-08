using System;
using System.Runtime.InteropServices;
using System.Windows.Media;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageBinarization;

/// <summary>二值化参数快照（一次执行内不变，避免执行中途被界面改动影响）。</summary>
internal sealed class BinaryOptions
{
	public int BinaryType;      // 1 硬阈值 2 均值 3 高斯 4 OTSU 8 Sauvola
	public int CompareType;     // 0 >= 1 <= 2 == 3 !=
	public int NonRoiType;      // 0 ROI 外全黑 1 ROI 外保留原图
	public double LowThreshold;
	public double HighThreshold;
	public double ThresholdOffset;
	public int KernelWidth;
	public int KernelHeight;
	public int GaussKernelSize;
	public double GaussSigma;
	public double SauvolaAdjustCoef;
	public double SauvolaRange;
	public int SauvolaSegType;  // 0 暗于背景 1 亮于背景
	public int SauvolaWinWidth;
	public int SauvolaWinHeight;
}

/// <summary>执行结果：输出图像 + 掩膜图像（均为 MONO8）。</summary>
internal sealed class BinaryOutput
{
	public ImageData Image;
	public ImageData Mask;
}

/// <summary>ROI 选择：宽高为 0 表示整幅图；<see cref="IsAnnulus"/> 为真时按扇环处理。</summary>
internal struct RoiSelection
{
	public double CenterX;
	public double CenterY;
	public double Width;
	public double Height;
	public double AngleDeg;

	/// <summary>是否为扇环 ROI（InputROIAnnulus）。</summary>
	public bool IsAnnulus;

	public double InnerRadius;

	public double OuterRadius;

	public double StartAngleDeg;

	public double AngleExtentDeg;

	public bool IsFullImage => !IsAnnulus && (Width <= 0 || Height <= 0);
}

/// <summary>
/// 图像二值化算法（HALCON 链路，不经 CvEngine）。
///
/// 原厂由原生 IMVSBinaryModu.dll 完成，本类按原厂参数语义实现五种二值化方式。
/// 参数名与取值范围来自 ImageImageBinarizationParam（docs/07-工具逆向/decompiled/Managed/Binary/Cs）。
/// 无同图黄金样例，算法等价未确认项见差异清单。
/// </summary>
internal static class ImageBinarizationAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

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

	public static BinaryOutput Run(ImageData source, BinaryOptions options, RoiSelection roi, ImageData maskImage)
	{
		HObject sourceImage = ToHImage(source);
		HObject roiRegion = null;
		HObject work = null;
		HObject domain = null;
		HObject region = null;
		HObject maskRegion = null;
		HObject masked = null;
		HObject outside = null;
		HObject output = null;
		HObject painted = null;
		HObject maskOut = null;
		HObject maskPainted = null;
		try
		{
			roiRegion = roi.IsFullImage ? FullImageRegion(source.Width, source.Height)
				: (roi.IsAnnulus ? AnnulusRegion(roi) : RectangleRegion(roi));
			HOperatorSet.ReduceDomain(sourceImage, roiRegion, out work);
			HOperatorSet.GetDomain(work, out domain);

			region = Binarize(work, domain, options);

			if (maskImage?.ImageBuffer != null)
			{
				HObject maskHImage = ToHImage(maskImage);
				try
				{
					HOperatorSet.Threshold(maskHImage, out maskRegion, 1, 255);
					HOperatorSet.Intersection(region, maskRegion, out masked);
					region.Dispose();
					region = masked;
					masked = null;
				}
				finally
				{
					maskHImage.Dispose();
				}
			}

			// 输出图像：ROI 外按 NonROIPrcType 处理；ROI 内二值化为 0/255
			if (options.NonRoiType == 1)
			{
				HOperatorSet.CopyImage(sourceImage, out output);
			}
			else
			{
				HOperatorSet.GenImageConst(out output, "byte", source.Width, source.Height);
			}

			HOperatorSet.PaintRegion(region, output, out painted, 255, "fill");
			output.Dispose();
			output = painted;
			painted = null;

			if (options.NonRoiType == 1)
			{
				HOperatorSet.Difference(domain, region, out outside);
				HOperatorSet.PaintRegion(outside, output, out painted, 0, "fill");
				output.Dispose();
				output = painted;
				painted = null;
			}

			// 掩膜图像：有效检测域（ROI，含输入掩膜裁剪）为 255
			HOperatorSet.GenImageConst(out maskOut, "byte", source.Width, source.Height);
			HOperatorSet.PaintRegion(roiRegion, maskOut, out maskPainted, 255, "fill");
			maskOut.Dispose();
			maskOut = maskPainted;
			maskPainted = null;

			return new BinaryOutput
			{
				Image = ToImageData(output),
				Mask = ToImageData(maskOut)
			};
		}
		finally
		{
			maskPainted?.Dispose();
			maskOut?.Dispose();
			painted?.Dispose();
			output?.Dispose();
			outside?.Dispose();
			masked?.Dispose();
			maskRegion?.Dispose();
			region?.Dispose();
			domain?.Dispose();
			work?.Dispose();
			roiRegion?.Dispose();
			sourceImage.Dispose();
		}
	}

	private static HObject Binarize(HObject work, HObject domain, BinaryOptions options)
	{
		double low = options.LowThreshold + options.ThresholdOffset;
		double high = options.HighThreshold + options.ThresholdOffset;

		switch (options.BinaryType)
		{
			case 1:
				return HardThreshold(work, domain, options.CompareType, low, high);

			case 2:
				return MeanThreshold(work, domain, options);

			case 3:
				return GaussianThreshold(work, domain, options, low, high);

			case 4:
				HOperatorSet.BinaryThreshold(work, out HObject otsu, "max_separability",
					options.SauvolaSegType == 1 ? "light" : "dark", out HTuple _);
				return otsu;

			case 8:
				HOperatorSet.LocalThreshold(work, out HObject sauvola, "adapted",
					options.SauvolaSegType == 1 ? "light" : "dark",
					new HTuple("mask_size", "dyn_range"),
					new HTuple(Math.Max(3, Math.Max(options.SauvolaWinWidth, options.SauvolaWinHeight)), options.SauvolaRange));
				return sauvola;

			default:
				throw new NotSupportedException($"不支持的二值化类型：{options.BinaryType}");
		}
	}

	/// <summary>硬阈值：按比较类型在 [Low, High] 区间取/取反。</summary>
	private static HObject HardThreshold(HObject image, HObject domain, int compareType, double low, double high)
	{
		HOperatorSet.Threshold(image, out HObject inRange, low, high);
		try
		{
			switch (compareType)
			{
				case 0:
					HOperatorSet.CopyObj(inRange, out HObject copy, 1, -1);
					return copy;
				case 1:
					HOperatorSet.Difference(domain, inRange, out HObject outside);
					return outside;
				case 2:
					HOperatorSet.Threshold(image, out HObject equal, low, low);
					return equal;
				case 3:
					HOperatorSet.Threshold(image, out HObject equalRegion, low, low);
					try
					{
						HOperatorSet.Difference(domain, equalRegion, out HObject notEqual);
						return notEqual;
					}
					finally
					{
						equalRegion.Dispose();
					}
				default:
					throw new NotSupportedException($"不支持的比较类型：{compareType}");
			}
		}
		finally
		{
			inRange.Dispose();
		}
	}

	/// <summary>均值二值化：与局部均值之差（加偏移）再取阈值。</summary>
	private static HObject MeanThreshold(HObject work, HObject domain, BinaryOptions options)
	{
		int width = Math.Max(1, options.KernelWidth);
		int height = Math.Max(1, options.KernelHeight);
		HOperatorSet.MeanImage(work, out HObject mean, width, height);
		HObject diff = null;
		try
		{
			// byte 相减会截断，先加 128 再比较，保证负差可见
			HOperatorSet.SubImage(work, mean, out diff, 1.0, 128);
			double low = 128 + options.ThresholdOffset;
			double high = 255;
			return HardThreshold(diff, domain, options.CompareType, low, high);
		}
		finally
		{
			diff?.Dispose();
			mean.Dispose();
		}
	}

	/// <summary>高斯二值化：先高斯平滑，再按硬阈值取区间。</summary>
	private static HObject GaussianThreshold(HObject work, HObject domain, BinaryOptions options, double low, double high)
	{
		HOperatorSet.GaussFilter(work, out HObject smoothed, options.GaussKernelSize);
		try
		{
			return HardThreshold(smoothed, domain, options.CompareType, low, high);
		}
		finally
		{
			smoothed.Dispose();
		}
	}

	private static HObject FullImageRegion(int width, int height)
	{
		HOperatorSet.GenRectangle1(out HObject region, 0, 0, height - 1, width - 1);
		return region;
	}

	private static HObject RectangleRegion(RoiSelection roi)
	{
		double phi = roi.AngleDeg * Math.PI / 180.0;
		HOperatorSet.GenRectangle2(out HObject region, roi.CenterY, roi.CenterX, phi, roi.Height / 2.0, roi.Width / 2.0);
		return region;
	}

	/// <summary>
	/// 扇环 ROI 区域。口径来自原厂 IMVSBinaryModu.dll <c>FUN_18001bed0 @0x18001bed0</c>：
	/// 圆心与内外半径、起始角、张角均为像素/度；起始角归一到 (-180,180]；张角缺省 360，
	/// 超出 [-360,360] 时按边界截断；内半径缺省 0。HALCON 无 gen_annulus 包装，环 = 外圆 − 内圆。
	/// </summary>
	private static HObject AnnulusRegion(RoiSelection roi)
	{
		if (!(roi.OuterRadius > 0) || roi.InnerRadius < 0 || roi.OuterRadius <= roi.InnerRadius)
		{
			throw new InvalidOperationException(
				$"扇环检测区域无效：内半径 {roi.InnerRadius}、外半径 {roi.OuterRadius}。");
		}
		HOperatorSet.GenCircle(out HObject outer, roi.CenterY, roi.CenterX, roi.OuterRadius);
		bool fullRing = roi.AngleExtentDeg >= 360.0 || roi.AngleExtentDeg <= 0.0;
		if (fullRing)
		{
			if (roi.InnerRadius <= 0)
			{
				return outer;
			}
			HOperatorSet.GenCircle(out HObject inner, roi.CenterY, roi.CenterX, roi.InnerRadius);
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

		HOperatorSet.GenCircleSector(out HObject sector, roi.CenterY, roi.CenterX, roi.OuterRadius,
			roi.StartAngleDeg * Math.PI / 180.0, roi.AngleExtentDeg * Math.PI / 180.0);
		try
		{
			if (roi.InnerRadius <= 0)
			{
				HOperatorSet.Intersection(outer, sector, out HObject result);
				return result;
			}
			HOperatorSet.GenCircle(out HObject inner, roi.CenterY, roi.CenterX, roi.InnerRadius);
			try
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
			finally
			{
				inner.Dispose();
			}
		}
		finally
		{
			sector.Dispose();
			outer.Dispose();
		}
	}

	private static ImageData ToImageData(HObject image)
	{
		HOperatorSet.GetImagePointer1(image, out HTuple pointer, out HTuple _, out HTuple width, out HTuple height);
		int w = width.I;
		int h = height.I;
		byte[] buffer = new byte[w * h];
		Marshal.Copy(new IntPtr(pointer.L), buffer, 0, buffer.Length);
		return new ImageData
		{
			Width = w,
			Height = h,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}
}
