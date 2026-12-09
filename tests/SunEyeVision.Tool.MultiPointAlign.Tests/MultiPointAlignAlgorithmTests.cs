using System;
using System.Collections.Generic;
using SunEyeVision.Tool.MultiPointAlign;
using Xunit;

namespace SunEyeVision.Tool.MultiPointAlign.Tests;

/// <summary>
/// 点集对位自测。契约来源：
/// 原厂帮助《点集对位》：与单点对位原理大同小异，2~8 对点，输出示教点到运行点的 ΔX / ΔY / Δθ；
/// 原厂核心 MVDPointSetAlignCpp.dll 探针（artifacts/vm-evidence/pointset-probe/probe_pointset.cpp，2026-12-09）：
/// 结果 4 个 float 依次为 Δθ(度) / ΔX / ΔY / 保留，Δθ 归一化区间 (−180, 180]；
/// 点数 &lt;2 时核心返回 0x80100004（psa.asm 0x180002544），模块层 ProcessAlg(0x18000b8d0) 返回 0xE0000001。
/// 拟合用 HALCON vector_to_rigid（刚体：旋转+平移），断言写成「输入 → 期望输出」。
/// </summary>
public class MultiPointAlignAlgorithmTests
{
	/// <summary>角度/坐标容差：探针为 float 端口，本实现为 double，取 1e-6 足够。</summary>
	private const double Tolerance = 1e-6;

	[Fact]
	public void Run_TwoPairsPureTranslation_ReturnsTranslationOnly()
	{
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 5.0, 3.0),
			new MultiPointAlignPair(10.0, 0.0, 15.0, 3.0)
		});

		// 探针同用例：Δθ=0、ΔX=5、ΔY=3。
		Assert.Equal(5.0, outcome.DeltaX, Tolerance);
		Assert.Equal(3.0, outcome.DeltaY, Tolerance);
		Assert.Equal(0.0, outcome.DeltaTheta, Tolerance);
		Assert.Equal(0.0, outcome.Shear, Tolerance);
	}

	[Fact]
	public void Run_TwoPairsQuarterTurn_ReturnsNinetyDegrees()
	{
		// 探针同用例：obj (0,0)(10,0) → tgt (0,0)(0,10) 输出 Δθ=90（度，非弧度）。
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 0.0, 0.0),
			new MultiPointAlignPair(10.0, 0.0, 0.0, 10.0)
		});

		Assert.Equal(0.0, outcome.DeltaX, Tolerance);
		Assert.Equal(0.0, outcome.DeltaY, Tolerance);
		Assert.Equal(90.0, outcome.DeltaTheta, Tolerance);
	}

	[Fact]
	public void Run_TwoPairsNegativeQuarterTurn_ReturnsMinusNinetyDegrees()
	{
		// 探针同用例：tgt (0,-10) → Δθ=-90。
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 0.0, 0.0),
			new MultiPointAlignPair(10.0, 0.0, 0.0, -10.0)
		});

		Assert.Equal(-90.0, outcome.DeltaTheta, Tolerance);
	}

	[Fact]
	public void Run_TwoPairsRotationThenTranslation_KeepsBoth()
	{
		// 探针同用例：先转 90° 再平移 (5,5) → Δθ=90、Δ=(5,5)。
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 5.0, 5.0),
			new MultiPointAlignPair(10.0, 0.0, 5.0, 15.0)
		});

		Assert.Equal(5.0, outcome.DeltaX, Tolerance);
		Assert.Equal(5.0, outcome.DeltaY, Tolerance);
		Assert.Equal(90.0, outcome.DeltaTheta, Tolerance);
	}

	[Fact]
	public void Run_TwoPairsHalfTurn_ReturnsOneEightyDegrees()
	{
		// 探针同用例：tgt (-10,0) → Δθ=180（区间上界保留 +180）。
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 0.0, 0.0),
			new MultiPointAlignPair(10.0, 0.0, -10.0, 0.0)
		});

		Assert.Equal(180.0, outcome.DeltaTheta, Tolerance);
	}

	[Fact]
	public void Run_TwoPairsJustOverNegativeHalfTurn_StaysAtMinusOneEighty()
	{
		// 探针同用例：tgt (-10,-1e-6) → 原厂 float 端口落在 -180；本实现为 -179.99999 量级。
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 0.0, 0.0),
			new MultiPointAlignPair(10.0, 0.0, -10.0, -1e-6)
		});

		Assert.Equal(-180.0, outcome.DeltaTheta, 1e-3);
	}

	[Fact]
	public void Run_TwoPairsTwoHundredDegrees_WrapsToMinusOneSixty()
	{
		// 探针同用例：200° → -160，证明跨 ±180 会折返，不是 200 也不落到 (-360,-180)。
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 0.0, 0.0),
			new MultiPointAlignPair(10.0, 0.0, -9.3969262, -3.4202014)
		});

		Assert.Equal(-160.0, outcome.DeltaTheta, Tolerance);
	}

	[Fact]
	public void Run_TwoPairsFortyFiveDegrees_ReturnsFortyFive()
	{
		// 探针同用例：45° → Δθ=45（排除「弧度被当度」与「度被当弧度」两种走样）。
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 0.0, 0.0),
			new MultiPointAlignPair(10.0, 0.0, 7.0710678, 7.0710678)
		});

		Assert.Equal(45.0, outcome.DeltaTheta, Tolerance);
	}

	[Fact]
	public void Run_ThreeConsistentPairs_MatchesNativeCore()
	{
		// 探针同用例（3 点完全一致，30° + 平移 (2,-1)）：原厂 29.9999943 / 1.99999988 / -0.999999762。
		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(0.0, 0.0, 2.0, -1.0),
			new MultiPointAlignPair(10.0, 0.0, 10.660254038, 4.0),
			new MultiPointAlignPair(0.0, 10.0, -3.0, 7.660254038)
		});

		Assert.Equal(2.0, outcome.DeltaX, Tolerance);
		Assert.Equal(-1.0, outcome.DeltaY, Tolerance);
		Assert.Equal(30.0, outcome.DeltaTheta, Tolerance);
	}

	[Fact]
	public void Run_TwoPairsConsistentWithSinglePointFormula_MatchesSinglePointResult()
	{
		// 单点对位公式（度）：Δθ=θ1−θ2、Δx=x1−(cosΔθ·x2−sinΔθ·y2)、Δy=y1−(sinΔθ·x2+cosΔθ·y2)。
		// 取示教角 90、运行角 0、示教点 (0,10)、运行点 (10,0) → Δθ=90、Δ=(0,0)。
		// 第二对点按同一刚体变换补出：(0,10) 转 90° 落 (-10,0)，再加 Δ(0,0) → (-10,0)。
		// 点集对位要求 ≥2 对（原厂核心 0x80100004），故用「单点解 + 一致的第二对」验证两者同单位同符号。
		const double deltaTheta = 90.0;
		double radians = deltaTheta * Math.PI / 180.0;
		double deltaX = 0.0 - (Math.Cos(radians) * 10.0 - Math.Sin(radians) * 0.0);
		double deltaY = 10.0 - (Math.Sin(radians) * 10.0 + Math.Cos(radians) * 0.0);

		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(new List<MultiPointAlignPair>
		{
			new MultiPointAlignPair(10.0, 0.0, 0.0, 10.0),
			new MultiPointAlignPair(0.0, 10.0, -10.0, 0.0)
		});

		Assert.Equal(deltaX, outcome.DeltaX, Tolerance);
		Assert.Equal(deltaY, outcome.DeltaY, Tolerance);
		Assert.Equal(deltaTheta, outcome.DeltaTheta, Tolerance);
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
		// 模块层 0xE0000001 与核心 0x80100004 两个证据都要在提示里，避免 N=1 被静默当成单点对位。
		Assert.Contains("0xE0000001", ex.Message, StringComparison.Ordinal);
		Assert.Contains("0x80100004", ex.Message, StringComparison.Ordinal);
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
