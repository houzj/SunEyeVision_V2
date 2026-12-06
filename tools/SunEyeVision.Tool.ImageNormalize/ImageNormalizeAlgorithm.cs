using System;
using System.Runtime.InteropServices;
using System.Windows.Media;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageNormalize;

/// <summary>图像归一化参数快照（一次执行内不变）。</summary>
internal sealed class NormalizeOptions
{
	/// <summary>1 直方图均衡化 / 2 直方图归一化 / 3 均值标准差归一化（IMVSImageNormlizeModuAlgorithm.xml NormlizeType）。</summary>
	public int NormlizeType;

	/// <summary>均值标准差归一化的目标均值（算法 XML MeanVal，默认 128）。</summary>
	public double MeanVal;

	/// <summary>均值标准差归一化的目标标准差（算法 XML StdVal，默认 20）。</summary>
	public double StdVal;

	/// <summary>直方图归一化的左端灰阶像素占比（left_scale）。</summary>
	public double LeftClipPercent;

	/// <summary>直方图归一化的右端灰阶像素占比（right_scale）。</summary>
	public double RightClipPercent;

	/// <summary>直方图归一化的目标灰度下限（MinPos）。</summary>
	public double DstLeftPos;

	/// <summary>直方图归一化的目标灰度上限（MaxPos）。</summary>
	public double DstRightPos;
}

/// <summary>
/// 图像归一化算法。
///
/// 原厂帮助（Applications/Help/CH/GUID-DD61A79B-AA36-4128-B32A-DF5FE614DC64.html「模块原理」）：
///   1. 直方图均衡化：按灰度级累计概率映射，k = 0..L-1。
///   2. 直方图归一化：按左/右端像素占比求 LeftPos / RightPos，
///      scale = (MinPos - MaxPos) / (LeftPos - RightPos)，offset = MaxPos - RightPos * scale，
///      DstGray = SrcGray * scale + offset。
///   3. 均值标准差归一化：scale = SetStd / SrcStd，offset = SetMean - scale * SrcMean，
///      DstGray = SrcGray * scale + offset。
/// 直方图均衡化与均值标准差归一化走 HALCON（equ_histo_image / intensity + scale_image）；
/// 直方图归一化的 percentile 与 LUT 按其公式直接计算，HALCON 无等价单算子。
/// </summary>
internal static class ImageNormalizeAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	private const int GrayLevels = 256;

	public static ImageData Run(ImageData source, NormalizeOptions options)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"图像归一化当前只迁移了 Mono8 输入（输入像素格式 {source.DetailedPixelFormat}）");
		}

		switch (options.NormlizeType)
		{
			case 1:
				return EqualizeHistogram(source);
			case 2:
				return NormalizeHistogram(source, options);
			case 3:
				return NormalizeMeanStd(source, options);
			default:
				throw new NotSupportedException($"图像归一化类型 {options.NormlizeType} 不受支持（原厂取值 1/2/3）");
		}
	}

	/// <summary>直方图均衡化：HALCON equ_histo_image（按累计分布重映射灰度级）。</summary>
	private static ImageData EqualizeHistogram(ImageData source)
	{
		HObject input = ToHImage(source);
		HObject equalized = null;
		try
		{
			HOperatorSet.EquHistoImage(input, out equalized);
			return ToImageData(equalized);
		}
		finally
		{
			equalized?.Dispose();
			input.Dispose();
		}
	}

	/// <summary>均值标准差归一化：HALCON intensity 取 SrcMean/SrcStd，scale_image 应用 scale/offset（饱和到 byte 域）。</summary>
	private static ImageData NormalizeMeanStd(ImageData source, NormalizeOptions options)
	{
		HObject input = ToHImage(source);
		HObject scaled = null;
		try
		{
			HOperatorSet.Intensity(input, input, out HTuple srcMean, out HTuple srcStd);
			double std = srcStd.D;
			if (std <= 0)
			{
				throw new InvalidOperationException("图像归一化：输入图像标准差为 0（纯色图），无法按均值标准差归一化");
			}
			double scale = options.StdVal / std;
			double offset = options.MeanVal - scale * srcMean.D;
			HOperatorSet.ScaleImage(input, out scaled, scale, offset);
			return ToImageData(scaled);
		}
		finally
		{
			scaled?.Dispose();
			input.Dispose();
		}
	}

	/// <summary>
	/// 直方图归一化：按左/右端像素占比求 LeftPos / RightPos（GUID-DD61A79B 图 3），
	/// 再按 scale/offset 建 LUT 并逐像素映射。
	/// </summary>
	private static ImageData NormalizeHistogram(ImageData source, NormalizeOptions options)
	{
		byte[] input = source.ImageBuffer;
		int pixelCount = source.Width * source.Height;
		long[] hist = new long[GrayLevels];
		for (int i = 0; i < pixelCount; i++)
		{
			hist[input[i]]++;
		}

		int leftPos = FindLeftPos(hist, pixelCount, options.LeftClipPercent);
		int rightPos = FindRightPos(hist, pixelCount, options.RightClipPercent);
		if (leftPos >= rightPos)
		{
			throw new InvalidOperationException(
				$"图像归一化：左端像素级 {leftPos} 不小于右端像素级 {rightPos}，" +
				"左/右端比例设置过大或图像灰阶过于集中");
		}

		double scale = (options.DstLeftPos - options.DstRightPos) / (leftPos - rightPos);
		double offset = options.DstRightPos - rightPos * scale;

		byte[] lut = new byte[GrayLevels];
		for (int g = 0; g < GrayLevels; g++)
		{
			double value = g * scale + offset;
			lut[g] = (byte)Math.Round(Clamp(value, 0, 255), MidpointRounding.AwayFromZero);
		}

		byte[] output = new byte[pixelCount];
		for (int i = 0; i < pixelCount; i++)
		{
			output[i] = lut[input[i]];
		}
		return new ImageData
		{
			Width = source.Width,
			Height = source.Height,
			ImageBuffer = output,
			Size = output.Length,
			PixelFormat = PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	/// <summary>左侧灰阶累计像素占比首次达到 leftScale 的灰度级。</summary>
	private static int FindLeftPos(long[] hist, int pixelCount, double leftScale)
	{
		long cumulative = 0;
		for (int g = 0; g < GrayLevels; g++)
		{
			cumulative += hist[g];
			if (cumulative >= leftScale * pixelCount)
			{
				return g;
			}
		}
		return GrayLevels - 1;
	}

	/// <summary>右侧灰阶累计像素占比首次达到 rightScale 的灰度级（从 255 往下累计）。</summary>
	private static int FindRightPos(long[] hist, int pixelCount, double rightScale)
	{
		long cumulative = 0;
		for (int g = GrayLevels - 1; g >= 0; g--)
		{
			cumulative += hist[g];
			if (cumulative >= rightScale * pixelCount)
			{
				return g;
			}
		}
		return 0;
	}

	private static double Clamp(double value, double min, double max)
	{
		return value < min ? min : (value > max ? max : value);
	}

	/// <summary>MONO8 图像数据转 HALCON 图像；调用方负责释放。</summary>
	private static HObject ToHImage(ImageData image)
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
