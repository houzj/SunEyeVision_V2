using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.Tool.TimeStatisticModule;
using Xunit;

namespace SunEyeVision.Tool.TimeStatisticModule.Tests;

/// <summary>
/// 计时参数与耗时计算自测。语义来源：反编译 TimeConfig.SetTimeParam（"%名称%:起始ID:结束ID;"）
/// 与 TimeStatisticModule.dll Process 0x180012bc0（结束时间 − 起始模块开始时间，<=0 判 NG）。
/// </summary>
public class TimeStatisticTests
{
	private static readonly DateTime BaseTime = new DateTime(2026, 12, 8, 10, 0, 0, DateTimeKind.Unspecified);

	[Fact]
	public void Compute_FromStartBeginToEndEnd()
	{
		// 起始模块 10:00:00.000 开始、10:00:00.100 结束（耗时 100ms）；
		// 结束模块 10:00:00.250 结束 → 从 10:00:00.000 到 .250 = 250ms。
		bool ok = TimeStatisticAlgorithm.TryCompute(
			BaseTime.AddMilliseconds(100).Ticks, 100f,
			BaseTime.AddMilliseconds(250).Ticks, out float elapsed);
		Assert.True(ok);
		Assert.Equal(250f, elapsed, 3);
	}

	[Fact]
	public void Compute_SameEnd_ReturnsFalse()
	{
		// 起始模块从 base-900 开始、base+100 结束（耗时 1000ms）；结束模块也在 base-900 结束 → 不大于起始。
		bool ok = TimeStatisticAlgorithm.TryCompute(
			BaseTime.AddMilliseconds(100).Ticks, 1000f,
			BaseTime.AddMilliseconds(-900).Ticks, out _);
		Assert.False(ok);
	}

	[Fact]
	public void Compute_EndBeforeStart_ReturnsFalse()
	{
		bool ok = TimeStatisticAlgorithm.TryCompute(
			BaseTime.AddMilliseconds(100).Ticks, 1000f,
			BaseTime.AddMilliseconds(-950).Ticks, out _);
		Assert.False(ok);
	}

	[Fact]
	public void Compute_ZeroDuration()
	{
		bool ok = TimeStatisticAlgorithm.TryCompute(
			BaseTime.Ticks, 0f,
			BaseTime.AddMilliseconds(42).Ticks, out float elapsed);
		Assert.True(ok);
		Assert.Equal(42f, elapsed, 3);
	}

	[Fact]
	public void Parse_ReadsRows()
	{
		byte[] raw = Encoding.UTF8.GetBytes("%时间0%:1:2;%时间1%:3:4;\0");
		List<TimeStatisticRow> rows = TimeStatisticRows.Parse(raw);
		Assert.Equal(2, rows.Count);
		Assert.Equal("时间0", rows[0].Name);
		Assert.Equal(1, rows[0].StartModuleId);
		Assert.Equal(2, rows[0].EndModuleId);
		Assert.Equal("时间1", rows[1].Name);
	}

	[Fact]
	public void Parse_EmptyOrNull_ReturnsEmpty()
	{
		Assert.Empty(TimeStatisticRows.Parse(null));
		Assert.Empty(TimeStatisticRows.Parse(new byte[0]));
		Assert.Empty(TimeStatisticRows.Parse(Encoding.UTF8.GetBytes("\0")));
	}

	[Fact]
	public void Parse_SkipsMalformedLine()
	{
		byte[] raw = Encoding.UTF8.GetBytes("%bad%:1;%ok%:5:6;\0");
		List<TimeStatisticRow> rows = TimeStatisticRows.Parse(raw);
		Assert.Single(rows);
		Assert.Equal("ok", rows[0].Name);
		Assert.Equal(5, rows[0].StartModuleId);
		Assert.Equal(6, rows[0].EndModuleId);
	}

	[Fact]
	public void Parse_EmptyIdBecomesMinusOne()
	{
		List<TimeStatisticRow> rows = TimeStatisticRows.Parse(Encoding.UTF8.GetBytes("%t%::;\0"));
		Assert.Single(rows);
		Assert.Equal(-1, rows[0].StartModuleId);
		Assert.Equal(-1, rows[0].EndModuleId);
	}

	[Fact]
	public void Serialize_RoundTrips()
	{
		List<TimeStatisticRow> rows = new List<TimeStatisticRow>
		{
			new TimeStatisticRow { Name = "时间0", StartModuleId = 7, EndModuleId = 9 }
		};
		byte[] raw = TimeStatisticRows.Serialize(rows);
		Assert.Equal(0, raw[raw.Length - 1]);
		List<TimeStatisticRow> parsed = TimeStatisticRows.Parse(raw);
		Assert.Single(parsed);
		Assert.Equal("时间0", parsed[0].Name);
		Assert.Equal(7, parsed[0].StartModuleId);
		Assert.Equal(9, parsed[0].EndModuleId);
	}
}
