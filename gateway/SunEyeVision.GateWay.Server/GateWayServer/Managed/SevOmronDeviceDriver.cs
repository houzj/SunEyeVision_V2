using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;
using System.Threading;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 欧姆龙驱动：<c>OmronFinsTcpModule</c> / <c>OmronFinsUdpModule</c> / <c>OmronHostLinkSerialModule</c> 的「按地址读」，
/// 以及 FINS 族与 HostLink 串口的批量写（<c>SendValues</c>，原厂模块虚表 <c>+0x48</c>）。
/// <c>OmronCIPModule</c> 写保持显式拒绝，缺失项见 <see cref="ReadCip"/> 与 <see cref="SendValues"/>。
///
/// 设备名证据：<c>modules/GateWay/Module/DeviceItemInfo.xml:36-45</c>（OmronCIPModule / OmronFinsTcpModule /
/// OmronHostLinkSerialModule / OmronFinsUdpModule）；常量见 <c>GatewaySdkDefine.cs:674-678</c>。
///
/// 承载按 <see cref="SevGatewayTransport"/> 的实际实现判断，不按模块名猜（同一模块可配
/// <c>Communicationmode</c> 1..4，见各模块 <c>*ModuleParam.xml</c>）：
/// <list type="bullet">
/// <item><see cref="SevSerialTransport"/> → HostLink C-mode 串口帧（现实现为 RD；原厂脚本已改用 FA000 帧，见下方缺口）；</item>
/// <item><see cref="SevUdpTransport"/> → FINS/UDP（无 FINS/TCP 头）；</item>
/// <item>其余（TCP 客户端/服务端）→ FINS/TCP（FINS/TCP 头 + FINS 命令帧）。</item>
/// </list>
///
/// 依据的原厂脚本（随模块发布）：
/// <list type="bullet">
/// <item><c>OmronFinsTcpModule.py:74-138</c> 读（0101）、<c>179-367</c> 写（0102）与 FINS/TCP 头；
/// 帧格式与地址/字节序见 <see cref="SevFinsFrame"/>。</item>
/// <item><c>OmronFinsUdpModule.py</c> 同一函数、无 TCP 头，节点号取本地/目标 IP 末段
/// （同文件 43-61 行 <c>HandShake</c> 只把两个 IP 末段存进全局）。</item>
/// <item><c>OmronHostLinkSerialModule.py:47-79/105-208</c> 用 <c>@ + 站号 + "FA000" + PLC单元号 + 上位机单元号 +
/// 设备标识 + "0101"/"0102" + 区域 + 地址 + 位 + 个数 + BCC + "*\r"</c>，与现实现的 C-mode RD 帧不同族。</item>
/// <item><c>OmronCIPModule.py:42-70/122-200/265-403</c>：EtherNet/IP 封装（0x65 RegisterSession、0x6F SendRRData、
/// 0xB2 未连接数据项、CIP 0x4C/0x4D Read/Write Tag）。</item>
/// </list>
///
/// FINS 节点号：模块设备参数未声明节点号（<c>OmronFinsTcpModuleParam.xml</c> 与
/// <c>OmronFinsUdpModuleParam.xml</c> 均只有 IP/端口）。FINS/UDP 脚本用本地/目标 IP 末段作 SA1/DA1
/// （<c>OmronFinsUdpModule.py:43-61</c>）；本驱动 DA1 取 <c>TargetIP</c> 末段、SA1 取 <c>HostIP</c> 末段，
/// 取不到目标节点直接报错，不猜节点号。
/// </summary>
internal sealed class SevOmronDeviceDriver : SevGatewayDeviceDriver
{
	private const string ModuleFinsTcp = "OmronFinsTcpModule";

	private const string ModuleFinsUdp = "OmronFinsUdpModule";

	private const string ModuleHostLink = "OmronHostLinkSerialModule";

	private const string ModuleCip = "OmronCIPModule";

	/// <summary>
	/// FINS/TCP 数据帧头 16 字节：4 魔数 + 4 长度 + 4 命令 + 4 错误码。
	/// 原厂脚本不写 20 字节协议头里的客户端节点字段（<c>OmronFinsTcpModule.py:89-93</c>），
	/// 长度字段 = 8 + FINS 帧长（26 = 8 + 18），响应偏移也只与 16 字节头自洽（同文件 153-173 行）。
	/// </summary>
	private const int FinsTcpHeaderSize = 16;

	/// <summary>长度字段之后的最小负载：命令 4 + 错误码 4 + FINS 头 10 + MRC/SRC 2 + 结束码 2。</summary>
	private const int FinsTcpMinLength = 22;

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

	/// <summary>
	/// 原厂「不支持的写模式」失败码 <c>0xE0000007</c>
	/// （模块虚表 <c>+0x48</c> 对当前承载/模式组不出可写报文时返回；本驱动用于 HostLink/CIP 写）。
	/// </summary>
	private const int ErrorUnsupportedWriteMode = -0x1ffffff9;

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
		byte[] fins = SevFinsFrame.BuildRead(area, address, words, da1, sa1, sid);
		byte[] request = udp ? fins : SevFinsFrame.WrapTcp(fins);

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
				if (length < FinsTcpMinLength || total > 8192)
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
	/// 解析 FINS 响应：命令码回显 MRC/SRC=0x0101、结束码 0x0000 才算成功，
	/// 数据从 <c>offset + 14</c> 开始（FINS 头 12 + 结束码 2，每字 2 字节）。
	/// 结束码非 0 时记日志并失败，绝不返回空数组冒充成功。
	/// </summary>
	private int ParseFinsResponse(byte[] message, int offset, int words, int dataSize, SevGatewayModuleEntry entry, int addressId, out byte[] data)
	{
		data = null;
		if (!SevFinsFrame.TryParseBody(message, offset, 0x01, 0x01, out string bodyError))
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 读应答校验失败：{bodyError}（设备={entry.Name} id={entry.Id}，请求 {words} 字）。");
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
	///
	/// 待实机确认：原厂脚本 <c>OmronHostLinkSerialModule.py:47-79</c> 实际用 HostLink-FINS 帧
	/// （<c>@ + 站号 + "FA000" + PLC单元号 + 上位机单元号 + 设备标识 + "0101" + "82" + 地址 + 位 + 个数 + BCC + "*\r"</c>），
	/// 与本函数的 C-mode RD 不是同一帧族；脚本 <c>ReadPrase</c>（94-100 行）按 <c>RecvData[19:23]=="0000"</c> 判成功、
	/// 数据从 23 起，与 11 字符 C-mode 请求头不自洽。读写需一起迁移并实机抓包固化响应布局；
	/// 本任务只补 FINS 写，HostLink 写仍显式拒绝（见 <see cref="SendValues"/>）。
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
	/// <c>DataLen</c> / <c>OverTime</c>（<c>OmronCIPModuleAddressParam.xml</c>），设备参数只有 IP/端口
	/// （<c>OmronCIPModuleParam.xml</c>，目标端口 44818）。
	///
	/// 原厂脚本 <c>OmronCIPModule.py</c> 走 EtherNet/IP 显式报文：<c>0x65 RegisterSession</c>（42-70 行，28 字节应答）、
	/// <c>0x6F SendRRData</c> + <c>0xB2</c> 未连接数据项（138-191 / 279-395 行）、CIP <c>0x4C</c> Read Tag /
	/// <c>0x4D</c> Write Tag。即：不需要 ForwardOpen/RPI 连接参数，也不需要独立节点号；
	/// 缺的是「会话注册 + 封装头 + SendRRData/CIP 消息」这一层，本驱动与裸 TCP 传输均未实现，
	/// 故不伪造报文，写也按不支持写模式拒绝。
	/// </summary>
	private int ReadCip(SevGatewayModuleEntry entry, int addressId)
	{
		TryGetParam(entry, addressId, "TagName", out string tag);
		int slot = GetAddressInt(entry, addressId, "Slot", 0);
		int dataType = GetAddressInt(entry, addressId, "IntDataType", 1);
		LogHelper.objLog.Error(
			$"[网关 欧姆龙 CIP] 地址 {addressId} 无法组报文：原厂用 EtherNet/IP 显式报文（0x65 RegisterSession + "
			+ $"0x6F SendRRData + 0xB2 未连接数据项 + CIP 0x4C Read Tag，见 OmronCIPModule.py:42-70/138-191），"
			+ $"当前驱动与裸 TCP 传输未实现该会话/封装层；TagName=\"{tag}\" Slot={slot} IntDataType={dataType}（设备={entry.Name} id={entry.Id}）。");
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>
	/// 批量写（原厂模块虚表 <c>+0x48</c> = <c>CMitsuModule::WriteBlendData@0x180013240</c>）。
	/// FINS 族按 <c>OmronFinsTcpModule.py:179-367</c> 组 0102 MEMORY AREA WRITE：
	/// 区域(1) + 3 字节地址（字地址高/低 + 位号 0）+ 个数(2) + 数据；字节序由地址参数 <c>FloatSequence</c> 决定，
	/// 逐字节规则见 <see cref="SevFinsFrame"/>。
	/// <c>OmronFinsUdpModule.py:158-321</c> 的写帧与 TCP 同体（<c>80 00 02 00 | DA1 | 00 00 | SA1 | 00 00 | 01 02 | ...</c>），
	/// 只是不带 FINS/TCP 头，故这里按承载（<see cref="SevUdpTransport"/>）决定是否包 TCP 头，帧体共用同一实现。
	/// 原厂失败码：未连接 <c>0xE0000105</c>、地址节点不存在 <c>0xE0000001</c>、
	/// 不支持的写模式 <c>0xE0000007</c>、组帧/回包失败 <c>0xE0000018</c>。
	/// 分隔符对 PLC 协议族完全未使用。
	/// </summary>
	internal override int SendValues(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		IReadOnlyList<SevSendValue> values, string separator, int addressId)
	{
		if (entry == null || transport == null)
		{
			LogHelper.objLog.Error("[网关 欧姆龙] 批量写入参为空（entry/transport）。");
			return SevGatewayRuntime.InvalidParam;
		}
		string module = entry.Name ?? string.Empty;
		if (!IsSupportedModule(module))
		{
			LogHelper.objLog.Error($"[网关 欧姆龙] 不支持的设备名 {module}（id={entry.Id}），无法写。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (addressId < 0)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙] 设备 {module}（id={entry.Id}）的批量写没有地址节点（addressId={addressId}），原厂返回 0xE0000001。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (values == null || values.Count < 1)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙] 设备 {module} 的批量写值列表为空（原厂返回 0xE0000105）。");
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}
		if (!transport.IsOpen)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙] 设备 {module}（id={entry.Id}）未连接，无法写地址 {addressId}。");
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}

		if (module == ModuleCip)
		{
			// 取证结论（OmronCIPModule.py）：会话句柄由连接期 HandShake 的 0x65 RegisterSession 建立并存进全局
			// SessionHandle（42-70 行），写帧 275-277 行要求 SessionHandle 已有 4 字节；本驱动与传输层没有
			// 连接期握手钩子，写路径也没有模块级会话状态。另外写帧在写入数据之后又追加了 b"\x01\x00\x01" + Slot
			// （383-384 行），而 CIP 请求数据长度把它算进请求体（389-395 行），与 CIP Write Tag 的字段顺序
			// （服务 0x4D + 路径 + 类型 + 数量 + 数据）不一致——无实机无法判定是脚本缺陷还是设备容忍。
			// 因此 CIP 写保持显式拒绝（0xE0000007），不伪造报文。
			LogHelper.objLog.Error(
				$"[网关 欧姆龙 CIP] 地址 {addressId} 不支持写入：原厂走 EtherNet/IP 显式报文（0x65 RegisterSession + "
				+ "0x6F SendRRData + 0xB2 未连接数据项 + CIP 0x4D Write Tag，见 OmronCIPModule.py:42-70/265-403），"
				+ "缺口有两处：①会话句柄需连接期握手（42-70 行），当前传输层无连接期钩子；"
				+ "②写帧把 \"01 00 01\"+Slot 追加在写入数据之后并计入 CIP 请求长度（383-395 行），与 CIP Write Tag 布局不符，"
				+ $"无实机无法判定设备是否容忍（设备={entry.Name} id={entry.Id}）。");
			return ErrorUnsupportedWriteMode;
		}

		if (module == ModuleHostLink)
		{
			// 原厂串口模块的写帧是完全确定的 HostLink-FINS（FA000）帧：
			// OmronHostLinkSerialModule.py:105-208 组 "0102" 写帧，211-220 行按 RecvData[19:23]=="0000" 判成功。
			// 读侧仍是 C-mode RD（既有缺口：脚本 47-79/94-100 行用同一族 FA000 帧），两端帧族不一需另行迁移。
			return SendHostLink(entry, transport, addressId, values);
		}

		if (transport is SevSerialTransport)
		{
			// 非 HostLink 模块被配成串口承载时，读走 C-mode RD，写没有对应的帧族，保持显式拒绝。
			LogHelper.objLog.Error(
				$"[网关 欧姆龙] 设备 {module}（id={entry.Id}）配成串口承载，但只有 OmronHostLinkSerialModule 有串口写帧，"
				+ $"其余模块的串口写未实现（设备={entry.Name}）。");
			return ErrorUnsupportedWriteMode;
		}

		int dataType = GetAddressInt(entry, addressId, "IntDataType", 1);
		if (dataType != 1 && dataType != 2 && dataType != 3)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 的 IntDataType={dataType} 不在 1(16bit)/2(32bit)/3(BOOL) 内，无法组写帧。");
			return SevGatewayRuntime.InvalidParam;
		}
		int elementType = GetAddressInt(entry, addressId, "SoftElementType", 1);
		byte area;
		if (elementType == 1)
		{
			area = dataType == 3 ? (byte)0x02 : (byte)0x82; // DM Bit / DM Word
		}
		else if (elementType == 2)
		{
			area = dataType == 3 ? (byte)0x31 : (byte)0xB1; // WR Bit / WR Word
		}
		else
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 的 SoftElementType={elementType} 不在 1(DM)/2(WR) 内，无法确定区域代码。");
			return SevGatewayRuntime.InvalidParam;
		}

		int address = GetAddressInt(entry, addressId, "SoftElementAddress", 100);
		if (address < 0 || address > ushort.MaxValue)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 的起始字地址 {address} 越界（0..65535），无法组写帧。");
			return SevGatewayRuntime.InvalidParam;
		}
		int floatSequence = GetAddressInt(entry, addressId, "FloatSequence", 4);
		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);
		if (!TryResolveFinsNodes(entry, out byte da1, out byte sa1, out string reason))
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 无法确定 FINS 节点号：{reason}（设备={entry.Name} id={entry.Id}）。");
			return SevGatewayRuntime.InvalidParam;
		}

		bool udp = transport is SevUdpTransport;
		byte sid = (byte)(Interlocked.Increment(ref _finsSidSeed) & 0xFF);
		if (!SevFinsFrame.TryBuildWrite(area, address, dataType, floatSequence, values, da1, sa1, sid,
			out byte[] fins, out int points, out string buildError))
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 组写帧失败（设备={entry.Name} id={entry.Id} 项数={values.Count}）：{buildError}");
			return SevGatewayRuntime.ErrorValueMismatch;
		}
		byte[] request = udp ? fins : SevFinsFrame.WrapTcp(fins);

		transport.ClearReceived();
		try
		{
			transport.Send(request);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 FINS] 地址 {addressId} 写请求发送失败（设备={entry.Name} id={entry.Id}）：{ex.Message}");
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}

		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (udp)
			{
				// UDP 一个数据报即一帧，无 FINS/TCP 头。
				if (available >= FinsHeaderSize + FinsEndCodeSize)
				{
					byte[] message = transport.TakeReceived(available);
					return FinishFinsWrite(message, 0, entry, addressId, points, area, address, out _);
				}
			}
			else if (available >= 8)
			{
				byte[] head = transport.PeekReceived(8);
				if (!IsFinsMagic(head))
				{
					LogHelper.objLog.Error($"[网关 欧姆龙 FINS/TCP] 地址 {addressId} 写响应头不是 \"FINS\"（设备={entry.Name} id={entry.Id}）。");
					return SevGatewayRuntime.ErrorValueMismatch;
				}
				int length = ReadInt32BigEndian(head, 4);
				int total = 8 + length;
				if (length < FinsTcpMinLength || total > 8192)
				{
					LogHelper.objLog.Error($"[网关 欧姆龙 FINS/TCP] 地址 {addressId} 写响应长度字段 {length} 非法（设备={entry.Name} id={entry.Id}）。");
					return SevGatewayRuntime.ErrorValueMismatch;
				}
				if (available >= total)
				{
					byte[] message = transport.TakeReceived(total);
					int command = ReadInt32BigEndian(message, 8);
					int headerError = ReadInt32BigEndian(message, 12);
					if (command != 2)
					{
						LogHelper.objLog.Error($"[网关 欧姆龙 FINS/TCP] 地址 {addressId} 写响应命令字 {command} 不是 2（设备={entry.Name} id={entry.Id}）。");
						return SevGatewayRuntime.ErrorValueMismatch;
					}
					if (headerError != 0)
					{
						LogHelper.objLog.Error($"[网关 欧姆龙 FINS/TCP] 地址 {addressId} 写响应 FINS/TCP 错误码 0x{headerError:X8}（设备={entry.Name} id={entry.Id}）。");
						return SevGatewayRuntime.ErrorValueMismatch;
					}
					return FinishFinsWrite(message, FinsTcpHeaderSize, entry, addressId, points, area, address, out _);
				}
			}
			Thread.Sleep(5);
		}

		LogHelper.objLog.Error(
			$"[网关 欧姆龙 FINS] 地址 {addressId} 写超时 {timeoutMs}ms（设备={entry.Name} id={entry.Id} 承载={(udp ? "FINS/UDP" : "FINS/TCP")} 区域=0x{area:X2} 起始={address} 点数={points} 目标节点={da1} 源节点={sa1}）。");
		return SevGatewayRuntime.ErrorValueMismatch;
	}

	/// <summary>校验 0102 写应答（MRC/SRC 回显 + 结束码 0），成功返回 <see cref="SevGatewayRuntime.Ok"/>。</summary>
	private int FinishFinsWrite(byte[] message, int offset, SevGatewayModuleEntry entry, int addressId, int points,
		byte area, int address, out string error)
	{
		if (!SevFinsFrame.TryParseBody(message, offset, 0x01, 0x02, out error))
		{
			LogHelper.objLog.Error(
				$"[网关 欧姆龙 FINS] 地址 {addressId} 写应答校验失败：{error}（设备={entry.Name} id={entry.Id} 区域=0x{area:X2} 起始={address} 点数={points}）。");
			return SevGatewayRuntime.ErrorValueMismatch;
		}
		return SevGatewayRuntime.Ok;
	}

	/// <summary>
	/// HostLink 串口批量写（原厂 <c>OmronHostLinkSerialModule.py:105-208</c>）：
	/// <c>@ + 站号 + "FA000" + PLC 单元号 + 上位机单元号 + 设备标识号 + "0102" + "82"(DM 区) + 起始地址 +
	/// 位(00) + 个数 + 数据 + BCC + '*' + CR</c>，BCC 为从 <c>'@'</c> 起逐字节异或；
	/// 回包按 211-220 行判 <c>RecvData[19:23]=="0000"</c>。
	/// 地址参数（<c>OmronHostLinkSerialModuleAddressParam.xml</c>）：<c>IntDataType</c>、<c>SoftElementAddress</c>、
	/// <c>SoftElementNum</c>（上限）、<c>StationNum</c>、<c>PLCNum</c>、<c>VMNum</c>、<c>DeviceNum</c>、<c>OverTime</c>。
	/// </summary>
	private int SendHostLink(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
		IReadOnlyList<SevSendValue> values)
	{
		int dataType = GetAddressInt(entry, addressId, "IntDataType", 1);
		int station = GetAddressInt(entry, addressId, "StationNum", 0);
		int plcNum = GetAddressInt(entry, addressId, "PLCNum", 0);
		int vmNum = GetAddressInt(entry, addressId, "VMNum", 0);
		int deviceNum = GetAddressInt(entry, addressId, "DeviceNum", 0);
		int address = GetAddressInt(entry, addressId, "SoftElementAddress", 100);
		int maxPoints = GetAddressInt(entry, addressId, "SoftElementNum", 10);
		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);

		if (!SevHostLinkWriteFrame.TryBuild(dataType, station, address, maxPoints, plcNum, vmNum, deviceNum, values,
			out byte[] request, out string error))
		{
			LogHelper.objLog.Error(
				$"[网关 欧姆龙 HostLink] 地址 {addressId} 批量写组帧失败（设备={entry.Name} id={entry.Id}，原厂返回 0xE0000018）：{error}");
			return SevGatewayRuntime.ErrorValueMismatch;
		}

		transport.ClearReceived();
		try
		{
			transport.Send(request);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关 欧姆龙 HostLink] 地址 {addressId} 写请求发送失败（设备={entry.Name} id={entry.Id}）：{ex.Message}");
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}

		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (available > 0)
			{
				byte[] peek = transport.PeekReceived(Math.Min(available, 1024));
				int cr = Array.IndexOf(peek, (byte)'\r');
				if (cr >= 0)
				{
					if (!SevHostLinkWriteFrame.TryParseAck(peek, cr + 1, out error))
					{
						transport.TakeReceived(cr + 1);
						LogHelper.objLog.Error(
							$"[网关 欧姆龙 HostLink] 地址 {addressId} 批量写回包校验失败（设备={entry.Name} id={entry.Id}，原厂返回 0xE0000018）：{error}");
						return SevGatewayRuntime.ErrorValueMismatch;
					}
					transport.TakeReceived(cr + 1);
					return SevGatewayRuntime.Ok;
				}
				if (peek.Length >= 1024)
				{
					LogHelper.objLog.Error(
						$"[网关 欧姆龙 HostLink] 地址 {addressId} 回包已收 {peek.Length} 字节仍无 CR，判为帧异常（设备={entry.Name} id={entry.Id}）。");
					transport.TakeReceived(peek.Length);
					return SevGatewayRuntime.ErrorValueMismatch;
				}
			}
			Thread.Sleep(5);
		}

		LogHelper.objLog.Error(
			$"[网关 欧姆龙 HostLink] 地址 {addressId} 批量写回包超时 {timeoutMs}ms（设备={entry.Name} id={entry.Id} 请求 {request.Length} 字符 单元号={station} 起始={address}）。");
		return SevGatewayRuntime.ErrorValueMismatch;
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
