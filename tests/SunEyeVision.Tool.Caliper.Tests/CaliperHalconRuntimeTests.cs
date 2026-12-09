using System;
using SunEyeVision.Data;
using SunEyeVision.Tool.Caliper;
using Xunit;

namespace SunEyeVision.Tool.Caliper.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 合成图：256×256 灰度（白底 255）上一条水平暗带（行 110..119、列 20..235）。
/// 暗带产生两条水平边缘（y≈109.5 白→黑、y≈119.5 黑→白），用于验证：
///   · 单边缘模式取全部边缘（数量 / 位置 / 极性 / 分数 / 状态）；
///   · 极性过滤（只留黑到白）后的数量与位置；
///   · 边缘对模式的配对宽度与两条边位置。
/// 另用中心 (128,128)、半径 60..70 的暗环验证扇环 ROI 的径向卡尺与 Annulus0 结果。
/// </summary>
public class CaliperHalconRuntimeTests
{
	[Fact]
	public void Run_SingleEdge_FindsBothBandEdgesWithPolarityAndScore()
	{
		ImageData image = BuildBandImage();
		CaliperOptions options = BaseOptions();
		options.EdgeMode = 1;
		options.EdgePolarity = 3;
		options.Maximum = 10;
		options.SortType = 2;

		CaliperOutcome outcome = CaliperAlgorithm.Run(image, FullImageRegion(image), options);

		Assert.Equal(1, outcome.Status);
		Assert.Equal(2, outcome.Edges.Count);
		Assert.Equal(1, outcome.Edges[0].Status);
		Assert.Equal(1, outcome.Edges[1].Status);
		Assert.InRange(outcome.Edges[0].Point0.Y, 108.5, 110.5);
		Assert.InRange(outcome.Edges[1].Point0.Y, 118.5, 120.5);
		// 剖面自上而下：白→黑为负梯度（极性 2），黑→白为正梯度（极性 1）。
		Assert.Equal(2, outcome.Edges[0].Polarity0);
		Assert.Equal(1, outcome.Edges[1].Polarity0);
		Assert.All(outcome.Edges, edge =>
		{
			Assert.InRange(edge.Score, 50d, 100d);
			// 剖面自上而下（ProjectionType=1）：投影宽度方向是矩形宽轴，线段水平、角度 0°。
			Assert.Equal(0, edge.Segment0.AngleDegrees, 3);
			Assert.True(Math.Abs(edge.Segment0.EndX - edge.Segment0.StartX) > 250, "线段的投影方向应沿矩形宽轴");
			Assert.Null(edge.Point1);
		});
	}

	[Fact]
	public void Run_SingleEdge_WithDarkToWhitePolarity_KeepsOnlySecondEdge()
	{
		ImageData image = BuildBandImage();
		CaliperOptions options = BaseOptions();
		options.EdgeMode = 1;
		options.EdgePolarity = 1;
		options.Maximum = 10;

		CaliperOutcome outcome = CaliperAlgorithm.Run(image, FullImageRegion(image), options);

		Assert.Equal(1, outcome.Status);
		Assert.Single(outcome.Edges);
		Assert.InRange(outcome.Edges[0].Point0.Y, 118.5, 120.5);
		Assert.Equal(1, outcome.Edges[0].Polarity0);
	}

	[Fact]
	public void Run_EdgePair_BuildsPairWithWidth()
	{
		ImageData image = BuildBandImage();
		CaliperOptions options = BaseOptions();
		options.EdgeMode = 2;
		options.EdgePolarity = 2;
		options.Edge1Polarity = 1;
		options.EdgePairWidth = 20;
		options.Maximum = 5;
		options.SortType = 2;

		CaliperOutcome outcome = CaliperAlgorithm.Run(image, FullImageRegion(image), options);

		Assert.Equal(1, outcome.Status);
		Assert.Single(outcome.Edges);
		CaliperEdge pair = outcome.Edges[0];
		Assert.InRange(pair.PairWidth, 9d, 11d);
		Assert.InRange(pair.Point0.Y, 108.5, 110.5);
		Assert.InRange(pair.Point1.Y, 118.5, 120.5);
		Assert.Equal(2, pair.Polarity0);
		Assert.Equal(1, pair.Polarity1);
		Assert.Equal(1, pair.Status);
	}

	[Fact]
	public void Run_EdgePair_OutOfWidthRange_ReportsNg()
	{
		ImageData image = BuildBandImage();
		CaliperOptions options = BaseOptions();
		options.EdgeMode = 2;
		options.EdgePolarity = 2;
		options.Edge1Polarity = 1;
		options.EdgePairWidth = 20;
		options.Maximum = 5;
		options.EdgeWidthLimitEnable = true;
		options.EdgeWidthLimitLow = 20;
		options.EdgeWidthLimitHigh = 30;

		CaliperOutcome outcome = CaliperAlgorithm.Run(image, FullImageRegion(image), options);

		Assert.Equal(0, outcome.Status);
		Assert.Single(outcome.Edges);
		Assert.Equal(0, outcome.Edges[0].Status);
		Assert.Equal(0, outcome.ValidCount);
	}

	[Fact]
	public void Run_SectorRegion_FindsRingEdgesAlongRadius()
	{
		ImageData image = BuildRingImage();
		CaliperOptions options = BaseOptions();
		options.EdgeMode = 1;
		options.EdgePolarity = 3;
		options.Maximum = 10;
		options.SortType = 2;
		CaliperRegion region = CaliperRegion.FromAnnulus(new CaliperAnnulus(128, 128, 40, 90, 10, 20));

		CaliperOutcome outcome = CaliperAlgorithm.Run(image, region, options);

		Assert.Equal(1, outcome.Status);
		Assert.Equal(2, outcome.Edges.Count);
		double first = outcome.Edges[0].Arc0.InnerRadius;
		double second = outcome.Edges[1].Arc0.InnerRadius;
		Assert.InRange(Math.Min(first, second), 59d, 61d);
		Assert.InRange(Math.Max(first, second), 69d, 71d);
		Assert.All(outcome.Edges, edge =>
		{
			Assert.NotNull(edge.Arc0);
			Assert.Equal(128, edge.Arc0.CenterX, 6);
			Assert.Equal(128, edge.Arc0.CenterY, 6);
			Assert.True(edge.Arc0.AngleExtentDegrees > 0, "扇环结果的角跨度必须为正");
		});
		// 检测区域输出为扇环外接矩形。
		Assert.Equal(128, outcome.DetectBox.CenterX, 6);
		Assert.Equal(180, outcome.DetectBox.Width, 6);
	}

	private static CaliperOptions BaseOptions()
	{
		return new CaliperOptions
		{
			ProjectionType = 1,
			EdgePolarity = 3,
			Edge1Polarity = 3,
			ContrastTH = 15,
			HalfKernelSize = 2,
			Maximum = 10,
			SortType = 0,
			ContrastEnable = true,
			ContrastCurve = new CaliperScoreCurve { X0 = 0, XC = 255, Y0 = 0, Y1 = 100 }
		};
	}

	private static CaliperRegion FullImageRegion(ImageData image)
	{
		return CaliperRegion.FromBox(new CaliperBox(image.Width / 2d, image.Height / 2d, image.Width, image.Height, 0d));
	}

	/// <summary>256×256 灰度图：白底 255，行 110..119、列 20..235 为暗带 0。</summary>
	private static ImageData BuildBandImage()
	{
		const int width = 256;
		const int height = 256;
		byte[] buffer = new byte[width * height];
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = 255;
		}
		for (int y = 110; y <= 119; y++)
		{
			int row = y * width;
			for (int x = 20; x <= 235; x++)
			{
				buffer[row + x] = 0;
			}
		}
		return new ImageData(width, height, buffer, "gray8");
	}

	/// <summary>256×256 灰度图：白底 255，中心 (128,128) 半径 60..70 的暗环 0。</summary>
	private static ImageData BuildRingImage()
	{
		const int width = 256;
		const int height = 256;
		byte[] buffer = new byte[width * height];
		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				double dx = x - 128.0;
				double dy = y - 128.0;
				double radius = Math.Sqrt(dx * dx + dy * dy);
				buffer[y * width + x] = radius >= 60 && radius <= 70 ? (byte)0 : (byte)255;
			}
		}
		return new ImageData(width, height, buffer, "gray8");
	}
}
