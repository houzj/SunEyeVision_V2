using System;
using System.Globalization;
using System.Text;

namespace SunEyeVision.GateWay.CommonLib;

/// <summary>
/// OPC UA 值的字节编解码（编码供服务端驱动、解码供界面显示）。
/// <para>
/// 放在公共库是为了让数据面（<c>SunEyeVision.GateWay.Server</c>）与界面数据层
/// （<c>SunEyeVision.GateWay.FrameworkData</c>）共用同一套口径，避免两处各写一份导致
/// 「读出来的值」与「界面显示的值」不一致。
/// </para>
/// <para>
/// 口径：Bool 1 字节 0/1、Int16/UInt16 2 字节大端、Int32/UInt32/Float 4 字节大端、
/// Double 8 字节大端、String 为 UTF-8、ByteString 原样。
/// 新增能力，非原厂对标：原厂通信网关不支持 OPC UA。
/// </para>
/// </summary>
public static class SevOpcUaValueCodec
{
	// ValueType 枚举（与 OpcUaModuleAddressParam.xml / AlgorithmTab 一致）
	public const int TypeBool = 1;
	public const int TypeInt16 = 2;
	public const int TypeUInt16 = 3;
	public const int TypeInt32 = 4;
	public const int TypeUInt32 = 5;
	public const int TypeFloat = 6;
	public const int TypeDouble = 7;
	public const int TypeString = 8;
	public const int TypeByteString = 9;

	/// <summary>定长类型的单元素字节数；变长类型（字符串/字节串）返回 0。</summary>
	public static int GetElementSize(int valueType)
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
	public static bool TryEncode(object value, int valueType, int arrayLength,
		out byte[] bytes, out string error)
	{
		bytes = null;
		error = null;
		if (arrayLength == 0)
		{
			error = "ArrayLength=0 非法（需 ≥1，或 -1 表示数组长度未知）";
			return false;
		}
		if (arrayLength < 0)
		{
			// 长度未知的数组（服务器未给 ArrayDimensions）：按值的实际元素数编码。
			if (!(value is Array arrayValue))
			{
				error = "节点配置为数组，但返回值不是数组";
				return false;
			}
			if (arrayValue.Length == 0)
			{
				error = "节点返回空数组";
				return false;
			}
			return TryEncodeArray(value, valueType, arrayValue.Length, out bytes, out error);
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

	/// <summary>
	/// 把驱动读回的字节按配置类型格式化为界面可读文本（数组用逗号分隔）。
	/// 字节数不足或类型未知时返回十六进制原串并给出说明，不抛异常（显示层不应因格式问题中断）。
	/// </summary>
	public static string FormatForDisplay(byte[] bytes, int valueType, int arrayLength)
	{
		if (bytes == null || bytes.Length == 0)
		{
			return string.Empty;
		}
		int elementSize = GetElementSize(valueType);
		if (elementSize <= 0)
		{
			// 字符串 / 字节串等变长类型
			if (valueType == TypeString)
			{
				return Encoding.UTF8.GetString(bytes).TrimEnd('\0');
			}
			return ToHex(bytes);
		}
		int count = bytes.Length / elementSize;
		if (count == 0)
		{
			return ToHex(bytes);
		}
		StringBuilder builder = new StringBuilder();
		for (int i = 0; i < count; i++)
		{
			if (i > 0)
			{
				builder.Append(", ");
			}
			builder.Append(FormatOne(bytes, i * elementSize, valueType));
		}
		return builder.ToString();
	}

	private static string FormatOne(byte[] bytes, int offset, int valueType)
	{
		switch (valueType)
		{
			case TypeBool:
				return bytes[offset] != 0 ? "True" : "False";

			case TypeInt16:
				return ((short)((bytes[offset] << 8) | bytes[offset + 1])).ToString(CultureInfo.InvariantCulture);

			case TypeUInt16:
				return ((ushort)((bytes[offset] << 8) | bytes[offset + 1])).ToString(CultureInfo.InvariantCulture);

			case TypeInt32:
				return (((bytes[offset] << 24) | (bytes[offset + 1] << 16) | (bytes[offset + 2] << 8) | bytes[offset + 3]))
					.ToString(CultureInfo.InvariantCulture);

			case TypeUInt32:
				return ((uint)((bytes[offset] << 24) | (bytes[offset + 1] << 16) | (bytes[offset + 2] << 8) | bytes[offset + 3]))
					.ToString(CultureInfo.InvariantCulture);

			case TypeFloat:
			{
				byte[] bigEndian = { bytes[offset], bytes[offset + 1], bytes[offset + 2], bytes[offset + 3] };
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(bigEndian);
				}
				return BitConverter.ToSingle(bigEndian, 0).ToString("G9", CultureInfo.InvariantCulture);
			}

			case TypeDouble:
			{
				long bits = 0;
				for (int i = 0; i < 8; i++)
				{
					bits = (bits << 8) | bytes[offset + i];
				}
				return BitConverter.Int64BitsToDouble(bits).ToString("G17", CultureInfo.InvariantCulture);
			}

			default:
				return bytes[offset].ToString("X2", CultureInfo.InvariantCulture);
		}
	}

	/// <summary>
	/// 把界面输入的文本按数据类型解析为 CLR 值（供写节点时构造 UA Variant）。
	/// <paramref name="arrayLength"/> 大于 1 时按逗号分隔解析为同类型数组；
	/// 解析失败给出具体原因，不做静默强转（写错值比写不进去更危险）。
	/// </summary>
	public static bool TryParseValue(string text, int valueType, int arrayLength, out object value, out string error)
	{
		value = null;
		error = null;
		if (text == null)
		{
			error = "输入值为空";
			return false;
		}
		try
		{
			// arrayLength：>1 定长数组；<0 数组但长度未知（服务器未给 ArrayDimensions），
			// 此时按输入的元素个数解析，不强制等于某个固定值。
			if (arrayLength != 1)
			{
				string[] parts = text.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (parts.Length == 0)
				{
					error = "数组输入为空";
					return false;
				}
				if (arrayLength > 1 && parts.Length != arrayLength)
				{
					error = $"配置为 {arrayLength} 个元素，实际输入 {parts.Length} 个（用逗号分隔）";
					return false;
				}
				return TryParseArray(parts, valueType, out value, out error);
			}
			return TryParseScalar(text.Trim(), valueType, out value, out error);
		}
		catch (Exception ex)
		{
			error = $"解析失败：{ex.Message}";
			return false;
		}
	}

	private static bool TryParseArray(string[] parts, int valueType, out object value, out string error)
	{
		value = null;
		error = null;
		switch (valueType)
		{
			case TypeBool:
			{
				bool[] result = new bool[parts.Length];
				for (int i = 0; i < parts.Length; i++)
				{
					if (!TryParseScalar(parts[i], valueType, out object item, out error))
					{
						return false;
					}
					result[i] = (bool)item;
				}
				value = result;
				return true;
			}
			case TypeInt16:
			{
				short[] result = new short[parts.Length];
				for (int i = 0; i < parts.Length; i++)
				{
					if (!TryParseScalar(parts[i], valueType, out object item, out error))
					{
						return false;
					}
					result[i] = (short)item;
				}
				value = result;
				return true;
			}
			case TypeUInt16:
			{
				ushort[] result = new ushort[parts.Length];
				for (int i = 0; i < parts.Length; i++)
				{
					if (!TryParseScalar(parts[i], valueType, out object item, out error))
					{
						return false;
					}
					result[i] = (ushort)item;
				}
				value = result;
				return true;
			}
			case TypeInt32:
			{
				int[] result = new int[parts.Length];
				for (int i = 0; i < parts.Length; i++)
				{
					if (!TryParseScalar(parts[i], valueType, out object item, out error))
					{
						return false;
					}
					result[i] = (int)item;
				}
				value = result;
				return true;
			}
			case TypeUInt32:
			{
				uint[] result = new uint[parts.Length];
				for (int i = 0; i < parts.Length; i++)
				{
					if (!TryParseScalar(parts[i], valueType, out object item, out error))
					{
						return false;
					}
					result[i] = (uint)item;
				}
				value = result;
				return true;
			}
			case TypeFloat:
			{
				float[] result = new float[parts.Length];
				for (int i = 0; i < parts.Length; i++)
				{
					if (!TryParseScalar(parts[i], valueType, out object item, out error))
					{
						return false;
					}
					result[i] = (float)item;
				}
				value = result;
				return true;
			}
			case TypeDouble:
			{
				double[] result = new double[parts.Length];
				for (int i = 0; i < parts.Length; i++)
				{
					if (!TryParseScalar(parts[i], valueType, out object item, out error))
					{
						return false;
					}
					result[i] = (double)item;
				}
				value = result;
				return true;
			}
			case TypeString:
				value = parts;
				return true;

			default:
				error = $"ValueType={valueType} 不支持数组写入";
				return false;
		}
	}

	private static bool TryParseScalar(string text, int valueType, out object value, out string error)
	{
		value = null;
		error = null;
		switch (valueType)
		{
			case TypeBool:
				if (bool.TryParse(text, out bool flag))
				{
					value = flag;
					return true;
				}
				if (text == "1" || text == "0")
				{
					value = text == "1";
					return true;
				}
				error = $"Bool 只接受 true/false/1/0，实际 [{text}]";
				return false;

			case TypeInt16:
				if (short.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out short i16))
				{
					value = i16;
					return true;
				}
				error = $"Int16 解析失败：[{text}]";
				return false;

			case TypeUInt16:
				if (ushort.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out ushort u16))
				{
					value = u16;
					return true;
				}
				error = $"UInt16 解析失败：[{text}]";
				return false;

			case TypeInt32:
				if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i32))
				{
					value = i32;
					return true;
				}
				error = $"Int32 解析失败：[{text}]";
				return false;

			case TypeUInt32:
				if (uint.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint u32))
				{
					value = u32;
					return true;
				}
				error = $"UInt32 解析失败：[{text}]";
				return false;

			case TypeFloat:
				if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float f32))
				{
					value = f32;
					return true;
				}
				error = $"Float 解析失败：[{text}]";
				return false;

			case TypeDouble:
				if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double f64))
				{
					value = f64;
					return true;
				}
				error = $"Double 解析失败：[{text}]";
				return false;

			case TypeString:
				value = text;
				return true;

			case TypeByteString:
			{
				string hex = text.Replace(" ", string.Empty).Replace("-", string.Empty);
				if (hex.Length % 2 != 0)
				{
					error = $"ByteString 需要偶数个十六进制字符，实际 [{text}]";
					return false;
				}
				byte[] bytes = new byte[hex.Length / 2];
				for (int i = 0; i < bytes.Length; i++)
				{
					bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
				}
				value = bytes;
				return true;
			}

			default:
				error = $"未支持的 ValueType={valueType}";
				return false;
		}
	}

	public static string ToHex(byte[] bytes)
	{
		if (bytes == null || bytes.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder builder = new StringBuilder(bytes.Length * 3);
		for (int i = 0; i < bytes.Length; i++)
		{
			if (i > 0)
			{
				builder.Append(' ');
			}
			builder.Append(bytes[i].ToString("X2", CultureInfo.InvariantCulture));
		}
		return builder.ToString();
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
