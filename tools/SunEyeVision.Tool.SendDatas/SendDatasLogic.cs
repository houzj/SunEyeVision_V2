using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.Tool.SendDatas;

/// <summary>
/// 发送目标（原厂 AlgorithmTab.xml:8-39 的 OutputType 五项枚举）。
/// </summary>
public enum SendDataSource
{
	/// <summary>0 = 数据队列（Lang_DataQueue）。</summary>
	DataQueue = 0,

	/// <summary>1 = 通信设备（RunParam_Communication Device）。</summary>
	Communication = 1,

	/// <summary>2 = 变量管理（Lang_VariableManager，参数名 GlobalVar）。</summary>
	GlobalVariable = 2,

	/// <summary>3 = 视觉控制器 IO（RunParam_Vision Controller）。</summary>
	VisionController = 3,

	/// <summary>4 = 发送事件（RunParam_Send Event）。</summary>
	SendEvent = 4
}

/// <summary>
/// 单个发送值的类型。取值与原厂 <c>FUN_180014de0</c>（GenerateMsg_Basic）里的
/// <c>iVar13</c> 分支一一对应：1 = 字符串、2 = 整型、3 = 浮点、4 = 字节。
/// 证据：SendDatasModule.dll @0x180014de0（REA 取证，见交付报告）。
/// </summary>
public enum SendValueType
{
	Unknown = 0,
	String = 1,
	Int = 2,
	Float = 3,
	Byte = 4
}

/// <summary>参数页一行（Data&lt;n&gt; / GlobalVar&lt;n&gt; / ModbusItem&lt;n&gt; / PLCItem&lt;n&gt; / BasicItem&lt;n&gt;）。</summary>
public sealed class SendDataItem
{
	/// <summary>行控件名（Data1、GlobalVar2 …），即原厂 <c>Name</c>。</summary>
	public string Name { get; set; }

	/// <summary>
	/// 行绑定对象：原厂取 <c>Triggers[0].Setters[0].OperationParams</c>，即参数页里写死的
	/// <c>SendData&lt;n&gt;</c>（AlgorithmTab.xml:1093-1094 等）。行值第 2 段即此字段。
	/// </summary>
	public string Filter { get; set; }

	/// <summary>是否启用（行值第 3 段 1/0，原厂 <c>IsAdded</c>）。</summary>
	public bool Added { get; set; }

	/// <summary>数据下标：队列行=队列值序号、变量行=变量序号、Modbus/PLC 行=地址序号（行值最后一段）。</summary>
	public int Index { get; set; }

	/// <summary>
	/// 变量行的第 5 段 <c>&lt;模块ID&gt;+&lt;变量名&gt;</c>（原厂 <c>GlobalVarItemIn.AnalyseGetMsg</c>
	/// 按此段区分全局（13000）与局部变量模块，SendDatasModuleControl.decompiled.cs:2044-2063）。
	/// 其他行为 null。
	/// </summary>
	public string VariableAddress { get; set; }

	/// <summary>行原始文本（用于无损回写与报错定位）。</summary>
	public string Raw { get; set; }
}

/// <summary>一次发送请求（只保留模块参数页与运行期可见的字段）。</summary>
public sealed class SendDatasRequest
{
	public SendDataSource Source { get; set; }

	/// <summary>数据队列模块管道地址（DataCenter，AlgorithmTab.xml:119-124；EnumerationDataCenter.Value）。</summary>
	public string DataCenter { get; set; }

	/// <summary>
	/// 通信设备管道地址：<c>&lt;节点ID&gt;+&lt;模块名&gt;#&lt;设备序号&gt;#&lt;设备类型&gt;</c>
	/// （EnumerationCommunication.GetPipeAddress，EnumerationCommunication.cs:297-314）。
	/// </summary>
	public string CommunicationModuleId { get; set; }

	/// <summary>设备序号（管道地址第 2 段）。</summary>
	public int DeviceId { get; set; }

	/// <summary>设备类型名（管道地址第 3 段：Serial / TCPClient / TCPServer / UDP / Modbus / PLC …）。</summary>
	public string DeviceType { get; set; }

	/// <summary>变量管理页选择值（GlobalVar）。</summary>
	public string GlobalVar { get; set; }

	/// <summary>Modbus 功能码（Algorithm.xml:19-22 默认 4＝0x10 写多寄存器，AlgorithmTab.xml:241-245）。</summary>
	public int FunctionCode { get; set; }

	/// <summary>16 进制发送（Algorithm.xml:23-26 默认 False）。</summary>
	public bool HexSend { get; set; }

	/// <summary>16 进制转 16 进制发送（Algorithm.xml:27-30 默认 False；参数页无控件，见报告）。</summary>
	public bool HexToHexSend { get; set; }

	public bool EndEnable { get; set; }

	public string EndInfo { get; set; }

	public bool SplitEnable { get; set; }

	public string SplitInfo { get; set; }

	public int VisionDeviceType { get; set; }

	public int SendEventId { get; set; }

	public string IoDeviceId { get; set; }

	public string IoSendData8 { get; set; }

	/// <summary>忽略错误数据：原厂在取值失败时只记日志继续（SendDatasModule.dll 0x1af8 分支）。</summary>
	public bool IgnoreErroneousData { get; set; }

	public IReadOnlyList<SendDataItem> QueueItems { get; set; }

	public IReadOnlyList<SendDataItem> GlobalVarItems { get; set; }

	public IReadOnlyList<SendDataItem> ModbusItems { get; set; }

	public IReadOnlyList<SendDataItem> PlcItems { get; set; }

	public IReadOnlyList<SendDataItem> BasicItems { get; set; }
}

/// <summary>一个待发送值（端口取到的原始文本 + 类型 + 字节）。</summary>
public sealed class SendFrameValue
{
	public SendValueType Type { get; set; }

	public string Text { get; set; }

	public byte[] Bytes { get; set; }
}

/// <summary>
/// 发送数据纯逻辑：参数解析、行解析、帧组装、十六进制解码与写键构造。
///
/// 证据：
///   · 参数默认值：modules/Communication/SendDatasModule/SendDatasModuleAlgorithm.xml:3-398；
///   · 参数页枚举/显隐：SendDatasModuleAlgorithmTab.xml:8-39（OutputType 0..4）、:228-247（FunctionCode）、
///     :652-679（HexSend）、:741-798（EndEnable/EndInfo）、:799-875（SplitEnable/SplitInfo）；
///   · 行格式：SendDatasModuleControl.decompiled.cs:4812-4836（QueueItemIn：Name#filter#added#index）、
///     :1993-2021（GlobalVarItemIn：再加一段 &lt;模块ID&gt;+&lt;变量名&gt;）、
///     :2742-2766（ModbusItemSend）、:3925-3949（PLCItemSend）、:795-830 附近（BasicItemSend）；
///   · 执行分支与写键：SendDatasModule.dll @0x18000bcf0（CMyAlgorithmManager::Process）
///     OutputType 0/1/2/3/4 分派；@0x180014de0（GenerateMsg_Basic，HexSend 决定 WriteString-/WriteBytes-）；
///     WriteBlend-/WriteInt-/WriteFloat- 见 @0x1800135c0 / @0x180014090；
///   · GetValueLen.cfg：SendDatasModule.dll 字符串 <c>GetValueLen.cfg</c>、<c> Queue:%d; Var:%d; Comm:%d; </c>
///     与解析格式 <c>%d:%d:%d;</c>（@0x18001c608-0x18001c6f8），文件内容 Queue:512; Var:256; Comm:5120;
///     即三类发送缓冲（队列值 / 变量值 / 通信帧）的字节上限。
/// </summary>
public static class SendDatasLogic
{
	/// <summary>通信设备基础（透传）类型名：与原生 <c>Process</c> 里设备类型码 1/2/4/8 的白名单一致。</summary>
	private static readonly string[] BasicDeviceTypes = { "Serial", "TCPClient", "TCPServer", "UDP" };

	/// <summary>通信帧文本上限（GetValueLen.cfg 的 <c>Comm:5120</c>，原厂 <c>nDataLen</c> 越界返回 0xE000001A）。</summary>
	public const int CommValueLengthLimit = 5120;

	/// <summary>变量值上限（GetValueLen.cfg 的 <c>Var:256</c>）。</summary>
	public const int VarValueLengthLimit = 256;

	/// <summary>队列值上限（GetValueLen.cfg 的 <c>Queue:512</c>）。</summary>
	public const int QueueValueLengthLimit = 512;

	public static SendDatasRequest ParseRequest(Func<string, string> getParam)
	{
		if (getParam == null)
		{
			throw new ArgumentNullException(nameof(getParam));
		}
		int outputType = ParseInt(getParam(SendDatasParam.OutputTypeKey), SendDatasParam.OutputTypeKey, 0, 4);
		string communication = getParam(SendDatasParam.CommunicationModuleIdKey);
		(int deviceId, string deviceType) = ParseCommunicationAddress(communication);
		return new SendDatasRequest
		{
			Source = (SendDataSource)outputType,
			DataCenter = getParam(SendDatasParam.DataCenterKey),
			CommunicationModuleId = communication,
			DeviceId = deviceId,
			DeviceType = deviceType,
			GlobalVar = getParam(SendDatasParam.GlobalVarKey),
			FunctionCode = ParseInt(getParam(SendDatasParam.FunctionCodeKey), SendDatasParam.FunctionCodeKey, 0, int.MaxValue),
			HexSend = ParseBool(getParam(SendDatasParam.HexSendKey), SendDatasParam.HexSendKey),
			HexToHexSend = ParseBool(getParam(SendDatasParam.HexToHexSendKey), SendDatasParam.HexToHexSendKey),
			EndEnable = ParseBool(getParam(SendDatasParam.EndEnableKey), SendDatasParam.EndEnableKey),
			EndInfo = getParam(SendDatasParam.EndInfoKey),
			SplitEnable = ParseBool(getParam(SendDatasParam.SplitEnableKey), SendDatasParam.SplitEnableKey),
			SplitInfo = getParam(SendDatasParam.SplitInfoKey),
			VisionDeviceType = ParseInt(getParam(SendDatasParam.VisionDeviceTypeKey), SendDatasParam.VisionDeviceTypeKey, 0, int.MaxValue),
			SendEventId = ParseInt(getParam(SendDatasParam.SendEventIdKey), SendDatasParam.SendEventIdKey, -1, int.MaxValue),
			IoDeviceId = getParam(SendDatasParam.IoDeviceIdKey),
			IoSendData8 = getParam(SendDatasParam.IoSendData8Key),
			IgnoreErroneousData = ParseBool(getParam(SendDatasParam.IgnoreErroneousDataEnableKey), SendDatasParam.IgnoreErroneousDataEnableKey),
			QueueItems = ParseQueueItems(getParam),
			GlobalVarItems = ParseGlobalVarItems(getParam),
			ModbusItems = ParseAddressItems(getParam, SendDatasParam.ModbusItemPrefix),
			PlcItems = ParseAddressItems(getParam, SendDatasParam.PlcItemPrefix),
			BasicItems = ParseBasicItems(getParam)
		};
	}

	/// <summary>
	/// 解析通信设备管道地址 <c>&lt;节点ID&gt;+&lt;模块名&gt;#&lt;设备序号&gt;#&lt;设备类型&gt;</c>
	/// （EnumerationCommunication.GetPipeAddress，EnumerationCommunication.cs:297-314；
	/// 原生同形格式串 <c>%s#%d#%s</c>，SendDatasModule.dll 字符串表 @0x18001bc18）。
	/// 只给裸序号时按设备序号解析、类型留空（兼容手改方案）。
	/// </summary>
	public static (int DeviceId, string DeviceType) ParseCommunicationAddress(string communication)
	{
		if (string.IsNullOrWhiteSpace(communication))
		{
			return (0, string.Empty);
		}
		string text = communication.Trim();
		string[] parts = text.Split('#');
		if (parts.Length == 1)
		{
			return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int single)
				? (single, string.Empty)
				: (0, string.Empty);
		}
		int deviceId = int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed)
			? parsed
			: 0;
		string deviceType = parts.Length >= 3 ? parts[2].Trim() : string.Empty;
		return (deviceId, deviceType);
	}

	/// <summary>设备类型是否走基础（透传）写通道：原生设备类型码 1/2/4/8（Serial/TCPClient/TCPServer/UDP）。</summary>
	public static bool IsBasicDevice(string deviceType)
	{
		if (string.IsNullOrWhiteSpace(deviceType))
		{
			return false;
		}
		foreach (string type in BasicDeviceTypes)
		{
			if (string.Equals(type, deviceType.Trim(), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 通信写键前缀：<c>WriteString-&lt;设备&gt;</c> / <c>WriteBytes-&lt;设备&gt;</c>
	/// （原生 <c>WriteString-</c> @0x18001c8f0 + <c>"%d"</c> 设备序号 @0x180009740；
	/// HexSend=True 分支改拼 <c>WriteBytes-</c>，@0x180014de0 末尾）。
	/// 平台内核再拼 <c>#&lt;地址&gt;</c>（SevCommManagerModule.SetString 走地址 -1）。
	/// </summary>
	public static string BuildCommunicationWriteKey(int deviceId, bool binary)
	{
		if (deviceId <= 0)
		{
			throw new InvalidOperationException($"发送数据：通信设备序号无效（{deviceId}），检查参数页通信设备选择");
		}
		return (binary ? "WriteBytes-" : "WriteString-") + deviceId.ToString(CultureInfo.InvariantCulture);
	}

	/// <summary>PLC/Modbus 寄存器写键：<c>WriteInt-/WriteFloat-&lt;设备&gt;</c>（@0x180014090 / @0x1800135c0）。</summary>
	public static string BuildRegisterWriteKey(int deviceId, bool isFloat)
	{
		if (deviceId <= 0)
		{
			throw new InvalidOperationException($"发送数据：通信设备序号无效（{deviceId}），检查参数页通信设备选择");
		}
		return (isFloat ? "WriteFloat-" : "WriteInt-") + deviceId.ToString(CultureInfo.InvariantCulture);
	}

	/// <summary>数据队列行（Data1..16）：<c>Name#SendData&lt;n&gt;#added#index</c>（Control:4812-4836）。</summary>
	public static IReadOnlyList<SendDataItem> ParseQueueItems(Func<string, string> getParam)
	{
		List<SendDataItem> items = new List<SendDataItem>();
		for (int i = 1; i <= SendDatasParam.MaxRowCount; i++)
		{
			string raw = GetParamOrEmpty(getParam, SendDatasParam.DataItemPrefix + i.ToString(CultureInfo.InvariantCulture));
			SendDataItem item = ParseItem(raw, SendDatasParam.DataItemPrefix + i, expectsVariableAddress: false);
			if (item != null)
			{
				items.Add(item);
			}
		}
		return items;
	}

	/// <summary>变量行（GlobalVar1..16）：<c>Name#filter#added#varIndex[#模块ID+变量名]</c>（Control:1993-2021）。</summary>
	public static IReadOnlyList<SendDataItem> ParseGlobalVarItems(Func<string, string> getParam)
	{
		List<SendDataItem> items = new List<SendDataItem>();
		for (int i = 1; i <= SendDatasParam.MaxRowCount; i++)
		{
			string raw = GetParamOrEmpty(getParam, SendDatasParam.GlobalVarItemPrefix + i.ToString(CultureInfo.InvariantCulture));
			SendDataItem item = ParseItem(raw, SendDatasParam.GlobalVarItemPrefix + i, expectsVariableAddress: true);
			if (item != null)
			{
				items.Add(item);
			}
		}
		return items;
	}

	/// <summary>Modbus/PLC 地址行：<c>Name#filter#added#address</c>（Control:2742-2766 / :3925-3949）。</summary>
	public static IReadOnlyList<SendDataItem> ParseAddressItems(Func<string, string> getParam, string prefix)
	{
		List<SendDataItem> items = new List<SendDataItem>();
		for (int i = 1; i <= SendDatasParam.MaxRowCount; i++)
		{
			string raw = GetParamOrEmpty(getParam, prefix + i.ToString(CultureInfo.InvariantCulture));
			SendDataItem item = ParseItem(raw, prefix + i, expectsVariableAddress: false);
			if (item != null)
			{
				items.Add(item);
			}
		}
		return items;
	}

	/// <summary>透传行：<c>Name#filter#added</c>（Control:795-830，原生格式串 <c>%s#SendData%d#%d</c>）。</summary>
	public static IReadOnlyList<SendDataItem> ParseBasicItems(Func<string, string> getParam)
	{
		List<SendDataItem> items = new List<SendDataItem>();
		for (int i = 1; i <= SendDatasParam.MaxRowCount; i++)
		{
			string raw = GetParamOrEmpty(getParam, SendDatasParam.BasicItemPrefix + i.ToString(CultureInfo.InvariantCulture));
			if (string.IsNullOrWhiteSpace(raw))
			{
				continue;
			}
			string[] parts = raw.Split('#');
			if (parts.Length < 3)
			{
				throw new InvalidOperationException(
					$"发送数据行 {SendDatasParam.BasicItemPrefix}{i} 格式不正确（需要 \"名称#对象#启用\"）：{raw}");
			}
			items.Add(new SendDataItem
			{
				Name = parts[0],
				Filter = parts[1],
				Added = parts[2].Trim() == "1",
				Index = 0,
				Raw = raw
			});
		}
		return items;
	}

	private static SendDataItem ParseItem(string raw, string defaultName, bool expectsVariableAddress)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return null;
		}
		string[] parts = raw.Split('#');
		int min = expectsVariableAddress ? 4 : 4;
		if (parts.Length < min)
		{
			throw new InvalidOperationException(
				$"发送数据行 {defaultName} 格式不正确（需要 \"名称#对象#启用#序号\"）：{raw}");
		}
		if (!int.TryParse(parts[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int index))
		{
			throw new InvalidOperationException($"发送数据行 {defaultName} 序号无法解析：{raw}");
		}
		return new SendDataItem
		{
			Name = string.IsNullOrEmpty(parts[0]) ? defaultName : parts[0],
			Filter = parts[1],
			Added = parts[2].Trim() == "1",
			Index = index,
			VariableAddress = expectsVariableAddress && parts.Length > 4 ? parts[4] : null,
			Raw = raw
		};
	}

	/// <summary>已启用行，按行序号升序（原厂按行节点的排序字段遍历，Process @0x18000bcf0）。</summary>
	public static IReadOnlyList<SendDataItem> AddedItems(IReadOnlyList<SendDataItem> items)
	{
		List<SendDataItem> added = new List<SendDataItem>();
		if (items == null)
		{
			return added;
		}
		foreach (SendDataItem item in items)
		{
			if (item != null && item.Added)
			{
				added.Add(item);
			}
		}
		added.Sort((left, right) => RowOrdinal(left.Name).CompareTo(RowOrdinal(right.Name)));
		return added;
	}

	/// <summary>行名尾部的数字（Data3 → 3），用于还原端口序号 SendData&lt;n&gt;。</summary>
	public static int RowOrdinal(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return int.MaxValue;
		}
		int start = name.Length;
		while (start > 0 && char.IsDigit(name[start - 1]))
		{
			start--;
		}
		return start < name.Length && int.TryParse(name.Substring(start), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
			? value
			: int.MaxValue;
	}

	/// <summary>
	/// 文本帧：各已启用行的值按 SplitInfo 连接（SplitEnable=true 时），末尾接 EndInfo（EndEnable=true 时）。
	/// 证据：GenerateMsg_Basic 非 16 进制分支（SendDatasModule.dll @0x180014de0，
	/// 分隔用 <c>param+0x1a66</c>、结束符用 <c>param+0x1a59</c>）。
	/// </summary>
	public static string BuildTextFrame(IReadOnlyList<string> values, bool splitEnable, string splitInfo, bool endEnable, string endInfo)
	{
		StringBuilder builder = new StringBuilder();
		if (values != null)
		{
			for (int i = 0; i < values.Count; i++)
			{
				if (i > 0 && splitEnable)
				{
					builder.Append(NormalizeSplitInfo(splitInfo));
				}
				builder.Append(values[i] ?? string.Empty);
			}
		}
		if (endEnable)
		{
			builder.Append(ResolveEndInfo(endInfo));
		}
		return builder.ToString();
	}

	/// <summary>
	/// 二进制帧：按每个值的类型组帧。字符串型按十六进制文本解码（原厂先去掉空格再转字节，
	/// 失败返回 0xE0000018 由调用方显式失败）；整型/浮点各 4 字节小端；字节型原样。
	/// 证据：GenerateMsg_Basic 的 iVar13 分支（@0x180014de0）。
	/// </summary>
	public static byte[] BuildBinaryFrame(IReadOnlyList<SendFrameValue> values, bool endEnable, string endInfo)
	{
		List<byte> buffer = new List<byte>();
		if (values != null)
		{
			foreach (SendFrameValue value in values)
			{
				if (value == null)
				{
					continue;
				}
				switch (value.Type)
				{
					case SendValueType.String:
						buffer.AddRange(HexTextToBytes(value.Text));
						break;
					case SendValueType.Int:
						int intValue = ParseIntValue(value);
						buffer.AddRange(BitConverter.GetBytes(intValue));
						break;
					case SendValueType.Float:
						float floatValue = ParseFloatValue(value);
						buffer.AddRange(BitConverter.GetBytes(floatValue));
						break;
					case SendValueType.Byte:
						if (value.Bytes != null)
						{
							buffer.AddRange(value.Bytes);
						}
						break;
					default:
						throw new InvalidOperationException(
							$"发送数据：值类型 {value.Type} 未取证，无法按 16 进制组帧（原厂类型码仅 1..4）");
				}
			}
		}
		if (endEnable)
		{
			buffer.AddRange(Encoding.ASCII.GetBytes(ResolveEndInfo(endInfo)));
		}
		return buffer.ToArray();
	}

	/// <summary>
	/// EndInfo 枚举值 → 结束符：1=\r、2=\n、3=\r\n（AlgorithmTab.xml:779-797），其他按空串。
	/// </summary>
	public static string ResolveEndInfo(string endInfo)
	{
		if (string.IsNullOrWhiteSpace(endInfo))
		{
			return string.Empty;
		}
		string text = endInfo.Trim();
		switch (text)
		{
			case "1":
				return "\r";
			case "2":
				return "\n";
			case "3":
				return "\r\n";
			default:
				return string.Empty;
		}
	}

	/// <summary>
	/// 分隔符：SplitInfo 下拉的 6 个值（, ; _ \r \n \r\n）在参数里以转义文本保存
	/// （AlgorithmTab.xml:837-874），这里把 <c>\r</c>/<c>\n</c>/<c>\r\n</c> 还原成控制字符。
	/// </summary>
	public static string NormalizeSplitInfo(string splitInfo)
	{
		if (string.IsNullOrEmpty(splitInfo))
		{
			return string.Empty;
		}
		switch (splitInfo)
		{
			case "\\r\\n":
				return "\r\n";
			case "\\r":
				return "\r";
			case "\\n":
				return "\n";
			default:
				return splitInfo;
		}
	}

	/// <summary>
	/// ASCII 十六进制文本 → 字节。允许空格（原厂 GenerateMsg_Basic 先剔除 0x20）与常见分隔符。
	/// 非十六进制字符或奇数位一律抛错（不静默丢字节）。
	/// </summary>
	public static byte[] HexTextToBytes(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return Array.Empty<byte>();
		}
		StringBuilder compact = new StringBuilder(text.Length);
		foreach (char current in text)
		{
			if (char.IsWhiteSpace(current) || current == ',' || current == ';' || current == ':')
			{
				continue;
			}
			if (!Uri.IsHexDigit(current))
			{
				throw new InvalidOperationException($"发送数据：16 进制发送开启，但输入含非十六进制字符 \"{current}\"：{text}");
			}
			compact.Append(current);
		}
		if (compact.Length == 0)
		{
			return Array.Empty<byte>();
		}
		if (compact.Length % 2 != 0)
		{
			throw new InvalidOperationException($"发送数据：16 进制发送开启，但输入长度为奇数（{compact.Length}）：{text}");
		}
		byte[] result = new byte[compact.Length / 2];
		for (int i = 0; i < result.Length; i++)
		{
			if (!byte.TryParse(compact.ToString(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result[i]))
			{
				throw new InvalidOperationException($"发送数据：16 进制发送开启，但输入解析失败：{text}");
			}
		}
		return result;
	}

	/// <summary>字节 → 空格分隔的大写十六进制（SendData 结果端口显示用）。</summary>
	public static string BytesToHexText(byte[] payload)
	{
		if (payload == null || payload.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder builder = new StringBuilder(payload.Length * 3);
		for (int i = 0; i < payload.Length; i++)
		{
			if (i > 0)
			{
				builder.Append(' ');
			}
			builder.Append(payload[i].ToString("X2", CultureInfo.InvariantCulture));
		}
		return builder.ToString();
	}

	/// <summary>通信帧长度校验（GetValueLen.cfg 的 Comm:5120；原厂越界返回 0xE000001A）。</summary>
	public static void EnsureCommLength(int length)
	{
		if (length > CommValueLengthLimit)
		{
			throw new InvalidOperationException(
				$"发送数据：帧长度 {length} 超过上限 {CommValueLengthLimit}（GetValueLen.cfg 的 Comm 值）");
		}
	}

	private static int ParseIntValue(SendFrameValue value)
	{
		if (value.Bytes != null && value.Bytes.Length == 4)
		{
			return BitConverter.ToInt32(value.Bytes, 0);
		}
		if (!string.IsNullOrWhiteSpace(value.Text)
			&& int.TryParse(value.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
		{
			return parsed;
		}
		throw new InvalidOperationException($"发送数据：整型值无法解析：{value.Text}");
	}

	private static float ParseFloatValue(SendFrameValue value)
	{
		if (value.Bytes != null && value.Bytes.Length == 4)
		{
			return BitConverter.ToSingle(value.Bytes, 0);
		}
		if (!string.IsNullOrWhiteSpace(value.Text)
			&& float.TryParse(value.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed))
		{
			return parsed;
		}
		throw new InvalidOperationException($"发送数据：浮点值无法解析：{value.Text}");
	}

	private static string GetParamOrEmpty(Func<string, string> getParam, string key)
	{
		try
		{
			return getParam(key);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static int ParseInt(string text, string key, int min, int max)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"发送数据缺少参数 {key}（检查 SendDatasModuleAlgorithm.xml 声明）");
		}
		if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException($"发送数据参数 {key} 取值无法解析：{text}");
		}
		if (value < min || value > max)
		{
			throw new InvalidOperationException($"发送数据参数 {key} 超出范围 [{min},{max}]：{value}");
		}
		return value;
	}

	private static bool ParseBool(string text, string key)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"发送数据缺少参数 {key}（检查 SendDatasModuleAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		if (bool.TryParse(trimmed, out bool value))
		{
			return value;
		}
		if (trimmed == "1")
		{
			return true;
		}
		if (trimmed == "0")
		{
			return false;
		}
		throw new InvalidOperationException($"发送数据参数 {key} 取值无法解析：{text}");
	}
}
