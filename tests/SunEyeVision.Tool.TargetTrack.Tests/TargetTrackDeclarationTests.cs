using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace SunEyeVision.Tool.TargetTrack.Tests;

/// <summary>
/// 声明包核对（迁移副本原样拷贝，不做任何修正）：
///   · 输入 3（InputImage / InputBOX / InputROI），输出 14 个顶层、23 个 Filter 叶子；
///   · 原厂拼写 <c>Polyon Contour Point</c> 与 <c>PolyonContourPoint</c> 逐字保留；
///   · Algorithm.xml 的 TrackSpeedX/TrackSpeedY=1、FrameNum=0、TrackOverlap=30 与本实现默认口径一致。
/// </summary>
public class TargetTrackDeclarationTests
{
	private static readonly string[] InputPorts = { "InputImage", "InputBOX", "InputROI" };

	private static readonly string[] OutputPorts =
	{
		"ModuRunTime", "ModuStatus", "ObjNumOut", "CountTotalNum", "SingleNum",
		"Polyon Contour Point", "Obj Id Position", "EdgePointNum", "ObjId",
		"TrackRect", "TrackSpeedX", "TrackSpeedY", "Track Line", "LineAngle"
	};

	[Fact]
	public void ModuleXml_DeclaresThreeInputsAndFourteenOutputs()
	{
		XElement root = LoadDeclaration("IMVSTargetTrackModu.xml");

		Assert.Equal(InputPorts, PortNames(root, "Input"));
		Assert.Equal(OutputPorts, PortNames(root, "Output"));
		Assert.Equal(3, PortNames(root, "Input").Length);
		Assert.Equal(14, PortNames(root, "Output").Length);
	}

	[Fact]
	public void ModuleXml_OutputHasTwentyThreeFilterLeaves()
	{
		XElement root = LoadDeclaration("IMVSTargetTrackModu.xml");
		XElement output = root.Descendants("Category").Single(element => (string)element.Attribute("Name") == "Output");
		int leaves = output.Descendants("Filter").Count();
		Assert.Equal(23, leaves);
	}

	[Fact]
	public void ModuleXml_KeepsOriginalPolyonSpelling()
	{
		XElement root = LoadDeclaration("IMVSTargetTrackModu.xml");
		XElement contour = root.Descendants("Combination")
			.Single(element => (string)element.Attribute("Name") == "Polyon Contour Point");

		Assert.Equal("POINT", (string)contour.Attribute("Style"));
		Assert.Equal("true", (string)contour.Attribute("IsArray"));
		Assert.Equal(new[] { "EdgePointX", "EdgePointY" }, LeafNames(contour));
	}

	[Fact]
	public void ModuleXml_InputRoiUsesLowercaseInheritanceKeys()
	{
		XElement root = LoadDeclaration("IMVSTargetTrackModu.xml");
		XElement roi = root.Descendants("Combination")
			.Single(element => (string)element.Attribute("Name") == "InputROI");

		// 原厂 ROI 继承通道键名是小写 roicenterx 族（同 RectFind），不是 Box 输入的 BoxCenterx。
		Assert.Equal(new[] { "roicenterx", "roicentery", "roiwidth", "roiheight", "roiangle" },
			roi.Descendants("Filter").Select(element => (string)element.Attribute("Name")).ToArray());
	}

	[Fact]
	public void AlgorithmDeclaration_DefaultsMatchImplementation()
	{
		XElement algorithm = LoadDeclaration("IMVSTargetTrackModuAlgorithm.xml");
		Dictionary<string, string> defaults = algorithm.Elements("ParamItem")
			.ToDictionary(item => (string)item.Element("Name"), item => (string)item.Element("DefaultValue"), StringComparer.Ordinal);

		Assert.Equal("1", defaults["TrackSpeedX"]);
		Assert.Equal("1", defaults["TrackSpeedY"]);
		Assert.Equal("0", defaults["FrameNum"]);
		Assert.Equal("30", defaults["TrackOverlap"]);
		Assert.Equal("False", defaults["CountNumLimitEnable"]);
		Assert.Equal("False", defaults["ObjNumLimitEnable"]);
		Assert.Equal("False", defaults["SingleCountLimitEnable"]);
		Assert.Equal("99999", defaults["CountNumLimitHigh"]);
		Assert.Equal("99999", defaults["ObjNumLimitHigh"]);
		Assert.Equal("99999", defaults["SingleCountLimitHigh"]);
	}

	[Fact]
	public void AlgorithmTab_DefaultValueIsOneWhileCurValueIsThirtyHundredths()
	{
		// 原厂 AlgorithmTab.xml 的 CurValue 写 0.30、DefaultValue 写 1.00，与 Algorithm.xml 和手册冲突；
		// 本实现按 Algorithm.xml 的 1.00，测试锁住这一口径，避免以后误改回 0.30。
		XElement tab = LoadDeclaration("IMVSTargetTrackModuAlgorithmTab.xml");
		XElement speedX = tab.Descendants("Float").Single(element => (string)element.Attribute("Name") == "TrackSpeedX");
		Assert.Equal("0.30", (string)speedX.Element("CurValue"));
		Assert.Equal("1.00", (string)speedX.Element("DefaultValue"));
	}

	private static string[] LeafNames(XElement combination)
	{
		return combination.Element("Filters").Elements("Filter")
			.Select(filter => (string)filter.Attribute("Name"))
			.ToArray();
	}

	private static string[] PortNames(XElement root, string categoryName)
	{
		XElement category = root.Descendants("Category")
			.Single(element => (string)element.Attribute("Name") == categoryName);
		return category.Element("Items").Elements()
			.Select(item => (string)item.Attribute("Name"))
			.ToArray();
	}

	private static XElement LoadDeclaration(string fileName)
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Declaration", fileName);
		Assert.True(File.Exists(path), $"声明包未复制到测试输出：{path}");
		return XDocument.Load(path).Root;
	}
}
