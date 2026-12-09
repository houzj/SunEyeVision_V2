using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using SunEyeVision.Tool.FeatureMatch;
using Xunit;

namespace SunEyeVision.Tool.FastFeatureMatch.Tests;

/// <summary>
/// 快速特征匹配纯逻辑自测：单值尺度映射、限值判定、排序、声明一致性。
/// Fast 没有各向异性尺度参数与 MatchScaleX/MatchScaleY 端口，声明比对必须证明这一点。
/// </summary>
public class FastFeatureMatchLogicTests
{
	[Fact]
	public void ScaleMapper_SingleRangeFillsBothAxes()
	{
		FeatureMatchScaleRange range = FeatureMatchScaleMapper.MapSingle(0.5, 2.0);

		Assert.False(range.Aniso);
		Assert.Equal(0.5, range.RowMin, 6);
		Assert.Equal(2.0, range.RowMax, 6);
		Assert.Equal(0.5, range.ColumnMin, 6);
		Assert.Equal(2.0, range.ColumnMax, 6);
		Assert.False(FeatureMatchScaleMapper.IsIdentity(range));
	}

	[Fact]
	public void ScaleMapper_RejectsInvalidSingleRange()
	{
		Assert.Throws<InvalidOperationException>(() => FeatureMatchScaleMapper.MapSingle(1.0, 0.5));
		Assert.Throws<InvalidOperationException>(() => FeatureMatchScaleMapper.MapSingle(0, 1));
	}

	[Fact]
	public void Judge_Evaluate_RejectsAnyViolatingItem()
	{
		List<FeatureMatchItem> items = new List<FeatureMatchItem>
		{
			new FeatureMatchItem { Score = 0.8, Scale = 1.0, AngleDeg = 0, BoxAngleDeg = 0, CenterX = 1, CenterY = 1,
				BoxCenterX = 1, BoxCenterY = 1 },
			new FeatureMatchItem { Score = 0.8, Scale = 3.0, AngleDeg = 0, BoxAngleDeg = 0, CenterX = 1, CenterY = 1,
				BoxCenterX = 1, BoxCenterY = 1 }
		};
		List<FeatureMatchLimit> limits = new List<FeatureMatchLimit>
		{
			new FeatureMatchLimit("Scale", true, 0.1, 10.0),
			new FeatureMatchLimit("Score", true, 0.5, 1.0)
		};

		bool[] statuses = FeatureMatchJudge.Evaluate(items, limits);

		Assert.Equal(new[] { true, true }, statuses);
		limits[0] = new FeatureMatchLimit("Scale", true, 0.1, 2.0);
		Assert.Equal(new[] { true, false }, FeatureMatchJudge.Evaluate(items, limits));
	}

	[Fact]
	public void Judge_ModuleOk_RespectsZeroResultFlag()
	{
		Assert.False(FeatureMatchJudge.ModuleOk(0, true, Array.Empty<bool>(), false));
		Assert.True(FeatureMatchJudge.ModuleOk(0, true, Array.Empty<bool>(), true));
	}

	[Fact]
	public void Judge_Sort_ByScoreDescending()
	{
		List<FeatureMatchItem> items = new List<FeatureMatchItem>
		{
			new FeatureMatchItem { Score = 0.6 },
			new FeatureMatchItem { Score = 0.9 },
			new FeatureMatchItem { Score = 0.7 }
		};

		FeatureMatchJudge.Sort(items, 2);

		Assert.Equal(new[] { 0.9, 0.7, 0.6 }, items.Select(p => p.Score));
	}

	[Fact]
	public void Declaration_HasNoAnisotropicScaleNorScaleXYPorts()
	{
		XDocument ports = LoadDeclaration("IMVSFastFeatureMatchModu.xml");
		string[] portNames = ports.Descendants()
			.Where(e => (string)e.Attribute("Name") != null)
			.Select(e => (string)e.Attribute("Name"))
			.ToArray();

		foreach (string name in FastFeatureMatchPorts.Names)
		{
			Assert.Contains(name, portNames);
		}
		Assert.DoesNotContain("MatchScaleX", portNames);
		Assert.DoesNotContain("MatchScaleY", portNames);

		XDocument algorithm = LoadDeclaration("IMVSFastFeatureMatchModuAlgorithm.xml");
		string[] parameters = algorithm.Descendants("Name").Select(e => e.Value).ToArray();
		Assert.Equal(41, parameters.Length);
		Assert.Contains("ScaleStart", parameters);
		Assert.Contains("ScaleEnd", parameters);
		Assert.DoesNotContain("RangeScaleType", parameters);
		Assert.DoesNotContain("ScaleXStart", parameters);
		Assert.DoesNotContain("ScaleYStart", parameters);
		Assert.DoesNotContain("ScaleXLimitEnable", parameters);
		Assert.DoesNotContain("ScaleYLimitEnable", parameters);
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
		string path = Path.Combine(directory.FullName, "modules", "Location", "IMVSFastFeatureMatchModu", fileName);
		return XDocument.Load(path);
	}
}

/// <summary>Fast 模块实际发布的端口名与读取的参数名（与声明包一一对照）。</summary>
internal static class FastFeatureMatchPorts
{
	public static readonly string[] Names =
	{
		"InputImage", "InputROI", "Position Correction Info", "InputMask", "InputBlindPolygonString",
		"ModuStatus", "MatchStatus", "MatchNum", "MatchModelIndex", "MatchModelName",
		"MatchRect", "MatchRectCenter", "MatchBoxCenterX", "MatchBoxCenterY", "MatchBoxWidth",
		"MatchBoxHeight", "MatchBoxAngle",
		"Match Point", "MatchPointX", "MatchPointY",
		"MatchScale", "MatchScore",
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
}
