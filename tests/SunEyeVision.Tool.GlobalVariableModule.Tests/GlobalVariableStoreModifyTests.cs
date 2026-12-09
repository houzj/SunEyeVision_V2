using System;
using System.Linq;
using System.Text;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Tool.GlobalVariableModule;
using SunEyeVision.XmlParser.Variable;
using Xunit;

namespace SunEyeVision.Tool.GlobalVariableModule.Tests;

/// <summary>
/// ModifyVar 载荷的跨进程解析：
/// 客户端把 <c>pBinaryValue</c> 置零、值数据放到 0x310 之后（见 VariableManager.PackModifyPayload），
/// 服务端必须从尾部解析、绝不按客户端指针解引用（历史缺陷：AccessViolation 崩溃）。
/// </summary>
public class GlobalVariableStoreModifyTests
{
	private const int HeaderSize = 0x310;

	[Fact]
	public void ModifyVariable_StringValuesFromTail_UpdatesValue()
	{
		GlobalVariableStore store = CreateStore("string");
		byte[] tail = PackStrings("hello");

		int result = store.ModifyVariable(Payload(VariableManager.MODIFYACTION.VAR_VALUE, "%v0%", "string", 1, tail));

		Assert.Equal(0, result);
		// 原厂多字符 string 值以 Base64="1" 落 Value（0x180030470.c:166-210）。
		Assert.Contains("<Value Base64=\"1\">aGVsbG8=</Value>", store.BuildXml());
	}

	[Fact]
	public void ModifyVariable_StringArrayFromTail_KeepsAllItems()
	{
		GlobalVariableStore store = CreateStore("string");
		byte[] tail = PackStrings("a", "bb", "ccc");

		int result = store.ModifyVariable(Payload(VariableManager.MODIFYACTION.VAR_VALUE, "%v0%", "string", 3, tail));

		Assert.Equal(0, result);
		Assert.Contains("<Value>a</Value>", store.BuildXml());
	}

	[Fact]
	public void ModifyVariable_TruncatedStringTail_ReturnsParamError()
	{
		GlobalVariableStore store = CreateStore("string");
		// 声明 2 项但只给 1 项数据：长度越界必须按参数错误返回，不截断、不崩溃。
		byte[] tail = PackStrings("only-one");

		int result = store.ModifyVariable(Payload(VariableManager.MODIFYACTION.VAR_VALUE, "%v0%", "string", 2, tail));

		Assert.Equal(ImvsSdkDefine.IMVS_EC_PARAM, result);
		Assert.Contains("<Value Base64=\"1\">b2xk</Value>", store.BuildXml());
	}

	[Fact]
	public void ModifyVariable_IntAndFloatValuesFromTail_UpdateText()
	{
		GlobalVariableStore intStore = CreateStore("int");
		int intResult = intStore.ModifyVariable(Payload(
			VariableManager.MODIFYACTION.VAR_VALUE, "%v0%", "int", 2,
			BitConverter.GetBytes(42).Concat(BitConverter.GetBytes(7)).ToArray()));
		Assert.Equal(0, intResult);
		Assert.Contains("<Value>42</Value>", intStore.BuildXml());

		GlobalVariableStore floatStore = CreateStore("float");
		int floatResult = floatStore.ModifyVariable(Payload(
			VariableManager.MODIFYACTION.VAR_VALUE, "%v0%", "float", 1, BitConverter.GetBytes(1.5f)));
		Assert.Equal(0, floatResult);
		Assert.Contains("<Value>1.5</Value>", floatStore.BuildXml());
	}

	[Fact]
	public void ModifyVariable_ByteValuesFromTail_UpdateValue()
	{
		GlobalVariableStore store = CreateStore("byte");

		int result = store.ModifyVariable(Payload(
			VariableManager.MODIFYACTION.VAR_VALUE, "%v0%", "byte", 3, new byte[] { (byte)'x', (byte)'y', 0 }));

		Assert.Equal(0, result);
		// 运行期可读（'x'=0x78、'y'=0x79、末尾 0x00 一并保留），但原厂不对 byte 写 Value
		// （0x180030470.c:158-166 返回 0xe00000ff），方案里不持久化该值。
		Assert.Equal("787900", store.GetValueTexts()["%v0%"]);
		Assert.DoesNotContain("<Value>", store.BuildXml());
	}

	private static GlobalVariableStore CreateStore(string type)
	{
		GlobalVariableStore store = new GlobalVariableStore();
		string xml = "<Root Version=\"V440\">"
			+ "<VarItem Index=\"1\" Name=\"%v0%\" Type=\"" + type + "\" CommEnable=\"false\" "
			+ "Combination=\"false\" Remark=\"\" GroupInfo=\"分组0\" Guid=\"\">"
			+ "<Value>old</Value></VarItem></Root>";
		Assert.True(store.LoadFromXml(xml));
		return store;
	}

	/// <summary>客户端载荷：0x310 头部 + 尾部值数据；指针字段（0x308）保持 0（跨进程约定）。</summary>
	private static byte[] Payload(VariableManager.MODIFYACTION action, string name, string changeValue, int valueNum, byte[] tail)
	{
		byte[] payload = new byte[HeaderSize + (tail?.Length ?? 0)];
		Buffer.BlockCopy(BitConverter.GetBytes((int)action), 0, payload, 0x00, sizeof(int));
		WriteFixed(payload, 0x04, name, 256);
		WriteFixed(payload, 0x204, changeValue, 256);
		Buffer.BlockCopy(BitConverter.GetBytes(valueNum), 0, payload, 0x304, sizeof(int));
		if (tail != null && tail.Length > 0)
		{
			Buffer.BlockCopy(tail, 0, payload, HeaderSize, tail.Length);
		}
		return payload;
	}

	/// <summary>字符串尾部布局：[int32 字节数][UTF8 字节] 逐项拼接（与客户端 SetVarStringValue 一致）。</summary>
	private static byte[] PackStrings(params string[] values)
	{
		System.Collections.Generic.List<byte> buffer = new System.Collections.Generic.List<byte>();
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
}
