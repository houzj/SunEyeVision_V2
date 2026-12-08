using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 事件发送值（原厂 <c>SEND_EVENT_VALUE_SINGLE</c> 的托管视图，以及发送缓冲项 <c>0x248</c> 的等价语义）。
/// 证据：<c>GateWayFrame.dll</c> 的
/// <c>FUN_180034130</c>（文本直出拷值，每项 0x248：类型 +0、长度 +4、值 +8）、
/// <c>FUN_180033580</c>（文本组装按输出规则取值）、
/// <c>FUN_18002c850</c>（接收结果转发送值）。
/// </summary>
internal sealed class SevSendValue
{
	/// <summary>参数名（组装模式的「按名字取输入值」用它匹配）。</summary>
	internal string Name = string.Empty;

	/// <summary>原厂字段类型：1 整数、2 浮点、3 字符串、4 字节。</summary>
	internal Def.GW_PF_eFIELD_TYPE Type;

	/// <summary>值的字节长度（仅类型 4 使用；类型 1/2 固定取前 4 字节，类型 3 按文本）。</summary>
	internal int Length;

	/// <summary>值缓冲（类型 1/2 为 4 字节，类型 3 为 UTF-8 文本，类型 4 为原始字节）。</summary>
	internal byte[] Value = Array.Empty<byte>();

	/// <summary>按原厂类型从 512 字节值缓冲里取出有效字节。</summary>
	internal static SevSendValue FromBuffer(string name, Def.GW_PF_eFIELD_TYPE type, int length, byte[] buffer)
	{
		SevSendValue value = new SevSendValue
		{
			Name = name ?? string.Empty,
			Type = type,
			Length = length
		};
		byte[] source = buffer ?? Array.Empty<byte>();
		switch (type)
		{
			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT:
			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT:
				value.Length = 4;
				value.Value = new byte[4];
				Array.Copy(source, value.Value, Math.Min(4, source.Length));
				break;

			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING:
				value.Length = TextLength(source);
				value.Value = new byte[value.Length];
				Array.Copy(source, value.Value, value.Length);
				break;

			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE:
				int byteCount = Math.Min(Math.Max(length, 0), source.Length);
				value.Length = byteCount;
				value.Value = new byte[byteCount];
				Array.Copy(source, value.Value, byteCount);
				break;

			default:
				value.Value = Array.Empty<byte>();
				break;
		}
		return value;
	}

	/// <summary>原厂字符串读取按 NUL 结尾（<c>strlen</c>），没有 NUL 时取满整个缓冲。</summary>
	internal static int TextLength(byte[] buffer)
	{
		if (buffer == null)
		{
			return 0;
		}
		int length = Array.IndexOf(buffer, (byte)0);
		return length < 0 ? buffer.Length : length;
	}
}

/// <summary>
/// 多值批量写的数据组装（原厂设备模块虚表 <c>+0x48</c> 的文本口径）。
///
/// 证据：<c>ModuleProxy\x64\Module\TcpClientModule\TcpClientModule.dll</c>
/// <c>FUN_180003c30@0x180003c30</c> 与 <c>SerialModule.dll</c> <c>FUN_1800065d0@0x1800065d0</c>
/// （同一实现：4400 个伪代码单元 / 184 条指令 / 42 个基本块）：
/// <list type="bullet">
/// <item>入参 <c>(模块, 分隔符, 值数组, 项数)</c>，值项步长 <c>0x248</c>，类型 +0、长度 +4、值 +8。</item>
/// <item>类型 1 → <c>"%d%s"</c>、类型 2 → <c>"%f%s"</c>、类型 3 → <c>"%s%s"</c>；
/// 类型 4 先 <c>memcpy</c> 长度字节再追加分隔符（分隔符为空则不追加）。</item>
/// <item>每项先格式化到 <c>0x240</c> 缓冲，累计到 <c>8192</c> 字节的总缓冲，最后交传输层一次发送。</item>
/// <item>模块通信对象为空、未连接或项数 &lt; 1 时返回 <c>0xE0000105</c>。</item>
/// </list>
/// 本侧把格式化部分独立出来便于单测；发送仍由驱动执行。
/// </summary>
internal static class SevGatewayBatchText
{
	/// <summary>原厂总缓冲上限 <c>0x2000</c>。</summary>
	internal const int MaxPayloadLength = 0x2000;

	/// <summary>原厂单值临时缓冲 <c>0x240</c>（格式化串上限 0x200/0x240）。</summary>
	internal const int MaxItemLength = 0x240;

	/// <summary>
	/// 按原厂类型格式拼接整批发送内容。任一项类型不在 1..4 或超出单值/总缓冲上限时返回 false，
	/// 不静默截断（原厂该函数也只在 8192 内有效）。
	/// </summary>
	internal static bool TryCompose(IReadOnlyList<SevSendValue> values, string separator, out byte[] payload, out string error)
	{
		payload = null;
		error = null;
		if (values == null || values.Count < 1)
		{
			error = "批量写的值列表为空（原厂返回 0xE0000105）";
			return false;
		}

		byte[] separatorBytes = string.IsNullOrEmpty(separator) ? Array.Empty<byte>() : Encoding.UTF8.GetBytes(separator);
		List<byte> buffer = new List<byte>(values.Count * 16);
		for (int i = 0; i < values.Count; i++)
		{
			SevSendValue value = values[i];
			byte[] item = FormatItem(value, out error);
			if (item == null)
			{
				return false;
			}
			if (item.Length > MaxItemLength)
			{
				error = $"第 {i + 1} 项（{value.Name}）格式化后 {item.Length} 字节，超过原厂单值缓冲 {MaxItemLength}";
				return false;
			}
			if (buffer.Count + item.Length + separatorBytes.Length > MaxPayloadLength)
			{
				error = $"批量写累计超过原厂 {MaxPayloadLength} 字节缓冲（第 {i + 1} 项起无法放入）";
				return false;
			}
			buffer.AddRange(item);
			// 原厂每项都是 "%x%s"：分隔符跟在每一项后面（含最后一项）。
			if (separatorBytes.Length > 0)
			{
				buffer.AddRange(separatorBytes);
			}
		}

		payload = buffer.ToArray();
		return true;
	}

	/// <summary>单值格式化（原厂 <c>sprintf_s("%d%s"/"%f%s"/"%s%s")</c> 与类型 4 的 memcpy）。</summary>
	private static byte[] FormatItem(SevSendValue value, out string error)
	{
		error = null;
		if (value == null)
		{
			error = "批量写遇到空值项";
			return null;
		}
		switch (value.Type)
		{
			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT:
				if (value.Value == null || value.Value.Length < 4)
				{
					error = $"整数值 [{value.Name}] 不足 4 字节";
					return null;
				}
				return Encoding.UTF8.GetBytes(
					BitConverter.ToInt32(value.Value, 0).ToString(CultureInfo.InvariantCulture));

			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT:
				if (value.Value == null || value.Value.Length < 4)
				{
					error = $"浮点值 [{value.Name}] 不足 4 字节";
					return null;
				}
				// C 的 %f 固定 6 位小数、不用指数形式。
				return Encoding.UTF8.GetBytes(
					BitConverter.ToSingle(value.Value, 0).ToString("F6", CultureInfo.InvariantCulture));

			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING:
				byte[] text = value.Value ?? Array.Empty<byte>();
				int length = SevSendValue.TextLength(text);
				byte[] textBytes = new byte[length];
				Array.Copy(text, textBytes, length);
				return textBytes;

			case Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE:
				byte[] raw = value.Value ?? Array.Empty<byte>();
				int byteCount = Math.Min(Math.Max(value.Length, 0), raw.Length);
				byte[] rawBytes = new byte[byteCount];
				Array.Copy(raw, rawBytes, byteCount);
				return rawBytes;

			default:
				error = $"值 [{value.Name}] 的类型 {(int)value.Type} 不在 1/2/3/4 内";
				return null;
		}
	}
}
