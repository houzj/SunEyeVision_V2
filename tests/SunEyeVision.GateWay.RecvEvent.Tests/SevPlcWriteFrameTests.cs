using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.GateWay.Server;
using Xunit;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// PLC 协议族写帧的字节级断言（不连真实设备）。
///
/// 证据：
/// <list type="bullet">
/// <item>S7 写帧/值编码：<c>SiemensS7S1200Module.py:250-391</c>（200 SMART 同函数 250-369）、
/// 应答 22 字节且末字节 0xFF（同文件 394-405）。</item>
/// <item>FINS 写帧：<c>OmronFinsTcpModule.py:179-367</c>；读帧 74-138；FINS/TCP 头与响应偏移 89-93/153-173。</item>
/// <item>原厂模块虚表：<c>SiemensS7S1200Module.dll</c>（sha256 2db966…dfe9）<c>CMitsuModule::vftable@0x1800c6cb8</c>
/// 的 +0x40=<c>0x180013020</c>(WriteBytes)、+0x48=<c>0x180013240</c>(WriteBlendData)。</item>
/// </list>
/// </summary>
public class SevPlcWriteFrameTests
{
	// ---------- S7 ----------

	[Fact]
	public void S7Write_Int16Dm_MatchesVendorFrame()
	{
		List<SevSendValue> values = new List<SevSendValue> { Int(42) };

		bool ok = SevS7WriteFrame.TryBuild(0x84, 1, 0, 1, 2, false, values, 1, out byte[] frame, out string error);

		Assert.True(ok, error);
		byte[] expected =
		{
			0x03, 0x00, 0x00, 0x25,             // TPKT：37 字节
			0x02, 0xF0, 0x80,                   // COTP DT
			0x32, 0x01, 0x00, 0x00, 0x00, 0x01, // S7：协议 0x32、Job、PDU 引用 1
			0x00, 0x0E, 0x00, 0x06,             // 参数长 14、数据长 6（4 字节项头 + 2 字节值）
			0x05, 0x01,                         // Write Var、1 项
			0x12, 0x0A, 0x10, 0x02,             // 变量规格 / S7ANY / 传输尺寸 BYTE
			0x00, 0x02, 0x00, 0x01, 0x84,       // 长度=2 字节、DB=1、区域 0x84
			0x00, 0x00, 0x00,                   // 起始 bit 0
			0x00, 0x04, 0x00, 0x10,             // 数据项头：字写、bit 长度 16
			0x00, 0x2A                          // 42 大端
		};
		Assert.Equal(expected, frame);
	}

	[Fact]
	public void S7Write_BoolM_UsesBitDataHeaderAndDbAddress()
	{
		// M 区：起始 bit = DB*8（DB=1 → bit 8），OffsetNum 不参与。
		List<SevSendValue> values = new List<SevSendValue> { Int(1) };

		bool ok = SevS7WriteFrame.TryBuild(0x83, 0, 8, 3, 1, false, values, 1, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal(0x24, frame[3]);         // 36 字节
		Assert.Equal(0x01, frame[22]);        // 传输尺寸 BIT
		Assert.Equal(new byte[] { 0x00, 0x01 }, new[] { frame[23], frame[24] }); // 长度字段 1
		Assert.Equal(0x83, frame[27]);        // 区域 M
		Assert.Equal(new byte[] { 0x00, 0x00, 0x08 }, new[] { frame[28], frame[29], frame[30] });
		Assert.Equal(new byte[] { 0x00, 0x03, 0x00, 0x08 }, new[] { frame[31], frame[32], frame[33], frame[34] });
		Assert.Equal(0x01, frame[35]);
	}

	[Fact]
	public void S7Write_TwoBools_Rejected()
	{
		List<SevSendValue> values = new List<SevSendValue> { Int(1), Int(0) };

		bool ok = SevS7WriteFrame.TryBuild(0x83, 0, 8, 3, 1, false, values, 1, out _, out string error);

		Assert.False(ok);
		Assert.Contains("只能写一个", error);
	}

	[Fact]
	public void S7Write_DataLenTooSmall_Rejected()
	{
		// 原厂脚本 368-369 行：实际写入字节数 > DataLen 返回空帧。
		List<SevSendValue> values = new List<SevSendValue> { Int(42) };

		bool ok = SevS7WriteFrame.TryBuild(0x84, 1, 0, 1, 1, false, values, 1, out _, out string error);

		Assert.False(ok);
		Assert.Contains("DataLen", error);
	}

	[Fact]
	public void S7Write_Int32AndFloat_AreBigEndian()
	{
		List<SevSendValue> values = new List<SevSendValue>
		{
			new SevSendValue
			{
				Name = "i32",
				Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
				Length = 4,
				Value = new byte[] { 0x04, 0x03, 0x02, 0x01 } // BitConverter 小端 → 0x01020304
			},
			new SevSendValue
			{
				Name = "f",
				Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT,
				Length = 4,
				Value = BitConverter.GetBytes(1.5f)
			}
		};

		bool ok = SevS7WriteFrame.TryBuild(0x84, 1, 0, 2, 8, false, values, 1, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal(new byte[] { 0x01, 0x02, 0x03, 0x04, 0x3F, 0xC0, 0x00, 0x00 },
			new[] { frame[35], frame[36], frame[37], frame[38], frame[39], frame[40], frame[41], frame[42] });
	}

	[Fact]
	public void S7Write_StringS1200_HasTwoLengthPrefixes()
	{
		SevSendValue text = new SevSendValue
		{
			Name = "s",
			Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING,
			Length = 2,
			Value = Encoding.ASCII.GetBytes("AB")
		};

		bool ok = SevS7WriteFrame.TryBuild(0x84, 1, 0, 1, 10, false, new List<SevSendValue> { text }, 1,
			out byte[] frame, out string error);

		Assert.True(ok, error);
		// 1200 布局：DataLen(10) + 长度(2) + "AB"
		Assert.Equal(new byte[] { 10, 2, (byte)'A', (byte)'B' },
			new[] { frame[35], frame[36], frame[37], frame[38] });
		Assert.Equal(0x00, frame[33]);
		Assert.Equal(0x20, frame[34]); // bit 长度 32
	}

	[Fact]
	public void S7Ack_TwentyTwoBytesWithFF_Accepted()
	{
		byte[] ack =
		{
			0x03, 0x00, 0x00, 0x16,
			0x02, 0xF0, 0x80,
			0x32, 0x03, 0x00, 0x00, 0x00, 0x01,
			0x00, 0x02, 0x00, 0x01,
			0x00, 0x00,             // Ack_Data 错误类/错误码
			0x05, 0x01,             // 参数区
			0xFF                    // 返回码
		};

		bool ok = SevS7WriteFrame.TryParseAck(ack, 1, out string error);

		Assert.True(ok, error);
	}

	[Fact]
	public void S7Ack_NonFFReturnCode_Rejected()
	{
		byte[] ack =
		{
			0x03, 0x00, 0x00, 0x16,
			0x02, 0xF0, 0x80,
			0x32, 0x03, 0x00, 0x00, 0x00, 0x01,
			0x00, 0x02, 0x00, 0x01,
			0x00, 0x00,
			0x05, 0x01,
			0x05
		};

		bool ok = SevS7WriteFrame.TryParseAck(ack, 1, out string error);

		Assert.False(ok);
		Assert.Contains("返回码", error);
	}

	// ---------- FINS ----------

	[Fact]
	public void FinsRead_UsesOneByteAreaAndThreeByteAddress()
	{
		byte[] frame = SevFinsFrame.BuildRead(0x82, 100, 2, 0x64, 0x55, 0x07);

		byte[] expected =
		{
			0x80, 0x00, 0x02, 0x00, 0x64, 0x00, 0x00, 0x55, 0x00, 0x07,
			0x01, 0x01,
			0x82,
			0x00, 0x64, 0x00,
			0x00, 0x02
		};
		Assert.Equal(expected, frame);
	}

	[Fact]
	public void FinsWrite_Int16Sequence4_IsBigEndian()
	{
		bool ok = SevFinsFrame.TryBuildWrite(0x82, 100, 1, 4, new List<SevSendValue> { Int(42) },
			0x64, 0x55, 0x07, out byte[] fins, out int points, out string error);

		Assert.True(ok, error);
		Assert.Equal(1, points);
		byte[] expected =
		{
			0x80, 0x00, 0x02, 0x00, 0x64, 0x00, 0x00, 0x55, 0x00, 0x07,
			0x01, 0x02,
			0x82,
			0x00, 0x64, 0x00,
			0x00, 0x01,
			0x00, 0x2A
		};
		Assert.Equal(expected, fins);

		byte[] tcp = SevFinsFrame.WrapTcp(fins);
		Assert.Equal(new byte[] { 0x46, 0x49, 0x4E, 0x53 }, new[] { tcp[0], tcp[1], tcp[2], tcp[3] });
		Assert.Equal(8 + fins.Length, (tcp[4] << 24) | (tcp[5] << 16) | (tcp[6] << 8) | tcp[7]);
		Assert.Equal(2, (tcp[8] << 24) | (tcp[9] << 16) | (tcp[10] << 8) | tcp[11]);
		Assert.Equal(0, (tcp[12] << 24) | (tcp[13] << 16) | (tcp[14] << 8) | tcp[15]);
		byte[] copied = new byte[fins.Length];
		Array.Copy(tcp, 16, copied, 0, fins.Length);
		Assert.Equal(fins, copied);
	}

	[Fact]
	public void FinsWrite_Int32SequenceOrders()
	{
		byte[] expectedSeq1 = { 0x01, 0x02, 0x03, 0x04 };
		byte[] expectedSeq2 = { 0x02, 0x01, 0x04, 0x03 };
		byte[] expectedSeq3 = { 0x04, 0x03, 0x02, 0x01 };
		byte[] expectedSeq4 = { 0x03, 0x04, 0x01, 0x02 };
		byte[][] expected = { expectedSeq1, expectedSeq2, expectedSeq3, expectedSeq4 };

		for (int sequence = 1; sequence <= 4; sequence++)
		{
			bool ok = SevFinsFrame.TryBuildWrite(0x82, 0, 2, sequence, new List<SevSendValue> { Int(0x01020304) },
				1, 1, 1, out byte[] fins, out int points, out string error);
			Assert.True(ok, error);
			Assert.Equal(2, points);
			Assert.Equal(expected[sequence - 1], new[] { fins[18], fins[19], fins[20], fins[21] });
		}
	}

	[Fact]
	public void FinsWrite_FloatSequenceOrders()
	{
		byte[] expectedSeq1 = { 0x3F, 0xC0, 0x00, 0x00 };
		byte[] expectedSeq2 = { 0xC0, 0x3F, 0x00, 0x00 };
		byte[] expectedSeq3 = { 0x00, 0x00, 0xC0, 0x3F };
		byte[] expectedSeq4 = { 0x00, 0x00, 0x3F, 0xC0 };
		byte[][] expected = { expectedSeq1, expectedSeq2, expectedSeq3, expectedSeq4 };

		for (int sequence = 1; sequence <= 4; sequence++)
		{
			SevSendValue value = new SevSendValue
			{
				Name = "f",
				Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT,
				Length = 4,
				Value = BitConverter.GetBytes(1.5f)
			};
			bool ok = SevFinsFrame.TryBuildWrite(0x82, 0, 2, sequence, new List<SevSendValue> { value },
				1, 1, 1, out byte[] fins, out int points, out string error);
			Assert.True(ok, error);
			Assert.Equal(2, points);
			Assert.Equal(expected[sequence - 1], new[] { fins[18], fins[19], fins[20], fins[21] });
		}
	}

	[Fact]
	public void FinsWrite_Bool_UsesBitAreaAndOneBytePerValue()
	{
		bool ok = SevFinsFrame.TryBuildWrite(0x02, 10, 3, 4, new List<SevSendValue> { Int(1), Int(0) },
			0x64, 0x55, 0x07, out byte[] fins, out int points, out string error);

		Assert.True(ok, error);
		Assert.Equal(2, points);
		Assert.Equal(0x02, fins[12]);            // DM Bit
		Assert.Equal(new byte[] { 0x00, 0x0A, 0x00 }, new[] { fins[13], fins[14], fins[15] });
		Assert.Equal(new byte[] { 0x00, 0x02 }, new[] { fins[16], fins[17] });
		Assert.Equal(new byte[] { 0x01, 0x00 }, new[] { fins[18], fins[19] });
	}

	[Fact]
	public void FinsWrite_BoolWithFloat_Rejected()
	{
		SevSendValue value = new SevSendValue
		{
			Name = "f",
			Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT,
			Length = 4,
			Value = BitConverter.GetBytes(1.5f)
		};

		bool ok = SevFinsFrame.TryBuildWrite(0x02, 0, 3, 4, new List<SevSendValue> { value },
			1, 1, 1, out _, out _, out string error);

		Assert.False(ok);
		Assert.Contains("BOOL", error);
	}

	[Fact]
	public void FinsResponse_EndCodeZero_Accepted()
	{
		byte[] body =
		{
			0x80, 0x00, 0x02, 0x00, 0x64, 0x00, 0x00, 0x55, 0x00, 0x07,
			0x01, 0x02,
			0x00, 0x00
		};

		Assert.True(SevFinsFrame.TryParseBody(body, 0, 0x01, 0x02, out string error), error);
	}

	[Fact]
	public void FinsResponse_NonZeroEndCode_Rejected()
	{
		byte[] body =
		{
			0x80, 0x00, 0x02, 0x00, 0x64, 0x00, 0x00, 0x55, 0x00, 0x07,
			0x01, 0x02,
			0x11, 0x01
		};

		bool ok = SevFinsFrame.TryParseBody(body, 0, 0x01, 0x02, out string error);

		Assert.False(ok);
		Assert.Contains("0x1101", error);
	}

	// ---------- 驱动入口：非法参数/未连接/不支持写模式 ----------

	[Fact]
	public void S7SendValues_NoAddress_Rejected()
	{
		FakeTransport transport = new FakeTransport();
		transport.Open();
		SevGatewayModuleEntry entry = Entry("SiemensS7S1200Module", 1, ("-1#Communicationmode", "1"));

		int code = new SevS7DeviceDriver().SendValues(entry, transport, new List<SevSendValue> { Int(1) }, ";", -1);

		Assert.Equal(SevGatewayRuntime.InvalidParam, code);
		Assert.Empty(transport.Sent);
	}

	[Fact]
	public void S7SendValues_NotConnected_ReturnsDeviceNotReady()
	{
		SevGatewayModuleEntry entry = Entry("SiemensS7S1200Module", 1);

		int code = new SevS7DeviceDriver().SendValues(entry, new FakeTransport(), new List<SevSendValue> { Int(1) }, ";", 2);

		Assert.Equal(SevGatewayRuntime.ErrorDeviceNotReady, code);
	}

	[Fact]
	public void CipSendValues_UnsupportedWriteMode()
	{
		FakeTransport transport = new FakeTransport();
		transport.Open();
		SevGatewayModuleEntry entry = Entry("OmronCIPModule", 1);

		int code = new SevOmronDeviceDriver().SendValues(entry, transport, new List<SevSendValue> { Int(1) }, ";", 2);

		Assert.Equal(-0x1ffffff9, code); // 0xE0000007
		Assert.Empty(transport.Sent);
	}

	[Fact]
	public void FinsSendValues_UnknownDataType_Rejected()
	{
		FakeTransport transport = new FakeTransport();
		transport.Open();
		SevGatewayModuleEntry entry = Entry("OmronFinsTcpModule", 1, ("2#IntDataType", "4"));

		int code = new SevOmronDeviceDriver().SendValues(entry, transport, new List<SevSendValue> { Int(1) }, ";", 2);

		Assert.Equal(SevGatewayRuntime.InvalidParam, code);
		Assert.Empty(transport.Sent);
	}

	[Fact]
	public void S7Write_8BitOutOfRange_RejectedInsteadOfTruncated()
	{
		// 原厂脚本对 8bit 走 to_bytes(1, signed=False)：300 会抛错使整帧失败，不能截断成 44。
		List<SevSendValue> values = new List<SevSendValue> { Int(300) };

		bool ok = SevS7WriteFrame.TryBuild(0x84, 1, 0, 4, 1, false, values, 1, out _, out string error);

		Assert.False(ok);
		Assert.Contains("0..255", error);
	}

	private static SevSendValue Int(int value)
	{
		return new SevSendValue
		{
			Name = "v",
			Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
			Length = 4,
			Value = BitConverter.GetBytes(value)
		};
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

	/// <summary>只记录发送字节、可标记已连接的测试传输（不连真实设备）。</summary>
	private sealed class FakeTransport : SevGatewayTransport
	{
		internal readonly List<byte[]> Sent = new List<byte[]>();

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
		}
	}
}
