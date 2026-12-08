using System;
using SunEyeVision.Tool.TriggerModule;
using Xunit;

namespace SunEyeVision.Tool.TriggerModule.Tests;

/// <summary>
/// 触发模块参数自测。语义来源：TriggerModuleAlgorithm.xml 默认 -1；
/// TriggerModule.dll Process 0x18000a070（按 TriggerProcedureID 触发一次，失败 ModuStatus=0）。
/// </summary>
public class TriggerProcedureTests
{
	[Theory]
	[InlineData("10001", 10001)]
	[InlineData(" 10002 ", 10002)]
	public void ParseId_ReadsInteger(string text, int expected)
	{
		Assert.Equal(expected, TriggerProcedure.ParseId(text));
	}

	[Fact]
	public void ParseId_BlankBecomesDefault()
	{
		Assert.Equal(-1, TriggerProcedure.ParseId(null));
		Assert.Equal(-1, TriggerProcedure.ParseId(""));
		Assert.Equal(-1, TriggerProcedure.ParseId("   "));
	}

	[Fact]
	public void ParseId_NonInteger_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => TriggerProcedure.ParseId("abc"));
	}

	[Fact]
	public void EnsureSelected_RejectsUnset()
	{
		Assert.Throws<InvalidOperationException>(() => TriggerProcedure.EnsureSelected(-1));
	}

	[Fact]
	public void EnsureSelected_AcceptsValidId()
	{
		TriggerProcedure.EnsureSelected(10001);
	}
}
