using System;
using SunEyeVision.Tool.AngleBisectorFind;
using Xunit;

namespace SunEyeVision.Tool.AngleBisectorFind.Tests;

/// <summary>
/// 角平分线查找纯几何自测。
/// 口径来源：
///   · 角度：同族 CalP2PAngle2（图像坐标 y 向下，atan2(dy,dx) 转度，顺时针为正）。
///   · 结果字段：原厂 AngleBisectorFindResult.cs:17-76。
///   · 平分线截断：按图像矩形边界（Algorithm.cs 类型注释登记为未取证项）。
/// </summary>
public class AngleBisectorGeometryTests
{
	[Fact]
	public void Intersect_TwoPerpendicularLines_ReturnsCrossPoint()
	{
		AngleBisectorFindLine horizontal = new AngleBisectorFindLine(0, 100, 200, 100);
		AngleBisectorFindLine vertical = new AngleBisectorFindLine(100, 0, 100, 200);

		AngleBisectorFindPoint intersection = AngleBisectorFindAlgorithm.Intersect(horizontal, vertical);

		Assert.Equal(100f, intersection.X, 3);
		Assert.Equal(100f, intersection.Y, 3);
	}

	[Fact]
	public void Intersect_ParallelLines_Throws()
	{
		AngleBisectorFindLine first = new AngleBisectorFindLine(0, 10, 100, 10);
		AngleBisectorFindLine second = new AngleBisectorFindLine(0, 20, 100, 20);

		Assert.Throws<InvalidOperationException>(() => AngleBisectorFindAlgorithm.Intersect(first, second));
	}

	[Fact]
	public void Intersect_ZeroLengthLine_Throws()
	{
		AngleBisectorFindLine degenerate = new AngleBisectorFindLine(50, 50, 50, 50);
		AngleBisectorFindLine normal = new AngleBisectorFindLine(0, 0, 100, 100);

		Assert.Throws<InvalidOperationException>(() => AngleBisectorFindAlgorithm.Intersect(degenerate, normal));
	}

	[Theory]
	[InlineData(0f, 0f, 100f, 0f, 0f)]
	[InlineData(0f, 0f, 0f, 100f, 90f)]
	[InlineData(0f, 0f, 0f, -100f, -90f)]
	public void CalLineAngle_MatchesImageCoordinateClockwiseConvention(float sx, float sy, float ex, float ey, float expected)
	{
		float angle = AngleBisectorFindAlgorithm.CalLineAngle(sx, sy, ex, ey);

		Assert.Equal(expected, angle, 3);
	}

	[Fact]
	public void CalLineAngle_CoincidentPoints_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => AngleBisectorFindAlgorithm.CalLineAngle(10, 10, 10, 10));
	}

	[Fact]
	public void CalIncludedAngle_PerpendicularDirections_Returns90()
	{
		float angle = AngleBisectorFindAlgorithm.CalIncludedAngle(100, 0, 0, 100);

		Assert.Equal(90f, angle, 3);
	}

	[Fact]
	public void CalIncludedAngle_OppositeDirections_Returns180()
	{
		float angle = AngleBisectorFindAlgorithm.CalIncludedAngle(100, 0, -100, 0);

		Assert.Equal(180f, angle, 3);
	}

	[Fact]
	public void Run_RightAngle_ReturnsBisectorAlongDiagonal()
	{
		AngleBisectorFindInput input = new AngleBisectorFindInput
		{
			ImageWidth = 400,
			ImageHeight = 400,
			Line1 = new AngleBisectorFindLine(0, 200, 400, 200),
			Line2 = new AngleBisectorFindLine(200, 0, 200, 400)
		};

		AngleBisectorFindOutcome outcome = AngleBisectorFindAlgorithm.Run(input);

		Assert.Equal(1, outcome.Status);
		Assert.Equal(200f, outcome.Intersection.X, 3);
		Assert.Equal(200f, outcome.Intersection.Y, 3);
		Assert.Equal(90f, outcome.L2LAngle, 3);
		Assert.Equal(0f, outcome.InputLine1Angle, 3);
		Assert.Equal(90f, outcome.InputLine2Angle, 3);
		// 平分线方向为两输入方向单位向量之和 (1,1)/√2：线段两端点应关于交点对称且同斜率 1。
		double dx = outcome.Bisector.EndX - outcome.Bisector.StartX;
		double dy = outcome.Bisector.EndY - outcome.Bisector.StartY;
		Assert.Equal(1d, Math.Abs(dy / dx), 3);
		Assert.Equal(200d, (outcome.Bisector.StartX + outcome.Bisector.EndX) / 2d, 3);
		Assert.Equal(200d, (outcome.Bisector.StartY + outcome.Bisector.EndY) / 2d, 3);
	}

	[Fact]
	public void Run_MeasuresLineThroughput_KeepsInputLines()
	{
		AngleBisectorFindLine line1 = new AngleBisectorFindLine(10, 20, 110, 20);
		AngleBisectorFindLine line2 = new AngleBisectorFindLine(60, -30, 60, 70);
		AngleBisectorFindInput input = new AngleBisectorFindInput
		{
			ImageWidth = 200,
			ImageHeight = 200,
			Line1 = line1,
			Line2 = line2
		};

		AngleBisectorFindOutcome outcome = AngleBisectorFindAlgorithm.Run(input);

		Assert.Same(line1, outcome.MeasureLine1);
		Assert.Same(line2, outcome.MeasureLine2);
		Assert.Equal(60f, outcome.Intersection.X, 3);
		Assert.Equal(20f, outcome.Intersection.Y, 3);
	}

	[Fact]
	public void Run_MissingLine_Throws()
	{
		AngleBisectorFindInput input = new AngleBisectorFindInput
		{
			ImageWidth = 100,
			ImageHeight = 100,
			Line1 = new AngleBisectorFindLine(0, 0, 50, 0),
			Line2 = null
		};

		Assert.Throws<InvalidOperationException>(() => AngleBisectorFindAlgorithm.Run(input));
	}

	[Fact]
	public void Run_ImageSizeMissing_Throws()
	{
		AngleBisectorFindInput input = new AngleBisectorFindInput
		{
			ImageWidth = 0,
			ImageHeight = 0,
			Line1 = new AngleBisectorFindLine(0, 0, 50, 0),
			Line2 = new AngleBisectorFindLine(0, 0, 0, 50)
		};

		Assert.Throws<InvalidOperationException>(() => AngleBisectorFindAlgorithm.Run(input));
	}

	[Fact]
	public void Run_ShowAnglePoints_FollowDisplayMapping()
	{
		AngleBisectorFindLine line1 = new AngleBisectorFindLine(0, 100, 200, 100);
		AngleBisectorFindLine line2 = new AngleBisectorFindLine(100, 0, 100, 200);
		AngleBisectorFindInput input = new AngleBisectorFindInput
		{
			ImageWidth = 200,
			ImageHeight = 200,
			Line1 = line1,
			Line2 = line2
		};

		AngleBisectorFindOutcome outcome = AngleBisectorFindAlgorithm.Run(input);

		// Display.xml：ShowAnglePoint1/2 = StartLine1 起终点、3 = 交点、4/5 = StartLine2 起终点。
		Assert.Equal(outcome.Intersection.X, outcome.ShowAnglePoint1.X, 3);
		Assert.Equal(outcome.Intersection.Y, outcome.ShowAnglePoint1.Y, 3);
		Assert.Equal(100f, outcome.ShowAnglePoint2.Y, 3);
		Assert.Equal(outcome.Intersection.X, outcome.ShowAnglePoint3.X, 3);
		Assert.Equal(outcome.Intersection.Y, outcome.ShowAnglePoint3.Y, 3);
		Assert.Equal(outcome.Intersection.X, outcome.ShowAnglePoint4.X, 3);
		Assert.Equal(outcome.Intersection.Y, outcome.ShowAnglePoint4.Y, 3);
		Assert.Equal(100f, outcome.ShowAnglePoint5.X, 3);
	}
}
