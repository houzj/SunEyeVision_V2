using System;
using System.Globalization;
using System.Text;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// OPC UA 值的字节编码。
/// <para>
/// 编码口径与接收事件/结果回显的解码一致（<see cref="SevRecvEventProcessor"/> 的字节读取按大端解释）：
/// Bool 1 字节 0/1、Int16/UInt16 2 字节大端、Int32/UInt32 4 字节大端、Float 4 字节大端、
/// Double 8 字节大端、String 为 UTF-8 无终止符、ByteString 原样输出。
/// </para>
/// <para>
/// 这不是原厂对标实现：原厂通信网关不支持 OPC UA，本模块属新增能力，
/// 编码约定按「与现有事件解码口径一致」自行定义，见
/// docs/01-方案设计/2026/12/08/OPCUA客户端接入方案-20261208-132234.html。
/// </para>
/// </summary>
internal static class SevOpcUaValueCodec
{
	// ValueType 枚举（与 OpcUaModuleAddressParam.xml / AlgorithmTab 一致）
	internal const int TypeBool = 1;
	internal const int TypeInt16 = 2;
	internal const int TypeUInt16 = 3;
	internal const int TypeInt32 = 4;
	internal const int TypeUInt32 = 5;
	internal const int TypeFloat = 6;
	internal const int TypeDouble = 7;
	internal const int TypeString = 8;
	internal const int TypeByteString = 9;

	/// <summary>定长类型的单元素字节数；变长类型（字符串/字节串）返回 0。</summary>
	internal static int GetElementSize(int valueType)
	{
		switch (valueType)
		{
			case TypeBool:
				return 1;
			case TypeInt16:
			case TypeUInt16:
				return 2;
			case TypeInt32:
			case TypeUInt32:
			case TypeFloat:
				return 4;
			case TypeDouble:
				return 8;
			default:
				return 0;
		}
	}

	/// <summary>
	/// 把 UA 值按配置类型编码为字节。
	/// <paramref name="arrayLength"/> 大于 1 时，值必须可枚举且元素数不少于该长度（定长类型）。
	/// 类型不匹配、元素不足、数值越界都返回失败并给出原因，不做静默转换或补零。
	/// </summary>
	internal static bool TryEncode(object value, int valueType, int arrayLength,
		out byte[] bytes, out string error)
	{
		bytes = null;
		error = null;
		if (arrayLength <= 0)
		{
			error = $"ArrayLength={arrayLength} 非法（需 ≥1）";
			return false;
		}
		if (value == null)
		{
			error = "节点值为 null";
			return false;
		}
		if (arrayLength > 1)
		{
			return TryEncodeArray(value, valueType, arrayLength, out bytes, out error);
		}
		return TryEncodeSingle(value, valueType, out bytes, out error);
	}

	private static bool TryEncodeArray(object value, int valueType, int arrayLength,
		out byte[] bytes, out string error)
	{
		bytes = null;
		error = null;
		if (!(value is Array array))
		{
			error = $"配置为 {arrayLength} 个元素，但节点值不是数组（实际 {value.GetType().Name}）";
			return false;
		}
		if (array.Length < arrayLength)
		{
			error = $"配置为 {arrayLength} 个元素，但节点只有 {array.Length} 个";
			return false;
		}
		byte[][] items = new byte[arrayLength][];
		for (int i = 0; i < arrayLength; i++)
		{
			if (!TryEncodeSingle(array.GetValue(i), valueType, out items[i], out error))
			{
				error = $"第 {i} 个元素：{error}";
				return false;
			}
		}
		int total = 0;
		foreach (byte[] item in items)
		{
			total += item.Length;
		}
		bytes = new byte[total];
		int offset = 0;
		foreach (byte[] item in items)
		{
			Array.Copy(item, 0, bytes, offset, item.Length);
			offset += item.Length;
		}
		return true;
	}

	private static bool TryEncodeSingle(object value, int valueType, out byte[] bytes, out string error)
	{
		bytes = null;
		error = null;
		try
		{
			switch (valueType)
			{
				case TypeBool:
				{
					if (!(value is bool flag))
					{
						error = $"期望 Bool，实际 {value.GetType().Name}";
						return false;
					}
					bytes = new[] { flag ? (byte)1 : (byte)0 };
					return true;
				}

				case TypeInt16:
				{
					short number = Convert.ToInt16(value, CultureInfo.InvariantCulture);
					bytes = new[] { (byte)(number >> 8), (byte)number };
					return true;
				}

				case TypeUInt16:
				{
					ushort number = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
					bytes = new[] { (byte)(number >> 8), (byte)number };
					return true;
				}

				case TypeInt32:
					bytes = BigEndian(Convert.ToInt32(value, CultureInfo.InvariantCulture));
					return true;

				case TypeUInt32:
					bytes = BigEndian((int)Convert.ToUInt32(value, CultureInfo.InvariantCulture));
					return true;

				case TypeFloat:
					bytes = BigEndian(BitConverter.SingleToInt32Bits(Convert.ToSingle(value, CultureInfo.InvariantCulture)));
					return true;

				case TypeDouble:
				{
					long bits = BitConverter.DoubleToInt64Bits(Convert.ToDouble(value, CultureInfo.InvariantCulture));
					bytes = new byte[8];
					for (int i = 0; i < 8; i++)
					{
						bytes[i] = (byte)(bits >> (56 - i * 8));
					}
					return true;
				}

				case TypeString:
					bytes = Encoding.UTF8.GetBytes(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty);
					return true;

				case TypeByteString:
				{
					if (value is byte[] raw)
					{
						bytes = raw;
						return true;
					}
					error = $"期望 ByteString，实际 {value.GetType().Name}";
					return false;
				}

				default:
					error = $"未支持的 ValueType={valueType}";
					return false;
			}
		}
		catch (Exception ex)
		{
			error = $"类型转换失败（{valueType} ← {value.GetType().Name}）：{ex.Message}";
			return false;
		}
	}

	private static byte[] BigEndian(int value)
	{
		return new[] { (byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value };
	}
}
