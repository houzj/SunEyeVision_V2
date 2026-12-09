using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 日系协议驱动：按设备名分派「按地址读」，一地址一组帧、发一收一、校验后返回原始字节。
///
/// 设备名 → 帧类型：
/// <list type="bullet">
/// <item><c>MitsuModule</c> → 三菱 MC 协议 3E 帧（公开 MC 协议：子头 5000H/D000H、指令 0401H 批量读）。3E 帧本身不区分承载，
/// 因此不看模块名推断承载，只看 <see cref="SevGatewayTransport"/> 的实际类型（串口/TCP/UDP 用同一套帧）。</item>
/// <item><c>MitsuFxModule</c> → 三菱 FX 编程口协议（STX + 命令 + 地址 + 点数 + ETX + 校验和）。</item>
/// <item><c>MewTocolModule</c> → 松下 MEWTOCOL-COM（<c>%</c> + 站号 + <c>#</c> + RD/RDD + 地址 + 点数 + BCC + CR）。</item>
/// <item><c>PClinkModule</c> → 横河 PC-Link，帧按 Modbus RTU/ASCII（按从站读保持寄存器）组帧，见
/// <see cref="ReadPcLink"/> 内的不确定性说明。</item>
/// </list>
///
/// 参数名与默认值全部取自原厂设备包声明（不猜名字、不猜默认值）：
/// <list type="bullet">
/// <item><c>modules/GateWay/Module/MitsuModule/MitsuModuleAddressParam.xml</c> 与
/// <c>MitsuModuleAddressAlgorithmTab.xml</c>：<c>FrameFormat</c>（1=3E、2=3C、3=4C）、<c>DataCode</c>（1=ASCII、2=Binary）、
/// <c>SoftElementType</c>（1=D、2=M）、<c>IntDataType</c>（1=16bit、2=32bit）、<c>SoftElementAddress</c>（默认 100）、
/// <c>SoftElementNum</c>（默认 10，界面 1..128）、<c>OverTime</c>（默认 200ms）。</item>
/// <item><c>MitsuFxModule/MitsuFxModuleAddressParam.xml</c>：<c>SoftElementType</c>（只开放 D=1）、
/// <c>SoftElementAddress</c>（默认 100）、<c>SoftElementNum</c>（默认 2，1..128）、<c>StationNum</c>（默认 0，
/// 界面 0..32）、<c>OverTime</c>（默认 200ms）。</item>
/// <item><c>MewTocolModule/MewTocolModuleAddressParam.xml</c>：<c>StationNum</c>（默认 238，0..65535）、
/// <c>SoftElementType</c>（1=D、2=R）、<c>IntDataType</c>（1=16bit、2=32bit、3=BOOL）、
/// <c>SoftElementAddress</c>（默认 100）、<c>SoftElementNum</c>（默认 10，1..128）、<c>OverTime</c>（默认 200ms）。</item>
/// <item><c>PClinkModule/PClinkModuleAddressParam.xml</c>：<c>CpuNo</c>（1..4）、<c>ProtocolType</c>（1=RTU、2=ASCII）、
/// <c>IntType</c>（1=16bit、2=32bit）、<c>SoftElementType</c>（只开放 D=1）、<c>RegisterAddress</c>（默认 0）、
/// <c>RegisterNum</c>（默认 2，1..64）、<c>OverTime</c>（默认 200ms）。</item>
/// </list>
///
/// 本层只负责取字节：不做 16/32 位、浮点、BOOL 的显示换算（<c>IntDataType</c> / <c>IntType</c> 属界面解释），
/// 与 <c>SevModbusDeviceDriver</c> 同口径。应答一律按原样返回，不做任何合成：
/// 参数缺失、帧不可解析、校验失败、超时都返回 <see cref="SevGatewayRuntime.InvalidParam"/> 且 <c>data = null</c>。
/// </summary>
internal sealed class SevMitsuDeviceDriver : SevGatewayDeviceDriver
{
	/// <summary>MC 批量读指令 0401H（公开 MC 协议：批量读，二进制帧里低字节在前写作 01 04）。</summary>
	private const ushort McCommandBatchRead = 0x0401;

	/// <summary>MC 子指令：0000H=字单位、0001H=位单位（公开 MC 协议）。</summary>
	private const ushort McSubCommandWord = 0x0000;

	private const ushort McSubCommandBit = 0x0001;

	/// <summary>MC 软元件代码（公开 MC 协议软元件代码表）：D=A8H、M=90H。</summary>
	private const byte McDeviceCodeD = 0xA8;

	private const byte McDeviceCodeM = 0x90;

	/// <summary>MC 单帧点数上限：原厂 <c>MitsuModuleAddressAlgorithmTab.xml</c> 的 <c>SoftElementNum</c> MaxValue=128。</summary>
	private const int McMaxPoints = 128;

	/// <summary>FX 编程口协议控制字符与校验口径。</summary>
	private const byte FxStx = 0x02;

	private const byte FxEtx = 0x03;

	private const byte FxNak = 0x15;

	/// <summary>FX 编程口协议里 D 寄存器的设备号基址（D0 的设备号为 1000H）。</summary>
	private const int FxDeviceBaseD = 0x1000;

	/// <summary>FX 编程口协议读命令单帧点数上限 40H=64（点数域只有 2 位十六进制且协议规定上限 40H）。</summary>
	private const int FxMaxPoints = 0x40;

	/// <summary>MEWTOCOL-COM 帧的常量：CR 结尾、单字读命令 RD、多字读命令 RDD。</summary>
	private const byte MewCr = 0x0D;

	/// <summary>MewTocol 单帧点数上限：原厂 <c>MewTocolModuleAddressAlgorithmTab.xml</c> 的 MaxValue=128。</summary>
	private const int MewMaxPoints = 128;

	/// <summary>PClink 单次读寄存器上限：原厂 <c>PClinkModuleAddressAlgorithmTab.xml</c> 的 <c>RegisterNum</c> MaxValue=64。</summary>
	private const int PcLinkMaxRegisters = 64;

	/// <summary>超时缺省与上下限：缺省 200ms 取自各 <c>*AddressParam.xml</c> 的 <c>OverTime</c> DefaultValue。</summary>
	private const int DefaultTimeoutMs = 200;

	private const int MinTimeoutMs = 50;

	private const int MaxTimeoutMs = 10000;

	/// <summary>一次窥视的字节上限：128 字的最长应答（MC 3E ASCII 38+512）也在此窗口内。</summary>
	private const int PeekWindow = 1024;

	/// <summary>PClink 的 Modbus TCP 事务号种子（一问一答递增，仅用于请求应答配对）。</summary>
	private static int _transactionSeed;

	/// <summary>帧解析结论：数据不足继续等 / 已取到有效数据 / 明确错误（不再等待）。</summary>
	private enum ParseState
	{
		Incomplete,
		Valid,
		Error
	}

	/// <summary>单帧解析器：缓冲区为队首窥视内容，成功时 <paramref name="payload"/> 为原始字节。</summary>
	private delegate ParseState FrameParser(byte[] buffer, int length, out byte[] payload);

	internal override int Read(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;
		if (transport == null)
		{
			return Fail("[网关 日系协议] 传输为空，无法按地址读。");
		}
		if (addressId < 0)
		{
			// 设备级（-1）读取没有地址语义，与通用管道/Modbus 同口径：取接收队列。
			data = transport.TakeReceived(dataSize);
			return SevGatewayRuntime.Ok;
		}

		switch (entry?.Name)
		{
		case "MitsuModule":
			return ReadMc(entry, transport, addressId, dataSize, out data);
		case "MitsuFxModule":
			return ReadFx(entry, transport, addressId, dataSize, out data);
		case "MewTocolModule":
			return ReadMewTocol(entry, transport, addressId, dataSize, out data);
		case "PClinkModule":
			return ReadPcLink(entry, transport, addressId, dataSize, out data);
		default:
			return Fail($"[网关 日系协议] 设备名 {entry?.Name} 不在本驱动范围（MitsuModule / MitsuFxModule / MewTocolModule / PClinkModule），不猜协议。");
		}
	}

	/// <summary>
	/// 批量写（原厂模块虚表 <c>+0x48</c> = <c>CMitsuModule::WriteBlendData@0x180013240</c>），四族分别按随包脚本组帧：
	/// <list type="bullet">
	/// <item><c>MitsuModule</c> → <c>MitsuModule.py:240-631</c> <c>WriteArrayAssembly</c>：3E/3C/4C、ASCII/二进制，
	/// 帧内长度与点数回填，回包按 <c>WritePrase</c>（634-684 行）判结束代码（<c>0000</c> / <c>00 00</c> / <c>QACK</c>）。</item>
	/// <item><c>MitsuFxModule</c> → <c>MitsuFxModule.py:83-159</c>：<c>05 + 站号 + "FFWW0D" + 地址 + 数据 + 点数 + 校验和</c>，
	/// 回包长度必须恰好 5（162-180 行）。</item>
	/// <item><c>MewTocolModule</c> → <c>MewTocolModule.py:100-210</c>：D 区 <c>#WD</c>、R 区 <c>#WCP</c>，BCC 为逐字节异或，
	/// 回包第 4 字节为 <c>'$'</c>（213-222 行）。</item>
	/// <item><c>PClinkModule</c> → <c>PClinkModule.py:51-210</c>：RTU <c>0x12</c> / ASCII <c>WWR</c> 两种写帧，
	/// 回包按 264-300 行校验 <c>0x92 00</c> 或 <c>OK</c>。</item>
	/// </list>
	/// 原厂失败码口径：未连接 <c>0xE0000105</c>、地址节点不存在 <c>0xE0000001</c>、
	/// 组帧或回包解析失败 <c>0xE0000018</c>；分隔符对 PLC 协议族不使用。
	/// </summary>
	internal override int SendValues(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		IReadOnlyList<SevSendValue> values, string separator, int addressId)
	{
		if (entry == null || transport == null)
		{
			LogHelper.objLog.Error("[网关 日系协议] 批量写入参为空（entry/transport），无法组帧。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (addressId < 0)
		{
			LogHelper.objLog.Error(
				$"[网关 日系协议] 设备 {entry.Name}（id={entry.Id}）的批量写没有地址节点（addressId={addressId}），原厂返回 0xE0000001。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (!transport.IsOpen)
		{
			LogHelper.objLog.Error(
				$"[网关 日系协议] 设备 {entry.Name}（id={entry.Id}）未连接，无法写地址 {addressId}（原厂返回 0xE0000105）。");
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}
		if (values == null || values.Count < 1)
		{
			LogHelper.objLog.Error($"[网关 日系协议] 设备 {entry.Name} 的批量写值列表为空（原厂返回 0xE0000105）。");
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}

		switch (entry.Name)
		{
		case "MitsuModule":
			return SendMc(entry, transport, addressId, values);
		case "MitsuFxModule":
			return SendFx(entry, transport, addressId, values);
		case "MewTocolModule":
			return SendMewTocol(entry, transport, addressId, values);
		case "PClinkModule":
			return SendPcLink(entry, transport, addressId, values);
		default:
			LogHelper.objLog.Error($"[网关 日系协议] 设备名 {entry.Name} 不在本驱动批量写范围，不猜协议。");
			return SevGatewayRuntime.InvalidParam;
		}
	}

	/// <summary>三菱 MC 批量写：参数同读（<c>FrameFormat</c> / <c>DataCode</c> / <c>SoftElementType</c> / <c>IntDataType</c> /
	/// <c>SoftElementAddress</c> / <c>SoftElementNum</c> / <c>OverTime</c>）。</summary>
	private static int SendMc(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
		IReadOnlyList<SevSendValue> values)
	{
		int frameFormat = GetInt(entry, addressId, "FrameFormat", 1);
		int dataCode = GetInt(entry, addressId, "DataCode", 1);
		int elementType = GetInt(entry, addressId, "SoftElementType", 1);
		int intDataType = GetInt(entry, addressId, "IntDataType", 1);
		int address = GetInt(entry, addressId, "SoftElementAddress", 100);
		int maxPoints = GetInt(entry, addressId, "SoftElementNum", 10);
		if (!SevMitsuWriteFrame.TryBuildMc(frameFormat, dataCode, elementType, intDataType, address, maxPoints, values,
			out byte[] request, out string error))
		{
			return RejectBuild(entry, addressId, "三菱MC", error);
		}
		int timeoutMs = Timeout(entry, addressId);
		return ExchangeWrite(entry, transport, addressId, request, timeoutMs, "三菱MC",
			(byte[] buffer, int length, out string parseError) => ParseMcAck(frameFormat, dataCode, buffer, length, out parseError));
	}

	/// <summary>三菱 FX 编程口批量写：<c>SoftElementType</c>（只接受 D）、<c>IntDataType</c>、<c>SoftElementAddress</c>、
	/// <c>SoftElementNum</c>、<c>StationNum</c>、<c>OverTime</c>。</summary>
	private static int SendFx(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
		IReadOnlyList<SevSendValue> values)
	{
		int elementType = GetInt(entry, addressId, "SoftElementType", 1);
		int intDataType = GetInt(entry, addressId, "IntDataType", 1);
		int station = GetInt(entry, addressId, "StationNum", 0);
		int address = GetInt(entry, addressId, "SoftElementAddress", 100);
		int maxPoints = GetInt(entry, addressId, "SoftElementNum", 2);
		if (!SevMitsuWriteFrame.TryBuildFx(elementType, intDataType, station, address, maxPoints, values,
			out byte[] request, out string error))
		{
			return RejectBuild(entry, addressId, "三菱FX", error);
		}
		int timeoutMs = Timeout(entry, addressId);
		return ExchangeWrite(entry, transport, addressId, request, timeoutMs, "三菱FX", ParseFxWriteAck);
	}

	/// <summary>松下 MewTocol 批量写：<c>StationNum</c>、<c>SoftElementType</c>（1=D、2=R）、<c>IntDataType</c>、
	/// <c>SoftElementAddress</c>、<c>SoftElementNum</c>、<c>OverTime</c>。</summary>
	private static int SendMewTocol(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
		IReadOnlyList<SevSendValue> values)
	{
		int station = GetInt(entry, addressId, "StationNum", 238);
		int elementType = GetInt(entry, addressId, "SoftElementType", 1);
		int intDataType = GetInt(entry, addressId, "IntDataType", 1);
		int address = GetInt(entry, addressId, "SoftElementAddress", 100);
		int maxPoints = GetInt(entry, addressId, "SoftElementNum", 10);
		if (!SevMewTocolWriteFrame.TryBuild(station, elementType, intDataType, address, maxPoints, values,
			out byte[] request, out string error))
		{
			return RejectBuild(entry, addressId, "松下 MewTocol", error);
		}
		int timeoutMs = Timeout(entry, addressId);
		return ExchangeWrite(entry, transport, addressId, request, timeoutMs, "松下 MewTocol", ParseMewTocolWriteAck);
	}

	/// <summary>横河 PClink 批量写：<c>CpuNo</c>、<c>ProtocolType</c>（1=RTU、2=ASCII）、<c>IntType</c>、
	/// <c>SoftElementType</c>（ASCII 分支选 D/M/X/Y）、<c>RegisterAddress</c>、<c>RegisterNum</c>、<c>OverTime</c>。</summary>
	private static int SendPcLink(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
		IReadOnlyList<SevSendValue> values)
	{
		int cpuNo = GetInt(entry, addressId, "CpuNo", 1);
		int protocolType = GetInt(entry, addressId, "ProtocolType", 1);
		int intType = GetInt(entry, addressId, "IntType", 1);
		int elementType = GetInt(entry, addressId, "SoftElementType", 1);
		int address = GetInt(entry, addressId, "RegisterAddress", 0);
		int registerNum = GetInt(entry, addressId, "RegisterNum", 2);
		if (!SevPClinkWriteFrame.TryBuild(cpuNo, protocolType, intType, elementType, address, registerNum, values,
			out byte[] request, out string error))
		{
			return RejectBuild(entry, addressId, "横河PClink", error);
		}
		int timeoutMs = Timeout(entry, addressId);
		string protocol = protocolType == 2 ? "横河PClink/ASCII" : "横河PClink/RTU";
		return ExchangeWrite(entry, transport, addressId, request, timeoutMs, protocol,
			(byte[] buffer, int length, out string parseError) => ParsePcLinkWriteAck(cpuNo, protocolType, buffer, length, out parseError));
	}

	/// <summary>MC 回包的「够不够一帧」判定与校验（帧宽由 <c>FrameFormat</c>/<c>DataCode</c> 决定，见脚本 <c>WritePrase</c>）。</summary>
	private static ParseState ParseMcAck(int frameFormat, int dataCode, byte[] buffer, int length, out string error)
	{
		error = null;
		int required;
		if (frameFormat == 1)
		{
			required = dataCode == 1 ? 22 : 11;
		}
		else if (frameFormat == 2 && dataCode == 1)
		{
			required = 15;
		}
		else if (frameFormat == 3 && dataCode == 2)
		{
			required = 16;
		}
		else
		{
			error = $"FrameFormat={frameFormat}/DataCode={dataCode} 没有回包校验分支";
			return ParseState.Error;
		}
		if (length < required)
		{
			return ParseState.Incomplete;
		}
		return SevMitsuWriteFrame.TryParseMcAck(frameFormat, dataCode, buffer, length, out error)
			? ParseState.Valid
			: ParseState.Error;
	}

	/// <summary>FX 回包：至少 5 字节才判（脚本要求恰好 5 字节）。</summary>
	private static ParseState ParseFxWriteAck(byte[] buffer, int length, out string error)
	{
		error = null;
		if (length < 5)
		{
			return ParseState.Incomplete;
		}
		return SevMitsuWriteFrame.TryParseFxAck(buffer, length, out error) ? ParseState.Valid : ParseState.Error;
	}

	/// <summary>MewTocol 回包以 CR 结尾，收到 CR 后再判定（脚本只检查第 4 字节）。</summary>
	private static ParseState ParseMewTocolWriteAck(byte[] buffer, int length, out string error)
	{
		error = null;
		int cr = Array.IndexOf(buffer, MewCr, 0, length);
		if (cr < 0)
		{
			return ParseState.Incomplete;
		}
		return SevMewTocolWriteFrame.TryParseAck(buffer, cr + 1, out error) ? ParseState.Valid : ParseState.Error;
	}

	/// <summary>PClink 回包：RTU 按 4 字节判定，ASCII 以 CR 定帧尾。</summary>
	private static ParseState ParsePcLinkWriteAck(int cpuNo, int protocolType, byte[] buffer, int length, out string error)
	{
		error = null;
		if (protocolType == 1)
		{
			if (length < 4)
			{
				return ParseState.Incomplete;
			}
			return SevPClinkWriteFrame.TryParseAck(cpuNo, protocolType, buffer, length, out error)
				? ParseState.Valid
				: ParseState.Error;
		}
		int cr = Array.IndexOf(buffer, MewCr, 0, length);
		if (cr < 0)
		{
			return ParseState.Incomplete;
		}
		return SevPClinkWriteFrame.TryParseAck(cpuNo, protocolType, buffer, cr + 1, out error)
			? ParseState.Valid
			: ParseState.Error;
	}

	/// <summary>写帧组帧失败：统一按原厂「组帧或解析失败」<c>0xE0000018</c> 返回并记录原因。</summary>
	private static int RejectBuild(SevGatewayModuleEntry entry, int addressId, string protocol, string error)
	{
		LogHelper.objLog.Error(
			$"[网关 {protocol}] 地址 {addressId} 批量写组帧失败（设备={entry?.Name} id={entry?.Id}，原厂返回 0xE0000018）：{error}");
		return SevGatewayRuntime.ErrorValueMismatch;
	}

	/// <summary>写应答的解析委托：数据不足继续等、成功取走、明确失败报错。</summary>
	private delegate ParseState WriteAckParser(byte[] buffer, int length, out string error);

	/// <summary>一问一答：清残留 → 发送 → 轮询窥视并按解析结论继续等 / 取走 / 报错（与读路径同口径）。</summary>
	private static int ExchangeWrite(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
		byte[] request, int timeoutMs, string protocol, WriteAckParser parser)
	{
		transport.ClearReceived();
		try
		{
			transport.Send(request);
		}
		catch (Exception ex)
		{
			return Fail($"[网关 {protocol}] 地址 {addressId} 写请求发送失败（设备={entry?.Name}）：{ex.Message}");
		}

		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (available > 0)
			{
				byte[] peek = transport.PeekReceived(Math.Min(available, PeekWindow));
				ParseState state = parser(peek, peek.Length, out string parseError);
				if (state == ParseState.Valid)
				{
					transport.TakeReceived(peek.Length);
					return SevGatewayRuntime.Ok;
				}
				if (state == ParseState.Error)
				{
					transport.TakeReceived(peek.Length);
					LogHelper.objLog.Error(
						$"[网关 {protocol}] 地址 {addressId} 批量写回包校验失败（设备={entry?.Name} 请求 {request.Length} 字节，原厂返回 0xE0000018）：{parseError}");
					return SevGatewayRuntime.ErrorValueMismatch;
				}
			}
			Thread.Sleep(5);
		}

		LogHelper.objLog.Error(
			$"[网关 {protocol}] 地址 {addressId} 批量写回包超时 {timeoutMs}ms（设备={entry?.Name} 请求 {request.Length} 字节）。");
		return SevGatewayRuntime.ErrorValueMismatch;
	}

	/// <summary>
	/// 三菱 MC 协议 3E 帧批量读。
	///
	/// 帧格式依据公开 MC 协议（QnA 兼容 3E 帧，二进制）：
	/// 子头 5000H + 网络号 + PLC 号 + 请求目标模块 IO 号 + 请求目标模块站号 + 请求数据长度 +
	/// 指令 0401H（批量读）+ 子指令（0000H 字 / 0001H 位）+ 起始软元件地址（3 字节，低字节在前）+
	/// 软元件代码 + 点数；多字节数值域低字节在前，子头按 50H 00H 顺序。应答子头 D000H，随后为结束代码 + 数据。
	/// 直连 CPU 时网络号 00H、PLC 号 FFH、请求目标模块 IO 号 03FFH、站号 00H（公开 MC 协议直连口径）。
	///
	/// 参数依据 <c>MitsuModuleAddressParam.xml</c> / <c>MitsuModuleAddressAlgorithmTab.xml</c>：
	/// <c>FrameFormat</c>（只实现 3E=1；3C=2、4C=3 未实现）、<c>DataCode</c>（1=ASCII、2=Binary，两种都实现）、
	/// <c>SoftElementType</c>（1=D→A8H 字单位、2=M→90H 位单位）、<c>SoftElementAddress</c>、<c>SoftElementNum</c>、
	/// <c>OverTime</c>。ASCII 帧的数据长度域是「字符数」，二进制帧是「字节数」。
	/// </summary>
	private static int ReadMc(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;
		int frameFormat = GetInt(entry, addressId, "FrameFormat", 1);
		if (frameFormat != 1)
		{
			return Fail($"[网关 三菱MC] 地址 {addressId} 的 FrameFormat={frameFormat}（2=3C、3=4C）未实现，当前只按 3E 帧组帧。");
		}

		int dataCode = GetInt(entry, addressId, "DataCode", 1);
		if (dataCode != 1 && dataCode != 2)
		{
			return Fail($"[网关 三菱MC] 地址 {addressId} 的 DataCode={dataCode} 不在 1=ASCII / 2=Binary 内，无法确定帧编码。");
		}
		bool ascii = dataCode == 1;

		int elementType = GetInt(entry, addressId, "SoftElementType", 1);
		byte deviceCode;
		bool bitUnit;
		switch (elementType)
		{
		case 1:
			deviceCode = McDeviceCodeD;
			bitUnit = false;
			break;
		case 2:
			deviceCode = McDeviceCodeM;
			bitUnit = true;
			break;
		default:
			return Fail($"[网关 三菱MC] 地址 {addressId} 的 SoftElementType={elementType} 不在原厂开放范围（D=1、M=2）内。");
		}

		int deviceAddress = GetInt(entry, addressId, "SoftElementAddress", 100);
		if (deviceAddress < 0 || deviceAddress > 0xFFFFFF)
		{
			return Fail($"[网关 三菱MC] 地址 {addressId} 的 SoftElementAddress={deviceAddress} 超出 3 字节软元件地址范围。");
		}
		if (!TryResolvePoints(entry, addressId, "SoftElementNum", 10, dataSize, McMaxPoints, out int points))
		{
			return SevGatewayRuntime.InvalidParam;
		}

		int timeoutMs = Timeout(entry, addressId);
		byte[] request = ascii
			? BuildMc3EAscii(deviceCode, deviceAddress, points, bitUnit)
			: BuildMc3EBinary(deviceCode, deviceAddress, points, bitUnit);
		// 位单位应答按每字节 2 点打包；字单位为每点 2 字节。
		int expectedBytes = bitUnit ? (points + 1) / 2 : points * 2;
		string protocol = ascii ? "三菱MC 3E/ASCII" : "三菱MC 3E/Binary";
		return Exchange(entry, transport, addressId, request, timeoutMs, dataSize, protocol,
			(byte[] buffer, int length, out byte[] payload) => ParseMc3E(buffer, length, ascii, expectedBytes, out payload),
			out data);
	}

	/// <summary>MC 3E 二进制请求：19 字节，请求数据长度 = 10（指令 2 + 子指令 2 + 地址 3 + 软元件代码 1 + 点数 2）。</summary>
	private static byte[] BuildMc3EBinary(byte deviceCode, int deviceAddress, int points, bool bitUnit)
	{
		byte[] frame = new byte[19];
		frame[0] = 0x50;
		frame[1] = 0x00; // 子头 5000H（按 50H 00H 顺序）
		frame[2] = 0x00; // 网络号：本站
		frame[3] = 0xFF; // PLC 号：直连 CPU
		frame[4] = 0xFF;
		frame[5] = 0x03; // 请求目标模块 IO 号 03FFH（低字节在前）
		frame[6] = 0x00; // 请求目标模块站号
		frame[7] = 0x0A;
		frame[8] = 0x00; // 请求数据长度 = 10 字节
		frame[9] = (byte)(McCommandBatchRead & 0xFF);
		frame[10] = (byte)(McCommandBatchRead >> 8); // 指令 0401H（低字节在前）
		ushort subCommand = bitUnit ? McSubCommandBit : McSubCommandWord;
		frame[11] = (byte)(subCommand & 0xFF);
		frame[12] = (byte)(subCommand >> 8); // 子指令
		frame[13] = (byte)(deviceAddress & 0xFF);
		frame[14] = (byte)((deviceAddress >> 8) & 0xFF);
		frame[15] = (byte)((deviceAddress >> 16) & 0xFF); // 起始软元件地址 3 字节，低字节在前
		frame[16] = deviceCode;
		frame[17] = (byte)(points & 0xFF);
		frame[18] = (byte)((points >> 8) & 0xFF);
		return frame;
	}

	/// <summary>MC 3E ASCII 请求：38 字符，请求数据长度 = 20 字符（指令 4 + 子指令 4 + 地址 6 + 代码 2 + 点数 4）。</summary>
	private static byte[] BuildMc3EAscii(byte deviceCode, int deviceAddress, int points, bool bitUnit)
	{
		byte[] frame = new byte[18 + 20];
		int index = 0;
		index = WriteText(frame, index, "5000"); // 子头 5000H
		index = WriteHexAscii(frame, index, 0x00, 2); // 网络号：本站
		index = WriteHexAscii(frame, index, 0xFF, 2); // PLC 号：直连 CPU
		index = WriteHexAscii(frame, index, 0x03FF, 4); // 请求目标模块 IO 号
		index = WriteHexAscii(frame, index, 0x00, 2); // 请求目标模块站号
		index = WriteHexAscii(frame, index, 20, 4); // 请求数据长度（字符数）
		index = WriteHexAscii(frame, index, McCommandBatchRead, 4); // 指令 0401H
		index = WriteHexAscii(frame, index, bitUnit ? McSubCommandBit : McSubCommandWord, 4); // 子指令
		index = WriteHexAscii(frame, index, deviceAddress, 6); // 起始软元件地址
		index = WriteHexAscii(frame, index, deviceCode, 2); // 软元件代码
		WriteHexAscii(frame, index, points, 4); // 点数
		return frame;
	}

	/// <summary>
	/// 解析 MC 3E 应答。
	/// 二进制：子头 2 + 网络号 1 + PLC 号 1 + 目标模块 IO 2 + 目标站 1 + 响应数据长度 2 = 9 字节头，
	/// 之后是结束代码 2 字节与数据；响应数据长度含结束代码。
	/// ASCII：同样的头按字符计 18 字符（子头 4 + 2 + 2 + 4 + 2 + 4），之后是结束代码 4 字符与数据（每字 4 字符）。
	/// </summary>
	private static ParseState ParseMc3E(byte[] buffer, int length, bool ascii, int expectedDataBytes, out byte[] payload)
	{
		payload = null;
		if (ascii)
		{
			if (length < 22)
			{
				return ParseState.Incomplete;
			}
			if (!AsciiEquals(buffer, 0, "D000"))
			{
				return ParseState.Incomplete;
			}
			if (!TryParseHexChars(buffer, 14, 4, out int asciiLength) || asciiLength < 4)
			{
				return ParseState.Incomplete;
			}
			if (length < 18 + asciiLength)
			{
				return ParseState.Incomplete;
			}
			if (!TryParseHexChars(buffer, 18, 4, out int asciiEndCode))
			{
				LogHelper.objLog.Error("[网关 三菱MC 3E/ASCII] 结束代码域不是十六进制字符。");
				return ParseState.Error;
			}
			if (asciiEndCode != 0)
			{
				LogHelper.objLog.Error($"[网关 三菱MC 3E/ASCII] PLC 返回异常结束代码 {asciiEndCode:X4}H。");
				return ParseState.Error;
			}
			int dataChars = asciiLength - 4;
			if (dataChars < expectedDataBytes * 2)
			{
				LogHelper.objLog.Error($"[网关 三菱MC 3E/ASCII] 应答数据 {dataChars} 字符少于按点数应得的 {expectedDataBytes * 2} 字符。");
				return ParseState.Error;
			}
			payload = new byte[expectedDataBytes];
			for (int i = 0; i < expectedDataBytes; i++)
			{
				if (!TryParseHexChars(buffer, 22 + i * 2, 2, out int value))
				{
					payload = null;
					LogHelper.objLog.Error("[网关 三菱MC 3E/ASCII] 应答数据域不是十六进制字符。");
					return ParseState.Error;
				}
				payload[i] = (byte)value;
			}
			return ParseState.Valid;
		}

		if (length < 11)
		{
			return ParseState.Incomplete;
		}
		if (buffer[0] != 0xD0 || buffer[1] != 0x00)
		{
			// 子头不是 D000H：可能是上一帧残留，继续等到超时，不把它当数据。
			return ParseState.Incomplete;
		}
		int responseLength = buffer[7] | (buffer[8] << 8);
		if (responseLength < 2)
		{
			return ParseState.Incomplete;
		}
		if (length < 9 + responseLength)
		{
			return ParseState.Incomplete;
		}
		int endCode = buffer[9] | (buffer[10] << 8);
		if (endCode != 0)
		{
			LogHelper.objLog.Error($"[网关 三菱MC 3E] PLC 返回异常结束代码 {endCode:X4}H。");
			return ParseState.Error;
		}
		int dataBytes = responseLength - 2;
		if (dataBytes < expectedDataBytes)
		{
			LogHelper.objLog.Error($"[网关 三菱MC 3E] 应答数据 {dataBytes} 字节少于按点数应得的 {expectedDataBytes} 字节。");
			return ParseState.Error;
		}
		payload = new byte[expectedDataBytes];
		Array.Copy(buffer, 11, payload, 0, expectedDataBytes);
		return ParseState.Valid;
	}

	/// <summary>
	/// 三菱 FX 串口（编程口协议，公开规范）：STX + 命令 <c>0</c>（读）+ 4 位十六进制软元件地址 +
	/// 2 位十六进制点数 + ETX + 2 位十六进制校验和（STX..ETX 逐字节求和取低 8 位）。
	/// 应答：STX + 数据（每字 4 字符）+ ETX + 校验和；异常应答为 STX + NAK。
	///
	/// 参数依据 <c>MitsuFxModuleAddressParam.xml</c>：<c>SoftElementType</c>（只开放 D=1）、<c>SoftElementAddress</c>、
	/// <c>SoftElementNum</c>、<c>StationNum</c>、<c>OverTime</c>。D 寄存器的设备号 = 1000H + 寄存器号（编程口协议口径）。
	/// <c>StationNum</c> 属计算机链接（多站）帧的字段，编程口协议帧里没有该字段，故非 0 时明确报不支持。
	/// </summary>
	private static int ReadFx(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;
		int elementType = GetInt(entry, addressId, "SoftElementType", 1);
		if (elementType != 1)
		{
			return Fail($"[网关 三菱FX] 地址 {addressId} 的 SoftElementType={elementType} 不在原厂开放范围（MitsuFxModuleAddressAlgorithmTab.xml 只有 D=1）内。");
		}

		int station = GetInt(entry, addressId, "StationNum", 0);
		if (station != 0)
		{
			return Fail($"[网关 三菱FX] 地址 {addressId} 的 StationNum={station}：编程口协议帧无站号字段，多站计算机链接帧未实现。");
		}

		int deviceAddress = GetInt(entry, addressId, "SoftElementAddress", 100);
		int deviceNo = FxDeviceBaseD + deviceAddress;
		if (deviceAddress < 0 || deviceNo > 0xFFFF)
		{
			return Fail($"[网关 三菱FX] 地址 {addressId} 的 SoftElementAddress={deviceAddress} 换算成设备号后超出 4 位十六进制范围。");
		}
		if (!TryResolvePoints(entry, addressId, "SoftElementNum", 2, dataSize, FxMaxPoints, out int points))
		{
			return SevGatewayRuntime.InvalidParam;
		}

		byte[] request = BuildFxRead(deviceNo, points);
		int timeoutMs = Timeout(entry, addressId);
		return Exchange(entry, transport, addressId, request, timeoutMs, dataSize, "三菱FX 编程口",
			(byte[] buffer, int length, out byte[] payload) => ParseFx(buffer, length, points, out payload),
			out data);
	}

	/// <summary>FX 编程口读请求：11 字节（STX + '0' + 地址 4 + 点数 2 + ETX + 校验和 2）。</summary>
	private static byte[] BuildFxRead(int deviceNo, int points)
	{
		byte[] frame = new byte[11];
		frame[0] = FxStx;
		frame[1] = (byte)'0'; // 命令 0 = 读
		WriteHexAscii(frame, 2, deviceNo, 4); // 软元件地址（4 位十六进制）
		WriteHexAscii(frame, 6, points, 2); // 点数（2 位十六进制）
		frame[8] = FxEtx;
		int sum = 0;
		for (int i = 0; i <= 8; i++)
		{
			sum += frame[i];
		}
		WriteHexAscii(frame, 9, sum & 0xFF, 2); // 校验和：STX..ETX 求和取低 8 位
		return frame;
	}

	/// <summary>解析 FX 编程口应答（STX + 4×点数 字符数据 + ETX + 校验和）。</summary>
	private static ParseState ParseFx(byte[] buffer, int length, int points, out byte[] payload)
	{
		payload = null;
		if (length < 2)
		{
			return ParseState.Incomplete;
		}
		if (buffer[0] != FxStx)
		{
			return ParseState.Incomplete;
		}
		if (buffer[1] == FxNak)
		{
			LogHelper.objLog.Error("[网关 三菱FX] PLC 返回 NAK：地址或点数不被接受。");
			return ParseState.Error;
		}

		int dataChars = points * 4;
		int etxIndex = 1 + dataChars;
		if (length < etxIndex + 3)
		{
			return ParseState.Incomplete;
		}
		if (buffer[etxIndex] != FxEtx)
		{
			LogHelper.objLog.Error("[网关 三菱FX] 应答缺少 ETX，数据长度与点数不符。");
			return ParseState.Error;
		}
		int sum = 0;
		for (int i = 0; i <= etxIndex; i++)
		{
			sum += buffer[i];
		}
		sum &= 0xFF;
		if (!TryParseHexChars(buffer, etxIndex + 1, 2, out int checksum))
		{
			return ParseState.Incomplete;
		}
		if (checksum != sum)
		{
			LogHelper.objLog.Error($"[网关 三菱FX] 校验和不符：应答 {checksum:X2}、计算 {sum:X2}。");
			return ParseState.Error;
		}

		payload = new byte[points * 2];
		for (int i = 0; i < payload.Length; i++)
		{
			if (!TryParseHexChars(buffer, 1 + i * 2, 2, out int value))
			{
				payload = null;
				LogHelper.objLog.Error("[网关 三菱FX] 应答数据域不是十六进制字符。");
				return ParseState.Error;
			}
			payload[i] = (byte)value;
		}
		return ParseState.Valid;
	}

	/// <summary>
	/// 松下 MEWTOCOL-COM（公开规范）：请求 <c>%</c> + 2 位十六进制站号 + <c>#</c> + 命令 + 5 位十进制起始地址 +
	/// （多字读时）4 位十进制点数 + 2 位 BCC（从 <c>%</c> 到 BCC 前逐字节异或）+ CR；
	/// 单字读命令 <c>RD</c>，多字读命令 <c>RDD</c>。应答 <c>%</c> + 站号 + <c>$</c> + 命令回显 + 数据（每字 4 字符）
	/// + BCC + CR，异常应答分隔符为 <c>!</c> 后跟错误码。
	///
	/// 参数依据 <c>MewTocolModuleAddressParam.xml</c>：<c>StationNum</c>（默认 238）、<c>SoftElementType</c>（1=D、2=R）、
	/// <c>IntDataType</c>（1=16bit、2=32bit、3=BOOL）、<c>SoftElementAddress</c>、<c>SoftElementNum</c>、<c>OverTime</c>。
	/// 本批只实现 D（数据寄存器）的 RD/RDD；R 与 BOOL 走触点读（RC/RCP），数据形态不同，明确报不支持而不是拿字读冒充。
	/// </summary>
	private static int ReadMewTocol(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;
		int elementType = GetInt(entry, addressId, "SoftElementType", 1);
		if (elementType != 1)
		{
			return Fail($"[网关 松下 MewTocol] 地址 {addressId} 的 SoftElementType={elementType}（2=R）需触点读命令 RC/RCP，本驱动只实现 RD/RDD。");
		}

		int intDataType = GetInt(entry, addressId, "IntDataType", 1);
		if (intDataType == 3)
		{
			return Fail($"[网关 松下 MewTocol] 地址 {addressId} 的 IntDataType=3（BOOL）需触点读命令 RC/RCP，本驱动只实现 RD/RDD。");
		}
		if (intDataType != 1 && intDataType != 2)
		{
			return Fail($"[网关 松下 MewTocol] 地址 {addressId} 的 IntDataType={intDataType} 不在 1/2/3 内。");
		}

		int station = Math.Clamp(GetInt(entry, addressId, "StationNum", 238), 0, 255);
		int deviceAddress = GetInt(entry, addressId, "SoftElementAddress", 100);
		if (deviceAddress < 0 || deviceAddress > 99999)
		{
			return Fail($"[网关 松下 MewTocol] 地址 {addressId} 的 SoftElementAddress={deviceAddress} 超出 5 位十进制地址域。");
		}
		if (!TryResolvePoints(entry, addressId, "SoftElementNum", 10, dataSize, MewMaxPoints, out int points))
		{
			return SevGatewayRuntime.InvalidParam;
		}

		byte[] request = BuildMewTocolRead(station, deviceAddress, points);
		int timeoutMs = Timeout(entry, addressId);
		return Exchange(entry, transport, addressId, request, timeoutMs, dataSize, "松下 MewTocol",
			(byte[] buffer, int length, out byte[] payload) => ParseMewTocol(buffer, length, station, points, out payload),
			out data);
	}

	/// <summary>MewTocol 读请求：正文 + 2 位 BCC + CR。</summary>
	private static byte[] BuildMewTocolRead(int station, int deviceAddress, int points)
	{
		// 站号按 2 位十六进制（原厂 StationNum 默认 238=EEH）；数据寄存器地址与点数按十进制编号书写，
		// 与 MEWTOCOL-COM 中「DT 编号 / 点数」的十进制口径一致（单点用 RD 不带点数，多点用 RDD 追加 4 位点数）。
		string header = "%" + station.ToString("X2", CultureInfo.InvariantCulture)
			+ "#" + (points == 1 ? "RD" : "RDD")
			+ deviceAddress.ToString("D5", CultureInfo.InvariantCulture)
			+ (points == 1 ? string.Empty : points.ToString("D4", CultureInfo.InvariantCulture));
		byte[] body = Encoding.ASCII.GetBytes(header);
		byte bcc = 0;
		for (int i = 0; i < body.Length; i++)
		{
			bcc ^= body[i];
		}
		byte[] frame = new byte[body.Length + 3];
		Array.Copy(body, frame, body.Length);
		frame[body.Length] = HexChar((bcc >> 4) & 0x0F);
		frame[body.Length + 1] = HexChar(bcc & 0x0F);
		frame[body.Length + 2] = MewCr;
		return frame;
	}

	/// <summary>
	/// 解析 MewTocol 应答。应答头是 <c>%</c> + 站号 + <c>$</c> + 命令回显，命令回显按 2 字符（RD）与
	/// 3 字符（RDD）两种都接受：以「CR 位置 = 数据起点 + 4×点数 + 2」唯一确定数据起点，再用 BCC 校验兜底。
	/// </summary>
	private static ParseState ParseMewTocol(byte[] buffer, int length, int station, int points, out byte[] payload)
	{
		payload = null;
		if (length < 4)
		{
			return ParseState.Incomplete;
		}
		if (buffer[0] != (byte)'%')
		{
			return ParseState.Incomplete;
		}
		if (!TryParseHexChars(buffer, 1, 2, out int echoStation))
		{
			return ParseState.Incomplete;
		}
		if (echoStation != station)
		{
			LogHelper.objLog.Error($"[网关 松下 MewTocol] 应答站号 {echoStation:X2} 与配置站号 {station:X2} 不一致。");
			return ParseState.Error;
		}
		if (buffer[3] == (byte)'!')
		{
			int errorEnd = IndexOfCr(buffer, length, 4);
			string code = errorEnd > 4 ? Encoding.ASCII.GetString(buffer, 4, errorEnd - 4) : "?";
			LogHelper.objLog.Error($"[网关 松下 MewTocol] PLC 返回异常应答（错误码 {code}）。");
			return ParseState.Error;
		}
		if (length < 6)
		{
			return ParseState.Incomplete;
		}
		if (buffer[3] != (byte)'$' || buffer[4] != (byte)'R' || buffer[5] != (byte)'D')
		{
			return ParseState.Incomplete;
		}

		int dataChars = points * 4;
		int dataStart = -1;
		for (int headerChars = 2; headerChars <= 3; headerChars++)
		{
			// headerChars=2 → 命令回显 2 字符（RD）；=3 → 回显 3 字符（RDD）。
			// 数据只含十六进制字符，单靠字符判断会与回显里的 D 混淆，因此用「CR 恰好落在 数据起点+4×点数+2」定界。
			int start = 4 + headerChars;
			int crIndex = start + dataChars + 2;
			if (crIndex >= length)
			{
				continue;
			}
			if (buffer[crIndex] != MewCr)
			{
				continue;
			}
			dataStart = start;
			break;
		}
		if (dataStart < 0)
		{
			return ParseState.Incomplete;
		}

		int bccOffset = dataStart + dataChars;
		int actual = 0;
		for (int i = 0; i < bccOffset; i++)
		{
			actual ^= buffer[i];
		}
		if (!TryParseHexChars(buffer, bccOffset, 2, out int expected))
		{
			return ParseState.Incomplete;
		}
		if (actual != expected)
		{
			LogHelper.objLog.Error($"[网关 松下 MewTocol] BCC 校验失败：应答 {expected:X2}、计算 {actual:X2}。");
			return ParseState.Error;
		}

		payload = new byte[points * 2];
		for (int i = 0; i < payload.Length; i++)
		{
			if (!TryParseHexChars(buffer, dataStart + i * 2, 2, out int value))
			{
				payload = null;
				LogHelper.objLog.Error("[网关 松下 MewTocol] 应答数据域不是十六进制字符。");
				return ParseState.Error;
			}
			payload[i] = (byte)value;
		}
		return ParseState.Valid;
	}

	/// <summary>
	/// 横河 PC-Link（<c>PClinkModule</c>）。
	///
	/// 帧格式说明（不确定性必须显式）：原厂地址页签只声明了 <c>ProtocolType</c>（1=RTU、2=ASCII）、
	/// <c>RegisterAddress</c>、<c>RegisterNum</c>、<c>CpuNo</c>（1..4）、<c>IntType</c>；参数集与
	/// <c>ModbusModuleAddressParam.xml</c> 同构，而仓库内没有横河专用 PC-Link 帧的反编译证据。
	/// 因此这里按 Modbus 读保持寄存器（功能码 03H）组帧：<c>CpuNo</c> 作从站号，串口按 <c>ProtocolType</c>
	/// 区分 RTU/ASCII，TCP/UDP 走 MBAP（与 <c>SevModbusDeviceDriver</c> 同口径：<c>ProtocolType</c> 只作用于串口），
	/// 并复用已迁移的 <see cref="SevModbusFrame"/>，不在此另造帧。若现场确认是横河专有帧，需先补原厂证据再替换本方法。
	/// </summary>
	private static int ReadPcLink(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;
		int cpuNo = Math.Clamp(GetInt(entry, addressId, "CpuNo", 1), 1, 255);
		int protocolType = GetInt(entry, addressId, "ProtocolType", 1);
		if (protocolType != 1 && protocolType != 2)
		{
			return Fail($"[网关 横河PClink] 地址 {addressId} 的 ProtocolType={protocolType} 不在 1=RTU / 2=ASCII 内。");
		}
		int startAddress = Math.Clamp(GetInt(entry, addressId, "RegisterAddress", 0), 0, ushort.MaxValue);
		if (!TryResolvePoints(entry, addressId, "RegisterNum", 2, dataSize, PcLinkMaxRegisters, out int count))
		{
			return SevGatewayRuntime.InvalidParam;
		}
		int timeoutMs = Timeout(entry, addressId);

		bool serial = transport is SevSerialTransport;
		bool ascii = serial && protocolType == 2;
		byte[] request;
		ushort transactionId = 0;
		if (serial)
		{
			request = SevModbusFrame.BuildReadRequest((byte)cpuNo, SevModbusFrame.FunctionReadHolding, (ushort)startAddress, (ushort)count, ascii);
		}
		else
		{
			transactionId = NextTransactionId();
			request = SevModbusFrame.BuildReadRequestTcp(transactionId, (byte)cpuNo, SevModbusFrame.FunctionReadHolding, (ushort)startAddress, (ushort)count);
		}

		string protocol = serial ? (ascii ? "横河PClink/RTU-ASCII" : "横河PClink/RTU") : "横河PClink/TCP-MBAP";
		bool tcp = !serial;
		return Exchange(entry, transport, addressId, request, timeoutMs, dataSize, protocol,
			(byte[] buffer, int length, out byte[] payload) => ParsePcLink(buffer, length, (byte)cpuNo, ascii, tcp, transactionId, out payload),
			out data);
	}

	/// <summary>PClink 应答解析：串口交给 Modbus RTU/ASCII 解析器，TCP/UDP 交给 MBAP 解析器。</summary>
	private static ParseState ParsePcLink(byte[] buffer, int length, byte cpuNo, bool ascii, bool tcp, ushort transactionId, out byte[] payload)
	{
		payload = null;
		// 解析器要求整帧到齐且校验通过；未到齐/校验不过一律按「未收全」继续等（与 Modbus 驱动同口径），超时后报错。
		bool parsed = tcp
			? SevModbusFrame.TryParseReadResponseTcp(buffer, length, transactionId, cpuNo, SevModbusFrame.FunctionReadHolding, out payload)
			: SevModbusFrame.TryParseReadResponse(buffer, length, cpuNo, SevModbusFrame.FunctionReadHolding, ascii, out payload);
		return parsed ? ParseState.Valid : ParseState.Incomplete;
	}

	/// <summary>
	/// 一问一答：清空残留 → 发送 → 轮询窥视并按解析器结论决定继续等 / 取走 / 报错；成功后按调用方要的字节数截断。
	/// 等待口径沿用 <c>SevModbusDeviceDriver</c>（5ms 轮询、<c>Environment.TickCount64</c> 截止时间）。
	/// </summary>
	private static int Exchange(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
		byte[] request, int timeoutMs, int dataSize, string protocol, FrameParser parser, out byte[] data)
	{
		data = null;
		transport.ClearReceived();
		try
		{
			transport.Send(request);
		}
		catch (Exception ex)
		{
			return Fail($"[网关 {protocol}] 地址 {addressId} 请求发送失败（设备={entry?.Name}）：{ex.Message}");
		}

		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (available > 0)
			{
				byte[] peek = transport.PeekReceived(Math.Min(available, PeekWindow));
				ParseState state = parser(peek, peek.Length, out byte[] payload);
				if (state == ParseState.Valid)
				{
					transport.TakeReceived(peek.Length);
					if (payload.Length > dataSize)
					{
						Array.Resize(ref payload, dataSize);
					}
					data = payload;
					return SevGatewayRuntime.Ok;
				}
				if (state == ParseState.Error)
				{
					// 解析器已写日志：明确错误不再等到超时。
					return SevGatewayRuntime.InvalidParam;
				}
			}
			Thread.Sleep(5);
		}

		return Fail($"[网关 {protocol}] 地址 {addressId} 读超时 {timeoutMs}ms（设备={entry?.Name}）。");
	}

	/// <summary>Modbus TCP 事务号：一问一答递增，用于把响应与请求配对。</summary>
	private static ushort NextTransactionId()
	{
		return (ushort)(Interlocked.Increment(ref _transactionSeed) & 0xFFFF);
	}

	/// <summary>超时：地址参数 <c>OverTime</c>，下限 50ms（与 Modbus 驱动一致），缺省 200ms（XML DefaultValue）。</summary>
	private static int Timeout(SevGatewayModuleEntry entry, int addressId)
	{
		return Math.Clamp(GetInt(entry, addressId, "OverTime", DefaultTimeoutMs), MinTimeoutMs, MaxTimeoutMs);
	}

	/// <summary>
	/// 取点数参数：缺省用 XML 的 DefaultValue；配置为 0 时按调用方要的字节数换算（每点 2 字节，与 Modbus 同口径）；
	/// 超过单帧上限直接报错（分帧读未实现，不静默少读一段冒充成功）。
	/// </summary>
	private static bool TryResolvePoints(SevGatewayModuleEntry entry, int addressId, string paramName, int fallback, int dataSize, int maxPoints, out int points)
	{
		points = GetInt(entry, addressId, paramName, fallback);
		if (points <= 0)
		{
			points = Math.Max(1, dataSize / 2);
		}
		if (points > maxPoints)
		{
			LogHelper.objLog.Error($"[网关 日系协议] 地址 {addressId} 的 {paramName}={points} 超过单帧上限 {maxPoints}，分帧读未实现。");
			return false;
		}
		return true;
	}

	/// <summary>
	/// 读参数：键 <c>{addressId}#{name}</c>，地址级缺省时回落到设备级 <c>-1#{name}</c>；
	/// 两处都没有才用 XML 默认值。键口径与 <c>SevGatewayRuntime.ParamKey</c> 一致。
	/// </summary>
	private static int GetInt(SevGatewayModuleEntry entry, int addressId, string name, int fallback)
	{
		if (entry != null && TryGetInt(entry, addressId, name, out int value))
		{
			return value;
		}
		if (entry != null && addressId >= 0 && TryGetInt(entry, -1, name, out value))
		{
			return value;
		}
		return fallback;
	}

	private static bool TryGetInt(SevGatewayModuleEntry entry, int addressId, string name, out int value)
	{
		value = 0;
		if (entry?.Params == null || !entry.Params.TryGetValue(addressId + "#" + name, out string text) || string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		return int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
	}

	private static int Fail(string message)
	{
		LogHelper.objLog.Error(message);
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>把 0..15 写成十六进制 ASCII 字符（大写）。</summary>
	private static byte HexChar(int value)
	{
		return (byte)(value < 10 ? '0' + value : 'A' + value - 10);
	}

	/// <summary>按十六进制书写 <paramref name="digits"/> 个字符（高位在前），返回下一写入位置。</summary>
	private static int WriteHexAscii(byte[] buffer, int offset, int value, int digits)
	{
		for (int i = digits - 1; i >= 0; i--)
		{
			buffer[offset + i] = HexChar(value & 0x0F);
			value >>= 4;
		}
		return offset + digits;
	}

	/// <summary>写入定长 ASCII 文本，返回下一写入位置。</summary>
	private static int WriteText(byte[] buffer, int offset, string text)
	{
		for (int i = 0; i < text.Length; i++)
		{
			buffer[offset + i] = (byte)text[i];
		}
		return offset + text.Length;
	}

	/// <summary>解析 <paramref name="count"/> 个十六进制 ASCII 字符（大小写均可）。</summary>
	private static bool TryParseHexChars(byte[] buffer, int offset, int count, out int value)
	{
		value = 0;
		if (buffer == null || offset < 0 || count <= 0 || offset + count > buffer.Length)
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			int digit = HexDigit(buffer[offset + i]);
			if (digit < 0)
			{
				return false;
			}
			value = (value << 4) | digit;
		}
		return true;
	}

	private static int HexDigit(byte value)
	{
		if (value >= (byte)'0' && value <= (byte)'9')
		{
			return value - '0';
		}
		if (value >= (byte)'A' && value <= (byte)'F')
		{
			return value - 'A' + 10;
		}
		if (value >= (byte)'a' && value <= (byte)'f')
		{
			return value - 'a' + 10;
		}
		return -1;
	}

	/// <summary>比较缓冲区中一段 ASCII 文本是否与 <paramref name="text"/> 相同。</summary>
	private static bool AsciiEquals(byte[] buffer, int offset, string text)
	{
		if (buffer == null || offset < 0 || offset + text.Length > buffer.Length)
		{
			return false;
		}
		for (int i = 0; i < text.Length; i++)
		{
			if (buffer[offset + i] != (byte)text[i])
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// 单地址写（虚表 <c>+0x40</c> / mode 4）：原厂把整段缓冲作为一个 bytes 值交给同一
	/// <c>WriteArrayAssembly</c>，与 <see cref="SendValues"/> 单项写入等价（四族脚本的 bytes 分支）。
	/// </summary>
	internal override int WriteSingle(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		SevSendValue value, int addressId)
	{
		return WriteSingleAsBytes(entry, transport, value, addressId);
	}

	/// <summary>从 <paramref name="from"/> 起找 CR（未找到返回 -1）。</summary>
	private static int IndexOfCr(byte[] buffer, int length, int from)
	{
		for (int i = from; i < length; i++)
		{
			if (buffer[i] == MewCr)
			{
				return i;
			}
		}
		return -1;
	}
}
