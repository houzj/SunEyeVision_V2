using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SunEyeVision.Tool.FormatModule;

/// <summary>一行格式化的组成单元类型（原厂 TextType 枚举：Subscription/Text/Symbol/Pair，取值 0..3）。</summary>
internal enum FormatTokenKind
{
	Text = 1,
	Subscription = 0,
	Array = 3
}

/// <summary>数组下标表达式：'*' 表示全部组，数字表示第 n 组，其余按占位符取值。</summary>
internal sealed class FormatIndexSpec
{
	internal bool All;

	internal int Fixed = -1;

	internal string Expression;

	internal bool IsDynamic => !All && Fixed < 0 && !string.IsNullOrEmpty(Expression);
}

/// <summary>一个格式化单元：文本 / 订阅（&lt;type:varN&gt;[下标]）/ 数组（{item;item}[下标]）。</summary>
internal sealed class FormatToken
{
	internal FormatTokenKind Kind;

	internal string Text = string.Empty;

	internal string ValueType = "string";

	internal int VarIndex = -1;

	internal string FormatSpec;

	internal FormatIndexSpec Index = new FormatIndexSpec();

	internal List<FormatToken> Items;

	internal string ItemDelimiter = ";";
}

/// <summary>一行数据 = 若干单元按顺序拼接。</summary>
internal sealed class FormatRowSpec
{
	internal List<FormatToken> Tokens = new List<FormatToken>();
}

/// <summary>整个格式化配置（原厂 FormatData：DelimDelimiter + ArrayDelimiter + Rows）。</summary>
internal sealed class FormatSpec
{
	internal string Delimiter = string.Empty;

	internal string ArrayDelimiter = "()";

	internal List<FormatRowSpec> Rows = new List<FormatRowSpec>();
}

/// <summary>
/// 格式化语义（原厂 Logic/FormatModuleControl/Apps.XmlParser.ParamTab/Format.cs + FormatData/FormatInfo/ArrayData）。
///
/// 落库格式（Format.cs:703 GetParamUnit / :1513 OkExcute，同文件 :760 DeSerializationFromJson&lt;FormatData&gt;）：
///   StringInput = UTF-8(JSON)，FormatData{ DelimDelimiter, ArrayDelimiter,
///     Rows:[ { Index, Formats:[ { TextInfoType(0..3), TempValue, PairInfo } ] } ] }
///   兼容两种历史形态：① 顶层直接是 FormatInfo[]（Format.cs:820）；② 纯文本（Format.cs:869 按 \r\n 拆行）。
///
/// 占位符语法（Format.cs:1238 SetInsertFormat + :1016 GetCalculatorFormula）：
///   &lt;int:varN&gt; / &lt;float:varN&gt; / &lt;string:varN&gt;，其后再跟可选下标 "[...]"（:1137 插入 &lt;...&gt;[0]、
///   :1258 数组插入 &lt;...&gt;[* {,}]）。同一写法也允许把格式写在占位符内：&lt;int:varN(%0d)&gt;（:54 ParamNamePattern）。
///   默认格式：int=%0d、float=%1.3f、string=%s（Format.cs:1245-1257）。
///   格式宽度的语义见用户手册 13.14.7：%5d + 数据 600 → 00600（按位宽左补 0），%1.3f 保留 3 位小数。
///
/// 数组单元（Format.cs:1288 AddPairExcute + ArrayData.ToString）：
///   TempValue = "{" + 各单元 + "}[" + 数组下标 + "]"，各单元之间是数组内分隔符；
///   PairInfo   = 内分隔符 + "；" + 下标 + "；" + 每个单元的 "序号`占位符"（"，" 分隔）。
///   手册 13.14.7 示例：列 = 中心点X;中心点Y，下标 *，数组间分隔符 () →
///   (X1;Y1)(X2;Y2)(X3;Y3)。
///
/// 未证实项（本实现按手册/反编译可读部分取最一致读法，差异见交付报告）：
///   · 数组间分隔符不是 "()" 时（"," ":" ";" "_"）各组如何连接：本实现按「用该分隔符连接各组」；
///   · 订阅单元下标为 "*" 时：本实现按「全部元素用数组间分隔符连接」；
///   · 占位符对应的输入端口未连接：本实现输出空串（不判错）；
///   · 浮点宽度补位：本实现按 %w.pf 共占 w+1+p 字符左补 0。
/// </summary>
internal static class FormatLogic
{
	internal const string ParamKey = "StringInput";

	private static readonly Regex PlaceholderRegex = new Regex(
		"^<(?<type>int|float|string):var(?<index>\\d+)(?:\\((?<fmt>%\\d*(?:\\.\\d+)?[dsf])\\))?>$",
		RegexOptions.Compiled);

	/// <summary>解析 StringInput（二进制优先，其次字符串参数）。解析失败按纯文本单行处理，不抛异常。</summary>
	internal static FormatSpec Parse(byte[] binary, string text)
	{
		string json = null;
		if (binary != null && binary.Length > 0)
		{
			int length = binary.Length;
			while (length > 0 && binary[length - 1] == 0)
			{
				length--;
			}
			json = Encoding.UTF8.GetString(binary, 0, length);
		}
		else if (!string.IsNullOrEmpty(text))
		{
			json = text;
		}
		if (string.IsNullOrWhiteSpace(json))
		{
			return new FormatSpec();
		}
		json = json.TrimEnd('\0').Trim();
		try
		{
			if (json.StartsWith("{", StringComparison.Ordinal))
			{
				return ParseDataObject(json);
			}
			if (json.StartsWith("[", StringComparison.Ordinal))
			{
				FormatSpec legacy = new FormatSpec { Delimiter = string.Empty, ArrayDelimiter = "()" };
				FormatRowSpec row = new FormatRowSpec();
				foreach (FormatToken token in ParseFormats(json))
				{
					row.Tokens.Add(token);
				}
				if (row.Tokens.Count > 0)
				{
					legacy.Rows.Add(row);
				}
				return legacy;
			}
		}
		catch (JsonException)
		{
			// 落到纯文本分支（原厂同样在 JSON 失败后按文本拆行）。
		}
		return ParsePlainText(json);
	}

	private static FormatSpec ParseDataObject(string json)
	{
		FormatSpec spec = new FormatSpec();
		using (JsonDocument document = JsonDocument.Parse(json))
		{
			JsonElement root = document.RootElement;
			spec.Delimiter = GetString(root, "DelimDelimiter") ?? string.Empty;
			string arrayDelimiter = GetString(root, "ArrayDelimiter");
			spec.ArrayDelimiter = string.IsNullOrEmpty(arrayDelimiter) ? "()" : arrayDelimiter;
			JsonElement rows;
			if (!TryGetProperty(root, "Rows", out rows) || rows.ValueKind != JsonValueKind.Array)
			{
				return spec;
			}
			foreach (JsonElement rowElement in rows.EnumerateArray())
			{
				FormatRowSpec row = new FormatRowSpec();
				JsonElement formats;
				if (TryGetProperty(rowElement, "Formats", out formats) && formats.ValueKind == JsonValueKind.Array)
				{
					foreach (JsonElement formatElement in formats.EnumerateArray())
					{
						FormatToken token = ReadFormat(formatElement);
						if (token != null)
						{
							row.Tokens.Add(token);
						}
					}
				}
				if (row.Tokens.Count > 0)
				{
					spec.Rows.Add(row);
				}
			}
		}
		return spec;
	}

	private static List<FormatToken> ParseFormats(string json)
	{
		List<FormatToken> tokens = new List<FormatToken>();
		using (JsonDocument document = JsonDocument.Parse(json))
		{
			foreach (JsonElement element in document.RootElement.EnumerateArray())
			{
				FormatToken token = ReadFormat(element);
				if (token != null)
				{
					tokens.Add(token);
				}
			}
		}
		return tokens;
	}

	/// <summary>把一个 FormatInfo 元素转成格式化单元（TextInfoType：0 订阅 / 1 文本 / 2 符号 / 3 数组）。</summary>
	private static FormatToken ReadFormat(JsonElement element)
	{
		int type = (int)ReadNumber(element, "TextInfoType", 1);
		string tempValue = GetString(element, "TempValue") ?? string.Empty;
		switch (type)
		{
			case 0:
			{
				FormatToken token = ParsePlaceholder(tempValue);
				if (token != null)
				{
					return token;
				}
				return new FormatToken { Kind = FormatTokenKind.Text, Text = tempValue };
			}
			case 3:
			{
				FormatToken token = ParseArray(tempValue, GetString(element, "PairInfo"));
				if (token != null)
				{
					return token;
				}
				return new FormatToken { Kind = FormatTokenKind.Text, Text = tempValue };
			}
			default:
				return new FormatToken { Kind = FormatTokenKind.Text, Text = tempValue };
		}
	}

	/// <summary>解析 "&lt;int:var0(%0d)&gt;[0]" 形式的订阅单元。</summary>
	internal static FormatToken ParsePlaceholder(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		int end = text.IndexOf('>');
		if (end < 0 || text[0] != '<')
		{
			return null;
		}
		Match match = PlaceholderRegex.Match(text.Substring(0, end + 1));
		if (!match.Success)
		{
			return null;
		}
		FormatToken token = new FormatToken
		{
			Kind = FormatTokenKind.Subscription,
			ValueType = match.Groups["type"].Value,
			VarIndex = int.Parse(match.Groups["index"].Value, CultureInfo.InvariantCulture),
			FormatSpec = match.Groups["fmt"].Success ? match.Groups["fmt"].Value : null,
			Index = ParseIndex(text.Substring(end + 1))
		};
		return token;
	}

	/// <summary>解析 "{&lt;int:var0&gt;;&lt;int:var1&gt;}[*]" 形式的数组单元。</summary>
	internal static FormatToken ParseArray(string text, string pairInfo)
	{
		if (string.IsNullOrEmpty(text) || text[0] != '{')
		{
			return null;
		}
		int close = text.IndexOf('}');
		if (close < 0)
		{
			return null;
		}
		string delimiter = ";";
		string indexExpression = null;
		if (!string.IsNullOrEmpty(pairInfo))
		{
			// ArrayData.ToString：内分隔符；下标；序号`占位符，…
			string[] parts = pairInfo.Split('；');
			if (parts.Length == 3)
			{
				delimiter = parts[0];
				indexExpression = parts[1];
			}
		}
		string body = text.Substring(1, close - 1);
		FormatToken token = new FormatToken
		{
			Kind = FormatTokenKind.Array,
			ItemDelimiter = delimiter,
			Items = new List<FormatToken>(),
			Index = ParseIndex(text.Substring(close + 1))
		};
		foreach (string piece in body.Split(new[] { delimiter }, StringSplitOptions.None))
		{
			FormatToken item = ParsePlaceholder(piece.Trim());
			if (item != null)
			{
				token.Items.Add(item);
			}
		}
		if (token.Items.Count == 0)
		{
			return null;
		}
		if (token.Index.Fixed < 0 && !token.Index.All && !string.IsNullOrEmpty(indexExpression))
		{
			token.Index = ParseIndex("[" + indexExpression + "]");
		}
		return token;
	}

	/// <summary>解析占位符后的下标表达式 "[*]" / "[0]" / "[&lt;int:var3&gt;]"，无则按 [0]。</summary>
	internal static FormatIndexSpec ParseIndex(string suffix)
	{
		FormatIndexSpec spec = new FormatIndexSpec();
		if (string.IsNullOrEmpty(suffix))
		{
			spec.Fixed = 0;
			return spec;
		}
		int left = suffix.IndexOf('[');
		int right = suffix.IndexOf(']');
		if (left < 0 || right <= left)
		{
			spec.Fixed = 0;
			return spec;
		}
		string expression = suffix.Substring(left + 1, right - left - 1).Trim();
		if (expression == "*")
		{
			spec.All = true;
			return spec;
		}
		if (int.TryParse(expression, NumberStyles.Integer, CultureInfo.InvariantCulture, out int fixedIndex))
		{
			spec.Fixed = fixedIndex;
			return spec;
		}
		spec.Expression = expression;
		return spec;
	}

	private static FormatSpec ParsePlainText(string text)
	{
		// 原厂 Format.cs:869 起：按 \r\n / \r / \n 拆行，换行符自身作为 Symbol 单元保留。
		FormatSpec spec = new FormatSpec { Delimiter = string.Empty, ArrayDelimiter = "()" };
		FormatRowSpec row = new FormatRowSpec();
		StringBuilder buffer = new StringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (c == '\r' || c == '\n')
			{
				if (buffer.Length > 0)
				{
					row.Tokens.Add(new FormatToken { Kind = FormatTokenKind.Text, Text = buffer.ToString() });
					buffer.Clear();
				}
				if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
				{
					row.Tokens.Add(new FormatToken { Kind = FormatTokenKind.Text, Text = "\r\n" });
					i++;
				}
				else
				{
					row.Tokens.Add(new FormatToken { Kind = FormatTokenKind.Text, Text = c.ToString() });
				}
				continue;
			}
			buffer.Append(c);
		}
		if (buffer.Length > 0)
		{
			row.Tokens.Add(new FormatToken { Kind = FormatTokenKind.Text, Text = buffer.ToString() });
		}
		if (row.Tokens.Count > 0)
		{
			spec.Rows.Add(row);
		}
		return spec;
	}

	/// <summary>逐行求值：返回每条数据的格式化结果（原厂 format_out 数组）。</summary>
	internal static string[] Evaluate(FormatSpec spec, Func<int, object> getVar)
	{
		List<string> results = new List<string>();
		if (spec == null)
		{
			return results.ToArray();
		}
		for (int i = 0; i < spec.Rows.Count; i++)
		{
			string rowText = EvaluateRow(spec.Rows[i], getVar, string.IsNullOrEmpty(spec.ArrayDelimiter) ? "()" : spec.ArrayDelimiter);
			if (i < spec.Rows.Count - 1)
			{
				// 手册 13.14.7：输入结束符（Delimiter）只在数据未自带结束符时补。
				rowText += HasLineBreak(rowText) ? string.Empty : (spec.Delimiter ?? string.Empty);
			}
			results.Add(rowText);
		}
		return results.ToArray();
	}

	private static string EvaluateRow(FormatRowSpec row, Func<int, object> getVar, string arrayDelimiter)
	{
		StringBuilder builder = new StringBuilder();
		foreach (FormatToken token in row.Tokens)
		{
			builder.Append(EvaluateToken(token, getVar, arrayDelimiter));
		}
		return builder.ToString();
	}

	private static string EvaluateToken(FormatToken token, Func<int, object> getVar, string arrayDelimiter)
	{
		switch (token.Kind)
		{
			case FormatTokenKind.Text:
				return token.Text ?? string.Empty;
			case FormatTokenKind.Subscription:
			{
				object raw = getVar(token.VarIndex);
				return EvaluateSubscription(token, raw, getVar, arrayDelimiter);
			}
			case FormatTokenKind.Array:
				return EvaluateArray(token, getVar, arrayDelimiter);
			default:
				throw new NotSupportedException($"格式化单元类型 {token.Kind} 不受支持");
		}
	}

	private static string EvaluateSubscription(FormatToken token, object raw, Func<int, object> getVar, string arrayDelimiter)
	{
		string format = string.IsNullOrEmpty(token.FormatSpec) ? DefaultFormat(token.ValueType) : token.FormatSpec;
		if (raw is Array array)
		{
			if (token.Index.All)
			{
				List<string> all = new List<string>();
				foreach (object element in array)
				{
					all.Add(FormatValue(element, token.ValueType, format));
				}
				return JoinGroups(all, arrayDelimiter);
			}
			int index = ResolveIndex(token.Index, getVar);
			return index >= 0 && index < array.Length
				? FormatValue(array.GetValue(index), token.ValueType, format)
				: string.Empty;
		}
		return FormatValue(raw, token.ValueType, format);
	}

	private static string EvaluateArray(FormatToken token, Func<int, object> getVar, string arrayDelimiter)
	{
		List<object[]> columns = new List<object[]>();
		foreach (FormatToken item in token.Items)
		{
			columns.Add(AsArray(getVar(item.VarIndex)));
		}
		List<string> groups = new List<string>();
		if (token.Index.All)
		{
			int count = int.MaxValue;
			foreach (object[] column in columns)
			{
				count = Math.Min(count, column.Length);
			}
			if (count == int.MaxValue)
			{
				count = 0;
			}
			for (int row = 0; row < count; row++)
			{
				groups.Add(BuildGroup(token, columns, row));
			}
		}
		else
		{
			int index = ResolveIndex(token.Index, getVar);
			if (index < 0)
			{
				return string.Empty;
			}
			groups.Add(BuildGroup(token, columns, index));
		}
		return JoinGroups(groups, arrayDelimiter);
	}

	private static object[] AsArray(object raw)
	{
		if (raw is Array array)
		{
			object[] copy = new object[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				copy[i] = array.GetValue(i);
			}
			return copy;
		}
		return new[] { raw };
	}

	private static string BuildGroup(FormatToken token, List<object[]> columns, int index)
	{
		List<string> pieces = new List<string>();
		for (int i = 0; i < token.Items.Count; i++)
		{
			FormatToken item = token.Items[i];
			string format = string.IsNullOrEmpty(item.FormatSpec) ? DefaultFormat(item.ValueType) : item.FormatSpec;
			object[] column = columns[i];
			object value = index < column.Length ? column[index] : null;
			pieces.Add(FormatValue(value, item.ValueType, format));
		}
		return string.Join(token.ItemDelimiter ?? ";", pieces);
	}

	private static string JoinGroups(List<string> groups, string arrayDelimiter)
	{
		if (arrayDelimiter == "()")
		{
			StringBuilder builder = new StringBuilder();
			foreach (string group in groups)
			{
				builder.Append('(').Append(group).Append(')');
			}
			return builder.ToString();
		}
		return string.Join(arrayDelimiter ?? string.Empty, groups);
	}

	private static int ResolveIndex(FormatIndexSpec spec, Func<int, object> getVar)
	{
		if (spec == null || spec.All)
		{
			return -1;
		}
		if (spec.Fixed >= 0)
		{
			return spec.Fixed;
		}
		FormatToken placeholder = ParsePlaceholder(spec.Expression);
		if (placeholder == null)
		{
			throw new NotSupportedException($"无法解析数组下标表达式 \"{spec.Expression}\"：只支持 *、整数下标或 int 订阅占位符");
		}
		object raw = getVar(placeholder.VarIndex);
		if (raw is Array array)
		{
			raw = array.Length > 0 ? array.GetValue(0) : null;
		}
		return TryToInt(raw, out int value) ? value : -1;
	}

	/// <summary>按类型给默认格式（Format.cs:1245-1257 SetInsertFormat 的默认 arg）。</summary>
	internal static string DefaultFormat(string valueType)
	{
		switch (valueType)
		{
			case "int":
				return "%0d";
			case "float":
				return "%1.3f";
			default:
				return "%s";
		}
	}

	/// <summary>
	/// 按格式串输出值。手册 13.14.7：%0d 原值、%5d 宽度补 0（600 → 00600）、%1.3f 保留 3 位小数、%s 原串。
	/// </summary>
	internal static string FormatValue(object raw, string valueType, string format)
	{
		if (raw == null)
		{
			return string.Empty;
		}
		if (raw is Array array)
		{
			raw = array.Length > 0 ? array.GetValue(0) : null;
			if (raw == null)
			{
				return string.Empty;
			}
		}
		string spec = string.IsNullOrEmpty(format) ? DefaultFormat(valueType) : format;
		if (spec == "%s" || valueType == "string")
		{
			return Convert.ToString(raw, CultureInfo.InvariantCulture) ?? string.Empty;
		}
		if (valueType == "int" || raw is int || raw is long || raw is short || raw is byte)
		{
			if (!TryToInt(raw, out int intValue))
			{
				return Convert.ToString(raw, CultureInfo.InvariantCulture) ?? string.Empty;
			}
			int width = ParseWidth(spec);
			string text = intValue.ToString(CultureInfo.InvariantCulture);
			return width > 0 && text.Length < width ? PadNumber(text, width) : text;
		}
		float value;
		switch (raw)
		{
			case float floatValue:
				value = floatValue;
				break;
			case double doubleValue:
				value = (float)doubleValue;
				break;
			case decimal decimalValue:
				value = (float)decimalValue;
				break;
			default:
				if (!float.TryParse(Convert.ToString(raw, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
				{
					return Convert.ToString(raw, CultureInfo.InvariantCulture) ?? string.Empty;
				}
				break;
		}
		int precision = ParsePrecision(spec, 3);
		int totalWidth = ParseWidth(spec);
		string formatted = value.ToString("F" + precision.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
		int target = totalWidth > 0 ? totalWidth + 1 + precision : 0;
		if (target > formatted.Length)
		{
			formatted = PadNumber(formatted, target);
		}
		return formatted;
	}

	/// <summary>按位宽左补 0，符号留在最前（%5d 且值 -12 → -0012）。</summary>
	private static string PadNumber(string text, int width)
	{
		if (text.Length >= width)
		{
			return text;
		}
		if (text.Length > 0 && (text[0] == '-' || text[0] == '+'))
		{
			return text[0] + text.Substring(1).PadLeft(width - 1, '0');
		}
		return text.PadLeft(width, '0');
	}

	/// <summary>"%5d" → 5；"%0d" → 0；"%1.3f" → 1。</summary>
	internal static int ParseWidth(string format)
	{
		if (string.IsNullOrEmpty(format) || format.Length < 2 || format[0] != '%')
		{
			return 0;
		}
		int end = 1;
		while (end < format.Length && char.IsDigit(format[end]))
		{
			end++;
		}
		return end > 1 && int.TryParse(format.Substring(1, end - 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int width)
			? width
			: 0;
	}

	/// <summary>"%1.3f" → 3；无小数位时取默认值。</summary>
	internal static int ParsePrecision(string format, int fallback)
	{
		if (string.IsNullOrEmpty(format))
		{
			return fallback;
		}
		int dot = format.IndexOf('.');
		if (dot < 0)
		{
			return fallback;
		}
		int end = dot + 1;
		while (end < format.Length && char.IsDigit(format[end]))
		{
			end++;
		}
		return end > dot + 1 && int.TryParse(format.Substring(dot + 1, end - dot - 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int precision)
			? precision
			: fallback;
	}

	internal static bool TryToInt(object raw, out int value)
	{
		value = 0;
		switch (raw)
		{
			case null:
				return false;
			case int intValue:
				value = intValue;
				return true;
			case long longValue:
				value = (int)longValue;
				return true;
			case double doubleValue:
				value = (int)doubleValue;
				return true;
			case float floatValue:
				value = (int)floatValue;
				return true;
			case bool boolValue:
				value = boolValue ? 1 : 0;
				return true;
			case string text:
				return int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
			default:
				try
				{
					value = Convert.ToInt32(raw, CultureInfo.InvariantCulture);
					return true;
				}
				catch (InvalidCastException)
				{
					return false;
				}
				catch (FormatException)
				{
					return false;
				}
				catch (OverflowException)
				{
					return false;
				}
		}
	}

	private static bool HasLineBreak(string text)
	{
		return !string.IsNullOrEmpty(text) && (text[text.Length - 1] == '\r' || text[text.Length - 1] == '\n');
	}

	private static bool TryGetProperty(JsonElement element, string name, out JsonElement value)
	{
		foreach (JsonProperty property in element.EnumerateObject())
		{
			if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				value = property.Value;
				return true;
			}
		}
		value = default(JsonElement);
		return false;
	}

	private static string GetString(JsonElement element, string name)
	{
		if (!TryGetProperty(element, name, out JsonElement value))
		{
			return null;
		}
		return value.ValueKind == JsonValueKind.String ? value.GetString() : null;
	}

	private static double ReadNumber(JsonElement element, string name, int fallback)
	{
		if (!TryGetProperty(element, name, out JsonElement value))
		{
			return fallback;
		}
		if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int number))
		{
			return number;
		}
		if (value.ValueKind == JsonValueKind.String
			&& int.TryParse(value.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out number))
		{
			return number;
		}
		return fallback;
	}
}
