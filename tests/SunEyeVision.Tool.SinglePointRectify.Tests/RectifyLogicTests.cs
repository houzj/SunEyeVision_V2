using System;
using SunEyeVision.Tool.SinglePointRectify;
using Xunit;

namespace SunEyeVision.Tool.SinglePointRectify.Tests;

public class RectifyLogicTests
{
	private static readonly double[] Identity = { 1, 0, 0, 0, 1, 0, 0, 0, 1 };

	[Fact]
	public void TranslationMode_OffsetIsReferenceMinusRun()
	{
		RectifyAlgorithm.Output result = RectifyAlgorithm.Run(new RectifyAlgorithm.Input(
			Identity, RectifyAlgorithm.CalibTypeTrans, 1.0,
			10, 20, 30,
			0, 0, 10,
			100, 200, 5));

		Assert.Equal(-10.0, result.OffsetX, 6);
		Assert.Equal(-20.0, result.OffsetY, 6);
		Assert.Equal(-20.0, result.OffsetR, 6);
		Assert.Equal(90.0, result.AbssetX, 6);
		Assert.Equal(180.0, result.AbssetY, 6);
		Assert.Equal(-15.0, result.AbssetR, 6);
	}

	[Fact]
	public void RotationMode_RotatesRunPointBeforeSubtracting()
	{
		// 原厂 0x18000D8C0 CalibType=1：offset = Wref − R(θ)·Wrun，θ = sign·(refA − runA)。
		RectifyAlgorithm.Output result = RectifyAlgorithm.Run(new RectifyAlgorithm.Input(
			Identity, RectifyAlgorithm.CalibTypeTransRotate, 1.0,
			10, 0, 0,
			0, 0, 90,
			100, 200, 5));

		Assert.Equal(0.0, result.OffsetX, 5);
		Assert.Equal(-10.0, result.OffsetY, 5);
		Assert.Equal(90.0, result.OffsetR, 6);
		Assert.Equal(100.0, result.AbssetX, 5);
		Assert.Equal(190.0, result.AbssetY, 5);
		Assert.Equal(95.0, result.AbssetR, 6);
	}

	[Fact]
	public void RotationMode_DoesNotUseTeachSnapPoint()
	{
		// 校正模块无拍照点端口：即使示教点/参考点相同，仅当前点变化也只产生平移校正。
		RectifyAlgorithm.Output result = RectifyAlgorithm.Run(new RectifyAlgorithm.Input(
			Identity, RectifyAlgorithm.CalibTypeTrans, 1.0,
			5, 6, 0,
			5, 6, 0,
			0, 0, 0));
		Assert.Equal(0.0, result.OffsetX, 6);
		Assert.Equal(0.0, result.OffsetY, 6);
	}

	[Fact]
	public void CalibrationFile_RejectsXmlExplicitly()
	{
		string directory = System.IO.Path.Combine(System.IO.Path.GetTempPath(),
			"suneye-rectify-" + Guid.NewGuid().ToString("N"));
		System.IO.Directory.CreateDirectory(directory);
		try
		{
			string xml = System.IO.Path.Combine(directory, "calib.xml");
			System.IO.File.WriteAllText(xml, "<ParamRoot/>");
			Assert.Throws<InvalidOperationException>(() => CalibMatrix.LoadIwcal(xml));
		}
		finally
		{
			System.IO.Directory.Delete(directory, true);
		}
	}
}
