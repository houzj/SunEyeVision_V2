using System;
using System.Collections.Generic;
using SunEyeVision.Tool.BranchModule_STD;
using Xunit;

namespace SunEyeVision.Tool.BranchModule_STD.Tests;

/// <summary>
/// 分支模块路线选择自测。契约来源：BranchModule_STD.dll 执行函数 FUN_1800078f0（0x1800078f0）
/// + 手册 13.14.3「分支模块」：按值索引比对条件输入值、按位索引按行序号取位。
/// </summary>
public class BranchRouteLogicTests
{
	[Fact]
	public void Parse_ReadsModuleIdAndValuePairs()
	{
		List<BranchRoute> rows = BranchRouteLogic.Parse("11#3$12#5$");

		Assert.Equal(2, rows.Count);
		Assert.Equal(11, rows[0].ModuleId);
		Assert.Equal(3, rows[0].IndexValue);
		Assert.Equal(12, rows[1].ModuleId);
		Assert.Equal(5, rows[1].IndexValue);
	}

	[Fact]
	public void Parse_SkipsEmptySegments()
	{
		List<BranchRoute> rows = BranchRouteLogic.Parse("7$9#1$");
		Assert.Single(rows);
		Assert.Equal(9, rows[0].ModuleId);
		Assert.Equal(1, rows[0].IndexValue);
	}

	[Fact]
	public void Parse_RejectsNonIntegerValue()
	{
		Assert.Throws<InvalidOperationException>(() => BranchRouteLogic.Parse("8#aa$9#1$"));
	}

	[Fact]
	public void Parse_BitPlaceholderNBecomesZero()
	{
		List<BranchRoute> rows = BranchRouteLogic.Parse("21#N$22#Defaults$23#4$");

		Assert.Equal(3, rows.Count);
		Assert.Equal(0, rows[0].IndexValue);
		Assert.Equal(0, rows[1].IndexValue);
		Assert.Equal(4, rows[2].IndexValue);
	}

	[Fact]
	public void SelectByValue_MatchesEqualValueAndNextModule()
	{
		List<BranchRoute> rows = BranchRouteLogic.Parse("1#7$2#7$3#8$");

		List<int> matched = BranchRouteLogic.SelectByValue(rows, 7, new List<uint> { 1u, 2u, 3u });

		Assert.Equal(new[] { 1, 2 }, matched);
	}

	[Fact]
	public void SelectByValue_ExcludesRowNotInNextModules()
	{
		List<BranchRoute> rows = BranchRouteLogic.Parse("1#7$2#7$");

		List<int> matched = BranchRouteLogic.SelectByValue(rows, 7, new List<uint> { 2u });

		Assert.Equal(new[] { 2 }, matched);
	}

	[Fact]
	public void SelectByBit_UsesRowOrderAsBitIndex()
	{
		// 输入 0b101 = 5：第 0 位与第 2 位为 1 → 行 0、行 2 命中（与模块 ID 无关）。
		List<BranchRoute> rows = BranchRouteLogic.Parse("100#N$200#N$300#N$");

		List<int> matched = BranchRouteLogic.SelectByBit(rows, 5, new List<uint> { 100u, 200u, 300u });

		Assert.Equal(new[] { 100, 300 }, matched);
	}

	[Fact]
	public void Select_DispatchByIndexUserSet()
	{
		List<BranchRoute> rows = BranchRouteLogic.Parse("1#5$2#N$");
		List<uint> next = new List<uint> { 1u, 2u };

		Assert.Equal(new[] { 1 }, BranchRouteLogic.Select(BranchRouteLogic.IndexByValue, rows, 5, next));
		Assert.Equal(new[] { 1 }, BranchRouteLogic.Select(BranchRouteLogic.IndexByBit, rows, 1, next));
	}

	[Fact]
	public void FormatBranchMatch_JoinsAsIdSemicolon()
	{
		Assert.Equal("ID3;ID9;", BranchRouteLogic.FormatBranchMatch(new[] { 3, 9 }));
	}

	[Fact]
	public void FormatBranchMatch_EmptyMeansNoModuleText()
	{
		Assert.Equal(string.Empty, BranchRouteLogic.FormatBranchMatch(new int[0]));
		Assert.Equal("No Module", BranchRouteLogic.NoRouteText);
	}
}
