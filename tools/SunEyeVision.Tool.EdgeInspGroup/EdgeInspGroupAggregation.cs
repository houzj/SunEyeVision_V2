using System.Collections.Generic;
using CircleEdgeInspTypes = SunEyeVision.Tool.CircleEdgeInsp;
using LineEdgeInspTypes = SunEyeVision.Tool.LineEdgeInsp;

namespace SunEyeVision.Tool.EdgeInspGroup;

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

/// <summary>合并后的边缘点（<c>EdgePoints</c>）。</summary>
internal readonly struct GroupEdgePoint
{
	public GroupEdgePoint(double x, double y, int status)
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

/// <summary>标准圆（<c>StandardCircle</c>，来自圆弧子项）。</summary>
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

/// <summary>标准扇环（<c>StandardAnnulus</c>，来自圆弧子项）。</summary>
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

/// <summary>标准直线（<c>StandardLine</c> + <c>StandardLineAngle</c>，来自直线子项）。</summary>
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

/// <summary>一个子项的执行结果（已折算成合并模型）。</summary>
internal sealed class EdgeInspGroupItemOutcome
{
	public EdgeInspGroupTemplate Template;
	public string Name = string.Empty;
	public List<GroupDefect> Defects = new List<GroupDefect>();
	public List<GroupEdgePoint> EdgePoints = new List<GroupEdgePoint>();
	public List<GroupCaliperPoint> CaliperPoints = new List<GroupCaliperPoint>();
	public GroupCircle? Circle;
	public GroupAnnulus? Annulus;
	public GroupLine? Line;
}

/// <summary>整组执行结果：各子项按列表顺序拼接（同索引语义与数组端口 ArrayMatch 一致）。</summary>
internal sealed class EdgeInspGroupAggregate
{
	public List<EdgeInspGroupItemOutcome> Items = new List<EdgeInspGroupItemOutcome>();
	public List<GroupDefect> Defects = new List<GroupDefect>();
	public List<GroupEdgePoint> EdgePoints = new List<GroupEdgePoint>();
	public List<GroupCaliperPoint> CaliperPoints = new List<GroupCaliperPoint>();
	public List<GroupCircle> Circles = new List<GroupCircle>();
	public List<GroupAnnulus> Annuli = new List<GroupAnnulus>();
	public List<GroupLine> Lines = new List<GroupLine>();
}

/// <summary>
/// 组合结果合并。
///
/// 合并口径：按列表顺序逐子项拼接（缺陷框 / 缺陷尺寸 / 缺陷面积 / 卡尺起止 / 缺陷类型 / 边缘点 /
/// 卡尺点 一一对应），标准圆/标准扇环只来自 CircleEdgeIns，标准直线只来自 LineEdgeIns。
/// 原厂合并发生在原生 <c>IMVSEdgeInspGroupModu.dll</c> 内，托管侧只能看到合并后的
/// <c>EdgeInspGroupResult</c>（反编译 Cs:187-304），因此「顺序拼接」是据声明（同名数组 + ArrayMatch）
/// 重建的实现口径，原厂是否另有排序待实机取证。
/// </summary>
internal static class EdgeInspGroupAggregator
{
	public static EdgeInspGroupAggregate Merge(IReadOnlyList<EdgeInspGroupItemOutcome> items)
	{
		var aggregate = new EdgeInspGroupAggregate();
		foreach (EdgeInspGroupItemOutcome item in items)
		{
			aggregate.Items.Add(item);
			aggregate.Defects.AddRange(item.Defects);
			aggregate.EdgePoints.AddRange(item.EdgePoints);
			aggregate.CaliperPoints.AddRange(item.CaliperPoints);
			if (item.Circle.HasValue)
			{
				aggregate.Circles.Add(item.Circle.Value);
			}
			if (item.Annulus.HasValue)
			{
				aggregate.Annuli.Add(item.Annulus.Value);
			}
			if (item.Line.HasValue)
			{
				aggregate.Lines.Add(item.Line.Value);
			}
		}
		return aggregate;
	}

	/// <summary>把直线子项结果折算成合并模型。</summary>
	public static EdgeInspGroupItemOutcome FromLine(EdgeInspGroupSubItemRef reference,
		LineEdgeInspTypes.LineEdgeInspResultData result)
	{
		var outcome = new EdgeInspGroupItemOutcome
		{
			Template = EdgeInspGroupTemplate.LineEdgeIns,
			Name = reference.Name
		};
		foreach (LineEdgeInspTypes.DefectRun run in result.Flaws)
		{
			outcome.Defects.Add(new GroupDefect(run.CenterX, run.CenterY, run.Width, run.Height,
				run.AngleDeg, run.Length, run.Area, run.CaliperStart, run.CaliperEnd, run.DefectType));
		}
		for (int index = 0; index < result.Edges.Count; index++)
		{
			LineEdgeInspTypes.EdgeHit hit = result.Edges[index];
			outcome.EdgePoints.Add(new GroupEdgePoint(hit.X, hit.Y,
				index < result.EdgeStatus.Count ? result.EdgeStatus[index] : 0));
		}
		for (int index = 0; index < result.Calipers.Count; index++)
		{
			LineEdgeInspTypes.CaliperPlacement caliper = result.Calipers[index];
			outcome.CaliperPoints.Add(new GroupCaliperPoint(caliper.CenterX, caliper.CenterY,
				index < result.CaliperStatus.Count ? result.CaliperStatus[index] : 1));
		}
		outcome.Line = new GroupLine(result.StandardLine.StartX, result.StandardLine.StartY,
			result.StandardLine.EndX, result.StandardLine.EndY, result.StandardLineAngle);
		return outcome;
	}

	/// <summary>把圆弧子项结果折算成合并模型。</summary>
	public static EdgeInspGroupItemOutcome FromCircle(EdgeInspGroupSubItemRef reference,
		CircleEdgeInspTypes.CircleEdgeInspResultData result)
	{
		var outcome = new EdgeInspGroupItemOutcome
		{
			Template = EdgeInspGroupTemplate.CircleEdgeIns,
			Name = reference.Name
		};
		foreach (CircleEdgeInspTypes.DefectRun run in result.Flaws)
		{
			outcome.Defects.Add(new GroupDefect(run.CenterX, run.CenterY, run.Width, run.Height,
				run.AngleDeg, run.Length, run.Area, run.CaliperStart, run.CaliperEnd, run.DefectType));
		}
		for (int index = 0; index < result.Edges.Count; index++)
		{
			CircleEdgeInspTypes.EdgeHit hit = result.Edges[index];
			outcome.EdgePoints.Add(new GroupEdgePoint(hit.X, hit.Y,
				index < result.EdgeStatus.Count ? result.EdgeStatus[index] : 0));
		}
		for (int index = 0; index < result.Calipers.Count; index++)
		{
			CircleEdgeInspTypes.CaliperPlacement caliper = result.Calipers[index];
			outcome.CaliperPoints.Add(new GroupCaliperPoint(caliper.CenterX, caliper.CenterY,
				index < result.CaliperStatus.Count ? result.CaliperStatus[index] : 1));
		}
		// CircleEdgeInspResultData.StandardCircle / StandardAnnulus 是非空结构体（算法未拟合时为零值），
		// 原厂同口径：圆弧子项必出一个标准圆与一个标准扇环。
		CircleEdgeInspTypes.FittedCircle circle = result.StandardCircle;
		outcome.Circle = new GroupCircle(circle.CenterX, circle.CenterY, circle.Radius);
		CircleEdgeInspTypes.AnnulusBox annulus = result.StandardAnnulus;
		outcome.Annulus = new GroupAnnulus(annulus.CenterX, annulus.CenterY, annulus.InnerRadius,
			annulus.OuterRadius, annulus.StartAngleDeg, annulus.AngleExtentDeg);
		return outcome;
	}
}
