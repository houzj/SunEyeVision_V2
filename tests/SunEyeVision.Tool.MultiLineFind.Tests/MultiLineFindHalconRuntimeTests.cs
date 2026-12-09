using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.MultiLineFind;
using Xunit;

namespace SunEyeVision.Tool.MultiLineFind.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 合成图：256×256 灰度（白底 255）上画一条水平暗带（行 110..119、列 20..235，宽 10px）。
/// 该暗带产生上下两条水平边缘（y≈109.5 与 y≈119.5）；工具应检出这两条直线并按内群点数排序。
/// </summary>
public class MultiLineFindHalconRuntimeTests
{
	[Fact]
	public void Run_OnSyntheticDarkBand_FindsTwoHorizontalEdges()
	{
		ImageData image = BuildBandImage();
		MultiLineFindBox box = new MultiLineFindBox(128, 128, 256, 256, 0);
		MultiLineFindOptions options = new MultiLineFindOptions
		{
			GradientFieldSize = 2,
			ProjectionLength = 10,
			EdgeThreshold = 5,
			NormalContrast = 0,
			EdgePolarity = 3,
			EdgeAngleTolerance = 20,
			EdgeDistTolerance = 1,
			LineMaxNum = 2,
			LineCoverage = 10,
			LineRotationTolerance = 10,
			LineFitFun = 2,
			SortType = 1,
			EdgesNumMax = 5000
		};

		MultiLineFindOutcome outcome = MultiLineFindAlgorithm.Run(image, box, options,
			new List<(float[] Xs, float[] Ys)>());

		Assert.Equal(1, outcome.Status);
		Assert.Equal(2, outcome.Lines.Count);

		// 两条线分别是暗带的上/下边缘，按内群点降序排序后位置仍应锁定在 y≈109.5/119.5。
		double firstMid = (outcome.Lines[0].StartY + outcome.Lines[0].EndY) / 2d;
		double secondMid = (outcome.Lines[1].StartY + outcome.Lines[1].EndY) / 2d;
		double upper = Math.Min(firstMid, secondMid);
		double lower = Math.Max(firstMid, secondMid);
		Assert.InRange(upper, 108.5, 110.5);
		Assert.InRange(lower, 118.5, 120.5);

		Assert.All(outcome.Lines, line =>
		{
			Assert.InRange(Math.Abs(line.AngleDegrees), 0.0, 5.0);
			Assert.True(line.InliersNum > 100, $"内群点过少：{line.InliersNum}");
		});
	}

	/// <summary>256×256 灰度图：白底 255，行 110..119、列 20..235 为暗带 0。</summary>
	private static ImageData BuildBandImage()
	{
		const int width = 256;
		const int height = 256;
		byte[] buffer = new byte[width * height];
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = 255;
		}
		for (int y = 110; y <= 119; y++)
		{
			int row = y * width;
			for (int x = 20; x <= 235; x++)
			{
				buffer[row + x] = 0;
			}
		}
		return new ImageData(width, height, buffer, "gray8");
	}
}
