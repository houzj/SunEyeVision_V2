using System;
using System.Collections.Generic;
using HalconDotNet;

namespace SunEyeVision.Tool.MultiPointAlign;

/// <summary>
/// 点集对位算法（原厂 Calculation/IMVSMultiPointAlignModu，算法实现为 MVDAlgorithmSDK 的 MVDPointSetAlignCpp.dll）。
///
/// 原厂帮助《点集对位》：与单点对位功能相似，「原理与单点对位大同小异，仅是一对点和多对点的差别」；
/// 输入 2~8 对（示教点、运行点），输出运行点对位到示教点所需的 ΔX / ΔY / Δθ（顺时针为正）。
/// 实现用 HALCON <c>vector_to_rigid</c> 对点对做刚体（旋转+平移）最小二乘拟合，再用
/// <c>hom_mat2d_to_affine_par</c> 取旋转角与平移量；1 对时该解法退化为原厂单点对位公式
/// Δθ=θ1−θ2、Δx=x1−(cosΔθ·x2−sinΔθ·y2)、Δy=y1−(sinΔθ·x2+cosΔθ·y2)，与单点对位工具同源。
///
/// 未确认（已登记差异）：MVD_Algorithm.dll 内部对多点的角度估计是否就是最小二乘刚体拟合，未反编译证实；
/// 单点对位的闭式公式已由原厂帮助给出，本实现在 N=1 时与之一致。
/// </summary>
internal static class MultiPointAlignAlgorithm
{
	/// <summary>执行点集对位，返回 ΔX / ΔY / Δθ。</summary>
	public static MultiPointAlignOutcome Run(IReadOnlyList<MultiPointAlignPair> pairs)
	{
		if (pairs == null || pairs.Count < 2)
		{
			throw new InvalidOperationException(
				$"点集对位至少需要 2 对点（当前 {(pairs == null ? 0 : pairs.Count)} 对）：" +
				"原厂 ProcessAlg(0x18000b8d0) 在点数不大于 1 时返回 0xE0000001");
		}

		HTuple objectX = new HTuple();
		HTuple objectY = new HTuple();
		HTuple targetX = new HTuple();
		HTuple targetY = new HTuple();
		for (int i = 0; i < pairs.Count; i++)
		{
			objectX = objectX.TupleConcat(pairs[i].ObjectX);
			objectY = objectY.TupleConcat(pairs[i].ObjectY);
			targetX = targetX.TupleConcat(pairs[i].TargetX);
			targetY = targetY.TupleConcat(pairs[i].TargetY);
		}

		HTuple homMat2D;
		try
		{
			HOperatorSet.VectorToRigid(objectX, objectY, targetX, targetY, out homMat2D);
		}
		catch (HalconException ex)
		{
			throw new InvalidOperationException(
				$"点集对位刚体拟合失败（点对退化：重合点或共线点）：{ex.Message}", ex);
		}

		HOperatorSet.HomMat2dToAffinePar(
			homMat2D,
			out HTuple scaleX,
			out HTuple scaleY,
			out HTuple phi,
			out HTuple theta,
			out HTuple translateX,
			out HTuple translateY);

		// 刚体拟合的缩放因子恒为 1；不参与输出（原厂输出端口只有 ΔX / ΔY / Δθ）。
		_ = scaleX;
		_ = scaleY;
		return new MultiPointAlignOutcome(translateX.D, translateY.D, phi.D, theta.D);
	}
}

/// <summary>一对点：运行点（对象点）与示教点（目标点）。</summary>
internal readonly struct MultiPointAlignPair
{
	public MultiPointAlignPair(double objectX, double objectY, double targetX, double targetY)
	{
		ObjectX = objectX;
		ObjectY = objectY;
		TargetX = targetX;
		TargetY = targetY;
	}

	public double ObjectX { get; }

	public double ObjectY { get; }

	public double TargetX { get; }

	public double TargetY { get; }
}

/// <summary>点集对位结果（输出端口 DeltaX / DeltaY / DeltaTheta）。</summary>
internal readonly struct MultiPointAlignOutcome
{
	public MultiPointAlignOutcome(double deltaX, double deltaY, double deltaTheta, double shear)
	{
		DeltaX = deltaX;
		DeltaY = deltaY;
		DeltaTheta = deltaTheta;
		Shear = shear;
	}

	public double DeltaX { get; }

	public double DeltaY { get; }

	public double DeltaTheta { get; }

	/// <summary>刚体拟合不应产生剪切；保留该值供自测断言（恒为 0）。</summary>
	public double Shear { get; }
}
