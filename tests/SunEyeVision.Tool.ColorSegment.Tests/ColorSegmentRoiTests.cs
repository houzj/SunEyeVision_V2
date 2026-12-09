using SunEyeVision.Tool.ColorSegment;
using Xunit;

namespace SunEyeVision.Tool.ColorSegment.Tests;

/// <summary>
/// 检测区域按像素中心取掩膜：矩形半像素边界不多算一圈；扇环按距离/角度判定（与颜色抽取同口径）。
/// </summary>
public class ColorSegmentRoiTests
{
	[Fact]
	public void FullFrame_CoversEveryPixel()
	{
		ColorSegmentRoi roi = ColorSegmentRoi.FullFrame();

		bool[] mask = ColorSegmentAlgorithm.BuildRoiMask(roi, 8, 8);

		Assert.Equal(64, Count(mask));
	}

	[Fact]
	public void AxisAlignedBox_4x4Covers16Pixels()
	{
		ColorSegmentRoi roi = new ColorSegmentRoi
		{
			Type = 2,
			CenterX = 1.5,
			CenterY = 1.5,
			Width = 4.0,
			Height = 4.0,
			Angle = 0.0
		};

		bool[] mask = ColorSegmentAlgorithm.BuildRoiMask(roi, 8, 8);

		Assert.Equal(16, Count(mask));
		Assert.True(mask[0]);
		Assert.False(mask[4]);
		Assert.False(mask[4 * 8]);
	}

	[Fact]
	public void Annulus_UsesDistanceBand()
	{
		ColorSegmentRoi roi = new ColorSegmentRoi
		{
			Type = 3,
			CenterX = 3.5,
			CenterY = 3.5,
			InnerRadius = 1.0,
			OuterRadius = 2.0,
			StartAngle = 0.0,
			AngleExtend = 360.0
		};

		bool[] mask = ColorSegmentAlgorithm.BuildRoiMask(roi, 8, 8);

		Assert.False(mask[3 * 8 + 3]);
		Assert.True(mask[3 * 8 + 5]);
		Assert.False(mask[3 * 8 + 4]);
		Assert.False(mask[3 * 8 + 6]);
	}

	[Fact]
	public void Sector_ClockwiseFromStartAngle()
	{
		ColorSegmentRoi roi = new ColorSegmentRoi
		{
			Type = 3,
			CenterX = 3.5,
			CenterY = 3.5,
			InnerRadius = 0.0,
			OuterRadius = 3.0,
			StartAngle = 0.0,
			AngleExtend = 90.0
		};

		bool[] mask = ColorSegmentAlgorithm.BuildRoiMask(roi, 8, 8);

		Assert.True(mask[4 * 8 + 4]);
		Assert.True(mask[4 * 8 + 5]);
		Assert.False(mask[3 * 8 + 4]);
		Assert.False(mask[4 * 8 + 3]);
	}

	private static int Count(bool[] mask)
	{
		int count = 0;
		foreach (bool value in mask)
		{
			if (value)
			{
				count++;
			}
		}
		return count;
	}
}
