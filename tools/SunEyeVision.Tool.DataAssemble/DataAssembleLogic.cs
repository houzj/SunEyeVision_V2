using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Python.Runtime;
using SunEyeVision.Tool.DataScripting;

namespace SunEyeVision.Tool.DataAssemble;

/// <summary>组装方式（原厂 AlgorithmTab.xml:15-24 的 AssembleType 枚举）。</summary>
internal enum DataAssembleMode
{
	Text = 0,
	Script = 1
}

/// <summary>一个订阅输入（SubscribeField 行 + 参数页选择的类型）。</summary>
internal sealed class DataAssembleInput
{
	internal DataAssembleInput(string name, string typeName)
	{
		Name = name;
		TypeName = string.IsNullOrEmpty(typeName) ? "string" : typeName;
	}

	internal string Name { get; }

	internal string TypeName { get; }
}

/// <summary>一次组装请求。</summary>
internal sealed class DataAssembleRequest
{
	internal DataAssembleMode Mode { get; set; }

	internal string Separator { get; set; }

	internal string ScriptPath { get; set; }

	internal string SubscribeField { get; set; }
}

/// <summary>脚本组装结果：AssembleResultHex 的字节 + AssembleResult 的文本。</summary>
internal sealed class DataAssembleScriptResult
{
	internal byte[] Payload { get; set; }

	internal string Text { get; set; }
}

/// <summary>
/// 数据组装纯逻辑：参数解析、SubscribeField 解析、输入类型持久化、文本拼接与脚本入参构造。
///
/// 证据：
///   · 参数键：DataAssembleModule.dll 字符串表 <c>AssembleType</c>(0x13c98)、<c>Separator</c>(0x13ca8)、
///     <c>SubscribeField</c>(0x13cb8)、<c>PyScriptPath</c>(0x13cd0)、<c>packMessage</c>(0x13bc8)；
///   · 端口：modules/Communication/DataAssembleModule/DataAssembleModule.xml:26-36
///     （无固定输入；输出 ModuRunTime/float、ModuStatus/int、AssembleResult/string、AssembleResultHex/byte）；
///   · SubscribeField 格式：DataAssembleModuleControl.decompiled.cs:242-267、298-342（每个输入名 + "\r"）；
///   · 动态输入默认类型：同文件 227-240（DefaultTypeName="string"，可选 int/float/string）；
///   · 脚本入参：Send.py:8-31（<c>info</c> 是字符串形式的列表，脚本内 <c>eval(info)</c>，
///     返回值按字节串使用；原生导入 Py_BuildValue / PyObject_Str / PyArg_Parse）。
/// </summary>
internal static class DataAssembleLogic
{
	internal const string ParamAssembleType = "AssembleType";
	internal const string ParamSeparator = "Separator";
	internal const string ParamSubscribeField = "SubscribeField";
	internal const string ParamScriptPath = "PyScriptPath";

	/// <summary>
	/// 本方内部参数：保存订阅输入的类型（SubscribeField 只存名字，原厂类型在模块 IO 模型里）。
	/// 每行 <c>名称:类型</c>；不改变原厂可见参数面（对齐 Calculator 的 CalculatorItems 做法）。
	/// </summary>
	internal const string ParamInputTypes = "AssembleInputTypes";

	internal static DataAssembleRequest ParseRequest(Func<string, string> getParam)
	{
		if (getParam == null)
		{
			throw new ArgumentNullException(nameof(getParam));
		}
		string modeText = getParam(ParamAssembleType);
		if (string.IsNullOrWhiteSpace(modeText))
		{
			throw new InvalidOperationException("数据组装缺少参数 AssembleType（检查 DataAssembleModuleAlgorithm.xml 声明）");
		}
		if (!int.TryParse(modeText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int modeValue)
			|| modeValue < 0 || modeValue > 1)
		{
			throw new InvalidOperationException("数据组装参数 AssembleType 超出范围 [0,1]：" + modeText);
		}
		return new DataAssembleRequest
		{
			Mode = (DataAssembleMode)modeValue,
			Separator = DecodeSeparator(getParam(ParamSeparator)),
			ScriptPath = getParam(ParamScriptPath),
			SubscribeField = getParam(ParamSubscribeField)
		};
	}

	/// <summary>与原厂分隔符下拉项一致：XML 中的 <c>\r</c>/<c>\n</c>/<c>\r\n</c> 还原成控制字符。</summary>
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

	/// <summary>解析 SubscribeField（输入名以 \r 分隔；兼容 \n）。空名跳过，重名显式报错。</summary>
	internal static List<string> ParseSubscribeField(string subscribeField)
	{
		List<string> names = new List<string>();
		if (string.IsNullOrEmpty(subscribeField))
		{
			return names;
		}
		HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (string part in subscribeField.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
		{
			string name = part.Trim();
			if (name.Length == 0)
			{
				continue;
			}
			if (!seen.Add(name))
			{
				throw new InvalidOperationException("订阅输入存在同名：" + name);
			}
			names.Add(name);
		}
		return names;
	}

	/// <summary>组装订阅输入清单：名字来自 SubscribeField，类型来自内部参数 AssembleInputTypes（缺省 string）。</summary>
	internal static List<DataAssembleInput> ParseInputs(string subscribeField, string inputTypes)
	{
		Dictionary<string, string> types = ParseInputTypes(inputTypes);
		List<DataAssembleInput> inputs = new List<DataAssembleInput>();
		foreach (string name in ParseSubscribeField(subscribeField))
		{
			inputs.Add(new DataAssembleInput(name, types.TryGetValue(name, out string typeName) ? typeName : "string"));
		}
		return inputs;
	}

	internal static Dictionary<string, string> ParseInputTypes(string inputTypes)
	{
		Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.Ordinal);
		if (string.IsNullOrEmpty(inputTypes))
		{
			return result;
		}
		foreach (string part in inputTypes.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
		{
			int separator = part.LastIndexOf(':');
			if (separator <= 0 || separator + 1 >= part.Length)
			{
				continue;
			}
			string name = part.Substring(0, separator).Trim();
			string typeName = part.Substring(separator + 1).Trim();
			if (name.Length == 0)
			{
				continue;
			}
			if (!IsSupportedInputType(typeName))
			{
				throw new InvalidOperationException("订阅输入 \"" + name + "\" 的类型只支持 int/float/string，实际为 \"" + typeName + "\"");
			}
			result[name] = typeName;
		}
		return result;
	}

	internal static string FormatInputTypes(IEnumerable<DataAssembleInput> inputs)
	{
		StringBuilder builder = new StringBuilder();
		foreach (DataAssembleInput input in inputs)
		{
			builder.Append(input.Name);
			builder.Append(':');
			builder.Append(input.TypeName);
			builder.Append('\n');
		}
		return builder.ToString();
	}

	internal static bool IsSupportedInputType(string typeName)
	{
		return string.Equals(typeName, "int", StringComparison.Ordinal)
			|| string.Equals(typeName, "float", StringComparison.Ordinal)
			|| string.Equals(typeName, "string", StringComparison.Ordinal);
	}

	/// <summary>把输入端口值转成脚本文本：int/float 用不变文化，string 原样。</summary>
	internal static string ToScriptText(object value, string typeName)
	{
		if (value == null)
		{
			return string.Empty;
		}
		switch (typeName)
		{
			case "int":
				if (value is int intValue)
				{
					return intValue.ToString(CultureInfo.InvariantCulture);
				}
				if (value is long longValue)
				{
					return longValue.ToString(CultureInfo.InvariantCulture);
				}
				return Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
			case "float":
				if (value is float floatValue)
				{
					return floatValue.ToString(CultureInfo.InvariantCulture);
				}
				if (value is double doubleValue)
				{
					return doubleValue.ToString(CultureInfo.InvariantCulture);
				}
				return Convert.ToSingle(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
			case "string":
				return value as string ?? Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
			default:
				throw new InvalidOperationException("订阅输入类型无效：" + typeName);
		}
	}

	/// <summary>文本组装：按 SubscribeField 顺序用 Separator 连接；AssembleResultHex 取同一文本的 UTF-8 字节。</summary>
	internal static DataAssembleScriptResult AssembleText(IReadOnlyList<string> values, string separator)
	{
		string text = string.Join(separator ?? string.Empty, values ?? Array.Empty<string>());
		return new DataAssembleScriptResult
		{
			Text = text,
			Payload = Encoding.UTF8.GetBytes(text)
		};
	}
}

/// <summary>
/// 脚本组装执行：逐项对照原厂 DataAssembleModule.dll 的 <c>CMyAlgorithmManager::ProcessScript</c>：
///   1) 把订阅输入的当前值转成字符串列表（原厂 PyObject_Str 逐项取文本），
///      再取列表的 Python 字面量（<c>['12', '34', '3.45']</c>）作为 <c>packMessage(info)</c> 的入参；
///   2) 调用脚本 <c>packMessage</c>（Send.py:8-31，脚本内 <c>eval(info)</c> 后 struct.pack）；
///   3) 返回值按字节串取（原厂 PyArg_Parse "s#"），写入 AssembleResultHex；
///      同时用 str(result) 写入 AssembleResult（原厂导入 PyObject_Str）。
/// 脚本缺失、入口缺失、返回类型非法都显式失败。
/// </summary>
internal static class DataAssembleScriptRunner
{
	internal static DataAssembleScriptResult Run(string scriptPath, string moduleDirectory, IReadOnlyList<string> values)
	{
		return PythonDataScriptHost.Execute(scriptPath, moduleDirectory, scope =>
		{
			using PyObject pack = PythonDataScriptHost.RequireFunction(scope, "packMessage", scriptPath);
			using PyList list = new PyList();
			foreach (string value in values ?? Array.Empty<string>())
			{
				using PyObject item = (value ?? string.Empty).ToPython();
				list.Append(item);
			}
			string literal = ToLiteral(list);
			using PyObject argument = literal.ToPython();
			using PyObject returned = pack.Invoke(argument);
			byte[] payload = ReadPayload(returned);
			return new DataAssembleScriptResult
			{
				Payload = payload,
				Text = ToDisplayText(returned)
			};
		});
	}

	/// <summary>Python 列表字面量（<c>repr(list)</c>）：脚本要求 info 是可用 eval 还原的字符串。</summary>
	private static string ToLiteral(PyList list)
	{
		using PyObject builtins = Py.Import("builtins");
		using PyObject repr = builtins.GetAttr("repr");
		using PyObject result = repr.Invoke(list);
		return result.As<string>();
	}

	/// <summary>原厂 PyArg_Parse "s#"：bytes/bytearray 原样，str 取 UTF-8 字节；其它类型显式失败。</summary>
	private static byte[] ReadPayload(PyObject returned)
	{
		if (returned == null || returned.IsNone())
		{
			throw new InvalidOperationException("脚本 packMessage 未返回数据");
		}
		using PyType type = returned.GetPythonType();
		string typeName = type.Name;
		if (typeName == "bytes" || typeName == "bytearray")
		{
			return returned.As<byte[]>();
		}
		if (PyString.IsStringType(returned))
		{
			return Encoding.UTF8.GetBytes(returned.As<string>());
		}
		throw new InvalidOperationException(
			"脚本 packMessage 的返回值不是字节串或字符串（实际 " + typeName + "，原厂 PyArg_Parse \"s#\" 失败）");
	}

	/// <summary>原厂导入 PyObject_Str：把返回值按 Python str() 语义写入 AssembleResult。</summary>
	private static string ToDisplayText(PyObject returned)
	{
		if (returned == null || returned.IsNone())
		{
			return string.Empty;
		}
		using PyObject builtins = Py.Import("builtins");
		using PyObject str = builtins.GetAttr("str");
		using PyObject result = str.Invoke(returned);
		string text = result.As<string>();
		return text ?? string.Empty;
	}
}
