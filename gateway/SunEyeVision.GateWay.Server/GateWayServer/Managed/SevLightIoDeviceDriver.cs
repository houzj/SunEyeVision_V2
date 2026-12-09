using System;
using System.Collections.Generic;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 灯控 / IO 设备驱动（<c>GENERNAL_LIGHT</c>、<c>GPIO</c>、<c>DPS2</c>、<c>VC2000</c>、<c>VC3000(Light)</c>、
/// <c>VC3000(IO)</c>、<c>VC3000H</c>、<c>VC4000</c>、<c>VC5000</c>、<c>VB2200</c>、<c>VB2230</c>、<c>VT2000</c>、<c>VT3000</c>、
/// <c>MV-AP1024-2T</c>、<c>MV-LECML-PROTO</c>、<c>MV-LEVD-125-4-SY</c>、<c>MV-LEVD-200-6-SY</c>）。
///
/// 结论（本轮取证）：这些设备的声明包里**只有通信参数与界面配置，没有任何帧字段**，
/// 因此不组帧、不发送，一律记录明确错误并返回 <see cref="SevGatewayRuntime.InvalidParam"/>。
/// 逐设备取证（<c>modules/GateWay/Module/</c>）：
/// <list type="bullet">
/// <item><c>GENERNAL_LIGHT/GENERNAL_LIGHTAlgorithmTab.xml</c>：<c>DeviceInfo</c>（EnumEntryLight，运行时选光源型号）、
/// <c>LightChannelNumber</c>（1..16）、<c>ReConnectState</c>、<c>LightChannelList</c>（<c>ChannelPort</c> + <c>ChannelBrightness</c>
/// 0..255）。无命令字、无帧布局、无校验方式。</item>
/// <item><c>GPIO/GPIOAlgorithmTab.xml</c>：<c>ReConnectState</c>、<c>OutputType</c>、<c>OutputPolarity</c>、<c>Duration</c>、
/// <c>DelayTime</c>、<c>PollingEnable</c>、<c>PollTime</c>、<c>IOInputs</c>（<c>InputCount</c>=3）。IO 的电气语义有，
/// 线上的命令字/位序/应答帧全无。</item>
/// <item><c>DPS2</c>、<c>VC3000(Light)</c>、<c>MV-AP1024-2T</c>、<c>MV-LEVD-125-4-SY</c>、<c>MV-LEVD-200-6-SY</c>：
/// <c>Baudrate</c>/<c>DataBits</c>/<c>Parity</c>/<c>StopBits</c>/<c>ReConnectState</c> + <c>LightChannelList</c>。
/// 只有串口参数和亮度区间（0..255），没有亮度如何编码进字节、通道如何寻址。</item>
/// <item><c>VC2000</c>、<c>VC3000(IO)</c>、<c>VC3000H</c>、<c>VC4000</c>、<c>VB2200</c>、<c>VB2230</c>、<c>VT2000</c>：
/// 串口参数 + <c>SendInterval</c> + <c>LightChannelList</c> / <c>IOInputs</c> + <c>OutputType</c>/<c>OutputPolarity</c>/
/// <c>DelayTime</c>/<c>PollTime</c>。其中 <c>SendInterval</c> 是「发送间隔」，不是帧字段；依旧没有命令字与校验。</item>
/// <item><c>VC5000</c>（无任何通信参数，只有 <c>LightChannelList</c>/<c>IOInputs</c>/<c>OutputType</c>/<c>OutputPolarity</c>/
/// <c>PollTime</c>）、<c>VT3000</c>（<c>Duration</c>/<c>DelayTime</c>/<c>IOInputs</c> 等，无串口参数）。</item>
/// <item><c>MV-LECML-PROTO</c>：目录存在但**没有任何 XML**（<c>ls</c> 为空），连参数声明都没有。</item>
/// </list>
///
/// 因此本驱动不做「先按某个猜测的帧格式发一帧看看」这类实现：灯控为厂家私有协议，
/// 编造命令字/字节序会把错误的数据当成亮度写入现场设备。等声明包补出帧字段（命令字、通道寻址、
/// 亮度编码、校验方式、应答帧）后再按字段组帧。
///
/// 读取语义：<c>addressId &lt; 0</c> 为设备级透传取队列（与 <c>SevModbusDeviceDriver</c> 同口径），
/// 与灯控协议无关，照常放行。
/// </summary>
internal sealed class SevLightIoDeviceDriver : SevGatewayDeviceDriver
{
	/// <summary>按设备名索引的声明包信息（键为 <c>DeviceItemInfo.xml</c> 中的设备名）。</summary>
	private static readonly Dictionary<string, SevLightDeviceSpec> Specs = BuildSpecs();

	/// <summary>
	/// 组帧必需的帧字段（顺序即错误信息里的列举顺序）。这些键会在设备级（<c>-1#</c>）与地址级（<c>{addressId}#</c>）
	/// 参数里逐个探测，探测不到就说明声明包没有给出帧定义。
	/// </summary>
	private static readonly string[] RequiredFrameFields =
	{
		"命令字（如 Command/CommandCode/CmdCode）",
		"帧头帧尾（如 FrameHead/FrameHeader/FrameTail）",
		"通道号编码（通道→字节位置/掩码）",
		"亮度编码（0..255 与线上字节的换算、位宽）",
		"校验方式（BCC/SUM/CRC/无校验）",
		"应答帧格式（回读亮度 / IO 状态的解析规则）"
	};

	/// <summary>探测帧字段时用的候选参数名（XML 里出现过任何一种都算「字段存在」）。</summary>
	private static readonly string[] FrameFieldCandidates =
	{
		"Command", "CommandCode", "CmdCode", "Cmd", "OrderType",
		"FrameHead", "FrameHeader", "FrameTail", "FrameFormat",
		"ChannelCode", "ChannelMask", "BrightnessCode", "BrightnessBits",
		"Checksum", "CheckSum", "CheckType", "VerifyType",
		"ReplyFormat", "ResponseFormat"
	};

	internal override int Read(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId, int dataSize, out byte[] data)
	{
		data = null;

		if (transport == null)
		{
			LogHelper.objLog.Error($"[网关灯控] 地址 {addressId} 读失败：传输为空（设备={(entry == null ? "?" : entry.Name)}）。");
			return SevGatewayRuntime.InvalidParam;
		}

		if (addressId < 0)
		{
			// 设备级（无地址）读取与灯控协议无关，保持透传取队列。
			data = transport.TakeReceived(dataSize);
			return SevGatewayRuntime.Ok;
		}

		if (entry == null)
		{
			LogHelper.objLog.Error($"[网关灯控] 地址 {addressId} 读失败：模块为空。");
			return SevGatewayRuntime.InvalidParam;
		}

		string name = entry.Name ?? string.Empty;
		if (!Specs.TryGetValue(name, out SevLightDeviceSpec spec))
		{
			LogHelper.objLog.Error($"[网关灯控] 设备 {name}（id={entry.Id}）不在灯控/IO 驱动支持范围，拒绝组帧。");
			return SevGatewayRuntime.InvalidParam;
		}

		// 先核对声明包是否给出帧字段：有字段才可能组帧，本轮核对结果是一个都没有。
		List<string> found = CollectFrameFields(entry, addressId);
		if (found.Count > 0)
		{
			// 出现帧字段时也不猜字节布局：把实际发现的字段名打进日志，便于补齐声明包后按字段实现。
			LogHelper.objLog.Error(
				$"[网关灯控] {name} 发现疑似帧字段（{string.Join("、", found)}），但声明包 {spec.XmlPath} 未给出字节布局/校验算法，无法按字段组帧，拒绝按猜测发送。");
			return SevGatewayRuntime.InvalidParam;
		}

		LogHelper.objLog.Error(
			$"[网关灯控] {name} 缺少帧定义字段（{string.Join("、", RequiredFrameFields)}）；依据 {spec.XmlPath} 仅声明 {spec.DeclaredParams}，无命令字/帧布局/校验字段。");
		return SevGatewayRuntime.InvalidParam;
	}

	/// <summary>
	/// 探测参数里的帧字段：设备级键 <c>-1#{name}</c> 与地址级键 <c>{addressId}#{name}</c>，
	/// 值为空视为未声明。返回命中的候选名（去重）。
	/// </summary>
	private static List<string> CollectFrameFields(SevGatewayModuleEntry entry, int addressId)
	{
		List<string> found = null;
		foreach (string candidate in FrameFieldCandidates)
		{
			if (HasParam(entry, -1, candidate) || HasParam(entry, addressId, candidate))
			{
				(found ??= new List<string>()).Add(candidate);
			}
		}
		return found ?? new List<string>();
	}

	private static bool HasParam(SevGatewayModuleEntry entry, int addressId, string name)
	{
		return entry.Params.TryGetValue(addressId + "#" + name, out string value) && !string.IsNullOrWhiteSpace(value);
	}

	/// <summary>
	/// 构建设备清单。每个条目的「声明参数」按 <c>modules/GateWay/Module/{目录}/*AlgorithmTab.xml</c> 的实际
	/// 元素名（<c>Integer</c>/<c>Boolean</c>/<c>Enumeration</c>/<c>EnumEntryLight</c>/<c>LightChannelList</c>/<c>IOInputList</c>）
	/// 汇总，作为「没有帧字段」的可追溯证据。
	/// </summary>
	private static Dictionary<string, SevLightDeviceSpec> BuildSpecs()
	{
		Dictionary<string, SevLightDeviceSpec> specs = new Dictionary<string, SevLightDeviceSpec>(StringComparer.Ordinal);

		// 光源类：只有串口参数 + 通道亮度（0..255），亮度如何编码进字节没有声明。
		Add(specs, "DPS2", "DPS2/DPS2AlgorithmTab.xml", "Baudrate、DataBits、Parity、StopBits、ReConnectState、LightChannelList");
		Add(specs, "VC3000(Light)", "VC3000(Light)/VC3000(Light)AlgorithmTab.xml", "Baudrate、DataBits、Parity、StopBits、ReConnectState、LightChannelList");
		Add(specs, "MV-AP1024-2T", "MV-AP1024-2T/MV-AP1024-2TAlgorithmTab.xml", "Baudrate、DataBits、Parity、StopBits、ReConnectState、LightChannelList");
		Add(specs, "MV-LEVD-125-4-SY", "MV-LEVD-125-4-SY/MV-LEVD-125-4-SYAlgorithmTab.xml", "Baudrate、DataBits、Parity、StopBits、ReConnectState、LightChannelList");
		Add(specs, "MV-LEVD-200-6-SY", "MV-LEVD-200-6-SY/MV-LEVD-200-6-SYAlgorithmTab.xml", "Baudrate、DataBits、Parity、StopBits、ReConnectState、LightChannelList");

		// 光源 + IO 混合：多一个 SendInterval（发送间隔，不是帧字段）与输出/输入界面配置。
		Add(specs, "VC2000", "VC2000/VC2000AlgorithmTab.xml", "Baudrate、DataBits、Parity、StopBits、ReConnectState、SendInterval、DelayTime、OutputType、PollingEnable、PollTime、LightChannelList、IOInputs");
		Add(specs, "VC3000(IO)", "VC3000(IO)/VC3000(IO)AlgorithmTab.xml", "Baudrate、DataBits、Parity、StopBits、ReConnectState、SendInterval、DelayTime、OutputType、OutputPolarity、PollingEnable、PollTime、IOInputs");
		Add(specs, "VC3000H", "VC3000H/VC3000HAlgorithmTab.xml", "Baudrate、DataBits、Parity、StopBits、ReConnectState、SendInterval、DelayTime、OutputType、OutputPolarity、PollingEnable、PollTime、LightChannelList、IOInputs");
		Add(specs, "VC4000", "VC4000/VC4000AlgorithmTab.xml", "Baudrate、DataBits、StopBits、ReConnectState、SendInterval、DelayTime、OutputType、PollingEnable、PollTime、LightChannelList、IOInputs");
		Add(specs, "VB2200", "VB2200/VB2200AlgorithmTab.xml", "Baudrate、DataBits、Parity、StopBits、ReConnectState、SendInterval、DelayTime、OutputType、PollingEnable、PollTime、LightChannelList、IOInputs");
		Add(specs, "VB2230", "VB2230/VB2230AlgorithmTab.xml", "Baudrate、DataBits、StopBits、ReConnectState、SendInterval、DelayTime、OutputType、PollingEnable、PollTime、LightChannelList、IOInputs");
		Add(specs, "VT2000", "VT2000/VT2000AlgorithmTab.xml", "Baudrate、DataBits、Parity、StopBits、ReConnectState、SendInterval、DelayTime、OutputType、OutputPolarity、PollingEnable、PollTime、IOInputs");

		// 无串口参数（VC5000 / VT3000）与通用光源、GPIO：更彻底，连通信参数都没有。
		Add(specs, "VC5000", "VC5000/VC5000AlgorithmTab.xml", "OutputType、OutputPolarity、PollingEnable、PollTime、LightChannelList、IOInputs");
		Add(specs, "VT3000", "VT3000/VT3000AlgorithmTab.xml", "ReConnectState、Duration、DelayTime、OutputType、OutputPolarity、PollingEnable、PollTime、IOInputs");
		Add(specs, "GENERNAL_LIGHT", "GENERNAL_LIGHT/GENERNAL_LIGHTAlgorithmTab.xml", "DeviceInfo、LightChannelNumber、ReConnectState、LightChannelList（ChannelPort + ChannelBrightness 0..255）");
		Add(specs, "GPIO", "GPIO/GPIOAlgorithmTab.xml", "ReConnectState、OutputType、OutputPolarity、Duration、DelayTime、PollingEnable、PollTime、IOInputs");

		// 目录存在但没有任何 XML：连参数声明都没有，属于最彻底的「缺帧定义」。
		Add(specs, "MV-LECML-PROTO", "MV-LECML-PROTO/", "无（目录内没有任何 XML 文件）");

		return specs;
	}

	private static void Add(Dictionary<string, SevLightDeviceSpec> specs, string name, string xmlPath, string declaredParams)
	{
		specs[name] = new SevLightDeviceSpec
		{
			XmlPath = "modules/GateWay/Module/" + xmlPath,
			DeclaredParams = declaredParams
		};
	}

	/// <summary>原厂「不支持的写模式」失败码 <c>0xE0000007</c>：该模块组不出可写的设备报文。</summary>
	private const int ErrorUnsupportedWriteMode = -0x1ffffff9;

	/// <summary>
	/// 批量写（原厂模块虚表 <c>+0x48</c>）：本族显式拒绝。
	///
	/// 取证（2026-12 只读抽样，安装目录 <c>C:\Program Files\VisionMaster4.4.0\Applications\ModuleProxy\x64\Module\</c>）：
	/// <list type="bullet">
	/// <item>17 个灯控/IO 设备目录里**没有任何 <c>&lt;设备&gt;.py</c>**，只有 <c>&lt;设备&gt;.dll</c> 与
	/// <c>&lt;设备&gt;Param.xml</c>（<c>GENERNAL_LIGHT</c>/<c>GPIO</c>/<c>DPS2</c>/<c>VC2000</c>/<c>VC3000(Light)</c>/
	/// <c>VC3000(IO)</c>/<c>VC3000H</c>/<c>VC4000</c>/<c>VC5000</c>/<c>VB2200</c>/<c>VB2230</c>/<c>VT2000</c>/<c>VT3000</c>/
	/// <c>MV-AP1024-2T</c>/<c>MV-LEVD-125-4-SY</c>/<c>MV-LEVD-200-6-SY</c> 逐个核对；<c>MV-LECML-PROTO</c> 在安装目录不存在）。
	/// 与 PLC 族（<c>&lt;模块&gt;.py</c> + 1MB 共享宿主 DLL，sha256 2db966…dfe9）不同，本族没有可对齐的组帧脚本。</item>
	/// <item>各灯控 DLL 的 sha256 互不相同（如 GENERNAL_LIGHT=283857…、GPIO=2ff18a…、VC5000=f9560f…）
	/// 且都含 <c>WriteBlendData</c> 字符串——即帧编码在各自原生模块内部，尚未反编译取证。</item>
	/// <item>声明包（<c>*Param.xml</c>）只声明通信参数、通道亮度与 IO 电气语义，仍无命令字/帧布局/校验方式
	/// （见 <see cref="BuildSpecs"/> 的逐设备清单）。</item>
	/// </list>
	///
	/// 因此批量写返回 <c>0xE0000007</c>（组不出可写报文），不按猜测的命令字/字节序发送：灯控为厂家私有协议，
	/// 编造帧会把错误数据当成亮度/IO 输出写进现场设备。补齐路径：反编译对应 <c>&lt;设备&gt;.dll</c> 取
	/// <c>WriteBlendData</c> 的字节布局与应答校验，或在声明包补出帧字段。
	/// </summary>
	internal override int SendValues(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		IReadOnlyList<SevSendValue> values, string separator, int addressId)
	{
		if (entry == null || transport == null)
		{
			LogHelper.objLog.Error("[网关灯控] 批量写入参为空（entry/transport），无法组帧。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (addressId < 0)
		{
			LogHelper.objLog.Error(
				$"[网关灯控] 设备 {entry.Name}（id={entry.Id}）的批量写没有地址节点（addressId={addressId}），原厂返回 0xE0000001。");
			return SevGatewayRuntime.InvalidParam;
		}
		if (!transport.IsOpen)
		{
			LogHelper.objLog.Error($"[网关灯控] 设备 {entry.Name}（id={entry.Id}）未连接，无法写地址 {addressId}（原厂返回 0xE0000105）。");
			return SevGatewayRuntime.ErrorDeviceNotReady;
		}

		string name = entry.Name ?? string.Empty;
		if (!Specs.TryGetValue(name, out SevLightDeviceSpec spec))
		{
			LogHelper.objLog.Error($"[网关灯控] 设备 {name}（id={entry.Id}）不在灯控/IO 驱动支持范围，拒绝组帧。");
			return SevGatewayRuntime.InvalidParam;
		}

		LogHelper.objLog.Error(
			$"[网关灯控] {name} 不支持批量写（返回 0xE0000007）：安装目录 ModuleProxy\\x64\\Module\\{name}\\ 下没有 {name}.py 组帧脚本"
			+ $"（只有 {name}.dll 与 *Param.xml），帧编码在原生 DLL 内且未反编译取证；声明包 {spec.XmlPath} 仅声明 {spec.DeclaredParams}，"
			+ $"无命令字/帧布局/校验字段，拒绝按猜测发送 {values?.Count ?? 0} 项。");
		return ErrorUnsupportedWriteMode;
	}

	/// <summary>一个灯控/IO 设备的声明包信息：证据路径 + 已声明参数清单。</summary>
	private sealed class SevLightDeviceSpec
	{
		/// <summary>声明包（AlgorithmTab XML）在仓库内的相对路径，用于错误信息里指明依据。</summary>
		internal string XmlPath;

		/// <summary>该 XML 实际声明的参数/控件名，用来说明「只有通信参数与界面配置」。</summary>
		internal string DeclaredParams;
	}
}
