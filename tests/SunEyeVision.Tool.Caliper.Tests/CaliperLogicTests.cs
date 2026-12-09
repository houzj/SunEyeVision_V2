using System;
using System.Collections.Generic;
using SunEyeVision.Tool.Caliper;
using Xunit;

namespace SunEyeVision.Tool.Caliper.Tests;

/// <summary>
/// 卡尺工具纯逻辑自测。
/// 口径来源：
///   · 评分曲线：ContrastX0「starting point」/ ContrastX1「midpoint」/ ContrastXC「ending point」、
///     ContrastY0「Lowest Score」/ ContrastY1「Highest Score」、ContrastDrop 0=Rise/1=Drop
///     （IMVSCaliperModuAlgorithmTab.xml:351-444）。
///   · 边缘对上限 EdgePairWidth 范围 [1,10000] 默认 10（IMVSCaliperModuAlgorithm.xml:308-310；AlgorithmTab.xml:204-215）。
///   · SortType 0=分数降序/1=分数升序/2=方向正向/3=方向逆向（CaliperParam.cs:66-87）。
///   · 判据：EdgeWidthLimit 与 Edge0/1Point X|YLimit（AlgorithmTab.xml:1786-2105）。
/// </summary>
public class CaliperLogicTests
{
	private static CaliperEdge Edge(double score, double bias, int polarity = 1)
	{
		return new CaliperEdge
		{
			Point0 = new CaliperPoint(50, bias),
			Segment0 = new CaliperSegment(0, bias, 100, bias, 90),
			Score = score,
			Polarity0 = polarity,
			Bias0 = bias,
			Status = 1
		};
	}

	[Fact]
	public void Curve_Rise_MapsFeatureRangeToScoreRange()
	{
		CaliperScoreCurve curve = new CaliperScoreCurve { X0 = 0, XC = 255, Y0 = 0, Y1 = 100 };

		Assert.Equal(0, curve.Evaluate(0), 6);
		Assert.Equal(50, curve.Evaluate(127.5), 6);
		Assert.Equal(100, curve.Evaluate(255), 6);
		Assert.Equal(0, curve.Evaluate(-10), 6);
		Assert.Equal(100, curve.Evaluate(1000), 6);
	}

	[Fact]
	public void Curve_Drop_ReversesDirection()
	{
		CaliperScoreCurve curve = new CaliperScoreCurve { X0 = 0, XC = 100, Y0 = 0, Y1 = 100, Drop = true };

		Assert.Equal(100, curve.Evaluate(0), 6);
		Assert.Equal(50, curve.Evaluate(50), 6);
		Assert.Equal(0, curve.Evaluate(100), 6);
	}

	[Fact]
	public void BuildPairs_JoinsAdjacentEdgesWithinWidth()
	{
		List<CaliperEdge> edges = new List<CaliperEdge>
		{
			Edge(0.5, 10, 2),
			Edge(0.8, 18, 1),
			Edge(0.6, 40, 2),
			Edge(0.7, 47, 1)
		};
		CaliperOptions options = new CaliperOptions
		{
			EdgePolarity = 2,
			Edge1Polarity = 1,
			EdgePairWidth = 10
		};

		List<CaliperEdge> pairs = CaliperAlgorithm.BuildPairs(edges, options);

		Assert.Equal(2, pairs.Count);
		Assert.Equal(8, pairs[0].PairWidth, 6);
		Assert.Equal(7, pairs[1].PairWidth, 6);
		Assert.Equal(0.5, pairs[0].Score, 6);
	}

	[Fact]
	public void BuildPairs_RejectsWidthOverEdgePairWidth()
	{
		List<CaliperEdge> edges = new List<CaliperEdge>
		{
			Edge(0.5, 10, 2),
			Edge(0.8, 30, 1)
		};
		CaliperOptions options = new CaliperOptions
		{
			EdgePolarity = 3,
			Edge1Polarity = 3,
			EdgePairWidth = 10
		};

		Assert.Empty(CaliperAlgorithm.BuildPairs(edges, options));
	}

	[Fact]
	public void BuildPairs_RejectsMismatchedPolarity()
	{
		List<CaliperEdge> edges = new List<CaliperEdge>
		{
			Edge(0.5, 10, 1),
			Edge(0.8, 18, 1)
		};
		CaliperOptions options = new CaliperOptions
		{
			EdgePolarity = 2,
			Edge1Polarity = 1,
			EdgePairWidth = 100
		};

		Assert.Empty(CaliperAlgorithm.BuildPairs(edges, options));
	}

	[Fact]
	public void Sort_CoversAllFourModes()
	{
		List<CaliperEdge> edges = new List<CaliperEdge>
		{
			Edge(0.2, 5),
			Edge(0.9, -3),
			Edge(0.5, 10)
		};

		Assert.Equal(0.9, CaliperAlgorithm.Sort(edges, 0)[0].Score, 6);
		Assert.Equal(0.2, CaliperAlgorithm.Sort(edges, 1)[0].Score, 6);
		Assert.Equal(-3, CaliperAlgorithm.Sort(edges, 2)[0].Bias0, 6);
		Assert.Equal(10, CaliperAlgorithm.Sort(edges, 3)[0].Bias0, 6);
	}

	[Fact]
	public void Sort_UnknownModeIsRejected()
	{
		Assert.Throws<NotSupportedException>(() => CaliperAlgorithm.Sort(new List<CaliperEdge>(), 9));
	}

	[Fact]
	public void PassesLimits_ChecksPairWidthAndBothPoints()
	{
		CaliperEdge pair = new CaliperEdge
		{
			Point0 = new CaliperPoint(10, 20),
			Point1 = new CaliperPoint(10, 30),
			PairWidth = 10
		};
		CaliperOptions options = new CaliperOptions
		{
			EdgeWidthLimitEnable = true,
			EdgeWidthLimitLow = 5,
			EdgeWidthLimitHigh = 15,
			Edge0PointXLimitEnable = true,
			Edge0PointXLimitLow = 0,
			Edge0PointXLimitHigh = 20,
			Edge1PointYLimitEnable = true,
			Edge1PointYLimitLow = 25,
			Edge1PointYLimitHigh = 35
		};
		Assert.True(CaliperAlgorithm.PassesLimits(pair, options));

		options.EdgeWidthLimitHigh = 9;
		Assert.False(CaliperAlgorithm.PassesLimits(pair, options));

		options.EdgeWidthLimitHigh = 15;
		options.Edge1PointYLimitLow = 40;
		Assert.False(CaliperAlgorithm.PassesLimits(pair, options));
	}

	[Fact]
	public void Run_OnUnsupportedEdgeMode_IsRejected()
	{
		CaliperOptions options = new CaliperOptions { EdgeMode = 3, EdgePolarity = 3, Edge1Polarity = 3, ProjectionType = 0 };
		SunEyeVision.Data.ImageData image = new SunEyeVision.Data.ImageData(4, 4, new byte[16], "gray8");
		Assert.Throws<NotSupportedException>(() =>
			CaliperAlgorithm.Run(image, CaliperRegion.FromBox(new CaliperBox(2, 2, 4, 4, 0)), options));
	}
}
