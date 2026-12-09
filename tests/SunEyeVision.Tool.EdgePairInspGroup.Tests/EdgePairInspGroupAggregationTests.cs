using System.Linq;
using SunEyeVision.Tool.EdgePairInspGroup;
using CircleEdgePairInspTypes = SunEyeVision.Tool.CircleEdgePairInsp;
using LineEdgePairInspTypes = SunEyeVision.Tool.LineEdgePairInsp;
using Xunit;

namespace SunEyeVision.Tool.EdgePairInspGroup.Tests;

/// <summary>
/// 子项结果折算与合并（纯逻辑，不跑 HALCON）。
/// 合并口径见 EdgePairInspGroupAggregator 注释；中点输出受组级 MidPointEnable 控制
/// （Algorithm.xml:1-6 默认 False）。
/// </summary>
public class EdgePairInspGroupAggregationTests
{
	private static LineEdgePairInspTypes.PairHit Pair(bool has0, bool has1)
	{
		return new LineEdgePairInspTypes.PairHit
		{
			Has0 = has0,
			X0 = 10,
			Y0 = 20,
			Has1 = has1,
			X1 = 30,
			Y1 = 40
		};
	}

	[Fact]
	public void FromLine_MidPointDisabled_ProducesNoMiddlePoints()
	{
		var result = new LineEdgePairInspTypes.LineEdgePairInspResultData
		{
			StandardLine = new LineEdgePairInspTypes.LineSegment(0, 0, 100, 0)
		};
		result.Pairs.Add(Pair(true, true));
		result.Edge0Status.Add(1);
		result.Edge1Status.Add(1);
		result.Calipers.Add(new LineEdgePairInspTypes.CaliperPlacement(20, 20, 0, 10, 30));

		EdgePairInspGroupItemOutcome outcome = EdgePairInspGroupAggregator.FromLine(
			new EdgePairInspGroupSubItemRef("AAAAAAA1", EdgePairInspGroupTemplate.LinePairIns), result, false);

		Assert.Single(outcome.Edges);
		Assert.Empty(outcome.MiddlePoints);
		Assert.NotNull(outcome.Line);
		Assert.Equal("AAAAAAA1_LinePairIns", outcome.Name);
	}

	[Fact]
	public void FromLine_MidPointEnabled_ProducesMidpointOfTwoEdges()
	{
		var result = new LineEdgePairInspTypes.LineEdgePairInspResultData
		{
			StandardLine = new LineEdgePairInspTypes.LineSegment(0, 0, 100, 0)
		};
		result.Pairs.Add(Pair(true, true));
		result.Edge0Status.Add(1);
		result.Edge1Status.Add(1);
		result.Calipers.Add(new LineEdgePairInspTypes.CaliperPlacement(20, 20, 0, 10, 30));

		EdgePairInspGroupItemOutcome outcome = EdgePairInspGroupAggregator.FromLine(
			new EdgePairInspGroupSubItemRef("AAAAAAA1", EdgePairInspGroupTemplate.LinePairIns), result, true);

		GroupMiddlePoint middle = outcome.MiddlePoints.Single();
		Assert.Equal(20d, middle.X);   // (10+30)/2
		Assert.Equal(30d, middle.Y);   // (20+40)/2
		Assert.Equal(1, middle.Status);
	}

	[Fact]
	public void FromLine_MissingEdge_FallsBackToCaliperCenter()
	{
		var result = new LineEdgePairInspTypes.LineEdgePairInspResultData
		{
			StandardLine = new LineEdgePairInspTypes.LineSegment(0, 0, 100, 0)
		};
		result.Pairs.Add(Pair(false, false));
		result.Edge0Status.Add(1);
		result.Edge1Status.Add(1);
		result.Calipers.Add(new LineEdgePairInspTypes.CaliperPlacement(77, 88, 0, 10, 30));

		EdgePairInspGroupItemOutcome outcome = EdgePairInspGroupAggregator.FromLine(
			new EdgePairInspGroupSubItemRef("AAAAAAA1", EdgePairInspGroupTemplate.LinePairIns), result, true);

		GroupPairEdge edge = outcome.Edges.Single();
		Assert.False(edge.Has0);
		Assert.Equal(77d, edge.X0);
		Assert.Equal(88d, edge.Y0);
		Assert.Equal(77d, edge.X1);
		Assert.Equal(0, outcome.MiddlePoints.Single().Status);
	}

	[Fact]
	public void FromCircle_MapsStatisticsCirclesAndAnnuli()
	{
		var result = new CircleEdgePairInspTypes.CircleEdgePairInspResultData();
		result.Flaws.Add(new CircleEdgePairInspTypes.DefectRun
		{
			CaliperStart = 4,
			CaliperEnd = 6,
			DefectType = 6,
			CenterX = 1,
			CenterY = 2,
			Width = 3,
			Height = 4,
			AngleDeg = 5,
			Length = 6,
			Area = 7
		});
		result.Pairs.Add(new CircleEdgePairInspTypes.PairHit
		{
			Has0 = true,
			X0 = 1,
			Y0 = 2,
			Has1 = true,
			X1 = 3,
			Y1 = 4
		});
		result.Edge0Status.Add(1);
		result.Edge1Status.Add(1);
		result.Calipers.Add(new CircleEdgePairInspTypes.CaliperPlacement(5, 6, 0, 3, 4, 30));
		result.CaliperStatus.Add(1);
		result.StandardCircles.Add(new CircleEdgePairInspTypes.FittedCircle(160, 120, 80));
		result.StandardAnnuli.Add(new CircleEdgePairInspTypes.AnnulusBox(160, 120, 70, 90, 0, 90));
		result.Statistics = new CircleEdgePairInspTypes.WidthStatistics
		{
			HasData = true,
			MinWidth = 11,
			MaxWidth = 22,
			AverageWidth = 16.5,
			ApproximateArea = 33
		};

		EdgePairInspGroupItemOutcome outcome = EdgePairInspGroupAggregator.FromCircle(
			new EdgePairInspGroupSubItemRef("BBBBBBB2", EdgePairInspGroupTemplate.CirclePairIns), result, true);

		Assert.Equal("BBBBBBB2_CirclePairIns", outcome.Name);
		Assert.Single(outcome.Defects);
		Assert.Single(outcome.Circles);
		Assert.Equal(80d, outcome.Circles.Single().Radius);
		Assert.Single(outcome.Annuli);
		GroupMiddlePoint middle = outcome.MiddlePoints.Single();
		Assert.Equal(2d, middle.X);   // (1+3)/2
		Assert.Equal(3d, middle.Y);   // (2+4)/2
		Assert.NotNull(outcome.Statistics);
		Assert.Equal(22d, outcome.Statistics.Value.MaxWidth);
		Assert.Equal(16.5, outcome.Statistics.Value.AverageWidth);
	}

	[Fact]
	public void Merge_TwoSubItems_ConcatenatesInListOrder()
	{
		var line = new LineEdgePairInspTypes.LineEdgePairInspResultData
		{
			StandardLine = new LineEdgePairInspTypes.LineSegment(0, 0, 100, 0)
		};
		line.Pairs.Add(Pair(true, true));
		line.Edge0Status.Add(1);
		line.Edge1Status.Add(1);
		line.Calipers.Add(new LineEdgePairInspTypes.CaliperPlacement(20, 20, 0, 10, 30));
		line.Statistics = new LineEdgePairInspTypes.WidthStatistics { HasData = true, MinWidth = 5, MaxWidth = 9 };

		var circle = new CircleEdgePairInspTypes.CircleEdgePairInspResultData();
		circle.Pairs.Add(new CircleEdgePairInspTypes.PairHit { Has0 = true, Has1 = true, X0 = 1, Y0 = 2, X1 = 3, Y1 = 4 });
		circle.Edge0Status.Add(1);
		circle.Edge1Status.Add(1);
		circle.Calipers.Add(new CircleEdgePairInspTypes.CaliperPlacement(5, 6, 0, 3, 4, 0));
		circle.CaliperStatus.Add(1);
		circle.StandardCircles.Add(new CircleEdgePairInspTypes.FittedCircle(160, 120, 80));
		circle.Statistics = new CircleEdgePairInspTypes.WidthStatistics { HasData = true, MinWidth = 1, MaxWidth = 2 };

		EdgePairInspGroupAggregate aggregate = EdgePairInspGroupAggregator.Merge(new[]
		{
			EdgePairInspGroupAggregator.FromLine(
				new EdgePairInspGroupSubItemRef("AAAAAAA1", EdgePairInspGroupTemplate.LinePairIns), line, false),
			EdgePairInspGroupAggregator.FromCircle(
				new EdgePairInspGroupSubItemRef("BBBBBBB2", EdgePairInspGroupTemplate.CirclePairIns), circle, false)
		});

		Assert.Equal(2, aggregate.Items.Count);
		Assert.Equal(2, aggregate.Edges.Count);
		Assert.Equal(2, aggregate.CaliperPoints.Count);
		Assert.Empty(aggregate.MiddlePoints);
		Assert.Single(aggregate.Circles);
		Assert.Single(aggregate.Lines);
		// 缺陷综合信息按子项各一条，顺序同列表。
		Assert.Equal(2, aggregate.Statistics.Count);
		Assert.Equal(5d, aggregate.Statistics[0].MinWidth);
		Assert.Equal(1d, aggregate.Statistics[1].MinWidth);
	}
}
