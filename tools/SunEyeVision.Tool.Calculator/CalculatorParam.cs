using System;
using System.Text.Json;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.Calculator;

/// <summary>
/// 计算器参数对象（原厂 CalculatorModuleCs 的 <c>CalculatorParam : CModuleParamBase</c>）。
/// 原件构造只建立 <c>new ParamItem(this, "command#restvalue")</c>
/// （artifacts/decompile/Calculation-Calculator/CalculatorModuleCs.decompiled.cs:150-154），
/// 其余变量项不是固定参数，而是由参数页按 <c>command#data</c> 命令逐项下发的动态参数
/// （同文件 180-235、323-325 的 JSON 结构）。本类只保留命令名常量。
/// </summary>
public class CalculatorParam : CModuleParamBase
{
	public const string ResetValueCommand = "command#restvalue";

	public const string StartCommand = "command#start";

	public const string DataCommand = "command#data";

	public const string IoCommand = "command#io";

	public const string LargeStartCommand = "command#large#start";

	public const string LargeIngCommand = "command#large#ing";

	public const string LargeEndCommand = "command#large#end";

	public CalculatorParam(uint moduleId)
		: base(moduleId)
	{
	}
}

/// <summary>
/// 一个计算变量项。字段顺序/名称照原厂 JSON 结构
/// （CalculatorModuleCs.decompiled.cs:323：<c>{"Name":"var0","Expression":"0","Initial":0.000000,
/// "Summation":0,"Index":0,"Type":"float"}</c>）。
/// </summary>
public class CalculatorItem
{
	public string Name { get; set; } = "var0";

	public string Expression { get; set; } = "0";

	public double Initial { get; set; }

	public bool Summation { get; set; }

	public int Index { get; set; }

	public string Type { get; set; } = "float";

	public string RemarkInfo { get; set; } = string.Empty;

	public static CalculatorItem FromJson(string json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			throw new InvalidOperationException("计算器变量项 JSON 为空");
		}
		using JsonDocument document = JsonDocument.Parse(json);
		JsonElement root = document.RootElement;
		if (root.ValueKind != JsonValueKind.Object)
		{
			throw new InvalidOperationException("计算器变量项 JSON 不是对象：" + json);
		}
		CalculatorItem item = new CalculatorItem
		{
			Name = ReadString(root, "Name", "var0"),
			Expression = ReadString(root, "Expression", "0"),
			Type = ReadString(root, "Type", "float"),
			RemarkInfo = ReadString(root, "RemarkInfo", string.Empty),
			Initial = ReadDouble(root, "Initial", 0d),
			Index = (int)ReadDouble(root, "Index", 0d),
			Summation = ReadBool(root, "Summation")
		};
		item.Normalize();
		return item;
	}

	public string ToJson()
	{
		return "{\"Name\":" + Quote(Name)
			+ ",\"Expression\":" + Quote(Expression)
			+ ",\"Initial\":" + Initial.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture)
			+ ",\"Summation\":" + (Summation ? "true" : "false")
			+ ",\"Index\":" + Index.ToString(System.Globalization.CultureInfo.InvariantCulture)
			+ ",\"Type\":" + Quote(Type)
			+ ",\"RemarkInfo\":" + Quote(RemarkInfo ?? string.Empty)
			+ "}";
	}

	private static string Quote(string value)
	{
		return "\"" + (value ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
	}

	private static string ReadString(JsonElement root, string name, string fallback)
	{
		if (!root.TryGetProperty(name, out JsonElement element) || element.ValueKind == JsonValueKind.Null)
		{
			return fallback;
		}
		return element.ValueKind == JsonValueKind.String ? element.GetString() : element.GetRawText();
	}

	private static double ReadDouble(JsonElement root, string name, double fallback)
	{
		if (!root.TryGetProperty(name, out JsonElement element) || element.ValueKind == JsonValueKind.Null)
		{
			return fallback;
		}
		if (element.ValueKind == JsonValueKind.Number && element.TryGetDouble(out double value))
		{
			return value;
		}
		if (element.ValueKind == JsonValueKind.String
			&& double.TryParse(element.GetString(), System.Globalization.NumberStyles.Float,
				System.Globalization.CultureInfo.InvariantCulture, out double parsed))
		{
			return parsed;
		}
		return fallback;
	}

	private static bool ReadBool(JsonElement root, string name)
	{
		if (!root.TryGetProperty(name, out JsonElement element) || element.ValueKind == JsonValueKind.Null)
		{
			return false;
		}
		if (element.ValueKind == JsonValueKind.True)
		{
			return true;
		}
		if (element.ValueKind == JsonValueKind.False)
		{
			return false;
		}
		if (element.ValueKind == JsonValueKind.Number && element.TryGetDouble(out double number))
		{
			return number != 0d;
		}
		if (element.ValueKind == JsonValueKind.String)
		{
			return bool.TryParse(element.GetString(), out bool value) && value;
		}
		return false;
	}

	private void Normalize()
	{
		if (string.IsNullOrWhiteSpace(Type))
		{
			Type = "float";
		}
		switch (Type)
		{
			case "float":
			case "int":
			case "string":
			case "POINT":
				break;
			default:
				throw new NotSupportedException($"计算器变量类型 {Type} 未取证，未实现（原厂类型集合见 CalculatorModuleControl.decompiled.cs:886、970-990）。");
		}
		if (string.IsNullOrEmpty(RemarkInfo))
		{
			RemarkInfo = string.Empty;
		}
	}
}
