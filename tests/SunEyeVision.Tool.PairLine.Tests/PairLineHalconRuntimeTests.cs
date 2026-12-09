using System;
using SunEyeVision.Data;
using SunEyeVision.Tool.PairLine;
using Xunit;

namespace SunEyeVision.Tool.PairLine.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 合成图：200×200 灰度（白底 255）上画一条水平暗带（行 95..104、列 40..160，宽 10px）。
/// 检测区横向覆盖暗带（长轴 100、短轴 40），每个卡尺沿短轴取上下两条边，配对成平行线。
/// 断言落到真实测得的点数、线宽与两条线的位置，而不是只测参数解析。
/// </summary>
public class PairLineHalconRuntimeTests
{
	[Fact]
	public void Run_OnSyntheticDarkBand_FindsParallelEdgesAndWidth()
	{
		ImageData image = BuildBandImage();
		PairLineBox box = new PairLineBox(100, 100, 100, 40, 0);
		PairLineOptions options = new PairLineOptions
		{
			EdgeType = 1,
			Edge0Polarity = 3,
			Edge1Polarity = 3,
			EdgeStrength = 15,
			CaliperNum = 20,
			IdeaWidth = 10,
			AngleTol = 1,
			RejectNum = 0,
			RejectDist = 5,
			KernelSize = 2,
			ProjectLen = 5,
			FitInitType = 2,
			FitFun = 2
		};

		PairLineOutcome outcome = PairLineAlgorithm.Run(image, box, options, null);

		Assert.Equal(1, outcome.Status);
		// 20 个卡尺全部落在暗带内，应各取到一对边缘。
		Assert.Equal(20, outcome.Points0.Count);
		Assert.Equal(20, outcome.Points1.Count);

		// 暗带宽 10px：两侧边缘的间距均值应落在 10 附近（亚像素边界 94.5 / 104.5）。
		Assert.InRange(outcome.LineWidth, 9.0, 11.0);

		double line0Mid = (outcome.Line0.StartY + outcome.Line0.EndY) / 2d;
		double line1Mid = (outcome.Line1.StartY + outcome.Line1.EndY) / 2d;
		double midMid = (outcome.MidLine.StartY + outcome.MidLine.EndY) / 2d;

		// 边缘0 在搜索方向（+Y）之前，即上边缘；两线都应是水平线。
		Assert.InRange(line0Mid, 93.5, 95.5);
		Assert.InRange(line1Mid, 103.5, 105.5);
		Assert.InRange(Math.Abs(outcome.Line0.StartY - outcome.Line0.EndY), 0.0, 1.0);
		Assert.InRange(Math.Abs(outcome.Line1.StartY - outcome.Line1.EndY), 0.0, 1.0);
		// 中线应落在暗带中心 y≈99.5。
		Assert.InRange(midMid, 98.5, 100.5);
		Assert.InRange(line1Mid - line0Mid, 9.0, 11.0);
	}

	/// <summary>200×200 灰度图：白底 255，行 95..104、列 40..160 为暗带 0。</summary>
	private static ImageData BuildBandImage()
	{
		const int width = 200;
		const int height = 200;
		byte[] buffer = new byte[width * height];
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = 255;
		}
		for (int y = 95; y <= 104; y++)
		{
			int row = y * width;
			for (int x = 40; x <= 160; x++)
			{
				buffer[row + x] = 0;
			}
		}
		return new ImageData(width, height, buffer, "gray8");
	}
}
