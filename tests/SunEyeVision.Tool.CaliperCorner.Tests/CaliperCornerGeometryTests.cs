using System.Collections.Generic;
using System;
using SunEyeVision.Tool.CaliperCorner;
using Xunit;

namespace SunEyeVision.Tool.CaliperCorner.Tests;

public class CaliperCornerGeometryTests
{
	[Fact]
	public void BuildCalipers_SpreadsAlongLongAxis_AtEqualFractions()
	{
		// 宽 200、高 100、角度 0：长轴=宽轴（水平），卡尺中心沿 X 均分。
		CaliperCornerBox box = new CaliperCornerBox(500, 400, 200, 100, 0);
		List<CaliperCornerCaliper> calipers = CaliperCornerAlgorithm.BuildCalipers(box, 4, 5);

		Assert.Equal(4, calipers.Count);
		Assert.Equal(new double[] { 440, 480, 520, 560 }, calipers.ConvertAll(c => Math.Round(c.CenterX, 6)).ToArray());
		Assert.All(calipers, caliper =>
		{
			Assert.Equal(400, caliper.CenterY, 6);
			Assert.Equal(0, caliper.AngleDegrees, 6);
			Assert.Equal(100, caliper.SearchLength, 6);
			Assert.Equal(5, caliper.Length, 6);
		});
	}

	[Fact]
	public void BuildCalipers_UsesHeightAxisAngle_WhenTallerThanWide()
	{
		// 宽 100、高 200、角度 10：长轴=高轴，直线走向=10+90=100°。
		CaliperCornerBox box = new CaliperCornerBox(300, 500, 100, 200, 10);
		List<CaliperCornerCaliper> calipers = CaliperCornerAlgorithm.BuildCalipers(box, 2, 5);

		Assert.Equal(2, calipers.Count);
		Assert.All(calipers, caliper => Assert.Equal(100, caliper.AngleDegrees, 6));
		double radians = 100 * Math.PI / 180d;
		double offset = (1d / 3d - 0.5d) * 200;
		Assert.Equal(300 + Math.Cos(radians) * offset, calipers[0].CenterX, 6);
		Assert.Equal(500 + Math.Sin(radians) * offset, calipers[0].CenterY, 6);
	}

	[Fact]
	public void BuildCalipers_RejectsInvalidCount()
	{
		CaliperCornerBox box = new CaliperCornerBox(10, 10, 10, 10, 0);
		Assert.Throws<InvalidOperationException>(() => CaliperCornerAlgorithm.BuildCalipers(box, 1, 5));
	}

	[Fact]
	public void Pick_ChoosesStrongestFirstAndLast()
	{
		double[] amplitudes = new double[] { 2, 9, 4 };
		double[] offsets = new double[] { 3, -1, 5 };
		Assert.Equal(1, CaliperCornerAlgorithm.Pick(1, amplitudes, offsets, 3));
		Assert.Equal(1, CaliperCornerAlgorithm.Pick(2, amplitudes, offsets, 3));
		Assert.Equal(2, CaliperCornerAlgorithm.Pick(3, amplitudes, offsets, 3));
		Assert.Throws<InvalidOperationException>(() => CaliperCornerAlgorithm.Pick(9, amplitudes, offsets, 3));
	}

	[Fact]
	public void TryIntersect_ComputesPerpendicularCrossing()
	{
		CaliperCornerLine horizontal = new CaliperCornerLine(0, 10, 100, 10, 0);
		CaliperCornerLine vertical = new CaliperCornerLine(30, 0, 30, 100, 90);

		Assert.True(CaliperCornerAlgorithm.TryIntersect(horizontal, vertical, out double x, out double y));
		Assert.Equal(30, x, 6);
		Assert.Equal(10, y, 6);
	}

	[Fact]
	public void TryIntersect_ReturnsFalseForParallelLines()
	{
		CaliperCornerLine left = new CaliperCornerLine(0, 0, 100, 0, 0);
		CaliperCornerLine right = new CaliperCornerLine(0, 5, 100, 5, 0);
		Assert.False(CaliperCornerAlgorithm.TryIntersect(left, right, out _, out _));
	}

	[Theory]
	[InlineData(0, 0)]
	[InlineData(180, 180)]
	[InlineData(-180, 180)]
	[InlineData(270, -90)]
	[InlineData(-270, 90)]
	[InlineData(45, 45)]
	public void NormalizeAngle_ClampsToHalfOpenTurn(double input, double expected)
	{
		Assert.Equal(expected, CaliperCornerAlgorithm.NormalizeAngle(input), 6);
	}

	[Fact]
	public void Judge_AppliesPointAndAngleLimits()
	{
		CaliperCornerOptions options = new CaliperCornerOptions
		{
			CornerPointXLimitEnable = true,
			CornerPointXLimitLow = 10,
			CornerPointXLimitHigh = 20,
			CornerPointYLimitEnable = true,
			CornerPointYLimitLow = 30,
			CornerPointYLimitHigh = 40,
			CornerAngleLimitEnable = true,
			CornerAngleLimitLow = -45,
			CornerAngleLimitHigh = 45
		};

		Assert.True(CaliperCornerAlgorithm.Judge(options, 15, 35, 20));
		Assert.False(CaliperCornerAlgorithm.Judge(options, 9, 35, 20));
		Assert.False(CaliperCornerAlgorithm.Judge(options, 15, 41, 20));
		Assert.False(CaliperCornerAlgorithm.Judge(options, 15, 35, 60));
	}
}
