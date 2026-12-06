using System;
using System.Windows.Media;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.RegionCopy;

/// <summary>拷贝填充参数快照（一次执行内不变）。</summary>
internal sealed class RegionCopyOptions
{
	/// <summary>1 拷贝 / 2 填充（IMVSRegionCopyModuAlgorithm.xml RegionType）。</summary>
	public int RegionType;

	/// <summary>ROI 外、最小外接矩形内的填充灰度（ExtFillVal，默认 255）。</summary>
	public int ExtFillVal;

	/// <summary>ROI 内的填充灰度（FillVal，默认 255，仅填充模式使用）。</summary>
	public int FillVal;
}

/// <summary>
/// 拷贝填充算法。
///
/// 原厂帮助（Applications/Help/CH/GUID-5D5F78A0-A275-4C2C-AD6D-45E65AC8ECB2.html「模块原理」）：
///   拷贝：把 ROI 内图像原样复制，ROI 外、最小外接矩形内填“区域外填充值”；
///   填充：ROI 内填“区域内填充值”，ROI 外、最小外接矩形内填“区域外填充值”；
///   输出图像尺寸 = ROI 最小外接矩形。输出仅 Mono8（RGB24 输出本次未迁移，命中即报错）。
/// </summary>
internal static class RegionCopyAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static ImageData Run(ImageData source, RegionCopyOptions options, byte[] mask, int row1, int col1, int row2, int col2)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"拷贝填充当前只迁移了 Mono8 输入（输入像素格式 {source.DetailedPixelFormat}）");
		}

		int width = col2 - col1 + 1;
		int height = row2 - row1 + 1;
		byte[] output = new byte[width * height];
		byte fillInside = (byte)options.FillVal;
		byte fillOutside = (byte)options.ExtFillVal;
		bool copyMode = options.RegionType == 1;
		for (int y = 0; y < height; y++)
		{
			int srcRow = (row1 + y) * source.Width;
			int dstRow = y * width;
			for (int x = 0; x < width; x++)
			{
				bool inside = mask[srcRow + col1 + x] != 0;
				output[dstRow + x] = copyMode
					? (inside ? source.ImageBuffer[srcRow + col1 + x] : fillOutside)
					: (inside ? fillInside : fillOutside);
			}
		}
		return new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = output,
			Size = output.Length,
			PixelFormat = PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	/// <summary>求掩膜内像素的最小外接矩形（行/列闭区间）；掩膜全 0 时报错。</summary>
	public static void GetMaskBounds(byte[] mask, int width, int height, out int row1, out int col1, out int row2, out int col2)
	{
		row1 = int.MaxValue;
		col1 = int.MaxValue;
		row2 = -1;
		col2 = -1;
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				if (mask[row + x] == 0)
				{
					continue;
				}
				if (y < row1)
				{
					row1 = y;
				}
				if (y > row2)
				{
					row2 = y;
				}
				if (x < col1)
				{
					col1 = x;
				}
				if (x > col2)
				{
					col2 = x;
				}
			}
		}
		if (row2 < 0)
		{
			throw new InvalidOperationException("拷贝填充：ROI 掩膜为空（ROI 未落在图像内），无法输出");
		}
	}
}
