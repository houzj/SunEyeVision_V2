using System;
using System.Collections.Generic;
using SunEyeVision.Tool.GraphicsSetModule;
using Xunit;

namespace SunEyeVision.Tool.GraphicsSetModule.Tests;

/// <summary>
/// 图形收集 UpdateIOData 描述自测。
/// 契约来源：反编译 GroupDisplayParamForGraphicsSet.SetIOInfoToModule（:86-138）——
/// 单输出组合 "Type,leaf/type,...,Status_x/int"；文本 "TEXT,feature/type,...,Status_x/int"；
/// 多行用 ';' 连接，空表写 "Clear"。
/// </summary>
public class GraphicsSetLogicTests
{
	[Fact]
	public void Parse_SingleCombinationEntry()
	{
		List<GraphicsSetEntry> entries = GraphicsSetLogic.Parse("ROIBOX,Box_CenterX_1/float,Box_CenterY_1/float,Box_Width_1/float,Box_Height_1/float,Box_Angle_1/float,Status_Box_1/int");

		GraphicsSetEntry entry = Assert.Single(entries);
		Assert.Equal("ROIBOX", entry.PortType);
		Assert.Equal(5, entry.Leaves.Count);
		Assert.Equal("Box_CenterX_1", entry.Leaves[0].Name);
		Assert.Equal("float", entry.Leaves[0].ValueType);
		Assert.Equal("Status_Box_1", entry.StatusName);
	}

	[Fact]
	public void Parse_TextEntryUsesFlatFeatures()
	{
		List<GraphicsSetEntry> entries = GraphicsSetLogic.Parse("TEXT,PositionX_2/float,PositionY_2/float,Status_Text_2/int");

		GraphicsSetEntry entry = Assert.Single(entries);
		Assert.True(entry.IsText);
		Assert.Equal(2, entry.Leaves.Count);
		Assert.Equal("Status_Text_2", entry.StatusName);
	}

	[Fact]
	public void Parse_TwoEntriesAreSplitOnSemicolon()
	{
		List<GraphicsSetEntry> entries = GraphicsSetLogic.Parse(
			"POINT,CenterX_1/float,CenterY_1/float,Status_Point_1/int;LINE,StartLineX_2/float,StartLineY_2/float,Status_Line_2/int");

		Assert.Equal(2, entries.Count);
		Assert.Equal("POINT", entries[0].PortType);
		Assert.Equal("LINE", entries[1].PortType);
	}

	[Fact]
	public void Parse_ClearAndEmptyMeanNoGraphics()
	{
		Assert.Empty(GraphicsSetLogic.Parse(null));
		Assert.Empty(GraphicsSetLogic.Parse(""));
		Assert.Empty(GraphicsSetLogic.Parse("Clear"));
		Assert.Empty(GraphicsSetLogic.Parse(" Clear "));
	}

	[Theory]
	[InlineData("POINT")]
	[InlineData("POINT,CenterX_1/float")]
	[InlineData("POINT,CenterX_1/float,CenterX_1")]
	[InlineData("POINT,CenterX_1/float,State_1/int")]
	public void Parse_RejectsMalformedRows(string raw)
	{
		Assert.Throws<InvalidOperationException>(() => GraphicsSetLogic.Parse(raw));
	}

	[Fact]
	public void Serialize_RoundTripsBothBranches()
	{
		const string raw = "POINT,CenterX_1/float,CenterY_1/float,Status_Point_1/int;TEXT,PositionX_2/float,Status_Text_2/int";
		List<GraphicsSetEntry> entries = GraphicsSetLogic.Parse(raw);

		Assert.Equal(raw, GraphicsSetLogic.Serialize(entries));
		Assert.Equal("Clear", GraphicsSetLogic.Serialize(new List<GraphicsSetEntry>()));
	}

	[Theory]
	[InlineData("rect", "ROIBOX")]
	[InlineData("line", "LINE")]
	[InlineData("text", "TEXT")]
	[InlineData("point", "POINT")]
	[InlineData("circle", "CIRCLE")]
	[InlineData("annularsector", "ROIANNULUS")]
	[InlineData("ellipse", "ELLIPSE")]
	public void GetCombinationStyle_MapsSupportedTypes(string valueType, string expected)
	{
		Assert.Equal(expected, GraphicsSetLogic.GetCombinationStyle(valueType));
	}

	[Fact]
	public void GetCombinationStyle_ReturnsNullForNonPortTypesAndThrowsForUnknown()
	{
		Assert.Null(GraphicsSetLogic.GetCombinationStyle("LineAngle"));
		Assert.Null(GraphicsSetLogic.GetCombinationStyle("coordinate"));
		Assert.Throws<InvalidOperationException>(() => GraphicsSetLogic.GetCombinationStyle("polygon"));
	}

	[Fact]
	public void PortName_UsesUnderscoreSuffixAndStripsPercent()
	{
		Assert.Equal("CenterX_1", GraphicsSetLogic.MakePortName("CenterX", "1"));
		Assert.Equal("CenterX_1", GraphicsSetLogic.MakePortName("CenterX", GraphicsSetLogic.StripPercent("%1%")));
		Assert.Equal("Box", GraphicsSetLogic.StripPercent("%Box%"));
		Assert.Equal("Box", GraphicsSetLogic.StripPercent("Box"));
	}
}
