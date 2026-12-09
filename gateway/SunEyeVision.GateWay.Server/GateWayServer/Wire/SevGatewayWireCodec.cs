using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;

using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// <see cref="GatewaySdkDefine"/> 的定长结构体 ↔ 行式 JSON 的编解码。
/// <para>
/// 两端（界面进程的客户端、服务端进程的引擎）共用同一批结构体声明，因此这里按字段反射统一处理，
/// 避免为 13 个结构体各写一份复制代码；数值字段按整数、枚举按底层整数、定长字节数组按
/// <c>{"s":"文本"}</c>（UTF-8 可打印时）或 <c>{"b64":"..."}</c>（二进制时）表达，
/// 解码时按 <see cref="MarshalAsAttribute"/> 的 <c>SizeConst</c> 还原成定长数组，
/// 保证 <see cref="Marshal.StructureToPtr"/> 能原样落回非托管缓冲区。
/// </para>
/// <para>
/// 变量长容器（<c>PARAM_VALUE_INFO_LIST</c> 的 128 项参数表、<c>EVENT_ID</c> 的 990 项事件号）
/// 单独用语义化形状表达（<c>{"n":2,"items":[...]}</c>），否则每条命令都要带上上百个空槽。
/// </para>
/// </summary>
internal static class SevGatewayWireCodec
{
	#region 单结构体

	/// <summary>结构体 → JSON 对象。</summary>
	internal static JsonObject ToNode(object value)
	{
		if (value == null)
		{
			return new JsonObject();
		}
		Type type = value.GetType();
		JsonObject node = new JsonObject();
		foreach (FieldInfo field in PublicFields(type))
		{
			object fieldValue = field.GetValue(value);
			node[field.Name] = ToValue(field.FieldType, fieldValue, field);
		}
		return node;
	}

	/// <summary>JSON 对象 → 结构体（字段缺失按 0/空补齐，定长数组按声明长度分配）。</summary>
	internal static object FromNode(Type type, JsonObject node)
	{
		object boxed = Activator.CreateInstance(type);
		if (node == null)
		{
			return InitFixedArrays(boxed, type);
		}
		foreach (FieldInfo field in PublicFields(type))
		{
			if (!node.TryGetPropertyValue(field.Name, out JsonNode fieldNode))
			{
				continue;
			}
			field.SetValue(boxed, FromValue(field.FieldType, fieldNode, field));
		}
		return InitFixedArrays(boxed, type);
	}

	/// <summary>泛型版 <see cref="FromNode"/>（返回值已拆箱）。</summary>
	internal static T FromNode<T>(JsonObject node) where T : struct
	{
		return (T)FromNode(typeof(T), node);
	}

	/// <summary>定长字节数组字段的声明长度；非定长返回 0。</summary>
	internal static int FixedSizeOf(FieldInfo field)
	{
		object[] attributes = field.GetCustomAttributes(typeof(MarshalAsAttribute), false);
		return attributes.Length > 0 ? ((MarshalAsAttribute)attributes[0]).SizeConst : 0;
	}

	#endregion

	#region 结构体数组

	/// <summary>结构体数组 → JSON 数组（按实际长度，不携带空槽）。</summary>
	internal static JsonArray ToArrayNode(Array values)
	{
		JsonArray array = new JsonArray();
		if (values == null)
		{
			return array;
		}
		foreach (object item in values)
		{
			array.Add(ToNode(item));
		}
		return array;
	}

	/// <summary>JSON 数组 → 结构体数组；元素类型不符时抛 <see cref="FormatException"/>。</summary>
	internal static Array FromArrayNode(Type elementType, JsonArray node)
	{
		int count = node?.Count ?? 0;
		Array values = Array.CreateInstance(elementType, count);
		for (int i = 0; i < count; i++)
		{
			if (node[i] is not JsonObject item)
			{
				throw new FormatException($"数组第 {i} 项不是 JSON 对象（{elementType.Name}）");
			}
			values.SetValue(FromNode(elementType, item), i);
		}
		return values;
	}

	/// <summary>泛型版：JSON 数组 → <typeparamref name="T"/> 数组。</summary>
	internal static T[] FromArrayNode<T>(JsonArray node) where T : struct
	{
		return (T[])FromArrayNode(typeof(T), node);
	}

	#endregion

	#region 参数表与事件号（语义化形状）

	/// <summary>参数表 → <c>{"n":条数,"items":[{"name":...,"value":...}]}</c>。</summary>
	internal static JsonObject ToParamList(GatewaySdkDefine.PARAM_VALUE_INFO_LIST list)
	{
		JsonObject node = new JsonObject();
		JsonArray items = new JsonArray();
		int count = list.stModuleParam == null
			? 0
			: Math.Min(list.nParamNum, list.stModuleParam.Length);
		for (int i = 0; i < count; i++)
		{
			GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO item = list.stModuleParam[i];
			items.Add(new JsonObject
			{
				["name"] = SevGatewayRuntime.FixedString(item.strParamName),
				["value"] = SevGatewayRuntime.FixedString(item.strParamValue)
			});
		}
		node["n"] = count;
		node["items"] = items;
		return node;
	}

	/// <summary>参数表 ← JSON；定长数组按声明长度分配后逐项填值。</summary>
	internal static GatewaySdkDefine.PARAM_VALUE_INFO_LIST FromParamList(JsonObject node)
	{
		GatewaySdkDefine.PARAM_VALUE_INFO_LIST list = default;
		list.stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128];
		list.nReserved = new byte[128];
		JsonArray items = SevGatewayWire.GetArray(node, "items");
		int count = items?.Count ?? 0;
		if (count > 128)
		{
			throw new FormatException($"参数条数 {count} 超过上限 128");
		}
		for (int i = 0; i < 128; i++)
		{
			GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO item = default;
			item.strParamName = new byte[128];
			item.strParamValue = new byte[512];
			item.nReserved = new byte[128];
			if (i < count && items[i] is JsonObject source)
			{
				CopyFixed(SevGatewayWire.GetString(source, "name"), item.strParamName);
				CopyFixed(SevGatewayWire.GetString(source, "value"), item.strParamValue);
			}
			list.stModuleParam[i] = item;
		}
		list.nParamNum = count;
		return list;
	}

	/// <summary>事件号表 → <c>{"n":条数,"ids":[...]}</c>。</summary>
	internal static JsonObject ToEventIdList(GatewaySdkDefine.EVENT_ID list)
	{
		JsonObject node = new JsonObject();
		JsonArray ids = new JsonArray();
		int count = list.EventID == null ? 0 : Math.Min((int)list.nParamNum, list.EventID.Length);
		for (int i = 0; i < count; i++)
		{
			ids.Add(list.EventID[i]);
		}
		node["n"] = count;
		node["ids"] = ids;
		return node;
	}

	/// <summary>事件号表 ← JSON；<c>EventID</c> 定长 990。</summary>
	internal static GatewaySdkDefine.EVENT_ID FromEventIdList(JsonObject node)
	{
		GatewaySdkDefine.EVENT_ID list = default;
		list.EventID = new int[990];
		list.nReserved = new byte[64];
		JsonArray ids = SevGatewayWire.GetArray(node, "ids");
		int count = Math.Min(ids?.Count ?? 0, 990);
		for (int i = 0; i < count; i++)
		{
			if (SevGatewayWire.TryConvertToInt(ids[i], out int id))
			{
				list.EventID[i] = id;
			}
		}
		list.nParamNum = (uint)count;
		return list;
	}

	#endregion

	#region 字段值编解码

	private static IEnumerable<FieldInfo> PublicFields(Type type)
	{
		// 只处理公开实例字段：定长结构体的布局全部由这些字段决定。
		foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.Instance))
		{
			yield return field;
		}
	}

	private static JsonNode ToValue(Type type, object value, FieldInfo field)
	{
		if (type == typeof(string))
		{
			return JsonValue.Create((string)value);
		}
		if (type == typeof(byte[]))
		{
			return BytesToNode((byte[])value);
		}
		if (type.IsEnum)
		{
			return JsonValue.Create(Convert.ToInt32(value, CultureInfo.InvariantCulture));
		}
		if (type == typeof(bool))
		{
			return JsonValue.Create((bool)value);
		}
		if (type == typeof(int) || type == typeof(uint) || type == typeof(short) || type == typeof(ushort)
			|| type == typeof(long) || type == typeof(ulong) || type == typeof(byte) || type == typeof(sbyte))
		{
			return JsonValue.Create(Convert.ToInt64(value, CultureInfo.InvariantCulture));
		}
		if (type == typeof(float) || type == typeof(double))
		{
			return JsonValue.Create(Convert.ToDouble(value, CultureInfo.InvariantCulture));
		}
		if (type.IsValueType)
		{
			return ToNode(value);
		}
		throw new NotSupportedException($"结构体字段 {field.DeclaringType?.Name}.{field.Name} 的类型 {type.Name} 不支持 JSON 编码");
	}

	private static object FromValue(Type type, JsonNode node, FieldInfo field)
	{
		if (type == typeof(string))
		{
			return node == null ? null : SevGatewayWire.GetText(node);
		}
		if (type == typeof(byte[]))
		{
			int size = FixedSizeOf(field);
			if (size <= 0)
			{
				throw new NotSupportedException($"字节数组字段 {field.DeclaringType?.Name}.{field.Name} 缺少 SizeConst");
			}
			byte[] buffer = new byte[size];
			byte[] payload = BytesFromNode(node as JsonObject);
			Array.Copy(payload, buffer, Math.Min(payload.Length, size));
			return buffer;
		}
		if (type.IsEnum)
		{
			return Enum.ToObject(type, SevGatewayWire.TryConvertToInt(node, out int raw) ? raw : 0);
		}
		if (type == typeof(bool))
		{
			return SevGatewayWire.GetBoolNode(node);
		}
		if (type == typeof(int) || type == typeof(uint) || type == typeof(short) || type == typeof(ushort)
			|| type == typeof(long) || type == typeof(ulong) || type == typeof(byte) || type == typeof(sbyte))
		{
			long raw = SevGatewayWire.TryConvertToInt(node, out int narrow) ? narrow : 0L;
			return Convert.ChangeType(raw, type, CultureInfo.InvariantCulture);
		}
		if (type == typeof(float) || type == typeof(double))
		{
			double raw = 0;
			if (node is JsonValue scalar)
			{
				if (!scalar.TryGetValue(out raw) && scalar.TryGetValue(out string text))
				{
					double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out raw);
				}
			}
			return Convert.ChangeType(raw, type, CultureInfo.InvariantCulture);
		}
		if (type.IsValueType)
		{
			return FromNode(type, node as JsonObject);
		}
		throw new NotSupportedException($"结构体字段 {field.DeclaringType?.Name}.{field.Name} 的类型 {type.Name} 不支持 JSON 解码");
	}

	private static JsonNode BytesToNode(byte[] value)
	{
		if (value == null || value.Length == 0)
		{
			return new JsonObject { ["s"] = string.Empty };
		}
		int length = value.Length;
		while (length > 0 && value[length - 1] == 0)
		{
			length--;
		}
		byte[] trimmed = new byte[length];
		Array.Copy(value, trimmed, length);
		string text = Encoding.UTF8.GetString(trimmed);
		if (IsPrintableUtf8(trimmed, text))
		{
			return new JsonObject { ["s"] = text };
		}
		return new JsonObject { ["b64"] = Convert.ToBase64String(trimmed) };
	}

	private static byte[] BytesFromNode(JsonObject node)
	{
		if (node == null)
		{
			return Array.Empty<byte>();
		}
		string base64 = SevGatewayWire.GetString(node, "b64");
		if (!string.IsNullOrEmpty(base64))
		{
			try
			{
				return Convert.FromBase64String(base64);
			}
			catch (FormatException ex)
			{
				throw new FormatException("b64 字段不是合法 Base64：" + ex.Message);
			}
		}
		string text = SevGatewayWire.GetString(node, "s");
		return string.IsNullOrEmpty(text) ? Array.Empty<byte>() : Encoding.UTF8.GetBytes(text);
	}

	/// <summary>UTF-8 往返一致且不含控制字符（除 \t \r \n）才算「可读文本」，否则走 Base64。</summary>
	private static bool IsPrintableUtf8(byte[] bytes, string text)
	{
		byte[] roundtrip = Encoding.UTF8.GetBytes(text);
		if (roundtrip.Length != bytes.Length)
		{
			return false;
		}
		for (int i = 0; i < bytes.Length; i++)
		{
			if (roundtrip[i] != bytes[i])
			{
				return false;
			}
		}
		foreach (char ch in text)
		{
			if (ch < 0x20 && ch != '\t' && ch != '\r' && ch != '\n')
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>把文本写入定长字节数组（不足补 0，超长按声明的有效长度截断，与原件 <c>GetBytes_UTF8</c> 同口径）。</summary>
	internal static void CopyFixed(string text, byte[] buffer)
	{
		if (buffer == null)
		{
			return;
		}
		Array.Clear(buffer, 0, buffer.Length);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		Array.Copy(bytes, 0, buffer, 0, Math.Min(bytes.Length, buffer.Length));
	}

	/// <summary>把缺失的定长数组字段补成声明长度的零数组（保证 StructureToPtr 可用）。</summary>
	private static object InitFixedArrays(object boxed, Type type)
	{
		foreach (FieldInfo field in PublicFields(type))
		{
			if (field.FieldType != typeof(byte[]))
			{
				continue;
			}
			if (field.GetValue(boxed) == null)
			{
				int size = FixedSizeOf(field);
				if (size > 0)
				{
					field.SetValue(boxed, new byte[size]);
				}
			}
		}
		return boxed;
	}

	#endregion

	#region 非托管缓冲区

	/// <summary>结构体数组写入调用方分配的缓冲区，返回写入条数（与原厂「按 arraySize 截断」同口径）。</summary>
	internal static int WriteArrayToBuffer(Array values, int elementSize, IntPtr buffer, int arraySize)
	{
		if (values == null || buffer == IntPtr.Zero || arraySize <= 0)
		{
			return 0;
		}
		int count = Math.Min(values.Length, arraySize);
		for (int i = 0; i < count; i++)
		{
			Marshal.StructureToPtr(values.GetValue(i), IntPtr.Add(buffer, i * elementSize), false);
		}
		return count;
	}

	/// <summary>从非托管缓冲区读结构体数组。</summary>
	internal static Array ReadArrayFromBuffer(Type elementType, IntPtr buffer, int count)
	{
		Array values = Array.CreateInstance(elementType, Math.Max(count, 0));
		if (buffer == IntPtr.Zero || count <= 0)
		{
			return values;
		}
		int elementSize = Marshal.SizeOf(elementType);
		for (int i = 0; i < count; i++)
		{
			values.SetValue(Marshal.PtrToStructure(IntPtr.Add(buffer, i * elementSize), elementType), i);
		}
		return values;
	}

	/// <summary>把单个结构体放进临时非托管缓冲区并执行调用（缓冲区用完即释放）。</summary>
	internal static int WithStruct<T>(T value, Func<IntPtr, int> call)
	{
		int size = Marshal.SizeOf(typeof(T));
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(value, buffer, false);
			return call(buffer);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	#endregion
}
