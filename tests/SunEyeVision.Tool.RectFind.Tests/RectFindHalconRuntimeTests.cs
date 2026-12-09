using System;
using SunEyeVision.Data;
using SunEyeVision.Tool.RectFind;
using Xunit;

namespace SunEyeVision.Tool.RectFind.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 合成图：256×256 灰度（白底 255），画一个 100×100 黑色实心矩形（行 80..179、列 90..189）。
/// 四边亚像素边界为 x≈89.5/189.5、y≈79.5/179.5，真实矩形中心 (139.5,129.5)、宽高各 100。
/// 检测区比目标大一圈，四条边的卡尺各自跨过目标对应边；工具应组装出这一中心/宽高。
/// </summary>
public class RectFindHalconRuntimeTests
{
	[Fact]
	public void Run_OnSyntheticBlackRectangle_ReportsCenterAndSize()
	{
		ImageData image = BuildRectangleImage();
		RectFindBox box = new RectFindBox(139.5, 129.5, 160, 160, 0);
		RectFindOptions options = new RectFindOptions
		{
			EdgeType = 3,
			EdgeUpPolarity = 3,
			EdgeDownPolarity = 3,
			EdgeLeftPolarity = 3,
			EdgeRightPolarity = 3,
			EdgeStrength = 5,
			CaliperNum = 30,
			IdeaWidth = 10,
			IdeaHeight = 10,
			KernelSize = 1,
			ProjectLen = 5,
			RejectNum = 0,
			RejectDist = 5,
			FitInitType = 2,
			FitFun = 2
		};

		RectFindOutcome outcome = RectFindAlgorithm.Run(image, box, options, null);

		Assert.Equal(1, outcome.Status);
		Assert.NotNull(outcome.Rect);
		Assert.InRange(outcome.Rect.CenterX, 138.0, 141.0);
		Assert.InRange(outcome.Rect.CenterY, 128.0, 131.0);
		Assert.InRange(outcome.Rect.Width, 98.0, 102.0);
		Assert.InRange(outcome.Rect.Height, 98.0, 102.0);
		// 上边沿水平方向拟合，矩形角度应接近 0。
		Assert.InRange(Math.Abs(outcome.Rect.AngleDegrees), 0.0, 1.0);
		Assert.True(outcome.Points.Count >= 40, $"参与拟合的边缘点过少：{outcome.Points.Count}");
	}

	/// <summary>256×256 灰度图：白底 255，行 80..179 且 列 90..189 为黑块 0（100×100）。</summary>
	private static ImageData BuildRectangleImage()
	{
		const int width = 256;
		const int height = 256;
		byte[] buffer = new byte[width * height];
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = 255;
		}
		for (int y = 80; y <= 179; y++)
		{
			int row = y * width;
			for (int x = 90; x <= 189; x++)
			{
				buffer[row + x] = 0;
			}
		}
		return new ImageData(width, height, buffer, "gray8");
	}
}
