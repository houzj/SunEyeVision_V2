using System;
using SunEyeVision.Data;
using SunEyeVision.Tool.IntensityMeasure;
using Xunit;

namespace SunEyeVision.Tool.IntensityMeasure.Tests;

/// <summary>
/// 亮度测量纯逻辑自测。
/// 口径来源：IMVSIntensityMeasureModuAlgorithm.xml（5 组 Enable/Low/High 默认值）、
/// IMVSIntensityMeasureModuAlgorithmTab.xml:65-314（Max/Min 整数 0..255、Mean/Std/Contrast 浮点 0..255）、
/// IMVSIntensityMeasureModuCs.xml:167-204（LumMin/LumMax/LumMean/LumStd/LumHistogram/HistContrast）。
/// </summary>
public class IntensityMeasureTests
{
	private const uint Mono8 = 17301505u;

	private static ImageData Image(int width, int height, params byte[] buffer)
	{
		return new ImageData
		{
			ImageBuffer = buffer,
			Size = buffer.Length,
			Width = width,
			Height = height,
			DetailedPixelFormat = Mono8
		};
	}

	private static IntensityOptions Disabled()
	{
		return new IntensityOptions
		{
			MaxValueLimitEnable = false,
			MinValueLimitEnable = false,
			MeanLimitEnable = false,
			StdLimitEnable = false,
			ContrastLimitEnable = false
		};
	}

	[Fact]
	public void Run_FullFrame_ComputesMinMaxMeanStd()
	{
		ImageData image = Image(4, 1, 0, 100, 200, 255);

		IntensityOutcome outcome = IntensityMeasureAlgorithm.Run(image, IntensityRoi.FullFrame(), null, Disabled());

		Assert.Equal(0, outcome.LumMin);
		Assert.Equal(255, outcome.LumMax);
		Assert.Equal(138.75, outcome.LumMean, 4);
		Assert.Equal(4, outcome.Count);
		Assert.Equal(1, outcome.LumHistogram[0]);
		Assert.Equal(1, outcome.LumHistogram[255]);
		Assert.Equal(255, outcome.Mask[0]);
		Assert.Equal(1, outcome.Status);
	}

	[Fact]
	public void Run_BoxRoi_OnlyCountsPixelsInsideBox()
	{
		// 2x2 图像：ROI 取左半（宽 1、高 2），像素 0/1 与 2/3 两列分别统计。
		ImageData image = Image(2, 2, 10, 20, 30, 40);
		IntensityRoi roi = new IntensityRoi
		{
			Type = IntensityRoi.TypeBox,
			CenterX = 0.5,
			CenterY = 1,
			Width = 1,
			Height = 2,
			Angle = 0
		};

		IntensityOutcome outcome = IntensityMeasureAlgorithm.Run(image, roi, null, Disabled());

		Assert.Equal(2, outcome.Count);
		Assert.Equal(10, outcome.LumMin);
		Assert.Equal(30, outcome.LumMax);
		Assert.Equal(20, outcome.LumMean, 4);
	}

	[Fact]
	public void Run_AnnulusRoi_CountsRadialBand()
	{
		// 5x5 图像，圆心在像素中心 (2.5,2.5)：内径 0、外径 0.5 只覆盖中心像素 (2,2)。
		byte[] buffer = new byte[25];
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = (byte)(i + 1);
		}
		ImageData image = Image(5, 5, buffer);
		IntensityRoi roi = new IntensityRoi
		{
			Type = IntensityRoi.TypeAnnulus,
			CenterX = 2.5,
			CenterY = 2.5,
			InnerRadius = 0,
			OuterRadius = 0.5,
			StartAngle = 0,
			AngleExtend = 360
		};

		IntensityOutcome outcome = IntensityMeasureAlgorithm.Run(image, roi, null, Disabled());

		Assert.Equal(1, outcome.Count);
		Assert.Equal(13, outcome.LumMin);
	}

	[Fact]
	public void Run_InputMask_ExcludesZeroPixels()
	{
		ImageData image = Image(3, 1, 10, 20, 30);
		ImageData mask = Image(3, 1, 255, 0, 255);

		IntensityOutcome outcome = IntensityMeasureAlgorithm.Run(image, IntensityRoi.FullFrame(), mask, Disabled());

		Assert.Equal(2, outcome.Count);
		Assert.Equal(10, outcome.LumMin);
		Assert.Equal(30, outcome.LumMax);
		Assert.Equal(0, outcome.Mask[1]);
	}

	[Fact]
	public void Run_EmptyRegion_Throws()
	{
		ImageData image = Image(1, 1, 42);
		IntensityRoi roi = new IntensityRoi
		{
			Type = IntensityRoi.TypeBox,
			CenterX = 100,
			CenterY = 100,
			Width = 1,
			Height = 1,
			Angle = 0
		};

		Assert.Throws<InvalidOperationException>(() => IntensityMeasureAlgorithm.Run(image, roi, null, Disabled()));
	}

	[Fact]
	public void Run_NonMono8_Throws()
	{
		ImageData image = Image(1, 1, 255);
		image.DetailedPixelFormat = 0;

		Assert.Throws<NotSupportedException>(() => IntensityMeasureAlgorithm.Run(
			image, IntensityRoi.FullFrame(), null, Disabled()));
	}

	[Fact]
	public void Run_MaskSizeMismatch_Throws()
	{
		ImageData image = Image(2, 1, 10, 20);
		ImageData mask = Image(1, 1, 255);

		Assert.Throws<InvalidOperationException>(() => IntensityMeasureAlgorithm.Run(
			image, IntensityRoi.FullFrame(), mask, Disabled()));
	}

	[Fact]
	public void Judge_MeanLimit_RespectsRange()
	{
		ImageData image = Image(2, 1, 10, 20);
		IntensityOutcome outcome = IntensityMeasureAlgorithm.Run(image, IntensityRoi.FullFrame(), null, Disabled());

		IntensityOptions inside = new IntensityOptions
		{
			MeanLimitEnable = true,
			MeanLimitLow = 10,
			MeanLimitHigh = 20
		};
		IntensityOptions outside = new IntensityOptions
		{
			MeanLimitEnable = true,
			MeanLimitLow = 16,
			MeanLimitHigh = 30
		};

		Assert.Equal(1, IntensityMeasureAlgorithm.Judge(outcome, inside));
		Assert.Equal(0, IntensityMeasureAlgorithm.Judge(outcome, outside));
	}

	[Fact]
	public void Judge_MaxAndMinLimits_UseIntegerBounds()
	{
		ImageData image = Image(3, 1, 5, 100, 200);
		IntensityOutcome outcome = IntensityMeasureAlgorithm.Run(image, IntensityRoi.FullFrame(), null, Disabled());

		IntensityOptions pass = new IntensityOptions
		{
			MaxValueLimitEnable = true,
			MaxValueLimitLow = 100,
			MaxValueLimitHigh = 255,
			MinValueLimitEnable = true,
			MinValueLimitLow = 0,
			MinValueLimitHigh = 5
		};
		IntensityOptions fail = new IntensityOptions
		{
			MaxValueLimitEnable = true,
			MaxValueLimitLow = 0,
			MaxValueLimitHigh = 150
		};

		Assert.Equal(1, IntensityMeasureAlgorithm.Judge(outcome, pass));
		Assert.Equal(0, IntensityMeasureAlgorithm.Judge(outcome, fail));
	}

	[Fact]
	public void Judge_StdAndContrastLimits_ApplyFloatTolerance()
	{
		ImageData image = Image(2, 1, 0, 100);
		IntensityOutcome outcome = IntensityMeasureAlgorithm.Run(image, IntensityRoi.FullFrame(), null, Disabled());

		IntensityOptions std = new IntensityOptions
		{
			StdLimitEnable = true,
			StdLimitLow = outcome.LumStd,
			StdLimitHigh = outcome.LumStd
		};
		IntensityOptions contrast = new IntensityOptions
		{
			ContrastLimitEnable = true,
			ContrastLimitLow = outcome.HistContrast,
			ContrastLimitHigh = outcome.HistContrast
		};
		IntensityOptions contrastFail = new IntensityOptions
		{
			ContrastLimitEnable = true,
			ContrastLimitLow = outcome.HistContrast + 1,
			ContrastLimitHigh = 255
		};

		Assert.Equal(1, IntensityMeasureAlgorithm.Judge(outcome, std));
		Assert.Equal(1, IntensityMeasureAlgorithm.Judge(outcome, contrast));
		Assert.Equal(0, IntensityMeasureAlgorithm.Judge(outcome, contrastFail));
	}

	[Fact]
	public void Judge_SingleGrayLevel_ContrastIsZero()
	{
		ImageData image = Image(3, 1, 77, 77, 77);
		IntensityOutcome outcome = IntensityMeasureAlgorithm.Run(image, IntensityRoi.FullFrame(), null, Disabled());

		Assert.Equal(0f, outcome.HistContrast, 6);
		Assert.Equal(77, outcome.LumMin);
		Assert.Equal(77, outcome.LumMax);
	}
}
