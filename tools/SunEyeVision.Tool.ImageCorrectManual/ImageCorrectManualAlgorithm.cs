using System;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;
using MediaPixelFormats = System.Windows.Media.PixelFormats;

namespace SunEyeVision.Tool.ImageCorrectManual;

/// <summary>一次矫正的映射表：Row/Col 分别为输出像素要采样的输入行、列坐标（像素中心口径）。</summary>
internal sealed class WarpMap
{
	public int Width;

	public int Height;

	public float[] Row;

	public float[] Col;
}

/// <summary>
/// 图像矫正算法（HALCON 链路）。
///
/// 原厂语义（可追溯）：
///   - 曲张量 WarpPara：大于 0 矫正桶形畸变，小于 0 矫正枕形畸变；缩放量 ZoomPara：大于 0 放大，小于 0 缩小
///     （原厂帮助页 Applications/Help/CH/GUID-C98C44BE-2DB4-498B-8568-5FAC094D0DAB.html:106-125）。
///   - 两参数范围 -25600..25500、默认 0（同页 AlgorithmTab.xml:15-36、Algorithm.xml:7-14）。
///   - 算法本体在 MVDImageCorrectManualCpp.dll（导出 CreateImageCorrectManualToolInstance，
///     MVDAlgorithmSDK/Includes/Algorithms/ImageCorrectManualCpp.h:44-136），运行参数键为 WarpPara/ZoomPara
///     （原厂模块 dll 字符串表；参数页 AlgorithmIndex 0x0B02/0x0B01）。
///
/// 实现口径（本仓 HALCON 链路）：
///   径向映射 r_src = r_dst × (1 + k·(r/rmax)²) / s，
///   其中 k = WarpPara/25600、s = 1 + ZoomPara/25600、r 以图心为原点、rmax 为图心到最远角点距离。
///   k>0 时边缘采样半径变大，等价于把桶形外扩的直线拉回，符号与原厂帮助页一致。
///   原厂 MVD 引擎内部系数曲线/定点单位未取得可验证证据（本机无 MVD license，算子 Run 返回 Algorithm error；
///   MVD_Algorithm.dll 为 52 MB 单体库），因此 25600 归一为「本仓映射口径」，不作为与原厂逐像素等价的证据。
/// </summary>
internal static class ImageCorrectManualAlgorithm
{
	/// <summary>参数范围（IMVSImageCorrectManualModuAlgorithmTab.xml:22-23/33-34）。</summary>
	public const int ParamLimit = 25600;

	/// <summary>
	/// 生成径向映射。中心点保持不动；k>0（曲张量>0）增大边缘采样半径；s>1（缩放量>0）放大图像。
	/// </summary>
	public static WarpMap BuildMap(int width, int height, int warpPara, int zoomPara)
	{
		if (width <= 0 || height <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(width), "图像宽高必须为正");
		}
		if (warpPara < -ParamLimit || warpPara > 25500)
		{
			throw new ArgumentOutOfRangeException(nameof(warpPara),
				$"曲张量 {warpPara} 超出原厂范围 [-25600,25500]（IMVSImageCorrectManualModuAlgorithmTab.xml:22-23）");
		}
		if (zoomPara < -ParamLimit || zoomPara > 25500)
		{
			throw new ArgumentOutOfRangeException(nameof(zoomPara),
				$"缩放量 {zoomPara} 超出原厂范围 [-25600,25500]（IMVSImageCorrectManualModuAlgorithmTab.xml:33-34）");
		}

		double scale = 1.0 + zoomPara / (double)ParamLimit;
		if (scale <= 0.01)
		{
			// 缩放量 -25600 会把缩放系数压到 0：原厂行为未取证，拒绝而不是返回一张全黑图冒充成功。
			throw new ArgumentOutOfRangeException(nameof(zoomPara),
				$"缩放量 {zoomPara} 使缩放系数 {scale:0.####} 不可用；原厂该边界行为未取证");
		}

		double k = warpPara / (double)ParamLimit;
		double cx = (width - 1) / 2.0;
		double cy = (height - 1) / 2.0;
		double maxDx = Math.Max(cx, width - 1 - cx);
		double maxDy = Math.Max(cy, height - 1 - cy);
		double rMax = Math.Sqrt(maxDx * maxDx + maxDy * maxDy);
		double rMax2 = rMax * rMax;

		WarpMap map = new WarpMap
		{
			Width = width,
			Height = height,
			Row = new float[width * height],
			Col = new float[width * height]
		};
		for (int y = 0; y < height; y++)
		{
			double dy = y - cy;
			for (int x = 0; x < width; x++)
			{
				double dx = x - cx;
				double factor = (1.0 + k * (dx * dx + dy * dy) / rMax2) / scale;
				double srcX = cx + dx * factor;
				double srcY = cy + dy * factor;
				int index = y * width + x;
				map.Col[index] = (float)Clamp(srcX, 0, width - 1);
				map.Row[index] = (float)Clamp(srcY, 0, height - 1);
			}
		}
		return map;
	}

	/// <summary>执行矫正；调用方负责释放返回的图像。</summary>
	public static HObject Run(ImageData source, int warpPara, int zoomPara)
	{
		WarpMap map = BuildMap((int)source.Width, (int)source.Height, warpPara, zoomPara);
		byte[] gray = ToGrayBytes(source);
		using (HObject image = GenByteImage(gray, (int)source.Width, (int)source.Height))
		using (HObject mapImage = GenMapImage(map))
		{
			HOperatorSet.MapImage(image, mapImage, out HObject warped);
			return warped;
		}
	}

	/// <summary>把输入图像统一转成 MONO8；不支持的像素格式显式拒绝。</summary>
	internal static byte[] ToGrayBytes(ImageData image)
	{
		// framework 的 GetPixelFormatByProtocol 把未知码折叠成 Gray8，16bit（2 字节/像素）会落入下面的 Gray8 分支被截断；
		// RGB24_P3 是 3 平面，却与交织 RGB24 共用 PixelFormat=Rgb24。两者都必须按 DetailedPixelFormat 显式拒绝。
		if (image.DetailedPixelFormat != 0
			&& image.DetailedPixelFormat != Mono8PixelFormat
			&& image.DetailedPixelFormat != Rgb24PixelFormat)
		{
			throw new NotSupportedException(
				$"图像矫正不支持像素格式 {image.DetailedPixelFormat}（仅 Mono8 / 交织 RGB24 等 8 位格式）；16bit 或 RGB24_P3 请先转换。");
		}
		int width = (int)image.Width;
		int height = (int)image.Height;
		int pixels = width * height;
		byte[] source = image.ImageBuffer ?? throw new InvalidOperationException("图像矫正输入图像缓冲为空");
		if (image.PixelFormat == MediaPixelFormats.Gray8)
		{
			if (source.Length < pixels)
			{
				throw new InvalidOperationException($"图像矫正输入缓冲 {source.Length} 字节，不足 MONO8 {width}x{height}");
			}
			byte[] gray = new byte[pixels];
			Array.Copy(source, gray, pixels);
			return gray;
		}

		byte[] result = new byte[pixels];
		if (image.PixelFormat == MediaPixelFormats.Bgr24)
		{
			for (int i = 0; i < pixels; i++)
			{
				int o = i * 3;
				result[i] = (byte)((source[o] * 29 + source[o + 1] * 150 + source[o + 2] * 77) >> 8);
			}
			return result;
		}
		if (image.PixelFormat == MediaPixelFormats.Rgb24)
		{
			for (int i = 0; i < pixels; i++)
			{
				int o = i * 3;
				result[i] = (byte)((source[o] * 77 + source[o + 1] * 150 + source[o + 2] * 29) >> 8);
			}
			return result;
		}
		if (image.PixelFormat == MediaPixelFormats.Bgra32 || image.PixelFormat == MediaPixelFormats.Pbgra32)
		{
			for (int i = 0; i < pixels; i++)
			{
				int o = i * 4;
				result[i] = (byte)((source[o] * 29 + source[o + 1] * 150 + source[o + 2] * 77) >> 8);
			}
			return result;
		}
		throw new NotSupportedException(
			$"图像矫正不支持像素格式 {image.PixelFormat}（已支持 Gray8/Bgr24/Rgb24/Bgra32）");
	}

	/// <summary>MONO8 输出像素格式号（与原厂协议口径一致，ColorSegmentAlgorithm:143 同值）。</summary>
	internal const uint Mono8PixelFormat = 17301505u;

	/// <summary>交织 RGB24 协议码。</summary>
	internal const uint Rgb24PixelFormat = 35127316u;

	private static HObject GenByteImage(byte[] buffer, int width, int height)
	{
		GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject image, "byte", width, height, handle.AddrOfPinnedObject());
			return image;
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>
	/// 生成 map_image 要求的 5 通道双线性映射（HALCON map_image 参考：通道 1 为 int4 线性化坐标，
	/// 通道 2..5 为 uint2 权重，顺序 左上/右上/左下/右下，四者和为 65535，参考点=左上邻像素）。
	/// 旧实现用 Compose2 的 2 通道 real 图不被 map_image 接受（HALCON error #9007 Wrong pixel type）。
	/// </summary>
	private static HObject GenMapImage(WarpMap map)
	{
		int width = map.Width;
		int height = map.Height;
		int count = width * height;
		int[] linear = new int[count];
		ushort[] topLeft = new ushort[count];
		ushort[] topRight = new ushort[count];
		ushort[] bottomLeft = new ushort[count];
		ushort[] bottomRight = new ushort[count];
		for (int i = 0; i < count; i++)
		{
			int row0 = (int)Math.Floor(map.Row[i]);
			int col0 = (int)Math.Floor(map.Col[i]);
			row0 = Math.Clamp(row0, 0, height - 1);
			col0 = Math.Clamp(col0, 0, width - 1);
			double fractionY = Math.Clamp(map.Row[i] - row0, 0d, 1d);
			double fractionX = Math.Clamp(map.Col[i] - col0, 0d, 1d);
			linear[i] = row0 * width + col0;
			int tl = (int)Math.Round((1d - fractionY) * (1d - fractionX) * 65535d);
			int tr = (int)Math.Round((1d - fractionY) * fractionX * 65535d);
			int bl = (int)Math.Round(fractionY * (1d - fractionX) * 65535d);
			// 右下权重取差值，保证四通道和恰为 65535（参考要求 0..1 权重缩放到 uint2 且和尽量为 1）。
			int br = 65535 - tl - tr - bl;
			topLeft[i] = (ushort)tl;
			topRight[i] = (ushort)tr;
			bottomLeft[i] = (ushort)bl;
			bottomRight[i] = (ushort)Math.Clamp(br, 0, 65535);
		}

		HObject linearImage = GenIntImage(linear, width, height);
		HObject topLeftImage = GenUShortImage(topLeft, width, height);
		HObject topRightImage = GenUShortImage(topRight, width, height);
		HObject bottomLeftImage = GenUShortImage(bottomLeft, width, height);
		HObject bottomRightImage = GenUShortImage(bottomRight, width, height);
		try
		{
			HOperatorSet.Compose5(linearImage, topLeftImage, topRightImage, bottomLeftImage, bottomRightImage,
				out HObject mapImage);
			return mapImage;
		}
		finally
		{
			linearImage.Dispose();
			topLeftImage.Dispose();
			topRightImage.Dispose();
			bottomLeftImage.Dispose();
			bottomRightImage.Dispose();
		}
	}

	private static HObject GenIntImage(int[] buffer, int width, int height)
	{
		GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject image, "int4", width, height, handle.AddrOfPinnedObject());
			return image;
		}
		finally
		{
			handle.Free();
		}
	}

	private static HObject GenUShortImage(ushort[] buffer, int width, int height)
	{
		GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject image, "uint2", width, height, handle.AddrOfPinnedObject());
			return image;
		}
		finally
		{
			handle.Free();
		}
	}

	private static double Clamp(double value, double min, double max)
	{
		if (value < min)
		{
			return min;
		}
		if (value > max)
		{
			return max;
		}
		return value;
	}
}
