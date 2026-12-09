using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using SunEyeVision.Tool.FeatureMatch;
using Xunit;

namespace SunEyeVision.Tool.HPFeatureMatch.Tests;

/// <summary>
/// 高精度特征匹配纯逻辑自测：尺度映射、限值判定、排序、声明一致性。
/// 不加载 HALCON（HALCON 运行时只在模块执行期使用，单测不跑）。
/// </summary>
public class HPFeatureMatchLogicTests
{
	[Fact]
	public void ScaleMapper_Isotropic_UsesSingleRangeForBothAxes()
	{
		FeatureMatchScaleRange range = FeatureMatchScaleMapper.Map(
			FeatureMatchScaleMapper.ScaleRange, 0.8, 1.2, 9, 9, 9, 9);

		Assert.False(range.Aniso);
		Assert.Equal(0.8, range.RowMin, 6);
		Assert.Equal(1.2, range.RowMax, 6);
		Assert.Equal(0.8, range.ColumnMin, 6);
		Assert.Equal(1.2, range.ColumnMax, 6);
	}

	[Fact]
	public void ScaleMapper_Anisotropic_MapsXToColumnAndYToRow()
	{
		// 原厂 ScaleX 对应列方向、ScaleY 对应行方向（HALCON scaleColumn / scaleRow）。
		FeatureMatchScaleRange range = FeatureMatchScaleMapper.Map(
			FeatureMatchScaleMapper.ScaleRangeXY, 1, 1, 0.5, 2.0, 1.5, 3.0);

		Assert.True(range.Aniso);
		Assert.Equal(1.5, range.RowMin, 6);
		Assert.Equal(3.0, range.RowMax, 6);
		Assert.Equal(0.5, range.ColumnMin, 6);
		Assert.Equal(2.0, range.ColumnMax, 6);
	}

	[Theory]
	[InlineData(1.0, 0.9)]
	[InlineData(0.0, 1.0)]
	[InlineData(-1.0, 1.0)]
	public void ScaleMapper_RejectsInvalidRange(double low, double high)
	{
		Assert.Throws<InvalidOperationException>(() =>
			FeatureMatchScaleMapper.MapSingle(low, high));
	}

	[Fact]
	public void ScaleMapper_RejectsUnknownRangeScaleType()
	{
		Assert.Throws<InvalidOperationException>(() =>
			FeatureMatchScaleMapper.Map(2, 1, 1, 1, 1, 1, 1));
	}

	[Fact]
	public void ScaleMapper_IdentityOnlyForIsotropicOneToOne()
	{
		Assert.True(FeatureMatchScaleMapper.IsIdentity(
			FeatureMatchScaleMapper.MapSingle(1.0, 1.0)));
		Assert.False(FeatureMatchScaleMapper.IsIdentity(
			FeatureMatchScaleMapper.MapSingle(0.9, 1.1)));
		// 各向异性即使区间都是 1..1 也要走重建模型（用 find_aniso 才有 ScaleX/ScaleY 输出）。
		Assert.False(FeatureMatchScaleMapper.IsIdentity(
			FeatureMatchScaleMapper.Map(FeatureMatchScaleMapper.ScaleRangeXY, 1, 1, 1, 1, 1, 1)));
	}

	[Fact]
	public void SingleScale_KeepsIsotropicValueAndAveragesAnisotropic()
	{
		Assert.Equal(1.234, FeatureMatchScaleMapper.ToSingleScale(1.234, 1.234), 9);
		Assert.Equal(Math.Sqrt(0.5 * 2.0), FeatureMatchScaleMapper.ToSingleScale(0.5, 2.0), 9);
	}

	[Fact]
	public void Judge_Within_UsesFloatEpsilonBoundary()
	{
		FeatureMatchLimit limit = new FeatureMatchLimit("Score", true, 0.5, 1.0);
		Assert.True(FeatureMatchJudge.Within(0.5f, limit));
		Assert.True(FeatureMatchJudge.Within(1.0f, limit));
		Assert.True(FeatureMatchJudge.Within(0.5f - 1e-9f, limit));
		Assert.False(FeatureMatchJudge.Within(0.4f, limit));
		Assert.False(FeatureMatchJudge.Within(1.1f, limit));
		// 未启用的限值不参与判定。
		Assert.True(FeatureMatchJudge.Within(-999f, new FeatureMatchLimit("Score", false, 0.5, 1.0)));
	}

	[Fact]
	public void Judge_Evaluate_MarksEveryViolatingItemOnly()
	{
		List<FeatureMatchItem> items = new List<FeatureMatchItem>
		{
			Item(score: 0.9, angle: 10, scale: 1.0, x: 100, y: 100),
			Item(score: 0.4, angle: 10, scale: 1.0, x: 100, y: 100),
			Item(score: 0.9, angle: 10, scale: 1.0, x: 100, y: 100)
		};
		List<FeatureMatchLimit> limits = new List<FeatureMatchLimit>
		{
			new FeatureMatchLimit("Score", true, 0.5, 1.0)
		};

		bool[] statuses = FeatureMatchJudge.Evaluate(items, limits);

		Assert.Equal(new[] { true, false, true }, statuses);
	}

	[Fact]
	public void Judge_Evaluate_ChecksAllDeclaredFields()
	{
		List<FeatureMatchItem> items = new List<FeatureMatchItem>
		{
			Item(score: 0.9, angle: 5, scale: 1.1, x: 10, y: 20)
		};
		List<FeatureMatchLimit> limits = new List<FeatureMatchLimit>
		{
			new FeatureMatchLimit("Angle", true, -1, 1),
			new FeatureMatchLimit("Scale", true, 0.5, 2.0),
			new FeatureMatchLimit("Score", true, 0.5, 1.0),
			new FeatureMatchLimit("MatchPointX", true, 0, 100),
			new FeatureMatchLimit("MatchPointY", true, 0, 100)
		};

		bool[] statuses = FeatureMatchJudge.Evaluate(items, limits);

		Assert.False(statuses[0]);
		Assert.Throws<InvalidOperationException>(() => FeatureMatchJudge.Evaluate(
			items, new List<FeatureMatchLimit> { new FeatureMatchLimit("Unknown", true, 0, 1) }));
	}

	[Fact]
	public void Judge_CountAndModuleStatus_HonourOkWhenNumIsZero()
	{
		Assert.True(FeatureMatchJudge.CountWithin(3, true, 1, 5));
		Assert.False(FeatureMatchJudge.CountWithin(0, true, 1, 5));
		Assert.True(FeatureMatchJudge.CountWithin(0, false, 1, 5));

		bool[] allPassed = new bool[0];
		Assert.False(FeatureMatchJudge.ModuleOk(0, true, allPassed, false));
		Assert.True(FeatureMatchJudge.ModuleOk(0, true, allPassed, true));
		Assert.False(FeatureMatchJudge.ModuleOk(0, false, allPassed, true));
		Assert.True(FeatureMatchJudge.ModuleOk(1, true, new[] { true }, false));
		Assert.False(FeatureMatchJudge.ModuleOk(1, true, new[] { false }, true));
	}

	[Fact]
	public void Judge_Sort_FollowsDeclaredSortTypes()
	{
		List<FeatureMatchItem> results = new List<FeatureMatchItem>
		{
			Item(score: 0.5, angle: 30, scale: 1, x: 20, y: 10),
			Item(score: 0.9, angle: 10, scale: 1, x: 10, y: 30),
			Item(score: 0.7, angle: 20, scale: 1, x: 30, y: 20)
		};
		results[0].BoxCenterX = 20;
		results[0].BoxCenterY = 10;
		results[1].BoxCenterX = 10;
		results[1].BoxCenterY = 30;
		results[2].BoxCenterX = 30;
		results[2].BoxCenterY = 20;

		FeatureMatchJudge.Sort(results, 2);
		Assert.Equal(new[] { 0.9, 0.7, 0.5 }, results.Select(p => p.Score));
		FeatureMatchJudge.Sort(results, 3);
		Assert.Equal(new[] { 30.0, 20.0, 10.0 }, results.Select(p => p.AngleDeg));
		FeatureMatchJudge.Sort(results, 4);
		Assert.Equal(new[] { 10.0, 20.0, 30.0 }, results.Select(p => p.BoxCenterX));
		FeatureMatchJudge.Sort(results, 5);
		Assert.Equal(new[] { 10.0, 20.0, 30.0 }, results.Select(p => p.BoxCenterY));
		FeatureMatchJudge.Sort(results, 6);
		Assert.Equal(new[] { 10.0, 20.0, 30.0 }, results.Select(p => p.BoxCenterX));
		FeatureMatchJudge.Sort(results, 7);
		Assert.Equal(new[] { 10.0, 20.0, 30.0 }, results.Select(p => p.BoxCenterY));
		Assert.Throws<InvalidOperationException>(() => FeatureMatchJudge.Sort(results, 1));
	}

	[Fact]
	public void SlotCommand_ParsesSelectionAndRejectsBadPayloads()
	{
		Assert.Equal((2, true), FeatureMatchSlotCommand.ParseSelected("2,1", 3));
		Assert.Equal((0, false), FeatureMatchSlotCommand.ParseSelected("0,0", 1));
		Assert.Throws<InvalidOperationException>(() => FeatureMatchSlotCommand.ParseSelected("1", 3));
		Assert.Throws<InvalidOperationException>(() => FeatureMatchSlotCommand.ParseSelected("3,1", 3));
		Assert.Throws<InvalidOperationException>(() => FeatureMatchSlotCommand.ParseSelected("-1,1", 3));
		Assert.Throws<InvalidOperationException>(() => FeatureMatchSlotCommand.ParseSelected("1,2", 3));
		Assert.Throws<InvalidOperationException>(() => FeatureMatchSlotCommand.ParseIndex("abc", "DeleteCandidateByIndex"));
	}

	[Fact]
	public void SlotCommand_IndexIsZeroBasedAndBounded()
	{
		Assert.Equal(0, FeatureMatchSlotCommand.ParseIndex("0", "ChooseSpareModelIndex"));
		Assert.Equal(35, FeatureMatchSlotCommand.ParseIndex(" 35 ", "ChooseSpareModelIndex"));
		Assert.Throws<InvalidOperationException>(() => FeatureMatchSlotCommand.ParseIndex("", "ChooseSpareModelIndex"));
	}

	[Fact]
	public void Module_UsesOriginalSlotLimit()
	{
		// 原厂 IMVSHPFeatureMatchModuTool.Max_Model_Count = 36。
		Assert.Equal(36, FeatureMatchModuleBase.MaxModelCount);
	}

	[Fact]
	public void Declaration_ContainsEveryPortAndParameterTheToolPublishes()
	{
		XDocument ports = LoadDeclaration("IMVSHPFeatureMatchModu.xml");
		string[] portNames = ports.Descendants()
			.Where(e => (string)e.Attribute("Name") != null)
			.Select(e => (string)e.Attribute("Name"))
			.ToArray();

		foreach (string name in HPFeatureMatchPorts.Names)
		{
			Assert.Contains(name, portNames);
		}

		XDocument algorithm = LoadDeclaration("IMVSHPFeatureMatchModuAlgorithm.xml");
		string[] parameters = algorithm.Descendants("Name").Select(e => e.Value).ToArray();
		Assert.Equal(52, parameters.Length);
		foreach (string name in HPFeatureMatchPorts.Parameters)
		{
			Assert.Contains(name, parameters);
		}
		// HP 专属参数：各向异性尺度范围与范围类型（Fast 没有）。
		Assert.Contains("RangeScaleType", parameters);
		Assert.Contains("ScaleXStart", parameters);
		Assert.Contains("ScaleYEnd", parameters);
		Assert.Contains("MatchScaleX", portNames);
		Assert.Contains("MatchScaleY", portNames);
	}

	private static FeatureMatchItem Item(double score, double angle, double scale, double x, double y)
	{
		return new FeatureMatchItem
		{
			Score = score,
			AngleDeg = angle,
			Scale = scale,
			ScaleX = scale,
			ScaleY = scale,
			CenterX = x,
			CenterY = y,
			BoxCenterX = x,
			BoxCenterY = y,
			BoxAngleDeg = angle
		};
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
		string path = Path.Combine(directory.FullName, "modules", "Location", "IMVSHPFeatureMatchModu", fileName);
		return XDocument.Load(path);
	}
}

/// <summary>HP 模块实际发布的端口名与读取的参数名（与声明包一一对照，防止拼写漂移）。</summary>
internal static class HPFeatureMatchPorts
{
	public static readonly string[] Names =
	{
		"InputImage", "InputROI", "Position Correction Info", "InputMask", "InputBlindPolygonString",
		"ModuStatus", "MatchStatus", "MatchNum", "MatchModelIndex", "MatchModelName",
		"MatchRect", "MatchRectCenter", "MatchBoxCenterX", "MatchBoxCenterY", "MatchBoxWidth",
		"MatchBoxHeight", "MatchBoxAngle",
		"Match Point", "MatchPointX", "MatchPointY",
		"MatchScale", "MatchScaleX", "MatchScaleY", "MatchScore",
		"ROI", "DetectRectCenterPoint", "DetectCenterX", "DetectCenterY", "DetectWidth", "DetectHeight",
		"DetectAngle",
		"MatchOutline", "MatchOutlineNum",
		"BlindPolygon", "BlindPolygonPointNum", "BlindPolygonPoints", "BlindPolygonPointsX",
		"BlindPolygonPointsY", "BlindPolygonString",
		"OutputMask", "OutMask", "OutMaskWidth", "OutMaskHeight", "OutMaskPixelFormat",
		"Output Position Correction Info", "OutputFixtureInitPointX", "OutputFixtureInitPointY",
		"OutputFixtureInitAngle", "OutputFixtureInitScaleX", "OutputFixtureInitScaleY",
		"OutputFixtureRunPointX", "OutputFixtureRunPointY", "OutputFixtureRunAngle",
		"OutputFixtureRunScaleX", "OutputFixtureRunScaleY"
	};

	public static readonly string[] Parameters =
	{
		"AngleStart", "AngleEnd", "MinScore", "MaxMatchNum", "MaxOverlap", "SortType", "TimeOut",
		"Polarity", "OutLineEnable", "UseMatchAllMode", "OKWhenNumIsZero",
		"NumLimitEnable", "NumLimitLow", "NumLimitHigh",
		"AngleLimitEnable", "AngleLimitLow", "AngleLimitHigh",
		"ScaleLimitEnable", "ScaleLimitLow", "ScaleLimitHigh",
		"ScaleXLimitEnable", "ScaleXLimitLow", "ScaleXLimitHigh",
		"ScaleYLimitEnable", "ScaleYLimitLow", "ScaleYLimitHigh",
		"ScoreLimitEnable", "ScoreLimitLow", "ScoreLimitHigh",
		"MatchPointXLimitEnable", "MatchPointXLimitLow", "MatchPointXLimitHigh",
		"MatchPointYLimitEnable", "MatchPointYLimitLow", "MatchPointYLimitHigh",
		"BoxPointXLimitEnable", "BoxPointXLimitLow", "BoxPointXLimitHigh",
		"BoxPointYLimitEnable", "BoxPointYLimitLow", "BoxPointYLimitHigh",
		"ScaleStart", "ScaleEnd", "MatchThresholdFlag", "MatchThresholdHigh", "MatchExtentRate",
		"SpotterFlag", "RangeScaleType", "ScaleXStart", "ScaleXEnd", "ScaleYStart", "ScaleYEnd"
	};
}
