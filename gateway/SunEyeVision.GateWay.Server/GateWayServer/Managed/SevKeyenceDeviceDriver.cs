using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 基恩士 KV 与汇川 H2U 的按地址读驱动。
///
/// 依据：
/// <list type="bullet">
/// <item>设备名 <c>KeyenceModule</c> / <c>InovanceH2UModule</c> 来自
/// <c>GateWay/Module/DeviceItemInfo.xml</c>（第 18、21 行，通信设备段）。</item>
/// <item>基恩士地址参数来源 <c>GateWay/Module/KeyenceModule/KeyenceModuleAddressParam.xml</c>：
/// <c>OrderType</c>（1=RD、2=RDS、3=WR、4=WRS，默认 1）、<c>IntDataType</c>（1=16bit、2=32bit，默认 1）、
/// <c>SoftElementType</c>（1=DM、2=MR、3=W，默认 1）、<c>SoftElementAddress</c>（0..65535，默认 100）、
/// <c>SoftElementNum</c>（1..128，默认 10，只在读地址时有效）、<c>OverTime</c>（默认 200ms）。
/// 枚举取值以 <c>KeyenceModuleAddressAlgorithmTab.xml</c> 的 <c>EnumEntry.Value</c> 为准
/// （<c>SoftElementType</c> 的 DM=0x1、MR=0x2、W=3；<c>IntDataType</c> 的 16bit=0x1、32bit=0x2、BOOL=0x3 且 BOOL 被
/// <c>IsVisibilty=False</c> 隐藏）。</item>
/// <item>基恩士通信参数来源 <c>KeyenceModuleParam.xml</c>：<c>Communicationmode</c>（默认 1）、<c>TargetIP</c>(127.0.0.1)、
/// <c>TargetPort</c>(8501)、<c>Baudrate</c>(9600)、<c>DataBits</c>(8)、<c>Parity</c>(0)、<c>StopBits</c>(0)、
/// <c>ReadIntervalTimeout</c>(5)、<c>PollTime</c>(10)。这些在建传输时消费（<c>SevGatewayRuntime.CreateProtocolDeviceTransport</c>），
/// 驱动层只用承载形态（串口 / TCP）判断帧编码，不重复解析连接参数。</item>
/// <item>汇川地址参数来源 <c>GateWay/Module/InovanceH2UModule/InovanceH2UModuleAddressParam.xml</c>：
/// <c>StationNum</c>（0..65535，默认 0）、<c>SoftElementType</c>（仅 <c>DType</c>=1）、
/// <c>IntDataType</c>（1=16bit、2=32bit）、<c>SoftElementAddress</c>（0..65535，默认 100）、
/// <c>SoftElementNum</c>（1..128，默认 10）、<c>OverTime</c>（默认 200ms）。
/// 该 XML 没有功能码字段、没有协议类型（RTU/ASCII）字段，因此按 H2U 公开的 Modbus 兼容地址表取
/// 「D 区 = 保持寄存器、D0 起始偏移 0」，用功能码 0x03 读；串口按 Modbus RTU，TCP/UDP 按 Modbus TCP(MBAP)。</item>
/// </list>
///
/// 基恩士帧格式为公开的 KV 上位链路 ASCII 命令：<c>RD</c>（字读）/ <c>RDS</c>（位读）+ 软元件名 + 十进制地址
/// (+ <c>.</c> + 点数) + CR。XML 未声明任何校验字段（无 BCC/校验和参数），因此不在帧尾追加校验字节，
/// 只在接收侧做 CR 行边界、错误码与数值格式校验——不臆造校验算法。
///
/// 本轮范围：只实现「按地址读」。写入（<c>OrderType</c> 为 WR/WRS）与位地址二次解释不在本轮范围内，
/// 遇到即记录错误并返回 <see cref="SevGatewayRuntime.InvalidParam"/>。
/// </summary>
internal sealed class SevKeyenceDeviceDriver : SevGatewayDeviceDriver
{
	/// <summary>基恩士设备模块名（<c>GateWay/Module/DeviceItemInfo.xml</c>）。</summary>
	private const string ModuleKeyence = "KeyenceModule";

	/// <summary>汇川 H2U 设备模块名（同上）。</summary>
	private const string ModuleInovanceH2U = "InovanceH2UModule";

	/// <summary>KV 上位链路命令字：字设备读（<c>OrderType</c>=1）。</summary>
	private const string CommandReadWord = "RD";

	/// <summary>KV 上位链路命令字：位设备读（<c>OrderType</c>=2）。</summary>
	private const string CommandReadBit = "RDS";

	/// <summary>KV 上位链路帧结束符 CR（0x0D）。</summary>
	private const byte TerminatorCr = 0x0D;

	/// <summary>单次读的最大软元件点数（XML <c>SoftElementNum</c> 的 MaxValue=128）。</summary>
	private const int MaxSoftElementPoints = 128;

	/// <summary>Modbus 单次读最多 125 个寄存器（公开规范上限）。</summary>
	private const int MaxModbusRegisters = 125;

	/// <summary>接收缓冲上限：ASCII 行一旦超过该长度视为帧异常，不再等待 CR。</summary>
	private const int MaxLineLength = 4096;

	/// <summary>Modbus TCP 事务号种子（一问一答递增，仅用于把响应与请求配对）。</summary>
	private static int _transactionSeed;

	internal override int Read(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;

		if (transport == null)
		{
			LogHelper.objLog.Error($"[网关 PLC] 地址 {addressId} 读失败：传输为空（设备={(entry == null ? "?" : entry.Name)}）。");
			return SevGatewayRuntime.InvalidParam;
		}

		if (addressId < 0)
		{
			// 设备级（无地址）读取没有软元件语义，保持透传取队列（与 SevModbusDeviceDriver / S7 驱动同口径）。
			data = transport.TakeReceived(dataSize);
			return SevGatewayRuntime.Ok;
		}

		if (entry == null)
		{
			LogHelper.objLog.Error($"[网关 PLC] 地址 {addressId} 读失败：模块为空。");
			return SevGatewayRuntime.InvalidParam;
		}

		if (string.Equals(entry.Name, ModuleKeyence, StringComparison.Ordinal))
		{
			return ReadKeyence(entry, transport, addressId, dataSize, out data);
		}
		if (string.Equals(entry.Name, ModuleInovanceH2U, StringComparison.Ordinal))
		{
			return ReadInovanceH2U(entry, transport, addressId, dataSize, out data);
		}

		LogHelper.objLog.Error($"[网关 PLC] 设备 {entry.Name}（id={entry.Id}）不在本驱动支持范围（{ModuleKeyence}/{ModuleInovanceH2U}），拒绝组帧。");
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>
	/// 基恩士 KV：按 <c>KeyenceModuleAddressParam.xml</c> 的 <c>OrderType</c>/<c>SoftElementType</c>/
	/// <c>SoftElementAddress</c>/<c>SoftElementNum</c> 组 KV 上位链路 ASCII 读命令。
	/// </summary>
	private static int ReadKeyence(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;

		// KV 上位链路是串口（RS-232C/RS-422）与 TCP 承载的点对点问答；UDP 无公开的 KV 上位链路承载方式。
		if (transport is SevUdpTransport)
		{
			LogHelper.objLog.Error($"[网关 Keyence] 设备 {entry.Name} 当前承载为 UDP，KV 上位链路不支持 UDP，无法读地址 {addressId}。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (!transport.IsOpen)
		{
			LogHelper.objLog.Error($"[网关 Keyence] 设备 {entry.Name}（id={entry.Id}）未连接，无法读地址 {addressId}。");
			return SevGatewayRuntime.InvalidParam;
		}

		// OrderType：1=RD（字读）、2=RDS（位读）、3=WR、4=WRS（写入，不能用于读）。
		int orderType = GetAddressInt(entry, addressId, "OrderType", 1);
		bool bitRead;
		switch (orderType)
		{
		case 1:
			bitRead = false;
			break;
		case 2:
			bitRead = true;
			break;
		case 3:
		case 4:
			LogHelper.objLog.Error($"[网关 Keyence] 地址 {addressId} 的 OrderType={orderType}（{(orderType == 3 ? "WR" : "WRS")}）是写入命令，不能用于读。");
			return SevGatewayRuntime.InvalidParam;
		default:
			LogHelper.objLog.Error($"[网关 Keyence] 地址 {addressId} 的 OrderType={orderType} 不在 1(RD)/2(RDS)/3(WR)/4(WRS) 内，无法组帧。");
			return SevGatewayRuntime.InvalidParam;
		}

		// SoftElementType：1=DM、2=MR、3=W（KeyenceModuleAddressAlgorithmTab.xml 的 EnumEntry.Value）。
		int softElementType = GetAddressInt(entry, addressId, "SoftElementType", 1);
		string device;
		switch (softElementType)
		{
		case 1:
			device = "DM";
			break;
		case 2:
			device = "MR";
			break;
		case 3:
			device = "W";
			break;
		default:
			LogHelper.objLog.Error($"[网关 Keyence] 地址 {addressId} 的 SoftElementType={softElementType} 不在 1(DM)/2(MR)/3(W) 内，无法组帧。");
			return SevGatewayRuntime.InvalidParam;
		}

		// IntDataType：1=16bit（每点 1 字）、2=32bit（每点 2 字）、3=BOOL（每点 1 位，仅位读有意义）。
		int intDataType = GetAddressInt(entry, addressId, "IntDataType", 1);
		int registersPerPoint;
		int bytesPerPoint;
		switch (intDataType)
		{
		case 1:
			registersPerPoint = 1;
			bytesPerPoint = 2;
			break;
		case 2:
			registersPerPoint = 2;
			bytesPerPoint = 4;
			break;
		case 3:
			registersPerPoint = 0;
			bytesPerPoint = 1;
			break;
		default:
			LogHelper.objLog.Error($"[网关 Keyence] 地址 {addressId} 的 IntDataType={intDataType} 不在 1(16bit)/2(32bit)/3(BOOL) 内，无法组帧。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (intDataType == 3 && !bitRead)
		{
			// BOOL 只能配 RDS；RD 读回的是字，按 BOOL 解释会得到错误的数据长度。
			LogHelper.objLog.Error($"[网关 Keyence] 地址 {addressId} 的 IntDataType=3(BOOL) 与 OrderType=1(RD 字读) 冲突，应为 OrderType=2(RDS)。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (intDataType != 3 && bitRead)
		{
			LogHelper.objLog.Error($"[网关 Keyence] 地址 {addressId} 的 OrderType=2(RDS 位读) 与 IntDataType={intDataType}(字数据) 冲突，应为 OrderType=1(RD)。");
			return SevGatewayRuntime.InvalidParam;
		}

		int softAddress = GetAddressInt(entry, addressId, "SoftElementAddress", 100);
		if (softAddress < 0 || softAddress > 65535)
		{
			LogHelper.objLog.Error($"[网关 Keyence] 地址 {addressId} 的 SoftElementAddress={softAddress} 越界（0..65535），无法组帧。");
			return SevGatewayRuntime.InvalidParam;
		}

		int points = Math.Clamp(GetAddressInt(entry, addressId, "SoftElementNum", 10), 1, MaxSoftElementPoints);
		if (dataSize > 0)
		{
			// 调用方要的字节数比配置点数少时按需读，避免多读一段寄存器。
			int needed = (dataSize + bytesPerPoint - 1) / bytesPerPoint;
			if (needed > 0 && needed < points)
			{
				points = needed;
			}
		}

		// RD 的点数单位是「字」，32bit 每点占 2 字；RDS 的点数单位是「位」。
		int wirePoints = intDataType == 2 ? points * registersPerPoint : points;
		if (wirePoints > MaxSoftElementPoints)
		{
			LogHelper.objLog.Error($"[网关 Keyence] 地址 {addressId} 换算后需读 {wirePoints} 字，超过 KV 单条命令上限 {MaxSoftElementPoints}。");
			return SevGatewayRuntime.InvalidParam;
		}

		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);
		byte[] request = BuildKeyenceReadCommand(bitRead ? CommandReadBit : CommandReadWord, device, softAddress, wirePoints);

		// 一问一答：发前丢弃残留，避免上一帧的尾巴让本次应答错位。
		transport.ClearReceived();
		try
		{
			transport.Send(request);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关 Keyence] 地址 {addressId} 读命令发送失败（设备={entry.Name}）：{ex.Message}");
			return SevGatewayRuntime.InvalidParam;
		}

		if (!TryReceiveLine(transport, timeoutMs, out string line))
		{
			LogHelper.objLog.Error(
				$"[网关 Keyence] 地址 {addressId} 读超时 {timeoutMs}ms（设备={entry.Name} 命令={(bitRead ? CommandReadBit : CommandReadWord)}{device}{softAddress} 点数={wirePoints}）。");
			return SevGatewayRuntime.InvalidParam;
		}

		if (IsKeyenceErrorLine(line))
		{
			LogHelper.objLog.Error($"[网关 Keyence] 地址 {addressId} 读被设备拒绝，KV 返回错误码「{line}」（设备={entry.Name}）。");
			return SevGatewayRuntime.InvalidParam;
		}

		bool parsed;
		if (bitRead)
		{
			parsed = TryParseKeyenceBitValues(line, points, out data);
		}
		else
		{
			parsed = TryParseKeyenceWordValues(line, wirePoints, out data);
		}
		if (!parsed)
		{
			return SevGatewayRuntime.InvalidParam;
		}

		// 调用方要的字节数更小时截断，多读的部分丢弃（不补零、不伪造）。
		if (dataSize > 0 && data.Length > dataSize)
		{
			Array.Resize(ref data, dataSize);
		}
		return SevGatewayRuntime.Ok;
	}

	/// <summary>
	/// 组 KV 上位链路读命令：<c>命令字 + 软元件名 + 十进制地址 (+ "." + 点数) + CR</c>。
	/// 点数省略时表示读 1 点（公开 KV 上位链路命令格式）；XML 未声明校验字段，故帧尾只有 CR。
	/// </summary>
	private static byte[] BuildKeyenceReadCommand(string command, string device, int address, int points)
	{
		StringBuilder builder = new StringBuilder(command.Length + device.Length + 8);
		builder.Append(command);
		builder.Append(device);
		builder.Append(address.ToString(CultureInfo.InvariantCulture));
		if (points > 1)
		{
			builder.Append('.');
			builder.Append(points.ToString(CultureInfo.InvariantCulture));
		}
		builder.Append((char)TerminatorCr);
		return Encoding.ASCII.GetBytes(builder.ToString());
	}

	/// <summary>KV 错误应答：正文以 <c>E</c> + 数字开头（公开上位链路的错误码形式）。</summary>
	private static bool IsKeyenceErrorLine(string line)
	{
		return line.Length >= 2
			&& (line[0] == 'E' || line[0] == 'e')
			&& char.IsDigit(line[1]);
	}

	/// <summary>
	/// 解析 RD 应答：以空格/逗号/制表符/点分隔的十进制字值，每个字按低字节在前放入 2 字节。
	/// 值个数不足请求点数视为应答不完整，不做补零伪装；多于请求点数只取前 <paramref name="expectedWords"/> 个。
	/// </summary>
	private static bool TryParseKeyenceWordValues(string line, int expectedWords, out byte[] data)
	{
		data = null;
		string[] tokens = line.Split(new[] { ' ', '\t', ',', '.' }, StringSplitOptions.RemoveEmptyEntries);
		if (tokens.Length < expectedWords)
		{
			LogHelper.objLog.Error($"[网关 Keyence] RD 应答只有 {tokens.Length} 个字，少于请求的 {expectedWords} 个（应答「{line}」）。");
			return false;
		}
		byte[] buffer = new byte[expectedWords * 2];
		for (int i = 0; i < expectedWords; i++)
		{
			if (!int.TryParse(tokens[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
			{
				LogHelper.objLog.Error($"[网关 Keyence] RD 应答第 {i + 1} 个值「{tokens[i]}」不是十进制整数（应答「{line}」）。");
				return false;
			}
			buffer[i * 2] = (byte)(value & 0xFF);
			buffer[i * 2 + 1] = (byte)((value >> 8) & 0xFF);
		}
		data = buffer;
		return true;
	}

	/// <summary>
	/// 解析 RDS 应答：连续的 '0'/'1' 位串，每位按 1 字节（0x00/0x01）返回，与 <c>IntDataType</c>=BOOL 的每点 1 字节对应。
	/// 位串长度不足视为应答不完整。
	/// </summary>
	private static bool TryParseKeyenceBitValues(string line, int expectedBits, out byte[] data)
	{
		data = null;
		string text = line.Trim();
		if (text.Length < expectedBits)
		{
			LogHelper.objLog.Error($"[网关 Keyence] RDS 应答位串长度 {text.Length}，少于请求的 {expectedBits} 位（应答「{line}」）。");
			return false;
		}
		byte[] buffer = new byte[expectedBits];
		for (int i = 0; i < expectedBits; i++)
		{
			char ch = text[i];
			if (ch != '0' && ch != '1')
			{
				LogHelper.objLog.Error($"[网关 Keyence] RDS 应答第 {i + 1} 个字符「{ch}」不是位值（应答「{line}」）。");
				return false;
			}
			buffer[i] = ch == '1' ? (byte)1 : (byte)0;
		}
		data = buffer;
		return true;
	}

	/// <summary>
	/// 汇川 H2U：按 <c>InovanceH2UModuleAddressParam.xml</c> 的站号 / D 区地址 / 点数组 Modbus 读保持寄存器请求。
	/// 该 XML 无功能码与协议类型字段，故固定 0x03（D 区=保持寄存器）；串口 RTU，TCP/UDP 用 MBAP。
	/// </summary>
	private static int ReadInovanceH2U(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;

		if (!transport.IsOpen)
		{
			LogHelper.objLog.Error($"[网关 汇川H2U] 设备 {entry.Name}（id={entry.Id}）未连接，无法读地址 {addressId}。");
			return SevGatewayRuntime.InvalidParam;
		}

		// SoftElementType：XML 只声明了 DType=1（D 区），其余软元件无取值，遇到即拒绝而不是猜区域。
		int softElementType = GetAddressInt(entry, addressId, "SoftElementType", 1);
		if (softElementType != 1)
		{
			LogHelper.objLog.Error($"[网关 汇川H2U] 地址 {addressId} 的 SoftElementType={softElementType}，但 InovanceH2UModuleAddressAlgorithmTab.xml 只声明 DType=1(D 区)，拒绝组帧。");
			return SevGatewayRuntime.InvalidParam;
		}

		// IntDataType：1=16bit（1 个寄存器）、2=32bit（2 个寄存器）。
		int intDataType = GetAddressInt(entry, addressId, "IntDataType", 1);
		int registersPerPoint;
		switch (intDataType)
		{
		case 1:
			registersPerPoint = 1;
			break;
		case 2:
			registersPerPoint = 2;
			break;
		default:
			LogHelper.objLog.Error($"[网关 汇川H2U] 地址 {addressId} 的 IntDataType={intDataType} 不在 1(16bit)/2(32bit) 内，无法组帧。");
			return SevGatewayRuntime.InvalidParam;
		}

		int station = Math.Clamp(GetAddressInt(entry, addressId, "StationNum", 0), 0, 255);
		int start = GetAddressInt(entry, addressId, "SoftElementAddress", 100);
		if (start < 0 || start > ushort.MaxValue)
		{
			LogHelper.objLog.Error($"[网关 汇川H2U] 地址 {addressId} 的 SoftElementAddress={start} 越界（0..65535），无法组帧。");
			return SevGatewayRuntime.InvalidParam;
		}

		int points = Math.Clamp(GetAddressInt(entry, addressId, "SoftElementNum", 10), 1, MaxModbusRegisters);
		int count = points * registersPerPoint;
		if (dataSize > 0)
		{
			// 调用方要的字节数较少时按需少读（每寄存器 2 字节），至少 1 个寄存器。
			int needed = Math.Max(1, (dataSize + 1) / 2);
			if (needed < count)
			{
				count = needed;
			}
		}
		if (count > MaxModbusRegisters)
		{
			LogHelper.objLog.Error($"[网关 汇川H2U] 地址 {addressId} 换算后需读 {count} 个寄存器，超过 Modbus 单次读上限 {MaxModbusRegisters}。");
			return SevGatewayRuntime.InvalidParam;
		}

		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);
		bool serial = transport is SevSerialTransport;
		byte[] request;
		ushort transactionId = 0;
		if (serial)
		{
			// XML 未声明 ASCII/RTU 选项，按 H2U 出厂默认的 Modbus RTU 组帧。
			request = SevModbusFrame.BuildReadRequest((byte)station, SevModbusFrame.FunctionReadHolding, (ushort)start, (ushort)count, false);
		}
		else
		{
			transactionId = NextTransactionId();
			request = SevModbusFrame.BuildReadRequestTcp(transactionId, (byte)station, SevModbusFrame.FunctionReadHolding, (ushort)start, (ushort)count);
		}

		transport.ClearReceived();
		try
		{
			transport.Send(request);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关 汇川H2U] 地址 {addressId} 读请求发送失败（设备={entry.Name}）：{ex.Message}");
			return SevGatewayRuntime.InvalidParam;
		}

		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (available > 0)
			{
				byte[] peek = transport.PeekReceived(Math.Min(available, 512));
				byte[] payload = null;
				bool parsed = serial
					? SevModbusFrame.TryParseReadResponse(peek, peek.Length, (byte)station, SevModbusFrame.FunctionReadHolding, false, out payload)
					: SevModbusFrame.TryParseReadResponseTcp(peek, peek.Length, transactionId, (byte)station, SevModbusFrame.FunctionReadHolding, out payload);
				if (parsed)
				{
					transport.TakeReceived(peek.Length);
					if (dataSize > 0 && payload.Length > dataSize)
					{
						Array.Resize(ref payload, dataSize);
					}
					data = payload;
					return SevGatewayRuntime.Ok;
				}
			}
			Thread.Sleep(5);
		}

		LogHelper.objLog.Error(
			$"[网关 汇川H2U] 地址 {addressId} 读超时 {timeoutMs}ms（设备={entry.Name} 站号={station} 起始={start} 数量={count} 承载={(serial ? "串口/RTU" : "MBAP")}）。");
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>Modbus TCP 事务号：一问一答递增，用于把响应与请求配对。</summary>
	private static ushort NextTransactionId()
	{
		return (ushort)(Interlocked.Increment(ref _transactionSeed) & 0xFFFF);
	}

	/// <summary>
	/// 等一行 ASCII 应答（以 CR 结尾）并返回去掉 CR/LF 的正文。
	/// 应答可能分多段到达，先窥视确认 CR 出现再取走；超时或超过 <see cref="MaxLineLength"/> 返回 false。
	/// </summary>
	private static bool TryReceiveLine(SevGatewayTransport transport, int timeoutMs, out string line)
	{
		line = null;
		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (available > 0)
			{
				byte[] peek = transport.PeekReceived(Math.Min(available, MaxLineLength));
				int cr = Array.IndexOf(peek, TerminatorCr);
				if (cr >= 0)
				{
					transport.TakeReceived(cr + 1);
					line = Encoding.ASCII.GetString(peek, 0, cr).Trim();
					return true;
				}
				if (peek.Length >= MaxLineLength)
				{
					LogHelper.objLog.Error($"[网关 Keyence] 接收缓冲已达 {MaxLineLength} 字节仍未见到 CR，丢弃该段以避免无界等待。");
					transport.TakeReceived(peek.Length);
					return false;
				}
			}
			Thread.Sleep(5);
		}
		return false;
	}

	/// <summary>读地址级参数（键 <c>{addressId}#{name}</c>），未配置时用 XML 声明的默认值。</summary>
	private static int GetAddressInt(SevGatewayModuleEntry entry, int addressId, string name, int fallback)
	{
		if (entry.Params.TryGetValue(addressId + "#" + name, out string value)
			&& !string.IsNullOrEmpty(value)
			&& int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
		{
			return parsed;
		}
		return fallback;
	}

	/// <summary>
	/// 批量写（原厂模块虚表 <c>+0x48</c>）：
	/// <list type="bullet">
	/// <item><c>KeyenceModule</c> → <c>KeyenceModule.py:60-189</c>：固定 <c>WRS</c> 命令（脚本不读 <c>OrderType</c>），
	/// 帧 <c>"WRS " + 软元件名 + 地址 + " " + 点数 + 每值 " 值" + CR</c>，回包必须恰好 <c>"OK\r\n"</c>（220-225 行）。</item>
	/// <item><c>InovanceH2UModule</c> → <c>InovanceH2UModule.py:146-222</c>：<c>05 + 站号 + "FFWW" + "E" + "D" + 地址 +
	/// 点数 + 数据</c>，回包首字节 <c>0x06</c> 且长度 ≥5（225-240 行）。</item>
	/// </list>
	/// 原厂失败码口径：未连接 <c>0xE0000105</c>、地址节点不存在 <c>0xE0000001</c>、组帧或回包解析失败 <c>0xE0000018</c>。
	/// </summary>
	internal override int SendValues(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		IReadOnlyList<SevSendValue> values, string separator, int addressId)
	{
		if (entry == null || transport == null)
		{
			LogHelper.objLog.Error("[网关 PLC] 批量写入参为空（entry/transport），无法组帧。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (addressId < 0)
		{
			LogHelper.objLog.Error(
				$"[网关 PLC] 设备 {entry.Name}（id={entry.Id}）的批量写没有地址节点（addressId={addressId}），原厂返回 0xE0000001。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (!transport.IsOpen)
		{
			LogHelper.objLog.Error($"[网关 PLC] 设备 {entry.Name}（id={entry.Id}）未连接，无法写地址 {addressId}（原厂返回 0xE0000105）。");
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}
		if (values == null || values.Count < 1)
		{
			LogHelper.objLog.Error($"[网关 PLC] 设备 {entry.Name} 的批量写值列表为空（原厂返回 0xE0000105）。");
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}

		if (string.Equals(entry.Name, ModuleKeyence, StringComparison.Ordinal))
		{
			return SendKeyence(entry, transport, addressId, values);
		}
		if (string.Equals(entry.Name, ModuleInovanceH2U, StringComparison.Ordinal))
		{
			return SendInovanceH2U(entry, transport, addressId, values);
		}
		LogHelper.objLog.Error($"[网关 PLC] 设备 {entry.Name}（id={entry.Id}）不在本驱动批量写范围，不猜协议。");
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>基恩士 KV 批量写：<c>IntDataType</c>、<c>SoftElementType</c>、<c>SoftElementAddress</c>、<c>SoftElementNum</c>、<c>OverTime</c>。</summary>
	private static int SendKeyence(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
		IReadOnlyList<SevSendValue> values)
	{
		if (transport is SevUdpTransport)
		{
			LogHelper.objLog.Error($"[网关 Keyence] 设备 {entry.Name} 当前承载为 UDP，KV 上位链路不支持 UDP，无法写地址 {addressId}。");
			return SevGatewayRuntime.InvalidParam;
		}

		int intDataType = GetAddressInt(entry, addressId, "IntDataType", 1);
		int elementType = GetAddressInt(entry, addressId, "SoftElementType", 1);
		int address = GetAddressInt(entry, addressId, "SoftElementAddress", 100);
		int maxPoints = GetAddressInt(entry, addressId, "SoftElementNum", 10);
		if (!SevKeyenceWriteFrame.TryBuildKeyence(intDataType, elementType, address, maxPoints, values,
			out byte[] request, out string error))
		{
			return RejectBuild(entry, addressId, "Keyence", error);
		}
		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);
		return ExchangeWrite(entry, transport, addressId, request, timeoutMs, "Keyence", ParseKeyenceWriteAck);
	}

	/// <summary>汇川 H2U 批量写：<c>StationNum</c>、<c>SoftElementType</c>（只接受 D）、<c>IntDataType</c>、<c>SoftElementAddress</c>、<c>OverTime</c>。</summary>
	private static int SendInovanceH2U(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
		IReadOnlyList<SevSendValue> values)
	{
		int station = GetAddressInt(entry, addressId, "StationNum", 0);
		int elementType = GetAddressInt(entry, addressId, "SoftElementType", 1);
		int intDataType = GetAddressInt(entry, addressId, "IntDataType", 1);
		int address = GetAddressInt(entry, addressId, "SoftElementAddress", 100);
		if (!SevKeyenceWriteFrame.TryBuildInovance(station, elementType, intDataType, address, values,
			out byte[] request, out string error))
		{
			return RejectBuild(entry, addressId, "汇川H2U", error);
		}
		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);
		return ExchangeWrite(entry, transport, addressId, request, timeoutMs, "汇川H2U", ParseInovanceWriteAck);
	}

	/// <summary>KV 回包以 CR 结尾，收到后要求恰好 5 字节 <c>"OK\r\n"</c>。</summary>
	private static AckState ParseKeyenceWriteAck(byte[] buffer, int length, out string error)
	{
		error = null;
		int cr = Array.IndexOf(buffer, TerminatorCr, 0, length);
		if (cr < 0)
		{
			if (length >= 64)
			{
				error = $"回包已收 {length} 字节仍无 CR，判定帧异常";
				return AckState.Error;
			}
			return AckState.Incomplete;
		}
		return SevKeyenceWriteFrame.TryParseKeyenceAck(buffer, cr + 1, out error) ? AckState.Ok : AckState.Error;
	}

	/// <summary>汇川回包首字节 ACK，长度 ≥5 即可判定。</summary>
	private static AckState ParseInovanceWriteAck(byte[] buffer, int length, out string error)
	{
		error = null;
		if (length < 5)
		{
			return AckState.Incomplete;
		}
		return SevKeyenceWriteFrame.TryParseInovanceAck(buffer, length, out error) ? AckState.Ok : AckState.Error;
	}

	/// <summary>写帧组帧失败：统一按原厂「组帧或解析失败」<c>0xE0000018</c> 返回并记录原因。</summary>
	private static int RejectBuild(SevGatewayModuleEntry entry, int addressId, string protocol, string error)
	{
		LogHelper.objLog.Error(
			$"[网关 {protocol}] 地址 {addressId} 批量写组帧失败（设备={entry?.Name} id={entry?.Id}，原厂返回 0xE0000018）：{error}");
		return SevGatewayRuntime.ErrorValueMismatch;
	}

	/// <summary>写应答解析状态。</summary>
	private enum AckState
	{
		Incomplete,
		Ok,
		Error
	}

	private delegate AckState WriteAckParser(byte[] buffer, int length, out string error);

	/// <summary>一问一答：清残留 → 发送 → 轮询窥视并按解析结论继续等 / 取走 / 报错。</summary>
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
			LogHelper.objLog.Error($"[网关 {protocol}] 地址 {addressId} 写请求发送失败（设备={entry?.Name}）：{ex.Message}");
			return SevGatewayRuntime.InvalidParam;
		}

		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (available > 0)
			{
				byte[] peek = transport.PeekReceived(Math.Min(available, 256));
				AckState state = parser(peek, peek.Length, out string parseError);
				if (state == AckState.Ok)
				{
					transport.TakeReceived(peek.Length);
					return SevGatewayRuntime.Ok;
				}
				if (state == AckState.Error)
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
	/// 单地址写（虚表 <c>+0x40</c> / mode 4）：原厂把整段缓冲作为一个 bytes 值交给同一
	/// <c>WriteArrayAssembly</c>，与 <see cref="SendValues"/> 单项写入等价
	/// （KeyenceModule.py:60 起、InovanceH2UModule.py:146 起的 bytes 分支）。
	/// </summary>
	internal override int WriteSingle(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		SevSendValue value, int addressId)
	{
		return WriteSingleAsBytes(entry, transport, value, addressId);
	}
}
