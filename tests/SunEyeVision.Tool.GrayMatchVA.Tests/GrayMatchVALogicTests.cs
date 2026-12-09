using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using SunEyeVision.Tool.FeatureMatch;
using SunEyeVision.Tool.GrayMatchVA;
using Xunit;

namespace SunEyeVision.Tool.GrayMatchVA.Tests;

/// <summary>
/// 灰度匹配 VA 纯逻辑自测：声明一致性、槽位命令、限值判定与排序。
/// 真实 HALCON 链路见 <see cref="GrayMatchVANccRuntimeTests"/>。
/// </summary>
public class GrayMatchVALogicTests
{
	[Fact]
	public void Declaration_ContainsEveryPortAndParameterTheToolUses()
	{
		XDocument ports = LoadDeclaration("IMVSGrayMatchModuVA.xml");
		string[] names = ports.Descendants()
			.Where(e => (string)e.Attribute("Name") != null)
			.Select(e => (string)e.Attribute("Name"))
			.ToArray();
		foreach (string name in GrayMatchVAPorts.Names)
		{
			Assert.Contains(name, names);
		}
		// 本模块没有 HP 的匹配轮廓与尺度端口（声明里就没有），不能被误发布。
		Assert.DoesNotContain("MatchOutline", names);
		Assert.DoesNotContain("MatchScale", names);
		Assert.DoesNotContain("MatchScaleX", names);

		XDocument algorithm = LoadDeclaration("IMVSGrayMatchModuVAAlgorithm.xml");
		string[] parameters = algorithm.Descendants("Name").Select(e => e.Value).ToArray();
		Assert.Equal(33, parameters.Length);
		foreach (string name in GrayMatchVAPorts.Parameters)
		{
			Assert.Contains(name, parameters);
		}
	}

	[Fact]
	public void Declaration_RoiIsBoxOnlyAndPolarityRangesMatchEvidence()
	{
		XDocument tab = LoadDeclaration("IMVSGrayMatchModuVAAlgorithmTab.xml");
		XNamespace ns = tab.Root.Name.Namespace;
		XElement roi = tab.Descendants("ROISelecter").First(e => (string)e.Attribute("Name") == "RoiType");
		// AlgorithmTab.xml:17-26：ROISelection 只有 "Box"。
		Assert.Equal("Box", roi.Element("ROISelection")?.Value?.Trim());

		XElement pyramid = tab.Descendants("Integer")
			.First(e => (string)e.Attribute("Name") == "EndPyramidLevel");
		Assert.Equal("0x0", pyramid.Element("DefaultValue")?.Value);
		Assert.Equal("0x8", pyramid.Element("MaxValue")?.Value);

		XElement polarity = tab.Descendants("Enumeration")
			.First(e => (string)e.Attribute("Name") == "MatchingPolarity");
		string[] values = polarity.Descendants("Value").Select(e => e.Value).ToArray();
		Assert.Equal(new[] { "0x0", "0x1" }, values);
	}

	[Fact]
	public void SlotCommand_ParsesSelectionAndRejectsOutOfRange()
	{
		Assert.Equal((0, true), FeatureMatchSlotCommand.ParseSelected("0,1", 1));
		Assert.Throws<InvalidOperationException>(() => FeatureMatchSlotCommand.ParseSelected("1,1", 1));
		Assert.Throws<InvalidOperationException>(() => FeatureMatchSlotCommand.ParseIndex("-1", "DeleteCandidateByIndex"));
	}

	[Fact]
	public void SlotLimit_IsThirtySix()
	{
		Assert.Equal(36, GrayMatchVAModule.MaxModelCount);
	}

	[Fact]
	public void Judge_EvaluatesDeclaredLimitsAndOrders()
	{
		List<FeatureMatchItem> items = new List<FeatureMatchItem>
		{
			new FeatureMatchItem { Score = 0.6, AngleDeg = 1, BoxAngleDeg = 1, CenterX = 10, CenterY = 20, BoxCenterX = 10, BoxCenterY = 20 },
			new FeatureMatchItem { Score = 0.9, AngleDeg = 5, BoxAngleDeg = 5, CenterX = 30, CenterY = 40, BoxCenterX = 30, BoxCenterY = 40 }
		};
		List<FeatureMatchLimit> limits = new List<FeatureMatchLimit>
		{
			new FeatureMatchLimit("Score", true, 0.5, 1.0),
			new FeatureMatchLimit("Angle", true, -10, 10)
		};
		Assert.Equal(new[] { true, true }, FeatureMatchJudge.Evaluate(items, limits));
		Assert.False(FeatureMatchJudge.ModuleOk(0, true, Array.Empty<bool>(), false));
		Assert.True(FeatureMatchJudge.ModuleOk(0, true, Array.Empty<bool>(), true));

		FeatureMatchJudge.Sort(items, 2);
		Assert.Equal(new[] { 0.9, 0.6 }, items.Select(p => p.Score));
		FeatureMatchJudge.Sort(items, 4);
		Assert.Equal(new[] { 10.0, 30.0 }, items.Select(p => p.BoxCenterX));
		Assert.Throws<InvalidOperationException>(() => FeatureMatchJudge.Evaluate(
			items, new List<FeatureMatchLimit> { new FeatureMatchLimit("Unknown", true, 0, 1) }));
	}

	private static XDocument LoadDeclaration(string fileName)
	{
		DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);
		while (directory != null && !File.Exists(Path.Combine(directory.FullName, "SunEyeVision.slnx")))
		{
			directory = directory.Parent;
		}
		if (directory == null)
		{
			throw new InvalidOperationException("未找到仓库根目录（SunEyeVision.slnx）");
		}
		string path = Path.Combine(directory.FullName, "modules", "Location", "IMVSGrayMatchModuVA", fileName);
		return XDocument.Load(path);
	}
}

/// <summary>被测模块实际发布的端口名与读取的参数名（与声明包逐项对照）。</summary>
internal static class GrayMatchVAPorts
{
	public static readonly string[] Names =
	{
		"InputImage", "InputROI", "Position Correction Info",
		"ModuStatus", "MatchStatus", "MatchNum", "MatchModelIndex", "MatchModelName",
		"MatchRect", "MatchRectCenter", "MatchBoxCenterX", "MatchBoxCenterY", "MatchBoxWidth",
		"MatchBoxHeight", "MatchBoxAngle",
		"Match Point", "MatchPointX", "MatchPointY", "MatchScore",
		"ROI", "DetectCenterX", "DetectCenterY", "DetectWidth", "DetectHeight", "DetectAngle",
		"BlindPolygon", "BlindPolygonPointNum", "BlindPolygonPointsX", "BlindPolygonPointsY",
		"OutputMask", "OutMask", "OutMaskWidth", "OutMaskHeight", "OutMaskPixelFormat",
		"Output Position Correction Info", "OutputFixtureInitPointX", "OutputFixtureInitPointY",
		"OutputFixtureInitAngle", "OutputFixtureInitScaleX", "OutputFixtureInitScaleY",
		"OutputFixtureRunPointX", "OutputFixtureRunPointY", "OutputFixtureRunAngle",
		"OutputFixtureRunScaleX", "OutputFixtureRunScaleY"
	};

	public static readonly string[] Parameters =
	{
		"AngleStart", "AngleEnd", "MinScore", "MaxMatchNum", "MaxOverlap", "SortType", "TimeOut",
		"MatchingPolarity", "EndPyramidLevel", "OKWhenNumIsZero", "UseMatchAllMode",
		"NumLimitEnable", "NumLimitLow", "NumLimitHigh",
		"AngleLimitEnable", "AngleLimitLow", "AngleLimitHigh",
		"ScoreLimitEnable", "ScoreLimitLow", "ScoreLimitHigh",
		"MatchPointXLimitEnable", "MatchPointXLimitLow", "MatchPointXLimitHigh",
		"MatchPointYLimitEnable", "MatchPointYLimitLow", "MatchPointYLimitHigh",
		"BoxPointXLimitEnable", "BoxPointXLimitLow", "BoxPointXLimitHigh",
		"BoxPointYLimitEnable", "BoxPointYLimitLow", "BoxPointYLimitHigh"
	};
}
