using System;
using HalconDotNet;

namespace SunEyeVision.Tool.SinglePointAlign;

/// <summary>
/// 单点对位算法（原厂 Calculation/IMVSSinglePointAlignModu，算法实现为 MVDAlgorithmSDK 的 MVDSinglePointAlignCpp.dll）。
///
/// 公式取原厂帮助《单点对位 · 模块原理》：
///   Δθ = θ1 − θ2（归一化到 -π~π；θ1 = 示教点/目标点，θ2 = 运行点/对象点）
///   Δx = x1 − (cosΔθ·x2 − sinΔθ·y2)
///   Δy = y1 − (sinΔθ·x2 + cosΔθ·y2)
/// 即「先按 Δθ 旋转运行点，再求它到示教点的平移量」。
///
/// 实现用 HALCON 齐次矩阵做「旋转 + 求差」（rule-014：只用 HOperatorSet 静态算子）。
/// 角度单位随输入：原厂模块把四个输入端口值原样交给算法（CIMVSSinglePointAlignModu::GetProcessInput 0x180009ea0
/// 无度/弧度换算），SDK 示例（MVDAlgorithmSDK/Samples/.../SinglePointAlignCsDemo/Program.cs）用弧度；
/// 因此 Δθ 与输入同单位，本实现不做换算。
/// </summary>
internal static class SinglePointAlignAlgorithm
{
	/// <summary>执行单点对位，返回 ΔX / ΔY / Δθ。</summary>
	public static SinglePointAlignOutcome Run(SinglePointAlignInput input)
	{
		double deltaTheta = NormalizeToPi(input.TargetAngle - input.ObjectAngle);

		HOperatorSet.HomMat2dIdentity(out HTuple identity);
		HOperatorSet.HomMat2dRotate(identity, deltaTheta, 0.0, 0.0, out HTuple rotate);
		HOperatorSet.AffineTransPoint2d(rotate, input.ObjectX, input.ObjectY, out HTuple rotatedX, out HTuple rotatedY);

		return new SinglePointAlignOutcome(
			input.TargetX - rotatedX.D,
			input.TargetY - rotatedY.D,
			deltaTheta);
	}

	/// <summary>把角度归一化到 [-π, π)（原厂帮助：Δθ 公式中的角度会被归一化至 -π~π）。</summary>
	public static double NormalizeToPi(double angle)
	{
		const double TwoPi = 2.0 * Math.PI;
		double wrapped = (angle + Math.PI) % TwoPi;
		if (wrapped < 0.0)
		{
			wrapped += TwoPi;
		}
		return wrapped - Math.PI;
	}
}

/// <summary>单点对位输入（四个端口值）。</summary>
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

/// <summary>单点对位结果（输出端口 DeltaX / DeltaY / DeltaTheta）。</summary>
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
