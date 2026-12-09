using System.Collections.Generic;
using SunEyeVision.Tool.MultiLineFind;
using Xunit;

namespace SunEyeVision.Tool.MultiLineFind.Tests;

public class MultiLineFindLogicTests
{
	[Fact]
	public void AngleDifference_HandlesWrapAround()
	{
		Assert.Equal(0, MultiLineFindAlgorithm.AngleDifference(0, 180), 6);
		Assert.Equal(10, MultiLineFindAlgorithm.AngleDifference(-5, 5), 6);
		Assert.Equal(80, MultiLineFindAlgorithm.AngleDifference(10, 90), 6);
	}

	[Fact]
	public void NormalizeLineAngle_KeepsHalfOpenRange()
	{
		Assert.Equal(0, MultiLineFindAlgorithm.NormalizeLineAngle(180), 6);
		Assert.Equal(-90, MultiLineFindAlgorithm.NormalizeLineAngle(90), 6);
		Assert.Equal(-45, MultiLineFindAlgorithm.NormalizeLineAngle(135), 6);
		Assert.Equal(45, MultiLineFindAlgorithm.NormalizeLineAngle(-135), 6);
	}

	[Fact]
	public void GroupSegments_MergesCollinearAndSeparatesPerpendicular()
	{
		MultiLineFindOptions options = new MultiLineFindOptions
		{
			LineRotationTolerance = 10,
			EdgeDistTolerance = 5,
			EdgePolarity = 1
		};
		List<MultiLineFindAlgorithm.Segment> segments = new List<MultiLineFindAlgorithm.Segment>
		{
			Segment(10, 10, 60, 10, 1),
			Segment(70, 12, 120, 12, 1),
			Segment(50, 30, 50, 90, 1)
		};

		List<MultiLineFindAlgorithm.Group> groups = MultiLineFindAlgorithm.GroupSegments(segments, options);

		Assert.Equal(2, groups.Count);
		Assert.Single(groups[0].Segments);
		Assert.Equal(2, groups[1].Segments.Count);
	}

	[Fact]
	public void GroupSegments_RespectsEitherPolarity()
	{
		MultiLineFindOptions options = new MultiLineFindOptions
		{
			LineRotationTolerance = 10,
			EdgeDistTolerance = 5,
			EdgePolarity = 4
		};
		List<MultiLineFindAlgorithm.Segment> segments = new List<MultiLineFindAlgorithm.Segment>
		{
			Segment(10, 10, 60, 10, 1),
			Segment(70, 10, 120, 10, 2)
		};

		List<MultiLineFindAlgorithm.Group> groups = MultiLineFindAlgorithm.GroupSegments(segments, options);
		Assert.Equal(2, groups.Count);
	}

	[Fact]
	public void SortLines_ByInliersAndRho()
	{
		List<MultiLineFindLine> lines = new List<MultiLineFindLine>
		{
			new MultiLineFindLine { InliersNum = 5, Rho = 30 },
			new MultiLineFindLine { InliersNum = 20, Rho = 10 },
			new MultiLineFindLine { InliersNum = 8, Rho = 20 }
		};

		MultiLineFindAlgorithm.SortLines(lines, 1);
		Assert.Equal(20, lines[0].InliersNum);

		MultiLineFindAlgorithm.SortLines(lines, 2);
		Assert.Equal(10, lines[0].Rho);
		Assert.Equal(30, lines[2].Rho);

		MultiLineFindAlgorithm.SortLines(lines, 3);
		Assert.Equal(30, lines[0].Rho);
	}

	[Fact]
	public void SortLines_RejectsUnknownSortType()
	{
		Assert.Throws<System.InvalidOperationException>(() =>
			MultiLineFindAlgorithm.SortLines(new List<MultiLineFindLine>(), 99));
	}

	[Fact]
	public void Judge_AppliesLineAndEdgeCountLimits()
	{
		MultiLineFindOutcome outcome = new MultiLineFindOutcome();
		outcome.Lines.Add(new MultiLineFindLine { InliersNum = 10 });
		for (int i = 0; i < 3; i++)
		{
			outcome.Edges.Add(new MultiLineFindEdge());
		}

		MultiLineFindAlgorithm.Judge(new MultiLineFindOptions(), outcome);
		Assert.Equal(1, outcome.Status);

		MultiLineFindOptions options = new MultiLineFindOptions
		{
			LineNumLimitEnable = true,
			LineNumLimitLow = 2,
			LineNumLimitHigh = 5
		};
		MultiLineFindAlgorithm.Judge(options, outcome);
		Assert.Equal(0, outcome.Status);

		options = new MultiLineFindOptions
		{
			EdgePointsNumLimitEnable = true,
			EdgePointsNumLimitLow = 4,
			EdgePointsNumLimitHigh = 10
		};
		MultiLineFindAlgorithm.Judge(options, outcome);
		Assert.Equal(0, outcome.Status);
	}

	[Fact]
	public void Judge_RequiresAtLeastOneLine()
	{
		MultiLineFindOutcome outcome = new MultiLineFindOutcome();
		MultiLineFindAlgorithm.Judge(new MultiLineFindOptions(), outcome);
		Assert.Equal(0, outcome.Status);
	}

	[Fact]
	public void IsInAnyPolygon_HandlesInsideAndOutside()
	{
		List<(float[] Xs, float[] Ys)> areas = new List<(float[] Xs, float[] Ys)>
		{
			(new[] { 10f, 30f, 30f, 10f }, new[] { 10f, 10f, 30f, 30f })
		};

		Assert.True(MultiLineFindAlgorithm.IsInAnyPolygon(20, 20, areas));
		Assert.False(MultiLineFindAlgorithm.IsInAnyPolygon(5, 5, areas));
	}

	private static MultiLineFindAlgorithm.Segment Segment(double startX, double startY, double endX, double endY, int polarity)
	{
		double middleX = (startX + endX) / 2d;
		double middleY = (startY + endY) / 2d;
		double angle = MultiLineFindAlgorithm.NormalizeLineAngle(System.Math.Atan2(endY - startY, endX - startX) * 180d / System.Math.PI);
		double radians = angle * System.Math.PI / 180d;
		return new MultiLineFindAlgorithm.Segment
		{
			StartX = startX,
			StartY = startY,
			EndX = endX,
			EndY = endY,
			MiddleX = middleX,
			MiddleY = middleY,
			AngleDegrees = angle,
			NormalX = -System.Math.Sin(radians),
			NormalY = System.Math.Cos(radians),
			Length = System.Math.Sqrt((endX - startX) * (endX - startX) + (endY - startY) * (endY - startY)),
			Polarity = polarity
		};
	}
}
