using System;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;
using MediaPixelFormats = System.Windows.Media.PixelFormats;

namespace SunEyeVision.Tool.ImageCorrectCalib;

/// <summary>
/// 畸变校正算法（HALCON 直用链路）。
///
/// 原厂证据（可追溯）：
///   - 校正由 19 元 warp 矩阵驱动：ImageCorrectCalibCpp.h:31 <c>GetWarpMatrix(float[19])</c> / :39 <c>SetWarpMatrix</c>；
///     矩阵由 <c>ImportCalibFile(path)</c>（同头 :151）从 <c>.iccal</c> 导入；执行 <c>Run()</c>（:142）后
///     <c>GetOutputImage()</c>（:59）取校正图。
///   - 三种模式：IVmImageCorrectCalib.h:20-31 CorrectModelEnum Linear=1（透视）/ Radial=2 / PersRadial=3。
///   - MVS 采图层只负责喂图：MvCameraControl.h:649 MV_CC_GetImageBuffer + :2307 MV_CC_ConvertPixelTypeEx，
///     Halcon/C#/Raw2Himage_CSharp/Form1.cs:416 GenImageInterleaved → HImage；本仓经 ImageData 端口承接，不自研采集。
///
/// 待补证（规则：不自研糊过去，真机行为留用户验证）：
///   - <c>.iccal</c> 二进制字节布局未取证（CURRENT_TASK.md:249）；本层只把标定文件字节/19 元矩阵作为不透明数据承载
///     （<see cref="ImageCorrectWarpMatrix"/>），不解析原厂私有系数。
///   - 19 元矩阵各元素到像素映射的精确公式在原厂闭源 MVD_Algorithm.dll 内，头文件未声明。
///     本仓以「前 9 元行主序 3×3 单应 + 其余元备用」作为<b>本仓映射口径</b>生成 HALCON map_image 采样表，
///     <b>不声明与原厂逐像素等价</b>；线性/径向模式的系数解释须真机拍标定板验证。
/// </summary>
internal static class ImageCorrectCalibAlgorithm
{
	/// <summary>MONO8 输出像素格式号（与同族 ImageCorrectManualAlgorithm 一致）。</summary>
	internal const uint Mono8PixelFormat = 17301505u;

	/// <summary>交织 RGB24 协议码。</summary>
	internal const uint Rgb24PixelFormat = 35127316u;

	/// <summary>
	/// 执行校正：输入图像 + 19 元 warp 矩阵 + 校正模式 → 同尺寸校正图。
	/// 矩阵为空时拒绝执行（等价于原厂未导入标定文件即 Run 会抛异常）。
	/// </summary>
	public static ImageCorrectCalibResult Run(ImageData source, ImageCorrectWarpMatrix warp, CorrectModelEnum model)
	{
		if (warp == null || warp.IsEmpty)
		{
			throw new InvalidOperationException(
				"畸变校正未取得 warp 矩阵：请先导入 .iccal 标定文件（ImportCalibFile）或写入 19 元矩阵（SetWarpMatrix）；" +
				"原厂 ImageCorrectCalibCpp.h:31/151");
		}
		if (model != CorrectModelEnum.CorrectModelLinear
			&& model != CorrectModelEnum.CorrectModelRadial
			&& model != CorrectModelEnum.CorrectModelPersRadial)
		{
			throw new ArgumentOutOfRangeException(nameof(model), $"未知校正模式 {(int)model}（原厂 IVmImageCorrectCalib.h:20-31 仅 1/2/3）");
		}

		int width = (int)source.Width;
		int height = (int)source.Height;
		byte[] gray = ToGrayBytes(source);
		float[] m = warp.Values;

		// 本仓口径：行主序 3×3 单应 H=[m0 m1 m2; m3 m4 m5; m6 m7 m8]（不足/退化为单位阵）。
		// 目标像素 (x,y) → 源像素：src = H · dst 的齐次归一化。原厂三种模式的精确系数拆分待补证。
		double h00 = m.Length > 0 && m[0] != 0f ? m[0] : 1d;
		double h01 = m.Length > 1 ? m[1] : 0d;
		double h02 = m.Length > 2 ? m[2] : 0d;
		double h10 = m.Length > 3 ? m[3] : 0d;
		double h11 = m.Length > 4 && m[4] != 0f ? m[4] : 1d;
		double h12 = m.Length > 5 ? m[5] : 0d;
		double h20 = m.Length > 6 ? m[6] : 0d;
		double h21 = m.Length > 7 ? m[7] : 0d;
		double h22 = m.Length > 8 && m[8] != 0f ? m[8] : 1d;

		WarpMap map = BuildProjectiveMap(width, height, h00, h01, h02, h10, h11, h12, h20, h21, h22);

		using (HObject image = GenByteImage(gray, width, height))
		using (HObject mapImage = GenMapImage(map))
		{
			HOperatorSet.MapImage(image, mapImage, out HObject corrected);
			using (corrected)
			{
				byte[] output = ReadBackGray(corrected, width, height);
				return new ImageCorrectCalibResult
				{
					ModuStatus = 1,
					OutputImage = output,
					OutputWidth = width,
					OutputHeight = height,
					OutputPixelFormat = Mono8PixelFormat
				};
			}
		}
	}

	private sealed class WarpMap
	{
		public int Width;
		public int Height;
		public float[] Row;
		public float[] Col;
	}

	private static WarpMap BuildProjectiveMap(int width, int height,
		double h00, double h01, double h02,
		double h10, double h11, double h12,
		double h20, double h21, double h22)
	{
		WarpMap map = new WarpMap
		{
			Width = width,
			Height = height,
			Row = new float[width * height],
			Col = new float[width * height]
		};
		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				double w = h20 * x + h21 * y + h22;
				if (Math.Abs(w) < 1e-9)
				{
					w = 1d;
				}
				double srcX = (h00 * x + h01 * y + h02) / w;
				double srcY = (h10 * x + h11 * y + h12) / w;
				int i = y * width + x;
				map.Col[i] = (float)Clamp(srcX, 0, width - 1);
				map.Row[i] = (float)Clamp(srcY, 0, height - 1);
			}
		}
		return map;
	}

	/// <summary>把输入图像统一转成 MONO8；不支持的格式显式拒绝（同族 ImageCorrectManual 口径）。</summary>
	internal static byte[] ToGrayBytes(ImageData image)
	{
		if (image.DetailedPixelFormat != 0
			&& image.DetailedPixelFormat != Mono8PixelFormat
			&& image.DetailedPixelFormat != Rgb24PixelFormat)
		{
			throw new NotSupportedException(
				$"畸变校正不支持像素格式 {image.DetailedPixelFormat}（仅 Mono8 / 交织 RGB24 等 8 位格式）；16bit 或 RGB24_P3 请先转换。");
		}
		int width = (int)image.Width;
		int height = (int)image.Height;
		int pixels = width * height;
		byte[] source = image.ImageBuffer ?? throw new InvalidOperationException("畸变校正输入图像缓冲为空");
		if (image.PixelFormat == MediaPixelFormats.Gray8)
		{
			if (source.Length < pixels)
			{
				throw new InvalidOperationException($"畸变校正输入缓冲 {source.Length} 字节，不足 MONO8 {width}x{height}");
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
		throw new NotSupportedException($"畸变校正不支持像素格式 {image.PixelFormat}");
	}

	private static byte[] ReadBackGray(HObject image, int width, int height)
	{
		HOperatorSet.GetImagePointer1(image, out HTuple pointer, out HTuple type, out HTuple w, out HTuple h);
		int pixels = width * height;
		byte[] buffer = new byte[pixels];
		Marshal.Copy(new IntPtr(pointer.L), buffer, 0, pixels);
		return buffer;
	}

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

	/// <summary>map_image 5 通道双线性映射（与同族 ImageCorrectManualAlgorithm.GenMapImage 逐字同口径）。</summary>
	private static HObject GenMapImage(WarpMap map)
	{
		int width = map.Width;
		int height = map.Height;
		int count = width * height;
		int[] linear = new int[count];
		ushort[] tl = new ushort[count];
		ushort[] tr = new ushort[count];
		ushort[] bl = new ushort[count];
		ushort[] br = new ushort[count];
		for (int i = 0; i < count; i++)
		{
			int row0 = Math.Clamp((int)Math.Floor(map.Row[i]), 0, height - 1);
			int col0 = Math.Clamp((int)Math.Floor(map.Col[i]), 0, width - 1);
			double fy = Math.Clamp(map.Row[i] - row0, 0d, 1d);
			double fx = Math.Clamp(map.Col[i] - col0, 0d, 1d);
			linear[i] = row0 * width + col0;
			int a = (int)Math.Round((1d - fy) * (1d - fx) * 65535d);
			int b = (int)Math.Round((1d - fy) * fx * 65535d);
			int c = (int)Math.Round(fy * (1d - fx) * 65535d);
			tl[i] = (ushort)a;
			tr[i] = (ushort)b;
			bl[i] = (ushort)c;
			br[i] = (ushort)Math.Clamp(65535 - a - b - c, 0, 65535);
		}
		HObject i0 = GenIntImage(linear, width, height);
		HObject i1 = GenUShortImage(tl, width, height);
		HObject i2 = GenUShortImage(tr, width, height);
		HObject i3 = GenUShortImage(bl, width, height);
		HObject i4 = GenUShortImage(br, width, height);
		try
		{
			HOperatorSet.Compose5(i0, i1, i2, i3, i4, out HObject mapImage);
			return mapImage;
		}
		finally
		{
			i0.Dispose();
			i1.Dispose();
			i2.Dispose();
			i3.Dispose();
			i4.Dispose();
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
		if (value < min) return min;
		if (value > max) return max;
		return value;
	}
}
