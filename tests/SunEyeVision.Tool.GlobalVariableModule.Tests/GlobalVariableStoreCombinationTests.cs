using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Tool.GlobalVariableModule;
using SunEyeVision.XmlParser.Variable;
using Xunit;

namespace SunEyeVision.Tool.GlobalVariableModule.Tests;

/// <summary>
/// 组合变量值通道（T90）：
/// 组合值 = <c>IMVS_SUB_VALUE[]</c>（每项 0x130，模块侧证据 <c>0x18001c5a0.c:560-575</c>
/// 的 <c>nValueNum * 0x130</c>），值本体在跨进程载荷里以「描述块 + 值段」承载
/// （原厂同进程整段 memcpy，证据 <c>0x18001f8c0.c:2140-2156</c>）。
/// 这里覆盖：发布后可读、子项数量/类型/长度不符被拒、组合值不进 BuildXml 的 Value。
/// </summary>
public class GlobalVariableStoreCombinationTests
{
	private const int HeaderSize = 0x310;

	[Fact]
	public void CombinationValues_PublishedThenReadable()
	{
		GlobalVariableStore store = CreateImageStore();
		byte[] pixels = new byte[] { 1, 2, 3, 4 };
		List<SevSubValue> values = ImageValues(2, 2, 17301505, pixels);
		byte[] tail = PackCombination(values);

		int result = store.ModifyVariable(Payload("IMAGE", 4, tail));

		Assert.Equal(0, result);
		Assert.True(store.TryGetSubValues("%img%", out IReadOnlyList<SevSubValue> read));
		Assert.Equal(4, read.Count);
		// 子项名与声明一致（组合声明见 modules/Combination.xml:4-13）。
		Assert.Equal(new[] { "Image", "ImageWidth", "ImageHeight", "ImagePixelFormat" }, read.Select(v => v.Name).ToArray());
		Assert.Equal(SevCombinationValueCodec.ValueTypeImage, read[0].ValueType);
		Assert.True(SevCombinationValueCodec.TryReadFramedElements(read[0].Value, read[0].Count, out List<byte[]> frames));
		Assert.Equal(pixels, frames[0]);
		Assert.Equal(2, BitConverter.ToInt32(read[1].Value, 0));
		Assert.Equal(2, BitConverter.ToInt32(read[2].Value, 0));
		Assert.Equal(17301505, BitConverter.ToInt32(read[3].Value, 0));
	}

	[Fact]
	public void CombinationValue_IsNotWrittenToBuildXmlValue()
	{
		GlobalVariableStore store = CreateImageStore();
		Assert.Equal(0, store.ModifyVariable(Payload("IMAGE", 4, PackCombination(ImageValues(2, 2, 17301505, new byte[] { 9, 9, 9, 9 })))));

		string xml = store.BuildXml();

		// 原厂写出函数只对 int/float/string 建 Value（0x180030470.c:158-166），
		// 组合值属于运行期数据，方案里只保留 SubIOInfo 的子项定义。
		Assert.DoesNotContain("<Value", xml);
		Assert.Contains("<SubIOInfo SubCount=\"4\">", xml);
		Assert.Contains("<IOItem Name=\"Image\" Type=\"4\"/>", xml);
		Assert.DoesNotContain("9", xml.Replace("V440", string.Empty));
	}

	[Fact]
	public void CombinationValue_SubItemCountMismatch_Rejected()
	{
		GlobalVariableStore store = CreateImageStore();
		// 声明 4 项，载荷只给 3 项：整批拒绝，且不部分写入。
		List<SevSubValue> values = ImageValues(2, 2, 17301505, new byte[] { 1, 2, 3, 4 });
		values.RemoveAt(3);

		int result = store.ModifyVariable(Payload("IMAGE", 3, PackCombination(values)));

		Assert.Equal(ImvsSdkDefine.IMVS_EC_DATA_ERROR, result);
		// 被拒的写入不留半套值：声明仍在，值全空。
		Assert.True(store.TryGetSubValues("%img%", out IReadOnlyList<SevSubValue> read));
		Assert.All(read, value => Assert.Empty(value.Value));
	}

	[Fact]
	public void CombinationValue_SubItemTypeMismatch_Rejected()
	{
		GlobalVariableStore store = CreateImageStore();
		List<SevSubValue> values = ImageValues(2, 2, 17301505, new byte[] { 1, 2, 3, 4 });
		// 声明的 ImageWidth 是 int，这里按 float 发：类型不符必须拒绝。
		values[1].ValueType = SevCombinationValueCodec.ValueTypeFloat;

		int result = store.ModifyVariable(Payload("IMAGE", 4, PackCombination(values)));

		Assert.Equal(ImvsSdkDefine.IMVS_EC_DATA_ERROR, result);
	}

	[Fact]
	public void CombinationValue_UnknownSubItemName_Rejected()
	{
		GlobalVariableStore store = CreateImageStore();
		List<SevSubValue> values = ImageValues(2, 2, 17301505, new byte[] { 1, 2, 3, 4 });
		values[2].Name = "NotDeclared";

		int result = store.ModifyVariable(Payload("IMAGE", 4, PackCombination(values)));

		Assert.Equal(ImvsSdkDefine.IMVS_EC_DATA_ERROR, result);
	}

	[Fact]
	public void CombinationValue_IntElementLengthMismatch_Rejected()
	{
		GlobalVariableStore store = CreateImageStore();
		List<SevSubValue> values = ImageValues(2, 2, 17301505, new byte[] { 1, 2, 3, 4 });
		// 数量写 1 却给了 8 字节：这正是历史上「按个数拷字节」式的伪解析，必须拒绝。
		values[1].Value = BitConverter.GetBytes(2).Concat(BitConverter.GetBytes(3)).ToArray();

		int result = store.ModifyVariable(Payload("IMAGE", 4, PackCombination(values)));

		Assert.Equal(ImvsSdkDefine.IMVS_EC_PARAM, result);
	}

	[Fact]
	public void CombinationValue_NonZeroPointerInDescriptor_Rejected()
	{
		GlobalVariableStore store = CreateImageStore();
		List<SevSubValue> values = ImageValues(2, 2, 17301505, new byte[] { 1, 2, 3, 4 });
		byte[] tail = PackCombination(values);
		// 描述块里出现非零指针：跨进程无法解引用，必须拒绝而不是照抄。
		BitConverter.GetBytes(0x1234).CopyTo(tail, SevCombinationValueCodec.PointerOffset);

		int result = store.ModifyVariable(Payload("IMAGE", 4, tail));

		Assert.Equal(ImvsSdkDefine.IMVS_EC_PARAM, result);
	}

	[Fact]
	public void CombinationValue_TruncatedValueSection_Rejected()
	{
		GlobalVariableStore store = CreateImageStore();
		byte[] tail = PackCombination(ImageValues(2, 2, 17301505, new byte[] { 1, 2, 3, 4 }));
		byte[] truncated = tail.Take(tail.Length - 2).ToArray();

		int result = store.ModifyVariable(Payload("IMAGE", 4, truncated));

		Assert.Equal(ImvsSdkDefine.IMVS_EC_PARAM, result);
	}

	[Fact]
	public void SetSubValues_NonCombinationVariable_Rejected()
	{
		GlobalVariableStore store = CreateStore("int", combination: false, subIoInfo: string.Empty);

		int result = store.SetSubValues("%img%", new[]
		{
			new SevSubValue
			{
				Name = "%img%",
				ValueType = SevCombinationValueCodec.ValueTypePointSet,
				Count = 1,
				Value = SevCombinationValueCodec.BuildFramedElements(new[] { new byte[] { 1, 2 } })
			}
		});

		Assert.Equal(ImvsSdkDefine.IMVS_EC_DATA_ERROR, result);
		Assert.False(store.TryGetSubValues("%img%", out _));
	}

	[Fact]
	public void SetSubValues_PointSetLeaf_AcceptedAndReadable()
	{
		// 点集是叶子类型（LeafIOTypeEnum.pointset）：对象值通道里按单个 POINTSET 子值承载，
		// 子值名取变量名本身（libShTool 0x18000a540 的 strcpy_s(local_198,0x100,local_4f0)）。
		GlobalVariableStore store = CreateStore("pointset", combination: false, subIoInfo: string.Empty);
		byte[] buffer = new byte[] { 10, 20, 30, 40, 50, 60, 70, 80 };

		int result = store.SetSubValues("%img%", new[]
		{
			new SevSubValue
			{
				Name = "%img%",
				ValueType = SevCombinationValueCodec.ValueTypePointSet,
				Count = 1,
				Value = SevCombinationValueCodec.BuildFramedElements(new[] { buffer })
			}
		});

		Assert.Equal(0, result);
		Assert.True(store.TryGetSubValues("%img%", out IReadOnlyList<SevSubValue> read));
		Assert.Single(read);
		Assert.True(SevCombinationValueCodec.TryReadFramedElements(read[0].Value, read[0].Count, out List<byte[]> frames));
		Assert.Equal(buffer, frames[0]);
		Assert.DoesNotContain("<Value", store.BuildXml());
	}

	[Fact]
	public void SetSubValues_ValueTypeOutOfRange_Rejected()
	{
		GlobalVariableStore store = CreateImageStore();

		int result = store.SetSubValues("%img%", new[]
		{
			new SevSubValue { Name = "Image", ValueType = 9, Count = 1, Value = new byte[] { 1 } }
		});

		Assert.Equal(ImvsSdkDefine.IMVS_EC_DATA_ERROR, result);
	}

	private static List<SevSubValue> ImageValues(int width, int height, int pixelFormat, byte[] pixels)
	{
		return new List<SevSubValue>
		{
			new SevSubValue
			{
				Name = "Image",
				ValueType = SevCombinationValueCodec.ValueTypeImage,
				Count = 1,
				Value = SevCombinationValueCodec.BuildFramedElements(new[] { pixels })
			},
			new SevSubValue
			{
				Name = "ImageWidth",
				ValueType = SevCombinationValueCodec.ValueTypeInt,
				Count = 1,
				Value = BitConverter.GetBytes(width)
			},
			new SevSubValue
			{
				Name = "ImageHeight",
				ValueType = SevCombinationValueCodec.ValueTypeInt,
				Count = 1,
				Value = BitConverter.GetBytes(height)
			},
			new SevSubValue
			{
				Name = "ImagePixelFormat",
				ValueType = SevCombinationValueCodec.ValueTypeInt,
				Count = 1,
				Value = BitConverter.GetBytes(pixelFormat)
			}
		};
	}

	/// <summary>客户端载荷尾部：描述块（每项 0x130，指针区为 0）+ 值段（逐项 [int32 长度][字节]）。</summary>
	private static byte[] PackCombination(IReadOnlyList<SevSubValue> values)
	{
		return SevCombinationValueCodec.BuildDescriptorBlock(values)
			.Concat(SevCombinationValueCodec.BuildValueSection(values))
			.ToArray();
	}

	private static GlobalVariableStore CreateImageStore()
	{
		return CreateStore(
			"IMAGE",
			combination: true,
			subIoInfo: "<SubIOInfo SubCount=\"4\">"
				+ "<IOItem Name=\"Image\" Type=\"4\" />"
				+ "<IOItem Name=\"ImageWidth\" Type=\"0\" />"
				+ "<IOItem Name=\"ImageHeight\" Type=\"0\" />"
				+ "<IOItem Name=\"ImagePixelFormat\" Type=\"0\" />"
				+ "</SubIOInfo>");
	}

	private static GlobalVariableStore CreateStore(string type, bool combination, string subIoInfo)
	{
		GlobalVariableStore store = new GlobalVariableStore();
		string xml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Root Version=\"V440\">"
			+ "<VarItem Index=\"1\" Name=\"%img%\" Type=\"" + type + "\" CommEnable=\"false\" "
			+ "Combination=\"" + (combination ? "true" : "false") + "\" Remark=\"\" GroupInfo=\"分组0\" Guid=\"\">"
			+ "<Value>old</Value>" + subIoInfo + "</VarItem></Root>";
		Assert.True(store.LoadFromXml(xml));
		return store;
	}

	/// <summary>客户端载荷：0x310 头部 + 尾部；指针字段（0x308）保持 0（跨进程约定）。</summary>
	private static byte[] Payload(string changeValue, int valueNum, byte[] tail)
	{
		byte[] payload = new byte[HeaderSize + (tail?.Length ?? 0)];
		Buffer.BlockCopy(BitConverter.GetBytes((int)VariableManager.MODIFYACTION.VAR_VALUE), 0, payload, 0x00, sizeof(int));
		WriteFixed(payload, 0x04, "%img%", 256);
		WriteFixed(payload, 0x204, changeValue, 256);
		Buffer.BlockCopy(BitConverter.GetBytes(valueNum), 0, payload, 0x304, sizeof(int));
		if (tail != null && tail.Length > 0)
		{
			Buffer.BlockCopy(tail, 0, payload, HeaderSize, tail.Length);
		}
		return payload;
	}

	private static void WriteFixed(byte[] target, int offset, string value, int length)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		int count = Math.Min(bytes.Length, length - 1);
		Buffer.BlockCopy(bytes, 0, target, offset, count);
	}
}
