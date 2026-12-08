using System;
using System.Collections.Generic;
using System.Globalization;

namespace SunEyeVision.Tool.IfModule;

/// <summary>条件检测一行：条件名（=输入端口名）+ 有效值范围 + 注释。</summary>
internal sealed class IfConditionRule
{
	internal string Name = string.Empty;

	internal double Min;

	internal double Max;

	internal string Remark = string.Empty;
}

/// <summary>条件检测逐项结果：状态 1/0 与文本 OK/NG（手册 13.14.2「条件项结果/条件项状态」）。</summary>
internal readonly struct IfConditionOutcome
{
	internal IfConditionOutcome(bool ok)
	{
		Ok = ok;
	}

	internal bool Ok { get; }

	internal string Text => Ok ? IfConditionLogic.OkText : IfConditionLogic.NgText;

	internal int Status => Ok ? 1 : 0;
}

/// <summary>
/// 条件检测语义（原厂 Logic/IfModule）。
///
/// 证据：
///  - 参数行表语法：反编译 IfDynamicIO.SetParamUnit / IfModuleDynamicIO.GetParam
///    （legacy/docs/07-工具逆向/decompiled/ModuleControls/IfModuleControl/Apps.XmlParser.ParamTab/
///     IfDynamicIO.cs:304-339、IfModuleDynamicIO.cs:193-251）：
///    每行 "{条件名}:{下限}:{上限}:{注释};"，整体 UTF-8 补尾 0（UTF8GetBytesPadZero），空表写 "0"；
///    注释不可包含 ':' 或 ';'（IfDynamicIO.cs:287-291），故四段切分无歧义。
///  - 判断方式：IfModuleAlgorithmTab.xml `Enumeration_IfModule Name="LogicalMode"`，
///    And(1)=全部、Or(2)=任意，默认 1；参数默认值见 IfModuleAlgorithm.xml。
///  - IfModule.dll（SHA-256 1594ad9652d50448a80133f51d1cca21b944ea5cb0cd9ee4be6864f4d2571a6b）字符串表（文件偏移）：
///    0x112A0 "IfItemResult"、0x112B0 "IfItemStatus"、0x112D0 "ModuStatus"、0x112E0 "NIfResult"、
///    0x112F0 "StrResult"、0x112FC "chOK"、0x11304 "chNG"、0x11310 "LogicalMode"、0x1131C "IFText"。
///  - 手册 13.14.2：任意=条件按逻辑或、全部=按逻辑与；结果(STRING) 全 OK 则 OK，否则 NG；
///    结果(INT) 与结果(STRING) 对应；条件项结果/状态为逐项数组。
///  - 手册 13.14.2 说明：有效值范围小数位数由 IfModuleAlgorithmTab.xml 的 DecimalDigits 控制。
/// </summary>
internal static class IfConditionLogic
{
	internal const string OkText = "OK";

	internal const string NgText = "NG";

	internal const int ModeAll = 1;

	internal const int ModeAny = 2;

	/// <summary>解析 IFText；空表（"0"）返回空列表。</summary>
	internal static List<IfConditionRule> Parse(string text)
	{
		List<IfConditionRule> rows = new List<IfConditionRule>();
		if (string.IsNullOrWhiteSpace(text))
		{
			return rows;
		}
		string body = text.TrimEnd('\0');
		if (body.Trim() == "0")
		{
			return rows;
		}
		foreach (string segment in body.Split(';'))
		{
			if (segment.Length == 0)
			{
				continue;
			}
			string[] parts = segment.Split(':');
			if (parts.Length < 4)
			{
				// 参数页整表写入四段；缺字段说明参数被外部改写，跳过该行。
				continue;
			}
			rows.Add(new IfConditionRule
			{
				Name = parts[0],
				Min = ParseDouble(parts[1]),
				Max = ParseDouble(parts[2]),
				Remark = parts[3]
			});
		}
		return rows;
	}

	/// <summary>逐项判定：闭区间 [Min, Max] 内为 OK；取不到值按 NG（不中止整模块）。</summary>
	internal static List<IfConditionOutcome> Evaluate(List<IfConditionRule> rows, Func<string, (bool HasValue, double Value)> readValue)
	{
		List<IfConditionOutcome> outcomes = new List<IfConditionOutcome>(rows.Count);
		foreach (IfConditionRule rule in rows)
		{
			(bool hasValue, double value) = readValue(rule.Name);
			bool ok = hasValue && value >= rule.Min && value <= rule.Max;
			outcomes.Add(new IfConditionOutcome(ok));
		}
		return outcomes;
	}

	/// <summary>汇总：全部=逻辑与，任意=逻辑或；空条件表按 NG（原厂空表无项可满足）。</summary>
	internal static bool Aggregate(int logicalMode, IReadOnlyList<IfConditionOutcome> outcomes)
	{
		if (outcomes == null || outcomes.Count == 0)
		{
			return false;
		}
		if (logicalMode == ModeAny)
		{
			foreach (IfConditionOutcome outcome in outcomes)
			{
				if (outcome.Ok)
				{
					return true;
				}
			}
			return false;
		}
		foreach (IfConditionOutcome outcome in outcomes)
		{
			if (!outcome.Ok)
			{
				return false;
			}
		}
		return true;
	}

	internal static int ParseLogicalMode(string text)
	{
		return int.TryParse(text?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int mode) ? mode : ModeAll;
	}

	private static double ParseDouble(string token)
	{
		return double.TryParse(token?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ? value : 0d;
	}
}
