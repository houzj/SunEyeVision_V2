using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SunEyeVision.Tool.EdgeInspGroup;
using SunEyeVision.XmlParser.ParamTab;
using Xunit;

namespace SunEyeVision.Tool.EdgeInspGroup.Tests;

/// <summary>
/// 参数键名解析与声明包加载自测（不运行 HALCON）。
/// 键名格式证据：AddList_EdgeInspGroup.DoAdd:152-159 + SubAlgorithmTabRoot.ChangeItemNames:54-69
/// + NameValueItem.ComName:358（参数键 = <c>&lt;参数名&gt;_&lt;Hash&gt;</c>）。
/// 模板名证据：AlgorithmTab.xml:26 <c>LineEdgeIns</c> / :813 <c>CircleEdgeIns</c>。
/// </summary>
public class EdgeInspGroupParamTests
{
	private const string Hash = "AAAAAAA1";

	[Fact]
	public void ParseList_AcceptsHashUnderscoreTemplate()
	{
		List<EdgeInspGroupSubItemRef> items = EdgeInspGroupParam.ParseList(
			"AAAAAAA1_LineEdgeIns BBBBBBB2_CircleEdgeIns");

		Assert.Equal(2, items.Count);
		Assert.Equal("AAAAAAA1", items[0].Hash);
		Assert.Equal(EdgeInspGroupTemplate.LineEdgeIns, items[0].Template);
		Assert.Equal("AAAAAAA1_LineEdgeIns", items[0].Name);
		Assert.Equal(EdgeInspGroupTemplate.CircleEdgeIns, items[1].Template);
	}

	[Fact]
	public void ParseList_EmptyValue_ReturnsEmpty()
	{
		Assert.Empty(EdgeInspGroupParam.ParseList(null));
		Assert.Empty(EdgeInspGroupParam.ParseList("   "));
	}

	[Fact]
	public void ParseList_RejectsUnknownTemplateAndMalformedItem()
	{
		Assert.Throws<NotSupportedException>(() => EdgeInspGroupParam.ParseList("AAAAAAA1_OtherModu"));
		Assert.Throws<InvalidOperationException>(() => EdgeInspGroupParam.ParseList("AAAAAAA1"));
		Assert.Throws<InvalidOperationException>(() => EdgeInspGroupParam.ParseList("_LineEdgeIns"));
	}

	/// <summary>空组必须显式拒绝，不能静默跑出空结果。</summary>
	[Fact]
	public void RequireSubItems_EmptyGroup_IsRejected()
	{
		Assert.Throws<InvalidOperationException>(() => EdgeInspGroupParam.RequireSubItems(null));
		Assert.Throws<InvalidOperationException>(() => EdgeInspGroupParam.RequireSubItems(" "));
		Assert.Single(EdgeInspGroupParam.RequireSubItems(Hash + "_LineEdgeIns"));
	}

	[Fact]
	public void ApplyListCommand_AddAndDeleteMatchControlProtocol()
	{
		// AddList_EdgeInspGroup.cs:150 "Add:<Hash>_<模板名>" / SubData_EdgeInspGroup.cs:55 "Delete:<Hash>"。
		List<string> afterAdd = EdgeInspGroupParam.ApplyListCommand(string.Empty, "Add:" + Hash + "_LineEdgeIns");
		Assert.Equal(new[] { Hash + "_LineEdgeIns" }, afterAdd);

		List<string> afterSecondAdd = EdgeInspGroupParam.ApplyListCommand(
			string.Join(" ", afterAdd), "Add:BBBBBBB2_CircleEdgeIns");
		Assert.Equal(2, afterSecondAdd.Count);

		// 重复 Add 不产生重复列表项。
		Assert.Equal(2, EdgeInspGroupParam.ApplyListCommand(string.Join(" ", afterSecondAdd),
			"Add:" + Hash + "_LineEdgeIns").Count);

		// Delete 只删指定 Hash。
		List<string> afterDelete = EdgeInspGroupParam.ApplyListCommand(string.Join(" ", afterSecondAdd),
			"Delete:" + Hash);
		Assert.Equal(new[] { "BBBBBBB2_CircleEdgeIns" }, afterDelete);

		// 非法 Add 不影响现有列表。
		Assert.Equal(new[] { "BBBBBBB2_CircleEdgeIns" }, EdgeInspGroupParam.ApplyListCommand(
			string.Join(" ", afterDelete), "Add:CCCCCCC3_OtherModu"));
	}

	[Fact]
	public void ApplyListCommand_NormalizedListReplacesValue()
	{
		List<string> names = EdgeInspGroupParam.ApplyListCommand(Hash + "_LineEdgeIns",
			"BBBBBBB2_LineEdgeIns CCCCCCC3_CircleEdgeIns");

		Assert.Equal(new[] { "BBBBBBB2_LineEdgeIns", "CCCCCCC3_CircleEdgeIns" }, names);
	}

	/// <summary>
	/// 直线子项：未启用标准输入时读继承矩形 ROI（像素口径，证据 RoiManager.SetInheritRoi:330-345
	/// + InputItem.SetInputValue(List&lt;RectBox&gt;):229-262），参数按 <c>_&lt;Hash&gt;</c> 取。
	/// </summary>
	[Fact]
	public void ReadItem_LineTemplate_ReadsRoiAndOptions()
	{
		var strings = new Dictionary<string, string>
		{
			["StandardInput_" + Hash] = "False",
			["roicenterx_" + Hash] = "160",
			["roicentery_" + Hash] = "120",
			["roiwidth_" + Hash] = "100",
			["roiheight_" + Hash] = "20",
			["roiangle_" + Hash] = "10",
			["HalfKernelSize_" + Hash] = "0x3",
			["EdgeStrength_" + Hash] = "0x19",
			["CaliperHeight_" + Hash] = "40",
			["CaliperWidth_" + Hash] = "6",
			["RoughMinDis_" + Hash] = "8",
			["SizeEnable_" + Hash] = "True",
			["RoughMinSize_" + Hash] = "12",
			["AreaEnable_" + Hash] = "True",
			["RoughMinArea_" + Hash] = "15",
			["LineCaliperNum_" + Hash] = "30",
			["FitRejectNum_" + Hash] = "2",
			["FitRejectDist_" + Hash] = "25",
			["TrackDistTol_" + Hash] = "4"
		};
		EdgeInspGroupSubItemRef reference = EdgeInspGroupParam.ParseList(Hash + "_LineEdgeIns").Single();

		EdgeInspGroupItem item = EdgeInspGroupParam.ReadItem(reference,
			key => strings.TryGetValue(key, out string value) ? value : null, _ => null, _ => null, 320, 240);

		Assert.False(item.StandardInput);
		Assert.NotNull(item.Roi);
		Assert.Equal(160d, item.Roi.Value.CenterX);
		Assert.Equal(120d, item.Roi.Value.CenterY);
		Assert.Equal(100d, item.Roi.Value.Width);
		Assert.Equal(20d, item.Roi.Value.Height);
		Assert.Equal(10d, item.Roi.Value.AngleDeg);
		Assert.Equal(2, item.LineOptions.FindMode);
		Assert.Equal(3, item.LineOptions.EdgePolarity);
		Assert.Equal(0, item.LineOptions.FlawPolarityEnable);
		Assert.Equal(3, item.LineOptions.HalfKernelSize);
		Assert.Equal(25, item.LineOptions.EdgeStrength);
		Assert.Equal(40, item.LineOptions.CaliperHeight);
		Assert.Equal(6, item.LineOptions.CaliperWidth);
		Assert.Equal(8, item.LineOptions.RoughMinDis);
		Assert.True(item.LineOptions.SizeEnable);
		Assert.Equal(12, item.LineOptions.RoughMinSize);
		Assert.True(item.LineOptions.AreaEnable);
		Assert.Equal(15, item.LineOptions.RoughMinArea);
		Assert.Equal(30, item.LineOptions.CaliperNum);
		Assert.Equal(2, item.LineOptions.FitRejectNum);
		Assert.Equal(25, item.LineOptions.FitRejectDist);
		Assert.Equal(4, item.LineOptions.TrackDistTol);
	}

	/// <summary>直线子项：缺 ROI 且未启用标准输入 → 显式报错（不猜全屏）。</summary>
	[Fact]
	public void ReadItem_LineTemplate_WithoutRoi_IsRejected()
	{
		EdgeInspGroupSubItemRef reference = EdgeInspGroupParam.ParseList(Hash + "_LineEdgeIns").Single();

		InvalidOperationException error = Assert.Throws<InvalidOperationException>(() =>
			EdgeInspGroupParam.ReadItem(reference, _ => null, _ => null, _ => null, 320, 240));
		Assert.Contains("roicenterx", error.Message);
	}

	/// <summary>直线子项：标准输入开启时从 <c>LinePoint*_&lt;Hash&gt;</c> 读标准直线。</summary>
	[Fact]
	public void ReadItem_LineTemplate_StandardInput_ReadsLine()
	{
		var values = new Dictionary<string, double>
		{
			["LinePointStartX_" + Hash] = 10,
			["LinePointStartY_" + Hash] = 20,
			["LinePointEndX_" + Hash] = 300,
			["LinePointEndY_" + Hash] = 220
		};
		var strings = new Dictionary<string, string> { ["StandardInput_" + Hash] = "True" };
		EdgeInspGroupSubItemRef reference = EdgeInspGroupParam.ParseList(Hash + "_LineEdgeIns").Single();

		EdgeInspGroupItem item = EdgeInspGroupParam.ReadItem(reference,
			key => strings.TryGetValue(key, out string value) ? value : null, _ => null,
			key => values.TryGetValue(key, out double value) ? value : (double?)null, 320, 240);

		Assert.True(item.StandardInput);
		Assert.Null(item.Roi);
		Assert.NotNull(item.StandardLine);
		Assert.Equal(10d, item.StandardLine.Value.StartX);
		Assert.Equal(20d, item.StandardLine.Value.StartY);
		Assert.Equal(300d, item.StandardLine.Value.EndX);
		Assert.Equal(220d, item.StandardLine.Value.EndY);
	}

	/// <summary>标准输入开启但端口未连接/未赋值 → 显式报错，不把 0 长度直线带进算法。</summary>
	[Fact]
	public void ReadItem_LineTemplate_StandardInputWithoutValues_IsRejected()
	{
		var strings = new Dictionary<string, string> { ["StandardInput_" + Hash] = "True" };
		EdgeInspGroupSubItemRef reference = EdgeInspGroupParam.ParseList(Hash + "_LineEdgeIns").Single();

		InvalidOperationException error = Assert.Throws<InvalidOperationException>(() =>
			EdgeInspGroupParam.ReadItem(reference,
				key => strings.TryGetValue(key, out string value) ? value : null, _ => null, _ => null, 320, 240));
		Assert.Contains("标准输入", error.Message);
	}

	/// <summary>圆弧子项：读继承扇环 ROI（<c>roiAnnulus*_&lt;Hash&gt;</c>）与 CircleCaliperNum 默认值。</summary>
	[Fact]
	public void ReadItem_CircleTemplate_ReadsAnnulusAndDefaults()
	{
		var strings = new Dictionary<string, string>
		{
			["roiAnnulusCenterX_" + Hash] = "160",
			["roiAnnulusCenterY_" + Hash] = "120",
			["roiAnnulusInnerRadius_" + Hash] = "30",
			["roiAnnulusOuterRadius_" + Hash] = "60",
			["roiAnnulusStartAngle_" + Hash] = "0",
			["roiAnnulusAngleExtend_" + Hash] = "120"
		};
		EdgeInspGroupSubItemRef reference = EdgeInspGroupParam.ParseList(Hash + "_CircleEdgeIns").Single();

		EdgeInspGroupItem item = EdgeInspGroupParam.ReadItem(reference,
			key => strings.TryGetValue(key, out string value) ? value : null, _ => null, _ => null, 320, 240);

		Assert.False(item.StandardInput);
		Assert.NotNull(item.RoiAnnulus);
		Assert.Equal(160d, item.RoiAnnulus.Value.CenterX);
		Assert.Equal(30d, item.RoiAnnulus.Value.InnerRadius);
		Assert.Equal(60d, item.RoiAnnulus.Value.OuterRadius);
		Assert.Equal(120d, item.RoiAnnulus.Value.AngleExtentDeg);
		// 声明默认值（AlgorithmTab.xml CircleEdgeIns）：CircleCaliperNum=20、EdgeStrength=0x19、HalfKernelSize=0x1。
		Assert.Equal(20, item.CircleOptions.CaliperNum);
		Assert.Equal(25, item.CircleOptions.EdgeStrength);
		Assert.Equal(1, item.CircleOptions.HalfKernelSize);
		Assert.Equal(2, item.CircleOptions.FindMode);
		Assert.Equal(3, item.CircleOptions.EdgePolarity);
	}

	[Fact]
	public void ReadItem_CircleTemplate_WithoutRoi_IsRejected()
	{
		EdgeInspGroupSubItemRef reference = EdgeInspGroupParam.ParseList(Hash + "_CircleEdgeIns").Single();

		Assert.Throws<InvalidOperationException>(() =>
			EdgeInspGroupParam.ReadItem(reference, _ => null, _ => null, _ => null, 320, 240));
	}

	/// <summary>
	/// 声明包加载：原厂 AlgorithmTab.xml 能被参数页解析出 AddList_EdgeInspGroup +
	/// SubModuleInfo(LineEdgeIns/CircleEdgeIns)，且各自带 AlgorithmRoot 与 ModuleParamRoot。
	/// 只做加载断言，不显示界面、不新增/删除子项（需宿主实机）。
	/// </summary>
	[Fact]
	public void DeclarationPackage_LoadsAddListEdgeInspGroupWithBothTemplates()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Declaration", "IMVSEdgeInspGroupModuAlgorithmTab.xml");
		Assert.True(File.Exists(path), $"声明包未复制到输出目录：{path}");

		var document = new System.Xml.XmlDocument();
		document.Load(path);
		var root = new AlgorithmTabRoot();
		root.Init(document.DocumentElement);

		Assert.Equal(3, root.Tabs.Count);
		AddList_EdgeInspGroup addList = root.Tabs.OfType<Tab>()
			.SelectMany(tab => tab.Collection)
			.OfType<AddList_EdgeInspGroup>()
			.Single();
		Assert.Equal("InspGoupList", addList.ComName);
		Assert.Equal(2, addList.AddItemTemplates.Count);
		Assert.Equal(new[] { "LineEdgeIns", "CircleEdgeIns" },
			addList.AddItemTemplates.Select(template => template.Name));
		Assert.Equal(new[] { "直线边缘检测", "圆弧边缘检测" },
			addList.AddItemTemplates.Select(template => template.ItemName));
		Assert.All(addList.AddItemTemplates, template =>
		{
			Assert.NotNull(template.AlgorithmRoot);
			Assert.NotNull(template.ModuleParamRoot);
		});
	}

	/// <summary>声明核对：输出端口集合与 IMVSEdgeInspGroupModu.xml:63-166 逐项一致。</summary>
	[Fact]
	public void DeclarationPackage_DeclaresGroupPorts()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Declaration", "IMVSEdgeInspGroupModu.xml");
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
		Assert.Contains("DefectSize", outputs);
		Assert.Contains("DefectArea", outputs);
		Assert.Contains("CaliperStart", outputs);
		Assert.Contains("CaliperEnd", outputs);
		Assert.Contains("DefectType", outputs);
		Assert.Contains("EdgePointStatus", outputs);
		Assert.Contains("EdgePointNum", outputs);
		Assert.Contains("CalipIdeaPointStatus", outputs);
		Assert.Contains("CalipIdeaPointNum", outputs);
		Assert.Contains("StandardLineAngle", outputs);
		Assert.Contains("FlawRect", combinations);
		Assert.Contains("EdgePoints", combinations);
		Assert.Contains("Caliper Point", combinations);
		Assert.Contains("StandardCircle", combinations);
		Assert.Contains("StandardAnnulus", combinations);
		Assert.Contains("StandardLine", combinations);
	}
}
