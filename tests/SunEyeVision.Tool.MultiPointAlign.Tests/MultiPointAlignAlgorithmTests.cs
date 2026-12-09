using System;
using System.Collections.Generic;
using SunEyeVision.Tool.MultiPointAlign;
using Xunit;

namespace SunEyeVision.Tool.MultiPointAlign.Tests;

/// <summary>
/// 点集对位自测。契约来源：
/// 原厂帮助《点集对位》：与单点对位原理大同小异，2~8 对点，输出示教点到运行点的 ΔX / ΔY / Δθ（顺时针为正）；
/// 原厂 ProcessAlg(0x18000b8d0)：点数不大于 1 时返回 0xE0000001（不执行算法）。
/// 拟合用 HALCON vector_to_rigid（刚体：旋转+平移），断言写成「输入 → 期望输出」，容差 1e-9。
/// </summary>
public class MultiPointAlignAlgorithmTests
{
	private const double Tolerance = 1e-9;

	[Fact]
	public void Run_TwoPairsPureTranslation_ReturnsTranslationOnly()
	{
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 5.0, 3.0),
			new MultiPointAlignPair(10.0, 0.0, 15.0, 3.0)
		});

		Assert.Equal(5.0, outcome.DeltaX, Tolerance);
		Assert.Equal(3.0, outcome.DeltaY, Tolerance);
		Assert.Equal(0.0, outcome.DeltaTheta, Tolerance);
		Assert.Equal(0.0, outcome.Shear, Tolerance);
	}

	[Fact]
	public void Run_TwoPairsQuarterTurn_ReturnsRotationOnly()
	{
		// 运行点 (10,0) 绕原点转 90° 落在 (0,10)：刚体拟合给出 Δθ=π/2、平移 0。
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 0.0, 0.0),
			new MultiPointAlignPair(10.0, 0.0, 0.0, 10.0)
		});

		Assert.Equal(0.0, outcome.DeltaX, 1e-8);
		Assert.Equal(0.0, outcome.DeltaY, 1e-8);
		Assert.Equal(Math.PI / 2.0, outcome.DeltaTheta, 1e-8);
	}

	[Fact]
	public void Run_TwoPairsRotationThenTranslation_KeepsBoth()
	{
		// 先转 90° 再平移 (5,5)：(0,0)→(5,5)，(10,0)→(5,15)。
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 5.0, 5.0),
			new MultiPointAlignPair(10.0, 0.0, 5.0, 15.0)
		});

		Assert.Equal(5.0, outcome.DeltaX, 1e-8);
		Assert.Equal(5.0, outcome.DeltaY, 1e-8);
		Assert.Equal(Math.PI / 2.0, outcome.DeltaTheta, 1e-8);
	}

	[Fact]
	public void Run_SinglePair_ThrowsBecauseOriginalRequiresMoreThanOne()
	{
		List<MultiPointAlignPair> pairs = new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 5.0, 3.0)
		};

		InvalidOperationException ex = Assert.Throws<InvalidOperationException>(
			() => MultiPointAlignAlgorithm.Run(pairs));
		Assert.Contains("0xE0000001", ex.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void Run_EmptyPairs_Throws()
	{
		Assert.Throws<InvalidOperationException>(
			() => MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>()));
	}

	[Fact]
	public void Run_DegenerateDuplicatePoints_ReportsFitFailure()
	{
		// 两对点完全重合（无旋转信息）：刚体拟合退化，必须报错而不是返回可疑结果。
		List<MultiPointAlignPair> pairs = new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 5.0, 5.0),
			new MultiPointAlignPair(0.0, 0.0, 5.0, 5.0)
		};

		Assert.Throws<InvalidOperationException>(() => MultiPointAlignAlgorithm.Run(pairs));
	}
}
