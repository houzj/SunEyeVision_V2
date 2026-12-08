using System;
using System.Collections.Generic;
using SunEyeVision.Tool.IfModule;
using Xunit;

namespace SunEyeVision.Tool.IfModule.Tests;

/// <summary>
/// 条件检测自测。契约来源：IFText 行表（"{条件名}:{下限}:{上限}:{注释};"，IfDynamicIO.cs:304-339）
/// + 手册 13.14.2（任意=逻辑或、全部=逻辑与；结果 STRING/INT；条件项结果/状态数组）。
/// </summary>
public class IfConditionLogicTests
{
	[Fact]
	public void Parse_ReadsNameRangeAndRemark()
	{
		List<IfConditionRule> rows = IfConditionLogic.Parse("int0:500:1000:宽度;float1:0.5:1:评分;");

		Assert.Equal(2, rows.Count);
		Assert.Equal("int0", rows[0].Name);
		Assert.Equal(500d, rows[0].Min);
		Assert.Equal(1000d, rows[0].Max);
		Assert.Equal("宽度", rows[0].Remark);
		Assert.Equal("评分", rows[1].Remark);
	}

	[Fact]
	public void Parse_TrailingZeroAndEmptyTable()
	{
		Assert.Empty(IfConditionLogic.Parse(string.Empty));
		Assert.Empty(IfConditionLogic.Parse("0\0"));
		Assert.Single(IfConditionLogic.Parse("int0:0:1:;\0"));
	}

	[Fact]
	public void Evaluate_UsesClosedInterval()
	{
		List<IfConditionRule> rows = IfConditionLogic.Parse("int0:500:1000:;");
		Func<string, (bool, double)> read = _ => (true, 500d);

		Assert.True(IfConditionLogic.Evaluate(rows, read)[0].Ok);
		Assert.False(IfConditionLogic.Evaluate(rows, _ => (true, 499d))[0].Ok);
		Assert.False(IfConditionLogic.Evaluate(rows, _ => (false, 500d))[0].Ok);
	}

	[Fact]
	public void Evaluate_ReportsOkNgTextAndStatusPerItem()
	{
		List<IfConditionRule> rows = IfConditionLogic.Parse("int0:0:10:;int1:0:10:;");
		Func<string, (bool, double)> read = name => name == "int0" ? (true, 5d) : (true, 50d);

		List<IfConditionOutcome> outcomes = IfConditionLogic.Evaluate(rows, read);

		Assert.Equal("OK", outcomes[0].Text);
		Assert.Equal(1, outcomes[0].Status);
		Assert.Equal("NG", outcomes[1].Text);
		Assert.Equal(0, outcomes[1].Status);
	}

	[Fact]
	public void Aggregate_AllRequiresEveryItem()
	{
		List<IfConditionOutcome> all = new List<IfConditionOutcome> { new IfConditionOutcome(true), new IfConditionOutcome(true) };
		List<IfConditionOutcome> mixed = new List<IfConditionOutcome> { new IfConditionOutcome(true), new IfConditionOutcome(false) };

		Assert.True(IfConditionLogic.Aggregate(IfConditionLogic.ModeAll, all));
		Assert.False(IfConditionLogic.Aggregate(IfConditionLogic.ModeAll, mixed));
	}

	[Fact]
	public void Aggregate_AnyRequiresOneItem()
	{
		List<IfConditionOutcome> mixed = new List<IfConditionOutcome> { new IfConditionOutcome(false), new IfConditionOutcome(true) };
		List<IfConditionOutcome> none = new List<IfConditionOutcome> { new IfConditionOutcome(false), new IfConditionOutcome(false) };

		Assert.True(IfConditionLogic.Aggregate(IfConditionLogic.ModeAny, mixed));
		Assert.False(IfConditionLogic.Aggregate(IfConditionLogic.ModeAny, none));
	}

	[Fact]
	public void Aggregate_EmptyConditionTableIsNg()
	{
		Assert.False(IfConditionLogic.Aggregate(IfConditionLogic.ModeAll, new List<IfConditionOutcome>()));
		Assert.False(IfConditionLogic.Aggregate(IfConditionLogic.ModeAny, new List<IfConditionOutcome>()));
	}

	[Fact]
	public void ParseLogicalMode_DefaultsToAllAndAcceptsAny()
	{
		Assert.Equal(IfConditionLogic.ModeAll, IfConditionLogic.ParseLogicalMode(null));
		Assert.Equal(IfConditionLogic.ModeAll, IfConditionLogic.ParseLogicalMode(string.Empty));
		Assert.Equal(IfConditionLogic.ModeAny, IfConditionLogic.ParseLogicalMode("2"));
	}
}
