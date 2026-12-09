using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace SunEyeVision.Tool.EdgeFlawInsp.Tests;

/// <summary>
/// 声明口径核对：输入只有图像与位置修正（没有 ROI/掩膜/屏蔽区），输出 14 项，参数 23 项。
/// 证据：IMVSEdgeFlawInspModu.xml:26-58 / :60-131，IMVSEdgeFlawInspModuAlgorithm.xml。
/// </summary>
public class EdgeFlawInspDeclarationTests
{
	private static XDocument Load(string name)
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Declaration", name);
		Assert.True(File.Exists(path), $"缺少声明包副本：{path}");
		return XDocument.Load(path);
	}

	[Fact]
	public void Inputs_AreImageAndFixtureOnly()
	{
		XDocument doc = Load("IMVSEdgeFlawInspModu.xml");
		XElement input = doc.Root.Elements("Categorys").Elements("Category")
			.Single(c => (string)c.Attribute("Name") == "Input");
		string[] names = input.Elements("Items").Elements().Select(e => (string)e.Attribute("Name")).ToArray();
		Assert.Equal(new[] { "InputImage", "Position Correction Info" }, names);
		Assert.DoesNotContain("InputROI", names);
		Assert.DoesNotContain("InputMask", names);
		Assert.DoesNotContain("InputBlindPolygonString", names);
	}

	[Fact]
	public void Outputs_DeclareFourteenItems()
	{
		XDocument doc = Load("IMVSEdgeFlawInspModu.xml");
		XElement output = doc.Root.Elements("Categorys").Elements("Category")
			.Single(c => (string)c.Attribute("Name") == "Output");
		XElement items = output.Element("Items");
		Assert.Equal(14, items.Elements().Count());
		string[] names = items.Elements().Select(e => (string)e.Attribute("Name")).ToArray();
		Assert.Contains("FlawNum", names);
		Assert.Contains("DefectBox", names);
		Assert.Contains("CaliperBox", names);
		Assert.Contains("DefectCaliperStart", names);
		Assert.Contains("DefectCaliperEnd", names);
		Assert.Contains("DefectType", names);
		Assert.Contains("FlawLen", names);
		Assert.Contains("EdgePoint", names);
		Assert.Contains("EdgePointStatus", names);
		Assert.Contains("EdgePointNum", names);
		Assert.Contains("CaliperIdeaPoint", names);
		Assert.Contains("Output Position Correction Info", names);
	}

	[Fact]
	public void Algorithm_DeclaresTwentyThreeParamsWithDocumentedDefaults()
	{
		XDocument doc = Load("IMVSEdgeFlawInspModuAlgorithm.xml");
		XElement[] items = doc.Root.Elements("ParamItem").ToArray();
		Assert.Equal(23, items.Length);

		string Value(string name) => items.Single(e => (string)e.Element("Name") == name).Element("DefaultValue").Value;
		Assert.Equal("128", Value("MaxFlawNum"));
		Assert.Equal("50", Value("CaliperHeight"));
		Assert.Equal("5", Value("CaliperWidth"));
		Assert.Equal("25", Value("EdgeStrength"));
		Assert.Equal("2", Value("LenThresh"));
		Assert.Equal("50", Value("OffsetThresh"));
		Assert.Equal("1", Value("EdgePointFindMode"));
		Assert.Equal("3", Value("EdgePointPolarity"));
		Assert.Equal("False", Value("GrayTrackEnable"));
		Assert.Equal("True", Value("OffsetEnable"));
		Assert.Equal("True", Value("CrackEnable"));
		Assert.Equal("False", Value("GradEnable"));
		Assert.Equal("2", Value("GradLen"));
		Assert.Equal("3", Value("GradThresh"));
		Assert.Equal("0", Value("GrayTrackDistol"));
	}

	[Fact]
	public void AlgorithmTab_HasEdgeModelTrainPanel()
	{
		XDocument doc = Load("IMVSEdgeFlawInspModuAlgorithmTab.xml");
		Assert.Contains(doc.Descendants(), e => (string)e.Attribute("Name") == "Tab_Edge Model");
		Assert.Contains(doc.Descendants(), e => e.Name.LocalName == "Panel_EdgepatMatch");
	}
}
