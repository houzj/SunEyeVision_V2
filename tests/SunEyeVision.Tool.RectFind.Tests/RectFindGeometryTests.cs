using System;
using System.Collections.Generic;
using SunEyeVision.Tool.RectFind;
using Xunit;

namespace SunEyeVision.Tool.RectFind.Tests;

public class RectFindGeometryTests
{
	[Fact]
	public void BuildCalipers_UpSide_SpreadsAlongWidth_AtEqualFractions()
	{
		RectFindBox box = new RectFindBox(100, 100, 200, 100, 0);
		List<RectFindCaliper> calipers = RectFindAlgorithm.BuildCalipers(box, RectFindSide.Up, 3, 5);

		Assert.Equal(3, calipers.Count);
		Assert.Equal(new double[] { 50, 100, 150 }, calipers.ConvertAll(c => Math.Round(c.CenterX, 6)).ToArray());
		Assert.All(calipers, caliper =>
		{
			Assert.Equal(50, caliper.CenterY, 6);
			Assert.Equal(0, caliper.EdgeAngle, 6);
			Assert.Equal(-90, caliper.SearchAngle, 6);
			Assert.Equal(100, caliper.SearchLength, 6);
			Assert.Equal(5, caliper.ProjectionLength, 6);
		});
	}

	[Fact]
	public void BuildCalipers_LeftSide_SpreadsAlongHeight_PerpendicularToWidthAxes()
	{
		RectFindBox box = new RectFindBox(100, 100, 200, 100, 0);
		List<RectFindCaliper> calipers = RectFindAlgorithm.BuildCalipers(box, RectFindSide.Left, 3, 5);

		Assert.Equal(3, calipers.Count);
		Assert.All(calipers, caliper => Assert.Equal(0, caliper.CenterX, 6));
		Assert.Equal(new double[] { 75, 100, 125 }, calipers.ConvertAll(c => Math.Round(c.CenterY, 6)).ToArray());
		Assert.All(calipers, caliper =>
		{
			Assert.Equal(90, caliper.EdgeAngle, 6);
			Assert.Equal(180, Math.Abs(caliper.SearchAngle), 6);
		});
	}

	[Fact]
	public void BuildCalipers_RejectsInvalidCount()
	{
		RectFindBox box = new RectFindBox(100, 100, 10, 10, 0);
		Assert.Throws<InvalidOperationException>(() => RectFindAlgorithm.BuildCalipers(box, RectFindSide.Up, 1, 5));
	}

	[Fact]
	public void TryBuildRect_AssemblesAxisAlignedRectangleFromFourLines()
	{
		RectFindAlgorithm.Candidate up = Candidate(0, 50, 200, 50, 0);
		RectFindAlgorithm.Candidate down = Candidate(0, 150, 200, 150, 0);
		RectFindAlgorithm.Candidate left = Candidate(0, 0, 0, 200, 90);
		RectFindAlgorithm.Candidate right = Candidate(200, 0, 200, 200, 90);

		Assert.True(RectFindAlgorithm.TryBuildRect(up, down, left, right, out RectFindAlgorithm.RectCandidate rect));
		Assert.Equal(100, rect.CenterX, 6);
		Assert.Equal(100, rect.CenterY, 6);
		Assert.Equal(200, rect.Width, 6);
		Assert.Equal(100, rect.Height, 6);
		Assert.Equal(0, rect.AngleDegrees, 6);
	}

	[Fact]
	public void TryBuildRect_ReturnsFalseWhenLinesAreParallel()
	{
		RectFindAlgorithm.Candidate up = Candidate(0, 50, 200, 50, 0);
		RectFindAlgorithm.Candidate down = Candidate(0, 150, 200, 150, 0);
		RectFindAlgorithm.Candidate left = Candidate(0, 50, 200, 50, 0);
		RectFindAlgorithm.Candidate right = Candidate(0, 60, 200, 60, 0);

		Assert.False(RectFindAlgorithm.TryBuildRect(up, down, left, right, out _));
	}

	[Fact]
	public void IsBetter_SelectsWidestNarrowestAndIdealSize()
	{
		RectFindAlgorithm.RectCandidate wide = BuildRect(200, 100);
		RectFindAlgorithm.RectCandidate narrow = BuildRect(100, 100);

		Assert.True(RectFindAlgorithm.IsBetter(new RectFindOptions { EdgeType = 1 }, wide, narrow));
		Assert.False(RectFindAlgorithm.IsBetter(new RectFindOptions { EdgeType = 1 }, narrow, wide));
		Assert.True(RectFindAlgorithm.IsBetter(new RectFindOptions { EdgeType = 2 }, narrow, wide));
		Assert.True(RectFindAlgorithm.IsBetter(new RectFindOptions { EdgeType = 7, IdeaWidth = 100, IdeaHeight = 100 }, narrow, wide));
		Assert.False(RectFindAlgorithm.IsBetter(new RectFindOptions { EdgeType = 7, IdeaWidth = 200, IdeaHeight = 100 }, narrow, wide));
		Assert.Throws<InvalidOperationException>(() =>
			RectFindAlgorithm.IsBetter(new RectFindOptions { EdgeType = 99 }, wide, narrow));
	}

	[Theory]
	[InlineData(0, 0)]
	[InlineData(90, 90)]
	[InlineData(-90, 90)]
	[InlineData(91, -89)]
	[InlineData(-91, 89)]
	[InlineData(270, 90)]
	public void NormalizeRightAngle_ClampsToHalfTurn(double input, double expected)
	{
		Assert.Equal(expected, RectFindAlgorithm.NormalizeRightAngle(input), 6);
	}

	[Fact]
	public void Judge_AppliesRectangleLimits()
	{
		RectFindOptions options = new RectFindOptions
		{
			AngleLimitEnable = true,
			AngleLimitLow = -10,
			AngleLimitHigh = 10,
			CenterXLimitEnable = true,
			CenterXLimitLow = 90,
			CenterXLimitHigh = 110,
			RectWidthLimitEnable = true,
			RectWidthLimitLow = 150,
			RectWidthLimitHigh = 250
		};

		Assert.True(RectFindAlgorithm.Judge(options, new RectFindBox(100, 100, 200, 100, 5)));
		Assert.False(RectFindAlgorithm.Judge(options, new RectFindBox(100, 100, 200, 100, 20)));
		Assert.False(RectFindAlgorithm.Judge(options, new RectFindBox(100, 100, 100, 100, 5)));
		Assert.False(RectFindAlgorithm.Judge(options, new RectFindBox(120, 100, 200, 100, 5)));
	}

	private static RectFindAlgorithm.Candidate Candidate(double x1, double y1, double x2, double y2, double angle)
	{
		List<RectFindPoint> points = new List<RectFindPoint>
		{
			new RectFindPoint(x1, y1),
			new RectFindPoint(x2, y2)
		};
		return new RectFindAlgorithm.Candidate(new RectFindLine(x1, y1, x2, y2, angle), points, 10);
	}

	private static RectFindAlgorithm.RectCandidate BuildRect(double width, double height)
	{
		RectFindAlgorithm.Candidate up = Candidate(0, 0, width, 0, 0);
		RectFindAlgorithm.Candidate down = Candidate(0, height, width, height, 0);
		RectFindAlgorithm.Candidate left = Candidate(0, 0, 0, height, 90);
		RectFindAlgorithm.Candidate right = Candidate(width, 0, width, height, 90);
		Assert.True(RectFindAlgorithm.TryBuildRect(up, down, left, right, out RectFindAlgorithm.RectCandidate rect));
		return rect;
	}
}
