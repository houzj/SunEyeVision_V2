using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace SunEyeVision.Tool.Inspect.Tests;

/// <summary>
/// 声明口径核对：输入 3 项（图像 / 矩形 ROI / 掩膜），输出 10 项，参数 23 项，训练页签为 Panal 类型。
/// 证据：IMVSInspectModu.xml:29-60 / :62-112，IMVSInspectModuAlgorithm.xml，IMVSInspectModuAlgorithmTab.xml:11-31。
/// </summary>
public class InspectDeclarationTests
{
	private static XDocument Load(string name)
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Declaration", name);
		Assert.True(File.Exists(path), $"缺少声明包副本：{path}");
		return XDocument.Load(path);
	}

	[Fact]
	public void Inputs_AreImageRoiAndMask()
	{
		XDocument doc = Load("IMVSInspectModu.xml");
		XElement input = doc.Root.Elements("Categorys").Elements("Category")
			.Single(c => (string)c.Attribute("Name") == "Input");
		string[] names = input.Elements("Items").Elements().Select(e => (string)e.Attribute("Name")).ToArray();
		Assert.Equal(new[] { "InputImage", "InputROI", "InputMask" }, names);
		Assert.Equal("ROIBOX", (string)input.Descendants("Combination")
			.Single(e => (string)e.Attribute("Name") == "InputROI").Attribute("Style"));
	}

	[Fact]
	public void Outputs_DeclareTenItemsWithoutGhostInspRoiNum()
	{
		XDocument doc = Load("IMVSInspectModu.xml");
		XElement items = doc.Root.Elements("Categorys").Elements("Category")
			.Single(c => (string)c.Attribute("Name") == "Output").Element("Items");
		string[] names = items.Elements().Select(e => (string)e.Attribute("Name")).ToArray();
		Assert.Equal(10, names.Length);
		Assert.Equal(
			new[] { "ModuRunTime", "ModuStatus", "InspectStatus", "InspectLabel", "InspectScore", "DetectRoiNum", "InspROI", "DefectBox", "MatchStatus", "MatchRect" },
			names);
		// Display.xml:59-76 用 InspRoiNum 映射条数，但模块未声明该端口：不照抄幽灵映射。
		Assert.DoesNotContain("InspRoiNum", names);
		XDocument display = Load("IMVSInspectModuDisplay.xml");
		Assert.Contains(display.Descendants(), e => e.Name.LocalName == "Feature"
			&& (string)e.Attribute("Mapping") == "InspRoiNum");
	}

	[Fact]
	public void Outputs_KeepDeclaredValueTypes()
	{
		XDocument doc = Load("IMVSInspectModu.xml");
		XElement items = doc.Root.Elements("Categorys").Elements("Category")
			.Single(c => (string)c.Attribute("Name") == "Output").Element("Items");
		Assert.Equal("string", (string)items.Elements().Single(e => (string)e.Attribute("Name") == "InspectLabel").Attribute("ValueType"));
		Assert.Equal("float", (string)items.Elements().Single(e => (string)e.Attribute("Name") == "InspectScore").Attribute("ValueType"));
		Assert.Equal("int", (string)items.Elements().Single(e => (string)e.Attribute("Name") == "DetectRoiNum").Attribute("ValueType"));
	}

	[Fact]
	public void Algorithm_DeclaresTwentyThreeParamsWithDocumentedDefaults()
	{
		XDocument doc = Load("IMVSInspectModuAlgorithm.xml");
		XElement[] items = doc.Root.Elements("ParamItem").ToArray();
		Assert.Equal(23, items.Length);

		string Value(string name) => items.Single(e => (string)e.Element("Name") == name).Element("DefaultValue").Value;
		Assert.Equal("1", Value("AutoBlockFlag"));
		Assert.Equal("6", Value("BlockNum"));
		Assert.Equal("0.5", Value("InspectScore"));
		Assert.Equal("2", Value("FeatureType"));
		Assert.Equal("0.5", Value("MatchMinScore"));
		Assert.Equal("1", Value("MatchPolarity"));
		Assert.Equal("-180", Value("MatchAngleStart"));
		Assert.Equal("180", Value("MatchAngleEnd"));
		Assert.Equal("1", Value("MatchScaleStart"));
		Assert.Equal("1", Value("MatchScaleEnd"));
		Assert.Equal("0", Value("MatchThresholdFlag"));
		Assert.Equal("40", Value("MatchThreshold"));
		Assert.Equal("100", Value("DownSampleRate"));
		Assert.Equal("0", Value("RangeScaleType"));
		Assert.Equal("0", Value("MatchExtentRate"));
		Assert.Equal("0", Value("BGNoiseRestrainType"));
		Assert.Equal("0.01", Value("RestrainThreshold"));
	}

	/// <summary>
	/// AutoBlockFlag 默认值冲突：Algorithm.xml:5 = 1（自动，模块参数表真源），
	/// AlgorithmTab.xml:40-41 = 0（页签 UI 初值）。自动态下页签把 BlockNum 归一到 6（:42-57）。
	/// </summary>
	[Fact]
	public void AutoBlockFlag_ConflictIsRegistered()
	{
		XDocument algorithm = Load("IMVSInspectModuAlgorithm.xml");
		Assert.Equal("1", algorithm.Root.Elements("ParamItem")
			.Single(e => (string)e.Element("Name") == "AutoBlockFlag").Element("DefaultValue").Value);

		XDocument tab = Load("IMVSInspectModuAlgorithmTab.xml");
		XElement node = tab.Descendants().Single(e => (string)e.Attribute("Name") == "AutoBlockFlag");
		Assert.Equal("0x0", node.Element("DefaultValue").Value);
		Assert.Equal("0x0", node.Element("CurValue").Value);
	}

	/// <summary>MatchMinScore 冲突：Algorithm.xml:21 = 0.5；页签两处（:194-195、:382-383）= 0.4。</summary>
	[Fact]
	public void MatchMinScore_ConflictIsRegistered()
	{
		XDocument algorithm = Load("IMVSInspectModuAlgorithm.xml");
		Assert.Equal("0.5", algorithm.Root.Elements("ParamItem")
			.Single(e => (string)e.Element("Name") == "MatchMinScore").Element("DefaultValue").Value);

		XDocument tab = Load("IMVSInspectModuAlgorithmTab.xml");
		XElement[] nodes = tab.Descendants().Where(e => (string)e.Attribute("Name") == "MatchMinScore").ToArray();
		Assert.Equal(2, nodes.Length);
		Assert.All(nodes, node =>
		{
			Assert.Equal("0.4", node.Element("DefaultValue").Value);
			Assert.Equal("0.4", node.Element("CurValue").Value);
		});
	}

	/// <summary>RestrainThreshold 冲突：Algorithm.xml:93 = 0.01；页签 :140-141 = 0.1。</summary>
	[Fact]
	public void RestrainThreshold_ConflictIsRegistered()
	{
		XDocument algorithm = Load("IMVSInspectModuAlgorithm.xml");
		Assert.Equal("0.01", algorithm.Root.Elements("ParamItem")
			.Single(e => (string)e.Element("Name") == "RestrainThreshold").Element("DefaultValue").Value);

		XDocument tab = Load("IMVSInspectModuAlgorithmTab.xml");
		XElement node = tab.Descendants().Single(e => (string)e.Attribute("Name") == "RestrainThreshold");
		Assert.Equal("0.1", node.Element("DefaultValue").Value);
		Assert.Equal("0.1", node.Element("CurValue").Value);
	}

	/// <summary>
	/// 复核结论：InspectScore 在两处都是 0.5（Algorithm.xml:13 / AlgorithmTab.xml:328-329），
	/// 不存在「页签 0.4」的冲突；测试钉住，避免后续按旧结论误改。
	/// </summary>
	[Fact]
	public void InspectScore_HasNoTabConflict()
	{
		XDocument algorithm = Load("IMVSInspectModuAlgorithm.xml");
		Assert.Equal("0.5", algorithm.Root.Elements("ParamItem")
			.Single(e => (string)e.Element("Name") == "InspectScore").Element("DefaultValue").Value);

		XDocument tab = Load("IMVSInspectModuAlgorithmTab.xml");
		XElement node = tab.Descendants().Single(e => (string)e.Attribute("Name") == "InspectScore");
		Assert.Equal("0.5", node.Element("DefaultValue").Value);
		Assert.Equal("0.5", node.Element("CurValue").Value);
	}

	[Fact]
	public void AlgorithmTab_DefectModelTabIsPanalWithInspectDataNode()
	{
		XDocument doc = Load("IMVSInspectModuAlgorithmTab.xml");
		XElement tab = doc.Descendants("Tab").Single(e => (string)e.Attribute("Name") == "Tab_Defect Model");
		// TabType=1 = Panal（SunEyeVision.Frontend.Data.TabTypeEnum），页签由 ParamUserControl 按
		// InspectData.DisplayType 查模板渲染。
		Assert.Equal("1", tab.Element("TabType").Value);
		Assert.Equal("false", (string)tab.Attribute("IsGenerate"));
		XElement inspectData = tab.Descendants("InspectData").Single();
		Assert.Equal("O", inspectData.Element("AccessMode").Value);
		Assert.Equal("0x1", inspectData.Descendants("Value").Single().Value);
		Assert.Contains("Tab_Train Params", tab.Descendants("Category").Select(e => (string)e.Attribute("Name")));
		Assert.Contains("Tab_Verify Params", tab.Descendants("Category").Select(e => (string)e.Attribute("Name")));
	}

	[Fact]
	public void CsDoc_KeepsInspectTypesDistinct()
	{
		XDocument doc = Load("IMVSInspectModuCs.xml");
		string[] members = doc.Descendants("member").Select(e => (string)e.Attribute("name")).ToArray();
		Assert.Contains(members, name => name == "T:IMVSInspectModuCs.IMVSInspectModuTool");
		Assert.Contains(members, name => name == "P:IMVSInspectModuCs.InspectResult.InspectLabel");
		Assert.Contains(members, name => name == "P:IMVSInspectModuCs.InspectResult.DetectRoiNum");
		// 已登记的文档缺口：Cs.xml 没有 FeatureType / AutoBlockFlag / BlockNum 三个参数成员的注释，
		// 它们只出现在 Algorithm.xml 与 AlgorithmTab.xml；本方按后两者迁移，不臆造文档。
		Assert.DoesNotContain(members, name => name.Contains("FeatureType", StringComparison.Ordinal));
		Assert.DoesNotContain(members, name => name.Contains("BlockNum", StringComparison.Ordinal));
	}
}
