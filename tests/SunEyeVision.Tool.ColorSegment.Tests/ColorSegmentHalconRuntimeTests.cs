using SunEyeVision.Data;
using SunEyeVision.Tool.ColorSegment;
using Xunit;

namespace SunEyeVision.Tool.ColorSegment.Tests;

/// <summary>
/// 真实 HALCON 运行链自测（本机许可走硬件加密狗，运行时可用）。
///
/// 固化临时宿主实测过的合成场景：8×8 RGB（全图 64 像素），绿色底（0,255,0）叠一个 2×2 红块（255,0,0）。
/// 两个颜色范围按名称分组：绿色→class1（灰度 15）、红色→class2（灰度 31）。
/// 全图结果：总面积 64、绿=15、红=31；4×4 矩形 ROI 只覆盖绿区时总面积 16。
/// 面积参数置 0，避免默认杂斑面积（100）把 4 像素的小红块筛掉。
/// </summary>
public class ColorSegmentHalconRuntimeTests
{
	private const int Size = 8;

	[Fact]
	public void Run_FullFrame_LabelsGreenAndRedClasses()
	{
		ImageData image = BuildColorImage();
		ColorSegmentOptions options = BuildOptions();

		ColorSegmentOutcome outcome = ColorSegmentAlgorithm.Run(image, ColorSegmentRoi.FullFrame(), options);

		Assert.Equal(64, outcome.TotalArea);
		Assert.Equal(new[] { "class1", "class2" }, outcome.ClassNames.ToArray());
		Assert.Equal(new[] { 15, 31 }, outcome.GrayValues.ToArray());
		Assert.True(outcome.Passed);

		// 全图左上 (0,0) 是绿底，红块在行 2..3、列 5..6。
		Assert.Equal(15, outcome.LabelImage.ImageBuffer[0]);
		Assert.Equal(31, outcome.LabelImage.ImageBuffer[2 * Size + 5]);
	}

	[Fact]
	public void Run_RectangleRoi_OnlyCountsGreenAreaInsideRoi()
	{
		ImageData image = BuildColorImage();
		ColorSegmentOptions options = BuildOptions();
		ColorSegmentRoi roi = new ColorSegmentRoi
		{
			Type = 2,
			CenterX = 2,
			CenterY = 2,
			Width = 4,
			Height = 4,
			Angle = 0
		};

		ColorSegmentOutcome outcome = ColorSegmentAlgorithm.Run(image, roi, options);

		// 4×4 矩形 ROi 覆盖行 0..3、列 0..3，全部是绿底（红块在列 5..6 之外）。
		Assert.Equal(16, outcome.TotalArea);
		Assert.Equal(15, outcome.LabelImage.ImageBuffer[0]);
		Assert.Equal(15, outcome.LabelImage.ImageBuffer[3 * Size + 3]);
	}

	private static ColorSegmentOptions BuildOptions()
	{
		// 14 字段/范围：C1High,C1Low,C2High,C2Low,C3High,C3Low,颜色空间(2=HSV),
		// 颜色反转,使能,使用全局面积参数,自身孔洞面积,自身杂斑面积,自动设定,类别名称。
		string specification =
			"100,75,255,0,255,0,2,0,1,1,0,1,1,class1#" +
			"10,0,255,0,255,0,2,0,1,1,0,1,1,class2";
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
