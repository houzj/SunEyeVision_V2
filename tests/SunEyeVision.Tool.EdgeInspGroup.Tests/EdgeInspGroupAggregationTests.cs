using System.Linq;
using SunEyeVision.Tool.EdgeInspGroup;
using CircleEdgeInspTypes = SunEyeVision.Tool.CircleEdgeInsp;
using LineEdgeInspTypes = SunEyeVision.Tool.LineEdgeInsp;
using Xunit;

namespace SunEyeVision.Tool.EdgeInspGroup.Tests;

/// <summary>
/// 子项结果折算与合并（纯逻辑，不跑 HALCON）。
/// 合并口径见 EdgeInspGroupAggregator 注释：按列表顺序拼接、标准形状按子项类型归集。
/// </summary>
public class EdgeInspGroupAggregationTests
{
	private static EdgeInspGroupItemOutcome LineOutcome(string name, int defects, int edges, int calipers)
	{
		var outcome = new EdgeInspGroupItemOutcome { Template = EdgeInspGroupTemplate.LineEdgeIns, Name = name };
		for (int index = 0; index < defects; index++)
		{
			outcome.Defects.Add(new GroupDefect(100 + index, 200 + index, 30, 40, 5, 12.5, 600,
				index, index + 2, 6));
		}
		for (int index = 0; index < edges; index++)
		{
			outcome.EdgePoints.Add(new GroupEdgePoint(10 * index, 20 * index, 1));
		}
		for (int index = 0; index < calipers; index++)
		{
			outcome.CaliperPoints.Add(new GroupCaliperPoint(5 * index, 6 * index, 1));
		}
		outcome.Line = new GroupLine(0, 0, 320, 0, 0);
		return outcome;
	}

	private static EdgeInspGroupItemOutcome CircleOutcome(string name, int defects, int edges, int calipers)
	{
		var outcome = new EdgeInspGroupItemOutcome { Template = EdgeInspGroupTemplate.CircleEdgeIns, Name = name };
		for (int index = 0; index < defects; index++)
		{
			outcome.Defects.Add(new GroupDefect(300 + index, 400 + index, 10, 10, 0, 3, 100,
				index, index + 1, 8));
		}
		for (int index = 0; index < edges; index++)
		{
			outcome.EdgePoints.Add(new GroupEdgePoint(50 * index, 60 * index, 1));
		}
		for (int index = 0; index < calipers; index++)
		{
			outcome.CaliperPoints.Add(new GroupCaliperPoint(7 * index, 8 * index, 1));
		}
		outcome.Circle = new GroupCircle(160, 120, 80);
		outcome.Annulus = new GroupAnnulus(160, 120, 70, 90, 0, 180);
		return outcome;
	}

	[Fact]
	public void Merge_TwoSubItems_ConcatenatesInListOrder()
	{
		EdgeInspGroupAggregate aggregate = EdgeInspGroupAggregator.Merge(new[]
		{
			LineOutcome("AAAAAAA1_LineEdgeIns", defects: 2, edges: 3, calipers: 2),
			CircleOutcome("BBBBBBB2_CircleEdgeIns", defects: 1, edges: 2, calipers: 1)
		});

		Assert.Equal(2, aggregate.Items.Count);
		Assert.Equal(3, aggregate.Defects.Count);
		// 顺序：先直线子项的 2 条，再圆弧子项的 1 条。
		Assert.Equal(100d, aggregate.Defects[0].CenterX);
		Assert.Equal(101d, aggregate.Defects[1].CenterX);
		Assert.Equal(300d, aggregate.Defects[2].CenterX);
		Assert.Equal(5, aggregate.EdgePoints.Count);
		Assert.Equal(3, aggregate.CaliperPoints.Count);
		Assert.Single(aggregate.Circles);
		Assert.Single(aggregate.Annuli);
		Assert.Single(aggregate.Lines);
	}

	[Fact]
	public void Merge_OnlyLineSubItem_HasNoStandardCircle()
	{
		EdgeInspGroupAggregate aggregate = EdgeInspGroupAggregator.Merge(new[]
		{
			LineOutcome("AAAAAAA1_LineEdgeIns", defects: 0, edges: 4, calipers: 4)
		});

		Assert.Empty(aggregate.Defects);
		Assert.Empty(aggregate.Circles);
		Assert.Empty(aggregate.Annuli);
		Assert.Single(aggregate.Lines);
		Assert.Equal(4, aggregate.EdgePoints.Count);
	}

	[Fact]
	public void FromLine_MapsDefectsEdgesCalipersAndStandardLine()
	{
		var result = new LineEdgeInspTypes.LineEdgeInspResultData
		{
			StandardLine = new LineEdgeInspTypes.LineSegment(1, 2, 30, 40),
			StandardLineAngle = 45.5
		};
		result.Flaws.Add(new LineEdgeInspTypes.DefectRun
		{
			CaliperStart = 3,
			CaliperEnd = 7,
			DefectType = 9,
			CenterX = 11,
			CenterY = 12,
			Width = 13,
			Height = 14,
			AngleDeg = 15,
			Length = 16,
			Area = 17
		});
		result.Edges.Add(new LineEdgeInspTypes.EdgeHit(2, 21, 22, 0.5, 99, true));
		result.EdgeStatus.Add(1);
		result.Calipers.Add(new LineEdgeInspTypes.CaliperPlacement(31, 32, 0, 10, 20));
		result.CaliperStatus.Add(0);

		EdgeInspGroupItemOutcome outcome = EdgeInspGroupAggregator.FromLine(
			new EdgeInspGroupSubItemRef("AAAAAAA1", EdgeInspGroupTemplate.LineEdgeIns), result);

		Assert.Equal("AAAAAAA1_LineEdgeIns", outcome.Name);
		Assert.Equal(EdgeInspGroupTemplate.LineEdgeIns, outcome.Template);
		GroupDefect defect = outcome.Defects.Single();
		Assert.Equal(11d, defect.CenterX);
		Assert.Equal(16d, defect.Length);
		Assert.Equal(17d, defect.Area);
		Assert.Equal(3, defect.CaliperStart);
		Assert.Equal(7, defect.CaliperEnd);
		Assert.Equal(9, defect.DefectType);
		GroupEdgePoint edge = outcome.EdgePoints.Single();
		Assert.Equal(21d, edge.X);
		Assert.Equal(22d, edge.Y);
		Assert.Equal(1, edge.Status);
		Assert.Equal(31d, outcome.CaliperPoints.Single().X);
		Assert.Equal(0, outcome.CaliperPoints.Single().Status);
		Assert.NotNull(outcome.Line);
		Assert.Equal(45.5, outcome.Line.Value.AngleDeg);
		Assert.Null(outcome.Circle);
	}

	[Fact]
	public void FromCircle_MapsStandardCircleAndAnnulus()
	{
		var result = new CircleEdgeInspTypes.CircleEdgeInspResultData
		{
			StandardCircle = new CircleEdgeInspTypes.FittedCircle(160, 120, 80),
			StandardAnnulus = new CircleEdgeInspTypes.AnnulusBox(160, 120, 70, 90, 10, 120)
		};
		result.Flaws.Add(new CircleEdgeInspTypes.DefectRun
		{
			CaliperStart = 1,
			CaliperEnd = 2,
			DefectType = 8,
			CenterX = 5,
			CenterY = 6,
			Width = 7,
			Height = 8,
			AngleDeg = 9,
			Length = 10,
			Area = 11
		});
		result.Edges.Add(new CircleEdgeInspTypes.EdgeHit(0, 55, 66, 0.1, 12, true));
		result.EdgeStatus.Add(1);
		result.Calipers.Add(new CircleEdgeInspTypes.CaliperPlacement(1, 2, 0, 3, 4, 0));
		result.CaliperStatus.Add(1);

		EdgeInspGroupItemOutcome outcome = EdgeInspGroupAggregator.FromCircle(
			new EdgeInspGroupSubItemRef("BBBBBBB2", EdgeInspGroupTemplate.CircleEdgeIns), result);

		Assert.Equal("BBBBBBB2_CircleEdgeIns", outcome.Name);
		Assert.Equal(5d, outcome.Defects.Single().CenterX);
		Assert.NotNull(outcome.Circle);
		Assert.Equal(80d, outcome.Circle.Value.Radius);
		Assert.NotNull(outcome.Annulus);
		Assert.Equal(70d, outcome.Annulus.Value.InnerRadius);
		Assert.Equal(120d, outcome.Annulus.Value.AngleExtentDeg);
		Assert.Null(outcome.Line);
	}
}
