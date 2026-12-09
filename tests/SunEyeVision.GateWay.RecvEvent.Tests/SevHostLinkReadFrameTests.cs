using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.GateWay.Server;
using Xunit;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// T124：欧姆龙 HostLink 串口（<c>OmronHostLinkSerialModule</c>）的 FA000 读帧与读回包解析。
///
/// 期望字节全部由**原厂随包脚本本体**跑出来（Python 3.12 直接 import
/// <c>C:\Program Files\VisionMaster4.4.0\Applications\ModuleProxy\x64\Module\OmronHostLinkSerialModule\OmronHostLinkSerialModule.py</c>，
/// 调 <c>ReadAssembly(paramlist)</c> / <c>ReadPrase(paramlist, RecvData)</c>），不是手算结果：
/// <code>
/// spec = importlib.util.spec_from_file_location("omron_hostlink", r"...\OmronHostLinkSerialModule.py")
/// m = importlib.util.module_from_spec(spec); spec.loader.exec_module(m)
/// m.ReadAssembly(["1", "100", "2", "0", "0", "0", "0"])   # -> '@00FA00000000001018200640000027D*\r'
/// </code>
/// 回包由「19 字符前缀 + 结束码 + 数据 + BCC(2) + '*' + CR」构造后交给脚本 <c>ReadPrase</c>：
/// 脚本只按 96 行 <c>RecvData[19:23]</c> 判结束码、98 行 <c>RecvData[23:23+nDataLen]</c> 取数据，
/// 前缀内容不参与解析，故用例里前缀按请求头回显形态补足 19 字符，断言点落在偏移与解码结果上。
/// </summary>
public class SevHostLinkReadFrameTests
{
	[Fact]
	public void ReadFrame_Default_MatchesVendorReadAssembly()
	{
		// 脚本调用：ReadAssembly(["1","100","2","0","0","0","0"]) → 34 字符
		// '@00FA000' + station(00) + PLC(00) + VM(00) + DEV(00) + '0101' + '82' + '0064' + '00' + '0002' + BCC(7D) + '*\r'
		bool ok = SevHostLinkWriteFrame.TryBuildRead(0, 100, 2, 0, 0, 0, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("40303046413030303030303030303031303138323030363430303030303237442A0D", Hex(frame));
	}

	[Fact]
	public void ReadFrame_MaxAddressAndRegisters_MatchesVendorReadAssembly()
	{
		// 脚本调用：ReadAssembly(["2","65535","128","17","1","2","3"]) → '@11FA000010203010182FFFF00008075*\r'
		bool ok = SevHostLinkWriteFrame.TryBuildRead(17, 65535, 128, 1, 2, 3, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("40313146413030303031303230333031303138324646464630303030383037352A0D", Hex(frame));
	}

	[Fact]
	public void ReadFrame_StationAndPlcLimits_MatchVendorReadAssembly()
	{
		// 脚本调用：ReadAssembly(["1","0","1","31","255","0","0"]) → '@1FFA000FF000001018200000000010B*\r'
		bool ok = SevHostLinkWriteFrame.TryBuildRead(31, 0, 1, 255, 0, 0, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("40314646413030304646303030303031303138323030303030303030303130422A0D", Hex(frame));
	}

	[Fact]
	public void ReadFrame_Int32_DoesNotDoubleRegisters()
	{
		// 脚本 54 行把 IntDataType 注释掉、73 行直接用 SoftElementNum 当寄存器个数：
		// ReadAssembly(["2","200","2","0","0","0","0"]) 与 16bit 同样发 '0002'，不是 '0004'。
		bool ok = SevHostLinkWriteFrame.TryBuildRead(0, 200, 2, 0, 0, 0, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("40303046413030303030303030303031303138323030433830303030303230342A0D", Hex(frame));
	}

	[Fact]
	public void ReadFrame_OutOfRangeFields_Rejected()
	{
		// 脚本 64/66-68 行用 '{:02X}' 编码站号与 PLC/上位机/设备号，>0xFF 会撑宽字段。
		Assert.False(SevHostLinkWriteFrame.TryBuildRead(0x100, 100, 1, 0, 0, 0, out _, out string stationError));
		Assert.Contains("StationNum", stationError);

		Assert.False(SevHostLinkWriteFrame.TryBuildRead(0, 100, 1, 0x100, 0, 0, out _, out string plcError));
		Assert.Contains("PLCNum", plcError);

		// 脚本 71 行用 '{:04X}' 编码地址。
		Assert.False(SevHostLinkWriteFrame.TryBuildRead(0, 0x10000, 1, 0, 0, 0, out _, out string addressError));
		Assert.Contains("SoftElementAddress", addressError);

		// 脚本 73 行用 '{:04X}' 编码寄存器个数。
		Assert.False(SevHostLinkWriteFrame.TryBuildRead(0, 100, 0, 0, 0, 0, out _, out string countError));
		Assert.Contains("SoftElementNum", countError);
	}

	[Fact]
	public void ReadResponse_ParsesScriptOffsets()
	{
		// 回包（19 字符前缀 + "0000" + 数据 "002AFFFF" + BCC '34' + "*\r"）：
		// 脚本 ReadPrase(["1","100","2","0","0","0","0"], RecvData) → b'002AFFFF'（ASCII 十六进制文本），
		// 本侧按每 2 字符 1 字节解成寄存器字节。
		byte[] frame = FromHex("4030304641303030303030303030303130313030303030303032414646464633342A0D");

		bool ok = SevHostLinkWriteFrame.TryParseReadResponse(frame, frame.Length, 2, out byte[] data, out string error);

		Assert.True(ok, error);
		Assert.Equal("002AFFFF", Hex(data));
	}

	[Fact]
	public void ReadResponse_LowercaseHex_Accepted()
	{
		// PLC 回小写十六进制时同样解码（脚本只按字符切片，不区分大小写）。
		byte[] frame = BuildResponse(0, 100, 2, "0000", "abcdef01");

		bool ok = SevHostLinkWriteFrame.TryParseReadResponse(frame, frame.Length, 2, out byte[] data, out string error);

		Assert.True(ok, error);
		Assert.Equal("ABCDEF01", Hex(data));
	}

	[Fact]
	public void ReadResponse_NonZeroEndCode_Rejected()
	{
		// 脚本 ReadPrase 对结束码 "1101" 返回空串（96 行不满足 b'0000'）。
		byte[] frame = FromHex("403030464130303030303030303030313031303131303134362A0D");

		Assert.False(SevHostLinkWriteFrame.TryParseReadResponse(frame, frame.Length, 2, out _, out string error));
		Assert.Contains("1101", error);
	}

	[Fact]
	public void ReadResponse_ShortData_Rejected()
	{
		// 结束码正常但只有 1 个寄存器的数据（"002A"），少于 2 个寄存器应得的 8 字符。
		byte[] frame = BuildResponse(0, 100, 2, "0000", "002A");

		Assert.False(SevHostLinkWriteFrame.TryParseReadResponse(frame, frame.Length, 2, out _, out string error));
		Assert.Contains("少于", error);
	}

	[Fact]
	public void ReadResponse_TooShort_Rejected()
	{
		byte[] frame = Encoding.ASCII.GetBytes("@00FA000000000010100");

		Assert.False(SevHostLinkWriteFrame.TryParseReadResponse(frame, frame.Length, 2, out _, out string error));
		Assert.Contains("27", error);
	}

	[Fact]
	public void ReadResponse_NonHexData_Rejected()
	{
		byte[] frame = BuildResponse(0, 100, 2, "0000", "00ZZFFFF");

		Assert.False(SevHostLinkWriteFrame.TryParseReadResponse(frame, frame.Length, 2, out _, out string error));
		Assert.Contains("十六进制", error);
	}

	[Fact]
	public void DriverRead_SendsVendorFrame_ThenDecodesWords()
	{
		FakeTransport transport = new FakeTransport();
		transport.Open();
		transport.Response = FromHex("4030304641303030303030303030303130313030303030303032414646464633342A0D");
		SevGatewayModuleEntry entry = Entry("OmronHostLinkSerialModule", 2, ("2#IntDataType", "1"),
			("2#SoftElementAddress", "100"), ("2#SoftElementNum", "2"), ("2#OverTime", "50"));

		int code = new SevOmronDeviceDriver().ReadHostLink(entry, transport, 2, 4, out byte[] data);

		Assert.Equal(SevGatewayRuntime.Ok, code);
		Assert.Single(transport.Sent);
		// 与 ReadAssembly(["1","100","2","0","0","0","0"]) 的 34 字符逐字节一致。
		Assert.Equal("40303046413030303030303030303031303138323030363430303030303237442A0D", Hex(transport.Sent[0]));
		Assert.Equal("002AFFFF", Hex(data));
	}

	[Fact]
	public void Read_DispatchByModuleName_UsesHostLinkFrame()
	{
		// HostLink 的 FA000 帧与承载无关，Read 按模块名分派（同一 FakeTransport 不是串口也走 HostLink）。
		FakeTransport transport = new FakeTransport();
		transport.Open();
		transport.Response = FromHex("4030304641303030303030303030303130313030303030303032414646464633342A0D");
		SevGatewayModuleEntry entry = Entry("OmronHostLinkSerialModule", 2, ("2#IntDataType", "1"),
			("2#SoftElementAddress", "100"), ("2#SoftElementNum", "2"), ("2#OverTime", "50"));

		int code = new SevOmronDeviceDriver().Read(entry, transport, 2, 4, out byte[] data);

		Assert.Equal(SevGatewayRuntime.Ok, code);
		Assert.Single(transport.Sent);
		Assert.Equal("40303046413030303030303030303031303138323030363430303030303237442A0D", Hex(transport.Sent[0]));
		Assert.Equal("002AFFFF", Hex(data));
	}

	[Fact]
	public void DriverRead_NonZeroEndCode_FailsWithoutTruncatedData()
	{
		FakeTransport transport = new FakeTransport();
		transport.Open();
		transport.Response = FromHex("403030464130303030303030303030313031303131303134362A0D");
		SevGatewayModuleEntry entry = Entry("OmronHostLinkSerialModule", 2, ("2#IntDataType", "1"),
			("2#SoftElementAddress", "100"), ("2#SoftElementNum", "2"), ("2#OverTime", "50"));

		int code = new SevOmronDeviceDriver().ReadHostLink(entry, transport, 2, 4, out byte[] data);

		Assert.Equal(SevGatewayRuntime.InvalidParam, code);
		Assert.Null(data);
	}

	[Fact]
	public void DriverRead_RegistersOverDeclaredMaximum_RejectedBeforeSend()
	{
		// AddressAlgorithmTab 的 SoftElementNum MaxValue=128；129 不组帧、不发请求。
		FakeTransport transport = new FakeTransport();
		transport.Open();
		SevGatewayModuleEntry entry = Entry("OmronHostLinkSerialModule", 2, ("2#IntDataType", "1"),
			("2#SoftElementAddress", "100"), ("2#SoftElementNum", "129"), ("2#OverTime", "50"));

		int code = new SevOmronDeviceDriver().ReadHostLink(entry, transport, 2, 258, out byte[] data);

		Assert.Equal(SevGatewayRuntime.InvalidParam, code);
		Assert.Null(data);
		Assert.Empty(transport.Sent);
	}

	// ---------- 辅助 ----------

	/// <summary>
	/// 构造读回包：19 字符前缀（脚本只按 19/23 偏移解析，内容不参与）+ "0000" + ASCII 数据域 +
	/// BCC(2) + '*' + CR。BCC 按脚本 GetBCC（40-44 行）对 '@' 到数据末字符逐字节异或。
	/// </summary>
	private static byte[] BuildResponse(int station, int address, int registers, string endCode, string dataHex)
	{
		string prefix = "@" + station.ToString("X2") + "FA000" + "00" + "00" + "00" + "0101" + "0";
		Assert.Equal(19, prefix.Length);
		string body = prefix + endCode + dataHex;
		byte bcc = 0;
		foreach (char c in body)
		{
			bcc ^= (byte)c;
		}
		return Encoding.ASCII.GetBytes(body + bcc.ToString("X2") + "*\r");
	}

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

	/// <summary>记录发送字节，并在发送后把预置回包放进接收队列（不连真实设备）。</summary>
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
}
