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
/// 当前只实现 Modbus（<c>DEVICE_TYPE_MODBUS</c>）；PLC/EIP 与灯控族在对应批次接入并在此扩展，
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
