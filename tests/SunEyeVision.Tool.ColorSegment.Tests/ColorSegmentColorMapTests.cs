using SunEyeVision.Tool.ColorSegment;
using Xunit;

namespace SunEyeVision.Tool.ColorSegment.Tests;

/// <summary>
/// 渲染颜色：原厂参数页色块按三通道中点换算（RangeInfo.SetColor:658-681、
/// HSV2RGB:694-769、HSI2RGB:771-812），输出渲染图沿用同一口径。
/// </summary>
public class ColorSegmentColorMapTests
{
	[Fact]
	public void RgbRange_UsesChannelMidpoints()
	{
		ColorSegmentRange range = new ColorSegmentRange
		{
			ColorSpace = 1,
			C1Low = 10,
			C1High = 20,
			C2Low = 30,
			C2High = 40,
			C3Low = 50,
			C3High = 60
		};

		(byte R, byte G, byte B) color = ColorSegmentColorMap.FromRange(range);

		Assert.Equal(15, color.R);
		Assert.Equal(35, color.G);
		Assert.Equal(55, color.B);
	}

	[Fact]
	public void HsvRange_MidGreenIsPureGreen()
	{
		ColorSegmentRange range = new ColorSegmentRange
		{
			ColorSpace = 2,
			C1Low = 85,
			C1High = 85,
			C2Low = 255,
			C2High = 255,
			C3Low = 255,
			C3High = 255
		};

		(byte R, byte G, byte B) color = ColorSegmentColorMap.FromRange(range);

		Assert.Equal(0, color.R);
		Assert.Equal(255, color.G);
		Assert.Equal(0, color.B);
	}

	[Fact]
	public void HsvRange_HueWrapMidpointStaysRed()
	{
		ColorSegmentRange range = new ColorSegmentRange
		{
			ColorSpace = 2,
			C1Low = 250,
			C1High = 5,
			C2Low = 255,
			C2High = 255,
			C3Low = 255,
			C3High = 255
		};

		(byte R, byte G, byte B) color = ColorSegmentColorMap.FromRange(range);

		Assert.Equal(255, color.R);
		Assert.Equal(0, color.G);
		Assert.True(color.B <= 5);
	}

	[Fact]
	public void HsiRange_ZeroHueIsRed()
	{
		ColorSegmentRange range = new ColorSegmentRange
		{
			ColorSpace = 3,
			C1Low = 0,
			C1High = 0,
			C2Low = 255,
			C2High = 255,
			C3Low = 255,
			C3High = 255
		};

		(byte R, byte G, byte B) color = ColorSegmentColorMap.FromRange(range);

		Assert.Equal(255, color.R);
		Assert.Equal(0, color.G);
		Assert.Equal(0, color.B);
	}
}
