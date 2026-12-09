using System;
using System.Collections.Generic;
using HalconDotNet;
using SunEyeVision.Tool.LineAlign;
using Xunit;

namespace SunEyeVision.Tool.LineAlign.Tests;

/// <summary>
/// 线对位自测。契约来源：
///   原厂帮助《线对位》（Applications\Help\CH\GUID-FDB35A90-E2C7-408C-930A-04D860F5DEAA.html）：
///     原理与点集对位类似（点→线），输出示教点到运行点的 ΔX / ΔY / Δθ，顺时针为正；
///     闭口模式要求特征线形成闭合形状才能检测。
///   MVDAlgorithmSDK\Includes\Algorithms\LineAlignCpp.h:31「最少2对」、:170「旋转角度(角度制)」。
///   IMVSLineAlignModu.dll ProcessAlg：行数不大于 1 返回 0xE0000001。
/// 拟合用 HALCON vector_to_rigid（刚体：旋转+平移），断言写成「输入 → 期望输出」。
/// 变换约定（HALCON）：x' = cosφ·x − sinφ·y + tx，y' = sinφ·x + cosφ·y + ty。
/// </summary>
public class LineAlignAlgorithmTests
{
	private const double Tolerance = 1e-8;

	[Fact]
	public void Run_TwoLinesPureTranslation_ReturnsTranslationOnly()
	{
		LineAlignInput input = new LineAlignInput(
			new[]
			{
				new LineAlignLine(0.0, 0.0, 10.0, 0.0),
				new LineAlignLine(0.0, 5.0, 10.0, 5.0)
			},
			new[]
			{
				new LineAlignLine(5.0, 3.0, 15.0, 3.0),
				new LineAlignLine(5.0, 8.0, 15.0, 8.0)
			},
			LineAlignMode.Open);

		LineAlignOutcome outcome = LineAlignAlgorithm.Run(input);

		Assert.Equal(5.0, outcome.DeltaX, Tolerance);
		Assert.Equal(3.0, outcome.DeltaY, Tolerance);
		Assert.Equal(0.0, outcome.DeltaTheta, Tolerance);
	}

	[Fact]
	public void Run_TwoLinesRotationThenTranslation_ReportsDegreesClockwisePositive()
	{
		// 运行线绕原点顺时针 90°（HALCON 正角）后平移 (100,100)：
		// (0,0)→(100,100)、(10,0)→(100,110)、(0,10)→(90,100)。
		LineAlignInput input = new LineAlignInput(
			new[]
			{
				new LineAlignLine(0.0, 0.0, 10.0, 0.0),
				new LineAlignLine(0.0, 0.0, 0.0, 10.0)
			},
			new[]
			{
				new LineAlignLine(100.0, 100.0, 100.0, 110.0),
				new LineAlignLine(100.0, 100.0, 90.0, 100.0)
			},
			LineAlignMode.Open);

		LineAlignOutcome outcome = LineAlignAlgorithm.Run(input);

		Assert.Equal(100.0, outcome.DeltaX, 1e-6);
		Assert.Equal(100.0, outcome.DeltaY, 1e-6);
		// LineAlignCpp.h:170「旋转角度(角度制)」：90°，不是 π/2。
		Assert.Equal(90.0, outcome.DeltaTheta, 1e-6);
	}

	[Fact]
	public void Run_AlignedObjectPoints_LandOnTargetPoints()
	{
		// 「对齐后线上点」：把对象线端点用结果矩阵变换后必须落在目标线端点上。
		LineAlignLine[] objectLines =
		{
			new LineAlignLine(10.0, 20.0, 60.0, 20.0),
			new LineAlignLine(10.0, 20.0, 10.0, 70.0)
		};
		LineAlignLine[] targetLines =
		{
			new LineAlignLine(105.0, 130.0, 105.0, 180.0),
			new LineAlignLine(105.0, 130.0, 55.0, 130.0)
		};

		LineAlignOutcome outcome = LineAlignAlgorithm.Run(
			new LineAlignInput(objectLines, targetLines, LineAlignMode.Open));

		for (int i = 0; i < objectLines.Length; i++)
		{
			HOperatorSet.AffineTransPoint2d(
				outcome.HomMat2D, objectLines[i].StartX, objectLines[i].StartY, out HTuple startX, out HTuple startY);
			HOperatorSet.AffineTransPoint2d(
				outcome.HomMat2D, objectLines[i].EndX, objectLines[i].EndY, out HTuple endX, out HTuple endY);

			Assert.Equal(targetLines[i].StartX, startX.D, 1e-6);
			Assert.Equal(targetLines[i].StartY, startY.D, 1e-6);
			Assert.Equal(targetLines[i].EndX, endX.D, 1e-6);
			Assert.Equal(targetLines[i].EndY, endY.D, 1e-6);
		}
	}

	[Fact]
	public void Run_ParallelLines_AreAcceptedAsPureTranslation()
	{
		// 两条平行线（无夹角信息）仍是合法输入：给出纯平移，而不是报错。
		LineAlignInput input = new LineAlignInput(
			new[]
			{
				new LineAlignLine(0.0, 0.0, 100.0, 0.0),
				new LineAlignLine(0.0, 20.0, 100.0, 20.0)
			},
			new[]
			{
				new LineAlignLine(2.0, -4.0, 102.0, -4.0),
				new LineAlignLine(2.0, 16.0, 102.0, 16.0)
			},
			LineAlignMode.Open);

		LineAlignOutcome outcome = LineAlignAlgorithm.Run(input);

		Assert.Equal(2.0, outcome.DeltaX, Tolerance);
		Assert.Equal(-4.0, outcome.DeltaY, Tolerance);
		Assert.Equal(0.0, outcome.DeltaTheta, Tolerance);
	}

	[Fact]
	public void Run_SingleLine_ThrowsWithOriginalErrorCode()
	{
		LineAlignInput input = new LineAlignInput(
			new[] { new LineAlignLine(0.0, 0.0, 10.0, 0.0) },
			new[] { new LineAlignLine(5.0, 5.0, 15.0, 5.0) },
			LineAlignMode.Open);

		InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => LineAlignAlgorithm.Run(input));
		Assert.Contains("0xE0000001", ex.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void Run_ZeroLengthLine_ThrowsBeforeFit()
	{
		// 退化为一个点（线长为 0）的输入没有方向信息，必须显式拒绝。
		LineAlignInput input = new LineAlignInput(
			new[]
			{
				new LineAlignLine(0.0, 0.0, 0.0, 0.0),
				new LineAlignLine(0.0, 0.0, 10.0, 0.0)
			},
			new[]
			{
				new LineAlignLine(5.0, 5.0, 5.0, 5.0),
				new LineAlignLine(5.0, 5.0, 15.0, 5.0)
			},
			LineAlignMode.Open);

		InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => LineAlignAlgorithm.Run(input));
		Assert.Contains("线长为 0", ex.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void Run_MismatchedCounts_Throws()
	{
		LineAlignInput input = new LineAlignInput(
			new[]
			{
				new LineAlignLine(0.0, 0.0, 10.0, 0.0),
				new LineAlignLine(0.0, 5.0, 10.0, 5.0)
			},
			new[] { new LineAlignLine(5.0, 3.0, 15.0, 3.0) },
			LineAlignMode.Open);

		Assert.Throws<InvalidOperationException>(() => LineAlignAlgorithm.Run(input));
	}

	[Fact]
	public void Run_ClosedTriangle_IsAccepted()
	{
		// 闭口模式 + 首尾相接的三角形：通过闸门并给出刚体结果（这里只有平移 (3,4)）。
		LineAlignInput input = new LineAlignInput(
			new[]
			{
				new LineAlignLine(0.0, 0.0, 10.0, 0.0),
				new LineAlignLine(10.0, 0.0, 0.0, 10.0),
				new LineAlignLine(0.0, 10.0, 0.0, 0.0)
			},
			new[]
			{
				new LineAlignLine(3.0, 4.0, 13.0, 4.0),
				new LineAlignLine(13.0, 4.0, 3.0, 14.0),
				new LineAlignLine(3.0, 14.0, 3.0, 4.0)
			},
			LineAlignMode.Close);

		LineAlignOutcome outcome = LineAlignAlgorithm.Run(input);

		Assert.Equal(3.0, outcome.DeltaX, Tolerance);
		Assert.Equal(4.0, outcome.DeltaY, Tolerance);
		Assert.Equal(0.0, outcome.DeltaTheta, Tolerance);
	}

	[Fact]
	public void Run_ClosedModeWithOpenTargetLines_IsRejected()
	{
		// 闭口模式要求特征线形成闭合形状（原厂帮助）：三条互不相接的线必须报错而不是静默出结果。
		LineAlignInput input = new LineAlignInput(
			new[]
			{
				new LineAlignLine(0.0, 0.0, 10.0, 0.0),
				new LineAlignLine(20.0, 0.0, 30.0, 0.0),
				new LineAlignLine(40.0, 0.0, 50.0, 0.0)
			},
			new[]
			{
				new LineAlignLine(5.0, 5.0, 15.0, 5.0),
				new LineAlignLine(25.0, 5.0, 35.0, 5.0),
				new LineAlignLine(45.0, 5.0, 55.0, 5.0)
			},
			LineAlignMode.Close);

		InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => LineAlignAlgorithm.Run(input));
		Assert.Contains("闭合形状", ex.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(180.0, 180.0)]
	[InlineData(-180.0, 180.0)]
	[InlineData(190.0, -170.0)]
	[InlineData(-190.0, 170.0)]
	[InlineData(360.0, 0.0)]
	[InlineData(45.0, 45.0)]
	public void NormalizeDegrees_WrapsToHalfOpenCircle(double input, double expected)
	{
		Assert.Equal(expected, LineAlignAlgorithm.NormalizeDegrees(input), Tolerance);
	}
}
