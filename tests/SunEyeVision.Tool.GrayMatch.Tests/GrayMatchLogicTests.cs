using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using SunEyeVision.Core;
using SunEyeVision.Tool.FeatureMatch;
using SunEyeVision.Tool.GrayMatch;
using Xunit;

namespace SunEyeVision.Tool.GrayMatch.Tests;

/// <summary>
/// 灰度匹配（非 VA）纯逻辑自测：声明一致性、ROI 声明、槽位命令、限值判定与排序。
/// 真实 HALCON 链路见 <see cref="GrayMatchNccRuntimeTests"/>。
/// </summary>
public class GrayMatchLogicTests
{
	[Fact]
	public void Declaration_ContainsEveryPortAndParameterTheToolUses()
	{
		XDocument ports = LoadDeclaration("IMVSGrayMatchModu.xml");
		string[] names = ports.Descendants()
			.Where(e => (string)e.Attribute("Name") != null)
			.Select(e => (string)e.Attribute("Name"))
			.ToArray();
		foreach (string name in GrayMatchPorts.Names)
		{
			Assert.Contains(name, names);
		}
		// 与 VA 版同构：声明里没有 HP 的匹配轮廓 / 尺度 / 输入掩膜端口，不能被误发布。
		Assert.DoesNotContain("MatchOutline", names);
		Assert.DoesNotContain("MatchScale", names);
		Assert.DoesNotContain("MatchScaleX", names);
		Assert.DoesNotContain("InputMask", names);

		XDocument algorithm = LoadDeclaration("IMVSGrayMatchModuAlgorithm.xml");
		string[] parameters = algorithm.Descendants("Name").Select(e => e.Value).ToArray();
		Assert.Equal(31, parameters.Length);
		foreach (string name in GrayMatchPorts.Parameters)
		{
			Assert.Contains(name, parameters);
		}
		// 非 VA 版没有 VA 的三项参数，键名也不同（Polarity 而非 MatchingPolarity）。
		Assert.DoesNotContain("MatchingPolarity", parameters);
		Assert.DoesNotContain("UseMatchAllMode", parameters);
		Assert.DoesNotContain("EndPyramidLevel", parameters);
	}

	[Fact]
	public void Declaration_DefaultsMatchEvidence()
	{
		XDocument algorithm = LoadDeclaration("IMVSGrayMatchModuAlgorithm.xml");
		Dictionary<string, string> defaults = algorithm.Descendants("ParamItem")
			.ToDictionary(e => e.Element("Name").Value, e => e.Element("DefaultValue").Value);
		// IMVSGrayMatchModuAlgorithm.xml:41 / :53 / :45 / :29 / :101 / :68
		Assert.Equal("80", defaults["MaxOverlap"]);
		Assert.Equal("8", defaults["AngleStep"]);
		Assert.Equal("0.5", defaults["MinScore"]);
		Assert.Equal("1", defaults["MaxMatchNum"]);
		Assert.Equal("2", defaults["SortType"]);
		Assert.Equal("1", defaults["Polarity"]);
		Assert.Equal("False", defaults["OKWhenNumIsZero"]);
		// 参数页默认值与 Algorithm.xml 有分歧：MinScore 页签写 0.8（AlgorithmTab.xml:70-71）。
		// 运行期取 Algorithm.xml 的 0.5（SevModule.ApplyDefaultParams 先写 Algorithm.xml 再 TryAdd 页签值）。
		XDocument tab = LoadDeclaration("IMVSGrayMatchModuAlgorithmTab.xml");
		XElement minScore = tab.Descendants("Float").First(e => (string)e.Attribute("Name") == "MinScore");
		Assert.Equal("0.8", minScore.Element("DefaultValue")?.Value);
	}

	[Fact]
	public void Declaration_RoiIsBoxAndPolygonAndPolarityHasTwoValues()
	{
		XDocument tab = LoadDeclaration("IMVSGrayMatchModuAlgorithmTab.xml");
		XElement roi = tab.Descendants("ROISelecter").First(e => (string)e.Attribute("Name") == "RoiType");
		// AlgorithmTab.xml:26：ROISelection 是 "Box Polygon"（VA 版只有 "Box"）。
		Assert.Equal("Box Polygon", roi.Element("ROISelection")?.Value?.Trim());

		XElement angleStep = tab.Descendants("Integer")
			.First(e => (string)e.Attribute("Name") == "AngleStep");
		Assert.Equal("8", angleStep.Element("DefaultValue")?.Value);

		XElement polarity = tab.Descendants("Enumeration")
			.First(e => (string)e.Attribute("Name") == "Polarity");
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
		Assert.Equal(36, GrayMatchModule.MaxModelCount);
	}

	/// <summary>
	/// 加载器按「程序集里第一个 SevModule 派生类型」+ 单参 object 构造反射创建模块
	/// （framework/SunEyeVision.Core/Sev.Core/SevModuleSet.cs:882-883），
	/// 因此工具程序集里必须恰好一个可实例化模块类型。
	/// </summary>
	[Fact]
	public void Assembly_ExposesExactlyOneSevModuleTypeWithProInfoConstructor()
	{
		Type[] moduleTypes = typeof(GrayMatchModule).Assembly.GetTypes()
			.Where(t => typeof(SevModule).IsAssignableFrom(t) && !t.IsAbstract)
			.ToArray();
		Type moduleType = Assert.Single(moduleTypes);
		Assert.Equal("GrayMatchModule", moduleType.Name);
		Assert.NotNull(moduleType.GetConstructor(new[] { typeof(object) }));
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
		string path = Path.Combine(directory.FullName, "modules", "Location", "IMVSGrayMatchModu", fileName);
		return XDocument.Load(path);
	}
}

/// <summary>被测模块实际发布的端口名与读取的参数名（与声明包逐项对照）。</summary>
internal static class GrayMatchPorts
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
		"AngleStart", "AngleEnd", "AngleStep", "MinScore", "MaxMatchNum", "MaxOverlap", "SortType", "TimeOut",
		"Polarity", "OKWhenNumIsZero",
		"NumLimitEnable", "NumLimitLow", "NumLimitHigh",
		"AngleLimitEnable", "AngleLimitLow", "AngleLimitHigh",
		"ScoreLimitEnable", "ScoreLimitLow", "ScoreLimitHigh",
		"MatchPointXLimitEnable", "MatchPointXLimitLow", "MatchPointXLimitHigh",
		"MatchPointYLimitEnable", "MatchPointYLimitLow", "MatchPointYLimitHigh",
		"BoxPointXLimitEnable", "BoxPointXLimitLow", "BoxPointXLimitHigh",
		"BoxPointYLimitEnable", "BoxPointYLimitLow", "BoxPointYLimitHigh"
	};
}
