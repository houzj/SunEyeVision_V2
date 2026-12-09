using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// 组合变量子值（运行期值，不落盘）。
///
/// 证据（原厂 <c>GlobalVariableModule.dll</c>，sha256 <c>e2997c67…</c>，
/// 本仓反编译树 <c>docs/07-工具逆向/native/GlobalVariableModule/functions</c>）：
/// <list type="bullet">
/// <item><c>0x18001c5a0.c:515,560-575</c> 读参数 <c>VarSubIO-&lt;名&gt;</c>：
///   校验 <c>IMVS_VARIABLE.bCombination</c>（偏移 0x448）非 0、<c>stVarValue.pIoValue</c>（0x470）非空，
///   然后按 <c>nValueNum</c>（0x450）<c>* 0x130</c> 字节整段拷贝子值数组。</item>
/// <item><c>0x18001f8c0.c:2112-2156</c> 写值（<c>ModifyVar</c> action 3 / <c>VAR_TYPE</c>）：
///   按 <c>nValueNum * 0x130</c> 分配子值数组，<c>memcpy</c> 调用方指针内容，置 <c>bCombination=1</c>、
///   <c>nValueNum</c>。<c>nValueNum==0</c> 时清空并置 <c>bCombination=0</c>。</item>
/// <item><c>0x18001c5a0.c:615-617</c> <c>VarIOValue-/VarSubValue-</c> 返回 <c>0x38</c>（56）字节值结构。</item>
/// </list>
/// 单个子值项 0x130 字节：Name[256] @0x00、类型 @0x100、数量 @0x104、三个值指针 @0x108/0x110/0x118、
/// 保留 16 字节 @0x120。类型号与 <c>IO_VALUE_TYPE</c> 同值（int/float/string/byte/image/pointset = 0..5）。
/// </summary>
public sealed class SevSubValue
{
	/// <summary>子值名（原厂 <c>chszValueName</c>，偏移 0x00，UTF-8，最长 255 字节）。</summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>子值类型号（0 int / 1 float / 2 string / 3 byte / 4 image / 5 pointset）。</summary>
	public int ValueType { get; set; }

	/// <summary>元素个数（原厂 <c>nValueNum</c>，偏移 0x104）；byte/image/pointset 按字节数记录。</summary>
	public int Count { get; set; }

	/// <summary>
	/// 值本体：int/float 为 4 字节元素的连续缓冲（长度 = 数量 × 4）；
	/// string/byte/image/pointset 为逐元素帧 <c>[int32 字节数][字节]</c>（数量即帧数），
	/// 单元素时也是「4 字节长度 + 本体」，不用「裸字节」冒充。
	/// </summary>
	public byte[] Value { get; set; } = Array.Empty<byte>();
}

/// <summary>变量声明的子项形状（名字 + 类型），用于校验脚本写入是否与声明一致。</summary>
public sealed class SevSubValueShape
{
	public SevSubValueShape(string name, int valueType)
	{
		Name = name ?? string.Empty;
		ValueType = valueType;
	}

	public string Name { get; }

	public int ValueType { get; }
}

/// <summary>
/// 组合变量子值的跨进程编解码与校验。
///
/// 原厂在同一进程内把 <c>IMVS_SUB_VALUE[]</c>（每项 0x130）整段 <c>memcpy</c> 进模块
/// （<c>0x18001f8c0.c:2140-2156</c>），子值里的三个值指针指向调用方缓冲，跨进程不可解引用。
/// 本产品沿用「载荷尾部携带数据本体」的既有约定（字符串值见
/// <c>VariableManager.PackModifyPayload</c> / <c>SevGlobalVariableModule.SetStringValuesFromTail</c>）：
/// <list type="number">
/// <item>描述块：<c>count * 0x130</c> 字节，与模块内布局逐字节一致，三个值指针与保留区必须全 0；</item>
/// <item>值段：逐子项 <c>[int32 字节数][字节]</c>，按描述块顺序排列，必须恰好覆盖整个值段。</item>
/// </list>
/// 这样服务端能按已证实的 0x130 布局解析名字/类型/数量，并按值段重建自己的缓冲，
/// 不会再把「个数」当字节数、也不是放弃值只留描述。
/// </summary>
public static class SevCombinationValueCodec
{
	/// <summary>单个子值项长度（原厂 <c>0x130</c>，证据见 <see cref="SevSubValue"/> 注释）。</summary>
	public const int SubValueSize = 0x130;

	public const int NameOffset = 0x00;

	public const int NameLength = 0x100;

	public const int ValueTypeOffset = 0x100;

	public const int CountOffset = 0x104;

	/// <summary>值指针区起点（pIntValue/pFloatValue/pByteValue 三个指针，共 24 字节，其后 16 字节保留）。</summary>
	public const int PointerOffset = 0x108;

	public const int PointerAreaLength = SubValueSize - PointerOffset;

	public const int ValueTypeInt = 0;

	public const int ValueTypeFloat = 1;

	public const int ValueTypeString = 2;

	public const int ValueTypeByte = 3;

	public const int ValueTypeImage = 4;

	public const int ValueTypePointSet = 5;

	/// <summary>类型号是否为已证实支持的子值类型（0..5）。</summary>
	public static bool IsKnownValueType(int valueType)
	{
		return valueType >= ValueTypeInt && valueType <= ValueTypePointSet;
	}

	/// <summary>int/float 子值的元素字节数；其他类型按原始字节计数，返回 0 表示不做元素宽度校验。</summary>
	public static int GetElementSize(int valueType)
	{
		return valueType == ValueTypeInt || valueType == ValueTypeFloat ? sizeof(int) : 0;
	}

	/// <summary>
	/// 解析描述块 + 值段。失败返回 false 并给出原厂错误码（参数/数据错误），不截断、不猜。
	/// </summary>
	public static bool TryParse(byte[] descriptorBlock, byte[] valueSection, int count, out List<SevSubValue> values, out int errorCode)
	{
		values = null;
		errorCode = 0;
		if (count < 0 || descriptorBlock == null || descriptorBlock.Length != count * SubValueSize)
		{
			errorCode = ImvsSdkDefine.IMVS_EC_PARAM;
			return false;
		}
		values = new List<SevSubValue>(count);
		int offset = 0;
		for (int i = 0; i < count; i++)
		{
			int item = i * SubValueSize;
			string name = ReadFixedString(descriptorBlock, item + NameOffset, NameLength);
			if (string.IsNullOrEmpty(name))
			{
				errorCode = ImvsSdkDefine.IMVS_EC_PARAM;
				return false;
			}
			int valueType = BitConverter.ToInt32(descriptorBlock, item + ValueTypeOffset);
			int valueCount = BitConverter.ToInt32(descriptorBlock, item + CountOffset);
			if (!IsKnownValueType(valueType) || valueCount < 0)
			{
				errorCode = ImvsSdkDefine.IMVS_EC_PARAM;
				return false;
			}
			for (int b = 0; b < PointerAreaLength; b++)
			{
				if (descriptorBlock[item + PointerOffset + b] != 0)
				{
					// 指针本身就是进程内地址，跨进程携带没有意义；出现非零说明调用方没按约定清零。
					errorCode = ImvsSdkDefine.IMVS_EC_PARAM;
					return false;
				}
			}
			values.Add(new SevSubValue
			{
				Name = name,
				ValueType = valueType,
				Count = valueCount
			});
		}
		if (valueSection == null || valueSection.Length == 0)
		{
			// 允许「只声明子项、不带值」（原厂 VAR_TYPE 分支，0x18001f8c0.c:2112-2156）。
			return true;
		}
		offset = 0;
		foreach (SevSubValue value in values)
		{
			if (offset + sizeof(int) > valueSection.Length)
			{
				errorCode = ImvsSdkDefine.IMVS_EC_PARAM;
				return false;
			}
			int length = BitConverter.ToInt32(valueSection, offset);
			offset += sizeof(int);
			if (length < 0 || offset + length > valueSection.Length)
			{
				errorCode = ImvsSdkDefine.IMVS_EC_PARAM;
				return false;
			}
			value.Value = new byte[length];
			Buffer.BlockCopy(valueSection, offset, value.Value, 0, length);
			offset += length;
			if (!TryValidateValueLength(value, out errorCode))
			{
				return false;
			}
		}
		if (offset != valueSection.Length)
		{
			errorCode = ImvsSdkDefine.IMVS_EC_PARAM;
			return false;
		}
		return true;
	}

	/// <summary>
	/// 校验单个子值的值长度与类型一致：int/float 必须是「数量 × 4」的连续元素；
	/// 其余类型必须是「数量」个 <c>[int32 长度][字节]</c> 帧，且恰好用完。
	/// 任何不一致都按参数错误拒绝——这正是替代「按个数拷字节」的判据。
	/// </summary>
	public static bool TryValidateValueLength(SevSubValue value, out int errorCode)
	{
		errorCode = 0;
		byte[] bytes = value.Value ?? Array.Empty<byte>();
		int elementSize = GetElementSize(value.ValueType);
		if (elementSize > 0)
		{
			if (value.Count == 0 ? bytes.Length != 0 : bytes.Length != value.Count * elementSize)
			{
				errorCode = ImvsSdkDefine.IMVS_EC_PARAM;
				return false;
			}
			return true;
		}
		if (!TryReadFramedElements(bytes, value.Count, out _))
		{
			errorCode = ImvsSdkDefine.IMVS_EC_PARAM;
			return false;
		}
		return true;
	}

	/// <summary>解析逐元素帧 <c>[int32 长度][字节]</c>（string/byte/image/pointset 的值本体）。</summary>
	public static bool TryReadFramedElements(byte[] blob, int count, out List<byte[]> elements)
	{
		elements = new List<byte[]>(Math.Max(0, count));
		if (count < 0 || blob == null)
		{
			return false;
		}
		int offset = 0;
		for (int i = 0; i < count; i++)
		{
			if (offset + sizeof(int) > blob.Length)
			{
				return false;
			}
			int length = BitConverter.ToInt32(blob, offset);
			offset += sizeof(int);
			if (length < 0 || offset + length > blob.Length)
			{
				return false;
			}
			byte[] element = new byte[length];
			Buffer.BlockCopy(blob, offset, element, 0, length);
			elements.Add(element);
			offset += length;
		}
		return offset == blob.Length;
	}

	/// <summary>把若干元素编成帧 <c>[int32 长度][字节]</c>。</summary>
	public static byte[] BuildFramedElements(IReadOnlyList<byte[]> elements)
	{
		if (elements == null)
		{
			throw new ArgumentNullException(nameof(elements));
		}
		List<byte> buffer = new List<byte>();
		foreach (byte[] element in elements)
		{
			byte[] bytes = element ?? Array.Empty<byte>();
			buffer.AddRange(BitConverter.GetBytes(bytes.Length));
			buffer.AddRange(bytes);
		}
		return buffer.ToArray();
	}

	/// <summary>把子值列表编成描述块（三个值指针与保留区置 0）。</summary>
	public static byte[] BuildDescriptorBlock(IReadOnlyList<SevSubValue> values)
	{
		if (values == null)
		{
			throw new ArgumentNullException(nameof(values));
		}
		byte[] block = new byte[values.Count * SubValueSize];
		for (int i = 0; i < values.Count; i++)
		{
			SevSubValue value = values[i];
			int item = i * SubValueSize;
			byte[] name = Encoding.UTF8.GetBytes(value.Name ?? string.Empty);
			if (name.Length >= NameLength)
			{
				throw new ArgumentException($"子值名过长：{value.Name}", nameof(values));
			}
			Buffer.BlockCopy(name, 0, block, item + NameOffset, name.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(value.ValueType), 0, block, item + ValueTypeOffset, sizeof(int));
			Buffer.BlockCopy(BitConverter.GetBytes(value.Count), 0, block, item + CountOffset, sizeof(int));
		}
		return block;
	}

	/// <summary>把子值列表编成值段（逐项 <c>[int32 字节数][字节]</c>）。</summary>
	public static byte[] BuildValueSection(IReadOnlyList<SevSubValue> values)
	{
		if (values == null)
		{
			throw new ArgumentNullException(nameof(values));
		}
		List<byte> buffer = new List<byte>();
		foreach (SevSubValue value in values)
		{
			byte[] bytes = value.Value ?? Array.Empty<byte>();
			buffer.AddRange(BitConverter.GetBytes(bytes.Length));
			buffer.AddRange(bytes);
		}
		return buffer.ToArray();
	}

	/// <summary>
	/// 校验子值与变量声明的子项一致：数量相同、每个名字都能在声明里找到且类型相同。
	/// 声明为空（方案里还没写过子项定义）时接受，由第一次写入确定形状。
	/// </summary>
	public static bool TryValidate(IReadOnlyList<SevSubValue> values, IReadOnlyList<SevSubValueShape> declared, out int errorCode)
	{
		errorCode = 0;
		if (values == null)
		{
			errorCode = ImvsSdkDefine.IMVS_EC_PARAM;
			return false;
		}
		if (declared == null || declared.Count == 0)
		{
			return true;
		}
		if (values.Count != declared.Count)
		{
			errorCode = ImvsSdkDefine.IMVS_EC_DATA_ERROR;
			return false;
		}
		foreach (SevSubValue value in values)
		{
			bool matched = false;
			foreach (SevSubValueShape shape in declared)
			{
				if (!string.Equals(shape.Name, value.Name, StringComparison.Ordinal))
				{
					continue;
				}
				matched = true;
				if (shape.ValueType != value.ValueType)
				{
					errorCode = ImvsSdkDefine.IMVS_EC_DATA_ERROR;
					return false;
				}
				break;
			}
			if (!matched)
			{
				errorCode = ImvsSdkDefine.IMVS_EC_DATA_ERROR;
				return false;
			}
		}
		return true;
	}

	/// <summary>按声明形状补齐缺失子值（不伪造值，只有声明没有值时给空字节）。</summary>
	public static List<SevSubValue> AlignToShape(IReadOnlyList<SevSubValue> values, IReadOnlyList<SevSubValueShape> declared)
	{
		List<SevSubValue> result = new List<SevSubValue>();
		if (declared == null || declared.Count == 0)
		{
			if (values != null)
			{
				result.AddRange(values);
			}
			return result;
		}
		foreach (SevSubValueShape shape in declared)
		{
			SevSubValue found = null;
			if (values != null)
			{
				foreach (SevSubValue value in values)
				{
					if (string.Equals(value.Name, shape.Name, StringComparison.Ordinal))
					{
						found = value;
						break;
					}
				}
			}
			result.Add(found ?? new SevSubValue
			{
				Name = shape.Name,
				ValueType = shape.ValueType,
				Count = 0,
				Value = Array.Empty<byte>()
			});
		}
		return result;
	}

	/// <summary>把子值文本化（仅用于日志与诊断，不作为值通道）。</summary>
	public static string Describe(IReadOnlyList<SevSubValue> values)
	{
		if (values == null)
		{
			return "<null>";
		}
		StringBuilder builder = new StringBuilder();
		foreach (SevSubValue value in values)
		{
			if (builder.Length > 0)
			{
				builder.Append("; ");
			}
			builder.Append(value.Name)
				.Append(':')
				.Append(value.ValueType.ToString(CultureInfo.InvariantCulture))
				.Append('#')
				.Append(value.Count.ToString(CultureInfo.InvariantCulture))
				.Append('/')
				.Append((value.Value ?? Array.Empty<byte>()).Length.ToString(CultureInfo.InvariantCulture))
				.Append('B');
		}
		return builder.ToString();
	}

	private static string ReadFixedString(byte[] buffer, int offset, int length)
	{
		int end = offset;
		int limit = offset + length;
		while (end < limit && buffer[end] != 0)
		{
			end++;
		}
		return Encoding.UTF8.GetString(buffer, offset, end - offset);
	}
}

/// <summary>
/// 组合变量值的运行期读写入口（变量表本体的组合值通道）。
///
/// 原厂脚本经 <c>Shell_GetObjectValueForModuleParams / Shell_SetObjectValueForModuleParams</c>
/// 直接读写模块内存里的 <c>IMVS_SUB_VALUE[]</c>（<c>libShTool.pyd</c> 0x18000a540 构造
/// 0x310 修改块与子值数组）；本产品脚本与模块对象同进程，按同一份子值结构直读直写，
/// 不经过带指针的参数块（跨进程指针无效，见 <c>GlobalVariableStore.BuildVariableBuffer</c> 注释）。
/// </summary>
public interface ISevCombinationVariableSink
{
	/// <summary>读变量当前组合子值；变量不存在或没有运行期值返回 false（不伪造空值）。</summary>
	bool TryReadSubValues(string name, out IReadOnlyList<SevSubValue> values);

	/// <summary>写变量组合子值；名字/类型/数量与声明不符时返回原厂错误码，不部分写入。</summary>
	int WriteSubValues(string name, IReadOnlyList<SevSubValue> values);

	/// <summary>
	/// 读变量声明的子项形状（名字 + 类型，来自 V440VarData 的 <c>SubIOInfo/IOItem</c>，
	/// 原厂写出见 <c>0x180030470.c:254-272</c>）。没有声明返回空列表。
	/// </summary>
	bool TryGetSubValueShape(string name, out IReadOnlyList<SevSubValueShape> shape);
}
