using System;
using SunEyeVision.Data;
using SunEyeVision.Tool.CaliperCorner;
using Xunit;

namespace SunEyeVision.Tool.CaliperCorner.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 合成图：256×256 灰度（白底 255），右下角画黑色实心块（行≥120 且 列≥120）。
/// 于是产生一条竖边（x≈119.5，行≥120）与一条横边（y≈119.5，列≥120），交于 (119.5,119.5)。
/// 两个检测区分别跨竖边（长轴竖向）与横边（长轴横向），各布 20 个卡尺求边后拟合并求交点。
/// </summary>
public class CaliperCornerHalconRuntimeTests
{
	[Fact]
	public void Run_TwoPerpendicularEdges_ReportsCornerAtQuadrantBoundary()
	{
		ImageData image = BuildCornerImage();
		CaliperCornerBox box1 = new CaliperCornerBox(120, 180, 60, 80, 0);
		CaliperCornerBox box2 = new CaliperCornerBox(180, 120, 80, 60, 0);
		CaliperCornerOptions options = new CaliperCornerOptions
		{
			Edge0Type = 1,
			Edge0Polarity = 3,
			Edge1Type = 1,
			Edge1Polarity = 3,
			EdgeStrength = 5,
			CaliperNum = 20,
			KernelSize = 1,
			ProjectLen = 5,
			RejectNum = 0,
			RejectDist = 5,
			FitInitType = 2,
			FitFun = 2
		};

		CaliperCornerOutcome outcome = CaliperCornerAlgorithm.Run(image, box1, box2, options, null);

		Assert.Equal(1, outcome.Status);
		Assert.Equal(20, outcome.Points1.Count);
		Assert.Equal(20, outcome.Points2.Count);

		// 两条边分别在 x≈119.5 与 y≈119.5，交点即象限分界点。
		Assert.InRange(outcome.CornerPoint.X, 118.5, 120.5);
		Assert.InRange(outcome.CornerPoint.Y, 118.5, 120.5);
		// 竖边与横边正交，交角绝对值应≈90°（符号随拟合方向而定）。
		Assert.InRange(Math.Abs(outcome.CornerAngle), 85.0, 95.0);

		// 竖边两端的 x 一致；横边两端的 y 一致。
		Assert.InRange(Math.Abs(outcome.Line1.StartX - outcome.Line1.EndX), 0.0, 1.0);
		Assert.InRange(Math.Abs(outcome.Line2.StartY - outcome.Line2.EndY), 0.0, 1.0);
	}

	/// <summary>256×256 灰度图：白底 255，行 120..255 且 列 120..255 为黑块 0。</summary>
	private static ImageData BuildCornerImage()
	{
		const int width = 256;
		const int height = 256;
		byte[] buffer = new byte[width * height];
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = 255;
		}
		for (int y = 120; y < height; y++)
		{
			int row = y * width;
			for (int x = 120; x < width; x++)
			{
				buffer[row + x] = 0;
			}
		}
		return new ImageData(width, height, buffer, "gray8");
	}
}
