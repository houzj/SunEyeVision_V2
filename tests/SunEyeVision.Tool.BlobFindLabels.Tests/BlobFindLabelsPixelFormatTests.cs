using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.BlobFindLabels;
using Xunit;

namespace SunEyeVision.Tool.BlobFindLabels.Tests;

/// <summary>非 8 位输入按同批口径显式拒绝（16bit / 彩色）。</summary>
public class BlobFindLabelsPixelFormatTests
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
		List<BlobLabelsClass> classes = new List<BlobLabelsClass>
		{
			new BlobLabelsClass { Name = "A", GrayValue = 1 }
		};

		Assert.Throws<NotSupportedException>(() => BlobLabelsAlgorithm.Run(
			image, null, new List<BlobLabelsRoi>(), null, classes, new BlobLabelsOptions()));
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
		List<BlobLabelsClass> classes = new List<BlobLabelsClass>
		{
			new BlobLabelsClass { Name = "A", GrayValue = 1 }
		};

		Assert.Throws<NotSupportedException>(() => BlobLabelsAlgorithm.Run(
			image, null, new List<BlobLabelsRoi>(), null, classes, new BlobLabelsOptions()));
	}
}
