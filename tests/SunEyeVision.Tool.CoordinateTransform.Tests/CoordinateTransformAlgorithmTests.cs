using SunEyeVision.Tool.CoordinateTransform;
using Xunit;

namespace SunEyeVision.Tool.CoordinateTransform.Tests;

/// <summary>
/// 坐标转换自测。契约来源：
/// 原厂帮助《坐标转换 · 模块原理》：由划片区域在原图中的中心点、宽、高算出划片区域左上角坐标 P，
/// 输入点加上 P 即得原图坐标；《参数配置》：坐标转换使能关闭时输入点与输出点完全一致。
/// 参数默认值 False 来自原厂 CoordinateTransformAlgorithm.xml。
/// </summary>
public class CoordinateTransformAlgorithmTests
{
	private const double Tolerance = 1e-9;

	[Fact]
	public void Run_CorrectDisabled_ReturnsInputPoint()
	{
		CoordinateTransformPoint point = CoordinateTransformAlgorithm.Run(
			new CoordinateTransformInput(false, 100.0, 200.0, 20.0, 40.0, 13.0, -7.0));

		Assert.Equal(13.0, point.X, Tolerance);
		Assert.Equal(-7.0, point.Y, Tolerance);
	}

	[Fact]
	public void Run_CorrectEnabled_AddsUpperLeftCornerOffset()
	{
		// 划片中心 (100,200)、宽 20、高 40 → 左上角 (90,180)；输入点 (10,10) → (100,190)。
		CoordinateTransformPoint point = CoordinateTransformAlgorithm.Run(
			new CoordinateTransformInput(true, 100.0, 200.0, 20.0, 40.0, 10.0, 10.0));

		Assert.Equal(100.0, point.X, Tolerance);
		Assert.Equal(190.0, point.Y, Tolerance);
	}

	[Fact]
	public void Run_ZeroSize_OffsetEqualsCenter()
	{
		// 宽高为 0（端口未接或为 0）时左上角退化为中心点本身。
		CoordinateTransformPoint point = CoordinateTransformAlgorithm.Run(
			new CoordinateTransformInput(true, 100.0, 200.0, 0.0, 0.0, 1.0, 2.0));

		Assert.Equal(101.0, point.X, Tolerance);
		Assert.Equal(202.0, point.Y, Tolerance);
	}

	[Fact]
	public void Run_OddSize_UsesDoublePrecisionHalf()
	{
		// 宽 21 → 半宽 10.5（不是整除截断），点 (0,0) → (100−10.5, 200−20.5)。
		CoordinateTransformPoint point = CoordinateTransformAlgorithm.Run(
			new CoordinateTransformInput(true, 100.0, 200.0, 21.0, 41.0, 0.0, 0.0));

		Assert.Equal(89.5, point.X, Tolerance);
		Assert.Equal(179.5, point.Y, Tolerance);
	}
}
