using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using SunEyeVision.GateWay.Server;
using Xunit;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// 网关 cmd/pub 通道（原厂 <c>GW-PlatformSDK</c> 式 TCP + 行式 JSON）的编解码、命令分派与错误语义。
/// <para>
/// 覆盖：报文封装/解析、定长结构体编解码、命令码表、非法报文与未知命令拒绝、端口未就绪拒绝、
/// 引擎未初始化拒绝、以及「进程内起服务端 + 托管客户端」的真实回环往返（<see cref="NativeMethods"/>
/// 全链：请求经 TCP 到服务端分派 → <see cref="SevGatewayRuntime"/> → 应答回客户端编组）。
/// 不依赖 GUI、不连真实设备。
/// </para>
/// </summary>
public class SevGatewayWireProtocolTests
{
	private const int InvalidParam = SevGatewayRuntime.InvalidParam;

	// ---------- 报文封装 ----------

	[Fact]
	public void Serialize_ProducesSingleLineJson()
	{
		JsonObject request = SevGatewayWire.CreateRequest(
			"AddModule",
			1001,
			7,
			new JsonObject { ["name"] = "TcpClientModule", ["displayName"] = "第一\n行" });

		string line = SevGatewayWire.Serialize(request);

		// 行式分帧：值里的换行必须转义，整条报文仍是单行。
		Assert.DoesNotContain('\n', line);
		Assert.DoesNotContain('\r', line);
		Assert.Contains("\"command\":1001", line);
		Assert.Contains("\"description\":\"AddModule\"", line);
		Assert.Contains("\"type\":\"request\"", line);
		Assert.Contains("\"requestId\":7", line);
		Assert.Contains("\"head\"", line);
		Assert.Contains("\"body\"", line);
	}

	[Fact]
	public void CreateResponse_CarriesErrorCodeAndDesc()
	{
		JsonObject response = SevGatewayWire.CreateResponse(
			1001, "AddModule", 7, SevGatewayWire.ErrorUnknownCommand, "未知命令", new JsonObject());

		Assert.True(SevGatewayWire.TryReadHead(response, out SevGatewayWire.Head head, out string error));
		Assert.Null(error);
		Assert.Equal(1001, head.Command);
		Assert.Equal("AddModule", head.Description);
		Assert.Equal(SevGatewayWire.TypeResponse, head.Type);
		Assert.Equal(7, head.RequestId);
		Assert.Equal(SevGatewayWire.ErrorUnknownCommand, head.ErrorCode);
		Assert.Equal("未知命令", head.ErrorDesc);
	}

	[Fact]
	public void CreateResponse_SuccessUsesOkDesc()
	{
		Assert.True(SevGatewayWire.TryReadHead(
			SevGatewayWire.CreateResponse(1001, "AddModule", 1, 0, null, null),
			out SevGatewayWire.Head head,
			out _));
		Assert.Equal(0, head.ErrorCode);
		Assert.Equal("ok", head.ErrorDesc);
	}

	[Fact]
	public void TryParse_RejectsInvalidJson()
	{
		Assert.Null(SevGatewayWire.TryParse("{not json", out string error));
		Assert.False(string.IsNullOrEmpty(error));
		Assert.Null(SevGatewayWire.TryParse(string.Empty, out error));
		Assert.Null(SevGatewayWire.TryParse("[1,2,3]", out error));
		Assert.Contains("JSON", error);
	}

	[Fact]
	public void TryParse_AcceptsRoundtrip()
	{
		JsonObject original = SevGatewayWire.CreateRequest("GetAllModules", 2011, 3, new JsonObject { ["arraySize"] = 5 });
		JsonObject parsed = SevGatewayWire.TryParse(SevGatewayWire.Serialize(original), out string error);

		Assert.Null(error);
		Assert.NotNull(parsed);
		Assert.True(SevGatewayWire.TryReadHead(parsed, out SevGatewayWire.Head head, out _));
		Assert.Equal(2011, head.Command);
	}

	[Fact]
	public void TryReadHead_RequiresHeadNode()
	{
		Assert.False(SevGatewayWire.TryReadHead(new JsonObject { ["body"] = new JsonObject() }, out _, out string error));
		Assert.Contains("head", error);

		Assert.False(SevGatewayWire.TryReadHead(
			new JsonObject { ["head"] = new JsonObject { ["command"] = "abc" } }, out _, out error));
		Assert.Contains("command", error);
	}

	// ---------- 结构体编解码 ----------

	[Fact]
	public void Codec_ModuleInfo_RoundTrips()
	{
		Def.MODULE_INFO source = default;
		source.nModuleId = 11;
		source.eModuleType = Def.MODULE_DEVICE_TYPE.DEVICE_TYPE_TCP_CLIEND;
		source.byModuleName = Fixed("TcpClientModule", 64);
		source.byDisplayName = Fixed("TCP客户端", 256);
		source.byGuid = Fixed("0f8fad5b-d9cb-469f-a165-70867728950e", 40);
		source.eLightIOType = 3;
		source.nIoNum = 4;
		source.byReserve = new byte[248];

		JsonObject node = SevGatewayWireCodec.ToNode(source);
		Def.MODULE_INFO restored = SevGatewayWireCodec.FromNode<Def.MODULE_INFO>(node);

		Assert.Equal(11, restored.nModuleId);
		Assert.Equal(Def.MODULE_DEVICE_TYPE.DEVICE_TYPE_TCP_CLIEND, restored.eModuleType);
		Assert.Equal("TcpClientModule", SevGatewayRuntime.FixedString(restored.byModuleName));
		Assert.Equal("TCP客户端", SevGatewayRuntime.FixedString(restored.byDisplayName));
		Assert.Equal(3, restored.eLightIOType);
		Assert.Equal(4, restored.nIoNum);
		// 定长数组必须还原成声明长度，否则 StructureToPtr 会抛「结构体布局不符」。
		Assert.Equal(64, restored.byModuleName.Length);
		Assert.Equal(248, restored.byReserve.Length);
	}

	[Fact]
	public void Codec_BinaryBytes_UseBase64()
	{
		Def.SEND_EVENT_VALUE_SINGLE source = default;
		source.byParamName = Fixed("Value", 128);
		source.eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE;
		source.nValueLength = 4;
		source.byMatchValue = new byte[512];
		source.byMatchValue[0] = 0x00;
		source.byMatchValue[1] = 0xFF;
		source.byMatchValue[2] = 0x01;
		source.byMatchValue[3] = 0x80;
		source.byReserve = new byte[64];

		JsonObject node = SevGatewayWireCodec.ToNode(source);
		Assert.NotNull(SevGatewayWire.GetObject(node, "byMatchValue")["b64"]);

		Def.SEND_EVENT_VALUE_SINGLE restored =
			SevGatewayWireCodec.FromNode<Def.SEND_EVENT_VALUE_SINGLE>(node);
		Assert.Equal(new byte[] { 0x00, 0xFF, 0x01, 0x80 },
			new[] { restored.byMatchValue[0], restored.byMatchValue[1], restored.byMatchValue[2], restored.byMatchValue[3] });
		Assert.Equal(512, restored.byMatchValue.Length);
	}

	[Fact]
	public void Codec_ParamList_RoundTripsWithFixedSlots()
	{
		Def.PARAM_VALUE_INFO_LIST source = default;
		source.nParamNum = 2;
		source.stModuleParam = new Def.GW_PF_PARAM_VALUE_INFO[128];
		source.nReserved = new byte[128];
		source.stModuleParam[0] = Param("IP", "192.168.1.10");
		source.stModuleParam[1] = Param("Port", "6000");
		for (int i = 2; i < 128; i++)
		{
			source.stModuleParam[i] = Param(string.Empty, string.Empty);
		}

		JsonObject node = SevGatewayWireCodec.ToParamList(source);
		Def.PARAM_VALUE_INFO_LIST restored = SevGatewayWireCodec.FromParamList(node);

		// 线上只带真实条数，不带 128 个空槽。
		Assert.Equal(2, SevGatewayWire.GetArray(node, "items").Count);
		Assert.Equal(2, restored.nParamNum);
		Assert.Equal(128, restored.stModuleParam.Length);
		Assert.Equal("IP", SevGatewayRuntime.FixedString(restored.stModuleParam[0].strParamName));
		Assert.Equal("192.168.1.10", SevGatewayRuntime.FixedString(restored.stModuleParam[0].strParamValue));
		Assert.Equal("6000", SevGatewayRuntime.FixedString(restored.stModuleParam[1].strParamValue));
	}

	[Fact]
	public void Codec_EventIdList_RoundTrips()
	{
		Def.EVENT_ID source = default;
		source.nParamNum = 3;
		source.EventID = new int[990];
		source.nReserved = new byte[64];
		source.EventID[0] = 1001;
		source.EventID[1] = 1002;
		source.EventID[2] = 1005;

		Def.EVENT_ID restored = SevGatewayWireCodec.FromEventIdList(SevGatewayWireCodec.ToEventIdList(source));

		Assert.Equal(3u, restored.nParamNum);
		Assert.Equal(990, restored.EventID.Length);
		Assert.Equal(1001, restored.EventID[0]);
		Assert.Equal(1005, restored.EventID[2]);
	}

	[Fact]
	public void Codec_RuleArray_RoundTrips()
	{
		Def.RECV_EVENT_INPUT_TEXT_RULE source = default;
		source.byParamName = Fixed("A1", 128);
		source.eFieldType = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING;
		source.stCompareParam = new Def.COMPARE_PARAM
		{
			eCompareType = Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_EQUAL,
			uLimitValue = Fixed("ok", 512)
		};
		source.byReserve = new byte[64];

		JsonArray node = SevGatewayWireCodec.ToArrayNode(new[] { source });
		Def.RECV_EVENT_INPUT_TEXT_RULE[] restored =
			SevGatewayWireCodec.FromArrayNode<Def.RECV_EVENT_INPUT_TEXT_RULE>(node);

		Assert.Single(restored);
		Assert.Equal("A1", SevGatewayRuntime.FixedString(restored[0].byParamName));
		Assert.Equal(Def.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_EQUAL, restored[0].stCompareParam.eCompareType);
		Assert.Equal("ok", SevGatewayRuntime.FixedString(restored[0].stCompareParam.uLimitValue));
	}

	// ---------- 命令表 ----------

	[Fact]
	public void CommandTable_EvidencedCodesResolve()
	{
		// 原厂命令码证据（GW-PlatformSDK.dll SHA256 CC64CBF9…8E67，mov r9d 立即数 + GW_PlatformSDK.log 实机报文）：
		// AddModule=1001、Set/GetModuleParam=1007/1008、GetPubAddress=1031、WriteBySendEvent=2005、
		// WriteInt=2007、WriteFloat=2008、GetAllModules=2011、GetEventId=2018、GetSerialList=4003。
		Assert.Equal(1001, SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.AddModule));
		Assert.Equal(1007, SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.SetModuleParam));
		Assert.Equal(1008, SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.GetModuleParam));
		Assert.Equal(1031, SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.GetPubAddress));
		Assert.Equal(2005, SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.WriteBySendEvent));
		Assert.Equal(2007, SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.WriteInt));
		Assert.Equal(2008, SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.WriteFloat));
		Assert.Equal(2011, SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.GetAllModules));
		Assert.Equal(2018, SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.GetEventId));
		Assert.Equal(4003, SevGatewayCommandTable.CodeOf(SevGatewayCommandTable.GetSerialList));

		// 其余导出同批解出（含连续号段与共享码）。
		Assert.Equal(1002, SevGatewayCommandTable.CodeOf("UpdateModule"));
		Assert.Equal(1010, SevGatewayCommandTable.CodeOf("AddRecvEvent"));
		Assert.Equal(1021, SevGatewayCommandTable.CodeOf("AddSendEvent"));
		Assert.Equal(1033, SevGatewayCommandTable.CodeOf("SetNormalParam"));
		Assert.Equal(1034, SevGatewayCommandTable.CodeOf("SetRecvEventInputRule"));
		Assert.Equal(2015, SevGatewayCommandTable.CodeOf("GetModuleAllAddressInfo"));
		Assert.Equal(2016, SevGatewayCommandTable.CodeOf("GetNormalParam"));
		Assert.Equal(2017, SevGatewayCommandTable.CodeOf("GetRecvEventInputRule"));
		Assert.Equal(4001, SevGatewayCommandTable.CodeOf("SetSvcSerialMode"));
		Assert.Equal(4002, SevGatewayCommandTable.CodeOf("GetSvcSerialMode"));
		Assert.Equal(5002, SevGatewayCommandTable.CodeOf("GetGeneralLightList"));

		Assert.True(SevGatewayCommandTable.TryGetByCode(1001, out SevGatewayCommandTable.Entry entry));
		Assert.True(entry.HasVendorEvidence);
		Assert.Equal("AddModule", entry.Name);
	}

	[Fact]
	public void CommandTable_AllEntriesCarryVendorEvidence()
	{
		// 原厂号段整体落在 1001-5002；产品自有 9001-9036 已全部替换。
		Assert.All(SevGatewayCommandTable.All, entry =>
		{
			Assert.True(entry.HasVendorEvidence);
			Assert.InRange(entry.Code, 1001, 5002);
		});
	}

	[Fact]
	public void CommandTable_SharedCodeResolvesOnlyWithinItsGroup()
	{
		// 1034/2017 由多个事件规则 API 共享，原厂用 head.description 区分；组内名字都应命中。
		Assert.True(SevGatewayCommandTable.TryResolve(1034, "SetRecvEventInputRule", out SevGatewayCommandTable.Entry entry));
		Assert.Equal(1034, entry.Code);
		Assert.True(SevGatewayCommandTable.TryResolve(1034, "SetSendEventOutputRule", out entry));
		Assert.Equal(1034, entry.Code);
		Assert.True(SevGatewayCommandTable.TryResolve(2017, "GetRecvEventOutputRule", out entry));
		Assert.Equal(2017, entry.Code);
		Assert.True(SevGatewayCommandTable.TryResolve(2017, "GetSendEventInputRule", out entry));
		Assert.Equal(2017, entry.Code);

		// 只给码时取该组规范名；给组外名字必须拒绝。
		Assert.True(SevGatewayCommandTable.TryResolve(1034, null, out entry));
		Assert.Equal("SetRecvEventInputRule", entry.Name);
		Assert.False(SevGatewayCommandTable.TryResolve(1034, "AddModule", out _));
		Assert.False(SevGatewayCommandTable.TryResolve(2017, "SetRecvEventInputRule", out _));
	}

	[Fact]
	public void CommandTable_ResolvesByNameWhenCodeAbsent()
	{
		Assert.True(SevGatewayCommandTable.TryResolve(0, "AddModule", out SevGatewayCommandTable.Entry entry));
		Assert.Equal(1001, entry.Code);
	}

	[Fact]
	public void CommandTable_RejectsCodeNameMismatch()
	{
		// 号/名错配必须拒绝，否则会静默执行错命令。
		Assert.False(SevGatewayCommandTable.TryResolve(1001, "SetModuleParam", out _));
	}

	[Fact]
	public void CommandTable_RejectsUnknown()
	{
		Assert.False(SevGatewayCommandTable.TryResolve(9999, "NoSuchCommand", out _));
		Assert.False(SevGatewayCommandTable.TryResolve(0, "NoSuchCommand", out _));
	}

	// ---------- 分派器（进程内，不建连接） ----------

	[Fact]
	public void Dispatcher_EngineNotReady_Rejected()
	{
		SevGatewayRuntime.Instance.DeInit();

		SevGatewayRpcDispatcher.Result result =
			SevGatewayRpcDispatcher.Dispatch("AddModule", new JsonObject { ["name"] = "A", ["displayName"] = "A" });

		Assert.Equal(SevGatewayWire.ErrorEngineNotReady, result.Code);
		Assert.Contains("未初始化", result.ErrorDesc);
	}

	[Fact]
	public void Dispatcher_UnknownCommand_Rejected()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(true, "127.0.0.1", 0);
		try
		{
			SevGatewayRpcDispatcher.Result result = SevGatewayRpcDispatcher.Dispatch("NoSuchCommand", new JsonObject());
			Assert.Equal(SevGatewayWire.ErrorUnknownCommand, result.Code);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	[Fact]
	public void Dispatcher_MissingArgument_Rejected()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(true, "127.0.0.1", 0);
		try
		{
			SevGatewayRpcDispatcher.Result result =
				SevGatewayRpcDispatcher.Dispatch("GetModuleInfo", new JsonObject());
			Assert.Equal(SevGatewayWire.ErrorMissingArgument, result.Code);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	[Fact]
	public void Dispatcher_NotMigratedCommand_ReturnsExplicitError()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(true, "127.0.0.1", 0);
		try
		{
			SevGatewayRpcDispatcher.Result result =
				SevGatewayRpcDispatcher.Dispatch("SetSvcSerialMode", new JsonObject { ["mode"] = "RTU" });
			Assert.Equal(InvalidParam, result.Code);
			Assert.Contains("未迁移", result.ErrorDesc);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	// ---------- 端口未就绪 ----------

	[Fact]
	public void Client_NotReadyPort_Rejected()
	{
		int port = ReserveFreePort();
		try
		{
			int code = NativeMethods.GW_PF_Init(false, "127.0.0.1", port);
			Assert.Equal(SevGatewayWire.ErrorTransport, code);
			Assert.False(SevGatewayRpcClient.Instance.IsConnected);
		}
		finally
		{
			NativeMethods.GW_PF_DeInit();
		}
	}

	[Fact]
	public void Client_InvalidPort_Rejected()
	{
		Assert.Equal(SevGatewayWire.ErrorTransport, NativeMethods.GW_PF_Init(false, "127.0.0.1", 0));
		Assert.Equal(SevGatewayWire.ErrorTransport, NativeMethods.GW_PF_Init(false, "127.0.0.1", 70000));
	}

	// ---------- 真回环（超集：客户端 → TCP → 服务端分派 → 引擎） ----------

	[Fact]
	public void Loopback_ModuleLifecycle_RoundTrips()
	{
		WithServer((port) =>
		{
			Assert.Equal(0, NativeMethods.GW_PF_Init(false, "127.0.0.1", port));

			uint moduleId = 0;
			Assert.Equal(0, NativeMethods.GW_PF_AddModule("TcpClientModule", "TCP客户端", ref moduleId));
			Assert.True(moduleId > 0);

			// 两段式：先探条数（缓冲区为 0 时返回非 0 并回填 realNum）。
			int realNum = 0;
			Assert.NotEqual(0, NativeMethods.GW_PF_GetAllModules(IntPtr.Zero, 0, ref realNum));
			Assert.Equal(1, realNum);

			int elementSize = Marshal.SizeOf(typeof(Def.GW_PF_MODULE_INFO));
			IntPtr buffer = Marshal.AllocHGlobal(elementSize);
			try
			{
				Assert.Equal(0, NativeMethods.GW_PF_GetAllModules(buffer, 1, ref realNum));
				Assert.Equal(1, realNum);
				Def.GW_PF_MODULE_INFO info =
					(Def.GW_PF_MODULE_INFO)Marshal.PtrToStructure(buffer, typeof(Def.GW_PF_MODULE_INFO));
				Assert.Equal((int)moduleId, info.nModuleID);
				Assert.Equal("TcpClientModule", SevGatewayRuntime.FixedString(info.pModuleName));
				Assert.Equal("TCP客户端", SevGatewayRuntime.FixedString(info.pModuleDisplayName));
			}
			finally
			{
				Marshal.FreeHGlobal(buffer);
			}

			Assert.Equal(0, NativeMethods.GW_PF_DeleteModule(moduleId));
			realNum = -1;
			// 空表时 arraySize(0) 不小于条数(0)，按原厂两段式口径直接成功且 realNum=0。
			Assert.Equal(0, NativeMethods.GW_PF_GetAllModules(IntPtr.Zero, 0, ref realNum));
			Assert.Equal(0, realNum);
		});
	}

	[Fact]
	public void Loopback_ModuleParam_RoundTrips()
	{
		WithServer((port) =>
		{
			Assert.Equal(0, NativeMethods.GW_PF_Init(false, "127.0.0.1", port));
			uint moduleId = 0;
			Assert.Equal(0, NativeMethods.GW_PF_AddModule("TcpClientModule", "TCP客户端", ref moduleId));

			IntPtr written = CreateParamList(("TargetIP", "192.168.1.10"), ("TargetPort", "6000"));
			try
			{
				Assert.Equal(0, NativeMethods.GW_PF_SetModuleParam(moduleId, written, -1));
			}
			finally
			{
				Marshal.FreeHGlobal(written);
			}

			IntPtr readBuffer = CreateParamList(("TargetIP", string.Empty), ("TargetPort", string.Empty));
			try
			{
				Assert.Equal(0, NativeMethods.GW_PF_GetModuleParam(moduleId, readBuffer, -1));
				Def.PARAM_VALUE_INFO_LIST list =
					(Def.PARAM_VALUE_INFO_LIST)Marshal.PtrToStructure(
						readBuffer, typeof(Def.PARAM_VALUE_INFO_LIST));
				Assert.Equal(2, list.nParamNum);
				Assert.Equal("192.168.1.10", SevGatewayRuntime.FixedString(list.stModuleParam[0].strParamValue));
				Assert.Equal("6000", SevGatewayRuntime.FixedString(list.stModuleParam[1].strParamValue));
			}
			finally
			{
				Marshal.FreeHGlobal(readBuffer);
			}
		});
	}

	[Fact]
	public void Loopback_AddressAndEventCommands_RoundTrip()
	{
		WithServer((port) =>
		{
			Assert.Equal(0, NativeMethods.GW_PF_Init(false, "127.0.0.1", port));
			uint moduleId = 0;
			Assert.Equal(0, NativeMethods.GW_PF_AddModule("TcpClientModule", "TCP客户端", ref moduleId));

			int addressId = 0;
			Assert.Equal(0, NativeMethods.GW_PF_AddModuleAddress(moduleId, "地址1", ref addressId));
			Assert.True(addressId > 0);

			int realNum = 0;
			int elementSize = Marshal.SizeOf(typeof(Def.ADDRESS_INFO));
			IntPtr buffer = Marshal.AllocHGlobal(elementSize);
			try
			{
				Assert.Equal(0, NativeMethods.GW_PF_GetModuleAllAddressInfo((int)moduleId, buffer, 1, ref realNum));
				Assert.Equal(1, realNum);
				Def.ADDRESS_INFO info = (Def.ADDRESS_INFO)Marshal.PtrToStructure(buffer, typeof(Def.ADDRESS_INFO));
				Assert.Equal(addressId, info.nAddressId);
				Assert.Equal("地址1", SevGatewayRuntime.FixedString(info.byDisplayName));
			}
			finally
			{
				Marshal.FreeHGlobal(buffer);
			}

			uint eventId = 0;
			Assert.Equal(0, NativeMethods.GW_PF_AddRecvEvent("事件1", ref eventId));
			Assert.True(eventId >= 1001);

			Def.EVENT_ID ids = default;
			ids.EventID = new int[990];
			ids.nReserved = new byte[64];
			Assert.Equal(0, NativeMethods.GW_PF_GetEventId(2, ref ids));
			Assert.Equal(1u, ids.nParamNum);
			Assert.Equal((int)eventId, ids.EventID[0]);
		});
	}

	[Fact]
	public void Loopback_ErrorCodePassThrough()
	{
		WithServer((port) =>
		{
			Assert.Equal(0, NativeMethods.GW_PF_Init(false, "127.0.0.1", port));

			// 模块不存在：引擎错误码必须原样透传（不是通道失败，也不是假成功）。
			IntPtr list = CreateParamList(("TargetIP", string.Empty));
			try
			{
				int code = NativeMethods.GW_PF_GetModuleParam(9999, list, -1);
				Assert.Equal(InvalidParam, code);
			}
			finally
			{
				Marshal.FreeHGlobal(list);
			}

			Def.MODULE_INFO info = default;
			Assert.Equal(InvalidParam, NativeMethods.GW_PF_GetModuleInfo(9999, ref info));
		});
	}

	[Fact]
	public void Loopback_InvalidJsonAndUnknownCommand_Rejected()
	{
		WithServer((port) =>
		{
			using TcpClient client = new TcpClient();
			client.Connect(IPAddress.Loopback, port);
			using NetworkStream stream = client.GetStream();
			using StreamReader reader = new StreamReader(stream, new UTF8Encoding(false));
			using StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

			// 非法 JSON：必须回显式错误应答，而不是静默丢包。
			writer.Write("{这不是 json\n");
			JsonObject response = SevGatewayWire.TryParse(reader.ReadLine(), out string parseError);
			Assert.Null(parseError);
			Assert.True(SevGatewayWire.TryReadHead(response, out SevGatewayWire.Head head, out _));
			Assert.Equal(SevGatewayWire.ErrorMalformedMessage, head.ErrorCode);

			// 未知命令码：同样是显式错误。
			writer.Write(SevGatewayWire.Serialize(
				SevGatewayWire.CreateRequest("NoSuchCommand", 9999, 42, new JsonObject())) + "\n");
			response = SevGatewayWire.TryParse(reader.ReadLine(), out parseError);
			Assert.Null(parseError);
			Assert.True(SevGatewayWire.TryReadHead(response, out head, out _));
			Assert.Equal(SevGatewayWire.ErrorUnknownCommand, head.ErrorCode);
			Assert.Equal(42, head.RequestId);
		});
	}

	[Fact]
	public void Loopback_PubPortIsListening()
	{
		WithServer((port) =>
		{
			using TcpClient pub = new TcpClient();
			pub.Connect(IPAddress.Loopback, port + 1);
			Assert.True(pub.Connected);
		});
	}

	[Fact]
	public void Loopback_PubBroadcastsDeviceData()
	{
		// 假设备：本机 TCP 服务端，网关 TcpClientModule 连上来后推一条数据。
		TcpListener device = new TcpListener(IPAddress.Loopback, 0);
		device.Start();
		try
		{
			int devicePort = ((IPEndPoint)device.LocalEndpoint).Port;
			WithServer((port) =>
			{
				Assert.Equal(0, NativeMethods.GW_PF_Init(false, "127.0.0.1", port));

				using ManualResetEventSlim received = new ManualResetEventSlim(false);
				byte[] receivedPayload = null;
				delegateResultCallBack callback = (moduleId, addressId, data, length, userData) =>
				{
					Assert.True(length > 0);
					byte[] copy = new byte[length];
					Marshal.Copy(data, copy, 0, length);
					receivedPayload = copy;
					received.Set();
				};
				Assert.Equal(0, NativeMethods.GW_PF_SetResultCallback(callback, IntPtr.Zero));

				// pub 订阅是独立线程：等它连上再触发设备数据，避免用例时序抖动。
				Assert.True(WaitForPubSubscriber(3000), "pub 订阅未在 3s 内建立");

				uint moduleId = 0;
				Assert.Equal(0, NativeMethods.GW_PF_AddModule("TcpClientModule", "TCP客户端", ref moduleId));
				Assert.Equal(0, SetSingleParam(moduleId, "TargetIP", "127.0.0.1"));
				Assert.Equal(0, SetSingleParam(moduleId, "TargetPort", devicePort.ToString()));
				Assert.Equal(0, SetSingleParam(moduleId, "ConnectState", "true"));

				using TcpClient deviceSide = device.AcceptTcpClient();
				{ var buf = Encoding.UTF8.GetBytes("ping-pub"); deviceSide.GetStream().Write(buf, 0, buf.Length); }
				deviceSide.GetStream().Flush();

				Assert.True(received.Wait(5000), "5s 内未收到 pub 设备数据推送");
				Assert.Equal("ping-pub", Encoding.UTF8.GetString(receivedPayload));
			});
		}
		finally
		{
			device.Stop();
		}
	}

	[Fact]
	public void Loopback_SerialList_RoundTrips()
	{
		WithServer((port) =>
		{
			Assert.Equal(0, NativeMethods.GW_PF_Init(false, "127.0.0.1", port));
			const int bufferSize = 4096;
			IntPtr buffer = Marshal.AllocHGlobal(bufferSize);
			try
			{
				int length = 0;
				Assert.Equal(0, NativeMethods.GW_PF_GetSerialList(buffer, bufferSize, ref length));
				Assert.InRange(length, 0, bufferSize);
				// 端口名之间以 \t 分隔（消费方 EnumEntryCOM 按 \t 切分）。
				byte[] payload = new byte[length];
				if (length > 0)
				{
					Marshal.Copy(buffer, payload, 0, length);
				}
				string text = Encoding.UTF8.GetString(payload);
				Assert.Equal(-1, text.IndexOf('\0'));
			}
			finally
			{
				Marshal.FreeHGlobal(buffer);
			}
		});
	}

	// ---------- 工具 ----------

	/// <summary>起一个真实的 cmd/pub 监听，执行用例后停监听并断开客户端。</summary>
	private static void WithServer(Action<int> body)
	{
		int port = ReservePortPair();
		SevGatewayRuntime.Instance.DeInit();
		Assert.Equal(0, SevGatewayEngine.Initialize("127.0.0.1", port));
		try
		{
			Assert.True(SevGatewayEngine.IsCmdListening);
			body(port);
		}
		finally
		{
			NativeMethods.GW_PF_DeInit();
			SevGatewayEngine.Shutdown();
		}
	}

	private static int ReservePortPair()
	{
		for (int attempt = 0; attempt < 64; attempt++)
		{
			int port = ReserveFreePort();
			if (port + 1 <= 65535 && IsPortFree(port + 1))
			{
				return port;
			}
		}
		throw new InvalidOperationException("找不到同时可用的 cmd/pub 端口对");
	}

	private static int ReserveFreePort()
	{
		TcpListener probe = new TcpListener(IPAddress.Loopback, 0);
		probe.Start();
		int port = ((IPEndPoint)probe.LocalEndpoint).Port;
		probe.Stop();
		return port;
	}

	private static bool IsPortFree(int port)
	{
		TcpListener probe = new TcpListener(IPAddress.Loopback, port);
		try
		{
			probe.Start();
			return true;
		}
		catch (SocketException)
		{
			return false;
		}
		finally
		{
			try
			{
				probe.Stop();
			}
			catch (SocketException)
			{
				// 探测端口释放失败不影响结论。
			}
		}
	}

	private static byte[] Fixed(string text, int size)
	{
		byte[] buffer = new byte[size];
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		Array.Copy(bytes, buffer, Math.Min(bytes.Length, size - 1));
		return buffer;
	}

	private static Def.GW_PF_PARAM_VALUE_INFO Param(string name, string value)
	{
		return new Def.GW_PF_PARAM_VALUE_INFO
		{
			strParamName = Fixed(name, 128),
			strParamValue = Fixed(value, 512),
			nReserved = new byte[128]
		};
	}

	private static int SetSingleParam(uint moduleId, string name, string value)
	{
		IntPtr list = CreateParamList((name, value));
		try
		{
			return NativeMethods.GW_PF_SetModuleParam(moduleId, list, -1);
		}
		finally
		{
			Marshal.FreeHGlobal(list);
		}
	}

	/// <summary>等 pub 订阅建立（最多 <paramref name="timeoutMilliseconds"/> 毫秒）。</summary>
	private static bool WaitForPubSubscriber(int timeoutMilliseconds)
	{
		System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
		while (watch.ElapsedMilliseconds < timeoutMilliseconds)
		{
			if (SevGatewayEngine.RpcServer.PubSubscriberCount > 0)
			{
				return true;
			}
			System.Threading.Thread.Sleep(20);
		}
		return SevGatewayEngine.RpcServer.PubSubscriberCount > 0;
	}

	/// <summary>构造调用方缓冲区形态的参数表（128 槽定长，与原厂结构一致）。</summary>
	private static IntPtr CreateParamList(params (string Name, string Value)[] items)
	{
		Def.PARAM_VALUE_INFO_LIST list = default;
		list.nParamNum = items?.Length ?? 0;
		list.stModuleParam = new Def.GW_PF_PARAM_VALUE_INFO[128];
		list.nReserved = new byte[128];
		for (int i = 0; i < 128; i++)
		{
			list.stModuleParam[i] = i < list.nParamNum
				? Param(items[i].Name, items[i].Value)
				: Param(string.Empty, string.Empty);
		}
		IntPtr buffer = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Def.PARAM_VALUE_INFO_LIST)));
		Marshal.StructureToPtr(list, buffer, false);
		return buffer;
	}
}
