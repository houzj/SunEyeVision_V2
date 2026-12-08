using System;
using System.Collections.Generic;
using SunEyeVision.Tool.DataClassificationModule;
using Xunit;

namespace SunEyeVision.Tool.DataClassificationModule.Tests;

/// <summary>
/// 数据分类自测。契约来源：
/// 用户手册 13.14.19（组间或、组内且、Int/Float 范围、互斥时只进第一个满足的分类）；
/// 反编译 DataClassificationConfig.SetConditionItem/GetParamUnit（ClassText/GroupText/ConditionText 格式）。
/// </summary>
public class DataClassificationLogicTests
{
	[Fact]
	public void ParseInputText_SplitsNameTypePath()
	{
		List<ClassificationField> fields = DataClassificationLogic.ParseInputText("count:int:Blob.count[];area:float:Blob.area[];");

		Assert.Equal(2, fields.Count);
		Assert.Equal("count", fields[0].Name);
		Assert.Equal("int", fields[0].ValueType);
		Assert.Equal("Blob.count[]", fields[0].SourcePath);
		Assert.Equal("area", fields[1].Name);
	}

	[Fact]
	public void ParseClassText_KeepsPriorityOrder()
	{
		List<ClassificationClass> classes = DataClassificationLogic.ParseClassText("分类0:0;分类1:1;");

		Assert.Equal(new[] { "分类0", "分类1" }, classes.ConvertAll(p => p.Name));
	}

	[Fact]
	public void ParseGroupText_AcceptsThreeFieldsAndClassPrefix()
	{
		List<ClassificationClass> classes = DataClassificationLogic.ParseClassText("分类0:0;分类1:1;");

		DataClassificationLogic.ParseGroupText("条件0:0:分类0;条件0:0:分类1;", classes);

		Assert.Single(classes[0].Groups);
		Assert.Single(classes[1].Groups);
		Assert.Equal("条件0", classes[1].Groups[0].Name);
	}

	[Fact]
	public void ParseGroupText_AcceptsTwoFieldsWithPrefixLine()
	{
		// 反编译 SetConditionGroup 的写法："分类名;" 前缀行 + "组名:组号;"。
		List<ClassificationClass> classes = DataClassificationLogic.ParseClassText("分类0:0;");

		DataClassificationLogic.ParseGroupText("分类0;条件0:0;", classes);

		Assert.Single(classes[0].Groups);
		Assert.Equal(0, classes[0].Groups[0].GroupId);
	}

	[Fact]
	public void ParseConditionText_AttachesToGroupAndRange()
	{
		List<ClassificationClass> classes = DataClassificationLogic.ParseClassText("分类0:0;");
		DataClassificationLogic.ParseGroupText("条件0:0:分类0;", classes);

		DataClassificationLogic.ParseConditionText("%Blob.area[]%:float:50000.00:200000.00:0:0:分类0;", classes);

		ClassificationCondition condition = classes[0].Groups[0].Conditions[0];
		Assert.Equal("area", condition.IoName);
		Assert.Equal(50000.0, condition.Low);
		Assert.Equal(200000.0, condition.High);
		Assert.True(condition.IsSatisfied(50000.0));
		Assert.True(condition.IsSatisfied(200000.0));
		Assert.False(condition.IsSatisfied(49999.99));
	}

	[Fact]
	public void ParseConditionText_EmptyKeyThrows()
	{
		List<ClassificationClass> classes = DataClassificationLogic.ParseClassText("分类0:0;");
		DataClassificationLogic.ParseGroupText("条件0:0:分类0;", classes);

		Assert.Throws<InvalidOperationException>(
			() => DataClassificationLogic.ParseConditionText("%%:int:0:10:0:0:分类0;", classes));
	}

	[Fact]
	public void ParseConditionText_UnknownGroupThrows()
	{
		List<ClassificationClass> classes = DataClassificationLogic.ParseClassText("分类0:0;");

		Assert.Throws<InvalidOperationException>(
			() => DataClassificationLogic.ParseConditionText("%Blob.count[]%:int:0:10:3:0:分类0;", classes));
	}

	[Fact]
	public void IsIncompatible_OnlyOneMeansExclusive()
	{
		Assert.True(DataClassificationLogic.ParseIsIncompatible("1"));
		Assert.False(DataClassificationLogic.ParseIsIncompatible("0"));
		Assert.False(DataClassificationLogic.ParseIsIncompatible(""));
	}

	[Fact]
	public void Classify_GroupsAreOr_ConditionsAreAnd()
	{
		// 分类0：组0 = count 在 [1,1] 且 area 在 [0,100]；组1 = count 在 [3,3]。
		List<ClassificationClass> classes = DataClassificationLogic.ParseClassText("分类0:0;");
		DataClassificationLogic.ParseGroupText("组0:0:分类0;组1:1:分类0;", classes);
		DataClassificationLogic.ParseConditionText(
			"%Blob.count[]%:int:1:1:0:0:分类0;%Blob.area[]%:float:0:100:0:1:分类0;%Blob.count[]%:int:3:3:1:0:分类0;",
			classes);

		Dictionary<string, double[]> columns = new Dictionary<string, double[]>
		{
			{ "count", new[] { 1.0, 2.0, 3.0 } },
			{ "area", new[] { 50.0, 50.0, 50.0 } }
		};

		Dictionary<string, List<int>> result = DataClassificationLogic.Classify(classes, exclusive: false, columns, 3);

		Assert.Equal(new List<int> { 0, 2 }, result["分类0"]);
	}

	[Fact]
	public void Classify_ExclusiveKeepsFirstMatchingClassOnly()
	{
		// 两条分类都覆盖 count=5；互斥时只进排在前面的分类0。
		List<ClassificationClass> classes = DataClassificationLogic.ParseClassText("分类0:0;分类1:1;");
		DataClassificationLogic.ParseGroupText("组0:0:分类0;组0:0:分类1;", classes);
		DataClassificationLogic.ParseConditionText(
			"%Blob.count[]%:int:0:10:0:0:分类0;%Blob.count[]%:int:0:10:0:0:分类1;",
			classes);

		Dictionary<string, double[]> columns = new Dictionary<string, double[]> { { "count", new[] { 5.0 } } };

		Dictionary<string, List<int>> exclusive = DataClassificationLogic.Classify(classes, exclusive: true, columns, 1);
		Dictionary<string, List<int>> both = DataClassificationLogic.Classify(classes, exclusive: false, columns, 1);

		Assert.Equal(new List<int> { 0 }, exclusive["分类0"]);
		Assert.Empty(exclusive["分类1"]);
		Assert.Equal(new List<int> { 0 }, both["分类0"]);
		Assert.Equal(new List<int> { 0 }, both["分类1"]);
	}

	[Fact]
	public void Classify_EmptyGroupNeverMatches()
	{
		List<ClassificationClass> classes = DataClassificationLogic.ParseClassText("分类0:0;");
		DataClassificationLogic.ParseGroupText("组0:0:分类0;", classes);

		Dictionary<string, double[]> columns = new Dictionary<string, double[]> { { "count", new[] { 1.0 } } };

		Dictionary<string, List<int>> result = DataClassificationLogic.Classify(classes, exclusive: false, columns, 1);

		Assert.Empty(result["分类0"]);
	}

	[Fact]
	public void Classify_ConditionOnMissingColumnThrows()
	{
		List<ClassificationClass> classes = DataClassificationLogic.ParseClassText("分类0:0;");
		DataClassificationLogic.ParseGroupText("组0:0:分类0;", classes);
		DataClassificationLogic.ParseConditionText("%Blob.area[]%:float:0:100:0:0:分类0;", classes);

		Dictionary<string, double[]> columns = new Dictionary<string, double[]> { { "count", new[] { 1.0 } } };

		Assert.Throws<InvalidOperationException>(() => DataClassificationLogic.Classify(classes, exclusive: false, columns, 1));
	}

	[Theory]
	[InlineData("DataClassificationModule.count[]", "count")]
	[InlineData("Blob.pointx[]", "pointx")]
	public void ExtractIoName_TakesSegmentAfterLastDot(string path, string expected)
	{
		Assert.Equal(expected, DataClassificationLogic.ExtractIoName(path));
	}
}
