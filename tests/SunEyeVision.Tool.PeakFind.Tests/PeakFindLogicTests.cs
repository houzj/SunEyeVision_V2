using System.Collections.Generic;
using SunEyeVision.Tool.PeakFind;
using Xunit;

namespace SunEyeVision.Tool.PeakFind.Tests;

public class PeakFindLogicTests
{
	[Fact]
	public void Judge_PicksStrongestValidEdge()
	{
		PeakFindOptions options = new PeakFindOptions
		{
			EdgePointXLimitEnable = false,
			EdgePointYLimitEnable = false
		};
		PeakFindOutcome outcome = new PeakFindOutcome();
		outcome.Edges.Add(new PeakFindEdge { X = 10, Y = 10, Score = 40 });
		outcome.Edges.Add(new PeakFindEdge { X = 20, Y = 20, Score = 90 });
		outcome.Edges.Add(new PeakFindEdge { X = 30, Y = 30, Score = 60 });

		PeakFindAlgorithm.Judge(options, outcome);

		Assert.Equal(1, outcome.Status);
		Assert.Equal(1, outcome.PeakIndex);
		Assert.All(outcome.Edges, edge => Assert.Equal(1, edge.Status));
	}

	[Fact]
	public void Judge_MarksCoordinateOutOfRangeEdgesAndIgnoresThemForPeak()
	{
		PeakFindOptions options = new PeakFindOptions
		{
			EdgePointXLimitEnable = true,
			EdgePointXLimitLow = 0,
			EdgePointXLimitHigh = 25
		};
		PeakFindOutcome outcome = new PeakFindOutcome();
		outcome.Edges.Add(new PeakFindEdge { X = 10, Y = 10, Score = 40 });
		outcome.Edges.Add(new PeakFindEdge { X = 80, Y = 20, Score = 90 });

		PeakFindAlgorithm.Judge(options, outcome);

		Assert.Equal(1, outcome.Status);
		Assert.Equal(0, outcome.Edges[1].Status);
		Assert.Equal(0, outcome.PeakIndex);
	}

	[Fact]
	public void Judge_AppliesNumLimitRange()
	{
		PeakFindOptions options = new PeakFindOptions
		{
			NumLimitEnable = true,
			NumLimitLow = 2,
			NumLimitHigh = 3
		};
		PeakFindOutcome outcome = new PeakFindOutcome();
		outcome.Edges.Add(new PeakFindEdge { X = 10, Y = 10, Score = 40 });

		PeakFindAlgorithm.Judge(options, outcome);
		Assert.Equal(0, outcome.Status);
		Assert.Equal(-1, outcome.PeakIndex);

		outcome.Edges.Add(new PeakFindEdge { X = 20, Y = 20, Score = 50 });
		PeakFindAlgorithm.Judge(options, outcome);
		Assert.Equal(1, outcome.Status);
		Assert.Equal(1, outcome.PeakIndex);
	}

	[Fact]
	public void Judge_RejectsEmptyEdgeList()
	{
		PeakFindOutcome outcome = new PeakFindOutcome();
		PeakFindAlgorithm.Judge(new PeakFindOptions(), outcome);

		Assert.Equal(0, outcome.Status);
		Assert.Equal(-1, outcome.PeakIndex);
	}

	[Fact]
	public void IsInAnyPolygon_HandlesInsideAndOutside()
	{
		List<(float[] Xs, float[] Ys)> areas = new List<(float[] Xs, float[] Ys)>
		{
			(new[] { 10f, 30f, 30f, 10f }, new[] { 10f, 10f, 30f, 30f })
		};

		Assert.True(PeakFindAlgorithm.IsInAnyPolygon(20, 20, areas));
		Assert.False(PeakFindAlgorithm.IsInAnyPolygon(5, 5, areas));
		Assert.False(PeakFindAlgorithm.IsInAnyPolygon(20, 5, areas));
	}

	[Fact]
	public void ScanAngle_IsPerpendicularToWidthAxis()
	{
		PeakFindBox box = new PeakFindBox(100, 200, 50, 80, 15);
		Assert.Equal(105, box.ScanAngleDegrees, 6);
	}
}
