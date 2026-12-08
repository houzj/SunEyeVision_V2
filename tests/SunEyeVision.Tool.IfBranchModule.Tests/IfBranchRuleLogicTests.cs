using System;
using System.Collections.Generic;
using SunEyeVision.Tool.IfBranchModule;
using Xunit;

namespace SunEyeVision.Tool.IfBranchModule.Tests;

/// <summary>
/// 条件分支自测。契约来源：IfBranchText 行表（"{条件名}:{下限}:{上限}:{判断}:{执行模块ID};"，
/// IfBranchDynamicIO.cs:194-230）+ 手册 13.14.1「条件分支」（范围 OK/NG、判断项决定执行模块）。
/// </summary>
public class IfBranchRuleLogicTests
{
	[Fact]
	public void Parse_ReadsFiveFieldsPerRow()
	{
		List<IfBranchRule> rows = IfBranchRuleLogic.Parse("int0:1:100:1:31;float1:-2.5:2.5:2:32;");

		Assert.Equal(2, rows.Count);
		Assert.Equal("int0", rows[0].Name);
		Assert.Equal(1d, rows[0].Min);
		Assert.Equal(100d, rows[0].Max);
		Assert.Equal(IfBranchRule.StateOk, rows[0].State);
		Assert.Equal(31, rows[0].RunModuleId);
		Assert.Equal(2.5d, rows[1].Max);
		Assert.Equal(IfBranchRule.StateNg, rows[1].State);
	}

	[Fact]
	public void Parse_TrailingZeroAndEmptyTable()
	{
		Assert.Empty(IfBranchRuleLogic.Parse(string.Empty));
		Assert.Empty(IfBranchRuleLogic.Parse("0\0"));
		Assert.Single(IfBranchRuleLogic.Parse("int0:0:1:1:7;\0"));
	}

	[Fact]
	public void Parse_EmptyModuleIdBecomesMinusOne()
	{
		List<IfBranchRule> rows = IfBranchRuleLogic.Parse("int0:0:1:1:;");

		Assert.Single(rows);
		Assert.Equal(-1, rows[0].RunModuleId);
	}

	[Fact]
	public void IsInRange_IsClosedInterval()
	{
		IfBranchRule rule = new IfBranchRule { Min = 1d, Max = 100d };

		Assert.True(IfBranchRuleLogic.IsInRange(rule, true, 1d));
		Assert.True(IfBranchRuleLogic.IsInRange(rule, true, 100d));
		Assert.False(IfBranchRuleLogic.IsInRange(rule, true, 0.99d));
		Assert.False(IfBranchRuleLogic.IsInRange(rule, true, 100.01d));
		Assert.False(IfBranchRuleLogic.IsInRange(rule, false, 50d));
	}

	[Fact]
	public void Select_OkStateRoutesWhenInRange()
	{
		List<IfBranchRule> rows = IfBranchRuleLogic.Parse("int0:10:20:1:41;");

		Assert.Equal(new[] { 41 }, IfBranchRuleLogic.Select(rows, _ => (true, 15d)));
		Assert.Empty(IfBranchRuleLogic.Select(rows, _ => (true, 25d)));
	}

	[Fact]
	public void Select_NgStateRoutesWhenOutOfRange()
	{
		List<IfBranchRule> rows = IfBranchRuleLogic.Parse("int0:10:20:2:42;");

		Assert.Equal(new[] { 42 }, IfBranchRuleLogic.Select(rows, _ => (true, 25d)));
		Assert.Empty(IfBranchRuleLogic.Select(rows, _ => (true, 15d)));
	}

	[Fact]
	public void Select_SkipsRowWithoutRunModule()
	{
		List<IfBranchRule> rows = IfBranchRuleLogic.Parse("int0:10:20:1:;");

		Assert.Empty(IfBranchRuleLogic.Select(rows, _ => (true, 15d)));
	}

	[Fact]
	public void Select_ReportsEveryMatchingRow()
	{
		List<IfBranchRule> rows = IfBranchRuleLogic.Parse("int0:0:10:1:51;int1:0:10:1:52;int2:100:200:1:53;");
		Func<string, (bool, double)> read = name => name == "int2" ? (true, 150d) : (true, 5d);

		Assert.Equal(new[] { 51, 52, 53 }, IfBranchRuleLogic.Select(rows, read));
	}

	[Fact]
	public void FormatBranchMatch_JoinsIdsAndEmptyIsEmpty()
	{
		Assert.Equal("ID7;ID8;", IfBranchRuleLogic.FormatBranchMatch(new[] { 7, 8 }));
		Assert.Equal(string.Empty, IfBranchRuleLogic.FormatBranchMatch(new int[0]));
	}
}
