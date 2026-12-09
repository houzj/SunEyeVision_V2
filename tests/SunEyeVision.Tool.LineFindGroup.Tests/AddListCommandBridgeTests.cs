using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.XmlParser.ParamTab;
using Xunit;

namespace SunEyeVision.Tool.LineFindGroup.Tests;

/// <summary>
/// 参数页列表控件（<c>AddList_*</c>）的命令双表桥接：
///
/// 控件按原厂口径把 Add:/Delete: 命令写二进制表（<see cref="IUserBytesData"/>），
/// GetParamUnit 却从字符串表（<see cref="IUserStringData"/>）读；v2 两张表分离
/// （<c>SevEngineWorld.Parameters</c> / <c>BinaryParameters</c>），没有原厂服务端做同步，
/// 只写二进制表会让参数页重开后只剩最后一条命令（或空值）。
/// 本用例证明控件层补齐后多条 Add:/Delete: 都落到字符串表，且模块侧按同一口径能解析回全部子项。
/// </summary>
public class AddListCommandBridgeTests
{
	/// <summary>内存版 IParamsConfig：模拟客户端两张参数表（字符串 / 二进制分开存）。</summary>
	private sealed class FakeParamsConfig : IParamsConfig
	{
		public Dictionary<string, string> Strings { get; } = new Dictionary<string, string>(StringComparer.Ordinal);

		public Dictionary<string, byte[]> Binaries { get; } = new Dictionary<string, byte[]>(StringComparer.Ordinal);

		public string XmlPath { get; set; }

		public uint TimeOut { get; set; }

		// 与 ModuleParam 同口径：键不存在时字符串返回空、二进制返回 null（不抛异常）。
		string IUserStringData.this[string key]
		{
			get => Strings.TryGetValue(key, out string value) ? value : string.Empty;
			set => Strings[key] = value;
		}

		byte[] IUserBytesData.this[string key]
		{
			get => Binaries.TryGetValue(key, out byte[] value) ? value : null;
			set => Binaries[key] = value;
		}
	}

	private static AddList_EdgeInspGroup CreateLineFindList(FakeParamsConfig parameters, out AlgorithmTabRoot root)
	{
		root = new AlgorithmTabRoot(parameters);
		var list = new AddList_EdgeInspGroup { Name = "LineFindGroupList" };
		list.SetParentNode(root);
		return list;
	}

	private static AddList_ImageStitch CreateImageStitchList(FakeParamsConfig parameters, out AlgorithmTabRoot root)
	{
		root = new AlgorithmTabRoot(parameters);
		var list = new AddList_ImageStitch { Name = "ImageRoiList" };
		list.SetParentNode(root);
		list.EnumEntrysA = new ObservableCollection<SubData>();
		return list;
	}

	private static string DecodeCommand(byte[] data)
	{
		Assert.NotNull(data);
		return Encoding.UTF8.GetString(data).TrimEnd('\0');
	}

	[Fact]
	public void EdgeInspGroup_TwoAddCommands_BothSurviveInStringTable()
	{
		var parameters = new FakeParamsConfig();
		AddList_EdgeInspGroup list = CreateLineFindList(parameters, out _);

		Assert.Equal(0, list.SetParamUnit("Add:AAAAAAA1_LineFind"));
		Assert.Equal(0, list.SetParamUnit("Add:BBBBBBB2_LineFind"));

		// 字符串表（控件 GetParamUnit 的读取源）保留两条，而不是只剩最后一条命令。
		Assert.Equal("AAAAAAA1_LineFind BBBBBBB2_LineFind", parameters.Strings["LineFindGroupList"]);
		// 二进制表保持原厂命令通道语义（最后一条命令），模块侧 OnBinaryParamChanged 仍可消费。
		Assert.Equal("Add:BBBBBBB2_LineFind", DecodeCommand(parameters.Binaries["LineFindGroupList"]));
	}

	[Fact]
	public void EdgeInspGroup_AccumulatedValue_ParsesBackIntoAllSubItems()
	{
		var parameters = new FakeParamsConfig();
		AddList_EdgeInspGroup list = CreateLineFindList(parameters, out _);
		list.SetParamUnit("Add:AAAAAAA1_LineFind");
		list.SetParamUnit("Add:BBBBBBB2_LineFind");
		list.SetParamUnit("Add:CCCCCCC3_LineFind");

		// 模块侧读同一字符串表值，能还原全部子项（而非零项或一项）。
		List<LineFindGroupSubItemRef> references =
			LineFindGroupParam.ParseList(parameters.Strings["LineFindGroupList"]);

		Assert.Equal(3, references.Count);
		Assert.Equal("AAAAAAA1_LineFind", references[0].Name);
		Assert.Equal("CCCCCCC3_LineFind", references[2].Name);
	}

	[Fact]
	public void EdgeInspGroup_DeleteAfterAdds_RemovesOnlyTargetItem()
	{
		var parameters = new FakeParamsConfig();
		AddList_EdgeInspGroup list = CreateLineFindList(parameters, out _);
		list.SetParamUnit("Add:AAAAAAA1_LineFind");
		list.SetParamUnit("Add:BBBBBBB2_LineFind");

		Assert.Equal(0, list.SetParamUnit("Delete:AAAAAAA1"));

		Assert.Equal("BBBBBBB2_LineFind", parameters.Strings["LineFindGroupList"]);
		Assert.Equal("Delete:AAAAAAA1", DecodeCommand(parameters.Binaries["LineFindGroupList"]));
		Assert.Single(LineFindGroupParam.ParseList(parameters.Strings["LineFindGroupList"]));
	}

	[Fact]
	public void ImageStitch_TwoAddCommands_StoreIndexHashEntries()
	{
		var parameters = new FakeParamsConfig();
		AddList_ImageStitch list = CreateImageStitchList(parameters, out _);

		Assert.Equal(0, list.SetParamUnit("Add:AAAAAAA1_ImageRoi0"));
		Assert.Equal(0, list.SetParamUnit("Add:BBBBBBB2_ImageRoi1"));

		// ParseValue 按「序号_Hash」回读：序号在首段、Hash 在次段（AddList_ImageStitch.cs:279-287）。
		Assert.Equal("0_AAAAAAA1 1_BBBBBBB2", parameters.Strings["ImageRoiList"]);
		Assert.Equal("Add:BBBBBBB2_ImageRoi1", DecodeCommand(parameters.Binaries["ImageRoiList"]));
	}

	[Fact]
	public void ImageStitch_RowDelete_WritesDeleteCommandThroughAddListBase()
	{
		var parameters = new FakeParamsConfig();
		AddList_ImageStitch list = CreateImageStitchList(parameters, out _);
		list.SetParamUnit("Add:AAAAAAA1_ImageRoi0");
		list.SetParamUnit("Add:BBBBBBB2_ImageRoi1");

		// 行对象由两种列表控件共用（AddItem 建 SubData_EdgeInspGroup）；
		// 原先强转 AddList_EdgeInspGroup，图像拼接删行会空引用，这里走 AddList 虚方法分派。
		var row = new SubData_EdgeInspGroup { info = new SubModuleInfo { HashCode = "BBBBBBB2" } };
		row.SetParentNode(list);
		list.EnumEntrysA.Add(row);

		row.DeleteCommand.Execute(null);

		Assert.Equal("0_AAAAAAA1", parameters.Strings["ImageRoiList"]);
		Assert.Equal("Delete:BBBBBBB2", DecodeCommand(parameters.Binaries["ImageRoiList"]));
		Assert.Empty(list.EnumEntrysA);
	}

	[Fact]
	public void Apply_NonCommandValue_ReplacesWholeList()
	{
		// 模块侧 ImportModel 直接写完整列表（非命令），控件归一必须整体替换而不是追加。
		string value = AddListCommandValue.Apply(
			"AAAAAAA1_LineFind", "BBBBBBB2_LineFind CCCCCCC3_LineFind", AddListEntryOrder.HashFirst);

		Assert.Equal("BBBBBBB2_LineFind CCCCCCC3_LineFind", value);
	}

	[Fact]
	public void Apply_RepeatedAdd_DoesNotDuplicateEntry()
	{
		string once = AddListCommandValue.Apply(null, "Add:AAAAAAA1_LineFind", AddListEntryOrder.HashFirst);
		string twice = AddListCommandValue.Apply(once, "Add:AAAAAAA1_LineFind", AddListEntryOrder.HashFirst);

		// 控件与模块侧（LineFindGroupParam.ApplyListCommand）都会应用同一条命令，重复应用必须幂等。
		Assert.Equal(once, twice);
		Assert.Single(AddListCommandValue.SplitEntries(twice));
	}

	[Fact]
	public void Apply_DeleteUnknownHash_KeepsList()
	{
		string value = AddListCommandValue.Apply(
			"AAAAAAA1_LineFind", AddListCommandValue.DeletePrefix + "ZZZZZZZ9", AddListEntryOrder.HashFirst);

		Assert.Equal("AAAAAAA1_LineFind", value);
	}
}
