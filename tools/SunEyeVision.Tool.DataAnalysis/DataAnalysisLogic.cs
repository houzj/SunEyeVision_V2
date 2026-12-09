using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Python.Runtime;
using SunEyeVision.Tool.DataScripting;

namespace SunEyeVision.Tool.DataAnalysis;

/// <summary>解析方式（原厂 AlgorithmTab.xml:17-30 的 AnalysisType 枚举）。</summary>
internal enum DataAnalysisMode
{
	Text = 0,
	Script = 1,
	Byte = 2
}

/// <summary>动态输出参数类型（原厂 Analy_BYTES_RULE.eParamType / OutputField 的 int/float/string）。</summary>
internal enum DataValueType
{
	Int = 0,
	Float = 1,
	String = 2
}

/// <summary>一条动态输出声明（原厂 OutputField 行：名称 \n 类型 \r）。</summary>
internal sealed class DataAnalysisOutput
{
	internal DataAnalysisOutput(string name, DataValueType type)
	{
		Name = name;
		Type = type;
	}

	internal string Name { get; }

	internal DataValueType Type { get; }

	internal string TypeName => DataAnalysisLogic.GetTypeName(Type);
}

/// <summary>一条字节解析规则（原厂 Control 的 Analy_BYTES_RULE，DataAnalysisModuleControl.decompiled.cs:636-651）。</summary>
internal sealed class DataByteRule
{
	internal string Name { get; set; }

	internal DataValueType Type { get; set; }

	internal int Start { get; set; }

	internal int End { get; set; }

	internal int Order { get; set; }
}

/// <summary>一次解析请求。</summary>
internal sealed class DataAnalysisRequest
{
	internal DataAnalysisMode Mode { get; set; }

	internal string Separator { get; set; }

	internal string ScriptPath { get; set; }

	internal bool AsciiToHex { get; set; }

	internal string OutputField { get; set; }

	internal byte[] BytesData { get; set; }
}

/// <summary>脚本声明与返回值（getOutputParam + handleMessage 的结果）。</summary>
internal sealed class DataAnalysisScriptResult
{
	internal List<DataAnalysisOutput> Declared { get; } = new List<DataAnalysisOutput>();

	internal Dictionary<string, object> Values { get; } = new Dictionary<string, object>(StringComparer.Ordinal);
}

/// <summary>
/// 数据分析纯逻辑：参数解析、OutputField / BytesData 声明解析、文本拆分、字节规则与十六进制处理。
///
/// 证据：
///   · 参数键：DataAnalysisModule.dll 字符串表 <c>AnalysisType</c>(0x18cb8)、<c>Separator</c>(0x18cc8)、
///     <c>OutputField</c>(0x18cd8)、<c>PyScriptPath</c>(0x18cf0)、<c>AsciiToHex</c>(0x18d00)、
///     <c>BytesData</c>(0x18d10)；
///   · 端口：modules/Communication/DataAnalysisModule/DataAnalysisModule.xml:26-36（输入 Analysis/string，
///     输出 ModuRunTime/float、ModuStatus/int；动态 Output 由 OutputField/BytesData 建立）；
///   · OutputField 格式：DataAnalysisModuleControl.decompiled.cs:418-435（名称 \n 类型 \r 逐条拼接）；
///   · BytesData 结构：同文件 636-663（chName[32] / eParamType / nStartIndex / nEndIndex / eOrderType / byReserve[64]）；
///   · 字节序枚举：同文件 628-635（ABCD=1、BADC=2、DCBA=3、CDAB=4）；
///   · 字节切片/字节序/大端解释的既有同构实现：gateway/.../SevRecvEventProcessor.cs:298-529
///     （同一组 GW_ORDER_TYPE 与同样的 32 字节名称 + start/end 规则结构，已有原厂取证注释）。
/// </summary>
internal static class DataAnalysisLogic
{
	internal const string ParamAnalysisType = "AnalysisType";
	internal const string ParamSeparator = "Separator";
	internal const string ParamScriptPath = "PyScriptPath";
	internal const string ParamAsciiToHex = "AsciiToHex";
	internal const string ParamOutputField = "OutputField";
	internal const string ParamBytesData = "BytesData";

	/// <summary>原厂动态输出名长度上限（Receive.py 注释：不超过 32 个字符）。</summary>
	internal const int MaxOutputNameLength = 32;

	internal static string GetTypeName(DataValueType type)
	{
		switch (type)
		{
			case DataValueType.Int:
				return "int";
			case DataValueType.Float:
				return "float";
			case DataValueType.String:
				return "string";
			default:
				throw new InvalidOperationException("未知动态输出类型：" + (int)type);
		}
	}

	internal static DataValueType ParseValueType(string text, string source)
	{
		switch ((text ?? string.Empty).Trim().ToLowerInvariant())
		{
			case "int":
				return DataValueType.Int;
			case "float":
				return DataValueType.Float;
			case "string":
				return DataValueType.String;
			default:
				throw new InvalidOperationException("动态输出类型只支持 int/float/string，实际为 \"" + text + "\"（" + source + "）");
		}
	}

	internal static DataAnalysisRequest ParseRequest(Func<string, string> getParam, Func<string, byte[]> getBinary)
	{
		if (getParam == null)
		{
			throw new ArgumentNullException(nameof(getParam));
		}
		string modeText = getParam(ParamAnalysisType);
		if (string.IsNullOrWhiteSpace(modeText))
		{
			throw new InvalidOperationException("数据分析缺少参数 AnalysisType（检查 DataAnalysisModuleAlgorithm.xml 声明）");
		}
		if (!int.TryParse(modeText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int modeValue)
			|| modeValue < 0 || modeValue > 2)
		{
			throw new InvalidOperationException("数据分析参数 AnalysisType 超出范围 [0,2]：" + modeText);
		}
		byte[] bytes = null;
		if (getBinary != null)
		{
			try
			{
				bytes = getBinary(ParamBytesData);
			}
			catch (Exception)
			{
				bytes = null;
			}
		}
		return new DataAnalysisRequest
		{
			Mode = (DataAnalysisMode)modeValue,
			Separator = DecodeSeparator(getParam(ParamSeparator)),
			ScriptPath = getParam(ParamScriptPath),
			AsciiToHex = ParseBool(getParam(ParamAsciiToHex), ParamAsciiToHex),
			OutputField = getParam(ParamOutputField),
			BytesData = bytes
		};
	}

	/// <summary>原厂分隔符下拉项在 XML 里写作 <c>\r</c>/<c>\n</c>/<c>\r\n</c>，运行时需还原成控制字符。</summary>
	internal static string DecodeSeparator(string separator)
	{
		if (separator == null)
		{
			return string.Empty;
		}
		switch (separator)
		{
			case "\\r\\n":
				return "\r\n";
			case "\\r":
				return "\r";
			case "\\n":
				return "\n";
			case "\\t":
				return "\t";
			default:
				return separator;
		}
	}

	/// <summary>
	/// 解析 OutputField：每条 = 名称 \n 类型 \r（Control 的 SetParamUnit）。
	/// 空条目跳过；缺名称/类型、重复名称、未知类型都显式报错。
	/// </summary>
	internal static List<DataAnalysisOutput> ParseOutputField(string outputField)
	{
		List<DataAnalysisOutput> result = new List<DataAnalysisOutput>();
		if (string.IsNullOrEmpty(outputField))
		{
			return result;
		}
		HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
		int cursor = 0;
		while (cursor < outputField.Length)
		{
			int end = outputField.IndexOf('\r', cursor);
			string entry = end < 0 ? outputField.Substring(cursor) : outputField.Substring(cursor, end - cursor);
			cursor = end < 0 ? outputField.Length : end + 1;
			// 容忍 CRLF 行尾：Control 写的是 "\r"，手工编辑的文件可能是 "\r\n"。
			if (entry.StartsWith("\n", StringComparison.Ordinal))
			{
				entry = entry.Substring(1);
			}
			if (entry.Length == 0)
			{
				continue;
			}
			int newline = entry.IndexOf('\n');
			if (newline <= 0 || newline + 1 >= entry.Length)
			{
				throw new InvalidOperationException("输出参数声明格式不正确（需要 名称\\n类型\\r）：" + entry);
			}
			string name = entry.Substring(0, newline).Trim();
			string typeText = entry.Substring(newline + 1).Trim();
			ValidateOutputName(name, "OutputField");
			if (!names.Add(name))
			{
				throw new InvalidOperationException("输出参数存在同名：" + name);
			}
			result.Add(new DataAnalysisOutput(name, ParseValueType(typeText, "OutputField")));
		}
		return result;
	}

	/// <summary>按原厂格式回写输出声明（名称 \n 类型 \r）。</summary>
	internal static string FormatOutputField(IEnumerable<DataAnalysisOutput> outputs)
	{
		StringBuilder builder = new StringBuilder();
		foreach (DataAnalysisOutput output in outputs)
		{
			builder.Append(output.Name);
			builder.Append('\n');
			builder.Append(output.TypeName);
			builder.Append('\r');
		}
		return builder.ToString();
	}

	internal static void ValidateOutputName(string name, string source)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new InvalidOperationException("动态输出参数名称为空（" + source + "）");
		}
		if (name.Length > MaxOutputNameLength)
		{
			throw new InvalidOperationException(
				"动态输出参数名超过 " + MaxOutputNameLength + " 个字符：" + name + "（" + source + "）");
		}
	}

	/// <summary>把输入端口值归一为「文本 + 字节」：字节端口原样，字符串端口按 UTF-8 取字节。</summary>
	internal static void NormalizeInput(object value, out string text, out byte[] bytes)
	{
		if (value == null)
		{
			text = string.Empty;
			bytes = Array.Empty<byte>();
			return;
		}
		if (value is byte[] raw)
		{
			bytes = raw;
			text = Encoding.UTF8.GetString(raw);
			return;
		}
		if (value is string stringValue)
		{
			text = stringValue;
			bytes = Encoding.UTF8.GetBytes(stringValue);
			return;
		}
		text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
		bytes = Encoding.UTF8.GetBytes(text);
	}

	/// <summary>原厂脚本收到的是十六进制文本（Receive.py:36 <c>bytearray.fromhex(info)</c>），此处按小写十六进制生成。</summary>
	internal static string ToHex(byte[] bytes)
	{
		if (bytes == null || bytes.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder builder = new StringBuilder(bytes.Length * 2);
		for (int i = 0; i < bytes.Length; i++)
		{
			builder.Append(bytes[i].ToString("x2", CultureInfo.InvariantCulture));
		}
		return builder.ToString();
	}

	/// <summary>
	/// 文本解析：按 Separator 拆分输入文本，按 OutputField 声明顺序逐项转换。
	/// 拆分项数与声明项数不一致、或单项无法转成声明类型时显式失败（不静默补 0）。
	/// </summary>
	internal static Dictionary<string, object> ParseText(string text, string separator, IReadOnlyList<DataAnalysisOutput> outputs)
	{
		if (outputs == null || outputs.Count == 0)
		{
			throw new InvalidOperationException("文本解析未声明任何输出参数（参数 OutputField 为空）");
		}
		if (string.IsNullOrEmpty(separator))
		{
			throw new InvalidOperationException("文本解析的分隔符为空（参数 Separator）");
		}
		string[] tokens = (text ?? string.Empty).Split(new[] { separator }, StringSplitOptions.None);
		if (tokens.Length != outputs.Count)
		{
			throw new InvalidOperationException(
				"文本解析得到 " + tokens.Length + " 项，与声明的 " + outputs.Count + " 个输出参数不一致");
		}
		Dictionary<string, object> values = new Dictionary<string, object>(StringComparer.Ordinal);
		for (int i = 0; i < outputs.Count; i++)
		{
			values[outputs[i].Name] = ConvertToken(tokens[i], outputs[i]);
		}
		return values;
	}

	internal static object ConvertToken(string token, DataAnalysisOutput output)
	{
		string text = token ?? string.Empty;
		switch (output.Type)
		{
			case DataValueType.Int:
				if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue))
				{
					throw new InvalidOperationException("文本项 \"" + text + "\" 无法转为 int（输出 " + output.Name + "）");
				}
				return intValue;
			case DataValueType.Float:
				if (!float.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue))
				{
					throw new InvalidOperationException("文本项 \"" + text + "\" 无法转为 float（输出 " + output.Name + "）");
				}
				return floatValue;
			case DataValueType.String:
				return text;
			default:
				throw new InvalidOperationException("输出 " + output.Name + " 的类型无效：" + (int)output.Type);
		}
	}

	/// <summary>
	/// 解析 BytesData（Analy_BYTES_RULE 数组）。结构按 Control 的托管定义：
	/// chName[32] + eParamType(4) + nStartIndex(4) + nEndIndex(4) + eOrderType(4) + byReserve[64] = 112 字节。
	/// 末尾全 0 记录视为填充，跳过；其余字段越界显式报错。
	/// </summary>
	internal static List<DataByteRule> ParseByteRules(byte[] payload)
	{
		List<DataByteRule> result = new List<DataByteRule>();
		if (payload == null || payload.Length == 0)
		{
			return result;
		}
		int recordSize = Marshal.SizeOf(typeof(AnalysisByteRuleNative));
		if (recordSize <= 0)
		{
			throw new InvalidOperationException("字节规则结构大小无效：" + recordSize);
		}
		int count = payload.Length / recordSize;
		for (int i = 0; i < count; i++)
		{
			int offset = i * recordSize;
			byte[] nameBytes = new byte[32];
			Array.Copy(payload, offset, nameBytes, 0, nameBytes.Length);
			string name = ReadFixedUtf8(nameBytes);
			if (string.IsNullOrEmpty(name))
			{
				continue;
			}
			int paramType = BitConverter.ToInt32(payload, offset + 32);
			int start = BitConverter.ToInt32(payload, offset + 36);
			int end = BitConverter.ToInt32(payload, offset + 40);
			int order = BitConverter.ToInt32(payload, offset + 44);
			ValidateOutputName(name, "BytesData");
			if (paramType < 0 || paramType > 2)
			{
				throw new InvalidOperationException("字节规则 \"" + name + "\" 的类型枚举无效：" + paramType);
			}
			if (order < 1 || order > 4)
			{
				throw new InvalidOperationException("字节规则 \"" + name + "\" 的字节序枚举无效：" + order);
			}
			result.Add(new DataByteRule
			{
				Name = name,
				Type = (DataValueType)paramType,
				Start = start,
				End = end,
				Order = order
			});
		}
		return result;
	}

	/// <summary>
	/// 字节解析：AsciiToHex=True 时先把 ASCII 十六进制文本转成字节；随后按规则切片、按字节序重排、
	/// 以 ABCD（高字节在前）解释 int/float，string 按 UTF-8 取到 NUL 为止。
	/// 语义与网关接收字节事件同构（SevRecvEventProcessor.cs:298-529）。
	/// </summary>
	internal static Dictionary<string, object> ParseBytes(byte[] payload, bool asciiToHex, IReadOnlyList<DataByteRule> rules)
	{
		if (rules == null || rules.Count == 0)
		{
			throw new InvalidOperationException("字节解析未声明任何输出参数（参数 BytesData 为空）");
		}
		byte[] data = payload ?? Array.Empty<byte>();
		if (asciiToHex)
		{
			data = ParseHexText(Encoding.UTF8.GetString(data));
		}
		Dictionary<string, object> values = new Dictionary<string, object>(StringComparer.Ordinal);
		foreach (DataByteRule rule in rules)
		{
			if (rule.Start < 0 || rule.Start > rule.End || rule.End > data.Length - 1)
			{
				throw new InvalidOperationException(
					"字节规则 \"" + rule.Name + "\" 的区间 [" + rule.Start + "," + rule.End + "] 超出数据长度 " + data.Length);
			}
			byte[] segment = new byte[rule.End - rule.Start + 1];
			Array.Copy(data, rule.Start, segment, 0, segment.Length);
			segment = ApplyByteOrder(segment, rule.Order);
			values[rule.Name] = ConvertByteSegment(segment, rule);
		}
		return values;
	}

	private static object ConvertByteSegment(byte[] segment, DataByteRule rule)
	{
		switch (rule.Type)
		{
			case DataValueType.Int:
				if (segment.Length >= 4)
				{
					return (segment[0] << 24) | (segment[1] << 16) | (segment[2] << 8) | segment[3];
				}
				if (segment.Length == 2)
				{
					return (segment[0] << 8) | segment[1];
				}
				if (segment.Length == 1)
				{
					return (int)segment[0];
				}
				throw new InvalidOperationException("字节规则 \"" + rule.Name + "\" 的字节数不足，无法按 int 解析");
			case DataValueType.Float:
				if (segment.Length < 4)
				{
					throw new InvalidOperationException("字节规则 \"" + rule.Name + "\" 的字节数不足，无法按 float 解析");
				}
				byte[] bigEndian = { segment[0], segment[1], segment[2], segment[3] };
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(bigEndian);
				}
				return BitConverter.ToSingle(bigEndian, 0);
			case DataValueType.String:
				return Encoding.UTF8.GetString(segment).TrimEnd('\0');
			default:
				throw new InvalidOperationException("字节规则 \"" + rule.Name + "\" 的类型无效：" + (int)rule.Type);
		}
	}

	/// <summary>字节序枚举（ABCD=1/BADC=2/DCBA=3/CDAB=4），与网关接收字节事件同语义：按 2 字节一字处理。</summary>
	internal static byte[] ApplyByteOrder(byte[] segment, int order)
	{
		switch (order)
		{
			case 2:
			{
				byte[] result = (byte[])segment.Clone();
				for (int i = 0; i + 1 < result.Length; i += 2)
				{
					(result[i], result[i + 1]) = (result[i + 1], result[i]);
				}
				return result;
			}
			case 3:
			{
				byte[] result = (byte[])segment.Clone();
				Array.Reverse(result);
				return result;
			}
			case 4:
			{
				int words = segment.Length / 2;
				byte[] result = (byte[])segment.Clone();
				for (int i = 0; i < words; i++)
				{
					int source = (words - 1 - i) * 2;
					result[i * 2] = segment[source];
					result[i * 2 + 1] = segment[source + 1];
				}
				return result;
			}
			case 1:
				return segment;
			default:
				throw new InvalidOperationException("未知字节序枚举：" + order);
		}
	}

	/// <summary>ASCII 十六进制转字节：允许空白、'-'、','；其它字符、奇数长度显式报错。</summary>
	internal static byte[] ParseHexText(string text)
	{
		StringBuilder digits = new StringBuilder(text == null ? 0 : text.Length);
		foreach (char c in text ?? string.Empty)
		{
			if (Uri.IsHexDigit(c))
			{
				digits.Append(c);
			}
			else if (char.IsWhiteSpace(c) || c == '-' || c == ',')
			{
				continue;
			}
			else
			{
				throw new InvalidOperationException("ASCII 转十六进制失败：出现非法字符 '" + c + "'");
			}
		}
		if (digits.Length == 0 || digits.Length % 2 != 0)
		{
			throw new InvalidOperationException("ASCII 转十六进制失败：有效字符数 " + digits.Length + " 不是正偶数");
		}
		byte[] bytes = new byte[digits.Length / 2];
		for (int i = 0; i < bytes.Length; i++)
		{
			bytes[i] = byte.Parse(digits.ToString(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
		}
		return bytes;
	}

	private static string ReadFixedUtf8(byte[] buffer)
	{
		if (buffer == null)
		{
			return string.Empty;
		}
		int length = Array.IndexOf(buffer, (byte)0);
		if (length < 0)
		{
			length = buffer.Length;
		}
		return Encoding.UTF8.GetString(buffer, 0, length).Trim();
	}

	private static bool ParseBool(string text, string key)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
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
		throw new InvalidOperationException("数据分析参数 " + key + " 取值无法解析：" + text);
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct AnalysisByteRuleNative
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public byte[] chName;

		public int eParamType;

		public int nStartIndex;

		public int nEndIndex;

		public int eOrderType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}
}

/// <summary>
/// 脚本解析执行：逐项对照原厂 DataAnalysisModule.dll 的 <c>CMyAlgorithmManager::ProcessScript</c>：
///   1) 脚本装载后取 <c>getOutputParam</c>（字符串表 0x18e40），返回 名称→类型 字典，类型只接受 int/float/string；
///   2) 把输入文本（十六进制字符串）直接交给 <c>handleMessage(info)</c>（字符串表 0x18b48；
///      Receive.py:24-41 内 <c>bytearray.fromhex(info)</c>）；
///   3) 返回字典按名称映射到声明过的输出；返回未声明的名称、值类型与声明不符都显式失败。
/// 原厂 C API 证据：DataAnalysisModule.dll 导入 PyDict_Keys / PyDict_GetItem / PyLong_AsLong /
/// PyFloat_AsDouble / PyUnicode_AsUTF8 / PyObject_CallObject（REA inspect_pe_imports）。
/// </summary>
internal static class DataAnalysisScriptRunner
{
	internal static DataAnalysisScriptResult Run(string scriptPath, string moduleDirectory, string hexText)
	{
		return PythonDataScriptHost.Execute(scriptPath, moduleDirectory, scope =>
		{
			DataAnalysisScriptResult result = new DataAnalysisScriptResult();
			using (PyObject declare = PythonDataScriptHost.RequireFunction(scope, "getOutputParam", scriptPath))
			using (PyObject declaredObject = declare.Invoke())
			{
				ReadDeclared(declaredObject, result.Declared);
			}

			using (PyObject handle = PythonDataScriptHost.RequireFunction(scope, "handleMessage", scriptPath))
			using (PyObject argument = (hexText ?? string.Empty).ToPython())
			using (PyObject returned = handle.Invoke(argument))
			{
				ReadValues(returned, result);
			}
			return result;
		});
	}

	private static void ReadDeclared(PyObject value, List<DataAnalysisOutput> target)
	{
		if (value == null || value.IsNone())
		{
			throw new InvalidOperationException("脚本 getOutputParam 未返回字典");
		}
		using (PyType type = value.GetPythonType())
		{
			if (type.Name != "dict")
			{
				throw new InvalidOperationException("脚本 getOutputParam 的返回值不是字典（实际 " + type.Name + "，原厂 get dict is error）");
			}
		}
		using PyDict dict = value.As<PyDict>();
		using PyObject keysObject = dict.Keys();
		using PyList keys = keysObject.As<PyList>();
		int count = (int)keys.Length();
		for (int i = 0; i < count; i++)
		{
			using PyObject key = keys[i];
			if (!PyString.IsStringType(key))
			{
				continue;
			}
			string name = key.As<string>();
			DataAnalysisLogic.ValidateOutputName(name, "脚本 getOutputParam");
			using PyObject typeObject = dict.GetItem(name);
			if (typeObject == null || typeObject.IsNone() || !PyString.IsStringType(typeObject))
			{
				throw new InvalidOperationException("脚本 getOutputParam 中参数 \"" + name + "\" 的类型不是字符串");
			}
			string typeName = typeObject.As<string>();
			target.Add(new DataAnalysisOutput(name, DataAnalysisLogic.ParseValueType(typeName, "脚本 getOutputParam")));
		}
		if (target.Count == 0)
		{
			throw new InvalidOperationException("脚本 getOutputParam 未声明任何输出参数（原厂 outParams is empty）");
		}
	}

	private static void ReadValues(PyObject returned, DataAnalysisScriptResult result)
	{
		if (returned == null || returned.IsNone())
		{
			throw new InvalidOperationException("脚本 handleMessage 未返回字典");
		}
		using (PyType type = returned.GetPythonType())
		{
			if (type.Name != "dict")
			{
				throw new InvalidOperationException("脚本 handleMessage 的返回值不是字典（实际 " + type.Name + "）");
			}
		}
		Dictionary<string, DataAnalysisOutput> declared = new Dictionary<string, DataAnalysisOutput>(StringComparer.Ordinal);
		foreach (DataAnalysisOutput output in result.Declared)
		{
			declared[output.Name] = output;
		}
		using PyDict dict = returned.As<PyDict>();
		using PyObject keysObject = dict.Keys();
		using PyList keys = keysObject.As<PyList>();
		int count = (int)keys.Length();
		for (int i = 0; i < count; i++)
		{
			using PyObject key = keys[i];
			if (!PyString.IsStringType(key))
			{
				continue;
			}
			string name = key.As<string>();
			if (!declared.TryGetValue(name, out DataAnalysisOutput output))
			{
				throw new InvalidOperationException(
					"脚本 handleMessage 返回了 getOutputParam 未声明的输出：\"" + name + "\"（原厂 not find output params）");
			}
			using PyObject value = dict.GetItem(name);
			result.Values[name] = ConvertValue(value, output);
		}
	}

	private static object ConvertValue(PyObject value, DataAnalysisOutput output)
	{
		if (value == null || value.IsNone())
		{
			throw new InvalidOperationException("脚本输出 \"" + output.Name + "\" 的值为空");
		}
		using PyType type = value.GetPythonType();
		string typeName = type.Name;
		switch (output.Type)
		{
			case DataValueType.Int:
				if (typeName == "int" || typeName == "bool")
				{
					long longValue = value.As<long>();
					if (longValue < int.MinValue || longValue > int.MaxValue)
					{
						throw new InvalidOperationException("脚本输出 \"" + output.Name + "\" 的整数超出 Int32 范围：" + longValue);
					}
					return (int)longValue;
				}
				throw new InvalidOperationException(
					"脚本输出 \"" + output.Name + "\" 声明为 int，但返回值类型是 " + typeName + "（原厂 PyLong_AsLong 失败）");
			case DataValueType.Float:
				if (typeName == "float" || typeName == "int" || typeName == "bool")
				{
					return value.As<float>();
				}
				throw new InvalidOperationException(
					"脚本输出 \"" + output.Name + "\" 声明为 float，但返回值类型是 " + typeName + "（原厂 PyFloat_AsDouble 失败）");
			case DataValueType.String:
				if (PyString.IsStringType(value))
				{
					return value.As<string>();
				}
				throw new InvalidOperationException(
					"脚本输出 \"" + output.Name + "\" 声明为 string，但返回值类型是 " + typeName + "（原厂 PyUnicode_AsUTF8 失败）");
			default:
				throw new InvalidOperationException("脚本输出 \"" + output.Name + "\" 的类型无效：" + (int)output.Type);
		}
	}
}
