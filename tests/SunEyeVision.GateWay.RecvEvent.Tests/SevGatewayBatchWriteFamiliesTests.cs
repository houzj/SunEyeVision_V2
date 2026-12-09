using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SunEyeVision.GateWay.Server;
using Xunit;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// T117：日系（三菱 MC/FX、松下 MewTocol、横河 PClink）、基恩士/汇川、欧姆龙 HostLink 批量写的字节级断言，
/// 以及灯控/IO 族的显式拒绝（不连真实设备）。
///
/// 期望字节全部由**原厂随包脚本本体**跑出来（Python 3.12 直接 import
/// <c>C:\Program Files\VisionMaster4.4.0\Applications\ModuleProxy\x64\Module\&lt;模块&gt;\&lt;模块&gt;.py</c>
/// 并调用其 <c>WriteArrayAssembly(paramlist, datalist)</c>，装载语句见各用例注释），
/// 不是手算结果；paramlist 用字符串、datalist 用 Python 的 int/float/str/bytes，与原厂宿主同口径。
/// </summary>
public class SevGatewayBatchWriteFamiliesTests
{
	// ---------- 三菱 MC（MitsuModule.py:240-631） ----------

	[Fact]
	public void Mitsu3EAscii_Int16_MatchesVendorScript()
	{
		// paramlist ['1','1','1','1','100','10'], datalist [42, 65535]
		byte[] frame = BuildMc(1, 1, 1, 1, 100, 10, Int(42), Int(65535));

		Assert.Equal(
			"353030303030464630334646303030303230303031303134303130303030442A303030313030303030323030324146464646",
			Hex(frame));
	}

	[Fact]
	public void Mitsu3EAscii_Int32_LowWordFirst()
	{
		// datalist [0x01020304] → 数据域 "0304" + "0102"
		byte[] frame = BuildMc(1, 1, 1, 2, 100, 10, Int(0x01020304));

		Assert.Equal(
			"353030303030464630334646303030303230303031303134303130303030442A303030313030303030323033303430313032",
			Hex(frame));
	}

	[Fact]
	public void Mitsu3EAscii_Float_WordSwapped()
	{
		// datalist [1.5] → 数据域 "00003FC0"（脚本 304-308 行取 struct.pack('f') 的 [1][0][3][2]）
		byte[] frame = BuildMc(1, 1, 1, 2, 100, 10, Float(1.5f));

		Assert.Equal(
			"353030303030464630334646303030303230303031303134303130303030442A303030313030303030323030303033464330",
			Hex(frame));
	}

	[Fact]
	public void Mitsu3EAscii_StringAndBytes_SwapPairs()
	{
		// datalist ["AB", b"\x01\x02\x03"] → "4241" + "0201" + "0003"
		byte[] frame = BuildMc(1, 1, 1, 1, 100, 10, Text("AB"), Bytes(0x01, 0x02, 0x03));

		Assert.Equal(
			"353030303030464630334646303030303234303031303134303130303030442A30303031303030303033343234313032303130303033",
			Hex(frame));
	}

	[Fact]
	public void Mitsu3EAscii_OddTailString_ZeroPrefixed()
	{
		// datalist ["ABC"] → "4241" + "0043"（'{:04X}' 左补 0）
		byte[] frame = BuildMc(1, 1, 1, 1, 100, 10, Text("ABC"));

		Assert.Equal(
			"353030303030464630334646303030303230303031303134303130303030442A303030313030303030323432343130303433",
			Hex(frame));
	}

	[Fact]
	public void Mitsu3EBinary_Int16_UsesLittleEndianDataAndRefilledLength()
	{
		// datalist [42] → 请求数据长度 0x000E，点数 0001，数据 2A 00
		byte[] frame = BuildMc(1, 2, 1, 1, 100, 10, Int(42));

		Assert.Equal("500000FFFF03000E00100001140000640000A801002A00", Hex(frame));
	}

	[Fact]
	public void Mitsu3EBinary_BitElement_PacksTwoBitsPerByte()
	{
		// datalist [1,0,1] → 位打包为 0x10 0x10，点数 0003，请求长度 0x000E
		byte[] frame = BuildMc(1, 2, 2, 1, 100, 10, Int(1), Int(0), Int(1));

		Assert.Equal("500000FFFF03000E001000011401006400009003001010", Hex(frame));
	}

	[Fact]
	public void Mitsu3CAscii_Int16_EndsWithEtx()
	{
		// datalist [42, 1] → 02 + "F90000FF00" + 指令 + 地址 + 点数 + 数据 + 03
		byte[] frame = BuildMc(2, 1, 1, 1, 100, 10, Int(42), Int(1));

		Assert.Equal("02463930303030464630303134303130303030442A30303031303030303032303032413030303103", Hex(frame));
	}

	[Fact]
	public void Mitsu4C_RejectedBecauseVendorScriptCannotBuildFrame()
	{
		// 原厂 4C 写分支：545 行对字符串参数调用 to_bytes 抛 AttributeError；整数参数时 555 行 nDataSize 未初始化。
		bool ok = SevMitsuWriteFrame.TryBuildMc(3, 2, 1, 1, 100, 10, new List<SevSendValue> { Int(42) },
			out byte[] frame, out string error);

		Assert.False(ok);
		Assert.Null(frame);
		Assert.Contains("4C", error);
	}

	[Fact]
	public void Mitsu_ElementXOrY_Rejected()
	{
		// 脚本写分支只处理 D/M；X/Y 不追加指令，整数会被静默丢弃。
		foreach (int elementType in new[] { 3, 4 })
		{
			bool ok = SevMitsuWriteFrame.TryBuildMc(1, 1, elementType, 1, 0, 10, new List<SevSendValue> { Int(1) },
				out _, out string error);
			Assert.False(ok);
			Assert.Contains("D(1)/M(2)", error);
		}
	}

	[Theory]
	[InlineData(1)]
	[InlineData(2)]
	public void Mitsu_BitElement_RejectsFloatAndText(int valueKind)
	{
		SevSendValue value = valueKind == 1 ? Float(1.5f) : Text("AB");

		bool ok = SevMitsuWriteFrame.TryBuildMc(1, 2, 2, 1, 0, 10, new List<SevSendValue> { value },
			out _, out string error);

		Assert.False(ok);
		Assert.Contains("M 区", error);
	}

	[Fact]
	public void Mitsu_Int16OutOfRange_Rejected()
	{
		bool ok = SevMitsuWriteFrame.TryBuildMc(1, 1, 1, 1, 100, 10, new List<SevSendValue> { Int(70000) },
			out _, out string error);

		Assert.False(ok);
		Assert.Contains("INT16", error);
	}

	[Fact]
	public void Mitsu_PointsOverSoftElementNum_Rejected()
	{
		bool ok = SevMitsuWriteFrame.TryBuildMc(1, 1, 1, 1, 100, 1, new List<SevSendValue> { Int(1), Int(2) },
			out _, out string error);

		Assert.False(ok);
		Assert.Contains("SoftElementNum", error);
	}

	// ---------- 三菱 FX（MitsuFxModule.py:83-159） ----------

	[Fact]
	public void Fx_Int16_MatchesVendorScript()
	{
		// paramlist ['1','1','100','2','0'], datalist [42, -1]
		bool ok = SevMitsuWriteFrame.TryBuildFx(1, 1, 0, 100, 2, new List<SevSendValue> { Int(42), Int(-1) },
			out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("05303046465757304430313030303230303241464646463143", Hex(frame));
	}

	[Fact]
	public void Fx_Int32_LowWordFirst()
	{
		bool ok = SevMitsuWriteFrame.TryBuildFx(1, 2, 0, 100, 2, new List<SevSendValue> { Int(0x01020304) },
			out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("05303046465757304430313030303230333034303130324242", Hex(frame));
	}

	[Fact]
	public void Fx_Bytes_OddTail()
	{
		bool ok = SevMitsuWriteFrame.TryBuildFx(1, 1, 0, 100, 2, new List<SevSendValue> { Bytes(0x01, 0x02, 0x03) },
			out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("05303046465757304430313030303230323031303030334237", Hex(frame));
	}

	[Fact]
	public void Fx_StringValue_RejectedBecauseVendorScriptThrows()
	{
		// MitsuFxModule.py:138/148 对 str 直接做 X 格式化会抛 ValueError，原厂组不出帧。
		bool ok = SevMitsuWriteFrame.TryBuildFx(1, 1, 0, 100, 2, new List<SevSendValue> { Text("AB") },
			out _, out string error);

		Assert.False(ok);
		Assert.Contains("字符串", error);
	}

	[Fact]
	public void Fx_NonD_RejectedBecauseAreaIsHardcoded()
	{
		// 脚本写分支把区域写死成 FFWW0D（D 区），不读 SoftElementType。
		bool ok = SevMitsuWriteFrame.TryBuildFx(2, 1, 0, 100, 2, new List<SevSendValue> { Int(1) },
			out _, out string error);

		Assert.False(ok);
		Assert.Contains("FFWW0D", error);
	}

	// ---------- 松下 MewTocol（MewTocolModule.py:100-222） ----------

	[Fact]
	public void MewTocol_D16_WithBccAndCr()
	{
		byte[] frame = BuildMew(238, 1, 1, 100, 10, Int(42));

		Assert.Equal("25454523574444303031303030303130303241303032320D", Hex(frame));
	}

	[Fact]
	public void MewTocol_D32_LittleEndian()
	{
		byte[] frame = BuildMew(238, 1, 2, 100, 10, Int(0x01020304));

		Assert.Equal("2545452357444430303130303030313031303430333032303135340D", Hex(frame));
	}

	[Fact]
	public void MewTocol_FloatAndString()
	{
		byte[] frame = BuildMew(238, 1, 1, 100, 10, Float(1.5f), Text("AB"));

		Assert.Equal("254545235744443030313030303031303230303030433033463431343235360D", Hex(frame));
	}

	[Fact]
	public void MewTocol_RBits_WcpFrame()
	{
		byte[] frame = BuildMew(238, 2, 3, 100, 10, Int(1), Int(0));

		Assert.Equal("254545235743503252303130303152303130313037300D", Hex(frame));
	}

	[Fact]
	public void MewTocol_OddTail_UsesLeftAlignedZeroFill()
	{
		// 字符串尾字符按 '{:0<4X}'（"4300"），字节 0x03 → "3000"（不是 "0300"）。
		byte[] textFrame = BuildMew(238, 1, 1, 100, 10, Text("ABC"));
		Assert.Equal("2545452357444430303130303030313031343134323433303035340D", Hex(textFrame));

		byte[] byteFrame = BuildMew(238, 1, 1, 100, 10, Bytes(0x03));
		Assert.Equal("25454523574444303031303030303130303330303035320D", Hex(byteFrame));
	}

	[Fact]
	public void MewTocol_DWithBoolDataType_Rejected()
	{
		// 原厂 D 区 + IntDataType=3 只计点数不写数据（MewTocolModule.py:145-161），本侧拒绝。
		bool ok = SevMewTocolWriteFrame.TryBuild(238, 1, 3, 100, 10, new List<SevSendValue> { Int(1) },
			out _, out string error);

		Assert.False(ok);
		Assert.Contains("145", error);
	}

	[Fact]
	public void MewTocol_PointsOverSoftElementNum_Rejected()
	{
		bool ok = SevMewTocolWriteFrame.TryBuild(238, 1, 1, 100, 1, new List<SevSendValue> { Int(1), Int(2) },
			out _, out string error);

		Assert.False(ok);
		Assert.Contains("SoftElementNum", error);
	}

	[Fact]
	public void MewTocol_RBits_NonBoolDataType_Rejected()
	{
		bool ok = SevMewTocolWriteFrame.TryBuild(238, 2, 1, 100, 10, new List<SevSendValue> { Int(1) },
			out _, out string error);

		Assert.False(ok);
		Assert.Contains("BOOL", error);
	}

	// ---------- 横河 PClink（PClinkModule.py:51-300） ----------

	[Fact]
	public void PcLink_RtuInt16_LengthAndCountBigEndian()
	{
		// paramlist ['1','1','1','1','0','2'], datalist [42, 0x1234]
		bool ok = SevPClinkWriteFrame.TryBuild(1, 1, 1, 1, 0, 2,
			new List<SevSendValue> { Int(42), Int(0x1234) }, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("1201000C0004000000000002002A1234", Hex(frame));
	}

	[Fact]
	public void PcLink_RtuInt32AndFloat_WordOrders()
	{
		bool ok = SevPClinkWriteFrame.TryBuild(1, 1, 2, 1, 0, 4,
			new List<SevSendValue> { Int(0x01020304), Float(1.5f) }, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("1201001000040000000000040304010200003FC0", Hex(frame));
	}

	[Fact]
	public void PcLink_AsciiStringAndInt()
	{
		bool ok = SevPClinkWriteFrame.TryBuild(1, 2, 1, 1, 0, 4,
			new List<SevSendValue> { Text("AB"), Int(42) }, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("30315757524430303030302C30322C34313432303032410D0A", Hex(frame));
	}

	[Fact]
	public void PcLink_OverRegisterNum_Rejected()
	{
		bool ok = SevPClinkWriteFrame.TryBuild(1, 1, 1, 1, 0, 1,
			new List<SevSendValue> { Int(1), Int(2) }, out _, out string error);

		Assert.False(ok);
		Assert.Contains("RegisterNum", error);
	}

	// ---------- 基恩士 KV（KeyenceModule.py:60-225） ----------

	[Fact]
	public void Keyence_DmInt16_DecimalWords()
	{
		// 脚本 100-104 行：16 位整数按 value & 0xFFFF 的十进制书写，"WRS DM100 2 42 65535"。
		bool ok = SevKeyenceWriteFrame.TryBuildKeyence(1, 1, 100, 10, new List<SevSendValue> { Int(42), Int(-1) },
			out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("57525320444D31303020322034322036353533350D", Hex(frame));
	}

	[Fact]
	public void Keyence_Dm32AndFloat_LowHighWords()
	{
		bool ok = SevKeyenceWriteFrame.TryBuildKeyence(2, 1, 100, 10,
			new List<SevSendValue> { Int(0x01020304), Float(1.5f) }, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("57525320444D3130302034203737322032353820302031363332300D", Hex(frame));
	}

	[Fact]
	public void Keyence_MrBool()
	{
		bool ok = SevKeyenceWriteFrame.TryBuildKeyence(3, 2, 100, 10, new List<SevSendValue> { Int(1), Int(0) },
			out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("575253204D523130302032203120300D", Hex(frame));
	}

	[Fact]
	public void Keyence_StringAndBytes_WordPairs()
	{
		bool ok = SevKeyenceWriteFrame.TryBuildKeyence(1, 1, 100, 10,
			new List<SevSendValue> { Text("AB"), Bytes(0x01, 0x02, 0x03) }, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("57525320444D31303020332031363936312035313320330D", Hex(frame));
	}

	[Fact]
	public void Keyence_BoolWithDm_Rejected()
	{
		bool ok = SevKeyenceWriteFrame.TryBuildKeyence(3, 1, 100, 10, new List<SevSendValue> { Int(1) },
			out _, out string error);

		Assert.False(ok);
		Assert.Contains("BOOL", error);
	}

	// ---------- 汇川 H2U（InovanceH2UModule.py:146-240） ----------

	[Fact]
	public void Inovance_D16()
	{
		bool ok = SevKeyenceWriteFrame.TryBuildInovance(0, 1, 1, 100, new List<SevSendValue> { Int(42) },
			out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("05303046465757454430313030303130303241", Hex(frame));
	}

	[Fact]
	public void Inovance_Float_BigEndian()
	{
		bool ok = SevKeyenceWriteFrame.TryBuildInovance(0, 1, 1, 100, new List<SevSendValue> { Float(1.5f) },
			out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("0530304646575745443031303030323346433030303030", Hex(frame));
	}

	[Fact]
	public void Inovance_StringAndBytes_SwapPairs()
	{
		bool ok = SevKeyenceWriteFrame.TryBuildInovance(0, 1, 1, 100,
			new List<SevSendValue> { Text("AB"), Bytes(0x01, 0x02, 0x03) }, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("053030464657574544303130303033343234313032303130303033", Hex(frame));
	}

	[Fact]
	public void Inovance_Int32Integer_Rejected()
	{
		// 原厂 InovanceH2UModule.py:190-192 只累加个数、不追加数据 → 帧内个数与数据不自洽，本侧拒绝。
		bool ok = SevKeyenceWriteFrame.TryBuildInovance(0, 1, 2, 100, new List<SevSendValue> { Int(0x01020304) },
			out _, out string error);

		Assert.False(ok);
		Assert.Contains("192", error);
	}

	[Fact]
	public void Inovance_NonD_Rejected()
	{
		// 脚本 171-176 行的非 D 分支引用未定义变量 SoftElementType，会抛 NameError。
		bool ok = SevKeyenceWriteFrame.TryBuildInovance(0, 2, 1, 100, new List<SevSendValue> { Int(1) },
			out _, out string error);

		Assert.False(ok);
		Assert.Contains("SoftElementType", error);
	}

	// ---------- 欧姆龙 HostLink 串口（OmronHostLinkSerialModule.py:105-220） ----------

	[Fact]
	public void HostLink_D16()
	{
		bool ok = SevHostLinkWriteFrame.TryBuild(1, 0, 100, 10, 0, 0, 0,
			new List<SevSendValue> { Int(42), Int(-1) }, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("403030464130303030303030303030313032383230303634303030303032303032414646464630442A0D", Hex(frame));
	}

	[Fact]
	public void HostLink_Int32AndFloat_WordOrders()
	{
		bool ok = SevHostLinkWriteFrame.TryBuild(2, 0, 100, 10, 0, 0, 0,
			new List<SevSendValue> { Int(0x01020304), Float(1.5f) }, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("4030304641303030303030303030303130323832303036343030303030343033303430313032303030303346433037412A0D", Hex(frame));
	}

	[Fact]
	public void HostLink_StringAndBytes_WordPairs()
	{
		bool ok = SevHostLinkWriteFrame.TryBuild(1, 0, 100, 10, 0, 0, 0,
			new List<SevSendValue> { Text("AB"), Bytes(0x01, 0x02, 0x03) }, out byte[] frame, out string error);

		Assert.True(ok, error);
		Assert.Equal("40303046413030303030303030303031303238323030363430303030303334323431303230313330303037432A0D", Hex(frame));
	}

	[Fact]
	public void HostLink_OddTails_DifferBetweenStringAndBytes()
	{
		// 字符串奇数尾 '{:0>4X}' → "0043"；字节奇数尾 '{:0<4X}' → "3000"。
		bool textOk = SevHostLinkWriteFrame.TryBuild(1, 0, 100, 10, 0, 0, 0,
			new List<SevSendValue> { Text("ABC") }, out byte[] textFrame, out string textError);
		Assert.True(textOk, textError);
		Assert.Equal("403030464130303030303030303030313032383230303634303030303032343234313030343337412A0D", Hex(textFrame));

		bool byteOk = SevHostLinkWriteFrame.TryBuild(1, 0, 100, 10, 0, 0, 0,
			new List<SevSendValue> { Bytes(0x03) }, out byte[] byteFrame, out string byteError);
		Assert.True(byteOk, byteError);
		Assert.Equal("4030304641303030303030303030303130323832303036343030303030313330303037452A0D", Hex(byteFrame));
	}

	[Fact]
	public void HostLink_PointsOverSoftElementNum_Rejected()
	{
		bool ok = SevHostLinkWriteFrame.TryBuild(1, 0, 100, 1, 0, 0, 0,
			new List<SevSendValue> { Int(1), Int(2) }, out _, out string error);

		Assert.False(ok);
		Assert.Contains("SoftElementNum", error);
	}

	// ---------- 回包校验（WritePrase） ----------

	[Fact]
	public void McAcks_FollowVendorEndCodes()
	{
		byte[] ascii = Encoding.ASCII.GetBytes("D000000000000000000000");
		Assert.True(SevMitsuWriteFrame.TryParseMcAck(1, 1, ascii, ascii.Length, out string error), error);

		byte[] asciiBad = Encoding.ASCII.GetBytes("D00000000000000000F0F0");
		Assert.False(SevMitsuWriteFrame.TryParseMcAck(1, 1, asciiBad, asciiBad.Length, out error));
		Assert.Contains("0000", error);

		byte[] binary = { 0xD0, 0x00, 0x00, 0xFF, 0xFF, 0x03, 0x00, 0x02, 0x00, 0x00, 0x00 };
		Assert.True(SevMitsuWriteFrame.TryParseMcAck(1, 2, binary, binary.Length, out error), error);
		byte[] binaryBad = { 0xD0, 0x00, 0x00, 0xFF, 0xFF, 0x03, 0x00, 0x02, 0x00, 0x11, 0x01 };
		Assert.False(SevMitsuWriteFrame.TryParseMcAck(1, 2, binaryBad, binaryBad.Length, out error));

		byte[] c3 = Encoding.ASCII.GetBytes(new string('0', 11) + "QACK" + "0000");
		Assert.True(SevMitsuWriteFrame.TryParseMcAck(2, 1, c3, c3.Length, out error), error);
		byte[] c3Bad = Encoding.ASCII.GetBytes(new string('0', 11) + "QNAK" + "0000");
		Assert.False(SevMitsuWriteFrame.TryParseMcAck(2, 1, c3Bad, c3Bad.Length, out error));
	}

	[Fact]
	public void FxAck_RequiresExactlyFiveBytes()
	{
		Assert.True(SevMitsuWriteFrame.TryParseFxAck(new byte[] { 0x06, 0x00, 0xFF, 0x00, 0x00 }, 5, out string error), error);
		Assert.False(SevMitsuWriteFrame.TryParseFxAck(new byte[] { 0x06, 0x00, 0xFF, 0x00, 0x00, 0x00 }, 6, out error));
		Assert.Contains("5", error);
	}

	[Fact]
	public void MewTocolAck_DollarAccepted_ExclamationRejected()
	{
		byte[] ok = Encoding.ASCII.GetBytes("%EE$WD00\r");
		Assert.True(SevMewTocolWriteFrame.TryParseAck(ok, ok.Length, out string error), error);

		byte[] bad = Encoding.ASCII.GetBytes("%EE!41\r");
		Assert.False(SevMewTocolWriteFrame.TryParseAck(bad, bad.Length, out error));
		Assert.Contains("!", error);
	}

	[Fact]
	public void PcLinkAcks_RtuAndAscii()
	{
		byte[] rtu = { 0x92, 0x00, 0x00, 0x00 };
		Assert.True(SevPClinkWriteFrame.TryParseAck(1, 1, rtu, rtu.Length, out string error), error);

		byte[] rtuBad = { 0x91, 0x00, 0x00, 0x00 };
		Assert.False(SevPClinkWriteFrame.TryParseAck(1, 1, rtuBad, rtuBad.Length, out error));

		byte[] ascii = Encoding.ASCII.GetBytes("@1OK\r\n");
		Assert.True(SevPClinkWriteFrame.TryParseAck(1, 2, ascii, ascii.Length, out error), error);

		byte[] asciiBad = Encoding.ASCII.GetBytes("@1ER\r\n");
		Assert.False(SevPClinkWriteFrame.TryParseAck(1, 2, asciiBad, asciiBad.Length, out error));
	}

	[Fact]
	public void KeyenceAndInovanceAcks()
	{
		byte[] kv = Encoding.ASCII.GetBytes("OK\r\n");
		Assert.True(SevKeyenceWriteFrame.TryParseKeyenceAck(kv, kv.Length, out string error), error);

		byte[] kvBad = Encoding.ASCII.GetBytes("E0\r\n");
		Assert.False(SevKeyenceWriteFrame.TryParseKeyenceAck(kvBad, kvBad.Length, out error));

		byte[] ino = { 0x06, 0x00, 0x46, 0x46, 0x00 };
		Assert.True(SevKeyenceWriteFrame.TryParseInovanceAck(ino, ino.Length, out error), error);

		byte[] inoBad = { 0x15, 0x00, 0x46, 0x46, 0x00 };
		Assert.False(SevKeyenceWriteFrame.TryParseInovanceAck(inoBad, inoBad.Length, out error));
	}

	[Fact]
	public void HostLinkAck_EndCodeAt1923()
	{
		// 脚本只校验 RecvData[19:23]（OmronHostLinkSerialModule.py:217），故按该偏移构造回包。
		char[] okBuffer = new string('0', 26).ToCharArray();
		okBuffer[0] = '@';
		"0000".CopyTo(0, okBuffer, 19, 4);
		byte[] ok = Encoding.ASCII.GetBytes(okBuffer);
		Assert.True(SevHostLinkWriteFrame.TryParseAck(ok, ok.Length, out string error), error);

		char[] badBuffer = new string('0', 26).ToCharArray();
		badBuffer[0] = '@';
		"1101".CopyTo(0, badBuffer, 19, 4);
		byte[] bad = Encoding.ASCII.GetBytes(badBuffer);
		Assert.False(SevHostLinkWriteFrame.TryParseAck(bad, bad.Length, out error));
		Assert.Contains("0000", error);
	}

	// ---------- 欧姆龙 FINS/UDP（帧体与 TCP 同体，仅少 FINS/TCP 头） ----------

	[Fact]
	public void FinsUdpBody_MatchesUdpScript_WithoutTcpHeader()
	{
		// 原厂 OmronFinsUdpModule.py:158-321 逐字节结果（HandShake 把本机/目标 IP 末段作为 SA1/DA1）：
		// 整型 16 位 + 浮点、FloatSequence=4、DM 字区，帧体与 TCP 完全相同，只是不带 "FINS" 头。
		bool ok = SevFinsFrame.TryBuildWrite(0x82, 100, 1, 4, new List<SevSendValue> { Int(42), Float(1.5f) },
			0x64, 0x37, 0x00, out byte[] fins, out int points, out string error);

		Assert.True(ok, error);
		Assert.Equal(3, points);
		Assert.Equal("800002006400003700000102820064000003002A00003FC0", Hex(fins));

		bool ok32 = SevFinsFrame.TryBuildWrite(0x82, 100, 2, 1, new List<SevSendValue> { Int(0x01020304) },
			0x64, 0x37, 0x00, out byte[] fins32, out int points32, out string error32);
		Assert.True(ok32, error32);
		Assert.Equal(2, points32);
		Assert.Equal("80000200640000370000010282006400000201020304", Hex(fins32));
	}

	// ---------- 日系/PLC 驱动入口：拒绝与接线 ----------

	[Fact]
	public void LightIo_BatchWrite_ReturnsUnsupportedWriteMode()
	{
		foreach (string name in new[] { "GENERNAL_LIGHT", "GPIO", "DPS2", "VC2000", "VC3000(Light)", "VC5000", "MV-AP1024-2T" })
		{
			FakeTransport transport = new FakeTransport();
			transport.Open();
			SevGatewayModuleEntry entry = Entry(name, 1);

			int code = new SevLightIoDeviceDriver().SendValues(entry, transport, new List<SevSendValue> { Int(1) }, ";", 2);

			Assert.Equal(-0x1ffffff9, code); // 0xE0000007
			Assert.Empty(transport.Sent);
		}
	}

	[Fact]
	public void LightIo_NotConnected_ReturnsDeviceNotReadyAndNoAddressIsInvalidParam()
	{
		SevGatewayModuleEntry entry = Entry("VC4000", 1);

		Assert.Equal(SevGatewayRuntime.ErrorDeviceNotReady,
			new SevLightIoDeviceDriver().SendValues(entry, new FakeTransport(), new List<SevSendValue> { Int(1) }, ";", 2));

		FakeTransport open = new FakeTransport();
		open.Open();
		Assert.Equal(SevGatewayRuntime.InvalidParam,
			new SevLightIoDeviceDriver().SendValues(entry, open, new List<SevSendValue> { Int(1) }, ";", -1));
	}

	[Fact]
	public void MitsuDriver_InvalidFrames_ReturnValueMismatchWithoutSending()
	{
		FakeTransport transport = new FakeTransport();
		transport.Open();

		// FX 字符串值：原厂脚本抛异常，组帧失败 → 0xE0000018 且不发任何字节。
		SevGatewayModuleEntry fx = Entry("MitsuFxModule", 1, ("2#SoftElementType", "1"), ("2#IntDataType", "1"),
			("2#SoftElementAddress", "100"), ("2#SoftElementNum", "2"));
		Assert.Equal(SevGatewayRuntime.ErrorValueMismatch,
			new SevMitsuDeviceDriver().SendValues(fx, transport, new List<SevSendValue> { Text("AB") }, ";", 2));

		// MC 4C：原厂写分支组不出帧。
		SevGatewayModuleEntry mc = Entry("MitsuModule", 1, ("2#FrameFormat", "3"), ("2#DataCode", "2"),
			("2#SoftElementType", "1"), ("2#IntDataType", "1"));
		Assert.Equal(SevGatewayRuntime.ErrorValueMismatch,
			new SevMitsuDeviceDriver().SendValues(mc, transport, new List<SevSendValue> { Int(1) }, ";", 2));

		Assert.Empty(transport.Sent);
	}

	[Fact]
	public void KeyenceDriver_SendsVendorFrame_ThenReportsTimeout()
	{
		FakeTransport transport = new FakeTransport();
		transport.Open();
		SevGatewayModuleEntry entry = Entry("KeyenceModule", 1, ("2#IntDataType", "1"), ("2#SoftElementType", "1"),
			("2#SoftElementAddress", "100"), ("2#SoftElementNum", "10"), ("2#OverTime", "50"));

		int code = new SevKeyenceDeviceDriver().SendValues(entry, transport, new List<SevSendValue> { Int(42) }, ";", 2);

		Assert.Equal(SevGatewayRuntime.ErrorValueMismatch, code);
		Assert.Single(transport.Sent);
		Assert.Equal("57525320444D31303020312034320D", Hex(transport.Sent[0]));
	}

	[Fact]
	public void HostLinkDriver_SendsVendorFrame_ThenReportsTimeout()
	{
		FakeTransport transport = new FakeTransport();
		transport.Open();
		SevGatewayModuleEntry entry = Entry("OmronHostLinkSerialModule", 1, ("2#IntDataType", "1"),
			("2#SoftElementAddress", "100"), ("2#SoftElementNum", "10"), ("2#OverTime", "50"));

		int code = new SevOmronDeviceDriver().SendValues(entry, transport, new List<SevSendValue> { Int(42) }, ";", 2);

		Assert.Equal(SevGatewayRuntime.ErrorValueMismatch, code);
		Assert.Single(transport.Sent);
		// '@' + "00" + "FA000" + "00" "00" "00" + "0102" + "82" + "0064" + "00" + "0001" + "002A" + BCC(0E) + "*\r"
		Assert.Equal("4030304641303030303030303030303130323832303036343030303030313030324130452A0D", Hex(transport.Sent[0]));
	}

	// ---------- 辅助 ----------

	private static byte[] BuildMc(int frameFormat, int dataCode, int elementType, int intDataType, int address,
		int maxPoints, params SevSendValue[] values)
	{
		bool ok = SevMitsuWriteFrame.TryBuildMc(frameFormat, dataCode, elementType, intDataType, address, maxPoints,
			new List<SevSendValue>(values), out byte[] frame, out string error);
		Assert.True(ok, error);
		return frame;
	}

	private static byte[] BuildMew(int station, int elementType, int intDataType, int address, int maxPoints,
		params SevSendValue[] values)
	{
		bool ok = SevMewTocolWriteFrame.TryBuild(station, elementType, intDataType, address, maxPoints,
			new List<SevSendValue>(values), out byte[] frame, out string error);
		Assert.True(ok, error);
		return frame;
	}

	private static SevSendValue Int(int value) => new SevSendValue
	{
		Name = "v",
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT,
		Length = 4,
		Value = BitConverter.GetBytes(value)
	};

	private static SevSendValue Float(float value) => new SevSendValue
	{
		Name = "f",
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT,
		Length = 4,
		Value = BitConverter.GetBytes(value)
	};

	private static SevSendValue Text(string value) => new SevSendValue
	{
		Name = "s",
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING,
		Length = Encoding.ASCII.GetByteCount(value),
		Value = Encoding.ASCII.GetBytes(value)
	};

	private static SevSendValue Bytes(params byte[] value) => new SevSendValue
	{
		Name = "b",
		Type = Def.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE,
		Length = value.Length,
		Value = value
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
