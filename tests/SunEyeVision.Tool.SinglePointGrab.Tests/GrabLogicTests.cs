using System;
using System.Collections.Generic;
using SunEyeVision.Tool.SinglePointGrab;
using Xunit;

namespace SunEyeVision.Tool.SinglePointGrab.Tests;

public class GrabLogicTests
{
	private static readonly double[] Identity = { 1, 0, 0, 0, 1, 0, 0, 0, 1 };

	[Fact]
	public void TranslationMode_OffsetsRunFromReferenceAndAddsToTeach()
	{
		GrabAlgorithm.Output result = GrabAlgorithm.Run(new GrabAlgorithm.Input(
			Identity, GrabAlgorithm.CalibTypeTrans, 1.0,
			10, 20, 30,
			0, 0, 10,
			100, 200, 5,
			0, 0, 0));

		Assert.Equal(10.0, result.OffsetX, 6);
		Assert.Equal(20.0, result.OffsetY, 6);
		Assert.Equal(20.0, result.OffsetR, 6);
		Assert.Equal(110.0, result.AbssetX, 6);
		Assert.Equal(220.0, result.AbssetY, 6);
		Assert.Equal(25.0, result.AbssetR, 6);
	}

	[Fact]
	public void RotationMode_UsesSnapPointAndDeterminantSign()
	{
		// 原厂 0x18000DD20 CalibType=1 分支：offset = (W-Wref) + (I-R(θ))·(W+S-T)，θ = sign·(runA-refA)。
		GrabAlgorithm.Output result = GrabAlgorithm.Run(new GrabAlgorithm.Input(
			Identity, GrabAlgorithm.CalibTypeTransRotate, 1.0,
			10, 20, 30,
			0, 0, 0,
			100, 200, 5,
			0, 0, 0));

		Assert.Equal(-92.05771, result.OffsetX, 4);
		Assert.Equal(40.88457, result.OffsetY, 4);
		Assert.Equal(30.0, result.OffsetR, 6);
		Assert.Equal(7.94229, result.AbssetX, 4);
		Assert.Equal(240.88457, result.AbssetY, 4);
	}

	[Fact]
	public void RotationMode_SnapDeltaAngleScalesReportedAngle()
	{
		GrabAlgorithm.Output result = GrabAlgorithm.Run(new GrabAlgorithm.Input(
			Identity, GrabAlgorithm.CalibTypeTransRotate, 2.0,
			0, 0, 15,
			0, 0, 0,
			0, 0, 0,
			0, 0, 0));

		Assert.Equal(30.0, result.OffsetR, 6);
	}

	[Fact]
	public void NegativeDeterminant_FlipsRotationDirection()
	{
		double[] mirrored = { -1, 0, 0, 0, 1, 0, 0, 0, 1 };
		Assert.Equal(-1, CalibMatrix.DirectionSign(mirrored));
		GrabAlgorithm.Output result = GrabAlgorithm.Run(new GrabAlgorithm.Input(
			mirrored, GrabAlgorithm.CalibTypeTransRotate, 1.0,
			0, 0, 90,
			0, 0, 0,
			0, 0, 0,
			0, 0, 0));
		// θ=-90：R(θ)(0,0)=(0,0)，偏移角仍为 +90（角度差不受 sign 影响）。
		Assert.Equal(90.0, result.OffsetR, 6);
		Assert.Equal(0.0, result.OffsetX, 6);
	}

	[Fact]
	public void SnapRotation_AccumulatesAndRotatesImagePoint()
	{
		double x = 10, y = 0, angle = 5, accumulated = 2;
		GrabAlgorithm.ApplySnapRotation(ref x, ref y, ref angle, 3, ref accumulated);
		Assert.Equal(6.0, accumulated, 6); // 3 × 上一帧 2
		Assert.Equal(10.0 * Math.Cos(6 * Math.PI / 180), x, 6);
		Assert.Equal(5.0 + 6.0, angle, 6);
	}
}
