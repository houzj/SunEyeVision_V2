using SunEyeVision.Tool.DataRecordModule;
using Xunit;

namespace SunEyeVision.Tool.DataRecordModule.Tests;

/// <summary>
/// 数据记录清空判据自测。契约来源：用户手册 13.14.16 ——
/// 清空信号为空或 0 时不清空，其它数值时清空。
/// </summary>
public class DataRecordLogicTests
{
	[Fact]
	public void EmptySignal_DoesNotClear()
	{
		Assert.False(DataRecordLogic.ShouldClear(hasSignal: false, signal: 0));
		Assert.False(DataRecordLogic.ShouldClear(hasSignal: false, signal: 5));
	}

	[Fact]
	public void ZeroSignal_DoesNotClear()
	{
		Assert.False(DataRecordLogic.ShouldClear(hasSignal: true, signal: 0));
	}

	[Theory]
	[InlineData(1)]
	[InlineData(-1)]
	[InlineData(99)]
	public void NonZeroSignal_Clears(int signal)
	{
		Assert.True(DataRecordLogic.ShouldClear(hasSignal: true, signal: signal));
	}

	[Theory]
	[InlineData(7, 7)]
	[InlineData(2.6d, 2)]
	[InlineData("31", 31)]
	public void TryToInt_ConvertsCommonTypes(object raw, int expected)
	{
		Assert.True(DataRecordLogic.TryToInt(raw, out int value));
		Assert.Equal(expected, value);
	}

	[Fact]
	public void TryToInt_RejectsUnconvertible()
	{
		Assert.False(DataRecordLogic.TryToInt(null, out _));
		Assert.False(DataRecordLogic.TryToInt("x", out _));
	}
}
