using System;
using HalconDotNet;

namespace SunEyeVision.Tool.SinglePointAlign;

/// <summary>
/// 单点对位算法（原厂 Calculation/IMVSSinglePointAlignModu，算法实现为 MVDAlgorithmSDK 的 MVDSinglePointAlignCpp.dll）。
///
/// 公式取原厂帮助《单点对位 · 模块原理》：
///   Δθ = θ1 − θ2（归一化到 (-180, 180]；θ1 = 示教点/目标点，θ2 = 运行点/对象点）
///   Δx = x1 − (cosΔθ·x2 − sinΔθ·y2)
///   Δy = y1 − (sinΔθ·x2 + cosΔθ·y2)
/// 即「先按 Δθ 旋转运行点，再求它到示教点的平移量」。
///
/// 角度单位为「度」，以原厂核心为准：直调 MVDSinglePointAlignCpp.dll 的探针
/// （artifacts/vm-evidence/singlepoint-probe/probe.cpp，2026-12-09）证实端口入参与结果均为度——
/// 对象点 (10,0)、对象角 90、示教点 (0,0)、示教角 0 → Δθ=-90、Δ=(0,10)；
/// θ 传 180 与 -180 都输出 180，190 → -170，即归一化区间为 (-180, 180]。
/// SDK 示例（MVDAlgorithmSDK/Samples/.../SinglePointAlignCsDemo/Program.cs）按弧度书写，
/// 那是示例口径而非模块口径；原厂模块 GetProcessInput(0x180009ea0) 原样透传端口 float，不做换算。
///
/// 实现用 HALCON 齐次矩阵做「旋转 + 求差」（rule-014：只用 HOperatorSet 静态算子）。
/// HALCON HomMat2dRotate 的角度参数是弧度，度→弧度的换算只发生在调用 HALCON 之前。
/// </summary>
internal static class SinglePointAlignAlgorithm
{
	/// <summary>度 → 弧度的换算因子（只用于喂 HALCON 算子）。</summary>
	private const double DegreesToRadians = Math.PI / 180.0;

	/// <summary>执行单点对位，返回 ΔX / ΔY / Δθ（度）。</summary>
	public static SinglePointAlignOutcome Run(SinglePointAlignInput input)
	{
		double deltaTheta = NormalizeTo180Degrees(input.TargetAngle - input.ObjectAngle);

		HOperatorSet.HomMat2dIdentity(out HTuple identity);
		HOperatorSet.HomMat2dRotate(identity, deltaTheta * DegreesToRadians, 0.0, 0.0, out HTuple rotate);
		HOperatorSet.AffineTransPoint2d(rotate, input.ObjectX, input.ObjectY, out HTuple rotatedX, out HTuple rotatedY);

		return new SinglePointAlignOutcome(
			input.TargetX - rotatedX.D,
			input.TargetY - rotatedY.D,
			deltaTheta);
	}

	/// <summary>
	/// 把角度（度）归一化到 (-180, 180]。区间取原厂探针实测口径：
	/// 180 与 -180 都输出 180，190 → -170，-190 → 170。
	/// </summary>
	public static double NormalizeTo180Degrees(double angle)
	{
		const double HalfTurn = 180.0;
		const double FullTurn = 360.0;
		double wrapped = angle % FullTurn;
		if (wrapped > HalfTurn)
		{
			wrapped -= FullTurn;
		}
		else if (wrapped <= -HalfTurn)
		{
			wrapped += FullTurn;
		}
		return wrapped;
	}
}

/// <summary>单点对位输入（四个端口值；两个角度端口单位均为度）。</summary>
internal readonly struct SinglePointAlignInput
{
	public SinglePointAlignInput(
		double targetX, double targetY, double targetAngle,
		double objectX, double objectY, double objectAngle)
	{
		TargetX = targetX;
		TargetY = targetY;
		TargetAngle = targetAngle;
		ObjectX = objectX;
		ObjectY = objectY;
		ObjectAngle = objectAngle;
	}

	public double TargetX { get; }

	public double TargetY { get; }

	public double TargetAngle { get; }

	public double ObjectX { get; }

	public double ObjectY { get; }

	public double ObjectAngle { get; }
}

/// <summary>单点对位结果（输出端口 DeltaX / DeltaY / DeltaTheta；DeltaTheta 单位为度，取值 (-180, 180]）。</summary>
internal readonly struct SinglePointAlignOutcome
{
	public SinglePointAlignOutcome(double deltaX, double deltaY, double deltaTheta)
	{
		DeltaX = deltaX;
		DeltaY = deltaY;
		DeltaTheta = deltaTheta;
	}

	public double DeltaX { get; }

	public double DeltaY { get; }

	public double DeltaTheta { get; }
}
