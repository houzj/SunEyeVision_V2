using System;
using System.Collections.Generic;
using SunEyeVision.Tool.SaveTextModule;
using Xunit;

namespace SunEyeVision.Tool.SaveTextModule.Tests;

/// <summary>
/// 文本保存语义自测。契约来源：用户手册 13.14.5（缓存/容量、文件数量、覆盖存储/停止存储、日期目录+保存天数、
/// 命名序号/时间/无、实时存储）+ SaveTextModuleAlgorithmTab.xml（枚举顺序与参数范围）+ SaveTextItem.SetParamUnit（列参数格式）。
/// </summary>
public class SaveTextLogicTests
{
	[Fact]
	public void ShouldSave_ConditionMatrix()
	{
		// 不启用触发保存：条件为「全部保存」时保存，条件为「不保存」时不保存。
		Assert.True(SaveTextLogic.ShouldSave(SaveConditionKind.All, triggerEnabled: false, hasTrigger: false, triggerValue: 0));
		Assert.False(SaveTextLogic.ShouldSave(SaveConditionKind.None, triggerEnabled: false, hasTrigger: true, triggerValue: 1));

		// 启用触发保存：OK 只在触发值 1 时保存，NG 只在 0 时保存。
		Assert.True(SaveTextLogic.ShouldSave(SaveConditionKind.Ok, triggerEnabled: true, hasTrigger: true, triggerValue: 1));
		Assert.False(SaveTextLogic.ShouldSave(SaveConditionKind.Ok, triggerEnabled: true, hasTrigger: true, triggerValue: 0));
		Assert.True(SaveTextLogic.ShouldSave(SaveConditionKind.Ng, triggerEnabled: true, hasTrigger: true, triggerValue: 0));
		Assert.False(SaveTextLogic.ShouldSave(SaveConditionKind.Ng, triggerEnabled: true, hasTrigger: true, triggerValue: 1));
		// 启用触发但触发变量未连接：不保存。
		Assert.False(SaveTextLogic.ShouldSave(SaveConditionKind.All, triggerEnabled: true, hasTrigger: false, triggerValue: 0));
	}

	[Fact]
	public void ParseColumn_ReadsNameAddedAndSource()
	{
		SaveTextColumn column = SaveTextLogic.ParseColumn("column1", "列A#True#1");
		Assert.Equal("列A", column.Name);
		Assert.True(column.IsAdded);
		Assert.True(column.FromData);

		SaveTextColumn timeColumn = SaveTextLogic.ParseColumn("column2", "column2#False#0");
		Assert.Equal("column2", timeColumn.Name);
		Assert.False(timeColumn.IsAdded);
		Assert.False(timeColumn.FromData);

		SaveTextColumn empty = SaveTextLogic.ParseColumn("GlobalVar3", string.Empty);
		Assert.Equal("GlobalVar3", empty.Name);
		Assert.False(empty.IsAdded);
	}

	[Fact]
	public void BuildCsv_HeaderAndRowFollowEnabledColumns()
	{
		List<SaveTextColumn> columns = new List<SaveTextColumn>
		{
			new SaveTextColumn { Name = "时间", IsAdded = true, FromData = false },
			new SaveTextColumn { Name = "分数", IsAdded = true, FromData = true },
			new SaveTextColumn { Name = "未启用", IsAdded = false, FromData = true }
		};

		Assert.Equal("时间,分数", SaveTextLogic.BuildCsvHeader(columns));
		string row = SaveTextLogic.BuildCsvRow(columns, column => column.Name == "分数" ? "98.5" : "ignored", "2026/12/08 10:00:00");
		Assert.Equal("2026/12/08 10:00:00,98.5", row);
	}

	[Fact]
	public void BuildFileBaseName_FollowsNamingKind()
	{
		DateTime now = new DateTime(2026, 12, 8, 9, 30, 15);
		Assert.Equal("检测_3", SaveTextLogic.BuildFileBaseName("检测", NamingKind.Index, 3, now));
		Assert.Equal("检测_20261208093015", SaveTextLogic.BuildFileBaseName("检测", NamingKind.Time, 3, now));
		Assert.Equal("检测", SaveTextLogic.BuildFileBaseName("检测", NamingKind.None, 3, now));
		Assert.Equal("SaveText", SaveTextLogic.BuildFileBaseName(null, NamingKind.None, 0, now));
	}

	[Fact]
	public void CapacityAndFileCount_UseManualRanges()
	{
		// 文件容量以 K 为单位：1024K → 1MB。
		Assert.False(SaveTextLogic.ReachedCapacity(1024 * 1024 - 1, 1024));
		Assert.True(SaveTextLogic.ReachedCapacity(1024 * 1024, 1024));

		Assert.False(SaveTextLogic.ReachedFileCount(99, 100));
		Assert.True(SaveTextLogic.ReachedFileCount(100, 100));
	}

	[Fact]
	public void ApplyTimestamp_PrefixesConfiguredFormat()
	{
		DateTime now = new DateTime(2026, 12, 8, 9, 30, 15);
		Assert.Equal("2026/12/08 09:30:15 : OK", SaveTextLogic.ApplyTimestamp("OK", "yyyy/MM/dd HH:mm:ss : ", now));
		Assert.Equal("OK", SaveTextLogic.ApplyTimestamp("OK", string.Empty, now));
	}

	[Fact]
	public void DateDirectory_CleansOnlyExpiredDateFolders()
	{
		DateTime today = new DateTime(2026, 12, 8);
		Assert.Equal("20261208", SaveTextLogic.DateDirectoryName(today));
		Assert.True(SaveTextLogic.IsExpiredDirectory("20261101", today, 30));
		Assert.False(SaveTextLogic.IsExpiredDirectory("20261201", today, 30));
		Assert.False(SaveTextLogic.IsExpiredDirectory("cache", today, 30));
	}

	[Fact]
	public void TextLimit_TrimsTo4095Bytes()
	{
		string text = new string('A', 4096);
		Assert.True(SaveTextLogic.ExceedsTextLimit(text));
		Assert.Equal(4095, SaveTextLogic.TrimToLimit(text).Length);
		Assert.False(SaveTextLogic.ExceedsTextLimit(new string('A', 4095)));
	}

	[Theory]
	[InlineData("0", 0)]
	[InlineData("1", 1)]
	[InlineData("2", 2)]
	[InlineData("3", 3)]
	[InlineData("", 0)]
	public void ParseCondition_ReadsEnumValues(string text, int expected)
	{
		Assert.Equal((SaveConditionKind)expected, SaveTextLogic.ParseCondition(text));
	}
}
