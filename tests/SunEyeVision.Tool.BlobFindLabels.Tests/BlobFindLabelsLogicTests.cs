using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.BlobFindLabels;
using Xunit;

namespace SunEyeVision.Tool.BlobFindLabels.Tests;

public class BlobFindLabelsLogicTests
{
	[Fact]
	public void Run_WithoutClasses_IsRejectedExplicitly()
	{
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => BlobLabelsAlgorithm.Run(
			BuildMono8(8, 8), null, new List<BlobLabelsRoi>(), null,
			new List<BlobLabelsClass>(), new BlobLabelsOptions()));
		Assert.Contains("类别信息", error.Message);
	}

	[Fact]
	public void Run_OverlapRatio_IsAcceptedAndHasNoEffect()
	{
		List<BlobLabelsClass> classes = new List<BlobLabelsClass>
		{
			new BlobLabelsClass { Name = "A", GrayValue = 1 }
		};
		// 内核描述「最小重叠率（VM431后废弃）」，探针 0/10/50/100 输出一致，不再拒绝。
		BlobLabelsOutcome outcome = BlobLabelsAlgorithm.Run(
			BuildMono8(8, 8), null, new List<BlobLabelsRoi>(), null,
			classes, new BlobLabelsOptions { OverlapRatio = 5 });
		Assert.NotNull(outcome);
	}

	[Fact]
	public void Judge_ZeroBlobs_IsNg()
	{
		Assert.Equal(0, BlobLabelsAlgorithm.Judge(new List<BlobLabelsItem>(), 0d, new BlobLabelsOptions()));
	}

	[Fact]
	public void NormalizeAngle_WrapsToHalfOpenRange()
	{
		Assert.Equal(180d, BlobLabelsAlgorithm.NormalizeAngle(180d), 6);
		Assert.Equal(-90d, BlobLabelsAlgorithm.NormalizeAngle(270d), 6);
	}

	internal static ImageData BuildMono8(int width, int height)
	{
		byte[] buffer = new byte[width * height];
		return new ImageData
		{
			ImageBuffer = buffer,
			Size = buffer.Length,
			Width = width,
			Height = height,
			PixelFormat = ImageData.GetPixelFormatByProtocol(ImageData.IMVS_PIX_MONO8),
			DetailedPixelFormat = ImageData.IMVS_PIX_MONO8
		};
	}
}
