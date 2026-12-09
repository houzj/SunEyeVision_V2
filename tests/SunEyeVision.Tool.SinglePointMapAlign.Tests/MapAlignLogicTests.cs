using System;
using SunEyeVision.Tool.SinglePointMapAlign;
using Xunit;

namespace SunEyeVision.Tool.SinglePointMapAlign.Tests;

public class MapAlignLogicTests
{
	private static readonly double[] Identity = { 1, 0, 0, 0, 1, 0, 0, 0, 1 };

	[Fact]
	public void IdentityMatrices_OffsetIsTargetMinusObject()
	{
		MapAlignAlgorithm.Output result = MapAlignAlgorithm.Run(new MapAlignAlgorithm.Input(
			Identity, Identity,
			0, 0, 0,
			100, 50,
			0, 0, 1, 0,
			10, 20, 5,
			1.0));

		Assert.Equal(100.0, result.OffsetX, 6);
		Assert.Equal(50.0, result.OffsetY, 6);
		Assert.Equal(0.0, result.OffsetR, 6);
		Assert.Equal(110.0, result.AbssetX, 6);
		Assert.Equal(70.0, result.AbssetY, 6);
		Assert.Equal(5.0, result.AbssetR, 6);
		Assert.Equal(0.0, result.TargetAngle, 6);
	}

	[Fact]
	public void TargetPointGoesThroughMapThenNPointMatrix()
	{
		double[] map = { 1, 0, 10, 0, 1, 20, 0, 0, 1 };
		MapAlignAlgorithm.Output result = MapAlignAlgorithm.Run(new MapAlignAlgorithm.Input(
			Identity, map,
			0, 0, 0,
			100, 50,
			0, 0, 1, 0,
			0, 0, 0,
			1.0));

		Assert.Equal(110.0, result.OffsetX, 6);
		Assert.Equal(70.0, result.OffsetY, 6);
	}

	[Fact]
	public void TargetLineDirectionBecomesTargetAngle()
	{
		MapAlignAlgorithm.Output result = MapAlignAlgorithm.Run(new MapAlignAlgorithm.Input(
			Identity, Identity,
			0, 0, 0,
			10, 10,
			0, 0, 0, 1,
			0, 0, 0,
			1.0));

		Assert.Equal(90.0, result.TargetAngle, 6);
		Assert.Equal(90.0, result.OffsetR, 6);
		// offset = T − R(90)·O = (10,10) − (0,0)
		Assert.Equal(10.0, result.OffsetX, 6);
		Assert.Equal(10.0, result.OffsetY, 6);
	}

	[Fact]
	public void ObjectRotationIsCompensatedAroundOrigin()
	{
		// 目标角度 90、对象角度 0 → θ=90，R(90)·O 参与偏移：O=(10,0) → (0,10)
		MapAlignAlgorithm.Output result = MapAlignAlgorithm.Run(new MapAlignAlgorithm.Input(
			Identity, Identity,
			10, 0, 0,
			0, 0,
			0, 0, 0, 1,
			0, 0, 0,
			1.0));

		Assert.Equal(0.0, result.OffsetX, 5);
		Assert.Equal(-10.0, result.OffsetY, 5);
		Assert.Equal(90.0, result.OffsetR, 6);
	}

	[Fact]
	public void DegenerateTargetLine_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => MapAlignAlgorithm.Run(new MapAlignAlgorithm.Input(
			Identity, Identity,
			0, 0, 0,
			0, 0,
			5, 5, 5, 5,
			0, 0, 0,
			1.0)));
	}
}
