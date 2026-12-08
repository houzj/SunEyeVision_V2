using System;
using System.Globalization;
using System.Net;
using System.Text;
using System.Threading;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 欧姆龙驱动：<c>OmronFinsTcpModule</c> / <c>OmronFinsUdpModule</c> / <c>OmronHostLinkSerialModule</c> 的「按地址读」，
/// 以及 <c>OmronCIPModule</c> 的显式拒绝（组帧参数不足，见 <see cref="ReadCip"/>）。
///
/// 设备名证据：<c>modules/GateWay/Module/DeviceItemInfo.xml:36-45</c>（OmronCIPModule / OmronFinsTcpModule /
/// OmronHostLinkSerialModule / OmronFinsUdpModule）；常量见 <c>GatewaySdkDefine.cs:674-678</c>。
///
/// 承载按 <see cref="SevGatewayTransport"/> 的实际实现判断，不按模块名猜（同一模块可配
/// <c>Communicationmode</c> 1..4，见各模块 <c>*ModuleParam.xml</c>）：
/// <list type="bullet">
/// <item><see cref="SevSerialTransport"/> → HostLink C-mode 串口帧；</item>
/// <item><see cref="SevUdpTransport"/> → FINS/UDP（无 FINS/TCP 头）；</item>
/// <item>其余（TCP 客户端/服务端）→ FINS/TCP（20 字节 FINS/TCP 头 + FINS 命令帧）。</item>
/// </list>
///
/// 依据的公开规范：FINS 命令 0101 MEMORY AREA READ（CS/CJ 通信指令手册 5-3「I/O Memory Area Codes」：
/// DM Word=0x82、WR Word=0xB1、WR Bit=0x31、DM Bit=0x02，每字 2 字节）；
/// FINS/TCP 头 20 字节 = "FINS" + 长度 + 命令 + 错误码 + 客户端节点号；
/// HostLink C-mode 帧 = <c>@</c> + 单元号 + 命令 + 正文 + FCS + <c>*</c> + CR。
/// </summary>
internal sealed class SevOmronDeviceDriver : SevGatewayDeviceDriver
{
	private const string ModuleFinsTcp = "OmronFinsTcpModule";

	private const string ModuleFinsUdp = "OmronFinsUdpModule";

	private const string ModuleHostLink = "OmronHostLinkSerialModule";

	private const string ModuleCip = "OmronCIPModule";

	/// <summary>FINS/TCP 头 20 字节：4 魔数 + 4 长度 + 4 命令 + 4 错误码 + 4 客户端节点号。</summary>
	private const int FinsTcpHeaderSize = 20;

	/// <summary>长度字段之后的最小负载：命令 4 + 错误码 4 + 客户端节点 4 + FINS 头 12 + 结束码 2。</summary>
	private const int FinsTcpMinPayload = 26;

	/// <summary>FINS 命令帧固定头：ICF/RSV/GCT/DNA/DA1/DA2/SNA/SA1/SA2/SID + MRC/SRC。</summary>
	private const int FinsHeaderSize = 12;

	/// <summary>FINS 响应在 MRC/SRC 之后固定 2 字节结束码（MRES/SRES）。</summary>
	private const int FinsEndCodeSize = 2;

	/// <summary>
	/// HostLink C-mode 单帧上限 131 字符；RD 响应长度 = 11 + 4×字数，故一帧最多 30 字。
	/// 地址参数 <c>SoftElementNum</c> 最大 128（<c>OmronHostLinkSerialModuleAddressAlgorithmTab.xml:43-53</c>），
	/// 超出单帧容量时按 30 字分帧续读，不截断。
	/// </summary>
	private const int HostLinkMaxWordsPerFrame = 30;

	/// <summary>C-mode 起始地址/字数操作数是 4 位十进制（0000-9999）。</summary>
	private const int HostLinkMaxAddress = 9999;

	/// <summary>FINS SID：仅用于把响应与请求对上，规范要求每次递增。</summary>
	private static int _finsSidSeed;

	internal override int Read(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;
		if (entry == null || transport == null)
		{
			LogHelper.objLog.Error("[网关 欧姆龙] Read 入参为空（entry/transport），无法组帧。");
			return SevGatewayRuntime.InvalidParam;
		}

		string module = entry.Name ?? string.Empty;
		if (!IsSupportedModule(module))
		{
			LogHelper.objLog.Error($"[网关 欧姆龙] 不支持的设备名 {module}（id={entry.Id}），仅支持 {ModuleFinsTcp}/{ModuleFinsUdp}/{ModuleHostLink}/{ModuleCip}。");
			return SevGatewayRuntime.InvalidParam;
		}

		if (addressId < 0)
		{
			// 设备级（无地址）读取没有软元件语义，保持透传取队列（与 Modbus 驱动同口径）。
			data = transport.TakeReceived(dataSize);
			return SevGatewayRuntime.Ok;
		}

		if (module == ModuleCip)
		{
			// CIP 组帧必需字段不全，显式失败，不伪造报文。
			return ReadCip(entry, addressId);
		}

		if (transport is SevSerialTransport)
		{
			return ReadHostLink(entry, transport, addressId, dataSize, out data);
		}

		bool udp = transport is SevUdpTransport;
		return ReadFins(entry, transport, addressId, dataSize, udp, out data);
	}

	private static bool IsSupportedModule(string name)
	{
		return name == ModuleFinsTcp || name == ModuleFinsUdp || name == ModuleHostLink || name == ModuleCip;
	}

	/// <summary>
	/// FINS 读（命令 0101）：MEMORY AREA READ。
	///
	/// 地址参数（键 <c>{addressId}#{name}</c>）：
	/// <c>IntDataType</c>（1=16bit、2=32bit，3=BOOL；<c>OmronFinsTcpModuleAddressAlgorithmTab.xml:9-37</c>）、
	/// <c>SoftElementType</c>（1=DM、2=WR；同文件 95-117）、<c>SoftElementAddress</c>（起始字地址，0..65535）、
	/// <c>SoftElementNum</c>（点数，1..128，UI 默认 2）、<c>OverTime</c>（毫秒，默认 200）。
	///
	/// 节点号：模块设备参数未声明 FINS 节点号（<c>OmronFinsTcpModuleParam.xml</c> 与
	/// <c>OmronFinsUdpModuleParam.xml</c> 均只有 IP/端口），原厂仅在被注释掉的
	/// <c>HostIpLast</c>（本地 IP 末段）/<c>TargetIpLast</c>（PLC IP 末段）里体现「节点号 = IP 末段」
	/// （<c>OmronFinsUdpModuleAddressParam.xml:29-38</c>）。故 DA1 取 <c>TargetIP</c> 末段、SA1 取 <c>HostIP</c> 末段；
	/// TargetIP 缺失或不是 IPv4 时无法确定目标节点，直接报错，不猜节点号。
	/// </summary>
	private int ReadFins(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, bool udp, out byte[] data)
	{
		data = null;
		int dataType = GetAddressInt(entry, addressId, "IntDataType", 1);
		int elementType = GetAddressInt(entry, addressId, "SoftElementType", 1);

		if (dataType == 3)
		{
			// 位读参数为「区域代码 + 字地址 + 位号(0x0-0xF) + 数量」，地址参数只有 SoftElementAddress
			// 一个数值字段，位号无从确定，拒绝组帧（不猜位号）。
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 的 IntDataType=3(BOOL) 需要位号，地址参数无位号字段，拒绝组帧（设备={entry.Name} id={entry.Id}）。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (dataType != 1 && dataType != 2)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 的 IntDataType={dataType} 不在 1(16bit)/2(32bit) 内（设备={entry.Name} id={entry.Id}）。");
			return SevGatewayRuntime.InvalidParam;
		}

		// 字访问区域代码（FINS 0101 规范「I/O Memory Area Codes」：DM Word=0x82、WR Word=0xB1）。
		byte area = elementType switch
		{
			1 => (byte)0x82,
			2 => (byte)0xB1,
			_ => (byte)0x00
		};
		if (area == 0)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 的 SoftElementType={elementType} 不在 1(DM)/2(WR) 内（设备={entry.Name} id={entry.Id}），无法确定区域代码。");
			return SevGatewayRuntime.InvalidParam;
		}

		int address = Math.Clamp(GetAddressInt(entry, addressId, "SoftElementAddress", 100), 0, ushort.MaxValue);
		int points = GetAddressInt(entry, addressId, "SoftElementNum", 0);
		int words = points > 0 ? points : (dataSize > 0 ? Math.Max(1, dataSize / 2) : 2);
		if (dataType == 2)
		{
			// 32bit 每个元素占 2 个字。
			words *= 2;
		}
		// 单次读上限按模块声明 SoftElementNum 的 MaxValue=128（AddressAlgorithmTab）。
		words = Math.Clamp(words, 1, 128);
		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);

		if (!TryResolveFinsNodes(entry, out byte da1, out byte sa1, out string reason))
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 无法确定 FINS 节点号：{reason}（设备={entry.Name} id={entry.Id}）。");
			return SevGatewayRuntime.InvalidParam;
		}

		byte sid = (byte)(Interlocked.Increment(ref _finsSidSeed) & 0xFF);
		byte[] fins = BuildFinsReadFrame(area, address, (ushort)words, da1, sa1, sid);
		byte[] request = udp ? fins : WrapFinsTcp(fins);

		transport.ClearReceived();
		try
		{
			transport.Send(request);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 请求发送失败（设备={entry.Name} id={entry.Id}）：{ex.Message}");
			return SevGatewayRuntime.InvalidParam;
		}

		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (available >= FinsHeaderSize + FinsEndCodeSize)
			{
				if (udp)
				{
					// UDP 一个数据报即一帧，取走当前队列里的全部字节按 FINS 帧解析（无 TCP 头）。
					byte[] message = transport.TakeReceived(available);
					return ParseFinsResponse(message, 0, words, dataSize, entry, addressId, out data);
				}

				byte[] head = transport.PeekReceived(8);
				if (!IsFinsMagic(head))
				{
					LogHelper.objLog.Error($"[网关 欧姆龙 FINS/TCP] 地址 {addressId} 响应头不是 \"FINS\"（设备={entry.Name} id={entry.Id}），丢弃本次读取。");
					return SevGatewayRuntime.InvalidParam;
				}
				int length = ReadInt32BigEndian(head, 4);
				int total = 8 + length;
				if (length < FinsTcpMinPayload || total > 8192)
				{
					LogHelper.objLog.Error($"[网关 欧姆龙 FINS/TCP] 地址 {addressId} 响应长度字段 {length} 非法（设备={entry.Name} id={entry.Id}）。");
					return SevGatewayRuntime.InvalidParam;
				}
				if (available >= total)
				{
					byte[] message = transport.TakeReceived(total);
					int command = ReadInt32BigEndian(message, 8);
					int headerError = ReadInt32BigEndian(message, 12);
					if (command != 2)
					{
						LogHelper.objLog.Error($"[网关 欧姆龙 FINS/TCP] 地址 {addressId} 响应命令字 {command} 不是 2（FINS 帧发送，设备={entry.Name} id={entry.Id}）。");
						return SevGatewayRuntime.InvalidParam;
					}
					if (headerError != 0)
					{
						LogHelper.objLog.Error($"[网关 欧姆龙 FINS/TCP] 地址 {addressId} 响应 FINS/TCP 错误码 0x{headerError:X8}（设备={entry.Name} id={entry.Id}）。");
						return SevGatewayRuntime.InvalidParam;
					}
					return ParseFinsResponse(message, FinsTcpHeaderSize, words, dataSize, entry, addressId, out data);
				}
			}
			Thread.Sleep(5);
		}

		LogHelper.objLog.Error(
			$"[网关 欧姆龙 FINS] 地址 {addressId} 读超时 {timeoutMs}ms（设备={entry.Name} id={entry.Id} 承载={(udp ? "FINS/UDP" : "FINS/TCP")} 区域=0x{area:X2} 起始={address} 字数={words} 目标节点={da1} 源节点={sa1}）。");
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>
	/// 组 FINS 命令帧（0101 MEMORY AREA READ，字访问）：
	/// ICF=0x80（要求响应）、RSV=0、GCT=2、DNA=0（本网络）、DA1=PLC 节点、DA2=0（CPU 单元）、
	/// SNA=0、SA1=上位机节点、SA2=0、SID、MRC=0x01、SRC=0x01、区域代码(2, 大端)、起始字地址(2, 大端)、字数(2, 大端)。
	/// </summary>
	private static byte[] BuildFinsReadFrame(byte area, int address, ushort words, byte da1, byte sa1, byte sid)
	{
		byte[] frame = new byte[FinsHeaderSize + 6];
		frame[0] = 0x80; // ICF
		frame[1] = 0x00; // RSV
		frame[2] = 0x02; // GCT
		frame[3] = 0x00; // DNA
		frame[4] = da1;
		frame[5] = 0x00; // DA2：CPU 单元
		frame[6] = 0x00; // SNA
		frame[7] = sa1;
		frame[8] = 0x00; // SA2
		frame[9] = sid;
		frame[10] = 0x01; // MRC：MEMORY AREA READ
		frame[11] = 0x01; // SRC
		frame[12] = (byte)(area >> 8);
		frame[13] = area;
		frame[14] = (byte)(address >> 8);
		frame[15] = (byte)address;
		frame[16] = (byte)(words >> 8);
		frame[17] = (byte)words;
		return frame;
	}

	/// <summary>
	/// 加 20 字节 FINS/TCP 头：魔数 "FINS"、长度（长度字段之后的总字节数）、命令 2（FINS 帧发送）、
	/// 错误码 0、客户端节点号 0（不指定，由以太网单元分配）。
	/// </summary>
	private static byte[] WrapFinsTcp(byte[] fins)
	{
		byte[] frame = new byte[FinsTcpHeaderSize + fins.Length];
		frame[0] = 0x46; // 'F'
		frame[1] = 0x49; // 'I'
		frame[2] = 0x4E; // 'N'
		frame[3] = 0x53; // 'S'
		WriteInt32BigEndian(frame, 4, 12 + fins.Length);
		WriteInt32BigEndian(frame, 8, 2);
		WriteInt32BigEndian(frame, 12, 0);
		WriteInt32BigEndian(frame, 16, 0);
		Array.Copy(fins, 0, frame, FinsTcpHeaderSize, fins.Length);
		return frame;
	}

	/// <summary>
	/// 解析 FINS 响应：命令码回显 MRC/SRC=0x0101、结束码 0x0000 才算成功，数据从偏移 14 开始（每字 2 字节，大端）。
	/// 结束码非 0 时记日志并失败，绝不返回空数组冒充成功。
	/// </summary>
	private int ParseFinsResponse(byte[] message, int offset, int words, int dataSize, SevGatewayModuleEntry entry, int addressId, out byte[] data)
	{
		data = null;
		if (message == null || message.Length - offset < FinsHeaderSize + FinsEndCodeSize)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 响应长度不足（{message?.Length.ToString() ?? "null"} 字节，头偏移 {offset}），设备={entry.Name} id={entry.Id}。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (message[offset + 10] != 0x01 || message[offset + 11] != 0x01)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 响应命令码 0x{message[offset + 10]:X2}{message[offset + 11]:X2} 不是 0101（设备={entry.Name} id={entry.Id}）。");
			return SevGatewayRuntime.InvalidParam;
		}
		int endCode = (message[offset + 12] << 8) | message[offset + 13];
		if (endCode != 0)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 读失败，FINS 结束码 0x{endCode:X4}（设备={entry.Name} id={entry.Id}，请求 {words} 字）。");
			return SevGatewayRuntime.InvalidParam;
		}

		int dataLength = message.Length - offset - FinsHeaderSize - FinsEndCodeSize;
		if (dataLength <= 0)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 结束码正常但无数据（设备={entry.Name} id={entry.Id}）。");
			return SevGatewayRuntime.InvalidParam;
		}
		byte[] payload = new byte[dataLength];
		Array.Copy(message, offset + FinsHeaderSize + FinsEndCodeSize, payload, 0, dataLength);
		if (dataSize > 0 && payload.Length > dataSize)
		{
			Array.Resize(ref payload, dataSize);
		}
		data = payload;
		return SevGatewayRuntime.Ok;
	}

	/// <summary>
	/// 解析 FINS 节点号：模块参数无节点号字段，按「FINS 节点号 = IP 末段」的以太网默认规则取
	/// （原厂同口径：<c>OmronFinsUdpModuleAddressParam.xml:29-38</c> 被注释的 HostIpLast/TargetIpLast）。
	/// 目标节点取不到时返回 false，由调用方报错，不猜。
	/// </summary>
	private static bool TryResolveFinsNodes(SevGatewayModuleEntry entry, out byte da1, out byte sa1, out string reason)
	{
		da1 = 0;
		sa1 = 0;
		reason = null;
		if (!TryGetParam(entry, -1, "TargetIP", out string target) || string.IsNullOrWhiteSpace(target))
		{
			reason = "设备参数 -1#TargetIP 为空，无法确定 PLC 节点号（DA1）";
			return false;
		}
		if (!TryParseIpv4LastOctet(target, out da1))
		{
			reason = $"设备参数 -1#TargetIP=\"{target}\" 不是 IPv4 地址，无法确定 PLC 节点号（DA1）";
			return false;
		}
		if (TryGetParam(entry, -1, "HostIP", out string host)
			&& !string.IsNullOrWhiteSpace(host)
			&& TryParseIpv4LastOctet(host, out byte local))
		{
			sa1 = local;
		}
		// SA1 取不到时保持 0：本机节点号未配置，不借用目标节点号冒充。
		return true;
	}

	private static bool TryParseIpv4LastOctet(string text, out byte lastOctet)
	{
		lastOctet = 0;
		if (!IPAddress.TryParse(text.Trim(), out IPAddress ip))
		{
			return false;
		}
		byte[] bytes = ip.GetAddressBytes();
		if (bytes.Length != 4)
		{
			return false;
		}
		lastOctet = bytes[3];
		return true;
	}

	/// <summary>
	/// HostLink C-mode 读（RD，DM 区）：<c>@</c> + 单元号(2 位 BCD) + "RD" + 起始地址(4 位十进制) + 字数(4 位十进制)
	/// + FCS(2 位大写十六进制) + <c>*</c> + CR，FCS 为从 <c>@</c> 到正文末字符的逐字节异或。
	///
	/// 地址参数（<c>OmronHostLinkSerialModuleAddressParam.xml:6-62</c>）：
	/// <c>IntDataType</c>（1=16bit、2=32bit）、<c>SoftElementAddress</c>、<c>SoftElementNum</c>、
	/// <c>StationNum</c>（站号，即 HostLink 单元号 0..31）、<c>PLCNum</c>/<c>VMNum</c>/<c>DeviceNum</c>、
	/// <c>OverTime</c>（毫秒，默认 200）。C-mode RD 固定读 DM 区、无区域选择字段，故地址参数里没有
	/// <c>SoftElementType</c>；<c>PLCNum</c>/<c>VMNum</c>/<c>DeviceNum</c> 在 C-mode RD 帧里没有对应位置，不参与组帧。
	/// </summary>
	private int ReadHostLink(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;
		int dataType = GetAddressInt(entry, addressId, "IntDataType", 1);
		if (dataType != 1 && dataType != 2)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 的 IntDataType={dataType} 不在 1(16bit)/2(32bit) 内（设备={entry.Name} id={entry.Id}）。");
			return SevGatewayRuntime.InvalidParam;
		}

		// HostLink 站号（单元号）范围 0..31；超出时 PLC 不应答，提前报错。
		int unit = GetAddressInt(entry, addressId, "StationNum", 0);
		if (unit < 0 || unit > 31)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 的 StationNum={unit} 超出 HostLink 单元号 0..31（设备={entry.Name} id={entry.Id}）。");
			return SevGatewayRuntime.InvalidParam;
		}

		// 串口承载按 C-mode 组帧，RD 固定读 DM 区；若地址来自带区域字段的 FINS 模块且配成 WR，
		// C-mode 没有对应的 WR 读命令，不把 WR 当 DM 读。
		if (GetAddressInt(entry, addressId, "SoftElementType", 0) == 2)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 配置为 WR 区（SoftElementType=2），串口承载只能走 C-mode RD 读 DM 区，拒绝组帧（设备={entry.Name} id={entry.Id}）。");
			return SevGatewayRuntime.InvalidParam;
		}

		int start = GetAddressInt(entry, addressId, "SoftElementAddress", 100);
		int points = GetAddressInt(entry, addressId, "SoftElementNum", 0);
		int words = points > 0 ? points : (dataSize > 0 ? Math.Max(1, dataSize / 2) : 2);
		if (dataType == 2)
		{
			words *= 2;
		}
		words = Math.Clamp(words, 1, 128);
		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);

		byte[] buffer = new byte[words * 2];
		int done = 0;
		int address = start;
		while (done < words)
		{
			int chunk = Math.Min(HostLinkMaxWordsPerFrame, words - done);
			if (address < 0 || address + chunk - 1 > HostLinkMaxAddress)
			{
				LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 的 DM 地址 {address}..{address + chunk - 1} 超出 C-mode RD 的 4 位十进制范围 0..{HostLinkMaxAddress}（设备={entry.Name} id={entry.Id}）。");
				return SevGatewayRuntime.InvalidParam;
			}

			byte[] request = BuildHostLinkReadFrame(unit, address, chunk);
			transport.ClearReceived();
			try
			{
				transport.Send(request);
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 请求发送失败（设备={entry.Name} id={entry.Id}）：{ex.Message}");
				return SevGatewayRuntime.InvalidParam;
			}

			if (!TryReadHostLinkResponse(entry, transport, addressId, unit, chunk, timeoutMs, out byte[] payload))
			{
				return SevGatewayRuntime.InvalidParam;
			}
			Array.Copy(payload, 0, buffer, done * 2, payload.Length);
			done += chunk;
			address += chunk;
		}

		if (dataSize > 0 && buffer.Length > dataSize)
		{
			Array.Resize(ref buffer, dataSize);
		}
		data = buffer;
		return SevGatewayRuntime.Ok;
	}

	/// <summary>
	/// 组 HostLink RD 命令帧。<c>@</c> + 单元号(2) + "RD" + 起始地址(4) + 字数(4) + FCS + <c>*</c> + CR；
	/// FCS 为从 <c>@</c> 起至正文末字符的逐字节异或（两位大写十六进制）。
	/// </summary>
	private static byte[] BuildHostLinkReadFrame(int unit, int address, int words)
	{
		string body = unit.ToString("00", CultureInfo.InvariantCulture)
			+ "RD"
			+ address.ToString("0000", CultureInfo.InvariantCulture)
			+ words.ToString("0000", CultureInfo.InvariantCulture);
		string text = "@" + body;
		byte fcs = 0;
		foreach (char c in text)
		{
			fcs ^= (byte)c;
		}
		return Encoding.ASCII.GetBytes(text + fcs.ToString("X2", CultureInfo.InvariantCulture) + "*\r");
	}

	/// <summary>
	/// 等一帧 RD 响应并按 ASCII 十六进制解出字数据。响应帧：
	/// <c>@</c> + 单元号(2) + "RD" + 结束码(2) + 数据(每字 4 位十六进制，高字节在前) + FCS + <c>*</c> + CR。
	/// 以 CR 定帧尾（出错时 PLC 只回 11 字符、不带数据，不能用固定长度等待），结束码非 "00" 记日志并失败。
	/// 响应 FCS 不参与校验：本帧只回传 PLC 自算值，校验失败也无法纠正，按规范「发送必算、接收不验」处理。
	/// </summary>
	private static bool TryReadHostLinkResponse(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int unit, int words, int timeoutMs, out byte[] payload)
	{
		payload = null;
		int limit = 11 + 4 * words + 4;
		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (available >= 11)
			{
				byte[] peek = transport.PeekReceived(Math.Min(available, limit));
				int cr = Array.IndexOf(peek, (byte)'\r');
				if (cr < 0)
				{
					if (available >= limit)
					{
						LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 响应超过 {limit} 字符仍无 CR，帧格式错误（设备={entry.Name} id={entry.Id}）。");
						return false;
					}
					Thread.Sleep(5);
					continue;
				}

				byte[] frame = transport.TakeReceived(cr + 1);
				if (cr + 1 < 11)
				{
					LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 响应只有 {cr + 1} 字符，短于最短 11 字符（设备={entry.Name} id={entry.Id}）。");
					return false;
				}
				if (frame[0] != (byte)'@')
				{
					LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 响应缺少起始符 '@'（设备={entry.Name} id={entry.Id}）。");
					return false;
				}
				string unitEcho = Encoding.ASCII.GetString(frame, 1, 2);
				if (unitEcho != unit.ToString("00", CultureInfo.InvariantCulture))
				{
					LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 响应单元号 {unitEcho} 与请求 {unit:00} 不一致（设备={entry.Name} id={entry.Id}）。");
					return false;
				}
				if (frame[3] != (byte)'R' || frame[4] != (byte)'D')
				{
					LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 响应命令码不是 RD（设备={entry.Name} id={entry.Id}）。");
					return false;
				}
				string endCode = Encoding.ASCII.GetString(frame, 5, 2);
				if (endCode != "00")
				{
					LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 读失败，HostLink 结束码 {endCode}（设备={entry.Name} id={entry.Id}）。");
					return false;
				}
				if (frame.Length < 11 + 4 * words)
				{
					LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 结束码正常但数据只有 {frame.Length - 11} 字符，少于 {4 * words}（设备={entry.Name} id={entry.Id}）。");
					return false;
				}

				byte[] result = new byte[words * 2];
				for (int i = 0; i < words; i++)
				{
					string hex = Encoding.ASCII.GetString(frame, 7 + i * 4, 4);
					if (!ushort.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort value))
					{
						LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 第 {i} 个字的数据 \"{hex}\" 不是十六进制（设备={entry.Name} id={entry.Id}）。");
						return false;
					}
					result[i * 2] = (byte)(value >> 8);
					result[i * 2 + 1] = (byte)value;
				}
				payload = result;
				return true;
			}
			Thread.Sleep(5);
		}

		LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 读超时 {timeoutMs}ms（设备={entry.Name} id={entry.Id} 单元号={unit} 字数={words}）。");
		return false;
	}

	/// <summary>
	/// CIP（<c>OmronCIPModule</c>）显式拒绝：模块声明只有 <c>Slot</c> / <c>IntDataType</c> / <c>TagName</c> /
	/// <c>DataLen</c> / <c>OverTime</c>（<c>OmronCIPModuleAddressParam.xml:4-38</c>、
	/// <c>OmronCIPModuleAddressAlgorithmTab.xml:9-92</c>），设备参数只有 IP/端口（<c>OmronCIPModuleParam.xml</c>，
	/// 目标端口 44818）。
	/// 缺少 EtherNet/IP 显式报文组帧必需字段：目标节点号（无 NodeID/节点号参数）、CIP 路由路径（只有槽号 Slot，
	/// 缺端口号/背板链路地址/连接点）、连接参数（RPI、O→T/T→O 连接点）。且传输层是裸 TCP，未实现
	/// RegisterSession/ForwardOpen，故不伪造报文。
	/// </summary>
	private int ReadCip(SevGatewayModuleEntry entry, int addressId)
	{
		TryGetParam(entry, addressId, "TagName", out string tag);
		int slot = GetAddressInt(entry, addressId, "Slot", 0);
		int dataType = GetAddressInt(entry, addressId, "IntDataType", 1);
		LogHelper.objLog.Error(
			$"[网关 欧姆龙 CIP] 地址 {addressId} 无法组报文：模块参数缺少 CIP 目标节点号（NodeID/节点号）与 CIP 路由路径（只有 Slot={slot}，缺端口/背板链路地址），"
			+ $"也没有连接参数（RPI、O→T/T→O 连接点）；传输仅为裸 TCP，未实现 RegisterSession/ForwardOpen。TagName=\"{tag}\" IntDataType={dataType}（设备={entry.Name} id={entry.Id}）。");
		return SevGatewayRuntime.InvalidParam;
	}

	private static int GetAddressInt(SevGatewayModuleEntry entry, int addressId, string name, int fallback)
	{
		if (TryGetParam(entry, addressId, name, out string value)
			&& !string.IsNullOrEmpty(value)
			&& int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
		{
			return parsed;
		}
		return fallback;
	}

	private static bool TryGetParam(SevGatewayModuleEntry entry, int addressId, string name, out string value)
	{
		value = null;
		return entry.Params.TryGetValue(addressId + "#" + name, out value);
	}

	private static bool IsFinsMagic(byte[] buffer)
	{
		return buffer != null
			&& buffer.Length >= 4
			&& buffer[0] == 0x46
			&& buffer[1] == 0x49
			&& buffer[2] == 0x4E
			&& buffer[3] == 0x53;
	}

	private static int ReadInt32BigEndian(byte[] buffer, int offset)
	{
		return (buffer[offset] << 24) | (buffer[offset + 1] << 16) | (buffer[offset + 2] << 8) | buffer[offset + 3];
	}

	private static void WriteInt32BigEndian(byte[] buffer, int offset, int value)
	{
		buffer[offset] = (byte)(value >> 24);
		buffer[offset + 1] = (byte)(value >> 16);
		buffer[offset + 2] = (byte)(value >> 8);
		buffer[offset + 3] = (byte)value;
	}
}
