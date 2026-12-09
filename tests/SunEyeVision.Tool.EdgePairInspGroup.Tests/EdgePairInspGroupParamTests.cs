using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SunEyeVision.Tool.EdgePairInspGroup;
using SunEyeVision.XmlParser.ParamTab;
using Xunit;
using XmlBoolean = SunEyeVision.XmlParser.ParamTab.Boolean;

namespace SunEyeVision.Tool.EdgePairInspGroup.Tests;

/// <summary>
/// 参数键名解析与声明包加载自测（不运行 HALCON）。
/// 模板名证据：AlgorithmTab.xml:39 <c>LinePairIns</c> / :1257 <c>CirclePairIns</c>；
/// 组级唯一参数 <c>MidPointEnable</c>：Algorithm.xml:1-6 + AlgorithmTab.xml:22-30。
/// </summary>
public class EdgePairInspGroupParamTests
{
	private const string Hash = "AAAAAAA1";

	[Fact]
	public void ParseList_AcceptsHashUnderscoreTemplate()
	{
		List<EdgePairInspGroupSubItemRef> items = EdgePairInspGroupParam.ParseList(
			"AAAAAAA1_LinePairIns BBBBBBB2_CirclePairIns");

		Assert.Equal(2, items.Count);
		Assert.Equal(EdgePairInspGroupTemplate.LinePairIns, items[0].Template);
		Assert.Equal("AAAAAAA1_LinePairIns", items[0].Name);
		Assert.Equal(EdgePairInspGroupTemplate.CirclePairIns, items[1].Template);
	}

	[Fact]
	public void ParseList_EmptyValue_ReturnsEmpty()
	{
		Assert.Empty(EdgePairInspGroupParam.ParseList(null));
		Assert.Empty(EdgePairInspGroupParam.ParseList(""));
	}

	[Fact]
	public void ParseList_RejectsUnknownTemplateAndMalformedItem()
	{
		Assert.Throws<NotSupportedException>(() => EdgePairInspGroupParam.ParseList("AAAAAAA1_LineEdgeIns"));
		Assert.Throws<InvalidOperationException>(() => EdgePairInspGroupParam.ParseList("AAAAAAA1"));
	}

	/// <summary>空组必须显式拒绝。</summary>
	[Fact]
	public void RequireSubItems_EmptyGroup_IsRejected()
	{
		Assert.Throws<InvalidOperationException>(() => EdgePairInspGroupParam.RequireSubItems(null));
		Assert.Single(EdgePairInspGroupParam.RequireSubItems(Hash + "_LinePairIns"));
	}

	[Fact]
	public void ApplyListCommand_AddDeleteAndNormalize()
	{
		List<string> afterAdd = EdgePairInspGroupParam.ApplyListCommand(string.Empty, "Add:" + Hash + "_CirclePairIns");
		Assert.Equal(new[] { Hash + "_CirclePairIns" }, afterAdd);

		List<string> afterSecond = EdgePairInspGroupParam.ApplyListCommand(string.Join(" ", afterAdd),
			"Add:BBBBBBB2_LinePairIns");
		Assert.Equal(2, afterSecond.Count);

		List<string> afterDelete = EdgePairInspGroupParam.ApplyListCommand(string.Join(" ", afterSecond),
			"Delete:" + Hash);
		Assert.Equal(new[] { "BBBBBBB2_LinePairIns" }, afterDelete);

		Assert.Equal(new[] { "CCCCCCC3_CirclePairIns" }, EdgePairInspGroupParam.ApplyListCommand(
			string.Join(" ", afterDelete), "CCCCCCC3_CirclePairIns"));
	}

	/// <summary>直线对子项：继承矩形 ROI + 声明默认值（IdeaWidth=40、RoughMaxDis=50、AngleTol=50）。</summary>
	[Fact]
	public void ReadItem_LinePairTemplate_ReadsRoiAndOptions()
	{
		var strings = new Dictionary<string, string>
		{
			["roicenterx_" + Hash] = "160",
			["roicentery_" + Hash] = "120",
			["roiwidth_" + Hash] = "100",
			["roiheight_" + Hash] = "20",
			["AngleTol_" + Hash] = "0x23",
			["LineCaliperNum_" + Hash] = "0x19"
		};
		EdgePairInspGroupSubItemRef reference = EdgePairInspGroupParam.ParseList(Hash + "_LinePairIns").Single();

		EdgePairInspGroupItem item = EdgePairInspGroupParam.ReadItem(reference,
			key => strings.TryGetValue(key, out string value) ? value : null, _ => null, _ => null, 320, 240);

		Assert.False(item.StandardInput);
		Assert.NotNull(item.Roi);
		Assert.Equal(100d, item.Roi.Value.Width);
		Assert.Equal(2, item.LineOptions.FindMode);
		Assert.Equal(3, item.LineOptions.Edge0Polarity);
		Assert.Equal(3, item.LineOptions.Edge1Polarity);
		Assert.Equal(40, item.LineOptions.IdeaWidth);
		Assert.Equal(50, item.LineOptions.CaliperHeight);
		Assert.Equal(5, item.LineOptions.CaliperWidth);
		Assert.Equal(5, item.LineOptions.RoughMinDis);
		Assert.Equal(50, item.LineOptions.RoughMaxDis);
		Assert.Equal(25, item.LineOptions.CaliperNum);
		Assert.Equal(35, item.LineOptions.AngleTol);
		Assert.Equal(20, item.LineOptions.FitRejectDist);
	}

	[Fact]
	public void ReadItem_LinePairTemplate_WithoutRoi_IsRejected()
	{
		EdgePairInspGroupSubItemRef reference = EdgePairInspGroupParam.ParseList(Hash + "_LinePairIns").Single();
		Assert.Throws<InvalidOperationException>(() =>
			EdgePairInspGroupParam.ReadItem(reference, _ => null, _ => null, _ => null, 320, 240));
	}

	/// <summary>标准输入开启但两段直线未赋值 → 显式报错。</summary>
	[Fact]
	public void ReadItem_LinePairTemplate_StandardInputWithoutValues_IsRejected()
	{
		var strings = new Dictionary<string, string> { ["StandardInput_" + Hash] = "True" };
		EdgePairInspGroupSubItemRef reference = EdgePairInspGroupParam.ParseList(Hash + "_LinePairIns").Single();
		InvalidOperationException error = Assert.Throws<InvalidOperationException>(() =>
			EdgePairInspGroupParam.ReadItem(reference,
				key => strings.TryGetValue(key, out string value) ? value : null, _ => null, _ => null, 320, 240));
		Assert.Contains("标准输入", error.Message);
	}

	/// <summary>圆弧对子项：继承扇环 ROI + FitCaliperNum/FitConcentricTol 默认值。</summary>	[Fact]
	public void ReadItem_CirclePairTemplate_ReadsAnnulusAndDefaults()
	{
		var strings = new Dictionary<string, string>
		{
			["roiAnnulusCenterX_" + Hash] = "160",
			["roiAnnulusCenterY_" + Hash] = "120",
			["roiAnnulusInnerRadius_" + Hash] = "40",
			["roiAnnulusOuterRadius_" + Hash] = "70",
			["FitConcentricTol_" + Hash] = "0x1E"
		};
		EdgePairInspGroupSubItemRef reference = EdgePairInspGroupParam.ParseList(Hash + "_CirclePairIns").Single();

		EdgePairInspGroupItem item = EdgePairInspGroupParam.ReadItem(reference,
			key => strings.TryGetValue(key, out string value) ? value : null, _ => null, _ => null, 320, 240);

		Assert.NotNull(item.RoiAnnulus);
		Assert.Equal(40d, item.RoiAnnulus.Value.InnerRadius);
		Assert.Equal(70d, item.RoiAnnulus.Value.OuterRadius);
		// 未写 roiAnnulusAngleExtend → 整环默认（360°），与 AnnulusBox.IsFullRing 口径一致。
		Assert.Equal(360d, item.RoiAnnulus.Value.AngleExtentDeg);
		Assert.Equal(20, item.CircleOptions.CaliperNum);
		Assert.Equal(30, item.CircleOptions.ConcentricTol);
		Assert.Equal(40, item.CircleOptions.IdeaWidth);
		Assert.Equal(2, item.CircleOptions.FindMode);
	}

	/// <summary>圆弧对：标准输入开启时读两段标准扇环（Annulus1*/Annulus2*）。</summary>
	[Fact]
	public void ReadItem_CirclePairTemplate_StandardInput_ReadsTwoAnnuli()
	{
		var strings = new Dictionary<string, string>
		{
			["StandardInput_" + Hash] = "True",
			["roiAnnulusCenterX_" + Hash] = "160",
			["roiAnnulusCenterY_" + Hash] = "120",
			["roiAnnulusInnerRadius_" + Hash] = "40",
			["roiAnnulusOuterRadius_" + Hash] = "70"
		};
		var ports = new Dictionary<string, double>
		{
			["Annulus1CenterX_" + Hash] = 1,
			["Annulus1InnerRadius_" + Hash] = 2,
			["Annulus1OuterRadius_" + Hash] = 3,
			["Annulus1StartAngle_" + Hash] = 4,
			["Annulus1AngleExtend_" + Hash] = 5,
			["Annulus2CenterX_" + Hash] = 6,
			["Annulus2InnerRadius_" + Hash] = 7,
			["Annulus2OuterRadius_" + Hash] = 8,
			["Annulus2StartAngle_" + Hash] = 9,
			["Annulus2AngleExtend_" + Hash] = 10
		};
		EdgePairInspGroupSubItemRef reference = EdgePairInspGroupParam.ParseList(Hash + "_CirclePairIns").Single();

		EdgePairInspGroupItem item = EdgePairInspGroupParam.ReadItem(reference,
			key => strings.TryGetValue(key, out string value) ? value : null, _ => null,
			key => ports.TryGetValue(key, out double value) ? value : (double?)null, 320, 240);

		Assert.True(item.StandardInput);
		Assert.Equal(1d, item.StandardAnnulus1.Value.CenterX);
		Assert.Equal(3d, item.StandardAnnulus1.Value.OuterRadius);
		Assert.Equal(6d, item.StandardAnnulus2.Value.CenterX);
		Assert.Equal(10d, item.StandardAnnulus2.Value.AngleExtentDeg);
	}

	[Fact]
	public void ReadMidPointEnable_DefaultFalseAndParsesTrue()
	{
		Assert.False(EdgePairInspGroupParam.ReadMidPointEnable(_ => null));
		Assert.False(EdgePairInspGroupParam.ReadMidPointEnable(_ => "False"));
		Assert.True(EdgePairInspGroupParam.ReadMidPointEnable(_ => "True"));
	}

	/// <summary>
	/// 声明包加载：AddList_EdgeInspGroup + 两个模板（LinePairIns/CirclePairIns），
	/// 且组级 MidPointEnable 在 Tab_Run Params 里（AlgorithmTab.xml:22-30）。
	/// </summary>
	[Fact]
	public void DeclarationPackage_LoadsAddListEdgeInspGroupWithBothTemplates()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Declaration", "IMVSEdgePairInspGroupModuAlgorithmTab.xml");
		Assert.True(File.Exists(path), $"声明包未复制到输出目录：{path}");

		var document = new System.Xml.XmlDocument();
		document.Load(path);
		var root = new AlgorithmTabRoot();
		root.Init(document.DocumentElement);

		AddList_EdgeInspGroup addList = root.Tabs.OfType<Tab>()
			.SelectMany(tab => tab.Collection)
			.OfType<AddList_EdgeInspGroup>()
			.Single();
		Assert.Equal("InspGoupList", addList.ComName);
		Assert.Equal(new[] { "LinePairIns", "CirclePairIns" },
			addList.AddItemTemplates.Select(template => template.Name));
		Assert.Equal(new[] { "直线对边缘检测", "圆弧对边缘检测" },
			addList.AddItemTemplates.Select(template => template.ItemName));
		Assert.All(addList.AddItemTemplates, template =>
		{
			Assert.NotNull(template.AlgorithmRoot);
			Assert.NotNull(template.ModuleParamRoot);
		});

		XmlBoolean midPoint = root.Tabs.OfType<Tab>()
			.SelectMany(tab => tab.Collection)
			.OfType<XmlBoolean>()
			.Single(item => item.Name == "MidPointEnable");
		Assert.False(midPoint.CurValue);
	}

	/// <summary>声明核对：输出端口集合与 IMVSEdgePairInspGroupModu.xml:63-236 逐项一致。</summary>
	[Fact]
	public void DeclarationPackage_DeclaresGroupPorts()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Declaration", "IMVSEdgePairInspGroupModu.xml");
		Assert.True(File.Exists(path), $"声明包未复制到输出目录：{path}");

		var document = new System.Xml.XmlDocument();
		document.Load(path);
		string[] outputs = document.SelectNodes("/ParamRoot/Categorys/Category[@Name='Output']//Filter")
			.OfType<System.Xml.XmlElement>()
			.Select(element => element.GetAttribute("Name"))
			.ToArray();
		string[] combinations = document.SelectNodes("/ParamRoot/Categorys/Category[@Name='Output']//Combination")
			.OfType<System.Xml.XmlElement>()
			.Select(element => element.GetAttribute("Name"))
			.ToArray();

		Assert.Contains("FlawNum", outputs);
		Assert.Contains("Edge0PointStatus", outputs);
		Assert.Contains("Edge0PointNum", outputs);
		Assert.Contains("Edge1PointStatus", outputs);
		Assert.Contains("Edge1PointNum", outputs);
		Assert.Contains("EdgeMiddlePointStatus", outputs);
		Assert.Contains("EdgeMidPointNum", outputs);
		Assert.Contains("StandardLineAngle", outputs);
		Assert.Contains("FlawRect", combinations);
		Assert.Contains("Edge0Point", combinations);
		Assert.Contains("Edge1Point", combinations);
		Assert.Contains("EdgeMiddlePoint", combinations);
		Assert.Contains("Caliper Point", combinations);
		Assert.Contains("StandardCircle", combinations);
		Assert.Contains("StandardAnnulus", combinations);
		Assert.Contains("StandardLine", combinations);
		Assert.Contains("DefectGeneralInfo", combinations);
	}
}
