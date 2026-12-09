using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.BlobFind;
using Xunit;

namespace SunEyeVision.Tool.BlobFind.Tests;

/// <summary>
/// 非 8 位输入按同批口径显式拒绝（16bit / 彩色），不静默降级。
/// </summary>
public class BlobFindPixelFormatTests
{
	[Fact]
	public void Run_Mono16_IsRejected()
	{
		ImageData image = new ImageData
		{
			ImageBuffer = new byte[16 * 16 * 2],
			Size = 16 * 16 * 2,
			Width = 16,
			Height = 16,
			PixelFormat = ImageData.GetPixelFormatByProtocol(ImageData.IMVS_PIX_MONO16),
			DetailedPixelFormat = ImageData.IMVS_PIX_MONO16
		};

		ImageData checkedImage = Guard(image);
		Assert.Throws<NotSupportedException>(() => BlobFindAlgorithm.Run(
			checkedImage, null, new List<BlobRoi>(), null, new BlobFindOptions()));
	}

	[Fact]
	public void Run_Rgb8_IsRejected()
	{
		ImageData image = new ImageData
		{
			ImageBuffer = new byte[16 * 16 * 3],
			Size = 16 * 16 * 3,
			Width = 16,
			Height = 16,
			PixelFormat = ImageData.GetPixelFormatByProtocol(ImageData.IMVS_PIX_RGB8_PACKED),
			DetailedPixelFormat = ImageData.IMVS_PIX_RGB8_PACKED
		};

		ImageData checkedImage = Guard(image);
		Assert.Throws<NotSupportedException>(() => BlobFindAlgorithm.Run(
			checkedImage, null, new List<BlobRoi>(), null, new BlobFindOptions()));
	}

	/// <summary>与 BlobFindModule.ExecuteModule 同一守卫条件（BitsPerPixel!=8 或缓冲长度不匹配）。</summary>
	private static ImageData Guard(ImageData image)
	{
		Assert.True(image.PixelFormat.BitsPerPixel != 8 || image.ImageBuffer.Length != image.Width * image.Height);
		return image;
	}
}
