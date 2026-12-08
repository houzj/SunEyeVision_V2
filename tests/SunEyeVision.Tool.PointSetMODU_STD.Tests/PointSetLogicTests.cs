using System;
using System.Collections.Generic;
using SunEyeVision.Tool.PointSetMODU_STD;
using Xunit;

namespace SunEyeVision.Tool.PointSetMODU_STD.Tests;

/// <summary>
/// 点集参数与语义自测。
/// 契约来源：反编译 PointSet.cs:409-446（DataN = Name#PointN#0|1）、
/// 原厂 PointSetMODU_STDAlgorithm.xml 默认值、手册 13.14.12（循环使能）。
/// </summary>
public class PointSetLogicTests
{
	[Fact]
	public void ParseEntry_ReadsVisibleFirstPoint()
	{
		PointSetEntry entry = PointSetLogic.ParseEntry("Data1", "Data1#Point1#1");
		Assert.Equal("Data1", entry.Name);
		Assert.Equal("Point1", entry.InputPort);
		Assert.True(entry.Visible);
	}

	[Fact]
	public void ParseEntry_ReadsHiddenRow()
	{
		PointSetEntry entry = PointSetLogic.ParseEntry("Data2", "Data2#Point2#0");
		Assert.Equal("Point2", entry.InputPort);
		Assert.False(entry.Visible);
	}

	[Theory]
	[InlineData("")]
	[InlineData("Data1#Point1")]
	[InlineData("Data1#Point1#2")]
	public void ParseEntry_RejectsMalformed(string raw)
	{
		Assert.Throws<InvalidOperationException>(() => PointSetLogic.ParseEntry("Data1", raw));
	}

	[Fact]
	public void TryParseUserData_ReadsIndexAndVisibility()
	{
		Assert.True(PointSetLogic.TryParseUserData("1,1,3", out bool visible, out bool isPoint, out int index));
		Assert.True(visible);
		Assert.True(isPoint);
		Assert.Equal(3, index);

		// index=0 表示该行不显示（PointSet.cs:370-382：int.Parse(array2[2]) > 0 才置 CustomVisible）。
		Assert.True(PointSetLogic.TryParseUserData("0,1,0", out bool hidden, out _, out int zeroIndex));
		Assert.False(hidden);
		Assert.Equal(0, zeroIndex);

		Assert.False(PointSetLogic.TryParseUserData("bad", out _, out _, out _));
	}

	[Fact]
	public void Order_SortsVisibleByDisplayIndexAndKeepsHiddenLast()
	{
		List<PointSetEntry> entries = new List<PointSetEntry>
		{
			new PointSetEntry { ParamName = "Data1", InputPort = "Point1", Visible = true, DisplayIndex = 2 },
			new PointSetEntry { ParamName = "Data2", InputPort = "Point2", Visible = true, DisplayIndex = 1 },
			new PointSetEntry { ParamName = "Data3", InputPort = "Point3", Visible = false, DisplayIndex = 3 }
		};

		List<PointSetEntry> ordered = PointSetLogic.Order(entries);

		Assert.Equal("Data2", ordered[0].ParamName);
		Assert.Equal("Data1", ordered[1].ParamName);
		Assert.Equal("Data3", ordered[2].ParamName);
	}

	[Fact]
	public void Order_IsStableForEqualDisplayIndex()
	{
		List<PointSetEntry> entries = new List<PointSetEntry>
		{
			new PointSetEntry { ParamName = "Data1", InputPort = "Point1", Visible = true, DisplayIndex = 0 },
			new PointSetEntry { ParamName = "Data2", InputPort = "Point2", Visible = true, DisplayIndex = 0 },
			new PointSetEntry { ParamName = "Data3", InputPort = "Point3", Visible = true, DisplayIndex = 0 }
		};

		List<PointSetEntry> ordered = PointSetLogic.Order(entries);

		Assert.Equal(new[] { "Data1", "Data2", "Data3" }, ordered.ConvertAll(p => p.ParamName).ToArray());
	}

	[Fact]
	public void ShouldAppend_OnlyInsideLoopOfSameRun()
	{
		Assert.False(PointSetLogic.ShouldAppend(loopEnabled: false, isNewRun: false));
		Assert.False(PointSetLogic.ShouldAppend(loopEnabled: true, isNewRun: true));
		Assert.True(PointSetLogic.ShouldAppend(loopEnabled: true, isNewRun: false));
	}

	[Fact]
	public void TryToDouble_ConvertsNumericCarriers()
	{
		Assert.True(PointSetLogic.TryToDouble(1.5d, out double a));
		Assert.Equal(1.5d, a, 6);
		Assert.True(PointSetLogic.TryToDouble(3f, out double b));
		Assert.Equal(3d, b, 6);
		Assert.True(PointSetLogic.TryToDouble("4.25", out double c));
		Assert.Equal(4.25d, c, 6);
		Assert.False(PointSetLogic.TryToDouble(null, out _));
		Assert.False(PointSetLogic.TryToDouble("x", out _));
	}
}
