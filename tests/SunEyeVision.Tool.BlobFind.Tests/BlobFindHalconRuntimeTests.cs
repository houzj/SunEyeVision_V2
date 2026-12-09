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

	[Fact]
	public void Run_Score_UsesMidpointSimilarityAndNormalizedWeights()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(80, 80, (buffer, width, _) =>
		{
			FillRect(buffer, width, 10, 10, 40, 40, 255);
		});
		BlobFindOptions options = SingleThresholdOptions();
		options.MinArea = 0;
		options.MaxArea = 5000;
		options.ScoreLimitEnable = false;
		ZeroWeights(options);
		options.AreaWeight = 100;

		BlobFindOutcome high = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		Assert.Single(high.Blobs);
		// sim = 1 - |1600 - 2500| / 2500 = 0.64（Min=0,Max=5000）。
		Assert.Equal(0.64d, high.Blobs[0].Score, 0.001);

		// 再加圆形度特征：Score = (100·simArea + 50·simCirc) / 150。
		options.CircularityWeight = 50;
		options.SelectByCircularuty = true;
		options.MinCircularity = 0;
		options.MaxCircularity = 1;
		BlobFindOutcome weighted = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		double simCirc = 1d - Math.Abs(weighted.Blobs[0].Circularity - 0.5d) / 0.5d;
		Assert.Equal((0.64d * 100d + simCirc * 50d) / 150d, weighted.Blobs[0].Score, 0.001);
	}

	[Fact]
	public void Run_ScoreLimit_FiltersBlobs()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(80, 80, (buffer, width, _) =>
		{
			FillRect(buffer, width, 10, 10, 40, 40, 255);
		});
		BlobFindOptions options = SingleThresholdOptions();
		options.MinArea = 0;
		options.MaxArea = 5000;
		ZeroWeights(options);
		options.AreaWeight = 100;
		options.ScoreLimitEnable = true;
		options.ScoreLimitLow = 0.6;
		options.ScoreLimitHigh = 0.7;
		Assert.Single(BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options).Blobs);

		options.ScoreLimitLow = 0.9;
		BlobFindOutcome rejected = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		Assert.Empty(rejected.Blobs);
		Assert.Equal(0, rejected.ModuStatus);
	}

	[Fact]
	public void Run_SelectByHistInfo_ComputesGrayRangeAndContrast()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(100, 50, (buffer, width, _) =>
		{
			for (int y = 0; y < 50; y++)
			{
				for (int x = 0; x < width; x++)
				{
					buffer[y * width + x] = (byte)x;
				}
			}
		});
		BlobFindOptions options = SingleThresholdOptions();
		options.SelectByArea = false;
		options.SelectByHistInfo = true;
		options.LowThreshold = 20;

		BlobFindOutcome withHistory = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		Assert.Single(withHistory.Blobs);
		Assert.Equal(20d, withHistory.Blobs[0].MinGray, 3);
		Assert.Equal(99d, withHistory.Blobs[0].MaxGray, 3);
		Assert.Equal(40d, withHistory.Blobs[0].Contrast, 3);

		options.SelectByHistInfo = false;
		BlobFindOutcome withoutHistory = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		Assert.Equal(0d, withoutHistory.Blobs[0].MinGray, 3);
		Assert.Equal(0d, withoutHistory.Blobs[0].MaxGray, 3);
		Assert.Equal(0d, withoutHistory.Blobs[0].Contrast, 3);
	}

	[Fact]
	public void Run_MaxAreaInnerRect_ComputesForFirstBlobsOnly()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(120, 120, (buffer, width, _) =>
		{
			FillRect(buffer, width, 10, 10, 40, 40, 255);
			FillRect(buffer, width, 70, 70, 20, 20, 255);
		});
		BlobFindOptions options = SingleThresholdOptions();
		options.MinArea = 0;
		options.MaxArea = 5000;
		options.SortFeature = 1;
		options.SortMode = 2;
		options.MaxAreaInnerRectNum = 1;

		BlobFindOutcome one = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		Assert.True(one.Blobs[0].HasInscribed);
		Assert.Equal(40d, one.Blobs[0].InscribedWidth, 0.01);
		Assert.Equal(40d, one.Blobs[0].InscribedHeight, 0.01);
		Assert.Equal(29.5d, one.Blobs[0].InscribedCenterX, 0.01);
		Assert.False(one.Blobs[1].HasInscribed);

		options.MaxAreaInnerRectNum = 2;
		BlobFindOutcome two = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		Assert.True(two.Blobs[0].HasInscribed);
		Assert.True(two.Blobs[1].HasInscribed);
		Assert.Equal(20d, two.Blobs[1].InscribedWidth, 0.01);
	}

	[Fact]
	public void Run_OverlapRatio_IsAcceptedAndHasNoEffect()
	{
		ImageData image = BlobFindLogicTests.BuildMono8(120, 120, (buffer, width, _) =>
		{
			FillRect(buffer, width, 10, 10, 20, 20, 255);
			FillRect(buffer, width, 70, 70, 20, 20, 255);
		});
		BlobFindOptions options = SingleThresholdOptions();
		options.MinArea = 0;
		options.MaxArea = 5000;
		BlobFindOutcome baseline = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);

		options.OverlapRatio = 100;
		BlobFindOutcome withOverlap = BlobFindAlgorithm.Run(image, null, new List<BlobRoi>(), null, options);
		Assert.Equal(baseline.Blobs.Count, withOverlap.Blobs.Count);
		Assert.Equal(baseline.TotalArea, withOverlap.TotalArea, 3);
	}

	private static void ZeroWeights(BlobFindOptions options)
	{
		options.AreaWeight = 0;
		options.PerimeterWeight = 0;
		options.ShortAxisWeight = 0;
		options.LongAxisWeight = 0;
		options.RatioWeight = 0;
		options.CircularityWeight = 0;
		options.RectangularityWeight = 0;
		options.CentraBiasWeight = 0;
		options.BoxAngleWeight = 0;
		options.RectWidthWeight = 0;
		options.RectHeightWeight = 0;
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
