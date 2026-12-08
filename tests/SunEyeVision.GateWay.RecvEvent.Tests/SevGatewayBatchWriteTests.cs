using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.GateWay.Server;
using Xunit;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// 事件写设备的批量写链路。证据（GateWayFrame.dll sha256 317e638d…）：
/// <list type="bullet">
/// <item>发送事件分派 <c>CSendEventNode::WriteSendEvent@0x180033150</c>；文本直出 <c>FUN_180034130</c>；
/// 文本组装 <c>FUN_180033580</c>；脚本执行 <c>CSendEventNode::HandleOutputByPython@0x180033a30</c>。</item>
/// <item>模块虚表 <c>+0x48</c> 的文本组装口径：<c>TcpClientModule.dll FUN_180003c30</c>、
/// <c>SerialModule.dll FUN_1800065d0</c>（同一实现，4400 伪代码单元 / 184 指令 / 42 基本块）。</item>
/// <item>接收事件回发转换 <c>FUN_18002c850</c>。</item>
/// </list>
/// </summary>
public class SevGatewayBatchWriteTests
{
	private static readonly byte[] IntBytes = BitConverter.GetBytes(42);

	private static readonly byte[] FloatBytes = BitConverter.GetBytes(1.5f);

	private static SevSendValue Int(string name) => new SevSendValue
	{
		Name = name,
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
		Length = 4,
		Value = IntBytes
	};

	private static SevSendValue Float(string name) => new SevSendValue
	{
		Name = name,
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT,
		Length = 4,
		Value = FloatBytes
	};

	private static SevSendValue Text(string name, string text) => new SevSendValue
	{
		Name = name,
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING,
		Length = Encoding.UTF8.GetByteCount(text),
		Value = Encoding.UTF8.GetBytes(text)
	};

	[Fact]
	public void Compose_FourTypes_AppendsSeparatorAfterEachItem()
	{
		// 原厂每项 sprintf "%d%s"/"%f%s"/"%s%s"，类型 4 拷字节后同样追加分隔符。
		List<SevSendValue> values = new List<SevSendValue>
		{
			Int("count"),
			Float("rate"),
			Text("label", "abc"),
			new SevSendValue
			{
				Name = "raw",
				Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE,
				Length = 2,
				Value = new byte[] { 0x01, 0x02 }
			}
		};

		bool ok = SevGatewayBatchText.TryCompose(values, ";", out byte[] payload, out string error);

		Assert.True(ok, error);
		byte[] expected = Encoding.UTF8.GetBytes("42;1.500000;abc;")
			.Concat(new byte[] { 0x01, 0x02, (byte)';' }).ToArray();
		Assert.Equal(expected, payload);
	}

	[Fact]
	public void Compose_EmptySeparator_ConcatenatesValues()
	{
		List<SevSendValue> values = new List<SevSendValue> { Int("a"), Text("b", "x") };

		bool ok = SevGatewayBatchText.TryCompose(values, string.Empty, out byte[] payload, out string error);

		Assert.True(ok, error);
		Assert.Equal(Encoding.UTF8.GetBytes("42x"), payload);
	}

	[Fact]
	public void Compose_EmptyValues_Rejected()
	{
		bool ok = SevGatewayBatchText.TryCompose(new List<SevSendValue>(), ";", out _, out string error);

		Assert.False(ok);
		Assert.Contains("0xE0000105", error);
	}

	[Fact]
	public void Compose_UnknownType_Rejected()
	{
		List<SevSendValue> values = new List<SevSendValue>
		{
			new SevSendValue { Name = "x", Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INVALID, Value = new byte[4] }
		};

		bool ok = SevGatewayBatchText.TryCompose(values, ";", out _, out string error);

		Assert.False(ok);
		Assert.Contains("不在 1/2/3/4 内", error);
	}

	[Fact]
	public void Compose_OverBufferLimit_Rejected()
	{
		List<SevSendValue> values = new List<SevSendValue>
		{
			Text("big", new string('a', 400)),
			Text("big2", new string('b', 400)),
			Text("big3", new string('c', 400)),
			Text("big4", new string('d', 400)),
			Text("big5", new string('e', 400)),
			Text("big6", new string('f', 400)),
			Text("big7", new string('g', 400)),
			Text("big8", new string('h', 400)),
			Text("big9", new string('i', 400)),
			Text("big10", new string('j', 400)),
			Text("big11", new string('k', 400)),
			Text("big12", new string('l', 400)),
			Text("big13", new string('m', 400)),
			Text("big14", new string('n', 400)),
			Text("big15", new string('o', 400)),
			Text("big16", new string('p', 400)),
			Text("big17", new string('q', 400)),
			Text("big18", new string('r', 400)),
			Text("big19", new string('s', 400)),
			Text("big20", new string('t', 400)),
			Text("big21", new string('u', 400))
		};

		bool ok = SevGatewayBatchText.TryCompose(values, ";", out _, out string error);

		Assert.False(ok);
		Assert.Contains("8192", error);
	}

	[Fact]
	public void DirectValues_TypeMismatch_ReturnsValueMismatch()
	{
		SevGatewaySendEventEntry entry = new SevGatewaySendEventEntry
		{
			Id = 1,
			Name = "direct",
			InputRules = new[]
			{
				new Def.SEND_EVENT_INPUT_RULE
				{
					strParamName = Fixed("count"),
					eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT
				}
			}
		};
		Def.SEND_EVENT_VALUE_SINGLE[] values =
		{
			new Def.SEND_EVENT_VALUE_SINGLE
			{
				byParamName = Fixed("count"),
				eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING,
				nValueLength = 3,
				byMatchValue = FixedBuffer("abc")
			}
		};

		int code = SevGatewayRuntime.BuildDirectValues(entry, values, 1, out _, out string error);

		Assert.Equal(SevGatewayRuntime.ErrorValueMismatch, code);
		Assert.Contains("0xE0000018", error);
	}

	[Fact]
	public void DirectValues_CountMismatch_ReturnsValueMismatch()
	{
		SevGatewaySendEventEntry entry = new SevGatewaySendEventEntry
		{
			Id = 1,
			Name = "direct",
			InputRules = new[]
			{
				new Def.SEND_EVENT_INPUT_RULE
				{
					strParamName = Fixed("count"),
					eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT
				}
			}
		};

		int code = SevGatewayRuntime.BuildDirectValues(entry, new Def.SEND_EVENT_VALUE_SINGLE[0], 0, out _, out string error);

		Assert.Equal(SevGatewayRuntime.ErrorValueMismatch, code);
		Assert.Contains("0xE0000018", error);
	}

	[Fact]
	public void DirectValues_Matched_CopiesValues()
	{
		SevGatewaySendEventEntry entry = new SevGatewaySendEventEntry
		{
			Id = 1,
			Name = "direct",
			InputRules = new[]
			{
				new Def.SEND_EVENT_INPUT_RULE
				{
					strParamName = Fixed("count"),
					eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT
				}
			}
		};
		Def.SEND_EVENT_VALUE_SINGLE[] values =
		{
			new Def.SEND_EVENT_VALUE_SINGLE
			{
				byParamName = Fixed("count"),
				eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
				byMatchValue = FixedBuffer(IntBytes)
			}
		};

		int code = SevGatewayRuntime.BuildDirectValues(entry, values, 1, out List<SevSendValue> result, out string error);

		Assert.Equal(0, code);
		Assert.Null(error);
		Assert.Single(result);
		Assert.Equal(42, BitConverter.ToInt32(result[0].Value, 0));
	}

	[Fact]
	public void AssemblyValues_ConstantAndReference_BuildsBoth()
	{
		// 组装模式：DATA_SOURCE_INPUT=直接值，DATA_SOURCE_SUB=按名字引用输入参数。
		SevGatewaySendEventEntry entry = new SevGatewaySendEventEntry
		{
			Id = 1,
			Name = "assembly",
			OutputRules = new[]
			{
				new Def.SEND_EVENT_OUTPUT_TEXT_RULE
				{
					byParamName = Fixed("fixed"),
					eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
					eDataSource = Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_INPUT,
					pOutputValue = FixedBuffer("7")
				},
				new Def.SEND_EVENT_OUTPUT_TEXT_RULE
				{
					byParamName = Fixed("referenced"),
					eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING,
					eDataSource = Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB,
					pOutputValue = FixedBuffer("src")
				}
			}
		};
		Def.SEND_EVENT_VALUE_SINGLE[] values =
		{
			new Def.SEND_EVENT_VALUE_SINGLE
			{
				byParamName = Fixed("src"),
				eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING,
				byMatchValue = FixedBuffer("hello")
			}
		};

		int code = SevGatewayRuntime.BuildAssemblyValues(entry, values, 1, out List<SevSendValue> result, out string error);

		Assert.Equal(0, code);
		Assert.Null(error);
		Assert.Equal(2, result.Count);
		Assert.Equal(7, BitConverter.ToInt32(result[0].Value, 0));
		Assert.Equal("hello", Encoding.UTF8.GetString(result[1].Value));
	}

	[Fact]
	public void AssemblyValues_MissingReferencedInput_ReturnsValueMismatch()
	{
		SevGatewaySendEventEntry entry = new SevGatewaySendEventEntry
		{
			Id = 1,
			Name = "assembly",
			OutputRules = new[]
			{
				new Def.SEND_EVENT_OUTPUT_TEXT_RULE
				{
					byParamName = Fixed("referenced"),
					eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
					eDataSource = Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB,
					pOutputValue = FixedBuffer("missing")
				}
			}
		};

		int code = SevGatewayRuntime.BuildAssemblyValues(entry, new Def.SEND_EVENT_VALUE_SINGLE[0], 0,
			out _, out string error);

		Assert.Equal(SevGatewayRuntime.ErrorValueMismatch, code);
		Assert.Contains("missing", error);
	}

	[Fact]
	public void AssemblyValues_InvalidConstant_ReturnsValueMismatch()
	{
		SevGatewaySendEventEntry entry = new SevGatewaySendEventEntry
		{
			Id = 1,
			Name = "assembly",
			OutputRules = new[]
			{
				new Def.SEND_EVENT_OUTPUT_TEXT_RULE
				{
					byParamName = Fixed("fixed"),
					eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
					eDataSource = Def.GW_PF_eDATA_SOURCE.DATA_SOURCE_INPUT,
					pOutputValue = FixedBuffer("not-a-number")
				}
			}
		};

		int code = SevGatewayRuntime.BuildAssemblyValues(entry, new Def.SEND_EVENT_VALUE_SINGLE[0], 0,
			out _, out string error);

		Assert.Equal(SevGatewayRuntime.ErrorValueMismatch, code);
		Assert.Contains("0xE0000018", error);
	}

	[Fact]
	public void ReplyValues_ConvertsAllFourTypes()
	{
		// 原厂 FUN_18002c850：类型 1/2 取 4 字节、类型 3 取到 NUL 的文本、类型 4 按 nValueLen 拷字节。
		Def.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results =
		{
			Result("count", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT, 0, IntBytes),
			Result("rate", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT, 0, FloatBytes),
			Result("label", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING, 0, FixedBuffer("abc")),
			Result("raw", Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE, 2, FixedBuffer(new byte[] { 1, 2 }))
		};

		int code = SevGatewayRuntime.BuildReplyValues(results, out List<SevSendValue> values, out string error);

		Assert.Equal(0, code);
		Assert.Null(error);
		Assert.Equal(4, values.Count);
		Assert.Equal(42, BitConverter.ToInt32(values[0].Value, 0));
		Assert.Equal(1.5f, BitConverter.ToSingle(values[1].Value, 0));
		Assert.Equal("abc", Encoding.UTF8.GetString(values[2].Value));
		Assert.Equal(new byte[] { 1, 2 }, values[3].Value);
	}

	[Fact]
	public void ReplyValues_EmptyResults_ReturnsValueMismatch()
	{
		int code = SevGatewayRuntime.BuildReplyValues(null, out _, out string error);

		Assert.Equal(SevGatewayRuntime.ErrorValueMismatch, code);
		Assert.Contains("0xE0000018", error);
	}

	[Fact]
	public void WriteBySendEvent_UnknownEvent_ReturnsInvalidParam()
	{
		int code = SevGatewayRuntime.Instance.WriteBySendEvent(999999, null, 0);

		Assert.Equal(SevGatewayRuntime.InvalidParam, code);
	}

	[Fact]
	public void WriteBySendEvent_TypeMismatch_ReturnsValueMismatch()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(false, "127.0.0.1", 0);
		uint eventId = 0;
		Assert.Equal(0, runtime.AddSendEvent("send", ref eventId));
		try
		{
			Def.SEND_EVENT_INPUT_RULE[] rules =
			{
				new Def.SEND_EVENT_INPUT_RULE
				{
					strParamName = Fixed("count"),
					eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT
				}
			};
			Assert.Equal(0, runtime.SetSendEventInputRule(eventId, rules, rules.Length));
			SetParam(runtime, eventId, "HandleType", "1");
			SetParam(runtime, eventId, "EventType", "1");
			SetParam(runtime, eventId, "SelectDeviceID", "1");
			SetParam(runtime, eventId, "SelectAddressID", "0");

			Def.SEND_EVENT_VALUE_SINGLE[] values =
			{
				new Def.SEND_EVENT_VALUE_SINGLE
				{
					byParamName = Fixed("count"),
					eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING,
					nValueLength = 3,
					byMatchValue = FixedBuffer("abc")
				}
			};

			int code = runtime.WriteBySendEvent(eventId, values, 1);

			Assert.Equal(SevGatewayRuntime.ErrorValueMismatch, code);
		}
		finally
		{
			runtime.DeleteSendEvent(eventId);
			runtime.DeInit();
		}
	}

	[Fact]
	public void WriteBySendEvent_UnboundDevice_ReturnsInvalidParam()
	{
		// 数值校验通过后才会走到写设备；未绑定设备时显式失败（不得假成功）。
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(false, "127.0.0.1", 0);
		uint eventId = 0;
		Assert.Equal(0, runtime.AddSendEvent("send", ref eventId));
		try
		{
			Def.SEND_EVENT_INPUT_RULE[] rules =
			{
				new Def.SEND_EVENT_INPUT_RULE
				{
					strParamName = Fixed("count"),
					eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT
				}
			};
			Assert.Equal(0, runtime.SetSendEventInputRule(eventId, rules, rules.Length));
			SetParam(runtime, eventId, "HandleType", "1");
			SetParam(runtime, eventId, "EventType", "1");
			SetParam(runtime, eventId, "SelectDeviceID", "-1");

			Def.SEND_EVENT_VALUE_SINGLE[] values =
			{
				new Def.SEND_EVENT_VALUE_SINGLE
				{
					byParamName = Fixed("count"),
					eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
					byMatchValue = FixedBuffer(IntBytes)
				}
			};

			int code = runtime.WriteBySendEvent(eventId, values, 1);

			Assert.Equal(SevGatewayRuntime.InvalidParam, code);
		}
		finally
		{
			runtime.DeleteSendEvent(eventId);
			runtime.DeInit();
		}
	}

	private static void SetParam(SevGatewayRuntime runtime, uint eventId, string name, string value)
	{
		IntPtr ptr = BuildParamList(name, value);
		try
		{
			Assert.Equal(0, runtime.SetNormalParam(eventId, ptr));
		}
		finally
		{
			Marshal.FreeHGlobal(ptr);
		}
	}

	private static IntPtr BuildParamList(string name, string value)
	{
		Def.PARAM_VALUE_INFO_LIST list = new Def.PARAM_VALUE_INFO_LIST
		{
			nParamNum = 1,
			stModuleParam = new Def.GW_PF_PARAM_VALUE_INFO[128]
		};
		list.stModuleParam[0].strParamName = Fixed(name);
		list.stModuleParam[0].strParamValue = FixedBuffer(value);
		IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(list));
		Marshal.StructureToPtr(list, ptr, false);
		return ptr;
	}

	private static Def.RECV_EVENT_OUTPUT_RESULT_SINGLE Result(string name,
		Def.GW_PF_eFIELD_TYPE type, int length, byte[] value)
	{
		return new Def.RECV_EVENT_OUTPUT_RESULT_SINGLE
		{
			byParamName = Fixed(name),
			eFieldType = type,
			nValueLen = length,
			uOutPutValue = FixedBuffer(value)
		};
	}

	private static byte[] Fixed(string value)
	{
		byte[] target = new byte[128];
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		Array.Copy(bytes, target, Math.Min(bytes.Length, target.Length - 1));
		return target;
	}

	private static byte[] FixedBuffer(string value)
	{
		return FixedBuffer(Encoding.UTF8.GetBytes(value ?? string.Empty));
	}

	private static byte[] FixedBuffer(byte[] value)
	{
		byte[] target = new byte[512];
		Array.Copy(value, target, Math.Min(value.Length, target.Length - 1));
		return target;
	}
}
