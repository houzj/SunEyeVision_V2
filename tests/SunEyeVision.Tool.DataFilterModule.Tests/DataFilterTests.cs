using System.Collections.Generic;
using System.Text;
using SunEyeVision.Tool.DataFilterModule;
using Xunit;

namespace SunEyeVision.Tool.DataFilterModule.Tests;

/// <summary>
/// 数据筛选自测。格式来源：反编译 DataFilterConfig.SetParamUnitInput/Group/Condition；
/// 判定来源：原生 SizeJudge（0x1800112a0，组内且/组间或）与单条件求值（0x180011890，闭区间）。
/// </summary>
public class DataFilterTests
{
	[Fact]
	public void ParseInput_ReadsRow()
	{
		List<FilterInputRow> rows = DataFilterRows.ParseInput(
			Encoding.UTF8.GetBytes("out0:int:1.模块A.面积;\0"));
		Assert.Single(rows);
		Assert.Equal("out0", rows[0].Name);
		Assert.Equal("int", rows[0].ValueType);
		Assert.Equal("1.模块A.面积", rows[0].Source);
	}

	[Fact]
	public void ParseGroups_ReadsId()
	{
		List<FilterGroup> groups = DataFilterRows.ParseGroups(
			Encoding.UTF8.GetBytes("%条件0%:0;%条件1%:1;\0"));
		Assert.Equal(2, groups.Count);
		Assert.Equal("条件0", groups[0].Name);
		Assert.Equal(1, groups[1].GroupId);
	}

	[Fact]
	public void ParseConditions_ReadsRange()
	{
		List<FilterCondition> conditions = DataFilterRows.ParseConditions(
			Encoding.UTF8.GetBytes("%1.模块A.面积[0]%:float:1.5:9.5:0:0;\0"));
		Assert.Single(conditions);
		Assert.Equal("1.模块A.面积[0]", conditions[0].Name);
		Assert.Equal(1.5, conditions[0].Low);
		Assert.Equal(9.5, conditions[0].High);
		Assert.Equal(0, conditions[0].GroupId);
	}

	[Fact]
	public void ResolveRowName_TakesParameterBetweenDotAndBracket()
	{
		Assert.Equal("面积", DataFilterRows.ResolveRowName("1.模块A.面积[0]"));
		Assert.Equal("out0", DataFilterRows.ResolveRowName("out0"));
	}

	[Fact]
	public void Mask_AndInsideGroup_OrAcrossGroups()
	{
		Dictionary<string, double[]> data = new Dictionary<string, double[]>
		{
			{ "a", new[] { 1d, 5d, 10d } },
			{ "b", new[] { 1d, 2d, 3d } }
		};
		List<FilterGroup> groups = new List<FilterGroup>
		{
			new FilterGroup { Name = "g0", GroupId = 0 },
			new FilterGroup { Name = "g1", GroupId = 1 }
		};
		List<FilterCondition> conditions = new List<FilterCondition>
		{
			new FilterCondition { Name = "a", Low = 1, High = 5, GroupId = 0 },
			new FilterCondition { Name = "b", Low = 1, High = 1, GroupId = 0 },
			new FilterCondition { Name = "a", Low = 10, High = 10, GroupId = 1 }
		};

		bool[] mask = DataFilterAlgorithm.ComputeMask(3, groups, conditions, name => data[name]);

		Assert.Equal(new[] { true, false, true }, mask);
		Assert.Equal(2, DataFilterAlgorithm.CountTrue(mask));
	}

	[Fact]
	public void Mask_BoundsAreInclusive()
	{
		Dictionary<string, double[]> data = new Dictionary<string, double[]>
		{
			{ "v", new[] { 1d, 2d, 3d } }
		};
		List<FilterGroup> groups = new List<FilterGroup> { new FilterGroup { Name = "g", GroupId = 0 } };
		List<FilterCondition> conditions = new List<FilterCondition>
		{
			new FilterCondition { Name = "v", Low = 1, High = 3, GroupId = 0 }
		};

		bool[] mask = DataFilterAlgorithm.ComputeMask(3, groups, conditions, name => data[name]);

		Assert.All(mask, item => Assert.True(item));
		Assert.Equal(new double[] { 1, 2, 3 }, DataFilterAlgorithm.Apply(data["v"], mask));
	}

	[Fact]
	public void Mask_GroupWithoutConditions_MatchesAll()
	{
		List<FilterGroup> groups = new List<FilterGroup> { new FilterGroup { Name = "g", GroupId = 0 } };
		bool[] mask = DataFilterAlgorithm.ComputeMask(2, groups, new List<FilterCondition>(), _ => null);
		Assert.Equal(new[] { true, true }, mask);
	}

	[Fact]
	public void Mask_NoGroups_MatchesNothing()
	{
		bool[] mask = DataFilterAlgorithm.ComputeMask(2, new List<FilterGroup>(), new List<FilterCondition>(), _ => null);
		Assert.Equal(new[] { false, false }, mask);
	}
}
