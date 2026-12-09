using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.BlobFind;
using Xunit;

namespace SunEyeVision.Tool.BlobFind.Tests;

public class BlobFindLogicTests
{
	[Fact]
	public void Judge_ZeroBlobs_IsNgUnlessOkWhenNumIsZero()
	{
		BlobFindOptions options = new BlobFindOptions();
		Assert.Equal(0, BlobFindAlgorithm.Judge(new List<BlobItem>(), 0d, options));

		options.OKWhenNumIsZero = true;
		Assert.Equal(1, BlobFindAlgorithm.Judge(new List<BlobItem>(), 0d, options));
	}

	[Fact]
	public void Judge_NumberAndAreaLimits()
	{
		BlobFindOptions options = new BlobFindOptions
		{
			BlobNumLimitEnable = true,
			BlobNumLimitLow = 2,
			BlobNumLimitHigh = 2,
			BlobAreaLimitEnable = true,
			BlobAreaLimitLow = 100,
			BlobAreaLimitHigh = 500
		};
		List<BlobItem> blobs = new List<BlobItem>
		{
			new BlobItem { Area = 100, CentroidX = 1, CentroidY = 1 },
			new BlobItem { Area = 500, CentroidX = 2, CentroidY = 2 }
		};
		Assert.Equal(1, BlobFindAlgorithm.Judge(blobs, 600, options));

		blobs[1].Area = 501;
		Assert.Equal(0, BlobFindAlgorithm.Judge(blobs, 601, options));
	}

	[Theory]
	[InlineData(5)]
	[InlineData(6)]
	public void Run_SoftThreshold_IsRejectedExplicitly(int thresholdType)
	{
		BlobFindOptions options = new BlobFindOptions { ThresholdType = thresholdType };
		ImageData image = BuildMono8(8, 8);
		NotSupportedException error = Assert.Throws<NotSupportedException>(
			() => BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options));
		Assert.Contains("软阈值", error.Message);
	}

	[Fact]
	public void Run_UnverifiedFilters_AreRejectedExplicitly()
	{
		ImageData image = BuildMono8(8, 8);
		Assert.Throws<NotSupportedException>(() => BlobFindAlgorithm.Run(
			image, null, new List<BlobRoi>(), null,
			new BlobFindOptions { MaxAreaInnerRectNum = 1 }));
		Assert.Throws<NotSupportedException>(() => BlobFindAlgorithm.Run(
			image, null, new List<BlobRoi>(), null,
			new BlobFindOptions { OverlapRatio = 10 }));
		Assert.Throws<NotSupportedException>(() => BlobFindAlgorithm.Run(
			image, null, new List<BlobRoi>(), null,
			new BlobFindOptions { SelectByHistInfo = true }));
		Assert.Throws<NotSupportedException>(() => BlobFindAlgorithm.Run(
			image, null, new List<BlobRoi>(), null,
			new BlobFindOptions { ScoreLimitEnable = true }));
	}

	[Fact]
	public void NormalizeAngle_WrapsToHalfOpenRange()
	{
		Assert.Equal(0d, BlobFindAlgorithm.NormalizeAngle(0d), 6);
		Assert.Equal(180d, BlobFindAlgorithm.NormalizeAngle(180d), 6);
		Assert.Equal(-90d, BlobFindAlgorithm.NormalizeAngle(270d), 6);
		Assert.Equal(90d, BlobFindAlgorithm.NormalizeAngle(-270d), 6);
	}

	internal static ImageData BuildMono8(int width, int height, Action<byte[], int, int> paint = null)
	{
		byte[] buffer = new byte[width * height];
		paint?.Invoke(buffer, width, height);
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
