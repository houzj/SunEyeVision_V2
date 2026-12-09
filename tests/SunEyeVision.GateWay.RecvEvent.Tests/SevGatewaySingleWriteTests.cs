using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.GateWay.Server;
using Xunit;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// T127：协议族单地址写（模块虚表 <c>+0x40</c> / mode 4 = <c>CMitsuModule::WriteBytes@0x180013020</c>）。
///
/// 原厂链路（Ghidra 12.1.4，ModbusModule.dll sha256 2db96666…）：
/// <list type="bullet">
/// <item><c>WriteBytes(this, buffer, length, addressId)</c>：未连接 → <c>0xE0000105</c>；
/// 地址节点不存在 → <c>0xE0000001</c>；否则 <c>CAddressNode::Write(node, mode=4, buffer, length, 0,0,0)</c>
/// （<c>0x180013105-0x1800131c6</c>）。</item>
/// <item><c>CAddressNode::Write@0x18000d970</c>：mode 3/4 把项数强制为 1（<c>0x18000da37-da4e</c>）；
/// mode 4 用 <c>Py_BuildValue("y#", buffer, length)</c> 生成一个 bytes 值（<c>0x18000de0c-de45</c>），
/// 再走与 <c>+0x48</c> 相同的 <c>WriteArrayAssembly(paramlist, values)</c>。</item>
/// </list>
/// 期望帧由**原厂随包脚本本体**跑出来（Python 3.12 直接 import 对应模块 .py 后调
/// <c>WriteArrayAssembly(paramlist, [bytes(...)])</c>），不是手算结果。
/// </summary>
public class SevGatewaySingleWriteTests
{
	// ---------- Modbus（ModbusModule.py:322-720） ----------

	[Fact]
	public void Modbus_WriteSingle_SingleRegister_MatchesVendorScript()
	{
		// 脚本调用：
		//   m.HandShake(["0","1","1","1"])  # paramlist[2]=1 → nCommunicationMode=1(TCP)
		//   m.WriteArrayAssembly(["1","1","1","1","1","1","1","100","10"], [b"\x00\x2a"])
		//   → 00000000000901100064000102002A
		FakeTransport transport = new FakeTransport();
		transport.Open();
		transport.Response = FromHex("000000000006011000640001"); // MBAP + 单元 + 0x10 + 地址 100 + 个数 1
		SevGatewayModuleEntry entry = Entry("ModbusModule", 2, ("2#SlaveMode", "1"), ("2#ProtocolType", "1"),
			("2#IntType", "1"), ("2#FloatSequence", "1"), ("2#DeviceId", "1"), ("2#RegisterAddress", "100"),
			("2#RegisterNum", "10"), ("2#OverTime", "50"));

		int code = new SevModbusDeviceDriver().WriteSingle(entry, transport, Bytes(0x00, 0x2A), 2);

		Assert.Equal(SevGatewayRuntime.Ok, code);
		Assert.Single(transport.Sent);
		Assert.Equal("00000000000901100064000102002A", Hex(transport.Sent[0]));
	}

	[Fact]
	public void Modbus_WriteSingle_NonByteValue_Rejected()
	{
		// mode 4 只生成 bytes；整数/浮点是 mode 1/2 的入参形态，本入口没有证据，必须拒绝。
		FakeTransport transport = new FakeTransport();
		transport.Open();
		SevGatewayModuleEntry entry = Entry("ModbusModule", 2, ("2#SlaveMode", "1"), ("2#RegisterAddress", "100"));

		int code = new SevModbusDeviceDriver().WriteSingle(entry, transport, Int(42), 2);

		Assert.Equal(SevGatewayRuntime.InvalidParam, code);
		Assert.Empty(transport.Sent);
	}

	[Fact]
	public void Modbus_WriteSingle_NotConnected_Rejected()
	{
		FakeTransport transport = new FakeTransport(); // 未 Open
		SevGatewayModuleEntry entry = Entry("ModbusModule", 2, ("2#SlaveMode", "1"), ("2#RegisterAddress", "100"));

		int code = new SevModbusDeviceDriver().WriteSingle(entry, transport, Bytes(0x00, 0x2A), 2);

		Assert.Equal(SevGatewayRuntime.ErrorDeviceNotReady, code);
		Assert.Empty(transport.Sent);
	}

	[Fact]
	public void Modbus_WriteSingle_DeviceLevelAddress_Rejected()
	{
		// 原厂 CAddressNode 取不到 → 0xE0000001（+0x40 必须有地址节点）。
		FakeTransport transport = new FakeTransport();
		transport.Open();
		SevGatewayModuleEntry entry = Entry("ModbusModule", 2, ("2#SlaveMode", "1"), ("2#RegisterAddress", "100"));

		int code = new SevModbusDeviceDriver().WriteSingle(entry, transport, Bytes(0x00, 0x2A), -1);

		Assert.Equal(SevGatewayRuntime.InvalidParam, code);
		Assert.Empty(transport.Sent);
	}

	[Fact]
	public void Modbus_WriteSingle_EmptyValue_Rejected()
	{
		FakeTransport transport = new FakeTransport();
		transport.Open();
		SevGatewayModuleEntry entry = Entry("ModbusModule", 2, ("2#SlaveMode", "1"), ("2#RegisterAddress", "100"));

		int code = new SevModbusDeviceDriver().WriteSingle(entry, transport, Bytes(), 2);

		Assert.Equal(SevGatewayRuntime.InvalidParam, code);
		Assert.Empty(transport.Sent);
	}

	// ---------- 欧姆龙 HostLink（OmronHostLinkSerialModule.py:105-208） ----------

	[Fact]
	public void HostLink_WriteSingle_MatchesVendorScript()
	{
		// 脚本调用：WriteArrayAssembly(["1","100","10","0","0","0","0"], [b"\x00\x2a"])
		//   → '@00FA00000000001028200640000012A000E*\r'（bytes 分支后一字节在前：00 2A → "2A00"）
		FakeTransport transport = new FakeTransport();
		transport.Open();
		transport.Response = BuildHostLinkAck();
		SevGatewayModuleEntry entry = Entry("OmronHostLinkSerialModule", 2, ("2#IntDataType", "1"),
			("2#SoftElementAddress", "100"), ("2#SoftElementNum", "10"), ("2#OverTime", "50"));

		int code = new SevOmronDeviceDriver().WriteSingle(entry, transport, Bytes(0x00, 0x2A), 2);

		Assert.Equal(SevGatewayRuntime.Ok, code);
		Assert.Single(transport.Sent);
		Assert.Equal("4030304641303030303030303030303130323832303036343030303030313241303030452A0D", Hex(transport.Sent[0]));
	}

	// ---------- 三菱 MC 3E/ASCII（MitsuModule.py:240-340） ----------

	[Fact]
	public void Mitsu_WriteSingle_SingleByte_MatchesVendorScript()
	{
		// 脚本调用：WriteArrayAssembly(["1","1","1","1","100","10","0","0"], [b"\x00\x2a"])
		//   → '500000FF03FF00' + '001C' + '0010' + '14010000' + 'D*000100' + '0001' + '2A00'
		bool ok = SevMitsuWriteFrame.TryBuildMc(1, 1, 1, 1, 100, 10,
			new List<SevSendValue> { Bytes(0x00, 0x2A) }, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("500000FF03FF00001C001014010000D*00010000012A00", Encoding.ASCII.GetString(frame));
	}

	// ---------- 默认接缝 ----------

	[Fact]
	public void DefaultDriver_WriteSingle_ExplicitlyRejected()
	{
		// 未取证族不得假装成功：基类默认拒绝。
		FakeTransport transport = new FakeTransport();
		transport.Open();
		SevGatewayModuleEntry entry = Entry("UnknownModule", 2);

		int code = new BareDriver().WriteSingle(entry, transport, Bytes(0x01), 2);

		Assert.Equal(SevGatewayRuntime.InvalidParam, code);
		Assert.Empty(transport.Sent);
	}

	// ---------- 辅助 ----------

	private static byte[] BuildHostLinkAck()
	{
		// 脚本 WritePrase 只看 [19:23]=="0000"；19 字符前缀 + 结束码 + 数据(空) + BCC + '*' + CR。
		string prefix = "@00FA00000000001010";
		Assert.Equal(19, prefix.Length);
		string body = prefix + "0000" + "00";
		byte bcc = 0;
		foreach (char c in body)
		{
			bcc ^= (byte)c;
		}
		return Encoding.ASCII.GetBytes(body + bcc.ToString("X2") + "*\r");
	}

	private static SevSendValue Bytes(params byte[] value) => new SevSendValue
	{
		Name = "b",
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE,
		Length = value.Length,
		Value = value
	};

	private static SevSendValue Int(int value) => new SevSendValue
	{
		Name = "i",
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
		Length = 4,
		Value = BitConverter.GetBytes(value)
	};

	private static string Hex(byte[] data)
	{
		StringBuilder builder = new StringBuilder(data.Length * 2);
		foreach (byte value in data)
		{
			builder.Append(value.ToString("X2"));
		}
		return builder.ToString();
	}

	private static byte[] FromHex(string hex)
	{
		byte[] bytes = new byte[hex.Length / 2];
		for (int i = 0; i < bytes.Length; i++)
		{
			bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
		}
		return bytes;
	}

	private static SevGatewayModuleEntry Entry(string name, int id, params (string Key, string Value)[] parameters)
	{
		SevGatewayModuleEntry entry = new SevGatewayModuleEntry { Id = id, Name = name };
		foreach ((string key, string value) in parameters)
		{
			entry.Params[key] = value;
		}
		return entry;
	}

	/// <summary>只记录发送字节，并在发送后把预置回包放进接收队列（不连真实设备）。</summary>
	private sealed class FakeTransport : SevGatewayTransport
	{
		internal readonly List<byte[]> Sent = new List<byte[]>();

		internal byte[] Response;

		internal override void Open()
		{
			SetOpen(true);
		}

		internal override void Close()
		{
			SetOpen(false);
		}

		protected override void SendCore(byte[] data)
		{
			Sent.Add((byte[])data.Clone());
			if (Response != null)
			{
				Enqueue(Response, Response.Length);
			}
		}
	}

	/// <summary>不覆写任何写接缝的驱动，用于验证基类默认拒绝。</summary>
	private sealed class BareDriver : SevGatewayDeviceDriver
	{
		internal override int Read(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
			int dataSize, out byte[] data)
		{
			data = null;
			return SevGatewayRuntime.InvalidParam;
		}
	}
}
