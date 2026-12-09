using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 西门子 S7 驱动：按地址读（TPKT + COTP + S7comm Read Var）。
///
/// 依据：
/// <list type="bullet">
/// <item>设备名 <c>SiemensS7S1200Module</c> / <c>SiemensS200SmartModule</c> 来自
/// <c>GateWay/Module/DeviceItemInfo.xml</c> 的设备清单；两者共用同一套
/// TPKT(RFC1006) + COTP(ISO 8073) + S7comm 协议栈，差别只在 PLC 型号侧的机架/槽位与区域支持，
/// 因此由设备参数 <c>Rack</c>/<c>Slot</c> 与地址参数 <c>SoftElementType</c> 表达，不在驱动里分叉。</item>
/// <item>设备级参数（<c>{-1}#{name}</c>）声明在
/// <c>GateWay/Module/SiemensS7S1200Module/SiemensS7S1200ModuleParam.xml</c>，运行时真源是同目录
/// <c>SiemensS7S1200ModuleAlgorithmTab.xml</c>（<c>CurValue</c>/<c>DefaultValue</c>，
/// 由 <c>SevGatewayRuntime.SeedDefaultParams</c> 注入）；<c>SiemensS200SmartModule</c> 两个文件内容一致（仅空白差异）。
/// 取到的值：<c>TargetIP</c>(127.0.0.1)、<c>TargetPort</c>(102，注意 Param.xml 写的是 7920，属原厂模板残留，
/// 与 S7 标准端口 102 不符，以 AlgorithmTab 为准)、<c>Rack</c>(0)、<c>Slot</c>(0)、
/// <c>Communicationmode</c>(仅 1=TcpClient，TcpServer 项在原文件里被注释)、<c>PollTime</c>(10)、
/// <c>ConnectState</c>/<c>ReConnectState</c>。
/// 其中 TargetIP/TargetPort 已在 <c>SevGatewayRuntime.CreateProtocolDeviceTransport</c> 建传输时用掉；
/// PollTime/ConnectState/ReConnectState 由原件 <c>CommunicationDevice</c> 的轮询与连接开关消费，驱动层不重复处理。</item>
/// <item>地址级参数（<c>{addressId}#{name}</c>）声明在
/// <c>GateWay/Module/SiemensS7S1200Module/SiemensS7S1200ModuleAddressParam.xml</c>，运行时真源是同目录
/// <c>SiemensS7S1200ModuleAddressAlgorithmTab.xml</c>（200Smart 同名同值）：
/// <c>SoftElementType</c>(1=DM/DB、2=M)、<c>IntDataType</c>(1=16bit、2=32bit、3=BOOL、4=8bit)、
/// <c>DB</c>(0..65535，默认 1)、<c>OffsetNum</c>(0..65535，bit 为单位)、
/// <c>DataLen</c>(0..256，默认 1，字节为单位，只在读地址时有效)、<c>OverTime</c>(200ms)、
/// <c>PollEnable</c>、<c>Upload</c>。
/// 注意 Param.xml 的说明文字与 AlgorithmTab 不一致（Param.xml 称 IntDataType 为 INT16/UINT16/INT32/UINT32、
/// DataLen 默认 10），AlgorithmTab 才是界面/运行时实际取值来源，本驱动按 AlgorithmTab 落地。</item>
/// <item>取值语义：<c>IntDataType</c> 1/2/4（16bit/32bit/8bit）只影响界面把读回字节解释成什么类型，
/// 线上仍是字节读，传输尺寸用 0x02(BYTE)、长度字段=字节数；
/// <c>IntDataType</c> 3（BOOL）按 S7 位读（传输尺寸 0x01(BIT)、长度字段=1 bit），返回 1 字节 0/1。
/// 位读映射依据是 S7comm 公开规范，原厂对 BOOL 是否按 1 bit 读无符号证据，DataLen 对 BOOL 不参与。
/// <c>PollEnable</c>/<c>Upload</c> 由调用方 <c>CommunicationDevice.DataSynCmdExecute</c> 决定是否发起读与是否上送。</item>
/// <item>帧格式为公开规范：TPKT（RFC1006：版本 3、保留 0、2 字节大端总长）、
/// COTP 连接请求(CR, PDU 类型 0xE0)/确认(CC, 0xD0)/数据(DT, 0xF0)、
/// S7comm 头（协议号 0x32、ROSCTR 0x01=Job / 0x03=Ack_Data、参数长、数据长）、
/// Setup Communication 功能 0xF0、Read Var 功能 0x04、Write Var 功能 0x05、变量规格 0x12/语法 0x10(S7ANY)、
/// 区域标识 0x84=DB、0x83=M。</item>
/// <item>写帧的逐字节布局与值编码见 <see cref="SevS7WriteFrame"/>：
/// 原厂脚本 <c>SiemensS7S1200Module.py:250-391</c> / <c>SiemensS200SmartModule.py:250-369</c>
/// （Write Var、<c>00 03</c> 位写 / <c>00 04</c> 字写、应答末字节 0xFF）。</item>
/// <item>地址语义（同一脚本 174-180 / 296-303 行）：DM 区 DB 号取 <c>DB</c>，起始 bit = <c>OffsetNum*8</c>；
/// M 区起始 bit = <c>DB*8</c>，<c>OffsetNum</c> 不参与（UI 在 M 模式下把 OffsetNum 置隐藏，
/// <c>SiemensS7S1200ModuleAddressAlgorithmTab.xml</c> 的 <c>SoftElementType=2</c> Trigger）。
/// 注意：<c>SiemensS7S1200ModuleAddressParam.xml</c> 把 OffsetNum 描述为「bit 为单位」，
/// 与脚本的 ×8 冲突；本驱动按脚本（可执行原件）落地，实机验收需核对实际落点。</item>
/// </list>
///
/// 本轮范围：按地址读（含字节读与 BOOL 读）、批量写（<c>SendValues</c>，原厂模块虚表 <c>+0x48</c>）。
/// 主动/被动承载：只支持 TCP 客户端（<c>Communicationmode=1</c>，RFC1006 主动连接）；
/// UDP/串口与 TCP 服务端（PLC 主动发 COTP CR 的被动握手）未实现，遇到即记录错误并返回明确错误码，不伪造应答。
/// 单地址写（原厂虚表 <c>+0x40</c>）在托管侧由 <c>SevGatewayRuntime.WritePayload</c> 直发原始字节，
/// 不经过本驱动；本驱动的写入口只有批量写（单值写入即一项的批量写）。
/// </summary>
internal sealed class SevS7DeviceDriver : SevGatewayDeviceDriver
{
	/// <summary>S7-1200 设备模块名（<c>GateWay/Module/DeviceItemInfo.xml</c>）。</summary>
	private const string ModuleS7S1200 = "SiemensS7S1200Module";

	/// <summary>S7-200 SMART 设备模块名（同上）。</summary>
	private const string ModuleS7S200Smart = "SiemensS200SmartModule";

	/// <summary>S7 区域标识：数据块（DB）。</summary>
	private const byte AreaDataBlock = 0x84;

	/// <summary>S7 区域标识：位存储区（M）。</summary>
	private const byte AreaMemory = 0x83;

	/// <summary>S7 Job 头固定长度（协议号/ROSCTR/冗余号/PDU 引用/参数长/数据长）。</summary>
	private const int S7HeaderLength = 10;

	/// <summary>
	/// S7 Ack_Data 头长度：公共 10 字节 + 错误类/错误码 2 字节。
	/// 证据：<c>SiemensS7S1200Module.py:116</c> 握手应答必须 27 字节（7+12+8 参数）、
	/// <c>:216-233</c> 读应答返回码在 <c>[21]</c>、数据从 <c>[25]</c> 起，
	/// 只有「12 字节 Ack_Data 头」这一种解释能同时满足三处；写应答 22 字节同理（21 = 返回码）。
	/// </summary>
	private const int S7AckHeaderLength = 12;

	/// <summary>Read Var 参数长度：功能码 0x04 + 项数 0x01（2 字节），单项规格 12 字节，共 14。</summary>
	private const int ReadParamLength = 14;

	/// <summary>读应答单项数据头：返回码 + 传输尺寸 + 长度(2 字节)。</summary>
	private const int ReadItemHeaderLength = 4;

	/// <summary>Setup Communication 请求的 PDU 长度上限（S7 规范常见最大值 960）。</summary>
	private const int RequestedPduLength = 960;

	/// <summary>S7 规范允许的最小 PDU 长度（240）。</summary>
	private const int MinPduLength = 240;

	/// <summary>单帧最大字节数：防止长度字段异常时无限等待。</summary>
	private const int MaxFrameLength = 8192;

	/// <summary>单次读地址的 <c>DataLen</c> 上限（字节）：超出视为配置错误，不做静默截断。</summary>
	private const int MaxReadBytes = 65535;

	/// <summary>S7ANY 地址字段上限（3 字节 bit 地址）。</summary>
	private const int MaxBitAddress = 0xFFFFFF;

	/// <summary>首次握手（COTP CR + Setup Communication）的超时下限：PLC 冷启动时响应可能明显慢于地址轮询。</summary>
	private const int MinHandshakeTimeoutMs = 1000;

	/// <summary>
	/// 原厂「不支持的写模式」失败码 <c>0xE0000007</c>
	/// （模块虚表 <c>+0x48</c> 对当前承载/模式组不出可写报文时返回；本驱动用于 UDP/串口/被动 TCP）。
	/// </summary>
	private const int ErrorUnsupportedWriteMode = -0x1ffffff9;

	/// <summary>按模块号缓存的已建链会话（COTP 已连接、PDU 长度已协商）。</summary>
	private static readonly Dictionary<int, SevS7Session> Sessions = new Dictionary<int, SevS7Session>();

	private static readonly object SessionSync = new object();

	internal override int Read(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;

		if (addressId < 0)
		{
			// 设备级（无地址）读取没有寄存器语义，保持透传取队列（与 SevModbusDeviceDriver 同口径）。
			data = transport.TakeReceived(dataSize);
			return SevGatewayRuntime.Ok;
		}

		if (entry == null || transport == null)
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 读失败：模块或传输为空。");
			return SevGatewayRuntime.InvalidParam;
		}

		if (!IsSupportedModule(entry.Name))
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name}（id={entry.Id}）不在 S7 驱动支持范围（{ModuleS7S1200}/{ModuleS7S200Smart}），拒绝按 S7 组帧。");
			return SevGatewayRuntime.InvalidParam;
		}

		// 连接已断开：缓存的会话随连接失效，必须重新握手（原件重连后同样重新走 COTP/Setup Communication）。
		if (!transport.IsOpen)
		{
			DropSession(entry.Id);
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name}（id={entry.Id}）未连接，无法读地址 {addressId}。");
			return SevGatewayRuntime.InvalidParam;
		}

		// S7comm 跑在 RFC1006 TCP 之上：UDP/串口承载无意义；TCP 服务端属被动握手（PLC 主动发 CR），本轮未实现。
		if (transport is SevUdpTransport || transport is SevSerialTransport)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 当前承载为 {(transport is SevUdpTransport ? "UDP" : "串口")}，S7comm 只支持 TCP（RFC1006）。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (transport is SevTcpServerTransport)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 的 Communicationmode 为 TCP 服务端（被动接入），被动 COTP 握手本轮未实现。");
			return SevGatewayRuntime.InvalidParam;
		}

		// 设备级 Communicationmode：1=TCPCLIENT（XML 默认值）。其余模式与上面的承载判断互为印证。
		int communicationMode = GetDeviceInt(entry, "Communicationmode", 1);
		if (communicationMode != 1)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 的 Communicationmode={communicationMode}，本轮只实现 1（TCP 客户端主动连接）。");
			return SevGatewayRuntime.InvalidParam;
		}

		if (!TryResolveTarget(entry, addressId, out byte area, out ushort dbNumber, out int startBit,
			out int intDataType, out int dataLen, out string targetError))
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 无法确定读写目标：{targetError}（设备={entry.Name} id={entry.Id}）。");
			return SevGatewayRuntime.InvalidParam;
		}

		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);
		if (!TryResolveRackSlot(entry, out int rack, out int slot))
		{
			return SevGatewayRuntime.InvalidParam;
		}

		SevS7Session session = EnsureSession(entry, transport, rack, slot, Math.Max(timeoutMs, MinHandshakeTimeoutMs));
		if (session == null)
		{
			return SevGatewayRuntime.InvalidParam;
		}

		if (intDataType == 3)
		{
			// BOOL：原厂脚本 165-169 行固定按 BYTE 读 DataLen 字节（不再按位读），
			// ReadPrase 219-232 行把每个字节展开成 8 个 0/1（低位在前），最多 DataLen*8 个。
			if (!TryReadChunk(entry, transport, addressId, session, area, dbNumber, startBit, dataLen, dataLen,
				(byte)0x02, timeoutMs, out byte[] rawBits))
			{
				return SevGatewayRuntime.InvalidParam;
			}
			if (rawBits.Length < dataLen)
			{
				LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 的 BOOL 读回 {rawBits.Length} 字节，少于请求的 {dataLen} 字节（起始 bit={startBit}），不做补零伪装。");
				return SevGatewayRuntime.InvalidParam;
			}
			byte[] flags = new byte[dataLen * 8];
			for (int i = 0; i < dataLen; i++)
			{
				for (int bit = 0; bit < 8; bit++)
				{
					flags[i * 8 + bit] = (byte)((rawBits[i] >> bit) & 0x01);
				}
			}
			if (dataSize > 0 && flags.Length > dataSize)
			{
				Array.Resize(ref flags, dataSize);
			}
			data = flags;
			return SevGatewayRuntime.Ok;
		}

		// 单次 Read Var 的载荷上限：协商 PDU 减去 Ack_Data 头、读参数、单项数据头，再留 1 字节填充余量。
		int maxChunk = Math.Max(1, session.PduLength - S7AckHeaderLength - ReadParamLength - ReadItemHeaderLength - 1);
		byte[] result = new byte[dataLen];
		int offset = 0;
		while (offset < dataLen)
		{
			int chunk = Math.Min(dataLen - offset, maxChunk);
			// S7ANY 的 3 字节地址字段是「bit 地址」，按字节分段时每段追加 offset*8。
			int bitAddress = startBit + offset * 8;
			if (!TryReadChunk(entry, transport, addressId, session, area, dbNumber, bitAddress, chunk, chunk,
				(byte)0x02, timeoutMs, out byte[] payload))
			{
				return SevGatewayRuntime.InvalidParam;
			}
			if (payload.Length < chunk)
			{
				LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 读回 {payload.Length} 字节，少于请求的 {chunk} 字节（起始 bit={bitAddress}），不做补零伪装。");
				return SevGatewayRuntime.InvalidParam;
			}
			Array.Copy(payload, 0, result, offset, chunk);
			offset += chunk;
		}

		// 调用方要的字节数（GW_PF_ReadData 的 dataSize）小于 DataLen 时截断，多出的部分丢弃。
		if (dataSize > 0 && result.Length > dataSize)
		{
			Array.Resize(ref result, dataSize);
		}
		data = result;
		return SevGatewayRuntime.Ok;
	}

	/// <summary>
	/// 批量写（原厂模块虚表 <c>+0x48</c> = <c>CMitsuModule::WriteBlendData@0x180013240</c>）：
	/// 按地址参数组一帧 Write Var，把整批值编码进同一帧后发送并校验应答。
	///
	/// 组帧与取值见 <see cref="SevS7WriteFrame"/>（原厂脚本 <c>WriteArrayAssembly</c>）。
	/// 原厂失败码：未连接 <c>0xE0000105</c>、地址节点不存在 <c>0xE0000001</c>、
	/// 不支持的写模式 <c>0xE0000007</c>、组帧/回包失败 <c>0xE0000018</c>。
	/// 分隔符对 PLC 协议族完全未使用（原厂 <c>WriteBlendData</c> 只在文本族拼接时消费）。
	/// </summary>
	internal override int SendValues(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		IReadOnlyList<SevSendValue> values, string separator, int addressId)
	{
		if (entry == null || transport == null)
		{
			LogHelper.objLog.Error("[网关 S7] 批量写入参为空（entry/transport）。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (!IsSupportedModule(entry.Name))
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name}（id={entry.Id}）不在 S7 驱动支持范围，拒绝按 S7 组写帧。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (addressId < 0)
		{
			// 原厂写必须挂地址节点（+0x48 第 5 参为地址节点 ID），设备级没有寄存器语义。
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name}（id={entry.Id}）的批量写没有地址节点（addressId={addressId}），原厂返回 0xE0000001。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (values == null || values.Count < 1)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 的批量写值列表为空（原厂返回 0xE0000105）。");
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}
		if (!transport.IsOpen)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name}（id={entry.Id}）未连接，无法写地址 {addressId}。");
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}
		if (transport is SevUdpTransport || transport is SevSerialTransport)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 当前承载为 {(transport is SevUdpTransport ? "UDP" : "串口")}，S7comm 写只支持 TCP（RFC1006），按不支持写模式拒绝。");
			return ErrorUnsupportedWriteMode;
		}
		if (transport is SevTcpServerTransport)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 的 Communicationmode 为 TCP 服务端（被动接入），被动 COTP 握手未实现，按不支持写模式拒绝。");
			return ErrorUnsupportedWriteMode;
		}
		int communicationMode = GetDeviceInt(entry, "Communicationmode", 1);
		if (communicationMode != 1)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 的 Communicationmode={communicationMode}，写只支持 1（TCP 客户端主动连接）。");
			return ErrorUnsupportedWriteMode;
		}

		if (!TryResolveTarget(entry, addressId, out byte area, out ushort dbNumber, out int startBit,
			out int intDataType, out int dataLen, out string targetError))
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 无法确定写目标：{targetError}（设备={entry.Name} id={entry.Id}）。");
			return SevGatewayRuntime.InvalidParam;
		}
		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);
		if (!TryResolveRackSlot(entry, out int rack, out int slot))
		{
			return SevGatewayRuntime.InvalidParam;
		}
		SevS7Session session = EnsureSession(entry, transport, rack, slot, Math.Max(timeoutMs, MinHandshakeTimeoutMs));
		if (session == null)
		{
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}

		ushort pduRef = session.NextPduRef();
		bool s200Layout = string.Equals(entry.Name, ModuleS7S200Smart, StringComparison.Ordinal);
		if (!SevS7WriteFrame.TryBuild(area, dbNumber, startBit, intDataType, dataLen, s200Layout, values, pduRef,
			out byte[] request, out string buildError))
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 组写帧失败（设备={entry.Name} id={entry.Id} 项数={values.Count}）：{buildError}");
			return SevGatewayRuntime.ErrorValueMismatch;
		}

		transport.ClearReceived();
		try
		{
			transport.Send(request);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 写请求发送失败（设备={entry.Name}）：{ex.Message}");
			DropSession(entry.Id);
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}

		if (!TryReceiveFrame(transport, timeoutMs, out byte[] ack))
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 写应答超时 {timeoutMs}ms（设备={entry.Name} 区域=0x{area:X2} DB={dbNumber} 起始 bit={startBit} 项数={values.Count}）。");
			return SevGatewayRuntime.ErrorValueMismatch;
		}
		if (!SevS7WriteFrame.TryParseAck(ack, pduRef, out string ackError))
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 写应答校验失败（设备={entry.Name}）：{ackError}");
			return SevGatewayRuntime.ErrorValueMismatch;
		}
		return SevGatewayRuntime.Ok;
	}

	/// <summary>
	/// 解析地址读写目标：区域、DB 号、起始 bit 地址、值类型、DataLen。
	/// 证据：<c>SiemensS7S1200Module.py:174-180</c>（读）与 <c>296-303</c>（写）：
	/// DM 区 DB 号取 <c>DB</c>、起始 bit = <c>OffsetNum*8</c>；M 区起始 bit = <c>DB*8</c>、<c>OffsetNum</c> 不参与。
	/// </summary>
	private static bool TryResolveTarget(SevGatewayModuleEntry entry, int addressId,
		out byte area, out ushort dbNumber, out int startBit, out int intDataType, out int dataLen, out string error)
	{
		area = 0;
		dbNumber = 0;
		startBit = 0;
		intDataType = 1;
		dataLen = 1;
		error = null;

		int db = GetAddressInt(entry, addressId, "DB", 1);
		if (db < 0 || db > ushort.MaxValue)
		{
			// DB 号界面允许 0..65535（AddressAlgorithmTab 的 MinValue=0）；DB=0 在 PLC 侧不存在，
			// 由 PLC 回错误码，本层不替它判死（也不改写成别的 DB 号）。
			error = $"DB={db} 越界（0..65535）";
			return false;
		}
		int softElement = GetAddressInt(entry, addressId, "SoftElementType", 1);
		switch (softElement)
		{
		case 1:
			area = AreaDataBlock;
			dbNumber = (ushort)db;
			startBit = GetAddressInt(entry, addressId, "OffsetNum", 0) * 8;
			break;

		case 2:
			// M 区把 DB 字段当软元件地址（UI 显示名「DB/M」，M 模式隐藏 OffsetNum）。
			area = AreaMemory;
			dbNumber = 0;
			startBit = db * 8;
			break;

		default:
			error = $"SoftElementType={softElement} 不在 1(DM/DB)/2(M) 内";
			return false;
		}
		if (startBit < 0 || startBit > MaxBitAddress)
		{
			// S7ANY 的地址字段是 3 字节（最大 0xFFFFFF bit），越界直接拒绝，不做回绕。
			error = $"起始 bit 地址 {startBit} 越界（0..{MaxBitAddress}）";
			return false;
		}

		// IntDataType（AddressAlgorithmTab 枚举值）：1=16bit、2=32bit、3=BOOL、4=8bit。
		intDataType = GetAddressInt(entry, addressId, "IntDataType", 1);
		if (intDataType < 1 || intDataType > 4)
		{
			error = $"IntDataType={intDataType} 不在 1(16bit)/2(32bit)/3(BOOL)/4(8bit) 内";
			return false;
		}

		// DataLen：字节长度（AddressAlgorithmTab 默认 1；AddressParam.xml 写 10，属模板残留）。
		// 读时是请求字节数；写时原厂脚本拿它做写入字节数上限（SiemensS7S1200Module.py:368-369）。
		dataLen = GetAddressInt(entry, addressId, "DataLen", 1);
		if (dataLen <= 0 || dataLen > MaxReadBytes)
		{
			error = $"DataLen={dataLen} 越界（1..{MaxReadBytes} 字节）";
			return false;
		}
		return true;
	}

	/// <summary>Rack/Slot 编码进 COTP 目的 TSAP（低字节 = rack&lt;&lt;5 | slot），只能表达 Rack 0..7、Slot 0..31。</summary>
	private static bool TryResolveRackSlot(SevGatewayModuleEntry entry, out int rack, out int slot)
	{
		rack = GetDeviceInt(entry, "Rack", 0);
		slot = GetDeviceInt(entry, "Slot", 0);
		if (rack < 0 || rack > 7 || slot < 0 || slot > 31)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 的 Rack={rack}、Slot={slot} 超出 COTP 目的 TSAP 可编码范围（Rack 0..7、Slot 0..31）。");
			return false;
		}
		return true;
	}

	/// <summary>设备名是否属于本驱动（S7-1200 / S7-200 SMART）。</summary>
	private static bool IsSupportedModule(string name)
	{
		return string.Equals(name, ModuleS7S1200, StringComparison.Ordinal)
			|| string.Equals(name, ModuleS7S200Smart, StringComparison.Ordinal);
	}

	/// <summary>
	/// 取（或建立）模块会话：COTP 连接请求 → 确认，然后 Setup Communication 协商 PDU 长度。
	/// 会话按 <see cref="SevGatewayModuleEntry.Id"/> 缓存，且绑定建链时的传输实例；
	/// 传输被替换（重连后新建）时旧会话作废，避免把旧连接的协商结果用到新连接上。
	/// </summary>
	private static SevS7Session EnsureSession(SevGatewayModuleEntry entry, SevGatewayTransport transport, int rack, int slot, int timeoutMs)
	{
		lock (SessionSync)
		{
			if (Sessions.TryGetValue(entry.Id, out SevS7Session cached))
			{
				if (ReferenceEquals(cached.Transport, transport))
				{
					return cached;
				}
				Sessions.Remove(entry.Id);
			}

			transport.ClearReceived();
			try
			{
				transport.Send(BuildConnectRequest(rack, slot));
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name}（id={entry.Id}）COTP 连接请求发送失败：{ex.Message}");
				return null;
			}

			if (!TryReceiveFrame(transport, timeoutMs, out byte[] connectReply))
			{
				LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name}（id={entry.Id}）等待 COTP 连接确认超时 {timeoutMs}ms（rack={rack} slot={slot}）。");
				return null;
			}
			// COTP 头：byte[4]=长度指示，byte[5]=PDU 类型；0xD0=CC（连接确认），0x80=DR（断开请求）。
			if (connectReply.Length < 6 || connectReply[5] != 0xD0)
			{
				LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name}（id={entry.Id}）COTP 应答不是连接确认（PDU 类型=0x{(connectReply.Length > 5 ? connectReply[5] : 0):X2}）。");
				return null;
			}

			transport.ClearReceived();
			try
			{
				transport.Send(BuildSetupCommunicationRequest());
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name}（id={entry.Id}）Setup Communication 发送失败：{ex.Message}");
				return null;
			}

			if (!TryReceiveFrame(transport, timeoutMs, out byte[] setupReply))
			{
				LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name}（id={entry.Id}）等待 Setup Communication 应答超时 {timeoutMs}ms。");
				return null;
			}

			if (!TryParseSetupCommunicationResponse(setupReply, entry, out int pduLength))
			{
				return null;
			}

			SevS7Session session = new SevS7Session
			{
				Transport = transport,
				PduLength = pduLength
			};
			Sessions[entry.Id] = session;
			LogHelper.objLog.Info($"[网关 S7] 设备 {entry.Name}（id={entry.Id}）握手完成：COTP 已连接，协商 PDU 长度={pduLength} 字节（rack={rack} slot={slot}）。");
			return session;
		}
	}

	/// <summary>作废模块会话（连接断开或发送失败时调用）。</summary>
	private static void DropSession(int moduleId)
	{
		lock (SessionSync)
		{
			Sessions.Remove(moduleId);
		}
	}

	/// <summary>解析 Setup Communication 应答，取 PLC 回给的最大 PDU 长度（协商值 = min(请求值, PLC 值)）。</summary>
	private static bool TryParseSetupCommunicationResponse(byte[] frame, SevGatewayModuleEntry entry, out int pduLength)
	{
		pduLength = 0;
		if (!TryGetS7Body(frame, out int paramOffset, out byte rosctr, out ushort replyRef, out int paramLength, out int dataLength))
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 的 Setup Communication 应答不是合法的 TPKT/COTP/S7 帧。");
			return false;
		}
		// Setup Communication 应答不使用 PDU 引用与数据区长度，取到即可（长度自洽性已在 TryGetS7Body 校验）。
		_ = replyRef;
		_ = dataLength;
		if (rosctr != 0x03)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 的 Setup Communication 应答 ROSCTR=0x{rosctr:X2}，应为 0x03（Ack_Data）。");
			return false;
		}
		if (paramLength < 8 || frame[paramOffset] != 0xF0)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 的 Setup Communication 应答参数区异常（功能码=0x{(paramLength > 0 ? frame[paramOffset] : 0):X2}，参数长={paramLength}）。");
			return false;
		}

		int remote = (frame[paramOffset + 6] << 8) | frame[paramOffset + 7];
		if (remote < MinPduLength)
		{
			LogHelper.objLog.Error($"[网关 S7] 设备 {entry.Name} 协商 PDU 长度={remote}，低于 S7 规范下限 {MinPduLength}。");
			return false;
		}
		pduLength = Math.Min(remote, RequestedPduLength);
		return true;
	}

	/// <summary>发一帧 Read Var 并解析应答数据区（去掉 TPKT/COTP/S7 头与单项数据头）。</summary>
	private static bool TryReadChunk(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
		SevS7Session session, byte area, ushort dbNumber, int bitAddress, int byteCount, int lengthField,
		byte transportSize, int timeoutMs, out byte[] payload)
	{
		payload = null;
		ushort pduRef = session.NextPduRef();
		byte[] request = BuildReadRequest(area, dbNumber, bitAddress, lengthField, transportSize, pduRef);

		// 一问一答：发前丢弃残留，避免上一帧的尾巴让本次应答错位。
		transport.ClearReceived();
		try
		{
			transport.Send(request);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 读请求发送失败（设备={entry.Name}）：{ex.Message}");
			DropSession(entry.Id);
			return false;
		}

		if (!TryReceiveFrame(transport, timeoutMs, out byte[] frame))
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 读超时 {timeoutMs}ms（设备={entry.Name} 区域=0x{area:X2} DB={dbNumber} 起始 bit={bitAddress} 长度={byteCount}）。");
			return false;
		}

		if (!TryGetS7Body(frame, out int paramOffset, out byte rosctr, out ushort replyRef, out int paramLength, out int dataLength))
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 的应答不是合法的 TPKT/COTP/S7 帧（设备={entry.Name}）。");
			return false;
		}

		if (paramLength == 0 && dataLength == 0)
		{
			// 错误应答：Ack_Data 且参数/数据区为空时，错误类/错误码在公共 10 字节头之后（paramOffset 前 2 字节）。
			int errorOffset = paramOffset - (rosctr == 0x03 ? 2 : 0);
			byte errorClass = frame.Length > errorOffset ? frame[errorOffset] : (byte)0;
			byte errorCode = frame.Length > errorOffset + 1 ? frame[errorOffset + 1] : (byte)0;
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 读被 PLC 拒绝（设备={entry.Name} 错误类=0x{errorClass:X2} 错误码=0x{errorCode:X2}）。");
			return false;
		}

		if (rosctr != 0x03)
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 应答 ROSCTR=0x{rosctr:X2}，应为 0x03（Ack_Data）。");
			return false;
		}
		if (replyRef != pduRef)
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 应答 PDU 引用 {replyRef} 与请求 {pduRef} 不匹配。");
			return false;
		}
		if (paramLength < 2 || frame[paramOffset] != 0x04)
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 应答参数区不是 Read Var(0x04)（功能码=0x{(paramLength > 0 ? frame[paramOffset] : 0):X2}）。");
			return false;
		}

		int dataOffset = paramOffset + paramLength;
		if (dataLength < ReadItemHeaderLength)
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 应答数据区 {dataLength} 字节，不足单项数据头 {ReadItemHeaderLength} 字节。");
			return false;
		}

		byte returnCode = frame[dataOffset];
		if (returnCode != 0xFF)
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 读应答返回码=0x{returnCode:X2}（非 0xFF 成功），区域=0x{area:X2} DB={dbNumber} 起始 bit={bitAddress}。");
			return false;
		}

		byte replyTransportSize = frame[dataOffset + 1];
		if (replyTransportSize < 0x03 || replyTransportSize > 0x09)
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 读应答传输尺寸=0x{replyTransportSize:X2}，不在 0x03..0x09 内。");
			return false;
		}

		// 读应答里的长度字段以 bit 计（BYTE/WORD/DWORD 传输尺寸同样如此），换算成字节并向上取整。
		int bitLength = (frame[dataOffset + 2] << 8) | frame[dataOffset + 3];
		int length = (bitLength + 7) / 8;
		int available = dataLength - ReadItemHeaderLength;
		if (available < length)
		{
			LogHelper.objLog.Error($"[网关 S7] 地址 {addressId} 应答声明 {length} 字节，但数据区只剩 {available} 字节，帧不完整。");
			return false;
		}

		payload = new byte[length];
		Array.Copy(frame, dataOffset + ReadItemHeaderLength, payload, 0, length);
		return true;
	}

	/// <summary>
	/// 从接收队列等一帧完整 TPKT（版本 3、2 字节大端总长），并拆出 S7 头字段。
	/// 帧可能分多段到达，因此先窥视再按 TPKT 总长取走；非 TPKT 起始字节逐字节丢弃以重新对齐。
	/// </summary>
	private static bool TryReceiveFrame(SevGatewayTransport transport, int timeoutMs, out byte[] frame)
	{
		frame = null;
		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (available >= 4)
			{
				byte[] peek = transport.PeekReceived(available);
				if (peek[0] != 0x03)
				{
					transport.TakeReceived(1);
					continue;
				}
				int tpktLength = (peek[2] << 8) | peek[3];
				if (tpktLength < 7 || tpktLength > MaxFrameLength)
				{
					transport.TakeReceived(1);
					continue;
				}
				if (available >= tpktLength)
				{
					frame = new byte[tpktLength];
					Array.Copy(peek, frame, tpktLength);
					transport.TakeReceived(tpktLength);
					return true;
				}
			}
			Thread.Sleep(5);
		}
		return false;
	}

	/// <summary>
	/// 拆 TPKT/COTP 头，定位 S7 头各字段（ROSCTR、PDU 引用、参数长、数据长）。
	/// 返回 false 表示帧不是合法 S7 应答（含长度自相矛盾），调用方据此记录错误。
	/// </summary>
	private static bool TryGetS7Body(byte[] frame, out int paramOffset, out byte rosctr, out ushort pduRef, out int paramLength, out int dataLength)
	{
		paramOffset = 0;
		rosctr = 0;
		pduRef = 0;
		paramLength = 0;
		dataLength = 0;
		if (frame == null || frame.Length < 12 || frame[0] != 0x03)
		{
			return false;
		}
		int tpktLength = (frame[2] << 8) | frame[3];
		if (tpktLength > frame.Length || tpktLength < 7)
		{
			return false;
		}

		// COTP 头：byte[4]=长度指示 LI（其后字节数），S7 报文从 5+LI 开始。
		int s7 = 5 + frame[4];
		if (s7 + S7HeaderLength > tpktLength)
		{
			return false;
		}
		if (frame[s7] != 0x32)
		{
			return false;
		}

		rosctr = frame[s7 + 1];
		pduRef = (ushort)((frame[s7 + 4] << 8) | frame[s7 + 5]);
		paramLength = (frame[s7 + 6] << 8) | frame[s7 + 7];
		dataLength = (frame[s7 + 8] << 8) | frame[s7 + 9];
		// Job 头 10 字节；Ack_Data 头再带 2 字节错误类/错误码（见 S7AckHeaderLength 注释）。
		int headerLength = rosctr == 0x03 ? S7AckHeaderLength : S7HeaderLength;
		if (s7 + headerLength > tpktLength)
		{
			return false;
		}
		paramOffset = s7 + headerLength;
		if (paramOffset + paramLength + dataLength > tpktLength)
		{
			return false;
		}
		return true;
	}

	/// <summary>
	/// COTP 连接请求（CR）：TPKT + CR(0xE0) + 源/目的 TSAP + TPDU 长度。
	/// 目的 TSAP 低字节按 rack&lt;&lt;5 | slot 编码（S7 公开规范中机架/槽位在 COTP 目的 TSAP 里的常见编码方式），
	/// rack/slot 取自设备参数 <c>Rack</c>/<c>Slot</c>。
	/// </summary>
	private static byte[] BuildConnectRequest(int rack, int slot)
	{
		byte dstTsapLow = (byte)(((rack & 0x07) << 5) | (slot & 0x1F));
		return new byte[]
		{
			0x03, 0x00, 0x00, 0x16, // TPKT：版本 3、保留 0、总长 22
			0x11, 0xE0, 0x00, 0x00, 0x00, 0x01, 0x00, // COTP：LI=17、CR、目的引用 0、源引用 1、类别 0
			0xC1, 0x02, 0x01, 0x00, // 源 TSAP
			0xC2, 0x02, 0x01, dstTsapLow, // 目的 TSAP（机架/槽位）
			0xC0, 0x01, 0x0A // TPDU 长度参数：1024
		};
	}

	/// <summary>
	/// Setup Communication（功能 0xF0）：协商 S7 PDU 长度。请求值 <see cref="RequestedPduLength"/>（960），
	/// 实际以 PLC 应答为准（取较小值）。
	/// </summary>
	private static byte[] BuildSetupCommunicationRequest()
	{
		return new byte[]
		{
			0x03, 0x00, 0x00, 0x19, // TPKT：总长 25
			0x02, 0xF0, 0x80, // COTP：LI=2、DT、EOT
			0x32, 0x01, 0x00, 0x00, 0x00, 0x01, 0x00, 0x08, 0x00, 0x00, // S7 头：Job、PDU 引用 1、参数长 8、数据长 0
			0xF0, 0x00, 0x00, 0x01, 0x00, 0x01, 0x03, 0xC0 // Setup Communication：最大 AmQ 各 1、PDU 长度 960
		};
	}

	/// <summary>
	/// Read Var（功能 0x04）请求：单项 S7ANY 规格（传输尺寸 0x02=BYTE 时长度字段为字节数，
	/// 0x01=BIT 时为 bit 数；DB 号按区域填写，M 区为 0；地址为 3 字节 bit 地址）。
	/// </summary>
	private static byte[] BuildReadRequest(byte area, ushort dbNumber, int bitAddress, int lengthField, byte transportSize, ushort pduRef)
	{
		int total = 4 + 3 + S7HeaderLength + ReadParamLength;
		byte[] frame = new byte[total];
		frame[0] = 0x03;
		frame[1] = 0x00;
		frame[2] = (byte)(total >> 8);
		frame[3] = (byte)(total & 0xFF);
		// COTP DT
		frame[4] = 0x02;
		frame[5] = 0xF0;
		frame[6] = 0x80;
		// S7 头
		frame[7] = 0x32;
		frame[8] = 0x01;
		frame[9] = 0x00;
		frame[10] = 0x00;
		frame[11] = (byte)(pduRef >> 8);
		frame[12] = (byte)(pduRef & 0xFF);
		frame[13] = 0x00;
		frame[14] = (byte)ReadParamLength;
		frame[15] = 0x00;
		frame[16] = 0x00;
		// 参数：Read Var + 1 项
		frame[17] = 0x04;
		frame[18] = 0x01;
		// 项：0x12 变量规格、0x0A 后续 10 字节、0x10 语法 S7ANY、传输尺寸（0x02 BYTE / 0x01 BIT）
		frame[19] = 0x12;
		frame[20] = 0x0A;
		frame[21] = 0x10;
		frame[22] = transportSize;
		frame[23] = (byte)((lengthField >> 8) & 0xFF);
		frame[24] = (byte)(lengthField & 0xFF);
		frame[25] = (byte)(dbNumber >> 8);
		frame[26] = (byte)(dbNumber & 0xFF);
		frame[27] = area;
		frame[28] = (byte)((bitAddress >> 16) & 0xFF);
		frame[29] = (byte)((bitAddress >> 8) & 0xFF);
		frame[30] = (byte)(bitAddress & 0xFF);
		return frame;
	}

	/// <summary>读设备级参数（键 <c>-1#{name}</c>），未配置时用 XML 声明的默认值。</summary>
	private static int GetDeviceInt(SevGatewayModuleEntry entry, string name, int fallback)
	{
		return GetParamInt(entry, -1, name, fallback);
	}

	/// <summary>读地址级参数（键 <c>{addressId}#{name}</c>），未配置时用 XML 声明的默认值。</summary>
	private static int GetAddressInt(SevGatewayModuleEntry entry, int addressId, string name, int fallback)
	{
		return GetParamInt(entry, addressId, name, fallback);
	}

	private static int GetParamInt(SevGatewayModuleEntry entry, int addressId, string name, int fallback)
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
	/// 单地址写（虚表 <c>+0x40</c> / mode 4）：原厂把整段缓冲作为一个 bytes 值交给同一
	/// <c>WriteArrayAssembly</c>，与 <see cref="SendValues"/> 单项写入等价
	/// （SiemensS7S1200Module.py:250 起 bytes 分支；S200Smart 同）。
	/// </summary>
	internal override int WriteSingle(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		SevSendValue value, int addressId)
	{
		return WriteSingleAsBytes(entry, transport, value, addressId);
	}

	/// <summary>模块的 S7 会话：建链时的传输实例 + 协商出的 PDU 长度 + 自增 PDU 引用。</summary>
	private sealed class SevS7Session
	{
		/// <summary>建链时的传输实例；传输被替换后本会话作废。</summary>
		internal SevGatewayTransport Transport;

		/// <summary>协商后的 S7 PDU 长度（字节，含 S7 头）。</summary>
		internal int PduLength;

		private ushort _pduRef;

		/// <summary>下一个 PDU 引用号：一问一答递增，0 保留不用。</summary>
		internal ushort NextPduRef()
		{
			_pduRef = unchecked((ushort)(_pduRef + 1));
			if (_pduRef == 0)
			{
				_pduRef = 1;
			}
			return _pduRef;
		}
	}
}
