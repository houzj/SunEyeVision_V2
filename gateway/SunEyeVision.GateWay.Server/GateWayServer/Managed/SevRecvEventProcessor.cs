using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 接收事件规则匹配。逐项对照原厂 <c>GateWayFrame.dll</c>：
/// <list type="bullet">
/// <item><c>CRecvEventMgr::DoRecvDataWork@0x18002a850</c>：按 事件→模块/地址 绑定匹配，
/// 命中后按 处理方式/事件类型 分派，结果经 <c>CCallbackMgr::ReportRecvEventResult</c> 上报，
/// 事件开启回发时按回发分隔符回写设备。</item>
/// <item><c>CRecvEventMgr::HandleInputByBytes@0x18002bda0</c>：字节规则，起止下标 + 字节序 + 比较，
/// 逻辑与/或由事件参数 <c>Logic</c> 决定（与=全部命中、或=任一命中）。</item>
/// <item><c>FUN_18002b200@0x18002b200</c>：文本规则，数据末尾不是分隔符时先补一个再切分；
/// 解析模式只取值不比较，组装模式逐条比较且全部命中才通过（<c>iVar7 != nNum</c> 即整条丢弃）。</item>
/// <item><c>FUN_18002c260@0x18002c260</c>：解析模式输出，按输入规则名字/类型直出结果。</item>
/// <item><c>FUN_18002c3a0@0x18002c3a0</c>：组装模式输出，按输出规则的数据源取值
/// （1=常量、2=引用输入参数、其它=不输出）。</item>
/// </list>
/// 比较虚表（2026-12-09 补取证，同一 <c>GateWayFrame.dll</c>，sha256 <c>317e638d…</c>）：
/// <list type="bullet">
/// <item><c>RuleDataInt</c> vftable <c>0x18006b448</c>：槽 2 区间比较 <c>FUN_18002cea0</c>、
/// 槽 4 上穿 <c>FUN_18002cee0</c>（上次≠1 且本次=1）、槽 5 下穿 <c>FUN_18002cf30</c>、
/// 槽 6 变化 <c>FUN_18002cf80</c>（本次=限值且与上次不同）。</item>
/// <item><c>RuleDataFloat</c> vftable <c>0x18006b400</c>：槽 4/5 均为 <c>FUN_180001110</c>
/// （<c>return 0</c>，即恒通过且不写历史）；槽 6 变化 <c>FUN_18002d100</c> 用 1e-06 容差。</item>
/// <item><c>RuleDataBytes</c> vftable <c>0x18006b490</c>：槽 4/5 同为 <c>FUN_180001110</c>；
/// 槽 6 变化 <c>FUN_18002ccd0</c>（先按槽 2 判定命中限值，再与上次长度/字节比较）。</item>
/// </list>
/// 未迁移项：脚本型事件的发送执行（<c>CSendEventNode::HandleOutputByPython@0x180033a30</c> 的
/// <c>handleMessage(list)</c> 与写设备 <c>vtable+0x40/+0x48</c>）与事件回发（<c>FUN_18002c850</c>），
/// 遇到时显式记录，不按推断执行。接收侧脚本（<c>HandleType=2</c>）已按 <c>FUN_18002f260</c> 口径接入
/// <see cref="SevEventScriptHost"/>。
/// </summary>
internal static class SevRecvEventProcessor
{
	/// <summary>事件参数视图，字段名即 <c>GW_SetRecvInfo</c> 写入的参数键。</summary>
	internal sealed class Context
	{
		internal int EventId;
		internal string EventName;
		internal int EventType;
		internal int HandleType;
		internal string Separator = ";";
		internal int CompareSize;
		internal int ModuleId = -1;
		internal int AddressId = -1;
		internal bool ReplyDevice;
		internal string ReplySeparator = ";";
		internal bool AsciiToHex;
		internal bool LogicOr;

		/// <summary>脚本型事件（<c>HandleType=2</c>）的脚本路径，原厂参数名 <c>SrciptPath</c>。</summary>
		internal string ScriptPath;

		/// <summary>已加载的脚本模块；null 表示未配置或加载失败。</summary>
		internal SevEventScriptModule Script;

		/// <summary>沿比较历史（键 <c>规则序号#参数名</c>），由运行时按事件持有；null 表示未提供。</summary>
		internal Dictionary<string, double> EdgeHistory;

		/// <summary>
		/// 字符串/字节的「变化」比较历史（键同上，值为上次原文）。
		/// 原厂 <c>RuleDataBytes::</c> 槽 6（<c>FUN_18002ccd0</c>）用定长缓冲保存上次长度与字节；
		/// 托管侧按原文保存，字节按十六进制文本比较（与 <c>IsInside</c> 的字节口径一致）。
		/// </summary>
		internal Dictionary<string, string> RawHistory;
	}

	/// <summary>单条规则命中后的取值中间表示。</summary>
	private sealed class FieldValue
	{
		internal string Name;
		internal GatewaySdkDefine.GW_PF_eFIELD_TYPE Type;
		internal int IntValue;
		internal float FloatValue;
		internal string StringValue;
		internal byte[] ByteValue;
	}

	/// <summary>
	/// 按事件规则匹配一次收到的数据。返回 <c>false</c> 表示不产生回调
	/// （未命中、参数不完整或存在未迁移能力），<paramref name="reason"/> 给出可判定原因。
	/// </summary>
	internal static bool TryProcess(Context context,
		Array inputRules, Array outputRules, Array inputBytes,
		byte[] data, int length,
		out GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason)
	{
		results = null;
		reason = null;
		if (context == null || data == null || length <= 0)
		{
			reason = "事件参数或数据为空";
			return false;
		}
		if (context.HandleType == 2)
		{
			// 原厂 CRecvEventMgr::DoRecvDataWork 的事件类型 2 分支直接调 FUN_18002f260，
			// 不做 CompareSize 校验（那是文本/字节规则函数内部的事）。
			return TryProcessScript(context, data, length, out results, out reason);
		}
		// 原厂 FUN_18002b200/18002bda0 入口：CompareSize > 0 时数据长度必须与之相等。
		if (context.CompareSize > 0 && context.CompareSize != length)
		{
			reason = $"比较长度 {context.CompareSize} 与实际数据长度 {length} 不一致";
			return false;
		}
		if (context.HandleType == 1)
		{
			return TryProcessText(context, inputRules, outputRules, data, length, out results, out reason);
		}
		if (context.HandleType == 3)
		{
			return TryProcessBytes(context, inputBytes, outputRules, data, length, out results, out reason);
		}
		reason = $"未支持的处理方式 HandleType={context.HandleType}";
		return false;
	}

	#region 脚本规则

	/// <summary>
	/// 原厂 <c>FUN_18002f260@0x18002f260</c>：脚本型接收事件把原始字节交给 <c>handleMessage</c>，
	/// 返回列表按 <c>getOutputParam</c> 声明的顺序与类型写结果；脚本未加载时按原厂 <c>0xE00000FF</c> 口径拒绝。
	/// </summary>
	private static bool TryProcessScript(Context context, byte[] data, int length,
		out GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason)
	{
		results = null;
		reason = null;
		if (context.Script == null)
		{
			reason = "脚本型接收事件未加载脚本（脚本路径："
				+ (string.IsNullOrEmpty(context.ScriptPath) ? "空" : context.ScriptPath) + "）";
			return false;
		}
		int lengthInData = Math.Min(length, data.Length);
		byte[] payload = new byte[lengthInData];
		Array.Copy(data, payload, lengthInData);
		return context.Script.TryExecute(payload, out results, out reason);
	}

	#endregion

	#region 文本规则

	private static bool TryProcessText(Context context, Array inputRules, Array outputRules,
		byte[] data, int length,
		out GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason)
	{
		results = null;
		reason = null;
		if (!(inputRules is GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE[] rules) || rules.Length == 0)
		{
			reason = "文本接收事件未配置输入规则";
			return false;
		}
		List<string> fields = SplitFields(data, length, context.Separator);
		List<FieldValue> matched = new List<FieldValue>(rules.Length);
		for (int i = 0; i < rules.Length; i++)
		{
			if (i >= fields.Count)
			{
				reason = $"数据字段数 {fields.Count} 少于规则条数 {rules.Length}";
				return false;
			}
			if (!TryConvertTextRule(context, rules[i], fields[i], i, out FieldValue value, out reason))
			{
				return false;
			}
			matched.Add(value);
		}
		// 原厂解析模式（EventType=1）直接按输入规则输出；组装模式（EventType=2）按输出规则取值。
		if (context.EventType == 1)
		{
			results = BuildResults(matched);
			return true;
		}
		if (!TryBuildRuleOutputs(outputRules, matched, out results, out reason))
		{
			return false;
		}
		return true;
	}

	/// <summary>
	/// 原厂 <c>FUN_18002b200</c>：分隔符非空且不长于数据时，末尾不是分隔符则补一个，
	/// 再按分隔符切分（每出现一次得到一个字段，空字段保留）。
	/// </summary>
	private static List<string> SplitFields(byte[] data, int length, string separator)
	{
		List<string> fields = new List<string>();
		byte[] sep = Encoding.UTF8.GetBytes(separator ?? string.Empty);
		if (sep.Length == 0)
		{
			fields.Add(Encoding.UTF8.GetString(data, 0, length));
			return fields;
		}
		List<byte> buffer = new List<byte>(length + sep.Length);
		for (int i = 0; i < length; i++)
		{
			buffer.Add(data[i]);
		}
		if (!EndsWith(buffer, sep))
		{
			buffer.AddRange(sep);
		}
		int start = 0;
		for (int i = 0; i + sep.Length <= buffer.Count; i++)
		{
			bool hit = true;
			for (int k = 0; k < sep.Length; k++)
			{
				if (buffer[i + k] != sep[k])
				{
					hit = false;
					break;
				}
			}
			if (!hit)
			{
				continue;
			}
			fields.Add(Encoding.UTF8.GetString(buffer.GetRange(start, i - start).ToArray()));
			i += sep.Length - 1;
			start = i + 1;
		}
		return fields;
	}

	private static bool EndsWith(List<byte> buffer, byte[] suffix)
	{
		if (buffer.Count < suffix.Length)
		{
			return false;
		}
		int offset = buffer.Count - suffix.Length;
		for (int i = 0; i < suffix.Length; i++)
		{
			if (buffer[offset + i] != suffix[i])
			{
				return false;
			}
		}
		return true;
	}

	private static bool TryConvertTextRule(Context context, GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE rule,
		string text, int ruleIndex, out FieldValue value, out string reason)
	{
		value = new FieldValue
		{
			Name = SevGatewayRuntime.FixedString(rule.byParamName),
			Type = rule.eFieldType
		};
		reason = null;
		switch (rule.eFieldType)
		{
			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT:
				if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue))
				{
					reason = $"[{value.Name}] 不是整数：{text}";
					return false;
				}
				value.IntValue = intValue;
				return MatchesCompare(context, rule.eFieldType, rule.stCompareParam.eCompareType,
					intValue, 0f, null, rule.stCompareParam.uLimitValue, ruleIndex + "#" + value.Name, value.Name, out reason);

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT:
				if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue))
				{
					reason = $"[{value.Name}] 不是数值：{text}";
					return false;
				}
				value.FloatValue = floatValue;
				return MatchesCompare(context, rule.eFieldType, rule.stCompareParam.eCompareType,
					0, floatValue, null, rule.stCompareParam.uLimitValue, ruleIndex + "#" + value.Name, value.Name, out reason);

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING:
			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE:
				value.StringValue = text;
				return MatchesCompare(context, rule.eFieldType, rule.stCompareParam.eCompareType,
					0, 0f, text, rule.stCompareParam.uLimitValue, ruleIndex + "#" + value.Name, value.Name, out reason);

			default:
				reason = $"[{value.Name}] 字段类型无效：{rule.eFieldType}";
				return false;
		}
	}

	#endregion

	#region 字节规则

	private static bool TryProcessBytes(Context context, Array inputBytes, Array outputRules,
		byte[] data, int length,
		out GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason)
	{
		results = null;
		reason = null;
		if (!(inputBytes is GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE[] rules) || rules.Length == 0)
		{
			reason = "字节接收事件未配置输入规则";
			return false;
		}
		byte[] payload = data;
		int payloadLength = length;
		if (context.AsciiToHex)
		{
			// 原厂 FUN_18001e8b0：先把 ASCII 十六进制文本转成字节，长度按一半计算。
			if (!TryParseHex(Encoding.UTF8.GetString(data, 0, length), out payload, out reason))
			{
				return false;
			}
			payloadLength = payload.Length;
		}
		List<FieldValue> matched = new List<FieldValue>(rules.Length);
		int hitCount = 0;
		for (int i = 0; i < rules.Length; i++)
		{
			GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE rule = rules[i];
			string name = SevGatewayRuntime.FixedString(rule.byParamName);
			int start = rule.nStartIndex;
			int end = rule.nEndIndex;
			// 原厂判定：-1 < start <= end <= 数据长度-1，不满足则本条不参与匹配。
			if (start < 0 || start > end || end > payloadLength - 1)
			{
				continue;
			}
			byte[] segment = new byte[end - start + 1];
			Array.Copy(payload, start, segment, 0, segment.Length);
			segment = ApplyByteOrder(segment, rule.eOrderType);
			if (!TryConvertByteRule(context, rule, segment, name, i, out FieldValue value, out reason))
			{
				return false;
			}
			hitCount++;
			matched.Add(value);
			if (context.LogicOr)
			{
				break;
			}
		}
		// 原厂 HandleInputByBytes：与=全部命中、或=任一命中。
		bool allMatched = hitCount == rules.Length;
		bool anyMatched = hitCount > 0;
		if (context.LogicOr ? !anyMatched : !allMatched)
		{
			reason = context.LogicOr
				? "或逻辑下无任何规则命中"
				: $"与逻辑下仅命中 {hitCount}/{rules.Length} 条";
			return false;
		}
		if (!TryBuildRuleOutputs(outputRules, matched, out results, out reason))
		{
			return false;
		}
		return true;
	}

	private static bool TryConvertByteRule(Context context, GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE rule,
		byte[] segment, string name, int ruleIndex, out FieldValue value, out string reason)
	{
		value = new FieldValue
		{
			Name = name,
			Type = rule.eFieldType
		};
		reason = null;
		switch (rule.eFieldType)
		{
			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT:
			{
				if (!TryReadInteger(segment, out int intValue))
				{
					reason = $"[{name}] 字节数不足，无法按整数解析";
					return false;
				}
				value.IntValue = intValue;
				return MatchesCompare(context, rule.eFieldType, rule.stCompareParam.eCompareType,
					intValue, 0f, null, rule.stCompareParam.uLimitValue, ruleIndex + "#" + name, name, out reason);
			}

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT:
			{
				if (segment.Length < 4)
				{
					reason = $"[{name}] 字节数不足，无法按浮点解析";
					return false;
				}
				float floatValue = ReadSingleBigEndian(segment);
				value.FloatValue = floatValue;
				return MatchesCompare(context, rule.eFieldType, rule.stCompareParam.eCompareType,
					0, floatValue, null, rule.stCompareParam.uLimitValue, ruleIndex + "#" + name, name, out reason);
			}

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING:
			{
				string text = Encoding.UTF8.GetString(segment).TrimEnd('\0');
				value.StringValue = text;
				return MatchesCompare(context, rule.eFieldType, rule.stCompareParam.eCompareType,
					0, 0f, text, rule.stCompareParam.uLimitValue, ruleIndex + "#" + name, name, out reason);
			}

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE:
			{
				value.ByteValue = segment;
				string text = ToHex(segment);
				return MatchesCompare(context, rule.eFieldType, rule.stCompareParam.eCompareType,
					0, 0f, text, rule.stCompareParam.uLimitValue, ruleIndex + "#" + name, name, out reason);
			}

			default:
				reason = $"[{name}] 字节规则字段类型无效：{rule.eFieldType}";
				return false;
		}
	}

	/// <summary>
	/// 原厂字节序 <c>GW_ORDER_TYPE</c>：ABCD=1、BADC=2、DCBA=3、CDAB=4（界面枚举同名同值，
	/// 见 <c>ReceiveByteParamObject.OrderTypes</c>）。按 2 字节一字处理，奇数长度末字节保持原位。
	/// </summary>
	private static byte[] ApplyByteOrder(byte[] segment, GatewaySdkDefine.GW_ORDER_TYPE order)
	{
		switch (order)
		{
			case GatewaySdkDefine.GW_ORDER_TYPE.ORDER_TYPE_BADC:
			{
				byte[] result = (byte[])segment.Clone();
				for (int i = 0; i + 1 < result.Length; i += 2)
				{
					(result[i], result[i + 1]) = (result[i + 1], result[i]);
				}
				return result;
			}

			case GatewaySdkDefine.GW_ORDER_TYPE.ORDER_TYPE_DCBA:
			{
				byte[] result = (byte[])segment.Clone();
				Array.Reverse(result);
				return result;
			}

			case GatewaySdkDefine.GW_ORDER_TYPE.ORDER_TYPE_CDAB:
			{
				int words = segment.Length / 2;
				byte[] result = (byte[])segment.Clone();
				for (int i = 0; i < words; i++)
				{
					int source = (words - 1 - i) * 2;
					result[i * 2] = segment[source];
					result[i * 2 + 1] = segment[source + 1];
				}
				return result;
			}

			default:
				return segment;
		}
	}

	/// <summary>字节序已归一为 ABCD（高字节在前），按大端解释 4 字节浮点。</summary>
	private static float ReadSingleBigEndian(byte[] segment)
	{
		byte[] bigEndian = { segment[0], segment[1], segment[2], segment[3] };
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bigEndian);
		}
		return BitConverter.ToSingle(bigEndian, 0);
	}

	private static bool TryReadInteger(byte[] segment, out int value)	{
		value = 0;
		if (segment.Length >= 4)
		{
			// 字节序已在 ApplyByteOrder 归一为 ABCD，取值按大端解释（高字节在前）。
			value = (segment[0] << 24) | (segment[1] << 16) | (segment[2] << 8) | segment[3];
			return true;
		}
		if (segment.Length == 2)
		{
			value = (segment[0] << 8) | segment[1];
			return true;
		}
		if (segment.Length == 1)
		{
			value = segment[0];
			return true;
		}
		return false;
	}

	private static bool TryParseHex(string text, out byte[] bytes, out string reason)
	{
		bytes = null;
		reason = null;
		StringBuilder digits = new StringBuilder(text.Length);
		foreach (char c in text)
		{
			if (Uri.IsHexDigit(c))
			{
				digits.Append(c);
			}
			else if (char.IsWhiteSpace(c) || c == '-' || c == ',')
			{
				continue;
			}
			else
			{
				reason = $"ASCII 转十六进制失败：出现非法字符 '{c}'";
				return false;
			}
		}
		if (digits.Length == 0 || digits.Length % 2 != 0)
		{
			reason = $"ASCII 转十六进制失败：有效字符数 {digits.Length} 不是偶数";
			return false;
		}
		bytes = new byte[digits.Length / 2];
		for (int i = 0; i < bytes.Length; i++)
		{
			bytes[i] = Convert.ToByte(digits.ToString(i * 2, 2), 16);
		}
		return true;
	}

	#endregion

	#region 比较

	private static bool MatchesCompare(Context context, GatewaySdkDefine.GW_PF_eFIELD_TYPE fieldType,
		GatewaySdkDefine.GW_PF_eCOMPARE_TYPE compareType,
		int intValue, float floatValue, string stringValue, byte[] limits,
		string stateKey, string name, out string reason)
	{
		reason = null;
		// 原厂解析模式（EventType=1）不比较，只取值。
		if (context.EventType == 1)
		{
			return true;
		}
		switch (compareType)
		{
			case GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_INVALID:
			case GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NO_COMPARE:
			case GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_RANGE:
				// 原厂对 RANGE 与「无比较」同等放行；界面文本/字节规则只暴露前三种与上下穿/变化。
				return true;

			case GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_EQUAL:
			case GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NOEQUAL:
			{
				bool inside = IsInside(fieldType, intValue, floatValue, stringValue, limits, name, out reason);
				if (reason != null)
				{
					return false;
				}
				bool passed = compareType == GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_EQUAL ? inside : !inside;
				if (!passed)
				{
					reason = $"[{name}] 未通过{(compareType == GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_EQUAL ? "等于" : "不等于")}比较";
				}
				return passed;
			}

			case GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_UP:
			case GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_DOWN:
			{
				if (fieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT)
				{
					return TryEdgeCompare(context, compareType, fieldType, intValue, floatValue, limits,
						stateKey, name, out reason);
				}
				// 原厂 RuleDataFloat / RuleDataBytes 的槽 4/5 是同一个空实现
				// （<c>FUN_180001110</c>：<c>return 0</c>），也就是浮点/字符串/字节的上穿、下穿
				// 不参与判定、恒通过，且不写历史。
				return true;
			}

			case GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_CHANGE:
			{
				if (fieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT
					|| fieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT)
				{
					return TryEdgeCompare(context, compareType, fieldType, intValue, floatValue, limits,
						stateKey, name, out reason);
				}
				return TryRawChange(context, fieldType, stringValue, limits, stateKey, name, out reason);
			}

			default:
				reason = $"[{name}] 未知比较类型：{compareType}";
				return false;
		}
	}

	/// <summary>
	/// 沿比较，逐项对照原厂 <c>RuleDataInt</c> 虚表槽 4/5/6（<c>GateWayFrame.dll</c>）：
	/// <list type="bullet">
	/// <item>上穿 <c>FUN_18002cee0</c>：上次值 ≠ 1 且本次 == 1；</item>
	/// <item>下穿 <c>FUN_18002cf30</c>：上次值 == 1 且本次 ≠ 1；</item>
	/// <item>变化 <c>FUN_18002cf80</c>：本次 ≠ 上次 且本次 == 规则下限值（<c>uLimitValue</c> 前 4 字节）。</item>
	/// </list>
	/// 三者在初始化标志（原厂对象 +0x204）为 0 时先把当前值写入历史，因此首次采样只记历史、不触发。
	/// </summary>
	private static bool TryEdgeCompare(Context context, GatewaySdkDefine.GW_PF_eCOMPARE_TYPE compareType,
		GatewaySdkDefine.GW_PF_eFIELD_TYPE fieldType, int intValue, float floatValue, byte[] limits,
		string stateKey, string name, out string reason)
	{
		reason = null;
		if (context.EdgeHistory == null)
		{
			reason = $"[{name}] 沿比较缺少历史容器";
			return false;
		}
		double current = fieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT ? intValue : floatValue;
		bool hasPrevious = context.EdgeHistory.TryGetValue(stateKey, out double previous);
		if (!hasPrevious)
		{
			context.EdgeHistory[stateKey] = current;
			reason = $"[{name}] 首次采样，只记录历史不触发沿比较";
			return false;
		}
		context.EdgeHistory[stateKey] = current;
		switch (compareType)
		{
			case GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_UP:
				if (previous != 1 && current == 1)
				{
					return true;
				}
				reason = $"[{name}] 上穿未发生（上次 {previous}，本次 {current}）";
				return false;

			case GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_DOWN:
				if (previous == 1 && current != 1)
				{
					return true;
				}
				reason = $"[{name}] 下穿未发生（上次 {previous}，本次 {current}）";
				return false;

			default:
			{
				// 原厂槽 6：整数用精确相等（FUN_18002cf80），浮点用 1e-06 容差
				// （FUN_18002d100：|本次-限值| < 1e-06 且 |本次-上次| > 1e-06）。
				double target;
				bool atTarget;
				bool changed;
				if (fieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT)
				{
					target = BitConverter.ToInt32(limits, 0);
					atTarget = current == target;
					changed = current != previous;
				}
				else
				{
					target = BitConverter.ToSingle(limits, 0);
					atTarget = Math.Abs(current - target) < 1e-06;
					changed = Math.Abs(current - previous) > 1e-06;
				}
				if (atTarget && changed)
				{
					return true;
				}
				reason = $"[{name}] 未变为目标值 {target}（上次 {previous}，本次 {current}）";
				return false;
			}
		}
	}

	/// <summary>
	/// 字符串/字节的「变化」比较，逐行对照原厂 <c>RuleDataBytes</c> 槽 6（<c>FUN_18002ccd0</c>）：
	/// 先调槽 2 的等于判定（当前值命中限值），再与上次值比较，长度或任一字不同才算「变化」；
	/// 首次采样只记历史、不触发。
	/// </summary>
	private static bool TryRawChange(Context context, GatewaySdkDefine.GW_PF_eFIELD_TYPE fieldType,
		string current, byte[] limits, string stateKey, string name, out string reason)
	{
		reason = null;
		string raw = current ?? string.Empty;
		if (context.RawHistory == null)
		{
			reason = $"[{name}] 变化比较缺少历史容器";
			return false;
		}
		bool hasPrevious = context.RawHistory.TryGetValue(stateKey, out string previous);
		if (!hasPrevious)
		{
			context.RawHistory[stateKey] = raw;
			reason = $"[{name}] 首次采样，只记录历史不触发变化比较";
			return false;
		}
		bool equalsLimit = IsInside(fieldType, 0, 0f, raw, limits, name, out reason);
		context.RawHistory[stateKey] = raw;
		if (reason != null)
		{
			return false;
		}
		bool changed = !string.Equals(raw, previous ?? string.Empty, StringComparison.Ordinal);
		if (equalsLimit && changed)
		{
			return true;
		}
		reason = $"[{name}] 未变为目标值（上次 {previous}，本次 {raw}）";
		return false;
	}

	private static bool IsInside(GatewaySdkDefine.GW_PF_eFIELD_TYPE fieldType,		int intValue, float floatValue, string stringValue, byte[] limits,
		string name, out string reason)
	{
		reason = null;
		switch (fieldType)
		{
			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT:
			{
				int min = BitConverter.ToInt32(limits, 0);
				int max = BitConverter.ToInt32(limits, 4);
				return intValue >= min && intValue <= max;
			}

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT:
			{
				float min = BitConverter.ToSingle(limits, 0);
				float max = BitConverter.ToSingle(limits, 4);
				return floatValue >= min && floatValue <= max;
			}

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING:
			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE:
			{
				string limit = SevGatewayRuntime.FixedString(limits);
				return string.Equals(stringValue ?? string.Empty, limit, StringComparison.Ordinal);
			}

			default:
				reason = $"[{name}] 无法比较的字段类型：{fieldType}";
				return false;
		}
	}

	#endregion

	#region 输出

	/// <summary>
	/// 原厂 <c>FUN_18002c3a0</c>：按输出规则生成结果。
	/// 数据源 2（引用输入参数）取命中值；1（常量）按字段类型转换字面值；0（无效）不输出。
	/// </summary>
	private static bool TryBuildRuleOutputs(Array outputRules, List<FieldValue> matched,
		out GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason)
	{
		results = null;
		reason = null;
		if (!(outputRules is GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[] rules) || rules.Length == 0)
		{
			reason = "接收事件未配置输出规则";
			return false;
		}
		List<GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE> list =
			new List<GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE>(rules.Length);
		for (int i = 0; i < rules.Length; i++)
		{
			GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE rule = rules[i];
			string name = SevGatewayRuntime.FixedString(rule.byParamName);
			string literal = SevGatewayRuntime.FixedString(rule.pOutputValue);
			FieldValue source = null;
			if (rule.eDataSource == GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB)
			{
				source = matched.Find(x => string.Equals(x.Name, literal, StringComparison.Ordinal));
				if (source == null)
				{
					reason = $"输出参数 [{name}] 引用的输入参数 [{literal}] 未命中";
					return false;
				}
			}
			else if (rule.eDataSource == GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_INPUT)
			{
				source = BuildLiteral(rule.eFieldType, literal, name, out reason);
				if (source == null)
				{
					return false;
				}
			}
			else
			{
				// 数据源无效：原厂不写该条输出。
				continue;
			}
			source.Name = name;
			source.Type = rule.eFieldType;
			list.Add(ToResult(source));
		}
		results = list.ToArray();
		return true;
	}

	private static FieldValue BuildLiteral(GatewaySdkDefine.GW_PF_eFIELD_TYPE type, string literal,
		string name, out string reason)
	{
		reason = null;
		FieldValue value = new FieldValue { Name = name, Type = type };
		switch (type)
		{
			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT:
				if (!int.TryParse(literal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue))
				{
					reason = $"输出参数 [{name}] 常量不是整数：{literal}";
					return null;
				}
				value.IntValue = intValue;
				return value;

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT:
				if (!float.TryParse(literal, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue))
				{
					reason = $"输出参数 [{name}] 常量不是数值：{literal}";
					return null;
				}
				value.FloatValue = floatValue;
				return value;

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING:
				value.StringValue = literal;
				return value;

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE:
				if (!TryParseHex(literal, out byte[] bytes, out reason))
				{
					reason = $"输出参数 [{name}] 常量不是十六进制字节：{reason}";
					return null;
				}
				value.ByteValue = bytes;
				return value;

			default:
				reason = $"输出参数 [{name}] 字段类型无效：{type}";
				return null;
		}
	}

	private static GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE ToResult(FieldValue value)
	{
		GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE item = default;
		item.byParamName = SevGatewayRuntime.FixedBytes(value.Name, 128);
		item.eFieldType = value.Type;
		item.uOutPutValue = new byte[512];
		item.byReserve = new byte[64];
		switch (value.Type)
		{
			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT:
				Array.Copy(BitConverter.GetBytes(value.IntValue), item.uOutPutValue, 4);
				item.nValueLen = 0;
				break;

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT:
				Array.Copy(BitConverter.GetBytes(value.FloatValue), item.uOutPutValue, 4);
				item.nValueLen = 0;
				break;

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE:
			{
				byte[] bytes = value.ByteValue ?? Array.Empty<byte>();
				int copy = Math.Min(bytes.Length, item.uOutPutValue.Length);
				Array.Copy(bytes, item.uOutPutValue, copy);
				item.nValueLen = copy;
				break;
			}

			default:
			{
				byte[] text = Encoding.UTF8.GetBytes(value.StringValue ?? string.Empty);
				int copy = Math.Min(text.Length, item.uOutPutValue.Length - 1);
				Array.Copy(text, item.uOutPutValue, copy);
				item.nValueLen = 0;
				break;
			}
		}
		return item;
	}

	/// <summary>解析模式输出：输入规则命中值按原名字与原类型直出（原厂 <c>FUN_18002c260</c>）。</summary>
	private static GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] BuildResults(List<FieldValue> matched)
	{
		GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results =
			new GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[matched.Count];
		for (int i = 0; i < matched.Count; i++)
		{
			results[i] = ToResult(matched[i]);
		}
		return results;
	}

	private static string ToHex(byte[] bytes)
	{
		StringBuilder builder = new StringBuilder(bytes.Length * 2);
		foreach (byte value in bytes)
		{
			builder.Append(value.ToString("X2", CultureInfo.InvariantCulture));
		}
		return builder.ToString();
	}

	#endregion
}
