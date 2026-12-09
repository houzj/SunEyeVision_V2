using System;
using System.Collections.Generic;
using HalconDotNet;

namespace SunEyeVision.Tool.MultiPointAlign;

/// <summary>
/// 点集对位算法（原厂 Calculation/IMVSMultiPointAlignModu，算法实现为 MVDAlgorithmSDK 的 MVDPointSetAlignCpp.dll）。
///
/// 原厂帮助《点集对位》：与单点对位功能相似，「原理与单点对位大同小异，仅是一对点和多对点的差别」；
/// 输入 2~8 对（示教点、运行点），输出运行点对位到示教点所需的 ΔX / ΔY / Δθ。
///
/// 角度单位为「度」，以原厂核心为准：直调 MVDPointSetAlignCpp.dll 的探针
/// （artifacts/vm-evidence/pointset-probe/probe_pointset.cpp，2026-12-09）证实结果 4 个 float 依次为
/// Δθ(度) / ΔX / ΔY / 保留，且 Δθ 与 HALCON 的 phi 同号同区间：
/// obj[(0,0),(10,0)] → tgt[(0,0),(0,10)] 输出 Δθ=90；tgt[(0,0),(0,-10)] 输出 −90；
/// 200° → −160、270° → −90、180° → 180（−180 与 180 是同一旋转，核心统一输出 180），
/// 即归一化区间 (−180, 180]；
/// 平移用例 obj → tgt 偏移 (5,3) 输出 (ΔX,ΔY)=(5,3)，与 HALCON translateX/translateY 同口径。
/// 原厂核心在点数不大于 1 时返回 0x80100004（psa.asm 0x180002544: <c>cmp eax,2</c>），
/// 因此 N=1 不做单点特化、直接报错；单点请用 SinglePointAlign（其 Δθ 亦为度）。
///
/// 实现用 HALCON <c>vector_to_rigid</c> 对点对做刚体（旋转+平移）最小二乘拟合，再用
/// <c>hom_mat2d_to_affine_par</c> 取旋转角与平移量；HALCON 的 phi 为弧度，仅在输出前换算为度。
///
/// 未确认（已登记差异）：N≥3 且点对不严格一致时，原厂核心的角度估计与本实现的最小二乘不完全相同
/// （探针 3 点扰动用例：原厂 29.8047°，HALCON 最小二乘 29.7335°）；点对严格一致时两者一致
/// （3 点一致用例原厂 30.000°/Δ(2,−1)，本实现同值）。
/// </summary>
internal static class MultiPointAlignAlgorithm
{
	/// <summary>执行点集对位，返回 ΔX / ΔY / Δθ（Δθ 单位为度）。</summary>
	public static MultiPointAlignOutcome Run(IReadOnlyList<MultiPointAlignPair> pairs)
	{
		if (pairs == null || pairs.Count < 2)
		{
			throw new InvalidOperationException(
				$"点集对位至少需要 2 对点（当前 {(pairs == null ? 0 : pairs.Count)} 对）：" +
				"原厂模块 ProcessAlg(0x18000b8d0) 在点数不大于 1 时返回 0xE0000001，" +
				"核心 MVDPointSetAlignCpp 在点数 <2 时返回 0x80100004（psa.asm 0x180002544）；" +
				"单点请用 SinglePointAlign 工具");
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
		return new MultiPointAlignOutcome(translateX.D, translateY.D, RadiansToDegreesNormalized(phi.D), theta.D);
	}

	/// <summary>弧度 → 度（原厂核心的 Δθ 端口为度，探针实测 90° 输入输出 90）。</summary>
	private const double RadiansToDegrees = 180.0 / Math.PI;

	/// <summary>
	/// HALCON 的 phi 是弧度、区间 (−π, π]，换算成度后可能落在 −180；
	/// 原厂核心实测归一化区间为 (−180, 180]：180 → 180、200 → −160、270 → −90，
	/// 且 −180/180 是同一旋转、核心一律输出 180。这里把 ±180 边界与浮点越界一并折到 (−180, 180]。
	/// </summary>
	private static double RadiansToDegreesNormalized(double radians)
	{
		double degrees = radians * RadiansToDegrees;
		if (degrees > 180.0 + 1e-9)
		{
			degrees -= 360.0;
		}
		else if (degrees <= -180.0 + 1e-9)
		{
			degrees += 360.0;
		}

		return degrees;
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

/// <summary>点集对位结果（输出端口 DeltaX / DeltaY / DeltaTheta；DeltaTheta 单位为度，区间 (−180, 180]）。</summary>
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
