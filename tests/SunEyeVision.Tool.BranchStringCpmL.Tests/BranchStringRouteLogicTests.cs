using System.Collections.Generic;
using SunEyeVision.Tool.BranchStringCpmL;
using Xunit;

namespace SunEyeVision.Tool.BranchStringCpmL.Tests;

/// <summary>
/// 分支字符命中判定自测。契约来源：ListParamStr.List2Str/Str2List（三段行表）+ 手册 13.14.4
/// （条件输入值 OK/NG；调试模式使能后不管是否匹配均执行）。
/// </summary>
public class BranchStringRouteLogicTests
{
	[Fact]
	public void Parse_ReadsIdValueAndDebugFlag()
	{
		List<BranchStringRoute> rows = BranchStringRouteLogic.Parse("11#OK#0$12#NG#1$");

		Assert.Equal(2, rows.Count);
		Assert.Equal(11, rows[0].ModuleId);
		Assert.Equal("OK", rows[0].InputValue);
		Assert.False(rows[0].DebugMode);
		Assert.True(rows[1].DebugMode);
	}

	[Fact]
	public void Parse_SkipsSegmentsWithMissingFields()
	{
		List<BranchStringRoute> rows = BranchStringRouteLogic.Parse("11#OK$12#NG#0$#x#1$13#NG#x$");

		Assert.Equal(2, rows.Count);
		Assert.Equal(12, rows[0].ModuleId);
		Assert.Equal(13, rows[1].ModuleId);
		Assert.False(rows[1].DebugMode);
	}

	[Fact]
	public void Select_MatchesExactConditionText()
	{
		List<BranchStringRoute> rows = BranchStringRouteLogic.Parse("1#OK#0$2#NG#0$");

		Assert.Equal(new[] { 1 }, BranchStringRouteLogic.Select(rows, "OK"));
		Assert.Equal(new[] { 2 }, BranchStringRouteLogic.Select(rows, "NG"));
	}

	[Fact]
	public void Select_IsCaseSensitive()
	{
		List<BranchStringRoute> rows = BranchStringRouteLogic.Parse("1#OK#0$");

		Assert.Empty(BranchStringRouteLogic.Select(rows, "ok"));
	}

	[Fact]
	public void Select_DebugModeRowAlwaysExecutes()
	{
		List<BranchStringRoute> rows = BranchStringRouteLogic.Parse("1#OK#0$2#NG#1$");

		Assert.Equal(new[] { 2 }, BranchStringRouteLogic.Select(rows, "其它"));
		Assert.Equal(new[] { 1, 2 }, BranchStringRouteLogic.Select(rows, "OK"));
	}

	[Fact]
	public void Select_PreservesRowOrder()
	{
		List<BranchStringRoute> rows = BranchStringRouteLogic.Parse("9#OK#0$3#OK#0$");

		Assert.Equal(new[] { 9, 3 }, BranchStringRouteLogic.Select(rows, "OK"));
	}

	[Fact]
	public void FormatBranchMatch_JoinsAndFallsBackToNoModule()
	{
		Assert.Equal("ID9;ID3;", BranchStringRouteLogic.FormatBranchMatch(new[] { 9, 3 }));
		Assert.Equal(string.Empty, BranchStringRouteLogic.FormatBranchMatch(new int[0]));
		Assert.Equal("No Module", BranchStringRouteLogic.NoRouteText);
	}

	[Fact]
	public void Parse_EmptyTextYieldsNoRows()
	{
		Assert.Empty(BranchStringRouteLogic.Parse(null));
		Assert.Empty(BranchStringRouteLogic.Parse(string.Empty));
	}
}
