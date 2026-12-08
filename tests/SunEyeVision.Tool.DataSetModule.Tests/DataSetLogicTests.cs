using SunEyeVision.Tool.DataSetModule;
using Xunit;

namespace SunEyeVision.Tool.DataSetModule.Tests;

/// <summary>
/// 数据集合清空判据自测。契约来源：用户手册 13.14.14 ——
/// 清空信号空：循环开始前清空；0：不清空；非空非 0：只保留最后一次。
/// </summary>
public class DataSetLogicTests
{
	[Fact]
	public void SignalZero_NeverClears()
	{
		Assert.False(DataSetLogic.ShouldClear(hasSignal: true, signal: 0, hasLoopIndex: true, loopIndex: 0));
		Assert.False(DataSetLogic.ShouldClear(hasSignal: true, signal: 0, hasLoopIndex: false, loopIndex: 0));
	}

	[Fact]
	public void SignalNonZero_ClearsEveryRun()
	{
		Assert.True(DataSetLogic.ShouldClear(hasSignal: true, signal: 1, hasLoopIndex: true, loopIndex: 3));
		Assert.True(DataSetLogic.ShouldClear(hasSignal: true, signal: -2, hasLoopIndex: false, loopIndex: 0));
	}

	[Fact]
	public void SignalEmpty_ClearsAtLoopStart()
	{
		Assert.True(DataSetLogic.ShouldClear(hasSignal: false, signal: 0, hasLoopIndex: true, loopIndex: 0));
		Assert.False(DataSetLogic.ShouldClear(hasSignal: false, signal: 0, hasLoopIndex: true, loopIndex: 1));
		Assert.False(DataSetLogic.ShouldClear(hasSignal: false, signal: 0, hasLoopIndex: true, loopIndex: 9));
	}

	[Fact]
	public void SignalEmpty_NoLoop_ClearsEachRun()
	{
		Assert.True(DataSetLogic.ShouldClear(hasSignal: false, signal: 0, hasLoopIndex: false, loopIndex: 0));
	}

	[Theory]
	[InlineData(3, 3)]
	[InlineData(3.9d, 3)]
	[InlineData("12", 12)]
	public void TryToInt_ConvertsCommonTypes(object raw, int expected)
	{
		Assert.True(DataSetLogic.TryToInt(raw, out int value));
		Assert.Equal(expected, value);
	}

	[Fact]
	public void TryToInt_RejectsUnconvertible()
	{
		Assert.False(DataSetLogic.TryToInt(null, out _));
		Assert.False(DataSetLogic.TryToInt("abc", out _));
		Assert.False(DataSetLogic.TryToInt(new object(), out _));
	}
}
