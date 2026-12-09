using System;
using SunEyeVision.Tool.SinglePointAlign;
using Xunit;

namespace SunEyeVision.Tool.SinglePointAlign.Tests;

/// <summary>
/// 单点对位自测。契约来源：
/// 原厂帮助《单点对位 · 模块原理》（Δθ=θ1−θ2 归一化；Δx=x1−(cosΔθ·x2−sinΔθ·y2)；
/// Δy=y1−(sinΔθ·x2+cosΔθ·y2)），
/// 原厂核心 MVDSinglePointAlignCpp.dll 直调探针（artifacts/vm-evidence/singlepoint-probe/）：
/// 角度单位为度，归一化区间 (-180, 180]（180 与 -180 均输出 180，190 → -170），
/// 用例 ia=90、对象点 (10,0)、ta=0 → Δθ=-90、Δ=(0,10)。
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
	public void Run_ProbeCase_ObjectAngle90Degrees_ReturnsMinus90AndDy10()
	{
		// 原厂探针实测：对象点 (10,0)、对象角 90、示教点 (0,0)、示教角 0
		// → Δθ=-90 度，运行点旋转后 (0,-10)，Δ=(0,0)-(0,-10)=(0,10)。
		// 若还把角度当弧度喂 HALCON，ΔY 不会是 10，这条同时锁死「度 → 弧度」换算。
		SinglePointAlignOutcome outcome = SinglePointAlignAlgorithm.Run(
			new SinglePointAlignInput(0.0, 0.0, 0.0, 10.0, 0.0, 90.0));

		Assert.Equal(-90.0, outcome.DeltaTheta, Tolerance);
		Assert.Equal(0.0, outcome.DeltaX, 1e-4);
		Assert.Equal(10.0, outcome.DeltaY, 1e-4);
	}

	[Fact]
	public void Run_TargetAngle90_Outputs90DegreesAndRotatesObjectBy90Degrees()
	{
		// Δθ = 90 度：运行点 (10,0) 旋转后 (0,10)，Δ = 示教点 (0,0) − (0,10)。
		SinglePointAlignOutcome outcome = SinglePointAlignAlgorithm.Run(
			new SinglePointAlignInput(0.0, 0.0, 90.0, 10.0, 0.0, 0.0));

		Assert.Equal(90.0, outcome.DeltaTheta, Tolerance);
		Assert.Equal(0.0, outcome.DeltaX, 1e-4);
		Assert.Equal(-10.0, outcome.DeltaY, 1e-4);
	}

	[Fact]
	public void Run_ClampsThetaAcrossPlusMinus180()
	{
		// 目标角 179.9、对象角 -179.9：差 359.8 度，归一化到 (-180, 180] 后是 -0.2。
		SinglePointAlignOutcome outcome = SinglePointAlignAlgorithm.Run(
			new SinglePointAlignInput(0.0, 0.0, 179.9, 0.0, 0.0, -179.9));

		Assert.Equal(-0.2, outcome.DeltaTheta, 1e-9);
		Assert.InRange(outcome.DeltaTheta, -180.0, 180.0);
	}

	[Fact]
	public void NormalizeTo180Degrees_MatchesProbeRange()
	{
		// 原厂探针：180 与 -180 都回 180；190 → -170；-190 → 170；整圈回 0。
		Assert.Equal(0.0, SinglePointAlignAlgorithm.NormalizeTo180Degrees(360.0), Tolerance);
		Assert.Equal(0.0, SinglePointAlignAlgorithm.NormalizeTo180Degrees(-360.0), Tolerance);
		Assert.Equal(180.0, SinglePointAlignAlgorithm.NormalizeTo180Degrees(180.0), Tolerance);
		Assert.Equal(180.0, SinglePointAlignAlgorithm.NormalizeTo180Degrees(-180.0), Tolerance);
		Assert.Equal(-170.0, SinglePointAlignAlgorithm.NormalizeTo180Degrees(190.0), Tolerance);
		Assert.Equal(170.0, SinglePointAlignAlgorithm.NormalizeTo180Degrees(-190.0), Tolerance);
	}

	[Fact]
	public void Run_RotationAndTranslation_CombinesBothInDegrees()
	{
		// Δθ = 30 度；运行点 (3,4) 旋转后 = (3cos30°−4sin30°, 3sin30°+4cos30°)。
		double deltaThetaDegrees = 30.0;
		double deltaThetaRadians = deltaThetaDegrees * Math.PI / 180.0;
		double objectX = 3.0;
		double objectY = 4.0;
		double rotatedX = Math.Cos(deltaThetaRadians) * objectX - Math.Sin(deltaThetaRadians) * objectY;
		double rotatedY = Math.Sin(deltaThetaRadians) * objectX + Math.Cos(deltaThetaRadians) * objectY;

		SinglePointAlignOutcome outcome = SinglePointAlignAlgorithm.Run(
			new SinglePointAlignInput(11.0, -7.0, deltaThetaDegrees, objectX, objectY, 0.0));

		Assert.Equal(11.0 - rotatedX, outcome.DeltaX, 1e-9);
		Assert.Equal(-7.0 - rotatedY, outcome.DeltaY, 1e-9);
		Assert.Equal(deltaThetaDegrees, outcome.DeltaTheta, 1e-9);
	}
}
