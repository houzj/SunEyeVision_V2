using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SunEyeVision.GateWay.Server;
using Xunit;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// Modbus 批量写（原厂 <c>ModbusModule.py:WriteArrayAssembly</c> / <c>WritePrase</c>，
/// 原生入口 <c>CMitsuModule::WriteBlendData@0x180013240</c>）。
/// 该 .py 是原厂随包脚本：FC 固定 0x10、起始 RegisterAddress、个数由值推导、
/// 超过 RegisterNum 组空帧、回包校验 CRC/LRC 与地址回显。
/// </summary>
public class SevModbusBatchWriteTests
{
	private static SevSendValue Int(string name, int value) => new SevSendValue
	{
		Name = name,
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
		Length = 4,
		Value = BitConverter.GetBytes(value)
	};

	private static SevSendValue Float(string name, float value) => new SevSendValue
	{
		Name = name,
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT,
		Length = 4,
		Value = BitConverter.GetBytes(value)
	};

	private static SevSendValue Text(string name, string value) => new SevSendValue
	{
		Name = name,
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING,
		Length = Encoding.UTF8.GetByteCount(value),
		Value = Encoding.UTF8.GetBytes(value)
	};

	private static SevSendValue Bytes(string name, params byte[] value) => new SevSendValue
	{
		Name = name,
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE,
		Length = value.Length,
		Value = value
	};

	[Fact]
	public void Payload_Int16_OneRegister_BigEndian()
	{
		bool ok = SevModbusFrame.TryBuildWritePayload(
			new List<SevSendValue> { Int("a", 0x1234) }, 1, 1, out byte[] payload, out int count, out string error);

		Assert.True(ok, error);
		Assert.Equal(1, count);
		Assert.Equal(new byte[] { 0x12, 0x34 }, payload);
	}

	[Fact]
	public void Payload_Int16_OutOfRange_FailsWholeFrame()
	{
		// 原厂：value > 65535 或 value < -32768 时整帧返回空。
		bool ok = SevModbusFrame.TryBuildWritePayload(
			new List<SevSendValue> { Int("a", 70000) }, 1, 1, out _, out _, out string error);

		Assert.False(ok);
		Assert.Contains("int16", error);
	}

	[Fact]
	public void Payload_Int32_TakesTwoRegisters_WithSequence()
	{
		bool ok = SevModbusFrame.TryBuildWritePayload(
			new List<SevSendValue> { Int("a", 0x01020304) }, 2, 2, out byte[] payload, out int count, out string error);

		Assert.True(ok, error);
		Assert.Equal(2, count);
		// 序列 2 = [1,0,3,2]：大端 01 02 03 04 → 02 01 04 03
		Assert.Equal(new byte[] { 0x02, 0x01, 0x04, 0x03 }, payload);
	}

	[Fact]
	public void Payload_Float_IsBigEndianWithSequence()
	{
		bool ok = SevModbusFrame.TryBuildWritePayload(
			new List<SevSendValue> { Float("f", 1.5f) }, 1, 1, out byte[] payload, out int count, out string error);

		Assert.True(ok, error);
		Assert.Equal(2, count);
		Assert.Equal(new byte[] { 0x3F, 0xC0, 0x00, 0x00 }, payload);
	}

	[Fact]
	public void Payload_StringAndBytes_PadOddLength()
	{
		bool ok = SevModbusFrame.TryBuildWritePayload(
			new List<SevSendValue> { Text("s", "abc"), Bytes("b", 0x01, 0x02, 0x03) },
			1, 1, out byte[] payload, out int count, out string error);

		Assert.True(ok, error);
		// "abc" → ab c0（2 寄存器）；01 02 03 → 0102 0300（2 寄存器）
		Assert.Equal(4, count);
		Assert.Equal(new byte[] { 0x61, 0x62, 0x63, 0x00, 0x01, 0x02, 0x03, 0x00 }, payload);
	}

	[Fact]
	public void RtuRequest_FunctionIsAlways0x10()
	{
		byte[] payload = { 0x00, 0x2A };
		byte[] request = SevModbusFrame.BuildWriteMultiRequest(1, 0x0001, payload, false);

		Assert.Equal(11, request.Length);
		Assert.Equal(new byte[] { 0x01, 0x10, 0x00, 0x01, 0x00, 0x01, 0x02, 0x00, 0x2A },
			request.Take(9).ToArray());

		// 回包不带 CRC（或 CRC 不符）时必须判为失败，由调用方转 0xE0000018。
		byte[] responseWithoutCrc = { 0x01, 0x10, 0x00, 0x01, 0x00, 0x01, 0x00, 0x00 };
		Assert.False(SevModbusFrame.TryParseWriteResponse(
			responseWithoutCrc, responseWithoutCrc.Length, 1, 0x0001, 1, false));
	}

	[Fact]
	public void TcpRequest_MbapHeader_UsesTransactionZeroAndDerivedLength()
	{
		byte[] payload = { 0x00, 0x2A, 0x00, 0x07 };
		byte[] request = SevModbusFrame.BuildWriteMultiRequestTcp(0, 1, 0x0010, payload);

		Assert.Equal(17, request.Length);
		Assert.Equal(new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x0B, 0x01, 0x10, 0x00, 0x10, 0x00, 0x02, 0x04 },
			request.Take(13).ToArray());
		Assert.Equal(payload, request.Skip(13).ToArray());
	}

	[Fact]
	public void TcpResponse_ParsesEchoedAddressAndCount()
	{
		// 响应：事务 0、协议 0、长度 6、单元 1、FC 0x10、起始 0x0010、数量 1。
		byte[] response = { 0x00, 0x00, 0x00, 0x00, 0x00, 0x06, 0x01, 0x10, 0x00, 0x10, 0x00, 0x01 };

		Assert.True(SevModbusFrame.TryParseWriteResponseTcp(response, response.Length, 0, 1, 0x0010, 1));
		Assert.False(SevModbusFrame.TryParseWriteResponseTcp(response, response.Length, 0, 1, 0x0010, 2));

		// 异常响应（功能码最高位置 1）不得当作成功。
		byte[] exception = { 0x00, 0x00, 0x00, 0x00, 0x00, 0x03, 0x01, 0x90, 0x02 };
		Assert.False(SevModbusFrame.TryParseWriteResponseTcp(exception, exception.Length, 0, 1, 0x0010, 1));
	}

	[Fact]
	public void Payload_AllEmptyStrings_StillBuildsZeroRegisterFrame()
	{
		// 原厂 ModbusModule.py 对全空值仍会组出「0 个寄存器」的帧并发送，不抛异常。
		bool ok = SevModbusFrame.TryBuildWritePayload(
			new List<SevSendValue> { Text("s", string.Empty) }, 1, 1,
			out byte[] payload, out int count, out string error);

		Assert.True(ok, error);
		Assert.Equal(0, count);
		Assert.Empty(payload);

		byte[] request = SevModbusFrame.BuildWriteMultiRequest(1, 0x0010, payload, false);
		Assert.Equal(new byte[] { 0x01, 0x10, 0x00, 0x10, 0x00, 0x00, 0x00 }, request.Take(7).ToArray());
		Assert.Equal(9, request.Length);

		byte[] tcp = SevModbusFrame.BuildWriteMultiRequestTcp(0, 1, 0x0010, payload);
		Assert.Equal(new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x07, 0x01, 0x10, 0x00, 0x10, 0x00, 0x00, 0x00 },
			tcp.Take(13).ToArray());
	}

	[Fact]
	public void Payload_EmptyValues_Fails()
	{
		bool ok = SevModbusFrame.TryBuildWritePayload(
			new List<SevSendValue>(), 1, 1, out _, out _, out string error);

		Assert.False(ok);
		Assert.Contains("0xE0000018", error);
	}
}
