using System.Collections.Generic;
using CircleEdgePairInspTypes = SunEyeVision.Tool.CircleEdgePairInsp;
using LineEdgePairInspTypes = SunEyeVision.Tool.LineEdgePairInsp;

namespace SunEyeVision.Tool.EdgePairInspGroup;

/// <summary>合并后的缺陷（脱离单工具的 internal 结果类型，便于纯逻辑单测）。</summary>
internal readonly struct GroupDefect
{
	public GroupDefect(double centerX, double centerY, double width, double height, double angleDeg,
		double length, double area, int caliperStart, int caliperEnd, int defectType)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDeg = angleDeg;
		Length = length;
		Area = area;
		CaliperStart = caliperStart;
		CaliperEnd = caliperEnd;
		DefectType = defectType;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double Width { get; }

	public double Height { get; }

	public double AngleDeg { get; }

	public double Length { get; }

	public double Area { get; }

	public int CaliperStart { get; }

	public int CaliperEnd { get; }

	public int DefectType { get; }
}

/// <summary>合并后的边缘对点（<c>Edge0Point</c>/<c>Edge1Point</c>，缺边时用卡尺中心点，与单工具同口径）。</summary>
internal readonly struct GroupPairEdge
{
	public GroupPairEdge(double x0, double y0, bool has0, int status0,
		double x1, double y1, bool has1, int status1)
	{
		X0 = x0;
		Y0 = y0;
		Has0 = has0;
		Status0 = status0;
		X1 = x1;
		Y1 = y1;
		Has1 = has1;
		Status1 = status1;
	}

	public double X0 { get; }

	public double Y0 { get; }

	public bool Has0 { get; }

	public int Status0 { get; }

	public double X1 { get; }

	public double Y1 { get; }

	public bool Has1 { get; }

	public int Status1 { get; }
}

/// <summary>合并后的边缘中点（<c>EdgeMiddlePoint</c>，仅 <c>MidPointEnable=True</c> 时产生）。</summary>
internal readonly struct GroupMiddlePoint
{
	public GroupMiddlePoint(double x, double y, int status)
	{
		X = x;
		Y = y;
		Status = status;
	}

	public double X { get; }

	public double Y { get; }

	public int Status { get; }
}

/// <summary>合并后的卡尺点（<c>Caliper Point</c>）。</summary>
internal readonly struct GroupCaliperPoint
{
	public GroupCaliperPoint(double x, double y, int status)
	{
		X = x;
		Y = y;
		Status = status;
	}

	public double X { get; }

	public double Y { get; }

	public int Status { get; }
}

/// <summary>标准圆（<c>StandardCircle</c>）。</summary>
internal readonly struct GroupCircle
{
	public GroupCircle(double centerX, double centerY, double radius)
	{
		CenterX = centerX;
		CenterY = centerY;
		Radius = radius;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double Radius { get; }
}

/// <summary>标准扇环（<c>StandardAnnulus</c>）。</summary>
internal readonly struct GroupAnnulus
{
	public GroupAnnulus(double centerX, double centerY, double innerRadius, double outerRadius,
		double startAngleDeg, double angleExtentDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		InnerRadius = innerRadius;
		OuterRadius = outerRadius;
		StartAngleDeg = startAngleDeg;
		AngleExtentDeg = angleExtentDeg;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double InnerRadius { get; }

	public double OuterRadius { get; }

	public double StartAngleDeg { get; }

	public double AngleExtentDeg { get; }
}

/// <summary>标准直线（<c>StandardLine</c> + <c>StandardLineAngle</c>）。</summary>
internal readonly struct GroupLine
{
	public GroupLine(double startX, double startY, double endX, double endY, double angleDeg)
	{
		StartX = startX;
		StartY = startY;
		EndX = endX;
		EndY = endY;
		AngleDeg = angleDeg;
	}

	public double StartX { get; }

	public double StartY { get; }

	public double EndX { get; }

	public double EndY { get; }

	public double AngleDeg { get; }
}

/// <summary>缺陷综合信息（<c>DefectGeneralInfo</c>：MinWidth/MaxWidth/AverageWidth/ApproximateArea）。</summary>
internal readonly struct GroupWidthStatistics
{
	public GroupWidthStatistics(double minWidth, double maxWidth, double averageWidth, double approximateArea)
	{
		MinWidth = minWidth;
		MaxWidth = maxWidth;
		AverageWidth = averageWidth;
		ApproximateArea = approximateArea;
	}

	public double MinWidth { get; }

	public double MaxWidth { get; }

	public double AverageWidth { get; }

	public double ApproximateArea { get; }
}

/// <summary>一个子项的执行结果（已折算成合并模型）。</summary>
internal sealed class EdgePairInspGroupItemOutcome
{
	public EdgePairInspGroupTemplate Template;
	public string Name = string.Empty;
	public List<GroupDefect> Defects = new List<GroupDefect>();
	public List<GroupPairEdge> Edges = new List<GroupPairEdge>();
	public List<GroupMiddlePoint> MiddlePoints = new List<GroupMiddlePoint>();
	public List<GroupCaliperPoint> CaliperPoints = new List<GroupCaliperPoint>();
	public List<GroupCircle> Circles = new List<GroupCircle>();
	public List<GroupAnnulus> Annuli = new List<GroupAnnulus>();
	public GroupLine? Line;
	public GroupWidthStatistics? Statistics;
}

/// <summary>整组执行结果：各子项按列表顺序拼接。</summary>
internal sealed class EdgePairInspGroupAggregate
{
	public List<EdgePairInspGroupItemOutcome> Items = new List<EdgePairInspGroupItemOutcome>();
	public List<GroupDefect> Defects = new List<GroupDefect>();
	public List<GroupPairEdge> Edges = new List<GroupPairEdge>();
	public List<GroupMiddlePoint> MiddlePoints = new List<GroupMiddlePoint>();
	public List<GroupCaliperPoint> CaliperPoints = new List<GroupCaliperPoint>();
	public List<GroupCircle> Circles = new List<GroupCircle>();
	public List<GroupAnnulus> Annuli = new List<GroupAnnulus>();
	public List<GroupLine> Lines = new List<GroupLine>();
	public List<GroupWidthStatistics> Statistics = new List<GroupWidthStatistics>();
}

/// <summary>
/// 边缘对组合结果合并。
///
/// 合并口径：按列表顺序逐子项拼接（缺陷框 / 缺陷尺寸 / 缺陷面积 / 卡尺起止 / 缺陷类型 /
/// Edge0Point / Edge1Point / EdgeMiddlePoint / 卡尺点 一一对应）；标准圆与标准扇环来自 CirclePairIns，
/// 标准直线来自 LinePairIns，缺陷综合信息按子项各一条。
/// 原厂合并发生在原生 <c>IMVSEdgePairInspGroupModu.dll</c> 内（托管侧只见合并后的 EdgePairInspGroupResult，
/// 反编译 Cs:209-368），「顺序拼接」是据声明（同名数组 + ArrayMatch）重建的实现口径。
/// </summary>
internal static class EdgePairInspGroupAggregator
{
	public static EdgePairInspGroupAggregate Merge(IReadOnlyList<EdgePairInspGroupItemOutcome> items)
	{
		var aggregate = new EdgePairInspGroupAggregate();
		foreach (EdgePairInspGroupItemOutcome item in items)
		{
			aggregate.Items.Add(item);
			aggregate.Defects.AddRange(item.Defects);
			aggregate.Edges.AddRange(item.Edges);
			aggregate.MiddlePoints.AddRange(item.MiddlePoints);
			aggregate.CaliperPoints.AddRange(item.CaliperPoints);
			aggregate.Circles.AddRange(item.Circles);
			aggregate.Annuli.AddRange(item.Annuli);
			if (item.Line.HasValue)
			{
				aggregate.Lines.Add(item.Line.Value);
			}
			if (item.Statistics.HasValue)
			{
				aggregate.Statistics.Add(item.Statistics.Value);
			}
		}
		return aggregate;
	}

	/// <summary>把直线对子项结果折算成合并模型。</summary>
	public static EdgePairInspGroupItemOutcome FromLine(EdgePairInspGroupSubItemRef reference,
		LineEdgePairInspTypes.LineEdgePairInspResultData result, bool midPointEnable)
	{
		var outcome = new EdgePairInspGroupItemOutcome
		{
			Template = EdgePairInspGroupTemplate.LinePairIns,
			Name = reference.Name
		};
		foreach (LineEdgePairInspTypes.DefectRun run in result.Flaws)
		{
			outcome.Defects.Add(new GroupDefect(run.CenterX, run.CenterY, run.Width, run.Height,
				run.AngleDeg, run.Length, run.Area, run.CaliperStart, run.CaliperEnd, run.DefectType));
		}
		for (int index = 0; index < result.Pairs.Count; index++)
		{
			LineEdgePairInspTypes.PairHit pair = result.Pairs[index];
			LineEdgePairInspTypes.CaliperPlacement caliper = result.Calipers[index];
			outcome.Edges.Add(new GroupPairEdge(
				pair.Has0 ? pair.X0 : caliper.CenterX,
				pair.Has0 ? pair.Y0 : caliper.CenterY,
				pair.Has0,
				index < result.Edge0Status.Count ? result.Edge0Status[index] : 0,
				pair.Has1 ? pair.X1 : caliper.CenterX,
				pair.Has1 ? pair.Y1 : caliper.CenterY,
				pair.Has1,
				index < result.Edge1Status.Count ? result.Edge1Status[index] : 0));
			if (midPointEnable)
			{
				outcome.MiddlePoints.Add(new GroupMiddlePoint(
					(pair.X0 + pair.X1) / 2d, (pair.Y0 + pair.Y1) / 2d, pair.HasPair ? 1 : 0));
			}
		}
		for (int index = 0; index < result.Calipers.Count; index++)
		{
			LineEdgePairInspTypes.CaliperPlacement caliper = result.Calipers[index];
			outcome.CaliperPoints.Add(new GroupCaliperPoint(caliper.CenterX, caliper.CenterY, 1));
		}
		outcome.Line = new GroupLine(result.StandardLine.StartX, result.StandardLine.StartY,
			result.StandardLine.EndX, result.StandardLine.EndY, result.StandardLine.AngleDeg);
		LineEdgePairInspTypes.WidthStatistics statistics = result.Statistics;
		outcome.Statistics = statistics.HasData
			? new GroupWidthStatistics(statistics.MinWidth, statistics.MaxWidth, statistics.AverageWidth,
				statistics.ApproximateArea)
			: new GroupWidthStatistics(0d, 0d, 0d, 0d);
		return outcome;
	}

	/// <summary>把圆弧对子项结果折算成合并模型。</summary>
	public static EdgePairInspGroupItemOutcome FromCircle(EdgePairInspGroupSubItemRef reference,
		CircleEdgePairInspTypes.CircleEdgePairInspResultData result, bool midPointEnable)
	{
		var outcome = new EdgePairInspGroupItemOutcome
		{
			Template = EdgePairInspGroupTemplate.CirclePairIns,
			Name = reference.Name
		};
		foreach (CircleEdgePairInspTypes.DefectRun run in result.Flaws)
		{
			outcome.Defects.Add(new GroupDefect(run.CenterX, run.CenterY, run.Width, run.Height,
				run.AngleDeg, run.Length, run.Area, run.CaliperStart, run.CaliperEnd, run.DefectType));
		}
		for (int index = 0; index < result.Pairs.Count; index++)
		{
			CircleEdgePairInspTypes.PairHit pair = result.Pairs[index];
			CircleEdgePairInspTypes.CaliperPlacement caliper = result.Calipers[index];
			outcome.Edges.Add(new GroupPairEdge(
				pair.Has0 ? pair.X0 : caliper.CenterX,
				pair.Has0 ? pair.Y0 : caliper.CenterY,
				pair.Has0,
				index < result.Edge0Status.Count ? result.Edge0Status[index] : 0,
				pair.Has1 ? pair.X1 : caliper.CenterX,
				pair.Has1 ? pair.Y1 : caliper.CenterY,
				pair.Has1,
				index < result.Edge1Status.Count ? result.Edge1Status[index] : 0));
			if (midPointEnable)
			{
				outcome.MiddlePoints.Add(new GroupMiddlePoint(
					(pair.X0 + pair.X1) / 2d, (pair.Y0 + pair.Y1) / 2d, pair.HasPair ? 1 : 0));
			}
		}
		for (int index = 0; index < result.Calipers.Count; index++)
		{
			CircleEdgePairInspTypes.CaliperPlacement caliper = result.Calipers[index];
			outcome.CaliperPoints.Add(new GroupCaliperPoint(caliper.CenterX, caliper.CenterY,
				index < result.CaliperStatus.Count ? result.CaliperStatus[index] : 1));
		}
		foreach (CircleEdgePairInspTypes.FittedCircle circle in result.StandardCircles)
		{
			outcome.Circles.Add(new GroupCircle(circle.CenterX, circle.CenterY, circle.Radius));
		}
		foreach (CircleEdgePairInspTypes.AnnulusBox annulus in result.StandardAnnuli)
		{
			outcome.Annuli.Add(new GroupAnnulus(annulus.CenterX, annulus.CenterY, annulus.InnerRadius,
				annulus.OuterRadius, annulus.StartAngleDeg, annulus.AngleExtentDeg));
		}
		CircleEdgePairInspTypes.WidthStatistics statistics = result.Statistics;
		outcome.Statistics = statistics.HasData
			? new GroupWidthStatistics(statistics.MinWidth, statistics.MaxWidth, statistics.AverageWidth,
				statistics.ApproximateArea)
			: new GroupWidthStatistics(0d, 0d, 0d, 0d);
		return outcome;
	}
}
