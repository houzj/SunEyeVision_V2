using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.CaliperEdge;
using Xunit;

namespace SunEyeVision.Tool.CaliperEdge.Tests;

/// <summary>
/// 卡尺测边纯逻辑自测。
/// 口径来源：
///   · FindMode：1=按强度、2=从前往后、3=从后往前、4=所有（CaliperEdgeParam.cs:32-51；
///     AlgorithmTab.xml 枚举值 0x1..0x4）。
///   · SortType：0=分数降序、1=分数升序、2=方向正向、3=方向逆向（CaliperEdgeParam.cs:55-72）。
///   · 参数范围：IMVSCaliperEdgeModuAlgorithmTab.xml（Maximum [1,1000]、MinScore [0,1]）。
/// </summary>
public class CaliperEdgeSelectionTests
{
	private static CaliperEdgeEdge Edge(double score, double bias)
	{
		return new CaliperEdgeEdge
		{
			Point = new CaliperEdgePoint(10, 20),
			Line = new CaliperEdgeLine(0, 0, 1, 1, 45),
			Score = score,
			Polarity = 1,
			Bias = bias,
			Status = 1
		};
	}

	private static List<CaliperEdgeEdge> Sample()
	{
		return new List<CaliperEdgeEdge>
		{
			Edge(0.20, -5),
			Edge(0.90, 10),
			Edge(0.50, 2),
			Edge(0.30, -20)
		};
	}

	[Fact]
	public void Pick_Best_ReturnsHighestScore()
	{
		List<CaliperEdgeEdge> picked = CaliperEdgeAlgorithm.Pick(Sample(), new CaliperEdgeOptions { FindMode = 1 });

		Assert.Single(picked);
		Assert.Equal(0.90, picked[0].Score, 6);
	}

	[Fact]
	public void Pick_First_ReturnsSmallestBias()
	{
		List<CaliperEdgeEdge> picked = CaliperEdgeAlgorithm.Pick(Sample(), new CaliperEdgeOptions { FindMode = 2 });

		Assert.Single(picked);
		Assert.Equal(-20, picked[0].Bias, 6);
	}

	[Fact]
	public void Pick_Last_ReturnsLargestBias()
	{
		List<CaliperEdgeEdge> picked = CaliperEdgeAlgorithm.Pick(Sample(), new CaliperEdgeOptions { FindMode = 3 });

		Assert.Single(picked);
		Assert.Equal(10, picked[0].Bias, 6);
	}

	[Fact]
	public void Pick_All_KeepsEveryEdge()
	{
		List<CaliperEdgeEdge> picked = CaliperEdgeAlgorithm.Pick(Sample(), new CaliperEdgeOptions { FindMode = 4 });

		Assert.Equal(4, picked.Count);
	}

	[Fact]
	public void Sort_ScoreDescend_OrdersByScoreDescending()
	{
		List<CaliperEdgeEdge> sorted = CaliperEdgeAlgorithm.Sort(Sample(), 0);

		Assert.Equal(0.90, sorted[0].Score, 6);
		Assert.Equal(0.50, sorted[1].Score, 6);
		Assert.Equal(0.30, sorted[2].Score, 6);
		Assert.Equal(0.20, sorted[3].Score, 6);
	}

	[Fact]
	public void Sort_ScoreAscend_OrdersByScoreAscending()
	{
		List<CaliperEdgeEdge> sorted = CaliperEdgeAlgorithm.Sort(Sample(), 1);

		Assert.Equal(0.20, sorted[0].Score, 6);
		Assert.Equal(0.90, sorted[3].Score, 6);
	}

	[Fact]
	public void Sort_OrientForward_OrdersByBiasAscending()
	{
		List<CaliperEdgeEdge> sorted = CaliperEdgeAlgorithm.Sort(Sample(), 2);

		Assert.Equal(-20, sorted[0].Bias, 6);
		Assert.Equal(10, sorted[3].Bias, 6);
	}

	[Fact]
	public void Sort_OrientBackward_OrdersByBiasDescending()
	{
		List<CaliperEdgeEdge> sorted = CaliperEdgeAlgorithm.Sort(Sample(), 3);

		Assert.Equal(10, sorted[0].Bias, 6);
		Assert.Equal(-20, sorted[3].Bias, 6);
	}

	[Fact]
	public void Sort_UnknownType_Throws()
	{
		Assert.Throws<NotSupportedException>(() => CaliperEdgeAlgorithm.Sort(Sample(), 9));
	}

	[Fact]
	public void Run_InvalidPolarity_ThrowsBeforeTouchingImage()
	{
		CaliperEdgeOptions options = new CaliperEdgeOptions
		{
			EdgePolarity = 7,
			FindMode = 1,
			FindOrient = 1
		};

		Assert.Throws<NotSupportedException>(() => CaliperEdgeAlgorithm.Run(
			new ImageData(), new CaliperEdgeBox(10, 10, 20, 20, 0), options));
	}

	[Fact]
	public void Run_InvalidFindMode_ThrowsBeforeTouchingImage()
	{
		CaliperEdgeOptions options = new CaliperEdgeOptions
		{
			EdgePolarity = 3,
			FindMode = 0,
			FindOrient = 1
		};

		Assert.Throws<NotSupportedException>(() => CaliperEdgeAlgorithm.Run(
			new ImageData(), new CaliperEdgeBox(10, 10, 20, 20, 0), options));
	}

	[Fact]
	public void Run_InvalidFindOrient_ThrowsBeforeTouchingImage()
	{
		CaliperEdgeOptions options = new CaliperEdgeOptions
		{
			EdgePolarity = 3,
			FindMode = 1,
			FindOrient = 9
		};

		Assert.Throws<NotSupportedException>(() => CaliperEdgeAlgorithm.Run(
			new ImageData(), new CaliperEdgeBox(10, 10, 20, 20, 0), options));
	}

	[Fact]
	public void Run_EmptyRoi_Throws()
	{
		CaliperEdgeOptions options = new CaliperEdgeOptions
		{
			EdgePolarity = 3,
			FindMode = 1,
			FindOrient = 1
		};

		Assert.Throws<InvalidOperationException>(() => CaliperEdgeAlgorithm.Run(
			new ImageData(), new CaliperEdgeBox(10, 10, 0, 20, 0), options));
	}
}
