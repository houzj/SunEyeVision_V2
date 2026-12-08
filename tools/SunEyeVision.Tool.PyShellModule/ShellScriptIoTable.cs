using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.Tool.PyShellModule;

/// <summary>
/// 脚本一行变量（原厂 ShellDynamicIO：名称 + 显示类型 + 叶子端口名）。
/// </summary>
internal sealed class ShellScriptIoRow
{
	internal string Name = string.Empty;

	/// <summary>原厂显示类型原样保留（如 int / IMAGE / RECT），用于判类型是否受支持。</summary>
	internal string ValueType = string.Empty;

	/// <summary>该变量在端口树上的叶子名（原厂 GetAllLeafIO 的 Name 列表）。</summary>
	internal string[] Leaves = new string[0];
}

/// <summary>
/// Python 脚本模块参数通道（原厂 PyShellModule）。
///
/// 取证：反编译 ButtonSelecter_PyShell.cs:263-356（SetIOParams）——
/// 输入/输出变量逐个拼成 <c>名称:类型:叶子1\r叶子2\n</c>，以 UTF-8 写入模块二进制参数
/// <c>AddInputParam</c> / <c>AddOutputParam</c>（PyShell 侧不补 0 字节，Shell 侧补）；
/// 脚本正文写 <c>ShellContent</c>；程序集引用清单写 <c>ScriptRefrence</c>；
/// 预编译结果由模块回传参数 <c>CompileResult</c>（PyShell 走字符串参数读取）。
/// 变量类型：PyShell 的 ShellDynamicIO.IoSelectValueTypes 只提供 14 个标量类型
/// （int/float/string/byte/IMAGE/ROIBOX/ANNULUS/POLYGON/POINT/LINE/FIXTURE/RECT/ELLIPSE/pointset），
/// 不含 [] 数组形态；数组语义落在端口层（手册 13.14.10 示例即用 float 数组订阅）。
/// </summary>
internal static class ShellScriptIoTable
{
	internal const string InputParamKey = "AddInputParam";

	internal const string OutputParamKey = "AddOutputParam";

	internal const string ScriptContentKey = "ShellContent";

	internal const string CompileResultKey = "CompileResult";

	/// <summary>框架级输出端口，不属于用户自定义脚本变量（原厂 CustomVisible=false）。</summary>
	private static readonly string[] ReservedOutputNames = new string[3] { "ModuRunTime", "ModuStatus", "ResultShow" };

	/// <summary>
	/// 原厂 Python 脚本变量类型白名单（PyShell 的 ShellDynamicIO.IoSelectValueTypes，
	/// 另加原厂参数行实际落库的端口类型名 ROIPOLYGON：ioHelper.py 的 dict_type 同时含 POLYGON 与 ROIPOLYGON）。
	/// </summary>
	private static readonly string[] SupportedTypes = new string[15]
	{
		"int", "float", "string", "byte", "IMAGE", "ROIBOX", "ANNULUS", "POLYGON", "POINT", "LINE",
		"FIXTURE", "RECT", "ELLIPSE", "pointset", "ROIPOLYGON"
	};

	internal static bool IsSupportedType(string valueType)
	{
		if (string.IsNullOrEmpty(valueType))
		{
			return false;
		}
		foreach (string supported in SupportedTypes)
		{
			if (string.Equals(supported, valueType, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsReservedOutput(string name)
	{
		foreach (string reserved in ReservedOutputNames)
		{
			if (string.Equals(reserved, name, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>二进制参数 → 变量行；空参数返回空表（原厂未配置变量时不报错）。</summary>
	internal static List<ShellScriptIoRow> Parse(byte[] raw)
	{
		if (raw == null || raw.Length == 0)
		{
			return new List<ShellScriptIoRow>();
		}
		return Parse(DecodeText(raw));
	}

	/// <summary>
	/// 文本 → 变量行。行格式 <c>名称:类型:叶子1\r叶子2</c>，行间以 '\n' 分隔；
	/// 类型不在白名单直接报错（端口类型受限，参数被外部改写时必须显式失败，不静默丢行）。
	/// </summary>
	internal static List<ShellScriptIoRow> Parse(string text)
	{
		List<ShellScriptIoRow> rows = new List<ShellScriptIoRow>();
		if (string.IsNullOrEmpty(text))
		{
			return rows;
		}
		foreach (string rawLine in text.Split('\n'))
		{
			string line = rawLine.TrimEnd('\r', '\0');
			if (line.Length == 0)
			{
				continue;
			}
			string[] parts = line.Split(new char[1] { ':' }, 3);
			if (parts.Length < 2 || parts[0].Length == 0)
			{
				throw new InvalidOperationException($"脚本变量行格式非法：\"{line}\"（应为 名称:类型:叶子…）");
			}
			string name = parts[0];
			string valueType = parts[1];
			if (!IsSupportedType(valueType))
			{
				throw new InvalidOperationException($"脚本变量 {name} 的类型 \"{valueType}\" 不受支持");
			}
			string[] leaves = parts.Length < 3 || parts[2].Length == 0
				? new string[0]
				: parts[2].Split('\r');
			rows.Add(new ShellScriptIoRow
			{
				Name = name,
				ValueType = valueType,
				Leaves = leaves
			});
		}
		return rows;
	}

	/// <summary>变量行 → 参数文本（回写参数用；PyShell 不补 0 字节）。</summary>
	internal static string Serialize(IEnumerable<ShellScriptIoRow> rows)
	{
		StringBuilder builder = new StringBuilder();
		foreach (ShellScriptIoRow row in rows)
		{
			builder.Append(row.Name);
			builder.Append(':');
			builder.Append(row.ValueType);
			builder.Append(':');
			builder.Append(string.Join("\r", row.Leaves));
			builder.Append('\n');
		}
		return builder.ToString();
	}

	/// <summary>二进制参数按 UTF-8 解码，末尾补 0 字节按原厂 StringUtil.UTF8GetString 语义截断。</summary>
	internal static string DecodeText(byte[] raw)
	{
		if (raw == null || raw.Length == 0)
		{
			return string.Empty;
		}
		string text = Encoding.UTF8.GetString(raw);
		int zero = text.IndexOf('\0');
		return zero >= 0 ? text.Substring(0, zero) : text;
	}

	/// <summary>
	/// 变量行与模块端口对照：返回声明了但端口不存在的名称。
	/// 执行侧据此显式失败，避免「参数里有变量、端口上没有」时静默跳过该变量。
	/// </summary>
	internal static List<string> FindMissingPorts(IEnumerable<ShellScriptIoRow> rows, Func<string, bool> portExists)
	{
		List<string> missing = new List<string>();
		if (rows == null || portExists == null)
		{
			return missing;
		}
		foreach (ShellScriptIoRow row in rows)
		{
			if (!portExists(row.Name))
			{
				missing.Add(row.Name);
			}
		}
		return missing;
	}

	internal static string FormatRowIndex(int index)
	{
		return (index + 1).ToString(CultureInfo.InvariantCulture);
	}
}
