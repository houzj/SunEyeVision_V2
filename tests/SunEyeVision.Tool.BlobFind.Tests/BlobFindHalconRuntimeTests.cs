using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.BlobFind;
using Xunit;

namespace SunEyeVision.Tool.BlobFind.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
/// 合成图：黑底白块，断言连通域数量、面积、质心、矩形度/圆形度、孔洞填充、筛选与截断。
/// </summary>
public class BlobFindHalconRuntimeTests
{
	[Fact]
	public void Run_TwoWhiteSquares_CountsBlobsWithAreaAndCentroid()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(256, 256, (buffer, width, _) =>
		{
			FillRect(buffer, width, 30, 40, 20, 20, 255);
			FillRect(buffer, width, 150, 180, 20, 20, 255);
		});
		BlobFindOptions options = SingleThresholdOptions();
		options.SortFeature = 5; // CentroidX
		options.SortMode = 1;    // 升序

		BlobFindOutcome outcome = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);

		Assert.Equal(1, outcome.ModuStatus);
		Assert.Equal(2, outcome.Blobs.Count);
		Assert.Equal(800d, outcome.TotalArea, 3);
		Assert.Equal(400d, outcome.Blobs[0].Area, 0.001);
		Assert.Equal(400d, outcome.Blobs[1].Area, 0.001);
		Assert.Equal(39.5, outcome.Blobs[0].CentroidX, 0.01);
		Assert.Equal(49.5, outcome.Blobs[0].CentroidY, 0.01);
		Assert.Equal(159.5, outcome.Blobs[1].CentroidX, 0.01);
		Assert.Equal(189.5, outcome.Blobs[1].CentroidY, 0.01);
		Assert.Equal(20d, outcome.Blobs[0].LongAxis, 0.01);
		Assert.Equal(20d, outcome.Blobs[0].ShortAxis, 0.01);
		Assert.InRange(outcome.Blobs[0].Rectangularity, 0.99, 1.0);
		// 圆形度 = S/(π·d²)，d = 质心到轮廓点最大距离（方块角点 10√2）→ 400/(π·200) ≈ 0.6366。
		Assert.InRange(outcome.Blobs[0].Circularity, 0.63, 0.65);

		Assert.NotNull(outcome.OutputMask);
		Assert.Equal(255, outcome.OutputMask.ImageBuffer[45 * 256 + 35]);
		Assert.Equal(0, outcome.OutputMask.ImageBuffer[5 * 256 + 5]);
		Assert.NotNull(outcome.BinaryImage);
		Assert.Equal(255, outcome.BinaryImage.ImageBuffer[45 * 256 + 35]);
	}

	[Fact]
	public void Run_HoleInsideBlob_FilledWhenHoleAreaBelowThreshold()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(80, 80, (buffer, width, _) =>
		{
			FillRect(buffer, width, 10, 10, 40, 40, 255);
			FillRect(buffer, width, 25, 25, 10, 10, 0);
		});
		BlobFindOptions options = SingleThresholdOptions();
		options.MinArea = 100;
		options.MaxArea = 2000;
		options.HoleMinArea = 0;

		BlobFindOutcome raw = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		Assert.Single(raw.Blobs);
		Assert.Equal(1500d, raw.Blobs[0].Area, 0.001);

		options.HoleMinArea = 200;
		BlobFindOutcome filled = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		Assert.Single(filled.Blobs);
		Assert.Equal(1600d, filled.Blobs[0].Area, 0.001);
	}

	[Fact]
	public void Run_AreaSelection_KeepsOnlyMatchingBlobs()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(256, 256, (buffer, width, _) =>
		{
			FillRect(buffer, width, 10, 10, 10, 10, 255);
			FillRect(buffer, width, 40, 40, 20, 20, 255);
			FillRect(buffer, width, 100, 100, 30, 30, 255);
		});
		BlobFindOptions options = SingleThresholdOptions();
		options.MinArea = 300;
		options.MaxArea = 500;

		BlobFindOutcome outcome = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);

		Assert.Single(outcome.Blobs);
		Assert.Equal(400d, outcome.Blobs[0].Area, 0.001);
		Assert.Equal(49.5, outcome.Blobs[0].CentroidX, 0.01);
	}

	[Fact]
	public void Run_FindNumAndSort_TruncateToLargestBlob()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(256, 256, (buffer, width, _) =>
		{
			FillRect(buffer, width, 10, 10, 10, 10, 255);
			FillRect(buffer, width, 40, 40, 20, 20, 255);
			FillRect(buffer, width, 100, 100, 30, 30, 255);
		});
		BlobFindOptions options = SingleThresholdOptions();
		options.MinArea = 1;
		options.MaxArea = 999999999;
		options.FindNum = 1;
		options.SortFeature = 1;
		options.SortMode = 2;

		BlobFindOutcome outcome = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);

		Assert.Single(outcome.Blobs);
		Assert.Equal(900d, outcome.Blobs[0].Area, 0.001);
	}

	[Fact]
	public void Run_EmptyImage_IsNgUnlessOkWhenNumIsZero()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(64, 64);
		BlobFindOptions options = SingleThresholdOptions();

		BlobFindOutcome outcome = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		Assert.Empty(outcome.Blobs);
		Assert.Equal(0, outcome.ModuStatus);

		options.OKWhenNumIsZero = true;
		Assert.Equal(1, BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options).ModuStatus);
	}

	[Fact]
	public void Run_DiagonalTouch_SplitsByConnectivity()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(64, 64, (buffer, width, _) =>
		{
			FillRect(buffer, width, 10, 10, 10, 10, 255);
			FillRect(buffer, width, 20, 20, 10, 10, 255);
		});
		BlobFindOptions options = SingleThresholdOptions();
		options.MinArea = 1;
		options.MaxArea = 999999999;

		options.Connectivity = 8;
		Assert.Single(BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options).Blobs);

		options.Connectivity = 4;
		BlobFindOutcome four = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		Assert.Equal(2, four.Blobs.Count);
		Assert.Equal(100d, four.Blobs[0].Area, 0.001);
		Assert.Equal(100d, four.Blobs[1].Area, 0.001);
	}

	[Fact]
	public void Run_BoxRoi_RestrictsDetection()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(256, 256, (buffer, width, _) =>
		{
			FillRect(buffer, width, 30, 40, 20, 20, 255);
			FillRect(buffer, width, 150, 180, 20, 20, 255);
		});
		BlobFindOptions options = SingleThresholdOptions();
		List<BlobRoi> rois = new List<BlobRoi>
		{
			new BlobRoi { CenterX = 40, CenterY = 50, Width = 60, Height = 60, AngleDegrees = 0 }
		};

		BlobFindOutcome outcome = BlobFindAlgorithm.Run(image, null, rois, null, options);

		Assert.Single(outcome.Blobs);
		Assert.Equal(39.5, outcome.Blobs[0].CentroidX, 0.01);
	}

	private static BlobFindOptions SingleThresholdOptions()
	{
		return new BlobFindOptions
		{
			ThresholdType = 2,
			Polarity = 0,
			LowThreshold = 128,
			HightThreshold = 255,
			FindNum = 100,
			SelectByArea = true,
			MinArea = 100,
			MaxArea = 1000,
			SortMode = 3,
			Connectivity = 8,
			BolbImageEnable = true,
			BinaryImageEnable = true
		};
	}

	private static void FillRect(byte[] buffer, int width, int x0, int y0, int w, int h, byte value)
	{
		for (int y = y0; y < y0 + h; y++)
		{
			for (int x = x0; x < x0 + w; x++)
			{
				buffer[y * width + x] = value;
			}
		}
	}
}
