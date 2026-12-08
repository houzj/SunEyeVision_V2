using System;
using System.Text;
using SunEyeVision.GateWay.Server;
using Xunit;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// 接收事件规则匹配（SevRecvEventProcessor）。原厂口径见该类的取证注释：
/// 解析模式只取值、组装模式逐条比较且全部命中才通过；字节规则「与=全部命中、或=任一命中」。
/// </summary>
public class SevRecvEventProcessorTests
{
	[Fact]
	public void TextParseMode_OutputsAllInputValues()
	{
		SevRecvEventProcessor.Context context = new SevRecvEventProcessor.Context
		{
			HandleType = 1,
			EventType = 1,
			Separator = ","
		};
		Def.RECV_EVENT_INPUT_TEXT_RULE[] rules =
		{
			TextRule("count", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT, Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NO_COMPARE, 0, 0),
			TextRule("rate", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT, Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NO_COMPARE, 0, 0),
			TextRule("label", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING, Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NO_COMPARE, null)
		};

		byte[] data = Encoding.UTF8.GetBytes("12,3.5,hello");
		bool ok = SevRecvEventProcessor.TryProcess(context, rules, Array.Empty<Def.RECV_EVENT_OUTPUT_TEXT_RULE>(),
			Array.Empty<Def.RECV_EVENT_INPUT_BYTES_RULE>(), data, data.Length,
			out Def.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason);

		Assert.True(ok, reason);
		Assert.Equal(3, results.Length);
		Assert.Equal(12, BitConverter.ToInt32(results[0].uOutPutValue, 0));
		Assert.Equal(3.5f, BitConverter.ToSingle(results[1].uOutPutValue, 0));
		Assert.Equal("hello", ReadString(results[2]));
	}

	[Fact]
	public void TextAssembleMode_UsesOutputRuleReference()
	{
		SevRecvEventProcessor.Context context = new SevRecvEventProcessor.Context
		{
			HandleType = 1,
			EventType = 2,
			Separator = ";"
		};
		Def.RECV_EVENT_INPUT_TEXT_RULE[] rules =
		{
			TextRule("count", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
				Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_EQUAL, 7, 7),
			TextRule("state", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING,
				Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_EQUAL, "ok")
		};
		Def.RECV_EVENT_OUTPUT_TEXT_RULE[] outputs =
		{
			OutputRule("outCount", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT, Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB, "count")
		};

		byte[] data = Encoding.UTF8.GetBytes("7;ok");
		bool ok = SevRecvEventProcessor.TryProcess(context, rules, outputs,
			Array.Empty<Def.RECV_EVENT_INPUT_BYTES_RULE>(), data, data.Length,
			out Def.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason);

		Assert.True(ok, reason);
		Assert.Single(results);
		Assert.Equal("outCount", ReadName(results[0]));
		Assert.Equal(7, BitConverter.ToInt32(results[0].uOutPutValue, 0));
	}

	[Fact]
	public void TextAssembleMode_FailsWhenCompareMismatch()
	{
		SevRecvEventProcessor.Context context = new SevRecvEventProcessor.Context
		{
			HandleType = 1,
			EventType = 2,
			Separator = ";"
		};
		Def.RECV_EVENT_INPUT_TEXT_RULE[] rules =
		{
			TextRule("count", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
				Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_EQUAL, 7, 7)
		};

		byte[] data = Encoding.UTF8.GetBytes("8");
		bool ok = SevRecvEventProcessor.TryProcess(context, rules,
			new[] { OutputRule("out", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT, Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB, "count") },
			Array.Empty<Def.RECV_EVENT_INPUT_BYTES_RULE>(), data, data.Length,
			out _, out string reason);

		Assert.False(ok);
		Assert.Contains("未通过", reason);
	}

	[Fact]
	public void Text_FewerFieldsThanRules_Fails()
	{
		SevRecvEventProcessor.Context context = new SevRecvEventProcessor.Context
		{
			HandleType = 1,
			EventType = 1,
			Separator = ";"
		};
		Def.RECV_EVENT_INPUT_TEXT_RULE[] rules =
		{
			TextRule("a", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT, Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NO_COMPARE, 0, 0),
			TextRule("b", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT, Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NO_COMPARE, 0, 0)
		};

		byte[] data = Encoding.UTF8.GetBytes("1");
		bool ok = SevRecvEventProcessor.TryProcess(context, rules,
			Array.Empty<Def.RECV_EVENT_OUTPUT_TEXT_RULE>(), Array.Empty<Def.RECV_EVENT_INPUT_BYTES_RULE>(),
			data, data.Length, out _, out string reason);

		Assert.False(ok);
		Assert.Contains("字段数", reason);
	}

	[Fact]
	public void BytesLogicAnd_RequiresEveryRule()
	{
		SevRecvEventProcessor.Context context = new SevRecvEventProcessor.Context
		{
			HandleType = 3,
			EventType = 2,
			LogicOr = false
		};
		Def.RECV_EVENT_INPUT_BYTES_RULE[] rules =
		{
			ByteRule("first", 0, 0, "A"),
			ByteRule("second", 1, 1, "B")
		};
		Def.RECV_EVENT_OUTPUT_TEXT_RULE[] outputs =
		{
			OutputRule("out", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING, Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB, "first")
		};

		byte[] data = Encoding.UTF8.GetBytes("AB");
		bool ok = SevRecvEventProcessor.TryProcess(context, Array.Empty<Def.RECV_EVENT_INPUT_TEXT_RULE>(), outputs,
			rules, data, data.Length, out Def.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason);

		Assert.True(ok, reason);
		Assert.Single(results);
		Assert.Equal("A", ReadString(results[0]));
	}

	[Fact]
	public void BytesLogicOr_PassesWhenAnyRuleHits()
	{
		SevRecvEventProcessor.Context context = new SevRecvEventProcessor.Context
		{
			HandleType = 3,
			EventType = 2,
			LogicOr = true
		};
		Def.RECV_EVENT_INPUT_BYTES_RULE[] rules =
		{
			ByteRule("first", 0, 0, "A"),
			// 越界规则不参与匹配（原厂 -1 < start <= end <= 长度-1）。
			ByteRule("second", 5, 5, "X")
		};
		Def.RECV_EVENT_OUTPUT_TEXT_RULE[] outputs =
		{
			OutputRule("out", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING, Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB, "first")
		};

		byte[] data = Encoding.UTF8.GetBytes("A");
		bool ok = SevRecvEventProcessor.TryProcess(context, Array.Empty<Def.RECV_EVENT_INPUT_TEXT_RULE>(), outputs,
			rules, data, data.Length, out _, out string reason);

		Assert.True(ok, reason);
	}

	[Fact]
	public void ScriptHandleType_IsRejectedWithReason()
	{
		SevRecvEventProcessor.Context context = new SevRecvEventProcessor.Context { HandleType = 2 };

		bool ok = SevRecvEventProcessor.TryProcess(context, Array.Empty<Def.RECV_EVENT_INPUT_TEXT_RULE>(),
			Array.Empty<Def.RECV_EVENT_OUTPUT_TEXT_RULE>(), Array.Empty<Def.RECV_EVENT_INPUT_BYTES_RULE>(),
			new byte[] { 1 }, 1, out _, out string reason);

		Assert.False(ok);
		Assert.Contains("脚本", reason);
	}

	[Fact]
	public void CompareSizeMismatch_Fails()
	{
		SevRecvEventProcessor.Context context = new SevRecvEventProcessor.Context
		{
			HandleType = 1,
			EventType = 1,
			CompareSize = 4
		};

		byte[] data = Encoding.UTF8.GetBytes("12");
		bool ok = SevRecvEventProcessor.TryProcess(context,
			new[] { TextRule("a", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT, Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NO_COMPARE, 0, 0) },
			Array.Empty<Def.RECV_EVENT_OUTPUT_TEXT_RULE>(), Array.Empty<Def.RECV_EVENT_INPUT_BYTES_RULE>(),
			data, data.Length, out _, out string reason);

		Assert.False(ok);
		Assert.Contains("比较长度", reason);
	}

	[Fact]
	public void FloatUp_AlwaysPasses()
	{
		// 原厂 RuleDataFloat 槽 4/5 是空实现（FUN_180001110: return 0），浮点上穿/下穿不参与判定。
		SevRecvEventProcessor.Context context = NewEdgeContext(1, 2);
		Def.RECV_EVENT_INPUT_TEXT_RULE[] rules =
		{
			TextRule("rate", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT, Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_UP, 1.0f)
		};
		Def.RECV_EVENT_OUTPUT_TEXT_RULE[] outputs =
		{
			OutputRule("out", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT, Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB, "rate")
		};

		byte[] data = Encoding.UTF8.GetBytes("2.5");
		bool ok = SevRecvEventProcessor.TryProcess(context, rules, outputs,
			Array.Empty<Def.RECV_EVENT_INPUT_BYTES_RULE>(), data, data.Length, out _, out string reason);

		Assert.True(ok, reason);
	}

	[Fact]
	public void FloatChange_UsesOriginalTolerance()
	{
		// 原厂 FUN_18002d100：|本次-限值| < 1e-06 且 |本次-上次| > 1e-06 才算变化。
		SevRecvEventProcessor.Context context = NewEdgeContext(1, 2);
		Def.RECV_EVENT_INPUT_TEXT_RULE[] rules =
		{
			TextRule("rate", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT, Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_CHANGE, 1.0f)
		};
		Def.RECV_EVENT_OUTPUT_TEXT_RULE[] outputs =
		{
			OutputRule("out", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT, Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB, "rate")
		};

		Assert.False(Run(context, rules, outputs, "2.0"), "首次采样只记历史");
		Assert.True(Run(context, rules, outputs, "1.0000001"), "限值容差内且与上次不同应触发");
		Assert.False(Run(context, rules, outputs, "1.0000002"), "与上次差异在容差内不触发");
	}

	[Fact]
	public void BytesChange_RequiresLimitAndPreviousDifference()
	{
		// 原厂 RuleDataBytes 槽 6（FUN_18002ccd0）：当前值命中限值且与上次不同才触发。
		SevRecvEventProcessor.Context context = NewEdgeContext(3, 2);
		Def.RECV_EVENT_INPUT_BYTES_RULE[] rules =
		{
			ByteRule("flag", 0, 0, "41", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE,
				Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_CHANGE)
		};
		Def.RECV_EVENT_OUTPUT_TEXT_RULE[] outputs =
		{
			OutputRule("out", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE, Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB, "flag")
		};

		Assert.False(RunBytes(context, rules, outputs, (byte)'B'), "首次采样只记历史");
		Assert.True(RunBytes(context, rules, outputs, (byte)'A'), "命中限值且与上次不同");
		Assert.False(RunBytes(context, rules, outputs, (byte)'A'), "与上次相同不触发");
	}

	[Fact]
	public void StringChange_RequiresLimitAndPreviousDifference()
	{
		SevRecvEventProcessor.Context context = NewEdgeContext(1, 2);
		Def.RECV_EVENT_INPUT_TEXT_RULE[] rules =
		{
			TextRule("state", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING, Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_CHANGE, "on")
		};
		Def.RECV_EVENT_OUTPUT_TEXT_RULE[] outputs =
		{
			OutputRule("out", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING, Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB, "state")
		};

		Assert.False(Run(context, rules, outputs, "off"), "首次采样只记历史");
		Assert.True(Run(context, rules, outputs, "on"), "命中限值且与上次不同");
		Assert.False(Run(context, rules, outputs, "on"), "与上次相同不触发");
	}

	private static SevRecvEventProcessor.Context NewEdgeContext(int handleType, int eventType)
	{
		return new SevRecvEventProcessor.Context
		{
			HandleType = handleType,
			EventType = eventType,
			Separator = ";",
			EdgeHistory = new System.Collections.Generic.Dictionary<string, double>(StringComparer.Ordinal),
			RawHistory = new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
		};
	}

	private static bool Run(SevRecvEventProcessor.Context context,
		Def.RECV_EVENT_INPUT_TEXT_RULE[] rules, Def.RECV_EVENT_OUTPUT_TEXT_RULE[] outputs, string text)
	{
		byte[] data = Encoding.UTF8.GetBytes(text);
		return SevRecvEventProcessor.TryProcess(context, rules, outputs,
			Array.Empty<Def.RECV_EVENT_INPUT_BYTES_RULE>(), data, data.Length, out _, out _);
	}

	private static bool RunBytes(SevRecvEventProcessor.Context context,
		Def.RECV_EVENT_INPUT_BYTES_RULE[] rules, Def.RECV_EVENT_OUTPUT_TEXT_RULE[] outputs, params byte[] data)
	{
		return SevRecvEventProcessor.TryProcess(context, Array.Empty<Def.RECV_EVENT_INPUT_TEXT_RULE>(), outputs,
			rules, data, data.Length, out _, out _);
	}

	private static string ReadString(Def.RECV_EVENT_OUTPUT_RESULT_SINGLE result)
	{
		return Encoding.UTF8.GetString(result.uOutPutValue).TrimEnd('\0');
	}

	private static string ReadName(Def.RECV_EVENT_OUTPUT_RESULT_SINGLE result)
	{
		return Encoding.UTF8.GetString(result.byParamName).TrimEnd('\0');
	}

	private static byte[] Fixed(string value, int length)
	{
		byte[] target = new byte[length];
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		Array.Copy(bytes, target, Math.Min(bytes.Length, length - 1));
		return target;
	}

	private static Def.COMPARE_PARAM Compare(Def.GW_PF_eCOMPARE_TYPE type, int min, int max)
	{
		Def.COMPARE_PARAM compare = new Def.COMPARE_PARAM
		{
			eCompareType = type,
			uLimitValue = new byte[512]
		};
		Array.Copy(BitConverter.GetBytes(min), 0, compare.uLimitValue, 0, 4);
		Array.Copy(BitConverter.GetBytes(max), 0, compare.uLimitValue, 4, 4);
		return compare;
	}

	private static Def.COMPARE_PARAM Compare(Def.GW_PF_eCOMPARE_TYPE type, string limit)
	{
		return new Def.COMPARE_PARAM
		{
			eCompareType = type,
			uLimitValue = Fixed(limit, 512)
		};
	}

	private static Def.RECV_EVENT_INPUT_TEXT_RULE TextRule(string name, Def.GW_PF_eFIELD_TYPE type,
		Def.GW_PF_eCOMPARE_TYPE compareType, int min, int max)
	{
		return new Def.RECV_EVENT_INPUT_TEXT_RULE
		{
			byParamName = Fixed(name, 128),
			eFieldType = type,
			stCompareParam = Compare(compareType, min, max),
			byReserve = new byte[64]
		};
	}

	private static Def.RECV_EVENT_INPUT_TEXT_RULE TextRule(string name, Def.GW_PF_eFIELD_TYPE type,
		Def.GW_PF_eCOMPARE_TYPE compareType, string limit)
	{
		return new Def.RECV_EVENT_INPUT_TEXT_RULE
		{
			byParamName = Fixed(name, 128),
			eFieldType = type,
			stCompareParam = Compare(compareType, limit),
			byReserve = new byte[64]
		};
	}

	private static Def.COMPARE_PARAM Compare(Def.GW_PF_eCOMPARE_TYPE type, float limit)
	{
		return new Def.COMPARE_PARAM
		{
			eCompareType = type,
			uLimitValue = FixedFloat(limit)
		};
	}

	private static byte[] FixedFloat(float limit)
	{
		byte[] limits = new byte[512];
		Array.Copy(BitConverter.GetBytes(limit), 0, limits, 0, 4);
		return limits;
	}

	private static Def.RECV_EVENT_INPUT_TEXT_RULE TextRule(string name, Def.GW_PF_eFIELD_TYPE type,
		Def.GW_PF_eCOMPARE_TYPE compareType, float limit)
	{
		return new Def.RECV_EVENT_INPUT_TEXT_RULE
		{
			byParamName = Fixed(name, 128),
			eFieldType = type,
			stCompareParam = Compare(compareType, limit),
			byReserve = new byte[64]
		};
	}

	private static Def.RECV_EVENT_INPUT_BYTES_RULE ByteRule(string name, int start, int end, string limit,
		Def.GW_PF_eFIELD_TYPE fieldType, Def.GW_PF_eCOMPARE_TYPE compareType)
	{
		return new Def.RECV_EVENT_INPUT_BYTES_RULE
		{
			byParamName = Fixed(name, 128),
			eFieldType = fieldType,
			eOrderType = Def.GW_ORDER_TYPE.ORDER_TYPE_ABCD,
			nStartIndex = start,
			nEndIndex = end,
			stCompareParam = Compare(compareType, limit),
			byReserve = new byte[64]
		};
	}

	private static Def.RECV_EVENT_INPUT_BYTES_RULE ByteRule(string name, int start, int end, string expected)
	{
		return new Def.RECV_EVENT_INPUT_BYTES_RULE
		{
			byParamName = Fixed(name, 128),
			eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING,
			eOrderType = Def.GW_ORDER_TYPE.ORDER_TYPE_ABCD,
			nStartIndex = start,
			nEndIndex = end,
			stCompareParam = Compare(Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NO_COMPARE, expected),
			byReserve = new byte[64]
		};
	}

	private static Def.RECV_EVENT_OUTPUT_TEXT_RULE OutputRule(string name, Def.GW_PF_eFIELD_TYPE type,
		Def.GW_PF_eDATA_SOURCE source, string value)
	{
		return new Def.RECV_EVENT_OUTPUT_TEXT_RULE
		{
			byParamName = Fixed(name, 128),
			eFieldType = type,
			eDataSource = source,
			nValueLen = 0,
			pOutputValue = Fixed(value, 512),
			byReserve = new byte[64]
		};
	}
}
