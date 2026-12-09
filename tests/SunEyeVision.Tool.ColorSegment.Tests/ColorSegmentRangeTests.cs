using System;
using System.Collections.Generic;
using SunEyeVision.Tool.ColorSegment;
using Xunit;

namespace SunEyeVision.Tool.ColorSegment.Tests;

/// <summary>
/// 颜色范围序列化解析（ColorSegmentList.cs:520-644 的 14 字段顺序）与类别灰度分配
/// （原厂帮助示例 绿色=15、红色=31）。
/// </summary>
public class ColorSegmentRangeTests
{
	[Fact]
	public void ParseRanges_DefaultEntry_MatchesDeclarationDefaults()
	{
		List<ColorSegmentRange> ranges = ColorSegmentAlgorithm.ParseRanges(
			"255,0,255,0,255,0,2,0,1,1,100,100,1,class1");

		ColorSegmentRange range = Assert.Single(ranges);
		Assert.Equal(255, range.C1High);
		Assert.Equal(0, range.C1Low);
		Assert.Equal(255, range.C2High);
		Assert.Equal(0, range.C2Low);
		Assert.Equal(255, range.C3High);
		Assert.Equal(0, range.C3Low);
		Assert.Equal(2, range.ColorSpace);
		Assert.False(range.Inverted);
		Assert.True(range.Enabled);
		Assert.True(range.UseGlobalAreaParam);
		Assert.Equal(100, range.HoleArea);
		Assert.Equal(100, range.ClutterArea);
		Assert.Equal("class1", range.ClassName);
	}

	[Fact]
	public void ParseRanges_Field9Zero_MeansIndependentAreaParams()
	{
		List<ColorSegmentRange> ranges = ColorSegmentAlgorithm.ParseRanges(
			"10,20,30,40,50,60,1,0,1,0,7,8,1,red");

		ColorSegmentRange range = Assert.Single(ranges);
		Assert.False(range.UseGlobalAreaParam);
		Assert.Equal(7, range.HoleArea);
		Assert.Equal(8, range.ClutterArea);
		Assert.Equal("red", range.ClassName);
	}

	[Fact]
	public void ParseRanges_RejectsWrongFieldCount()
	{
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(
			() => ColorSegmentAlgorithm.ParseRanges("255,0,255,0,255,0,2,0,1"));
		Assert.Contains("14 个字段", error.Message);
	}

	[Fact]
	public void ParseRanges_RejectsUnknownColorSpace()
	{
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(
			() => ColorSegmentAlgorithm.ParseRanges("255,0,255,0,255,0,9,0,1,1,100,100,1,class1"));
		Assert.Contains("颜色空间", error.Message);
	}

	[Fact]
	public void ParseRanges_RejectsMoreThan16Ranges()
	{
		string entry = "255,0,255,0,255,0,2,0,1,1,100,100,1,class1";
		string text = string.Join("#", System.Linq.Enumerable.Repeat(entry, 17));
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(
			() => ColorSegmentAlgorithm.ParseRanges(text));
		Assert.Contains("上限 16", error.Message);
	}

	[Fact]
	public void BuildClasses_GroupsSameName_AndAssignsGray15And31()
	{
		List<ColorSegmentRange> ranges = ColorSegmentAlgorithm.ParseRanges(
			"0,10,0,255,0,255,2,0,1,1,100,100,1,green#" +
			"20,30,0,255,0,255,2,0,1,1,100,100,1,green#" +
			"240,255,0,255,0,255,2,0,1,1,100,100,1,red");

		List<ColorSegmentClass> classes = ColorSegmentAlgorithm.BuildClasses(ranges);

		Assert.Equal(2, classes.Count);
		Assert.Equal("green", classes[0].Name);
		Assert.Equal(15, classes[0].GrayValue);
		Assert.Equal(2, classes[0].Ranges.Count);
		Assert.Equal("red", classes[1].Name);
		Assert.Equal(31, classes[1].GrayValue);
		Assert.Equal(15, ranges[0].LabelValue);
		Assert.Equal(15, ranges[1].LabelValue);
		Assert.Equal(31, ranges[2].LabelValue);
	}

	[Fact]
	public void BuildClasses_IgnoresUncheckedRanges()
	{
		List<ColorSegmentRange> ranges = ColorSegmentAlgorithm.ParseRanges(
			"0,10,0,255,0,255,2,0,0,1,100,100,1,unused#" +
			"20,30,0,255,0,255,2,0,1,1,100,100,1,used");

		List<ColorSegmentClass> classes = ColorSegmentAlgorithm.BuildClasses(ranges);

		ColorSegmentClass cls = Assert.Single(classes);
		Assert.Equal("used", cls.Name);
		Assert.Equal(15, cls.GrayValue);
	}

	[Fact]
	public void BuildClasses_ThrowsWhenNoRangeChecked()
	{
		List<ColorSegmentRange> ranges = ColorSegmentAlgorithm.ParseRanges(
			"0,10,0,255,0,255,2,0,0,1,100,100,1,unused");
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(
			() => ColorSegmentAlgorithm.BuildClasses(ranges));
		Assert.Contains("没有勾选", error.Message);
	}

	[Fact]
	public void BuildClasses_SixteenClassesReachGray255()
	{
		List<string> entries = new List<string>();
		for (int i = 0; i < 16; i++)
		{
			entries.Add($"0,10,0,255,0,255,2,0,1,1,100,100,1,c{i}");
		}
		List<ColorSegmentRange> ranges = ColorSegmentAlgorithm.ParseRanges(string.Join("#", entries));

		List<ColorSegmentClass> classes = ColorSegmentAlgorithm.BuildClasses(ranges);

		Assert.Equal(16, classes.Count);
		Assert.Equal(15, classes[0].GrayValue);
		Assert.Equal(255, classes[15].GrayValue);
	}
}
