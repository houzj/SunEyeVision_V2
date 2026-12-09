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
	public void Run_SoftThreshold_ExecutesAndSegmentsAtLowEdge(int thresholdType)
	{
		// 64x8 横向灰度斜坡 value=x*4（0..252）；软阈值 80..128、柔和度>0 时原厂按权重>0 取 g>80（探针实测）。
		ImageData image = BuildMono8(64, 8, (buffer, width, _) =>
		{
			for (int y = 0; y < 8; y++)
			{
				for (int x = 0; x < width; x++)
				{
					buffer[y * width + x] = (byte)Math.Min(255, x * 4);
				}
			}
		});
		BlobFindOptions options = new BlobFindOptions
		{
			ThresholdType = thresholdType,
			Polarity = 0,
			LowSoftThreshold = 80,
			HightSoftThreshold = 128,
			Softness = 254,
			SoftLeftRatio = 5,
			SoftRightRatio = 5,
			SoftLowRatio = 10,
			SoftHighRatio = 80,
			SelectByArea = false,
			SortMode = 3
		};
		if (thresholdType == 6)
		{
			// 相对软阈值按直方图百分位：0..252 均匀分布，低百分位 32% → 阈值 80，与固定软阈值 80 对齐。
			options.SoftLeftRatio = 0;
			options.SoftRightRatio = 0;
			options.SoftLowRatio = 32;
		}

		BlobFindOutcome outcome = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);

		Assert.Single(outcome.Blobs);
		Assert.Equal(43 * 8, outcome.Blobs[0].Area, 3);
		Assert.Equal(255, outcome.BinaryImage.ImageBuffer[0 * 64 + 21]);
		Assert.Equal(0, outcome.BinaryImage.ImageBuffer[0 * 64 + 20]);
	}

	[Fact]
	public void Run_DocumentedFilters_ExecuteWithoutRejection()
	{
		ImageData image = BuildMono8(32, 32, (buffer, _, _) =>
		{
			for (int i = 0; i < buffer.Length; i++)
			{
				buffer[i] = 255;
			}
		});
		BlobFindOptions options = new BlobFindOptions
		{
			ThresholdType = 2,
			Polarity = 0,
			LowThreshold = 128,
			SelectByArea = false,
			MaxAreaInnerRectNum = 1,
			OverlapRatio = 10,
			SelectByHistInfo = true,
			ScoreLimitLow = 0,
			ScoreLimitHigh = 1,
			ScoreLimitEnable = true,
			SortMode = 3
		};

		BlobFindOutcome outcome = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);

		Assert.Single(outcome.Blobs);
		Assert.True(outcome.Blobs[0].HasInscribed);
		Assert.Equal(255d, outcome.Blobs[0].MinGray, 3);
		Assert.Equal(255d, outcome.Blobs[0].MaxGray, 3);
		Assert.Equal(0d, outcome.Blobs[0].Contrast, 3);
		Assert.InRange(outcome.Blobs[0].Score, 0d, 1d);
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
