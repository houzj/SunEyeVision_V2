using System;
using System.Runtime.InteropServices;
using System.Windows.Media;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageResize;

/// <summary>图像缩放参数快照（一次执行内不变）。</summary>
internal sealed class ResizeOptions
{
	public int Width;
	public int Height;
	public int InterType;      // 1 最邻近 2 双线性 4 双三次（IMVSImageResizeModuAlgorithm.xml InterType）
	public bool AntiAliasing;
}

/// <summary>
/// 图像缩放算法（HALCON zoom_image_size）。
///
/// 原厂由原生 IMVSImageResizeModu.dll 完成：ProcessAlg 建 ImageResizeToolInstance，
/// 把输入图与 4 个参数交给实例，取回输出图（原厂参数键 WidthValue / HeightValue / InterType / AntiAliasing，
/// 见该 dll 字符串与 IMVSImageResizeModuAlgorithm.xml 默认值）。
/// 目标尺寸到输入尺寸的映射按原厂帮助公式：DstW = scale1*srcW，DstH = scale2*srcH，
/// 目标像素取输入坐标 (x/scale1, y/scale2) 处插值（Applications/Help/CH/GUID-B1F70312-...html 图 2）。
/// </summary>
internal static class ImageResizeAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static ImageData Run(ImageData source, ResizeOptions options)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"图像缩放当前只迁移了 Mono8 输入（输入像素格式 {source.DetailedPixelFormat}）");
		}
		string interpolation = options.InterType switch
		{
			1 => "nearest_neighbor",
			2 => "bilinear",
			4 => "bicubic",
			_ => throw new NotSupportedException($"图像缩放插值类型 {options.InterType} 不受支持（原厂取值 1/2/4）")
		};

		HObject input = ToHImage(source);
		HObject scaled = null;
		try
		{
			HOperatorSet.ZoomImageSize(input, out scaled, options.Width, options.Height, interpolation);
			return ToImageData(scaled);
		}
		finally
		{
			scaled?.Dispose();
			input.Dispose();
		}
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
