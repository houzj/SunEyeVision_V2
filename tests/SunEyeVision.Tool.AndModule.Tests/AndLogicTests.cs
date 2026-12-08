using System;
using System.Collections.Generic;
using SunEyeVision.Tool.AndModule;
using Xunit;

namespace SunEyeVision.Tool.AndModule.Tests;

/// <summary>
/// 逻辑运算判定自测。语义来源：AndModule.dll FUN_180007890（归约与取反）、
/// FUN_180008460（StrAndResult 初始化为 OK/NG）、AndModuleAlgorithmTab.xml（模式值 1/2/3/4/5）。
/// </summary>
public class AndLogicTests
{
	private static List<(bool HasValue, int Value)> Rows(params int[] values)
	{
		List<(bool HasValue, int Value)> rows = new List<(bool HasValue, int Value)>();
		foreach (int value in values)
		{
			rows.Add((true, value));
		}
		return rows;
	}

	[Fact]
	public void And_AllTrue_ReturnsOne()
	{
		Assert.Equal((1, 1), AndLogic.Evaluate(AndLogic.ModeAnd, Rows(1, 2, 3)));
	}

	[Fact]
	public void And_HasFalse_ReturnsZero()
	{
		Assert.Equal((0, 1), AndLogic.Evaluate(AndLogic.ModeAnd, Rows(1, 0, 3)));
	}

	[Fact]
	public void And_SingleTrue_ReturnsOne()
	{
		Assert.Equal((1, 1), AndLogic.Evaluate(AndLogic.ModeAnd, Rows(7)));
	}

	[Fact]
	public void Or_AnyTrue_ReturnsOne()
	{
		Assert.Equal((1, 1), AndLogic.Evaluate(AndLogic.ModeOr, Rows(0, 0, 5)));
	}

	[Fact]
	public void Or_AllFalse_ReturnsZero()
	{
		Assert.Equal((0, 1), AndLogic.Evaluate(AndLogic.ModeOr, Rows(0, 0)));
	}

	[Fact]
	public void Nand_AllTrue_ReturnsZero()
	{
		Assert.Equal((0, 1), AndLogic.Evaluate(AndLogic.ModeNand, Rows(1, 1)));
	}

	[Fact]
	public void Nand_HasFalse_ReturnsOne()
	{
		Assert.Equal((1, 1), AndLogic.Evaluate(AndLogic.ModeNand, Rows(1, 0)));
	}

	[Fact]
	public void Nor_AllFalse_ReturnsOne()
	{
		Assert.Equal((1, 1), AndLogic.Evaluate(AndLogic.ModeNor, Rows(0, 0)));
	}

	[Fact]
	public void Nor_AnyTrue_ReturnsZero()
	{
		Assert.Equal((0, 1), AndLogic.Evaluate(AndLogic.ModeNor, Rows(0, 1)));
	}

	[Fact]
	public void Not_True_ReturnsZero()
	{
		Assert.Equal((0, 1), AndLogic.Evaluate(AndLogic.ModeNot, Rows(1)));
	}

	[Fact]
	public void Not_False_ReturnsOne()
	{
		Assert.Equal((1, 1), AndLogic.Evaluate(AndLogic.ModeNot, Rows(0)));
	}

	[Fact]
	public void EmptyRows_ReturnsZeroAndStatusZero()
	{
		Assert.Equal((0, 0), AndLogic.Evaluate(AndLogic.ModeAnd, new List<(bool, int)>()));
	}

	[Fact]
	public void UnconnectedRow_CountsAsZeroInAnd()
	{
		List<(bool HasValue, int Value)> rows = new List<(bool HasValue, int Value)>
		{
			(true, 1),
			(false, 0)
		};
		Assert.Equal((0, 1), AndLogic.Evaluate(AndLogic.ModeAnd, rows));
	}

	[Fact]
	public void UnconnectedRow_DoesNotAffectOr()
	{
		List<(bool HasValue, int Value)> rows = new List<(bool HasValue, int Value)>
		{
			(true, 1),
			(false, 0)
		};
		Assert.Equal((1, 1), AndLogic.Evaluate(AndLogic.ModeOr, rows));
	}

	[Fact]
	public void AllUnconnected_StatusIsZero()
	{
		List<(bool HasValue, int Value)> rows = new List<(bool HasValue, int Value)>
		{
			(false, 0),
			(false, 0)
		};
		Assert.Equal((0, 0), AndLogic.Evaluate(AndLogic.ModeNot, rows));
	}

	[Fact]
	public void ToText_UsesOkNg()
	{
		Assert.Equal("OK", AndLogic.ToText(1));
		Assert.Equal("NG", AndLogic.ToText(0));
	}

	[Theory]
	[InlineData(null, 1)]
	[InlineData("", 1)]
	[InlineData("1", 1)]
	[InlineData("2", 2)]
	[InlineData("3", 3)]
	[InlineData("4", 4)]
	[InlineData("5", 5)]
	public void ParseMode_AcceptsDeclaredValues(string text, int expected)
	{
		Assert.Equal(expected, AndLogic.ParseMode(text));
	}

	[Theory]
	[InlineData("0")]
	[InlineData("6")]
	[InlineData("abc")]
	public void ParseMode_RejectsUnknownValue(string text)
	{
		Assert.Throws<InvalidOperationException>(() => AndLogic.ParseMode(text));
	}

	[Fact]
	public void ParseRowNames_SplitsVisibleNames()
	{
		Assert.Equal(new[] { "AndInput0", "AndInput1" }, AndLogic.ParseRowNames("AndInput0;AndInput1;"));
	}

	[Fact]
	public void ParseRowNames_IgnoresEmptyEntries()
	{
		Assert.Empty(AndLogic.ParseRowNames(" ; ;"));
		Assert.Empty(AndLogic.ParseRowNames(null));
	}
}
