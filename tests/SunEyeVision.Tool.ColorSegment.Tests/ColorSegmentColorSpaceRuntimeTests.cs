using SunEyeVision.Data;
using SunEyeVision.Tool.ColorSegment;
using Xunit;

namespace SunEyeVision.Tool.ColorSegment.Tests;

/// <summary>
/// 真实 HALCON 运行：颜色分割的三种颜色空间（RGB / HSV / HSI）三通道阈值路径都要与声明一致。
/// 合成图同 T134 场景：8×8 RGB 绿底 (0,255,0) + 2×2 红块 (255,0,0)，面积参数置 0。
/// HSV 路径已在 ColorSegmentHalconRuntimeTests 覆盖，这里补 RGB 与 HSI。
/// </summary>
public class ColorSegmentColorSpaceRuntimeTests
{
	private const int Size = 8;

	[Fact]
	public void Run_RgbSpace_ThresholdsThreeChannelsDirectly()
	{
		// RGB 空间：R 200..255、G 0..50、B 0..50 命中纯红块。
		ColorSegmentOptions options = BuildOptions("255,200,50,0,50,0,1,0,1,1,0,1,1,red");

		ColorSegmentOutcome outcome = ColorSegmentAlgorithm.Run(BuildColorImage(), ColorSegmentRoi.FullFrame(), options);

		Assert.Equal(4, outcome.TotalArea);
		Assert.Equal(15, outcome.LabelImage.ImageBuffer[2 * Size + 5]);
		Assert.Equal(0, outcome.LabelImage.ImageBuffer[0]);
	}

	[Fact]
	public void Run_HsiSpace_UsesHueOnFirstChannel()
	{
		// HSI 空间：H 75..100 命中纯绿底（H=120°→85），纯红 H=0 不命中。
		ColorSegmentOptions options = BuildOptions("100,75,255,0,255,0,3,0,1,1,0,1,1,green");

		ColorSegmentOutcome outcome = ColorSegmentAlgorithm.Run(BuildColorImage(), ColorSegmentRoi.FullFrame(), options);

		Assert.Equal(60, outcome.TotalArea);
		Assert.Equal(15, outcome.LabelImage.ImageBuffer[0]);
		Assert.Equal(0, outcome.LabelImage.ImageBuffer[2 * Size + 5]);
	}

	private static ColorSegmentOptions BuildOptions(string specification)
	{
		ColorSegmentOptions options = new ColorSegmentOptions
		{
			GlobalHoleArea = 0,
			GlobalClutterArea = 0,
			AreaLimitEnable = false
		};
		options.Ranges.AddRange(ColorSegmentAlgorithm.ParseRanges(specification));
		return options;
	}

	/// <summary>8×8 RGB：全绿 (0,255,0)，行 2..3、列 5..6 的红块 (255,0,0)。</summary>
	private static ImageData BuildColorImage()
	{
		byte[] buffer = new byte[Size * Size * 3];
		for (int i = 0; i < Size * Size; i++)
		{
			buffer[i * 3] = 0;
			buffer[i * 3 + 1] = 255;
			buffer[i * 3 + 2] = 0;
		}
		for (int y = 2; y <= 3; y++)
		{
			for (int x = 5; x <= 6; x++)
			{
				int offset = (y * Size + x) * 3;
				buffer[offset] = 255;
				buffer[offset + 1] = 0;
				buffer[offset + 2] = 0;
			}
		}
		return new ImageData(Size, Size, buffer, "rgb24");
	}
}
