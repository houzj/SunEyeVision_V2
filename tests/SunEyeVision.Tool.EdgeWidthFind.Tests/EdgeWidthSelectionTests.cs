using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.EdgeWidthFind;
using Xunit;

namespace SunEyeVision.Tool.EdgeWidthFind.Tests;

/// <summary>
/// 间距检测纯逻辑自测。
/// 口径来源：IMVSEdgeWidthFindModuAlgorithmTab.xml
///   · FindMode 0x1..0x9（:163-223）、SortType 0x0..0x3（:127-158）、FindOrient 0x1..0x2（:400-419）。
///   · 区间参数：EdgeWidth / Edge0PointX|Y / Edge1PointX|Y 各自 Enable+Low+High（:496-830）。
/// </summary>
public class EdgeWidthSelectionTests
{
	private static EdgeWidthPair Pair(double width, double score, double bias0)
	{
		return new EdgeWidthPair
		{
			Point0 = new EdgeWidthPoint(10, 20),
			Point1 = new EdgeWidthPoint(30, 20),
			Line0 = new EdgeWidthLine(0, 20, 20, 20, 0),
			Line1 = new EdgeWidthLine(10, 20, 40, 20, 0),
			Width = width,
			Score = score,
			Polarity0 = 1,
			Polarity1 = 2,
			Bias0 = bias0,
			Bias1 = bias0 + width,
			Status = 1
		};
	}

	private static List<EdgeWidthPair> Sample()
	{
		return new List<EdgeWidthPair>
		{
			Pair(12, 0.40, -5),
			Pair(25, 0.90, 10),
			Pair(4, 0.60, 2),
			Pair(40, 0.20, -20)
		};
	}

	[Fact]
	public void Pick_Widest_ReturnsLargestWidth()
	{
		List<EdgeWidthPair> picked = EdgeWidthFindAlgorithm.Pick(Sample(), new EdgeWidthOptions { FindMode = 1 });

		Assert.Single(picked);
		Assert.Equal(40, picked[0].Width, 6);
	}

	[Fact]
	public void Pick_Narrowest_ReturnsSmallestWidth()
	{
		List<EdgeWidthPair> picked = EdgeWidthFindAlgorithm.Pick(Sample(), new EdgeWidthOptions { FindMode = 2 });

		Assert.Single(picked);
		Assert.Equal(4, picked[0].Width, 6);
	}

	[Fact]
	public void Pick_Strongest_ReturnsHighestScore()
	{
		List<EdgeWidthPair> picked = EdgeWidthFindAlgorithm.Pick(Sample(), new EdgeWidthOptions { FindMode = 3 });

		Assert.Single(picked);
		Assert.Equal(0.90, picked[0].Score, 6);
	}

	[Fact]
	public void Pick_Worst_ReturnsLowestScore()
	{
		List<EdgeWidthPair> picked = EdgeWidthFindAlgorithm.Pick(Sample(), new EdgeWidthOptions { FindMode = 4 });

		Assert.Single(picked);
		Assert.Equal(0.20, picked[0].Score, 6);
	}

	[Fact]
	public void Pick_First_ReturnsSmallestBias()
	{
		List<EdgeWidthPair> picked = EdgeWidthFindAlgorithm.Pick(Sample(), new EdgeWidthOptions { FindMode = 5 });

		Assert.Single(picked);
		Assert.Equal(-20, picked[0].Bias0, 6);
	}

	[Fact]
	public void Pick_Last_ReturnsLargestBias()
	{
		List<EdgeWidthPair> picked = EdgeWidthFindAlgorithm.Pick(Sample(), new EdgeWidthOptions { FindMode = 6 });

		Assert.Single(picked);
		Assert.Equal(10, picked[0].Bias0, 6);
	}

	[Fact]
	public void Pick_Nearest_ReturnsWidthClosestToIdeaWidth()
	{
		List<EdgeWidthPair> picked = EdgeWidthFindAlgorithm.Pick(Sample(),
			new EdgeWidthOptions { FindMode = 7, IdeaWidth = 10 });

		Assert.Single(picked);
		Assert.Equal(12, picked[0].Width, 6);
	}

	[Fact]
	public void Pick_Farthest_ReturnsWidthFarthestFromIdeaWidth()
	{
		List<EdgeWidthPair> picked = EdgeWidthFindAlgorithm.Pick(Sample(),
			new EdgeWidthOptions { FindMode = 8, IdeaWidth = 10 });

		Assert.Single(picked);
		Assert.Equal(40, picked[0].Width, 6);
	}

	[Fact]
	public void Pick_All_KeepsEveryPair()
	{
		List<EdgeWidthPair> picked = EdgeWidthFindAlgorithm.Pick(Sample(), new EdgeWidthOptions { FindMode = 9 });

		Assert.Equal(4, picked.Count);
	}

	[Fact]
	public void Sort_ScoreDescend_OrdersByScoreDescending()
	{
		List<EdgeWidthPair> sorted = EdgeWidthFindAlgorithm.Sort(Sample(), 0);

		Assert.Equal(0.90, sorted[0].Score, 6);
		Assert.Equal(0.20, sorted[3].Score, 6);
	}

	[Fact]
	public void Sort_ScoreAscend_OrdersByScoreAscending()
	{
		List<EdgeWidthPair> sorted = EdgeWidthFindAlgorithm.Sort(Sample(), 1);

		Assert.Equal(0.20, sorted[0].Score, 6);
		Assert.Equal(0.90, sorted[3].Score, 6);
	}

	[Fact]
	public void Sort_OrientForward_OrdersByBiasAscending()
	{
		List<EdgeWidthPair> sorted = EdgeWidthFindAlgorithm.Sort(Sample(), 2);

		Assert.Equal(-20, sorted[0].Bias0, 6);
		Assert.Equal(10, sorted[3].Bias0, 6);
	}

	[Fact]
	public void Sort_OrientBackward_OrdersByBiasDescending()
	{
		List<EdgeWidthPair> sorted = EdgeWidthFindAlgorithm.Sort(Sample(), 3);

		Assert.Equal(10, sorted[0].Bias0, 6);
		Assert.Equal(-20, sorted[3].Bias0, 6);
	}

	[Fact]
	public void Sort_UnknownType_Throws()
	{
		Assert.Throws<NotSupportedException>(() => EdgeWidthFindAlgorithm.Sort(Sample(), 9));
	}

	[Fact]
	public void JudgePair_WidthOutsideRange_Fails()
	{
		EdgeWidthOptions options = new EdgeWidthOptions
		{
			EdgeWidthLimitEnable = true,
			EdgeWidthLimitLow = 5,
			EdgeWidthLimitHigh = 20
		};

		Assert.True(EdgeWidthFindAlgorithm.JudgePair(Pair(12, 0.5, 0), options));
		Assert.False(EdgeWidthFindAlgorithm.JudgePair(Pair(25, 0.5, 0), options));
		Assert.False(EdgeWidthFindAlgorithm.JudgePair(Pair(4, 0.5, 0), options));
	}

	[Fact]
	public void JudgePair_PointLimitsApplyPerEdge()
	{
		EdgeWidthOptions options = new EdgeWidthOptions
		{
			Edge0PointXLimitEnable = true,
			Edge0PointXLimitLow = 0,
			Edge0PointXLimitHigh = 15,
			Edge1PointYLimitEnable = true,
			Edge1PointYLimitLow = 0,
			Edge1PointYLimitHigh = 25
		};
		EdgeWidthPair pair = Pair(10, 0.5, 0);

		Assert.True(EdgeWidthFindAlgorithm.JudgePair(pair, options));

		pair.Point0 = new EdgeWidthPoint(20, 20);
		Assert.False(EdgeWidthFindAlgorithm.JudgePair(pair, options));

		pair.Point0 = new EdgeWidthPoint(10, 20);
		pair.Point1 = new EdgeWidthPoint(30, 40);
		Assert.False(EdgeWidthFindAlgorithm.JudgePair(pair, options));
	}

	[Fact]
	public void JudgePair_DisabledLimits_AlwaysPass()
	{
		Assert.True(EdgeWidthFindAlgorithm.JudgePair(Pair(-1, 0, 0), new EdgeWidthOptions()));
	}

	[Fact]
	public void InBlindArea_DetectsInsideAndOutsideTriangle()
	{
		List<(float[] Xs, float[] Ys)> areas = new List<(float[] Xs, float[] Ys)>
		{
			(new[] { 0f, 10f, 0f }, new[] { 0f, 0f, 10f })
		};

		Assert.True(EdgeWidthFindAlgorithm.InBlindArea(1, 1, areas));
		Assert.False(EdgeWidthFindAlgorithm.InBlindArea(8, 8, areas));
		Assert.False(EdgeWidthFindAlgorithm.InBlindArea(1, 1, new List<(float[], float[])>()));
	}

	[Theory]
	[InlineData(7, 3, 1)]
	[InlineData(3, 9, 1)]
	[InlineData(1, 1, 9)]
	[InlineData(1, 1, 3)]
	public void Run_InvalidEnum_ThrowsBeforeTouchingImage(int edge0Polarity, int edge1Polarity, int findOrient)
	{
		EdgeWidthOptions options = new EdgeWidthOptions
		{
			FindMode = findOrient == 9 ? 9 : 1,
			FindOrient = findOrient,
			Edge0Polarity = edge0Polarity,
			Edge1Polarity = edge1Polarity
		};

		Assert.ThrowsAny<Exception>(() => EdgeWidthFindAlgorithm.Run(
			new ImageData(), new EdgeWidthBox(10, 10, 20, 20, 0), null, options));
	}

	[Fact]
	public void Run_InvalidBox_ThrowsBeforeTouchingImage()
	{
		EdgeWidthOptions options = new EdgeWidthOptions
		{
			FindMode = 1,
			FindOrient = 1,
			Edge0Polarity = 3,
			Edge1Polarity = 3
		};

		Assert.Throws<InvalidOperationException>(() => EdgeWidthFindAlgorithm.Run(
			new ImageData(), new EdgeWidthBox(10, 10, 0, 20, 0), null, options));
	}
}
