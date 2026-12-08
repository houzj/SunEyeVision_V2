using System;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageFilter;

/// <summary>输入 ROI（像素中心 / 像素宽高 / 角度，角度按原厂口径顺时针为正）。</summary>
internal readonly struct RoiRect
{
	public RoiRect(double centerX, double centerY, double width, double height, double angleDeg)
		: this(centerX, centerY, width, height, angleDeg, false, 0, 0, 0, 0)
	{
	}

	private RoiRect(double centerX, double centerY, double width, double height, double angleDeg,
		bool isAnnulus, double innerRadius, double outerRadius, double startAngleDeg, double angleExtentDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDeg = angleDeg;
		IsAnnulus = isAnnulus;
		InnerRadius = innerRadius;
		OuterRadius = outerRadius;
		StartAngleDeg = startAngleDeg;
		AngleExtentDeg = angleExtentDeg;
	}

	/// <summary>
	/// 扇环 ROI（圆心/内外半径像素、角度为度）。口径同原厂 IMVSBinaryModu.dll
	/// FUN_18001bed0 @0x18001bed0：圆心与外半径必填，内半径缺省 0、起始角缺省 0（归一到 ±180）、张角缺省 360。
	/// </summary>
	public static RoiRect CreateAnnulus(double centerX, double centerY, double innerRadius, double outerRadius,
		double startAngleDeg, double angleExtentDeg)
	{
		return new RoiRect(centerX, centerY, 0, 0, 0, true, innerRadius, outerRadius, startAngleDeg, angleExtentDeg);
	}

	public double CenterX { get; }
	public double CenterY { get; }
	public double Width { get; }
	public double Height { get; }
	public double AngleDeg { get; }
	public bool IsAnnulus { get; }
	public double InnerRadius { get; }
	public double OuterRadius { get; }
	public double StartAngleDeg { get; }
	public double AngleExtentDeg { get; }
	public bool IsFullImage => !IsAnnulus && (Width <= 0 || Height <= 0);
}

/// <summary>图像滤波参数快照（一次执行内不变）。</summary>
internal sealed class FilterOptions
{
	public int FilterType;       // 1 高斯 2 中值 3 均值 4 取反 5 边缘提取
	public int KernelWidth;      // 中值/均值滤波核宽
	public int KernelHeight;     // 中值/均值滤波核高
	public int GaussKernelSize;  // 高斯滤波核
	public int EdgeLow;          // 边缘提取低阈值
	public int EdgeHigh;         // 边缘提取高阈值
}

/// <summary>
/// 图像滤波（原厂 ImageProcessing/IMVSImageFilterModu）。
///
/// 原厂行为见帮助 Applications/Help/CH/GUID-D7D5B570-FC6A-4694-B39B-46C5EA4531C9.html：
/// 高斯＝滤波核加权均值（核尺寸可调）、中值＝窗口灰度中值、均值＝窗口灰度均值、
/// 取反＝255-灰度、边缘提取＝X/Y 梯度合成后非极大值抑制 + 双阈值（高阈值为强边缘，
/// 弱边缘与强边缘 8 邻域相连才保留），边缘点输出 255、其余 0。
/// 参数键与原生 dll 字符串一致：FilterType / KernelWidth / KernelHeight / GaussKernelSize /
/// EdegLowThreshold / EdegHighThreshold。
/// </summary>
internal static class ImageFilterAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static ImageData Run(ImageData source, FilterOptions options)
	{
		if (source?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"图像滤波当前只迁移了 Mono8 输入（输入像素格式 {source.DetailedPixelFormat}）");
		}
		HObject input = ToHImage(source);
		HObject result = null;
		try
		{
			switch (options.FilterType)
			{
				case 1:
					HOperatorSet.GaussFilter(input, out result, OddKernel(options.GaussKernelSize));
					break;
				case 2:
					HOperatorSet.MedianRect(input, out result, OddKernel(options.KernelWidth), OddKernel(options.KernelHeight));
					break;
				case 3:
					HOperatorSet.MeanImage(input, out result, OddKernel(options.KernelWidth), OddKernel(options.KernelHeight));
					break;
				case 4:
					HOperatorSet.InvertImage(input, out result);
					break;
				case 5:
					result = ExtractEdges(input, options.EdgeLow, options.EdgeHigh);
					break;
				default:
					throw new NotSupportedException($"图像滤波类型 {options.FilterType} 不受支持（原厂取值 1..5）");
			}
			return ToImageData(result);
		}
		finally
		{
			result?.Dispose();
			input.Dispose();
		}
	}

	/// <summary>Canny 边缘：EdgesImage 自带非极大值抑制与双阈值，幅值 &gt; 0 的像素输出 255。</summary>
	private static HObject ExtractEdges(HObject input, int low, int high)
	{
		int lowThreshold = Math.Clamp(low, 0, 255);
		int highThreshold = Math.Clamp(high, 0, 255);
		if (lowThreshold > highThreshold)
		{
			throw new InvalidOperationException($"图像滤波边缘阈值非法：低阈值 {lowThreshold} 大于高阈值 {highThreshold}");
		}
		HOperatorSet.EdgesImage(input, out HObject amplitude, out HObject _, "canny", 1.0, "nms", lowThreshold, highThreshold);
		try
		{
			HOperatorSet.GetImageSize(amplitude, out HTuple width, out HTuple height);
			HOperatorSet.Threshold(amplitude, out HObject edges, 1, 255);
			HOperatorSet.RegionToBin(edges, out HObject binary, 255, 0, width, height);
			edges.Dispose();
			return binary;
		}
		finally
		{
			amplitude.Dispose();
		}
	}

	/// <summary>HALCON 滤波核要求奇数；原厂参数允许偶数，这里按向上取奇数处理。</summary>
	private static int OddKernel(int value)
	{
		int size = Math.Max(1, value);
		return (size % 2 == 0) ? size + 1 : size;
	}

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
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}
}
