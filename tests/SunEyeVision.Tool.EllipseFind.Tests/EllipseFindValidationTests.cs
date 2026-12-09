using System;
using SunEyeVision.Data;
using SunEyeVision.Tool.EllipseFind;
using Xunit;

namespace SunEyeVision.Tool.EllipseFind.Tests;

/// <summary>
/// 椭圆查找参数校验自测。
/// 口径来源：IMVSEllipseFindModuAlgorithmTab.xml 的 MinValue/MaxValue（RaysNum [6,1000]、EdgeThresh [1,255]、
/// EdgeWidth [1,50]、RegionWidth [1,100]、FitErrorTolerance [1,200]）与 EllipseFindCpp.h:29-42 的缩放系数
/// [0.1,2]；EllipseFindMode / EdgePolarity 枚举口径 0x1..0x3。
/// 校验发生在读取图像之前，因此这里用空 ImageData 断言参数错误优先抛出。
/// </summary>
public class EllipseFindValidationTests
{
	private static EllipseFindOptions ValidOptions()
	{
		return new EllipseFindOptions
		{
			EllipseFindMode = 1,
			EdgePolarity = 3,
			EdgeThresh = 15,
			RaysNum = 50,
			EdgeWidth = 5,
			ScaleInside = 0.9,
			ScaleOutside = 1.0,
			RegionWidth = 5,
			FitErrorTolerance = 3
		};
	}

	private static EllipseFindBox ValidBox()
	{
		return new EllipseFindBox(200, 200, 200, 200, 0);
	}

	[Theory]
	[InlineData(5)]
	[InlineData(1001)]
	public void Run_RaysNumOutOfRange_Throws(int raysNum)
	{
		EllipseFindOptions options = ValidOptions();
		options.RaysNum = raysNum;

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			EllipseFindAlgorithm.Run(new ImageData(), ValidBox(), options));
	}

	[Fact]
	public void Run_ScaleInsideNotLessThanOutside_Throws()
	{
		EllipseFindOptions options = ValidOptions();
		options.ScaleInside = 1.2;
		options.ScaleOutside = 1.0;

		Assert.Throws<InvalidOperationException>(() =>
			EllipseFindAlgorithm.Run(new ImageData(), ValidBox(), options));
	}

	[Fact]
	public void Run_ScaleOutOfRange_Throws()
	{
		EllipseFindOptions options = ValidOptions();
		options.ScaleOutside = 2.5;

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			EllipseFindAlgorithm.Run(new ImageData(), ValidBox(), options));
	}

	[Fact]
	public void Run_InvalidEllipseFindMode_Throws()
	{
		EllipseFindOptions options = ValidOptions();
		options.EllipseFindMode = 9;

		Assert.Throws<NotSupportedException>(() =>
			EllipseFindAlgorithm.Run(new ImageData(), ValidBox(), options));
	}

	[Fact]
	public void Run_InvalidEdgePolarity_Throws()
	{
		EllipseFindOptions options = ValidOptions();
		options.EdgePolarity = 0;

		Assert.Throws<NotSupportedException>(() =>
			EllipseFindAlgorithm.Run(new ImageData(), ValidBox(), options));
	}

	[Fact]
	public void Run_FitErrorToleranceOutOfRange_Throws()
	{
		EllipseFindOptions options = ValidOptions();
		options.FitErrorTolerance = 0.5;

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			EllipseFindAlgorithm.Run(new ImageData(), ValidBox(), options));
	}

	[Fact]
	public void Run_EmptyRoi_Throws()
	{
		Assert.Throws<InvalidOperationException>(() =>
			EllipseFindAlgorithm.Run(new ImageData(), new EllipseFindBox(10, 10, 0, 100, 0), ValidOptions()));
	}
}
