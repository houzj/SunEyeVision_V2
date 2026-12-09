using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace SunEyeVision.Tool.EdgePairFlawInsp.Tests;

/// <summary>
/// 声明口径核对：输入只有图像与位置修正（没有 ROI/掩膜/屏蔽区），输出 28 项，参数 47 项。
/// 证据：IMVSEdgePairFlawInspModu.xml:26-58 / :60-184，IMVSEdgePairFlawInspModuAlgorithm.xml。
/// </summary>
public class EdgePairFlawInspDeclarationTests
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
		XDocument doc = Load("IMVSEdgePairFlawInspModu.xml");
		XElement input = doc.Root.Elements("Categorys").Elements("Category")
			.Single(c => (string)c.Attribute("Name") == "Input");
		string[] names = input.Elements("Items").Elements().Select(e => (string)e.Attribute("Name")).ToArray();
		Assert.Equal(new[] { "InputImage", "Position Correction Info" }, names);
		Assert.DoesNotContain("InputROI", names);
		Assert.DoesNotContain("InputMask", names);
		Assert.DoesNotContain("InputBlindPolygonString", names);
	}

	[Fact]
	public void Outputs_DeclareTwentyEightItemsWithEdgePairExtensions()
	{
		XDocument doc = Load("IMVSEdgePairFlawInspModu.xml");
		XElement items = doc.Root.Elements("Categorys").Elements("Category")
			.Single(c => (string)c.Attribute("Name") == "Output").Element("Items");
		XElement[] output = items.Elements().ToArray();
		Assert.Equal(28, output.Length);
		string[] names = output.Select(e => (string)e.Attribute("Name")).ToArray();
		// EdgeFlaw 已有的 12 项（不含两个系统端口）。
		Assert.Contains("FlawNum", names);
		Assert.Contains("CaliperBox", names);
		Assert.Contains("DefectBox", names);
		Assert.Contains("DefectCaliperStart", names);
		Assert.Contains("DefectCaliperEnd", names);
		Assert.Contains("DefectType", names);
		Assert.Contains("FlawLen", names);
		Assert.Contains("EdgePointNum", names);
		// 边缘对新增项（IMVSEdgePairFlawInspModu.xml:65-69 / :100-161）。
		Assert.Contains("WidthPairNum", names);
		Assert.Contains("MaxWidth", names);
		Assert.Contains("MinWidth", names);
		Assert.Contains("AvgWidth", names);
		Assert.Contains("EdgePairWidth", names);
		Assert.Contains("Edge0Point", names);
		Assert.Contains("Edge1Point", names);
		Assert.Contains("EdgeMiddlePoint", names);
		Assert.Contains("Edge0PointStatus", names);
		Assert.Contains("Edge1PointStatus", names);
		Assert.Contains("EdgeMiddlePointStatus", names);
		Assert.Contains("IdeaEdge0Point", names);
		Assert.Contains("IdeaEdge1Point", names);
		Assert.Contains("CalTrajPoint", names);
		Assert.Contains("IdeaTrajPoint", names);
		Assert.Contains("IdeaTrajCaliper", names);
		Assert.Contains("CalTrajFlag", names);
	}

	[Fact]
	public void WidthPairOutputs_AreArrayTyped()
	{
		XDocument doc = Load("IMVSEdgePairFlawInspModu.xml");
		XElement items = doc.Root.Elements("Categorys").Elements("Category")
			.Single(c => (string)c.Attribute("Name") == "Output").Element("Items");
		foreach (string name in new[] { "EdgePairWidth", "DefectType", "CalTrajFlag", "Edge0PointStatus" })
		{
			XElement filter = items.Elements().Single(e => (string)e.Attribute("Name") == name);
			Assert.Equal("true", (string)filter.Attribute("IsArray"));
		}
	}

	[Fact]
	public void Algorithm_DeclaresFortySevenParamsWithDocumentedDefaults()
	{
		XDocument doc = Load("IMVSEdgePairFlawInspModuAlgorithm.xml");
		XElement[] items = doc.Root.Elements("ParamItem").ToArray();
		Assert.Equal(47, items.Length);

		string Value(string name) => items.Single(e => (string)e.Element("Name") == name).Element("DefaultValue").Value;
		Assert.Equal("500", Value("MaxFlawNum"));
		Assert.Equal("50", Value("CaliperHeight"));
		Assert.Equal("5", Value("CaliperWidth"));
		Assert.Equal("30", Value("EdgePairIdealWidth"));
		Assert.Equal("25", Value("EdgeStrength"));
		Assert.Equal("2", Value("LenThresh"));
		Assert.Equal("50", Value("OffsetThresh"));
		Assert.Equal("50", Value("WidthLowOffset"));
		Assert.Equal("150", Value("WidthHighOffset"));
		Assert.Equal("True", Value("WidthEnable"));
		Assert.Equal("True", Value("OffsetEnable"));
		Assert.Equal("True", Value("CrackEnable"));
		Assert.Equal("True", Value("TrackEnable"));
		Assert.Equal("False", Value("GradEnable"));
		Assert.Equal("False", Value("GrayTrackEnable"));
		Assert.Equal("2", Value("EdgePairFindMode"));
		Assert.Equal("False", Value("BubbleEnable"));
		Assert.Equal("150", Value("BubbleHighOffset"));
		Assert.Equal("75", Value("BubbleLowOffset"));
		Assert.Equal("25", Value("BubbleChangeThresh"));
		Assert.Equal("0", Value("BubbleLen"));
		Assert.Equal("0", Value("BubbleGrayChangeNum"));
		Assert.Equal("0", Value("GrayTrackDistol"));
		Assert.Equal("30", Value("ModEdgePairIdealWidth"));
		Assert.Equal("5", Value("ModCaliperDistCourse"));
		Assert.Equal("True", Value("AutoTrajAutoCfg"));
		Assert.Equal("0 0 0", Value("StartIndicate"));
		Assert.Equal("False", Value("MidPointEnable"));
	}

	/// <summary>
	/// AutoTrajAutoCfg 默认值冲突（只登记不掩盖）：
	/// Algorithm.xml:161-163 = True（模块参数表真源，本方宿主按 Algorithm.xml 初始化参数，
	/// SevModuleDeclaration.cs:31-67），AlgorithmTab.xml:68-71 = False（仅页签 UI 初值）。
	/// 另有 MVDAlgorithmSDK CHM 参数表默认 1（True）作第三方佐证。
	/// </summary>
	[Fact]
	public void AutoTrajAutoCfg_ConflictIsRegistered()
	{
		XDocument algorithm = Load("IMVSEdgePairFlawInspModuAlgorithm.xml");
		string algorithmDefault = algorithm.Root.Elements("ParamItem")
			.Single(e => (string)e.Element("Name") == "AutoTrajAutoCfg").Element("DefaultValue").Value;
		Assert.Equal("True", algorithmDefault);

		XDocument tab = Load("IMVSEdgePairFlawInspModuAlgorithmTab.xml");
		XElement tabNode = tab.Descendants().Single(e => (string)e.Attribute("Name") == "AutoTrajAutoCfg");
		Assert.Equal("False", tabNode.Element("DefaultValue").Value);
		Assert.Equal("False", tabNode.Element("CurValue").Value);
	}

	[Fact]
	public void AlgorithmTab_HasEdgePairTrainPanelWithAutoTrajectoryCommand()
	{
		XDocument doc = Load("IMVSEdgePairFlawInspModuAlgorithmTab.xml");
		Assert.Contains(doc.Descendants(), e => (string)e.Attribute("Name") == "Tab_Edge Model");
		Assert.Contains(doc.Descendants(), e => e.Name.LocalName == "Panel_EdgePairpatMatch");
		Assert.Contains(doc.Descendants(), e => e.Name.LocalName == "Command"
			&& (string)e.Attribute("Name") == "CreateAutoTraj");
		Assert.Contains(doc.Descendants(), e => e.Name.LocalName == "CircleSelector"
			&& (string)e.Attribute("Name") == "StartIndicate");
	}

	[Fact]
	public void CsDoc_KeepsEdgePairAndEdgeFlawTypesDistinct()
	{
		XDocument doc = Load("IMVSEdgePairFlawInspModuCs.xml");
		string[] members = doc.Descendants("member").Select(e => (string)e.Attribute("name")).ToArray();
		Assert.Contains(members, name => name == "T:IMVSEdgePairFlawInspModuCs.EdgePairFlawInspResult");
		Assert.Contains(members, name => name == "P:IMVSEdgePairFlawInspModuCs.EdgePairFlawInspResult.WidthPairNum");
		Assert.Contains(members, name => name == "F:IMVSEdgePairFlawInspModuCs.EdgePairFlawInspParam.EdgePairFindModeEnum.Widest");
	}
}
