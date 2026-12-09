using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Tool.LineFindGroup;
using Xunit;

namespace SunEyeVision.Tool.LineFindGroup.Tests;

/// <summary>
/// 参数键名解析与声明包加载自测（不运行 HALCON）。
/// 键名格式证据：反编译 IMVSLineFindGroupModuCs.dll:421-466。
/// </summary>
public class LineFindGroupParamTests
{
	[Fact]
	public void ParseList_AcceptsHashUnderscoreTemplate()
	{
		List<LineFindGroupSubItemRef> items = LineFindGroupParam.ParseList("AAAAAAA1_LineFind BBBBBBB2_LineFind");

		Assert.Equal(2, items.Count);
		Assert.Equal("AAAAAAA1", items[0].Hash);
		Assert.Equal("AAAAAAA1_LineFind", items[0].Name);
		Assert.Equal(LineFindGroupParam.SubItemTemplateName, items[0].TemplateName);
	}

	[Fact]
	public void ParseList_EmptyValue_ReturnsEmpty()
	{
		Assert.Empty(LineFindGroupParam.ParseList(null));
		Assert.Empty(LineFindGroupParam.ParseList("   "));
	}

	[Fact]
	public void ParseList_RejectsUnknownTemplateAndMalformedItem()
	{
		Assert.Throws<NotSupportedException>(() => LineFindGroupParam.ParseList("AAAAAAA1_OtherModu"));
		Assert.Throws<InvalidOperationException>(() => LineFindGroupParam.ParseList("AAAAAAA1"));
		Assert.Throws<InvalidOperationException>(() => LineFindGroupParam.ParseList("_LineFind"));
	}

	[Fact]
	public void ApplyListCommand_AddAndDeleteMatchControlProtocol()
	{
		// AddList_EdgeInspGroup.cs:150 "Add:<Hash>_<模板名>" / SubData_EdgeInspGroup.cs:55 "Delete:<Hash>"。
		List<string> afterAdd = LineFindGroupParam.ApplyListCommand(string.Empty, "Add:AAAAAAA1_LineFind");
		Assert.Equal(new[] { "AAAAAAA1_LineFind" }, afterAdd);

		List<string> afterSecondAdd = LineFindGroupParam.ApplyListCommand(
			string.Join(" ", afterAdd), "Add:BBBBBBB2_LineFind");
		Assert.Equal(2, afterSecondAdd.Count);
		Assert.Equal("BBBBBBB2_LineFind", afterSecondAdd[1]);

		// 重复 Add 不产生重复列表项。
		Assert.Equal(2, LineFindGroupParam.ApplyListCommand(string.Join(" ", afterSecondAdd),
			"Add:AAAAAAA1_LineFind").Count);

		// Delete 只删指定 Hash。
		List<string> afterDelete = LineFindGroupParam.ApplyListCommand(string.Join(" ", afterSecondAdd),
			"Delete:AAAAAAA1");
		Assert.Equal(new[] { "BBBBBBB2_LineFind" }, afterDelete);

		// 非法 Add 不影响现有列表。
		Assert.Equal(new[] { "BBBBBBB2_LineFind" }, LineFindGroupParam.ApplyListCommand(
			string.Join(" ", afterDelete), "Add:CCCCCCC3_OtherModu"));
	}

	[Fact]
	public void ApplyListCommand_NormalizedListReplacesValue()
	{
		List<string> names = LineFindGroupParam.ApplyListCommand("AAAAAAA1_LineFind",
			"BBBBBBB2_LineFind CCCCCCC3_LineFind");

		Assert.Equal(new[] { "BBBBBBB2_LineFind", "CCCCCCC3_LineFind" }, names);
	}

	[Fact]
	public void LineCaliperFromBox_MapsLongAxisToBaseline()
	{
		// 继承矩形 100×20、角度 0 → 直线沿 X，测量长度 100、搜索长度 20。
		var roi = LineFindGroupParam.LineCaliperFromBox(160, 120, 100, 20, 0, 320, 240);

		Assert.Equal((float)(110d / 320d), roi.fStartX, 5);
		Assert.Equal((float)(210d / 320d), roi.fEndX, 5);
		Assert.Equal(0.5f, roi.fStartY, 5);
		Assert.Equal(0.5f, roi.fEndY, 5);
		Assert.Equal((float)(20d / 240d), roi.fHeight, 5);

		// 高大于宽时，长轴取 Y 方向（直线角度 +90°）。
		var vertical = LineFindGroupParam.LineCaliperFromBox(160, 120, 20, 100, 0, 320, 240);
		Assert.Equal(90f, vertical.fAngle, 5);
		Assert.Equal((float)(70d / 240d), vertical.fStartY, 5);
		Assert.Equal((float)(170d / 240d), vertical.fEndY, 5);
	}

	[Fact]
	public void ReadOptions_UsesDeclaredDefaults()
	{
		LineFindGroupOptions options = LineFindGroupParam.ReadOptions(_ => null);

		// AlgorithmTab.xml:336-449 默认值：剔除 0/5、局部最优 2、Huber 2、20 次。
		Assert.Equal(0, options.RejectNum);
		Assert.Equal(5, options.RejectDist);
		Assert.Equal(2, options.InitType);
		Assert.Equal(2, options.WeightFunc);
		Assert.Equal(20, options.MaxIters);
		Assert.False(options.NumLimitEnable);
		Assert.Equal(0, options.NumLimitLow);
		Assert.Equal(100, options.NumLimitHigh);
		Assert.False(options.AngleLimitEnable);
		Assert.Equal(-180d, options.AngleLimitLow);
		Assert.Equal(180d, options.AngleLimitHigh);
		Assert.False(options.ScoreLimitEnable);
		Assert.Equal(0d, options.ScoreLimitLow);
		Assert.Equal(9999d, options.ScoreLimitHigh);
	}

	[Fact]
	public void ReadOptions_ReadsHexAndDecimalValues()
	{
		var values = new Dictionary<string, string>
		{
			["RejectNum"] = "0x3",
			["RejectDist"] = "7",
			["InitType"] = "0x1",
			["WeightFunc"] = "3",
			["MaxIters"] = "9",
			["NumLimitEnable"] = "True",
			["NumLimitLow"] = "5",
			["NumLimitHigh"] = "80",
			["AngleLimitEnable"] = "True",
			["AngleLimitLow"] = "-45.5",
			["AngleLimitHigh"] = "45.5",
			["ScoreLimitEnable"] = "True",
			["ScoreLimitLow"] = "0.2",
			["ScoreLimitHigh"] = "3.4"
		};

		LineFindGroupOptions options = LineFindGroupParam.ReadOptions(key => values.TryGetValue(key, out string value) ? value : null);

		Assert.Equal(3, options.RejectNum);
		Assert.Equal(1, options.InitType);
		Assert.Equal(3, options.WeightFunc);
		Assert.Equal(9, options.MaxIters);
		Assert.True(options.NumLimitEnable);
		Assert.Equal(80, options.NumLimitHigh);
		Assert.True(options.AngleLimitEnable);
		Assert.Equal(-45.5, options.AngleLimitLow);
		Assert.True(options.ScoreLimitEnable);
		Assert.Equal(3.4, options.ScoreLimitHigh);
	}

	[Fact]
	public void ReadItem_ReadsSuffixedParameterAndRoiKeys()
	{
		const string hash = "AAAAAAA1";
		var strings = new Dictionary<string, string>
		{
			["FindMode_" + hash] = "2",
			["EdgePolarity_" + hash] = "1",
			["EdgeStrength_" + hash] = "0x9",
			["KernelSize_" + hash] = "3",
			["RayNum_" + hash] = "12",
			["RegionWidth_" + hash] = "7"
		};
		var roi = new SunEyeVision.PlatformSDKCS.RoiLineCaliper
		{
			bRoiType = (byte)SunEyeVision.PlatformSDKCS.RoiType.ROI_TYPE_LINECALIPER,
			fStartX = 0.1f,
			fStartY = 0.4f,
			fEndX = 0.9f,
			fEndY = 0.4f,
			fWidth = 0f,
			fHeight = 0.2f,
			fAngle = 0f,
			nNum = 0
		};
		byte[] roiBytes = SunEyeVision.PlatformSDKCS.SevRoiCodec.BuildEntry(roi);
		var binary = new Dictionary<string, byte[]> { ["RoiType_" + hash] = roiBytes };
		LineFindGroupSubItemRef reference = LineFindGroupParam.ParseList(hash + "_LineFind").Single();

		LineFindGroupItem item = LineFindGroupParam.ReadItem(reference, key => strings.TryGetValue(key, out string v) ? v : null,
			key => binary.TryGetValue(key, out byte[] v) ? v : null, 320, 240);

		Assert.Equal(hash + "_LineFind", item.Name);
		Assert.Equal(2, item.Options.FindMode);
		Assert.Equal(1, item.Options.EdgePolarity);
		Assert.Equal(9, item.Options.EdgeStrength);
		Assert.Equal(3, item.Options.KernelSize);
		Assert.Equal(12, item.Options.RayNum);
		Assert.Equal(7, item.Options.RegionWidth);
		Assert.Equal(0.1f, item.Roi.fStartX);
		Assert.Equal(0.9f, item.Roi.fEndX);
		Assert.Equal(0.2f, item.Roi.fHeight);
	}

	[Fact]
	public void ReadItem_MissingRoi_FallsBackToFullImageCaliper()
	{
		LineFindGroupSubItemRef reference = LineFindGroupParam.ParseList("AAAAAAA1_LineFind").Single();

		LineFindGroupItem item = LineFindGroupParam.ReadItem(reference, _ => null, _ => null, 320, 240);

		Assert.Equal(0f, item.Roi.fStartX);
		Assert.Equal(1f, item.Roi.fEndX);
		Assert.Equal(0.5f, item.Roi.fStartY);
		Assert.Equal(1f, item.Roi.fHeight);
	}

	[Fact]
	public void ReadItem_NonLineCaliperRoi_IsRejected()
	{
		var binary = new Dictionary<string, byte[]> { ["RoiType_AAAAAAA1"] = new byte[] { 2, 0, 0, 0 } };
		LineFindGroupSubItemRef reference = LineFindGroupParam.ParseList("AAAAAAA1_LineFind").Single();

		Assert.Throws<NotSupportedException>(() => LineFindGroupParam.ReadItem(reference, _ => null,
			key => binary.TryGetValue(key, out byte[] v) ? v : null, 320, 240));
	}

	/// <summary>
	/// 声明包加载：原厂 AlgorithmTab.xml 能被参数页解析出 AddList_EdgeInspGroup + SubModuleInfo(LineFind/IMVSLineFindModu)，
	/// 且内嵌的 ROISelecter 是 LineCaliper。只做加载断言，不显示界面，不新增/删除子项（需宿主实机）。
	/// </summary>
	[Fact]
	public void DeclarationPackage_LoadsAddListEdgeInspGroupWithLineFindTemplate()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Declaration", "IMVSLineFindGroupModuAlgorithmTab.xml");
		Assert.True(File.Exists(path), $"声明包未复制到输出目录：{path}");

		// 参数页构造器（AlgorithmTabRoot(IParamsConfig)）需要模块参数上下文；这里只验声明解析，
		// 用无参构造 + Init(XmlNode) 走同一反射装配链。
		var document = new System.Xml.XmlDocument();
		document.Load(path);
		var root = new AlgorithmTabRoot();
		root.Init(document.DocumentElement);

		Assert.Equal(3, root.Tabs.Count);
		var addList = root.Tabs.OfType<Tab>()
			.SelectMany(tab => tab.Collection)
			.OfType<AddList_EdgeInspGroup>()
			.Single();
		Assert.Single(addList.AddItemTemplates);
		SubModuleInfo template = addList.AddItemTemplates[0];
		Assert.Equal("LineFind", template.Name);
		Assert.Equal("IMVSLineFindModu", template.ItemName);
		Assert.NotNull(template.AlgorithmRoot);
		Assert.NotNull(template.ModuleParamRoot);
		ROISelecter roiSelector = template.AlgorithmRoot.Tabs.OfType<Tab>()
			.SelectMany(tab => tab.Collection)
			.OfType<ROISelecter>()
			.Single();
		Assert.Equal("LineCaliper", roiSelector.ROISelection);
		Assert.Equal("RoiType", roiSelector.Name);
	}
}
