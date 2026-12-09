using System;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;
using SunEyeVision.Tool.ImageCorrectManual;
using Xunit;

namespace SunEyeVision.Tool.ImageCorrectManual.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 合成图：201×201 灰度（白底 255）中心画一个半径 35 的黑圆盘。
/// 用工具真实的 map_image 链（BuildMap → GenMapImage → MapImage）验证：
/// 1) 0/0 为恒等映射，黑盘像素数不变、输出尺寸不变；
/// 2) 缩放量&gt;0 放大（黑盘面积按比例变大），缩放量&lt;0 缩小；
/// 3) 曲张量&gt;0 边缘采样半径变大（黑盘收缩=桶形矫正方向），曲张量&lt;0 反之（枕形方向）。
/// </summary>
public class ImageCorrectManualHalconRuntimeTests
{
	private const int Size = 201;
	private const int Center = 100;
	private const int Radius = 35;

	[Fact]
	public void Run_Identity_ProducesSameSizeAndSamePixelCount()
	{
		ImageData image = BuildDiscImage();
		int inputBlack = CountBlack(image.ImageBuffer);

		int outputBlack = RunAndCountBlack(image, 0, 0, out int width, out int height);

		Assert.Equal(Size, width);
		Assert.Equal(Size, height);
		Assert.InRange(Math.Abs(outputBlack - inputBlack), 0, 2);
	}

	[Fact]
	public void Run_PositiveZoom_EnlargesContentAndNegativeZoom_ShrinksIt()
	{
		ImageData image = BuildDiscImage();
		int identity = RunAndCountBlack(image, 0, 0, out _, out _);

		// 缩放量 +6400 → 缩放系数 1.25，黑盘面积比约 1.5625。
		int enlarged = RunAndCountBlack(image, 0, 6400, out _, out _);
		double enlargeRatio = enlarged / (double)identity;
		Assert.InRange(enlargeRatio, 1.40, 1.70);

		// 缩放量 -6400 → 缩放系数 0.75，黑盘面积比约 0.5625。
		int shrunk = RunAndCountBlack(image, 0, -6400, out _, out _);
		double shrinkRatio = shrunk / (double)identity;
		Assert.InRange(shrinkRatio, 0.45, 0.65);
	}

	[Fact]
	public void Run_PositiveWarp_ShrinksDisc_AndNegativeWarp_GrowsDisc()
	{
		ImageData image = BuildDiscImage();
		int identity = RunAndCountBlack(image, 0, 0, out _, out _);

		// 曲张量>0：边缘采样半径变大 → 中心黑盘在输出里收缩（桶形矫正方向）。
		int barrel = RunAndCountBlack(image, 12800, 0, out _, out _);
		// 曲张量<0：边缘采样半径变小 → 中心黑盘在输出里扩张（枕形矫正方向）。
		int pincushion = RunAndCountBlack(image, -12800, 0, out _, out _);

		Assert.True(barrel < identity * 0.97,
			$"曲张量>0 应使黑盘收缩：identity={identity}, barrel={barrel}");
		Assert.True(pincushion > identity * 1.02,
			$"曲张量<0 应使黑盘扩张：identity={identity}, pincushion={pincushion}");
	}

	private static int RunAndCountBlack(ImageData image, int warp, int zoom, out int width, out int height)
	{
		using HObject warped = ImageCorrectManualAlgorithm.Run(image, warp, zoom);
		HOperatorSet.GetImageSize(warped, out HTuple widthTuple, out HTuple heightTuple);
		try
		{
			width = widthTuple.I;
			height = heightTuple.I;
		}
		finally
		{
			widthTuple.Dispose();
			heightTuple.Dispose();
		}

		HOperatorSet.GetImagePointer1(warped, out HTuple pointer, out HTuple type, out HTuple pixelWidth,
			out HTuple pixelHeight);
		try
		{
			int count = pixelWidth.I * pixelHeight.I;
			byte[] buffer = new byte[count];
			Marshal.Copy(new IntPtr(pointer.L), buffer, 0, count);
			return CountBlack(buffer);
		}
		finally
		{
			pointer.Dispose();
			type.Dispose();
			pixelWidth.Dispose();
			pixelHeight.Dispose();
		}
	}

	private static int CountBlack(byte[] buffer)
	{
		int count = 0;
		foreach (byte value in buffer)
		{
			if (value < 128)
			{
				count++;
			}
		}
		return count;
	}

	/// <summary>201×201 灰度图：白底 255，中心 (100,100) 半径 35 内为黑 0。</summary>
	private static ImageData BuildDiscImage()
	{
		byte[] buffer = new byte[Size * Size];
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = 255;
		}
		int radius2 = Radius * Radius;
		for (int y = 0; y < Size; y++)
		{
			int row = y * Size;
			for (int x = 0; x < Size; x++)
			{
				int dx = x - Center;
				int dy = y - Center;
				if (dx * dx + dy * dy <= radius2)
				{
					buffer[row + x] = 0;
				}
			}
		}
		return new ImageData(Size, Size, buffer, "gray8");
	}
}
