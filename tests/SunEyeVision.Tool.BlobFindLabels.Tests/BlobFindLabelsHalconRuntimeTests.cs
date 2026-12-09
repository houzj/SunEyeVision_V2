using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.BlobFindLabels;
using Xunit;

namespace SunEyeVision.Tool.BlobFindLabels.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
/// 合成图：黑底上两个不同灰度值的块，断言连通域数量、面积、质心、类别标签与标签级面积筛选。
/// </summary>
public class BlobFindLabelsHalconRuntimeTests
{
	[Fact]
	public void Run_TwoGrayLevels_AssignsClassLabelsAndValues()
	{
		ImageData image = BuildLabelImage();
		BlobLabelsOptions options = BaseOptions();
		options.SortFeature = 5; // CentroidX 升序
		options.SortMode = 1;
		List<BlobLabelsClass> classes = new List<BlobLabelsClass>
		{
			new BlobLabelsClass { Name = "DefectA", GrayValue = 3 },
			new BlobLabelsClass { Name = "DefectB", GrayValue = 7 }
		};

		BlobLabelsOutcome outcome = BlobLabelsAlgorithm.Run(image, null, new List<BlobLabelsRoi>(), null, classes, options);

		Assert.Equal(1, outcome.ModuStatus);
		Assert.Equal(2, outcome.Blobs.Count);
		Assert.Equal("DefectA", outcome.Blobs[0].ClassLabel);
		Assert.Equal(3, outcome.Blobs[0].LabelValue);
		Assert.Equal(100d, outcome.Blobs[0].Area, 0.001);
		Assert.Equal(24.5, outcome.Blobs[0].CentroidX, 0.01);
		Assert.Equal(24.5, outcome.Blobs[0].CentroidY, 0.01);

		Assert.Equal("DefectB", outcome.Blobs[1].ClassLabel);
		Assert.Equal(7, outcome.Blobs[1].LabelValue);
		Assert.Equal(400d, outcome.Blobs[1].Area, 0.001);
		Assert.Equal(109.5, outcome.Blobs[1].CentroidX, 0.01);

		Assert.NotNull(outcome.OutputMask);
		Assert.Equal(255, outcome.OutputMask.ImageBuffer[25 * 256 + 25]);
		Assert.Equal(0, outcome.OutputMask.ImageBuffer[60 * 256 + 60]);
	}

	[Fact]
	public void Run_LabelWiseAreaRange_FiltersPerClass()
	{
		ImageData image = BuildLabelImage();
		BlobLabelsOptions options = BaseOptions();
		options.LabelWiseAreaSelectEnable = true;
		List<BlobLabelsClass> classes = new List<BlobLabelsClass>
		{
			new BlobLabelsClass { Name = "DefectA", GrayValue = 3, HasAreaRange = true, MinArea = 50, MaxArea = 200 },
			new BlobLabelsClass { Name = "DefectB", GrayValue = 7, HasAreaRange = true, MinArea = 500, MaxArea = 900 }
		};

		BlobLabelsOutcome outcome = BlobLabelsAlgorithm.Run(image, null, new List<BlobLabelsRoi>(), null, classes, options);

		Assert.Single(outcome.Blobs);
		Assert.Equal("DefectA", outcome.Blobs[0].ClassLabel);
		Assert.Equal(100d, outcome.Blobs[0].Area, 0.001);
	}

	[Fact]
	public void Run_LabelWiseInverse_KeepsBlobsOutsideRange()
	{
		ImageData image = BuildLabelImage();
		BlobLabelsOptions options = BaseOptions();
		options.LabelWiseAreaSelectEnable = true;
		List<BlobLabelsClass> classes = new List<BlobLabelsClass>
		{
			new BlobLabelsClass { Name = "DefectA", GrayValue = 3, HasAreaRange = true, MinArea = 50, MaxArea = 200, Inverse = true },
			new BlobLabelsClass { Name = "DefectB", GrayValue = 7, HasAreaRange = true, MinArea = 500, MaxArea = 900 }
		};

		BlobLabelsOutcome outcome = BlobLabelsAlgorithm.Run(image, null, new List<BlobLabelsRoi>(), null, classes, options);

		// A 反选（面积在 50..200 内被排除）；B 不反选且 400 不在 500..900 → 两个都不输出。
		Assert.Empty(outcome.Blobs);
	}

	[Fact]
	public void Run_FindNumAndSort_TruncateToLargestBlob()
	{
		ImageData image = BuildLabelImage();
		BlobLabelsOptions options = BaseOptions();
		options.FindNum = 1;
		options.SortFeature = 1;
		options.SortMode = 2;
		List<BlobLabelsClass> classes = new List<BlobLabelsClass>
		{
			new BlobLabelsClass { Name = "DefectA", GrayValue = 3 },
			new BlobLabelsClass { Name = "DefectB", GrayValue = 7 }
		};

		BlobLabelsOutcome outcome = BlobLabelsAlgorithm.Run(image, null, new List<BlobLabelsRoi>(), null, classes, options);

		Assert.Single(outcome.Blobs);
		Assert.Equal("DefectB", outcome.Blobs[0].ClassLabel);
		Assert.Equal(400d, outcome.Blobs[0].Area, 0.001);
	}

	private static BlobLabelsOptions BaseOptions()
	{
		return new BlobLabelsOptions
		{
			FindNum = 100,
			SelectByArea = false,
			LabelWiseAreaSelectEnable = false,
			SortMode = 3,
			Connectivity = 8,
			BolbImageEnable = true,
			BolbOutLineEnable = false
		};
	}

	/// <summary>256×256 黑底：灰度 3 的 10×10 块（20,20 起）、灰度 7 的 20×20 块（100,100 起）。</summary>
	private static ImageData BuildLabelImage()
	{
		const int width = 256;
		const int height = 256;
		byte[] buffer = new byte[width * height];
		FillRect(buffer, width, 20, 20, 10, 10, 3);
		FillRect(buffer, width, 100, 100, 20, 20, 7);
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
