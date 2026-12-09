using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.Tool.ReadDatas;

/// <summary>读取数据来源（原厂 AlgorithmTab.xml:8-27 的 OutputType 枚举）。</summary>
public enum ReadDataSource
{
	DataQueue = 0,
	Communication = 1,
	GlobalVariable = 2
}

/// <summary>一次接收数据请求（只保留模块参数页可见的字段）。</summary>
public sealed class ReadDatasRequest
{
	public ReadDataSource Source { get; set; }

	public int DeviceId { get; set; }

	public string DataCenter { get; set; }

	public string GlobalVarId { get; set; }

	public string LocalVarId { get; set; }

	public int RowNum { get; set; }

	public bool HexReceive { get; set; }

	public string OutputFilter { get; set; }
}

/// <summary>参数页逐行过滤器解析结果（原厂 OutputFilter 的等价读取）。</summary>
public sealed class ReadFilterInfo
{
	public ReadDataSource Source { get; set; }

	public int DeviceId { get; set; }

	public int AddressIndex { get; set; } = -1;

	public int QueueModuleId { get; set; }

	public int QueueIndex { get; set; }

	public int GlobalVarIndex { get; set; }
}

/// <summary>
/// 接收数据纯逻辑：参数解析、读键构造、缓冲裁剪与十六进制文本解码。
///
/// 证据：
///   · 参数默认值：modules/Communication/ReadDatasModule/ReadDatasModuleAlgorithm.xml:3-30
///     （OutputType=0、DataCenter 空、RowNum=1、CommunicationModuleID 空、HexReceive=False）；
///   · 参数页范围/显隐：ReadDatasModuleAlgorithmTab.xml:8-104、138-255；
///   · 原生读键：ReadDatasModule.dll 字符串表 <c>ReadData-%d#</c> 与 <c>ReadData-%d</c>，
///     以及 <c>DataQueue-</c>；读取入口为平台 dataqueue 通道
///     （SevCommManagerModule.GetReadData → GetBinaryDataForDataqueue，证据见
///     framework/SunEyeVision.XmlParser/Apps.XmlParser.GlobalModules/SevCommManagerModule.cs:121-129；
///     原厂原生等价入口 IMVS_PF_GetBinaryData + "ReadData-%d#%d"，见 .testdata/rea/bodies-reference/Functions/Chunk0091.cs:514）；
///   · 逐行过滤器：ReadDatasModuleControl.decompiled.cs:1234-1293（OutputFilter 格式
///     <c>&lt;type&gt;:&lt;FilterInfor&gt;:&lt;设备/队列值&gt;:&lt;设备类型/图像号&gt;</c>）；
///     类型 0=DataQueue、1=Communication、11+addr=PLC、27+addr=Modbus、2=GlobalVariable。
/// </summary>
public static class ReadDatasLogic
{
	/// <summary>每行申请的最大接收字节数；RowNum 为原厂 [1,256] 行数（AlgorithmTab.xml:85-95）。</summary>
	public const int BytesPerRow = 1024;

	public static ReadDatasRequest ParseRequest(Func<string, string> getParam)
	{
		if (getParam == null)
		{
			throw new ArgumentNullException(nameof(getParam));
		}
		int outputType = ParseInt(getParam(ReadDatasParam.OutputTypeKey), ReadDatasParam.OutputTypeKey, 0, 2);
		ReadDataSource source = (ReadDataSource)outputType;
		int rowNum = ParseInt(getParam(ReadDatasParam.RowNumKey), ReadDatasParam.RowNumKey, 1, 256);
		string deviceText = getParam(ReadDatasParam.CommunicationModuleIdKey);
		int deviceId = 0;
		if (source == ReadDataSource.Communication)
		{
			deviceId = ParseCommunicationAddress(deviceText);
			if (deviceId <= 0)
			{
				throw new InvalidOperationException(
					$"接收数据缺少有效的通信设备（参数 {ReadDatasParam.CommunicationModuleIdKey} 取值：{deviceText}）");
			}
		}
		return new ReadDatasRequest
		{
			Source = source,
			DeviceId = deviceId,
			DataCenter = getParam(ReadDatasParam.DataCenterKey),
			GlobalVarId = getParam(ReadDatasParam.GlobalVarIdKey),
			LocalVarId = getParam(ReadDatasParam.LocalVarIdKey),
			RowNum = rowNum,
			HexReceive = ParseBool(getParam(ReadDatasParam.HexReceiveKey), ReadDatasParam.HexReceiveKey),
			OutputFilter = getParam(ReadDatasParam.OutputFilterKey)
		};
	}

	/// <summary>
	/// 通信设备的接收队列键。原厂字符串表同时存在 <c>ReadData-%d#</c> 与 <c>ReadData-%d</c>，
	/// 先带地址占位（-1 表示设备接收队列），失败再退回不带地址的形式。
	/// </summary>
	public static IReadOnlyList<string> BuildCommunicationKeys(int deviceId)
	{
		if (deviceId <= 0)
		{
			throw new InvalidOperationException($"通信设备 ID 无效：{deviceId}");
		}
		return new[]
		{
			"ReadData-" + deviceId.ToString(CultureInfo.InvariantCulture) + "#-1",
			"ReadData-" + deviceId.ToString(CultureInfo.InvariantCulture)
		};
	}

	/// <summary>
	/// 解析参数页逐行写入的 OutputFilter。无过滤器（未配置行）返回 null。
	/// 格式证据：ReadDatasModuleControl.decompiled.cs:1234-1293、SetValue_Communication/SetValue_QueueCenter。
	/// </summary>
	public static ReadFilterInfo ParseOutputFilter(string outputFilter, string dataCenter)
	{
		if (string.IsNullOrWhiteSpace(outputFilter))
		{
			return null;
		}
		string[] parts = outputFilter.Split(':');
		if (parts.Length < 3)
		{
			throw new InvalidOperationException($"接收数据 OutputFilter 格式不正确：{outputFilter}");
		}
		string codeText = parts[0].Trim();
		int plus = codeText.IndexOf('+');
		string baseCodeText = plus >= 0 ? codeText.Substring(0, plus) : codeText;
		if (!int.TryParse(baseCodeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int baseCode))
		{
			throw new InvalidOperationException($"接收数据 OutputFilter 类型码无法解析：{outputFilter}");
		}
		ReadFilterInfo info = new ReadFilterInfo
		{
			AddressIndex = plus >= 0 && int.TryParse(codeText.Substring(plus + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int addressIndex)
				? addressIndex
				: -1
		};
		switch (baseCode)
		{
			case 0:
				info.Source = ReadDataSource.DataQueue;
				info.QueueModuleId = ParseModuleId(dataCenter);
				info.QueueIndex = ParseTailInt(parts[2], outputFilter);
				break;
			case 1:
			case 11:
			case 27:
				info.Source = ReadDataSource.Communication;
				info.DeviceId = ParseHeadInt(parts[2], outputFilter);
				break;
			case 2:
				info.Source = ReadDataSource.GlobalVariable;
				info.GlobalVarIndex = ParseHeadInt(parts[2], outputFilter);
				break;
			default:
				throw new InvalidOperationException($"接收数据 OutputFilter 类型码 {baseCode} 未取证：{outputFilter}");
		}
		return info;
	}

	/// <summary>
	/// 解析参数页写入的通信设备管道地址
	/// <c>&lt;节点ID&gt;+&lt;模块名&gt;#&lt;设备序号&gt;#&lt;设备类型&gt;</c>
	/// （EnumerationCommunication.GetPipeAddress，EnumerationCommunication.cs:297-314；
	/// 原生同形格式串 <c>%s#%d#%s</c>）。只给裸序号时按设备序号解析。
	/// 旧实现按纯整数解析，真实方案里参数页写的是管道地址，会导致 OutputType=1 直接抛
	/// 「取值无法解析」——本方法修正该口径（与发送模块 SendDatasLogic.ParseCommunicationAddress 同语义）。
	/// </summary>
	public static int ParseCommunicationAddress(string communication)
	{
		if (string.IsNullOrWhiteSpace(communication))
		{
			return 0;
		}
		string text = communication.Trim();
		string[] parts = text.Split('#');
		if (parts.Length == 1)
		{
			return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int single) ? single : 0;
		}
		return int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int deviceId)
			? deviceId
			: 0;
	}

	private static int ParseModuleId(string dataCenter)
	{
		if (string.IsNullOrWhiteSpace(dataCenter))
		{
			return 0;
		}
		int plus = dataCenter.IndexOf('+');
		string text = plus >= 0 ? dataCenter.Substring(0, plus) : dataCenter;
		return int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : 0;
	}

	private static int ParseHeadInt(string text, string source)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"接收数据 OutputFilter 缺少设备/变量值：{source}");
		}
		int hash = text.IndexOf('#');
		string head = hash >= 0 ? text.Substring(0, hash) : text;
		if (!int.TryParse(head.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException($"接收数据 OutputFilter 设备/变量值无法解析：{source}");
		}
		return value;
	}

	private static int ParseTailInt(string text, string source)
	{
		if (!int.TryParse((text ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException($"接收数据 OutputFilter 队列索引无法解析：{source}");
		}
		return value;
	}

	/// <summary>数据队列读取键（原生字符串表 <c>DataQueue-</c>）。</summary>
	public static string BuildDataQueueKey(int queueIndex)
	{
		if (queueIndex < 1)
		{
			throw new InvalidOperationException($"数据队列索引无效：{queueIndex}");
		}
		return "DataQueue-" + queueIndex.ToString(CultureInfo.InvariantCulture);
	}

	/// <summary>按 RowNum 计算一次接收申请容量（1..256 行，每行 1024 字节）。</summary>
	public static int BuildReceiveSize(int rowNum)
	{
		if (rowNum < 1 || rowNum > 256)
		{
			throw new InvalidOperationException($"接收行数超出范围 [1,256]：{rowNum}");
		}
		return rowNum * BytesPerRow;
	}

	/// <summary>
	/// 裁掉平台定长缓冲尾部的未填充 0 字节。原厂 ResultHex 的实际长度由
	/// <c>IMVS_GET_BINARY_DATA_INFO.nBinaryLength</c> 带回；本仓
	/// <c>ModuleManager.GetBinaryDataForDataqueue</c> 只返回定长数组，故按尾部 0 裁剪并在报告中登记差异。
	/// </summary>
	public static byte[] TrimPayload(byte[] payload)
	{
		if (payload == null || payload.Length == 0)
		{
			return Array.Empty<byte>();
		}
		int length = payload.Length;
		while (length > 0 && payload[length - 1] == 0)
		{
			length--;
		}
		if (length == payload.Length)
		{
			return payload;
		}
		byte[] trimmed = new byte[length];
		Array.Copy(payload, trimmed, length);
		return trimmed;
	}

	/// <summary>
	/// HexReceive=True 时把 ASCII 十六进制文本解成字节；False 时原样返回。
	/// 支持空格、制表、换行、逗号、分号、冒号、连字符与 0x 前缀。
	/// 文本不是合法十六进制时抛 InvalidOperationException（不静默返回原文）。
	/// </summary>
	public static byte[] NormalizePayload(byte[] payload, bool hexReceive)
	{
		byte[] trimmed = TrimPayload(payload);
		if (!hexReceive)
		{
			return trimmed;
		}
		if (trimmed.Length == 0)
		{
			return trimmed;
		}
		string text = Encoding.ASCII.GetString(trimmed);
		string compact = CompactHex(text);
		if (compact.Length == 0 || compact.Length % 2 != 0)
		{
			throw new InvalidOperationException($"HexReceive=True，但接收数据不是合法十六进制文本（去分隔符后长度 {compact.Length}）：{text}");
		}
		byte[] result = new byte[compact.Length / 2];
		for (int i = 0; i < result.Length; i++)
		{
			string pair = compact.Substring(i * 2, 2);
			if (!byte.TryParse(pair, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result[i]))
			{
				throw new InvalidOperationException($"HexReceive=True，但接收数据含非十六进制字符：{text}");
			}
		}
		return result;
	}

	private static string CompactHex(string text)
	{
		StringBuilder builder = new StringBuilder(text.Length);
		for (int i = 0; i < text.Length; i++)
		{
			char current = text[i];
			if (char.IsWhiteSpace(current) || current == ',' || current == ';' || current == ':' || current == '-')
			{
				continue;
			}
			if (current == '0' && i + 1 < text.Length && (text[i + 1] == 'x' || text[i + 1] == 'X'))
			{
				i++;
				continue;
			}
			if (!Uri.IsHexDigit(current))
			{
				throw new InvalidOperationException($"HexReceive=True，但接收数据含非十六进制字符 \"{current}\"：{text}");
			}
			builder.Append(current);
		}
		return builder.ToString();
	}

	private static int ParseInt(string text, string key, int min, int max)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"接收数据缺少参数 {key}（检查 ReadDatasModuleAlgorithm.xml 声明）");
		}
		if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException($"接收数据参数 {key} 取值无法解析：{text}");
		}
		if (value < min || value > max)
		{
			throw new InvalidOperationException($"接收数据参数 {key} 超出范围 [{min},{max}]：{value}");
		}
		return value;
	}

	private static bool ParseBool(string text, string key)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"接收数据缺少参数 {key}（检查 ReadDatasModuleAlgorithm.xml 声明）");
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
		throw new InvalidOperationException($"接收数据参数 {key} 取值无法解析：{text}");
	}
}
