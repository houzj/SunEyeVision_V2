using System;
using SunEyeVision.Tool.SinglePointAlign;
using Xunit;

namespace SunEyeVision.Tool.SinglePointAlign.Tests;

/// <summary>
/// 单点对位自测。契约来源：
/// 原厂帮助《单点对位 · 模块原理》（Δθ=θ1−θ2 归一化到 -π~π；
/// Δx=x1−(cosΔθ·x2−sinΔθ·y2)；Δy=y1−(sinΔθ·x2+cosΔθ·y2)），
/// 原厂模块 GetProcessInput 0x180009ea0（六个 float 原样交给算法，无单位换算）。
/// 断言写成「输入 → 期望输出」，容差 1e-9。
/// </summary>
public class SinglePointAlignAlgorithmTests
{
	private const double Tolerance = 1e-9;

	[Fact]
	public void Run_NoRotation_ReturnsPureTranslation()
	{
		SinglePointAlignOutcome outcome = SinglePointAlignAlgorithm.Run(
			new SinglePointAlignInput(100.0, 50.0, 0.0, 40.0, 20.0, 0.0));

		Assert.Equal(60.0, outcome.DeltaX, Tolerance);
		Assert.Equal(30.0, outcome.DeltaY, Tolerance);
		Assert.Equal(0.0, outcome.DeltaTheta, Tolerance);
	}

	[Fact]
	public void Run_QuarterTurn_SubtractsRotatedObjectPoint()
	{
		// Δθ = π/2：运行点(10,0) 旋转后变成 (0,10)，Δ = 示教点(0,0) − (0,10)。
		SinglePointAlignOutcome outcome = SinglePointAlignAlgorithm.Run(
			new SinglePointAlignInput(0.0, 0.0, Math.PI / 2.0, 10.0, 0.0, 0.0));

		Assert.Equal(Math.PI / 2.0, outcome.DeltaTheta, Tolerance);
		Assert.Equal(0.0, outcome.DeltaX, Tolerance);
		Assert.Equal(-10.0, outcome.DeltaY, Tolerance);
	}

	[Fact]
	public void Run_ClampsThetaIntoPiRange()
	{
		// 目标角 -π+0.1、对象角 π-0.1：差值为 -2π+0.2，归一化到 [-π, π) 后应是 0.2。
		double targetAngle = -Math.PI + 0.1;
		double objectAngle = Math.PI - 0.1;
		SinglePointAlignOutcome outcome = SinglePointAlignAlgorithm.Run(
			new SinglePointAlignInput(0.0, 0.0, targetAngle, 0.0, 0.0, objectAngle));

		Assert.Equal(0.2, outcome.DeltaTheta, Tolerance);
		Assert.InRange(outcome.DeltaTheta, -Math.PI, Math.PI);
	}

	[Fact]
	public void NormalizeToPi_WrapsFullTurnToZero()
	{
		Assert.Equal(0.0, SinglePointAlignAlgorithm.NormalizeToPi(2.0 * Math.PI), Tolerance);
		Assert.Equal(0.0, SinglePointAlignAlgorithm.NormalizeToPi(-2.0 * Math.PI), Tolerance);
		// 归一化区间取 [-π, π)：π 落在负边界。
		Assert.Equal(-Math.PI, SinglePointAlignAlgorithm.NormalizeToPi(Math.PI), Tolerance);
	}

	[Fact]
	public void Run_RotationAndTranslation_CombinesBoth()
	{
		// Δθ = 0.5；运行点 (3,4) 旋转后 = (3cos0.5−4sin0.5, 3sin0.5+4cos0.5)。
		double deltaTheta = 0.5;
		double objectX = 3.0;
		double objectY = 4.0;
		double rotatedX = Math.Cos(deltaTheta) * objectX - Math.Sin(deltaTheta) * objectY;
		double rotatedY = Math.Sin(deltaTheta) * objectX + Math.Cos(deltaTheta) * objectY;

		SinglePointAlignOutcome outcome = SinglePointAlignAlgorithm.Run(
			new SinglePointAlignInput(11.0, -7.0, deltaTheta, objectX, objectY, 0.0));

		Assert.Equal(11.0 - rotatedX, outcome.DeltaX, 1e-9);
		Assert.Equal(-7.0 - rotatedY, outcome.DeltaY, 1e-9);
		Assert.Equal(deltaTheta, outcome.DeltaTheta, 1e-9);
	}
}
