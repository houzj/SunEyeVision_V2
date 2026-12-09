using System;
using System.Collections.Generic;
using SunEyeVision.Tool.PairLine;
using Xunit;

namespace SunEyeVision.Tool.PairLine.Tests;

public class PairLineGeometryTests
{
	[Fact]
	public void BuildCalipers_SpreadsAlongLongAxis_AtEqualFractions()
	{
		PairLineBox box = new PairLineBox(500, 400, 200, 100, 0);
		List<PairLineCaliper> calipers = PairLineAlgorithm.BuildCalipers(box, 4, 5);

		Assert.Equal(4, calipers.Count);
		Assert.Equal(new double[] { 440, 480, 520, 560 }, calipers.ConvertAll(c => Math.Round(c.CenterX, 6)).ToArray());
		Assert.All(calipers, caliper =>
		{
			Assert.Equal(400, caliper.CenterY, 6);
			Assert.Equal(0, caliper.AngleDegrees, 6);
			Assert.Equal(100, caliper.SearchLength, 6);
			Assert.Equal(5, caliper.ProjectionLength, 6);
		});
	}

	[Fact]
	public void BuildCalipers_UsesHeightAxisAngle_WhenTallerThanWide()
	{
		PairLineBox box = new PairLineBox(300, 500, 100, 200, 10);
		List<PairLineCaliper> calipers = PairLineAlgorithm.BuildCalipers(box, 2, 5);

		Assert.Equal(2, calipers.Count);
		Assert.All(calipers, caliper => Assert.Equal(100, caliper.AngleDegrees, 6));
	}

	[Fact]
	public void BuildCalipers_RejectsInvalidCount()
	{
		PairLineBox box = new PairLineBox(10, 10, 10, 10, 0);
		Assert.Throws<InvalidOperationException>(() => PairLineAlgorithm.BuildCalipers(box, 1, 5));
	}

	[Fact]
	public void SelectPair_HonoursPolarityAndOrdering()
	{
		List<PairLineAlgorithm.Edge> edges = new List<PairLineAlgorithm.Edge>
		{
			Edge(-10, 5),
			Edge(0, 3),
			Edge(15, -7)
		};

		Assert.True(PairLineAlgorithm.SelectPair(edges, 1, 2, 1, 10, out int widestFirst, out int widestSecond));
		Assert.Equal(0, widestFirst);
		Assert.Equal(2, widestSecond);

		Assert.True(PairLineAlgorithm.SelectPair(edges, 1, 2, 2, 10, out int narrowFirst, out int narrowSecond));
		Assert.Equal(1, narrowFirst);
		Assert.Equal(2, narrowSecond);

		Assert.True(PairLineAlgorithm.SelectPair(edges, 1, 2, 3, 10, out int strongFirst, out int strongSecond));
		Assert.Equal(0, strongFirst);
		Assert.Equal(2, strongSecond);

		Assert.True(PairLineAlgorithm.SelectPair(edges, 1, 2, 5, 10, out int firstPair, out _));
		Assert.Equal(0, firstPair);

		Assert.True(PairLineAlgorithm.SelectPair(edges, 1, 2, 6, 10, out _, out int lastSecond));
		Assert.Equal(2, lastSecond);

		Assert.True(PairLineAlgorithm.SelectPair(edges, 1, 2, 7, 12, out int nearestFirst, out _));
		Assert.Equal(1, nearestFirst);

		Assert.True(PairLineAlgorithm.SelectPair(edges, 1, 2, 8, 12, out int farthestFirst, out _));
		Assert.Equal(0, farthestFirst);
	}

	[Fact]
	public void SelectPair_RejectsSamePolarityWithoutOppositeEdge()
	{
		List<PairLineAlgorithm.Edge> edges = new List<PairLineAlgorithm.Edge>
		{
			Edge(-10, 5),
			Edge(0, 7)
		};
		Assert.False(PairLineAlgorithm.SelectPair(edges, 1, 1, 1, 10, out _, out _));
	}

	[Fact]
	public void SelectPair_RejectsInvalidEdgeType()
	{
		List<PairLineAlgorithm.Edge> edges = new List<PairLineAlgorithm.Edge>
		{
			Edge(-10, 5),
			Edge(0, -7)
		};
		Assert.Throws<InvalidOperationException>(() => PairLineAlgorithm.SelectPair(edges, 1, 2, 99, 10, out _, out _));
	}

	[Fact]
	public void Judge_AppliesWidthAngleAndParallelismLimits()
	{
		PairLineOutcome outcome = new PairLineOutcome
		{
			LineWidth = 20,
			Line0 = new PairLineLine(0, 0, 100, 0, 0),
			Line1 = new PairLineLine(0, 20, 100, 20, 0)
		};

		PairLineOptions options = new PairLineOptions { AngleTol = 2 };
		Assert.True(PairLineAlgorithm.Judge(options, outcome));

		options.LineWidthLimitEnable = true;
		options.LineWidthLimitLow = 25;
		options.LineWidthLimitHigh = 30;
		Assert.False(PairLineAlgorithm.Judge(options, outcome));

		options.LineWidthLimitLow = 10;
		options.LineWidthLimitHigh = 30;
		options.Angle0LimitEnable = true;
		options.Angle0LimitLow = 10;
		options.Angle0LimitHigh = 20;
		Assert.False(PairLineAlgorithm.Judge(options, outcome));

		options.Angle0LimitLow = -10;
		options.Angle0LimitHigh = 10;
		options.AngleTol = 0;
		outcome.Line1 = new PairLineLine(0, 20, 100, 25, 5);
		Assert.False(PairLineAlgorithm.Judge(options, outcome));
	}

	[Theory]
	[InlineData(0, 0)]
	[InlineData(180, 180)]
	[InlineData(-180, 180)]
	[InlineData(270, -90)]
	[InlineData(-270, 90)]
	public void NormalizeAngle_ClampsToHalfOpenTurn(double input, double expected)
	{
		Assert.Equal(expected, PairLineAlgorithm.NormalizeAngle(input), 6);
	}

	[Fact]
	public void ExtendToBoxExtent_ClipsLineToBoxLength()
	{
		// 水平检测区 200x100，拟合直线只覆盖中间 40px；延伸后应覆盖检测区两端。
		PairLineAlgorithm.FitResult fit = new PairLineAlgorithm.FitResult(80, 50, 120, 50, 0, 0);
		PairLineBox box = new PairLineBox(100, 50, 200, 100, 0);
		PairLineLine line = PairLineAlgorithm.ExtendToBoxExtent(fit, box, 400, 200);

		Assert.Equal(0, line.StartX, 6);
		Assert.Equal(200, line.EndX, 6);
		Assert.Equal(50, line.StartY, 6);
	}

	private static PairLineAlgorithm.Edge Edge(double offset, double amplitude)
	{
		return new PairLineAlgorithm.Edge(offset, amplitude, new PairLinePoint(0, 0));
	}
}
