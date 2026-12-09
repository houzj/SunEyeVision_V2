using System;
using System.Collections.Generic;
using System.IO;
using SunEyeVision.Tool.CameraMap;
using Xunit;

namespace SunEyeVision.Tool.CameraMap.Tests;

/// <summary>
/// 相机映射自测。证据来源：
///   artifacts/vm-evidence/calib-matrix-findings.md 第 2/3 节（2026-12-09 实机，原厂 VM 4.4）：
///     用例1 示教(0,0)→运行(100,100)、(0,100)→(100,200)：
///       结果表 1 / 1 / -100 / -100 / 0 / 0.9999999 / 0，文件 1,0,100, 0,1,100, 0,0,1；
///     用例2 示教(0,0)→运行(0,0)、(100,0)→(200,200)：
///       结果表 2.828427 / 2.828427 / 0 / 0 / -0.7853982 / 0.3535533 / 0，
///       文件 float32 = 1.9999999, -1.9999999, 0, 1.9999999, 1.9999999, 0, 0, 0, 1
///       （原始 hex FFFFFF3F FFFFFFBF …，证明原厂按 float 相似变换路径生成矩阵）。
///   IMVSCameraMapModu.dll WriteCalibFile @0x18000d450：36 字节无头无尾。
/// 说明：纯几何实现不做原厂 /fp:fast 的 rsqrt 近似，用例1「尺度」算得 1.0，原厂显示 0.9999999（相差 1 ULP），
/// 故字段断言容差 1e-6；矩阵与文件字节按位严格相等。
/// </summary>
public class CameraMapAlgorithmTests
{
	private const double FieldTolerance = 1e-6;

	[Fact]
	public void Run_Case1_PureTranslation_MatchesRealMachineValuesAndFileBytes()
	{
		CameraMapOutcome outcome = CameraMapAlgorithm.Run(new CameraMapInput(
			new[]
			{
				new CameraMapPair(new CameraMapPoint(0, 0), new CameraMapPoint(100, 100)),
				new CameraMapPair(new CameraMapPoint(0, 100), new CameraMapPoint(100, 200))
			},
			CameraMapAlgorithm.FreedomPerspective));

		Assert.Equal(new float[] { 1f, 0f, 100f, 0f, 1f, 100f, 0f, 0f, 1f }, outcome.Matrix);
		Assert.Equal(1.0, outcome.ScaleX, FieldTolerance);
		Assert.Equal(1.0, outcome.ScaleY, FieldTolerance);
		Assert.Equal(-100.0, outcome.TranslateX, FieldTolerance);
		Assert.Equal(-100.0, outcome.TranslateY, FieldTolerance);
		Assert.Equal(0.0, outcome.Rotate, FieldTolerance);
		Assert.Equal(0.9999999, outcome.Scale, FieldTolerance);
		Assert.Equal(0.0, outcome.Skew, FieldTolerance);
		Assert.Equal(1, outcome.CalibStatus);

		string temp = Path.Combine(Path.GetTempPath(), "SunEyeVision.CameraMap.case1.iwcal");
		try
		{
			CameraMapCalibFile.Write(temp, outcome.Matrix);
			byte[] bytes = File.ReadAllBytes(temp);
			Assert.Equal(36, bytes.Length);
			Assert.Equal(
				"0000803F000000000000C842000000000000803F0000C84200000000000000000000803F",
				Convert.ToHexString(bytes));
		}
		finally
		{
			File.Delete(temp);
		}
	}

	[Fact]
	public void Run_Case2_Rotate45ScaleSqrt8_MatchesRealMachineValuesAndFileBytes()
	{
		CameraMapOutcome outcome = CameraMapAlgorithm.Run(new CameraMapInput(
			new[]
			{
				new CameraMapPair(new CameraMapPoint(0, 0), new CameraMapPoint(0, 0)),
				new CameraMapPair(new CameraMapPoint(100, 0), new CameraMapPoint(200, 200))
			},
			CameraMapAlgorithm.FreedomPerspective));

		// 原厂文件是 1.9999999（0x3FFFFFFF），不是 2.0：float 相似变换 s=2.828427 × cos45°。
		Assert.Equal(0x3FFFFFFFu, BitConverter.SingleToUInt32Bits(outcome.Matrix[0]));
		Assert.Equal(0xBFFFFFFFu, BitConverter.SingleToUInt32Bits(outcome.Matrix[1]));
		Assert.Equal(0x00000000u, BitConverter.SingleToUInt32Bits(outcome.Matrix[2]));
		Assert.Equal(0x3FFFFFFFu, BitConverter.SingleToUInt32Bits(outcome.Matrix[3]));
		Assert.Equal(0x3FFFFFFFu, BitConverter.SingleToUInt32Bits(outcome.Matrix[4]));
		Assert.Equal(0x00000000u, BitConverter.SingleToUInt32Bits(outcome.Matrix[5]));
		Assert.Equal(0x00000000u, BitConverter.SingleToUInt32Bits(outcome.Matrix[6]));
		Assert.Equal(0x00000000u, BitConverter.SingleToUInt32Bits(outcome.Matrix[7]));
		Assert.Equal(0x3F800000u, BitConverter.SingleToUInt32Bits(outcome.Matrix[8]));

		Assert.Equal(2.828427, outcome.ScaleX, FieldTolerance);
		Assert.Equal(2.828427, outcome.ScaleY, FieldTolerance);
		Assert.Equal(0.0, outcome.TranslateX, FieldTolerance);
		Assert.Equal(0.0, outcome.TranslateY, FieldTolerance);
		Assert.Equal(-0.7853982, outcome.Rotate, FieldTolerance);
		Assert.Equal(0.3535533, outcome.Scale, FieldTolerance);
		Assert.Equal(0.0, outcome.Skew, FieldTolerance);
		Assert.Equal(1, outcome.CalibStatus);

		string temp = Path.Combine(Path.GetTempPath(), "SunEyeVision.CameraMap.case2.iwcal");
		try
		{
			CameraMapCalibFile.Write(temp, outcome.Matrix);
			byte[] bytes = File.ReadAllBytes(temp);
			Assert.Equal(36, bytes.Length);
			Assert.Equal(
				"FFFFFF3FFFFFFFBF00000000FFFFFF3FFFFFFF3F0000000000000000000000000000803F",
				Convert.ToHexString(bytes));
		}
		finally
		{
			File.Delete(temp);
		}
	}

	[Fact]
	public void Run_DuplicatePoints_Throws()
	{
		var pairs = new List<CameraMapPair>
		{
			new CameraMapPair(new CameraMapPoint(5, 5), new CameraMapPoint(10, 10)),
			new CameraMapPair(new CameraMapPoint(5, 5), new CameraMapPoint(20, 20))
		};

		Assert.Throws<InvalidOperationException>(() =>
			CameraMapAlgorithm.Run(new CameraMapInput(pairs, CameraMapAlgorithm.FreedomPerspective)));
	}

	[Fact]
	public void Run_CollinearPointsWithAffine_Throws()
	{
		var pairs = new List<CameraMapPair>
		{
			new CameraMapPair(new CameraMapPoint(0, 0), new CameraMapPoint(0, 0)),
			new CameraMapPair(new CameraMapPoint(10, 10), new CameraMapPoint(20, 20)),
			new CameraMapPair(new CameraMapPoint(20, 20), new CameraMapPoint(40, 40))
		};

		Assert.Throws<InvalidOperationException>(() =>
			CameraMapAlgorithm.Run(new CameraMapInput(pairs, CameraMapAlgorithm.FreedomAffine)));
	}

	[Theory]
	[InlineData(0)]
	[InlineData(4)]
	public void Run_HomoFreedomOutOfRange_Throws(int freedom)
	{
		var pairs = new List<CameraMapPair>
		{
			new CameraMapPair(new CameraMapPoint(0, 0), new CameraMapPoint(0, 0)),
			new CameraMapPair(new CameraMapPoint(10, 0), new CameraMapPoint(20, 0))
		};

		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
			CameraMapAlgorithm.Run(new CameraMapInput(pairs, freedom)));
		Assert.Contains("HomoFreedom", exception.Message);
	}

	[Fact]
	public void Run_FewerThanTwoPairs_Throws()
	{
		var pairs = new List<CameraMapPair>
		{
			new CameraMapPair(new CameraMapPoint(0, 0), new CameraMapPoint(1, 1))
		};

		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
			CameraMapAlgorithm.Run(new CameraMapInput(pairs, CameraMapAlgorithm.FreedomPerspective)));
		Assert.Contains("2 对", exception.Message);
	}

	[Fact]
	public void Run_ThreePointsWithPerspectiveRequest_ReducesToAffine()
	{
		// 3 对点只有 6 个方程，原厂按点数把自由度压到仿射；这里用非相似映射（x×2、y×1）验证确实解出仿射。
		CameraMapOutcome outcome = CameraMapAlgorithm.Run(new CameraMapInput(
			new[]
			{
				new CameraMapPair(new CameraMapPoint(0, 0), new CameraMapPoint(0, 0)),
				new CameraMapPair(new CameraMapPoint(100, 0), new CameraMapPoint(200, 0)),
				new CameraMapPair(new CameraMapPoint(0, 100), new CameraMapPoint(0, 100))
			},
			CameraMapAlgorithm.FreedomPerspective));

		Assert.Equal(2f, outcome.Matrix[0]);
		Assert.Equal(0f, outcome.Matrix[1]);
		Assert.Equal(0f, outcome.Matrix[2]);
		Assert.Equal(0f, outcome.Matrix[3]);
		Assert.Equal(1f, outcome.Matrix[4]);
		Assert.Equal(0f, outcome.Matrix[5]);
		Assert.Equal(1, outcome.CalibStatus);
		Assert.Equal(2.0, outcome.ScaleX, FieldTolerance);
		Assert.Equal(1.0, outcome.ScaleY, FieldTolerance);
	}

	[Fact]
	public void Run_FourPointsWithPerspective_SolvesHomography()
	{
		// 纯平移的 4 角点：透视档应退化为仿射平移，m20=m21=0、m22=1。
		CameraMapOutcome outcome = CameraMapAlgorithm.Run(new CameraMapInput(
			new[]
			{
				new CameraMapPair(new CameraMapPoint(0, 0), new CameraMapPoint(25, 35)),
				new CameraMapPair(new CameraMapPoint(100, 0), new CameraMapPoint(125, 35)),
				new CameraMapPair(new CameraMapPoint(0, 100), new CameraMapPoint(25, 135)),
				new CameraMapPair(new CameraMapPoint(100, 100), new CameraMapPoint(125, 135))
			},
			CameraMapAlgorithm.FreedomPerspective));

		Assert.Equal(1.0, outcome.Matrix[0], 1e-5);
		Assert.Equal(0.0, outcome.Matrix[1], 1e-5);
		Assert.Equal(25.0, outcome.Matrix[2], 1e-4);
		Assert.Equal(0.0, outcome.Matrix[3], 1e-5);
		Assert.Equal(1.0, outcome.Matrix[4], 1e-5);
		Assert.Equal(35.0, outcome.Matrix[5], 1e-4);
		Assert.Equal(0.0, outcome.Matrix[6], 1e-8);
		Assert.Equal(0.0, outcome.Matrix[7], 1e-8);
		Assert.Equal(1.0, outcome.Matrix[8], 1e-8);
		Assert.Equal(1, outcome.CalibStatus);
	}

	[Fact]
	public void Write_RejectsWrongLengthMatrix()
	{
		string temp = Path.Combine(Path.GetTempPath(), "SunEyeVision.CameraMap.bad.iwcal");
		try
		{
			Assert.Throws<ArgumentException>(() => CameraMapCalibFile.Write(temp, new float[8]));
			Assert.False(File.Exists(temp));
		}
		finally
		{
			File.Delete(temp);
		}
	}
}
