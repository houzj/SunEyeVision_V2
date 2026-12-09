using System;
using System.Linq;
using SunEyeVision.Tool.QuadrangleFind;
using Xunit;

namespace SunEyeVision.Tool.QuadrangleFind.Tests;

/// <summary>
/// 纯几何/判据自测（不依赖 HALCON 运行时）：
///   · 边缘挑选（原厂边缘类型 1=最强 / 2=第一条 / 3=最后一条，QuadrangleFindParam.cs:13-27）；
///   · 两直线求交、内角、中点、角度归一；
///   · 判据（直线角度范围 → 线状态，中心点范围 → 模块状态，Algorithm.xml:207-254 / AlgorithmTab.xml:2189-2260）。
/// </summary>
public class QuadrangleFindLogicTests
{
	[Fact]
	public void PickEdge_Strongest_ChoosesLargestAbsoluteAmplitude()
	{
		double[] amplitudes = { -40, 120, -80 };
		double[] distances = { 1, 2, 0.5 };

		Assert.Equal(1, QuadrangleFindAlgorithm.PickEdge(1, amplitudes, distances, 3));
	}

	[Fact]
	public void PickEdge_FirstAndLast_FollowDistanceOrder()
	{
		double[] amplitudes = { -120, 120 };
		double[] distances = { -3.5, 4.5 };

		Assert.Equal(0, QuadrangleFindAlgorithm.PickEdge(2, amplitudes, distances, 2));
		Assert.Equal(1, QuadrangleFindAlgorithm.PickEdge(3, amplitudes, distances, 2));
	}

	[Fact]
	public void PickEdge_UnknownMode_IsRejected()
	{
		Assert.Throws<NotSupportedException>(() => QuadrangleFindAlgorithm.PickEdge(4, new[] { 1d }, new[] { 0d }, 1));
	}

	[Fact]
	public void TryIntersect_PerpendicularLines_ReturnsCrossPoint()
	{
		QuadrangleFindLine horizontal = new QuadrangleFindLine(0, 10, 100, 10);
		QuadrangleFindLine vertical = new QuadrangleFindLine(30, -50, 30, 50);

		Assert.True(QuadrangleFindAlgorithm.TryIntersect(horizontal, vertical, out double x, out double y));
		Assert.Equal(30d, x, 9);
		Assert.Equal(10d, y, 9);
	}

	[Fact]
	public void TryIntersect_ParallelLines_ReturnsFalse()
	{
		QuadrangleFindLine first = new QuadrangleFindLine(0, 0, 100, 0);
		QuadrangleFindLine second = new QuadrangleFindLine(0, 5, 100, 5);

		Assert.False(QuadrangleFindAlgorithm.TryIntersect(first, second, out _, out _));
	}

	[Fact]
	public void InteriorAngle_RightAngle_Returns90()
	{
		QuadrangleFindPoint previous = new QuadrangleFindPoint(0, 10);
		QuadrangleFindPoint current = new QuadrangleFindPoint(0, 0);
		QuadrangleFindPoint next = new QuadrangleFindPoint(10, 0);

		Assert.Equal(90d, QuadrangleFindAlgorithm.InteriorAngle(previous, current, next), 6);
	}

	[Fact]
	public void NormalizeAngle_MapsIntoHalfOpenTurn()
	{
		Assert.Equal(0d, QuadrangleFindAlgorithm.NormalizeAngle(360), 9);
		Assert.Equal(-170d, QuadrangleFindAlgorithm.NormalizeAngle(190), 9);
		Assert.Equal(180d, QuadrangleFindAlgorithm.NormalizeAngle(180), 9);
	}

	[Fact]
	public void Judge_AllLinesWithinAngleRange_StatusIsOk()
	{
		QuadrangleFindOutcome outcome = RectangleOutcome(0, 90, 0, 90);
		QuadrangleFindOptions options = new QuadrangleFindOptions();
		for (int at = 0; at < 4; at++)
		{
			options.AngleLimitEnable[at] = true;
			options.AngleLimitLow[at] = -1;
			options.AngleLimitHigh[at] = 91;
		}

		QuadrangleFindAlgorithm.Judge(outcome, options);

		Assert.Equal(1, outcome.Status);
		Assert.All(outcome.Lines, line => Assert.Equal(1, line.Status));
	}

	[Fact]
	public void Judge_LineAngleOutOfRange_MarksThatLineNg()
	{
		QuadrangleFindOutcome outcome = RectangleOutcome(0, 90, 0, 90);
		QuadrangleFindOptions options = new QuadrangleFindOptions();
		options.AngleLimitEnable[1] = true;
		options.AngleLimitLow[1] = 100;
		options.AngleLimitHigh[1] = 120;

		QuadrangleFindAlgorithm.Judge(outcome, options);

		Assert.Equal(0, outcome.Status);
		Assert.Equal(1, outcome.Lines[0].Status);
		Assert.Equal(0, outcome.Lines[1].Status);
		Assert.Equal(1, outcome.Lines[2].Status);
	}

	[Fact]
	public void Judge_CentralPointOutOfRange_MarksModuleNg()
	{
		QuadrangleFindOutcome outcome = RectangleOutcome(0, 90, 0, 90);
		QuadrangleFindOptions options = new QuadrangleFindOptions
		{
			CentralPointXLimitEnable = true,
			CentralPointXLimitLow = 500,
			CentralPointXLimitHigh = 600
		};

		QuadrangleFindAlgorithm.Judge(outcome, options);

		Assert.Equal(0, outcome.Status);
		Assert.All(outcome.Lines, line => Assert.Equal(1, line.Status));
	}

	/// <summary>构造一个已知四边形结果：V1(100,0)/V2(100,100)/V3(0,100)/V4(0,0)，质心 (50,50)。</summary>
	private static QuadrangleFindOutcome RectangleOutcome(double angle0, double angle1, double angle2, double angle3)
	{
		double[] angles = { angle0, angle1, angle2, angle3 };
		QuadrangleFindOutcome outcome = new QuadrangleFindOutcome();
		for (int at = 0; at < 4; at++)
		{
			QuadrangleFindLineResult line = new QuadrangleFindLineResult { Status = 1, Angle = angles[at] };
			outcome.Lines[at] = line;
		}
		outcome.Vertices = new[]
		{
			new QuadrangleFindPoint(100, 0),
			new QuadrangleFindPoint(100, 100),
			new QuadrangleFindPoint(0, 100),
			new QuadrangleFindPoint(0, 0)
		};
		outcome.CentralPoint = new QuadrangleFindPoint(50, 50);
		return outcome;
	}
}
