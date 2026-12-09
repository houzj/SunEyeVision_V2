using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 设备驱动接缝：<c>GW_PF_ReadData(moduleId, addressId, size, …)</c> 按设备类型分派。
///
/// 依据：原件 <c>CommunicationDevice.DataSynCmdExecute</c> 按 <c>PollEnable</c> 逐地址调用
/// <c>GW_ReadData(moduleId, addressId, 2*元素数)</c>，读到的字节直接按地址展示；
/// 因此带 <c>addressId</c> 的读取必须是「按地址向设备要数据」，不是从接收队列取。
/// 队列那条路属于界面「接收数据」（<c>SevCommManagerModule.GetReadData</c> → dataqueue 通道），两者不可混用。
///
/// 已接入的驱动族：透传（TCP/UDP/串口，批量写拼文本）、Modbus（RTU/ASCII/TCP，
/// 读 0x03/0x04 与写 0x10）、S7（RFC1006，读与 Write Var）、欧姆龙（FINS/TCP 与 UDP、
/// HostLink 写；CIP 拒绝）、三菱 MC 3E/3C 与 FX、松下 MewTocol、横河 PClink、基恩士 KV、
/// 汇川 H2U。灯控/IO 17 族与 OPC UA 的批量写仍显式拒绝（帧在各自原生 DLL 内，未取证）。
/// 未接入的类型一律走通用管道（保持原有透传语义），不伪造协议应答。
/// </summary>
internal abstract class SevGatewayDeviceDriver
{
	private static readonly SevGatewayDeviceDriver PipeDriver = new SevGenericPipeDriver();

	private static readonly SevGatewayDeviceDriver ModbusDriver = new SevModbusDeviceDriver();

	private static readonly SevGatewayDeviceDriver S7Driver = new SevS7DeviceDriver();

	private static readonly SevGatewayDeviceDriver OmronDriver = new SevOmronDeviceDriver();

	private static readonly SevGatewayDeviceDriver MitsuDriver = new SevMitsuDeviceDriver();

	private static readonly SevGatewayDeviceDriver KeyenceDriver = new SevKeyenceDeviceDriver();

	private static readonly SevGatewayDeviceDriver LightIoDriver = new SevLightIoDeviceDriver();

	private static readonly SevGatewayDeviceDriver OpcUaDriver = new SevOpcUaDeviceDriver();

	/// <summary>
	/// 灯控 / IO 设备名（厂家私有协议）。帧定义是否具备由 <see cref="SevLightIoDeviceDriver"/> 自行判定，
	/// 缺帧字段时显式拒绝，不在此处拦截。
	/// </summary>
	private static readonly HashSet<string> LightIoDeviceNames = new HashSet<string>(StringComparer.Ordinal)
	{
		"GENERNAL_LIGHT",
		"GPIO",
		"DPS2",
		"VC2000",
		"VC3000(Light)",
		"VC3000(IO)",
		"VC3000H",
		"VC4000",
		"VC5000",
		"VB2200",
		"VB2230",
		"VT2000",
		"VT3000",
		"MV-AP1024-2T",
		"MV-LECML-PROTO",
		"MV-LEVD-125-4-SY",
		"MV-LEVD-200-6-SY"
	};

	/// <summary>
	/// 按设备选驱动。分派依据是设备名（<c>DeviceItemInfo.xml</c> 的模块名），
	/// 因为 <c>MODULE_DEVICE_TYPE</c> 只有 PLC/EIP/灯控等粗粒度值，无法区分具体协议；
	/// Modbus 仍同时接受 <c>DEVICE_TYPE_MODBUS</c>，保持既有行为。
	/// </summary>
	internal static SevGatewayDeviceDriver Create(SevGatewayModuleEntry entry)
	{
		if (entry == null)
		{
			return PipeDriver;
		}
		string name = entry.Name ?? string.Empty;
		if (entry.DeviceType == GatewaySdkDefine.MODULE_DEVICE_TYPE.DEVICE_TYPE_MODBUS || name == "ModbusModule")
		{
			return ModbusDriver;
		}
		switch (name)
		{
			case "SiemensS7S1200Module":
			case "SiemensS200SmartModule":
				return S7Driver;

			case "OmronFinsTcpModule":
			case "OmronFinsUdpModule":
			case "OmronHostLinkSerialModule":
			case "OmronCIPModule":
				return OmronDriver;

			case "MitsuModule":
			case "MitsuFxModule":
			case "MewTocolModule":
			case "PClinkModule":
				return MitsuDriver;

			case "KeyenceModule":
			case "InovanceH2UModule":
				return KeyenceDriver;

			case "OpcUaModule":
				return OpcUaDriver;

			default:
				return LightIoDeviceNames.Contains(name) ? LightIoDriver : PipeDriver;
		}
	}

	/// <summary>
	/// 读一个地址（或设备级读取）。返回 0（<see cref="SevGatewayRuntime.Ok"/>）表示成功，
	/// <paramref name="data"/> 为读到的原始字节；失败返回错误码，<paramref name="data"/> 为 null。
	/// </summary>
	internal abstract int Read(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data);

	/// <summary>
	/// 多值批量写，对应原厂设备模块虚表 <c>+0x48</c>
	/// （<c>CSendEventNode::WriteSendEvent@0x180033150</c> 与 <c>CRecvEventMgr::DoRecvDataWork@0x18002a850</c>
	/// 的调用口径：<c>(模块, 分隔符, 值数组, 项数)</c>）。
	///
	/// 默认实现显式拒绝：只有已取证「值如何落到设备报文」的族才能覆写，
	/// 未迁移的协议族（Modbus/S7/欧姆龙/三菱/基恩士/灯控/OPC UA）不得假装成功。
	/// </summary>
	internal virtual int SendValues(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		IReadOnlyList<SevSendValue> values, string separator, int addressId)
	{
		LogHelper.objLog.Error(
			$"[网关托管] 设备 {entry?.Name} 的批量写（原厂模块虚表 +0x48）未迁移："
			+ $"该族把多个值编码成设备报文的规则尚无证据，拒绝写入 {values?.Count ?? 0} 项。");
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>
	/// 单地址写，对应原厂设备模块虚表 <c>+0x40</c> = <c>CMitsuModule::WriteBytes@0x180013020</c>（mode 4）。
	///
	/// 证据（模块 DLL 同一份 shim，sha256 <c>2db96666…</c>；本轮 Ghidra 12.1.4 复验）：
	/// <list type="bullet">
	/// <item><c>WriteBytes(this, buffer, length, addressId)</c>：未连接 → <c>0xE0000105</c>；
	/// 取地址节点失败 → <c>0xE0000001</c>；成功则 <c>CAddressNode::Write(node, mode=4, buffer, length, 0,0,0)</c>
	/// （<c>0x180013105-0x1800131c6</c>）。</item>
	/// <item><c>CAddressNode::Write@0x18000d970</c>：mode 3/4 把「项数」强制为 1（<c>0x18000da37-d4e</c>），
	/// mode 4 用 <c>Py_BuildValue("y#", buffer, length)</c> 生成 <b>一个 bytes 值</b>放入值列表（<c>0x18000de0c-de45</c>），
	/// 再走与 <c>+0x48</c> 相同的 <c>WriteArrayAssembly(paramlist, values)</c>。</item>
	/// </list>
	/// 即：单地址写 = 把整段缓冲作为「一个字节值」交给该族的批量写组帧，无需另一套协议编码。
	/// 默认实现显式拒绝；已实现 <see cref="SendValues"/> 的协议族按该口径覆写。
	/// </summary>
	internal virtual int WriteSingle(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		SevSendValue value, int addressId)
	{
		LogHelper.objLog.Error(
			$"[网关托管] 设备 {entry?.Name} 的单地址写（原厂模块虚表 +0x40 / mode 4）未迁移："
			+ "该族尚无单值组帧证据，拒绝写入。");
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>
	/// 已实现 <see cref="SendValues"/> 的协议族共用实现：mode 4 只接受「一个字节值」，
	/// 等价于把整段缓冲作为单项 <c>WriteArrayAssembly(paramlist, [bytes])</c>。
	/// 非字节类型（1/2/3）走的是 mode 1/2/3，本入口没有对应入参形态，显式拒绝而不是按字节直发。
	/// </summary>
	protected int WriteSingleAsBytes(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		SevSendValue value, int addressId)
	{
		if (value == null || value.Type != GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE)
		{
			LogHelper.objLog.Error(
				$"[网关托管] 设备 {entry?.Name} 的单地址写（+0x40 / mode 4）只接受字节值："
				+ $"实际类型 {(value == null ? "null" : ((int)value.Type).ToString())}（mode 1/2/3 的入参形态未取证）。");
			return SevGatewayRuntime.InvalidParam;
		}
		int byteLength = value.Value == null ? 0 : Math.Min(value.Length, value.Value.Length);
		if (byteLength <= 0)
		{
			LogHelper.objLog.Error($"[网关托管] 设备 {entry?.Name} 的单地址写字节值为空（原厂返回 0xE0000001）。");
			return SevGatewayRuntime.InvalidParam;
		}
		SevSendValue normalized = new SevSendValue
		{
			Name = value.Name,
			Type = GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE,
			Length = byteLength,
			Value = value.Value
		};
		return SendValues(entry, transport, new[] { normalized }, string.Empty, addressId);
	}
}

/// <summary>通用管道：没有寄存器概念（TCP/UDP/串口透传），读取即「取接收队列」。</summary>
internal sealed class SevGenericPipeDriver : SevGatewayDeviceDriver
{
	internal override int Read(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = transport.TakeReceived(dataSize);
		return SevGatewayRuntime.Ok;
	}

	/// <summary>
	/// 透传族的批量写：按原厂模块虚表 <c>+0x48</c> 的文本口径，把多个值用分隔符拼成一段后一次发送
	/// （证据 <c>TcpClientModule.dll FUN_180003c30</c> 与 <c>SerialModule.dll FUN_1800065d0</c>，同一实现）。
	/// </summary>
	internal override int SendValues(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		IReadOnlyList<SevSendValue> values, string separator, int addressId)
	{
		// 原厂：通信对象为空 / 未连接 / 项数 < 1 → 0xE0000105。
		if (transport == null || !transport.IsOpen || values == null || values.Count < 1)
		{
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}
		if (!SevGatewayBatchText.TryCompose(values, separator, out byte[] payload, out string error))
		{
			LogHelper.objLog.Error($"[网关托管] 批量写失败（设备={entry.Name}）：{error}");
			return SevGatewayRuntime.InvalidParam;
		}
		byte[] send = SevGatewayRuntime.ApplyEndCode(entry, addressId, payload);
		try
		{
			transport.Send(send);
			return SevGatewayRuntime.Ok;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关托管] 批量写发送失败（设备={entry.Name}）：{ex.Message}");
			return SevGatewayRuntime.InvalidParam;
		}
	}
}

/// <summary>
/// Modbus 驱动：按地址参数组读请求、发一收一、校验后返回寄存器原始字节。
///
/// 地址参数（键 <c>{addressId}#{name}</c>，来源 <c>GateWay/Module/ModbusModule/ModbusModuleAddressParam.xml</c> 与
/// <c>ModbusModuleAddressAlgorithmTab.xml</c>）：
/// <c>FunctionCode</c>（1=Read03、2=Read04，3=Write16 不能用于读）、<c>DeviceId</c>（站号，默认 1）、
/// <c>RegisterAddress</c>（起始，默认 0）、<c>RegisterNum</c>（数量，默认 20）、
/// <c>ProtocolType</c>（1=RTU、2=ASCII）、<c>OverTime</c>（超时毫秒，默认 200）。
/// </summary>
internal sealed class SevModbusDeviceDriver : SevGatewayDeviceDriver
{
	/// <summary>Modbus 单次读最多 125 个寄存器（公开规范上限）。</summary>
	private const int MaxReadRegisters = 125;

	internal override int Read(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;
		if (addressId < 0)
		{
			// 设备级（无地址）读取没有寄存器语义，保持透传取队列。
			data = transport.TakeReceived(dataSize);
			return SevGatewayRuntime.Ok;
		}

		int functionParam = GetAddressInt(entry, addressId, "FunctionCode", 1);
		if (!SevModbusFrame.TryMapFunctionCode(functionParam, out byte function))
		{
			LogHelper.objLog.Error($"[网关 Modbus] 地址 {addressId} 的 FunctionCode={functionParam} 不在 1/2/3 内，无法组帧。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (function == SevModbusFrame.FunctionWriteMulti)
		{
			LogHelper.objLog.Error($"[网关 Modbus] 地址 {addressId} 配置为写多寄存器（FunctionCode=3），不能用于读。");
			return SevGatewayRuntime.InvalidParam;
		}

		byte slave = (byte)Math.Clamp(GetAddressInt(entry, addressId, "DeviceId", 1), 0, 255);
		ushort start = (ushort)Math.Clamp(GetAddressInt(entry, addressId, "RegisterAddress", 0), 0, ushort.MaxValue);
		int registerNum = GetAddressInt(entry, addressId, "RegisterNum", 20);
		if (registerNum <= 0)
		{
			// 未配置数量时按调用方要的字节数换算（每寄存器 2 字节）。
			registerNum = Math.Max(1, dataSize / 2);
		}
		int count = Math.Clamp(registerNum, 1, MaxReadRegisters);
		// 串口才区分 RTU/ASCII；TCP/UDP 走 Modbus TCP（MBAP 头 + PDU，无 CRC）。
		bool serial = transport is SevSerialTransport;
		bool ascii = serial && GetAddressInt(entry, addressId, "ProtocolType", 1) == 2;
		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);

		byte[] request;
		ushort transactionId = 0;
		if (serial)
		{
			request = SevModbusFrame.BuildReadRequest(slave, function, start, (ushort)count, ascii);
		}
		else
		{
			transactionId = NextTransactionId();
			request = SevModbusFrame.BuildReadRequestTcp(transactionId, slave, function, start, (ushort)count);
		}
		transport.ClearReceived();
		try
		{
			transport.Send(request);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关 Modbus] 地址 {addressId} 请求发送失败（设备={entry.Name}）：{ex.Message}");
			return SevGatewayRuntime.InvalidParam;
		}

		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (available > 0)
			{
				byte[] peek = transport.PeekReceived(Math.Min(available, 512));
				byte[] payload;
				bool parsed = serial
					? SevModbusFrame.TryParseReadResponse(peek, peek.Length, slave, function, ascii, out payload)
					: SevModbusFrame.TryParseReadResponseTcp(peek, peek.Length, transactionId, slave, function, out payload);
				if (parsed)
				{
					transport.TakeReceived(peek.Length);
					if (payload.Length > dataSize)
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
			$"[网关 Modbus] 地址 {addressId} 读超时 {timeoutMs}ms（设备={entry.Name} 站号={slave} 起始={start} 数量={count} 协议={(serial ? (ascii ? "ASCII" : "RTU") : "TCP/MBAP")}）。");
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>
	/// 批量写（原厂 <c>CMitsuModule::WriteBlendData</c> / <c>ModbusModule.py:WriteArrayAssembly</c>）：
	/// 一次调用写一段**连续**寄存器。
	/// <list type="bullet">
	/// <item>功能码固定 0x10（地址参数里的 <c>FunctionCode</c> 在原厂被忽略）。</item>
	/// <item>起始地址 = <c>RegisterAddress</c>，寄存器个数由值推导（int16=1、int32/float=2、字符串/字节两字节一个）。</item>
	/// <item>个数超过 <c>RegisterNum</c> 时原厂返回空帧，对应 <c>0xE0000018</c>。</item>
	/// <item>主机模式（<c>SlaveMode</c>=1）之外原厂组空帧，同样 <c>0xE0000018</c>。</item>
	/// </list>
	/// 回包按原厂 <c>WritePrase</c> 校验（RTU/ASCII 校验 CRC/LRC 与地址回显；TCP 校验事务号 0、功能码与地址回显）。
	/// </summary>
	internal override int SendValues(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		IReadOnlyList<SevSendValue> values, string separator, int addressId)
	{
		if (transport == null || !transport.IsOpen || values == null || values.Count < 1)
		{
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}
		if (addressId < 0)
		{
			LogHelper.objLog.Error($"[网关 Modbus] 批量写未指定地址节点（addressId={addressId}），原厂返回 0xE0000001。");
			return SevGatewayRuntime.InvalidParam;
		}

		int slaveMode = GetAddressInt(entry, addressId, "SlaveMode", 1);
		if (slaveMode != 1)
		{
			LogHelper.objLog.Error($"[网关 Modbus] 地址 {addressId} 为从机模式（SlaveMode={slaveMode}），原厂组空帧返回 0xE0000018。");
			return SevGatewayRuntime.ErrorValueMismatch;
		}
		int protocolType = GetAddressInt(entry, addressId, "ProtocolType", 1);
		int intType = GetAddressInt(entry, addressId, "IntType", 1);
		int floatSequence = GetAddressInt(entry, addressId, "FloatSequence", 1);
		byte slave = (byte)Math.Clamp(GetAddressInt(entry, addressId, "DeviceId", 1), 0, 255);
		ushort start = (ushort)Math.Clamp(GetAddressInt(entry, addressId, "RegisterAddress", 0), 0, ushort.MaxValue);
		int registerNum = GetAddressInt(entry, addressId, "RegisterNum", 20);
		int timeoutMs = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 200), 50, 10000);

		if (!SevModbusFrame.TryBuildWritePayload(values, intType, floatSequence,
			out byte[] payload, out int registerCount, out string error))
		{
			LogHelper.objLog.Error($"[网关 Modbus] 批量写组值失败（设备={entry.Name} 地址={addressId}）：{error}");
			return SevGatewayRuntime.ErrorValueMismatch;
		}
		if (registerCount > registerNum)
		{
			LogHelper.objLog.Error($"[网关 Modbus] 批量写需要 {registerCount} 个寄存器，超过地址声明的 RegisterNum={registerNum}"
				+ "（原厂返回空帧，0xE0000018）。");
			return SevGatewayRuntime.ErrorValueMismatch;
		}

		bool serial = transport is SevSerialTransport;
		bool ascii = serial && protocolType == 2;
		byte[] request = serial
			? SevModbusFrame.BuildWriteMultiRequest(slave, start, payload, ascii)
			: SevModbusFrame.BuildWriteMultiRequestTcp(0, slave, start, payload);

		transport.ClearReceived();
		try
		{
			transport.Send(request);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关 Modbus] 批量写发送失败（设备={entry.Name}）：{ex.Message}");
			return SevGatewayRuntime.InvalidParam;
		}

		long deadline = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < deadline)
		{
			int available = transport.ReceivedCount;
			if (available > 0)
			{
				byte[] peek = transport.PeekReceived(Math.Min(available, 512));
				bool parsed = serial
					? SevModbusFrame.TryParseWriteResponse(peek, peek.Length, slave, start, (ushort)registerCount, ascii)
					: SevModbusFrame.TryParseWriteResponseTcp(peek, peek.Length, 0, slave, start, (ushort)registerCount);
				if (parsed)
				{
					transport.TakeReceived(peek.Length);
					return SevGatewayRuntime.Ok;
				}
				// 帧长已够却解析失败 = 异常响应或回显不符：原厂 WritePrase 非 "ok" → 0xE0000018。
				bool complete = serial
					? (ascii ? ContainsAsciiTerminator(peek) : available >= 8)
					: available >= 12;
				if (complete)
				{
					transport.TakeReceived(peek.Length);
					LogHelper.objLog.Error($"[网关 Modbus] 批量写回包校验失败（设备={entry.Name} 地址={addressId} 数量={registerCount}）。");
					return SevGatewayRuntime.ErrorValueMismatch;
				}
			}
			Thread.Sleep(5);
		}

		LogHelper.objLog.Error($"[网关 Modbus] 批量写回包超时 {timeoutMs}ms（设备={entry.Name} 地址={addressId} 数量={registerCount}）。");
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>
	/// 单地址写（虚表 <c>+0x40</c> / mode 4）：原厂把整段缓冲作为一个 bytes 值交给同一
	/// <c>WriteArrayAssembly</c>，与 <see cref="SendValues"/> 单项写入等价（ModbusModule.py:322-357 的 bytes 分支）。
	/// </summary>
	internal override int WriteSingle(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		SevSendValue value, int addressId)
	{
		return WriteSingleAsBytes(entry, transport, value, addressId);
	}

	/// <summary>ASCII 帧以 CRLF 结尾：收到 <c>\n</c> 即视为整帧到齐。</summary>
	private static bool ContainsAsciiTerminator(byte[] buffer)
	{
		for (int i = 0; i < buffer.Length; i++)
		{
			if (buffer[i] == (byte)'\n')
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>Modbus TCP 事务号：一问一答递增，用于把响应与请求配对（公开规范允许任意值，仅需保持唯一）。</summary>
	private static int _transactionSeed;
	private static ushort NextTransactionId()
	{
		return (ushort)(Interlocked.Increment(ref _transactionSeed) & 0xFFFF);
	}

	/// <summary>读地址参数：键为 <c>{addressId}#{name}</c>，未配置时用原件声明的默认值。</summary>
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
}
