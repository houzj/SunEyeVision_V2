using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Tool.PeakFind;
using Xunit;

namespace SunEyeVision.Tool.PeakFind.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 合成图：256×256 灰度，上半白（255）、下半黑（0），形成一条水平边缘 y≈127.5（白→黑）。
/// 检测区取中心 160×120，避开图像左右边界；沿 ROI 高度轴（向下）扫描，
/// 极性应为 2（白到黑），峰值点落在边缘 y≈127.5，输出掩膜在 ROI 内 255、ROI 外 0。
/// </summary>
public class PeakFindHalconRuntimeTests
{
	[Fact]
	public void Run_OnStepEdge_FindsPeakAtBoundaryWithWhiteToBlackPolarity()
	{
		ImageData image = BuildStepImage();
		PeakFindBox box = new PeakFindBox(128, 128, 160, 120, 0);
		PeakFindOptions options = new PeakFindOptions
		{
			HalfKernelSize = 1,
			ContrastTH = 30,
			EdgePolarity = 2,
			ScanWidth = 1,
			NumLimitEnable = false
		};

		PeakFindOutcome outcome = PeakFindAlgorithm.Run(image, null, box, options,
			new List<(float[] Xs, float[] Ys)>());

		Assert.Equal(1, outcome.Status);
		Assert.NotEmpty(outcome.Edges);
		Assert.InRange(outcome.PeakIndex, 0, outcome.Edges.Count - 1);

		PeakFindEdge peak = outcome.Edges[outcome.PeakIndex];
		Assert.InRange(peak.Y, 126.0, 129.0);
		Assert.Equal(2, peak.Polarity);
		Assert.InRange(peak.Score, 30.0, 255.0);
		Assert.InRange(peak.Bias, -2.0, 2.0);
		Assert.All(outcome.Edges, edge => Assert.InRange(Math.Abs(edge.Y - 127.5), 0.0, 1.5));

		Assert.NotNull(outcome.OutputMask);
		Assert.Equal(256, outcome.OutputMask.Width);
		Assert.Equal(256, outcome.OutputMask.Height);
		Assert.Equal(255, outcome.OutputMask.ImageBuffer[128 * 256 + 128]);
		Assert.Equal(0, outcome.OutputMask.ImageBuffer[10 * 256 + 10]);
	}

	/// <summary>256×256 灰度图：行 0..127 白（255），行 128..255 黑（0）。</summary>
	private static ImageData BuildStepImage()
	{
		const int width = 256;
		const int height = 256;
		byte[] buffer = new byte[width * height];
		for (int y = 0; y < height; y++)
		{
			byte value = y < 128 ? (byte)255 : (byte)0;
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				buffer[row + x] = value;
			}
		}
		return new ImageData(width, height, buffer, "gray8");
	}
}
