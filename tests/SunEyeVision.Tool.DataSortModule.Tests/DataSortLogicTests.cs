using System;
using System.Collections.Generic;
using SunEyeVision.Tool.DataSortModule;
using Xunit;

namespace SunEyeVision.Tool.DataSortModule.Tests;

/// <summary>
/// 数据排序自测。契约来源：
/// 用户手册 13.14.20（组合排序：前一规则无法区分时用后面的规则；int/float 顺序/倒序；point 顺时针/逆时针）；
/// DataSortModule.dll 比较器 FUN_18000bf80、point 键 FUN_18000c580、CheckDataNum FUN_18000ebd0。
/// </summary>
public class DataSortLogicTests
{
	[Fact]
	public void ParseInputText_KeepsOrderAndSplitsType()
	{
		List<DataSortRow> rows = DataSortLogic.ParseInputText("out:POINT:Match.points[];score:float:Match.score[];");

		Assert.Equal(2, rows.Count);
		Assert.Equal("out", rows[0].Name);
		Assert.Equal("POINT", rows[0].ValueType);
		Assert.Equal("Match.points[]", rows[0].SourcePath);
		Assert.Equal("score", rows[1].Name);
		Assert.Equal("float", rows[1].ValueType);
	}

	[Fact]
	public void ParseInputText_RejectsMissingSeparator()
	{
		Assert.Throws<InvalidOperationException>(() => DataSortLogic.ParseInputText("out;"));
	}

	[Fact]
	public void ParseSortText_StripsPercentAndKeepsFourFields()
	{
		List<DataSortRule> rules = DataSortLogic.ParseSortText("%Match.out.pointx[]%:0:0:point;%Match.score[]%:1:1:float;");

		Assert.Equal(2, rules.Count);
		Assert.Equal("Match.out.pointx[]", rules[0].KeyPath);
		Assert.Equal(0, rules[0].SortType);
		Assert.Equal(0, rules[0].RuleId);
		Assert.Equal("point", rules[0].TypeName);
		Assert.Equal(1, rules[1].SortType);
		Assert.Equal("float", rules[1].TypeName);
	}

	[Fact]
	public void ParseSortText_EmptyKeyThrows()
	{
		// 原厂 UpdateCollectAndRule：键为 "%%" 时 Process 返回 0xE000031B（未订阅排序参数）。
		Assert.Throws<InvalidOperationException>(() => DataSortLogic.ParseSortText("%%:0:0:int;"));
	}

	[Fact]
	public void ParseSortText_RejectsWrongFieldCount()
	{
		Assert.Throws<InvalidOperationException>(() => DataSortLogic.ParseSortText("%Match.score%:0:int;"));
	}

	[Theory]
	[InlineData("DataSortModule.out[]", "out")]
	[InlineData("Match.pointx[]", "pointx")]
	[InlineData("out", "out")]
	public void ExtractIoName_TakesSegmentAfterLastDot(string path, string expected)
	{
		Assert.Equal(expected, DataSortLogic.ExtractIoName(path));
	}

	[Fact]
	public void ComputePointKeys_UsesCentroidAndQuadrants()
	{
		// 四个点分居四个象限（图像坐标 y 向下）：(10,10) (10,-10) (-10,-10) (-10,10)，质心 (0,0)。
		float[] xs = { 10f, 10f, -10f, -10f };
		float[] ys = { 10f, -10f, -10f, 10f };

		DataSortLogic.ComputePointKeys(xs, ys, out int[] quadrants, out float[] slopes);

		Assert.Equal(new[] { 1, 2, 3, 4 }, quadrants);
		Assert.Equal(new[] { 1f, -1f, 1f, -1f }, slopes);
	}

	[Fact]
	public void ComputePointKeys_VerticalOffsetGivesMaxSlope()
	{
		// 质心 (10,5)：两点 dx 均为 0，斜率记 float.MaxValue。
		float[] xs = { 10f, 10f };
		float[] ys = { 0f, 10f };

		DataSortLogic.ComputePointKeys(xs, ys, out int[] quadrants, out float[] slopes);

		Assert.Equal(new[] { 3, 4 }, quadrants);
		Assert.Equal(float.MaxValue, slopes[0]);
		Assert.Equal(float.MaxValue, slopes[1]);
	}

	[Fact]
	public void BuildPermutation_IntAscending_IsStable()
	{
		SortKeyColumn column = new SortKeyColumn
		{
			Kind = SortFieldKind.Int,
			Descending = false,
			IntValues = new[] { 3, 1, 2, 1 }
		};

		int[] order = DataSortLogic.BuildPermutation(new[] { column }, 4);

		Assert.Equal(new[] { 1, 3, 2, 0 }, order);
	}

	[Fact]
	public void BuildPermutation_IntDescending()
	{
		SortKeyColumn column = new SortKeyColumn
		{
			Kind = SortFieldKind.Int,
			Descending = true,
			IntValues = new[] { 3, 1, 2, 1 }
		};

		int[] order = DataSortLogic.BuildPermutation(new[] { column }, 4);

		Assert.Equal(new[] { 0, 2, 1, 3 }, order);
	}

	[Fact]
	public void BuildPermutation_SecondRuleBreaksTie()
	{
		SortKeyColumn first = new SortKeyColumn
		{
			Kind = SortFieldKind.Int,
			Descending = false,
			IntValues = new[] { 1, 1, 2 }
		};
		SortKeyColumn second = new SortKeyColumn
		{
			Kind = SortFieldKind.Float,
			Descending = true,
			FloatValues = new[] { 5f, 9f, 1f }
		};

		int[] order = DataSortLogic.BuildPermutation(new[] { first, second }, 3);

		Assert.Equal(new[] { 1, 0, 2 }, order);
	}

	[Fact]
	public void BuildPermutation_PointRule_TypeZeroSortsQuadrantDescending()
	{
		// 象限 2、1、4 的点；类型 0（顺时针）= 象限降序。
		SortKeyColumn column = new SortKeyColumn
		{
			Kind = SortFieldKind.Point,
			Descending = false,
			Xs = new[] { 1f, 1f, -1f },
			Ys = new[] { 1f, -1f, 1f },
			Quadrants = new[] { 1, 2, 4 },
			Slopes = new[] { 1f, -1f, -1f }
		};

		int[] order = DataSortLogic.BuildPermutation(new[] { column }, 3);

		Assert.Equal(new[] { 2, 1, 0 }, order);
	}

	[Fact]
	public void BuildPermutation_PointRule_TypeOneSortsQuadrantAscending()
	{
		SortKeyColumn column = new SortKeyColumn
		{
			Kind = SortFieldKind.Point,
			Descending = true,
			Xs = new[] { 1f, 1f, -1f },
			Ys = new[] { 1f, -1f, 1f },
			Quadrants = new[] { 1, 2, 4 },
			Slopes = new[] { 1f, -1f, -1f }
		};

		int[] order = DataSortLogic.BuildPermutation(new[] { column }, 3);

		Assert.Equal(new[] { 0, 1, 2 }, order);
	}

	[Fact]
	public void ApplyPermutation_ReordersColumn()
	{
		int[] sorted = DataSortLogic.ApplyPermutation(new[] { 10, 20, 30 }, new[] { 2, 0, 1 });

		Assert.Equal(new[] { 30, 10, 20 }, sorted);
	}
}
