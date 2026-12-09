using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Tool.GlobalVariableModule;
using SunEyeVision.XmlParser.Variable;
using Xunit;

namespace SunEyeVision.Tool.GlobalVariableModule.Tests;

/// <summary>
/// 方案 13000 块 <c>V440VarData</c> 落盘往返。
///
/// 原厂写出/读取证据（<c>docs/07-工具逆向/native/GlobalVariableModule/functions/</c>）：
/// <list type="bullet">
/// <item><c>0x180030470.c:158-166</c> 值只有 int/float/string 能写出 Value，其余类型无 Value 元素</item>
/// <item><c>0x180030470.c:166-210</c> 多字符 string 值写 <c>Base64="1"</c> 属性</item>
/// <item><c>0x180030eb0.c:198-219</c> 读取端按 <c>Base64</c> 属性解码</item>
/// <item><c>0x180030470.c:254-272</c> 组合类型写 <c>SubIOInfo SubCount</c> 属性 + <c>IOItem Name Type(数值)</c></item>
/// <item><c>0x180030eb0.c:369-415</c> 读取端按同一 <c>SubCount</c>/<c>IOItem</c> 结构还原</item>
/// <item><c>0x180030470.c:219-251</c> <c>LinkInfo LinkCount</c> 属性 + <c>LinkItem</c></item>
/// </list>
/// </summary>
public class GlobalVariableStoreRoundtripTests
{
	private const int HeaderSize = 0x310;
	private const int VariableSize = 0x498;
	private const int SubItemSize = 0x130;
	private const int LinkItemSize = 0x94;

	[Fact]
	public void Roundtrip_IntFloatStringValues_KeepCurrentValues()
	{
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%var0%", "int", "0", "分组0")));
		Assert.Equal(0, store.AddVariable(AddPayload("%var1%", "float", "0", "分组0")));
		Assert.Equal(0, store.AddVariable(AddPayload("%var2%", "string", "", "分组0")));

		Assert.Equal(0, store.ModifyVariable(ValuePayload("%var0%", "int", 1, BitConverter.GetBytes(7))));
		Assert.Equal(0, store.ModifyVariable(ValuePayload("%var1%", "float", 1, BitConverter.GetBytes(2.5f))));
		Assert.Equal(0, store.ModifyVariable(ValuePayload("%var2%", "string", 1, PackStrings("中文abc"))));

		string xml = store.BuildVarDataXml();
		GlobalVariableStore reloaded = new GlobalVariableStore();
		Assert.True(reloaded.LoadFromXml(xml));

		IReadOnlyDictionary<string, string> values = reloaded.GetValueTexts();
		Assert.Equal("7", values["%var0%"]);
		Assert.Equal("2.5", values["%var1%"]);
		Assert.Equal("中文abc", values["%var2%"]);
	}

	[Fact]
	public void Roundtrip_Byte_KeepsDefinitionButDoesNotPersistValue()
	{
		// 原厂写出函数对 byte 返回 0xe00000ff、不建 Value 元素（0x180030470.c:158-166），
		// byte 当前值是运行期/绑定数据，不做方案持久化。
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%var3%", "byte", "", "分组0")));
		Assert.Equal(0, store.ModifyVariable(ValuePayload("%var3%", "byte", 3, new byte[] { 0x01, 0x02, 0xA0 })));
		Assert.Equal("0102A0", store.GetValueTexts()["%var3%"]);

		string xml = store.BuildVarDataXml();
		Assert.DoesNotContain("<Value>", ExtractVarItem(xml, "%var3%"));

		GlobalVariableStore reloaded = new GlobalVariableStore();
		Assert.True(reloaded.LoadFromXml(xml));
		Assert.Equal(string.Empty, reloaded.GetValueTexts()["%var3%"]);
		Assert.Contains("Type=\"byte\"", reloaded.BuildVarDataXml());
	}

	[Fact]
	public void BuildXml_MultiCharString_WritesBase64Marker()
	{
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%var0%", "string", "", "分组0")));
		Assert.Equal(0, store.ModifyVariable(ValuePayload("%var0%", "string", 1, PackStrings("hello"))));

		string xml = store.BuildVarDataXml();
		Assert.Contains("Base64=\"1\"", xml);
		Assert.Contains("aGVsbG8=", xml);

		GlobalVariableStore reloaded = new GlobalVariableStore();
		Assert.True(reloaded.LoadFromXml(xml));
		Assert.Equal("hello", reloaded.GetValueTexts()["%var0%"]);
	}

	[Fact]
	public void BuildXml_SingleCharString_StaysPlainText()
	{
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%var0%", "string", "", "分组0")));
		Assert.Equal(0, store.ModifyVariable(ValuePayload("%var0%", "string", 1, PackStrings("x"))));

		string xml = store.BuildVarDataXml();
		Assert.Contains("<Value>x</Value>", xml);
		Assert.DoesNotContain("Base64", xml);
	}

	[Fact]
	public void LoadFromXml_OriginalBase64Value_Decodes()
	{
		// 与原厂读取端 0x180030eb0.c:198-219 同结构：Value 带 Base64 属性时先解码。
		string xml = "<Root Version=\"V440\">"
			+ "<VarItem Index=\"1\" Name=\"%s0%\" Type=\"string\" CommEnable=\"false\" Combination=\"false\" "
			+ "Remark=\"\" GroupInfo=\"分组0\" Guid=\"\"><Value Base64=\"1\">5Lit5paHYWJj</Value></VarItem>"
			+ "<GroupInfo>分组0\u000b</GroupInfo></Root>";

		GlobalVariableStore store = new GlobalVariableStore();
		Assert.True(store.LoadFromXml(xml));
		Assert.Equal("中文abc", store.GetValueTexts()["%s0%"]);
	}

	[Fact]
	public void BuildXml_NonPersistedTypes_DoNotEmitCorruptedValue()
	{
		// 原厂写出函数对 byte/image/几何组合返回 0xe00000ff，不写 Value 元素（0x180030470.c:158-166）。
		// 我方 block 值不再硬塞 UTF-8 文本，避免非法 XML 字符导致方案保存/重开失败。
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%img0%", "IMAGE", "", "分组0")));
		Assert.Equal(0, store.ModifyVariable(TypePayload("%img0%", "IMAGE", 2,
			SubItems(("Width", 0), ("Height", 0)))));

		string xml = store.BuildVarDataXml();
		Assert.Contains("<SubIOInfo SubCount=\"2\">", xml);
		Assert.Contains("<IOItem Name=\"Width\" Type=\"0\"/>", xml);
		Assert.DoesNotContain("<Value>", ExtractVarItem(xml, "%img0%"));
	}

	[Fact]
	public void Roundtrip_CombinationSubItems_OriginalSchema()
	{
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%box0%", "int", "0", "分组0")));
		Assert.Equal(0, store.ModifyVariable(TypePayload("%box0%", "ROIBOX", 5,
			SubItems(("X", 1), ("Y", 1), ("Angle", 1), ("N1", 1), ("N2", 1)))));

		string xml = store.BuildVarDataXml();
		Assert.Contains("Type=\"ROIBOX\"", xml);
		Assert.Contains("<SubIOInfo SubCount=\"5\">", xml);
		Assert.DoesNotContain("<Sub ", xml);

		GlobalVariableStore reloaded = new GlobalVariableStore();
		Assert.True(reloaded.LoadFromXml(xml));
		string again = reloaded.BuildVarDataXml();
		Assert.Contains("<SubIOInfo SubCount=\"5\">", again);
		Assert.Contains("<IOItem Name=\"Angle\" Type=\"1\"/>", again);
	}

	[Theory]
	[InlineData("IMAGE", 2)]
	[InlineData("ROIBOX", 5)]
	[InlineData("POINT", 2)]
	[InlineData("LINE", 4)]
	[InlineData("FIXTURE", 10)]
	[InlineData("ROIANNULUS", 6)]
	[InlineData("Rect", 4)]
	[InlineData("ROIPOLYGON", 3)]
	[InlineData("ELLIPSE", 5)]
	[InlineData("pointset", 2)]
	// 扩展类型（CombinationIOTypeEnumEx，19 个；CheckAdditionExist 为真时出现在类型下拉）。
	[InlineData("STEREOIMAGE", 2)]
	[InlineData("POINT3D", 2)]
	[InlineData("PLANE3D", 2)]
	[InlineData("FIXTURE3D", 2)]
	[InlineData("PATHPOINT3D", 2)]
	[InlineData("PARACOE", 2)]
	[InlineData("MATRIX3", 2)]
	[InlineData("LINE3D", 2)]
	[InlineData("RANGEATTRIBUTE", 2)]
	[InlineData("MATRIX4", 2)]
	[InlineData("ARRAY5", 2)]
	[InlineData("RGBDINNERPARAM", 2)]
	[InlineData("POINTCLOUD", 2)]
	[InlineData("PCDEXTINFO", 2)]
	[InlineData("EXTINFODATA", 2)]
	[InlineData("NORM4", 2)]
	[InlineData("BOX3D", 2)]
	[InlineData("ROBOTVISION", 2)]
	[InlineData("POSEINFO", 2)]
	public void Roundtrip_AllCombinationTypes_KeepTypeAndSubItemDefinitions(string type, int subCount)
	{
		(string Name, int Type)[] subs = new (string, int)[subCount];
		for (int i = 0; i < subCount; i++)
		{
			subs[i] = ("Sub" + i, i % 2);
		}
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%v0%", "int", "0", "分组0")));
		Assert.Equal(0, store.ModifyVariable(TypePayload("%v0%", type, subCount, SubItems(subs))));

		string xml = store.BuildVarDataXml();
		Assert.Contains("Type=\"" + type + "\"", xml);
		Assert.Contains("<SubIOInfo SubCount=\"" + subCount + "\">", xml);

		GlobalVariableStore reloaded = new GlobalVariableStore();
		Assert.True(reloaded.LoadFromXml(xml));
		Assert.Contains("Type=\"" + type + "\"", reloaded.BuildVarDataXml());
	}

	[Fact]
	public void Roundtrip_LinkInfo_KeepsBindings()
	{
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%var0%", "int", "0", "分组0")));
		Assert.Equal(0, store.ModifyVariable(LinkPayload("%var0%", "add", (9, "LowThreshold", "int"))));

		string xml = store.BuildVarDataXml();
		Assert.Contains("<LinkInfo LinkCount=\"1\">", xml);
		Assert.Contains("<LinkItem ModuleID=\"9\" Name=\"LowThreshold\" Type=\"int\"/>", xml);

		GlobalVariableStore reloaded = new GlobalVariableStore();
		Assert.True(reloaded.LoadFromXml(xml));
		string again = reloaded.BuildVarDataXml();
		Assert.Contains("<LinkInfo LinkCount=\"1\">", again);
		Assert.Contains("Name=\"LowThreshold\"", again);
	}

	[Fact]
	public void BindLinkAction_FromModuleParamCopy_AppendsLink()
	{
		// SevModuleExtern.SetLinkWithVar:2177 以 "bind" 下发，语义与界面 "add" 相同。
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%var0%", "int", "0", "分组0")));
		Assert.Equal(0, store.ModifyVariable(LinkPayload("%var0%", "bind", (9, "LowThreshold", "int"))));
		Assert.Contains("<LinkInfo LinkCount=\"1\">", store.BuildVarDataXml());
	}

	[Fact]
	public void UnbindLink_RemovesSameBindingFromAllVariables()
	{
		// 原厂 unbind 分支会把同一模块参数从所有变量的链接表里清掉（0x18001f8c0.c:2400-2500）。
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%var0%", "int", "0", "分组0")));
		Assert.Equal(0, store.AddVariable(AddPayload("%var1%", "int", "0", "分组0")));
		Assert.Equal(0, store.ModifyVariable(LinkPayload("%var0%", "add", (9, "LowThreshold", "int"))));
		Assert.Equal(0, store.ModifyVariable(LinkPayload("%var1%", "add", (9, "LowThreshold", "int"))));

		Assert.Equal(0, store.ModifyVariable(LinkPayload("%var0%", "unbind", (9, "LowThreshold", "int"))));

		string xml = store.BuildVarDataXml();
		Assert.DoesNotContain("LowThreshold", xml);
	}

	[Fact]
	public void ModifyVar_DuplicateOrEmptyName_FailsWithoutMutating()
	{
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%var0%", "int", "0", "分组0")));
		Assert.Equal(unchecked((int)0xE0000001), store.AddVariable(AddPayload("%var0%", "int", "0", "分组0")));
		Assert.Equal(ImvsSdkDefine.IMVS_EC_PARAM, store.AddVariable(AddPayload("", "int", "0", "分组0")));
		Assert.Equal(0, store.AddVariable(AddPayload("%var1%", "int", "0", "分组0")));
		Assert.Equal(unchecked((int)0xE0000001),
			store.ModifyVariable(RenamePayload("%var1%", "%var0%")));
		Assert.Equal(ImvsSdkDefine.IMVS_EC_PARAM,
			store.ModifyVariable(RenamePayload("%var1%", "")));
		Assert.Contains("Name=\"%var1%\"", store.BuildVarDataXml());
	}

	[Fact]
	public void ModifyType_FromScalarToScalar_ClearsOldValue()
	{
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%var0%", "int", "0", "分组0")));
		Assert.Equal(0, store.ModifyVariable(ValuePayload("%var0%", "int", 1, BitConverter.GetBytes(9))));

		Assert.Equal(0, store.ModifyVariable(TypePayload("%var0%", "string", 0, Array.Empty<byte>())));
		string xml = store.BuildVarDataXml();
		Assert.Contains("Type=\"string\"", xml);
		Assert.Contains("<Value></Value>", xml);
	}

	[Fact]
	public void LoadFromXml_OriginalVmFullSegment_KeepsDefinitionsLinksAndValues()
	{
		// 原文取自 .testdata/vm-full.sol 的 13000-GlobalVariableModule.mdata 自定义段
		// （UTF-8，GroupInfo 以 0x0B 结尾；同名结构见 0x180030470.c / 0x180030eb0.c）。
		string xml = "<Root Version=\"V440\">"
			+ "<VarItem Index=\"1\" Name=\"%var0%\" Type=\"int\" CommEnable=\"false\" Combination=\"false\" Remark=\"\" GroupInfo=\"分组0\" Guid=\"f727b320-2830-4508-a06d-a6ec0dc67b6\">"
			+ "<Value>0</Value><LinkInfo LinkCount=\"1\"><LinkItem ModuleID=\"9\" Name=\"LowThreshold\" Type=\"int\"/></LinkInfo></VarItem>"
			+ "<VarItem Index=\"2\" Name=\"%var1%\" Type=\"int\" CommEnable=\"false\" Combination=\"false\" Remark=\"\" GroupInfo=\"分组0\" Guid=\"b8e78503-9e22-45cb-b47f-efd673f5719\"><Value>0</Value></VarItem>"
			+ "<VarItem Index=\"3\" Name=\"%var2%\" Type=\"int\" CommEnable=\"false\" Combination=\"false\" Remark=\"\" GroupInfo=\"分组0\" Guid=\"b8e4ed3c-3d7a-44f7-84b5-e6506006870\"><Value>0</Value></VarItem>"
			+ "<GroupInfo>分组0\u000b</GroupInfo></Root>";

		GlobalVariableStore store = new GlobalVariableStore();
		Assert.True(store.LoadFromXml(xml));
		string again = store.BuildVarDataXml();
		Assert.Contains("Index=\"1\" Name=\"%var0%\"", again);
		Assert.Contains("<LinkInfo LinkCount=\"1\">", again);
		Assert.Contains("<LinkItem ModuleID=\"9\" Name=\"LowThreshold\" Type=\"int\"/>", again);
		Assert.Contains("<GroupInfo>分组0\u000b</GroupInfo>", again);
	}

	[Fact]
	public void DeleteVariable_ReindexesRemainingEntries()
	{
		GlobalVariableStore store = new GlobalVariableStore();
		Assert.Equal(0, store.AddVariable(AddPayload("%var0%", "int", "0", "分组0")));
		Assert.Equal(0, store.AddVariable(AddPayload("%var1%", "int", "0", "分组0")));
		Assert.Equal(0, store.AddVariable(AddPayload("%var2%", "int", "0", "分组0")));

		Assert.Equal(0, store.DeleteVariable("%var0%"));
		Assert.Equal(unchecked((int)0xE000001F), store.DeleteVariable("%var0%"));

		string xml = store.BuildVarDataXml();
		Assert.Contains("Index=\"1\" Name=\"%var1%\"", xml);
		Assert.Contains("Index=\"2\" Name=\"%var2%\"", xml);
	}

	private static string ExtractVarItem(string xml, string name)
	{
		int start = xml.IndexOf("<VarItem", StringComparison.Ordinal);
		while (start >= 0)
		{
			int end = xml.IndexOf("</VarItem>", start, StringComparison.Ordinal);
			string item = xml.Substring(start, end - start);
			if (item.Contains("Name=\"" + name + "\"", StringComparison.Ordinal))
			{
				return item;
			}
			start = xml.IndexOf("<VarItem", end, StringComparison.Ordinal);
		}
		return string.Empty;
	}

	private static byte[] AddPayload(string name, string type, string value, string group)
	{
		byte[] payload = new byte[VariableSize];
		WriteFixed(payload, 0x04, Guid.NewGuid().ToString("D"), 36);
		payload[0x28] = 0;
		WriteFixed(payload, 0x29, name, 256);
		WriteFixed(payload, 0x129, type, 16);
		WriteFixed(payload, 0x139, value, 256);
		WriteFixed(payload, 0x339, group, 256);
		return payload;
	}

	private static byte[] RenamePayload(string name, string newName)
	{
		byte[] payload = new byte[HeaderSize];
		WriteInt(payload, 0x00, (int)VariableManager.MODIFYACTION.VAR_NAME);
		WriteFixed(payload, 0x04, name, 256);
		WriteFixed(payload, 0x204, newName, 256);
		return payload;
	}

	private static byte[] TypePayload(string name, string type, int count, byte[] subItems)
	{
		byte[] payload = new byte[HeaderSize + subItems.Length];
		WriteInt(payload, 0x00, (int)VariableManager.MODIFYACTION.VAR_TYPE);
		WriteFixed(payload, 0x04, name, 256);
		WriteFixed(payload, 0x204, type, 256);
		WriteInt(payload, 0x304, count);
		Buffer.BlockCopy(subItems, 0, payload, HeaderSize, subItems.Length);
		return payload;
	}

	private static byte[] ValuePayload(string name, string type, int count, byte[] tail)
	{
		byte[] payload = new byte[HeaderSize + tail.Length];
		WriteInt(payload, 0x00, (int)VariableManager.MODIFYACTION.VAR_VALUE);
		WriteFixed(payload, 0x04, name, 256);
		WriteFixed(payload, 0x204, type, 256);
		WriteInt(payload, 0x304, count);
		Buffer.BlockCopy(tail, 0, payload, HeaderSize, tail.Length);
		return payload;
	}

	private static byte[] LinkPayload(string name, string action, params (int ModuleId, string ParamName, string Type)[] links)
	{
		byte[] body = new byte[LinkItemSize * links.Length];
		for (int i = 0; i < links.Length; i++)
		{
			WriteInt(body, i * LinkItemSize, links[i].ModuleId);
			WriteFixed(body, i * LinkItemSize + 0x04, links[i].Type, 16);
			WriteFixed(body, i * LinkItemSize + 0x14, links[i].ParamName, 128);
		}
		byte[] payload = new byte[HeaderSize + body.Length];
		WriteInt(payload, 0x00, (int)VariableManager.MODIFYACTION.VAR_LINKMODULEBYPARAM);
		WriteFixed(payload, 0x04, name, 256);
		WriteFixed(payload, 0x204, action, 256);
		WriteInt(payload, 0x304, links.Length);
		Buffer.BlockCopy(body, 0, payload, HeaderSize, body.Length);
		return payload;
	}

	private static byte[] SubItems(params (string Name, int Type)[] items)
	{
		byte[] buffer = new byte[SubItemSize * items.Length];
		for (int i = 0; i < items.Length; i++)
		{
			WriteFixed(buffer, i * SubItemSize, items[i].Name, 256);
			WriteInt(buffer, i * SubItemSize + 0x100, items[i].Type);
		}
		return buffer;
	}

	private static byte[] PackStrings(params string[] values)
	{
		List<byte> buffer = new List<byte>();
		foreach (string value in values)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(value);
			buffer.AddRange(BitConverter.GetBytes(bytes.Length));
			buffer.AddRange(bytes);
		}
		return buffer.ToArray();
	}

	private static void WriteFixed(byte[] target, int offset, string value, int length)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		int count = Math.Min(bytes.Length, length - 1);
		Buffer.BlockCopy(bytes, 0, target, offset, count);
	}

	private static void WriteInt(byte[] target, int offset, int value)
	{
		Buffer.BlockCopy(BitConverter.GetBytes(value), 0, target, offset, sizeof(int));
	}
}
