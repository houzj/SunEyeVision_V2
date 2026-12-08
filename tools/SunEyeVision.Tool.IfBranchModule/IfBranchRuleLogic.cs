using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.Tool.IfBranchModule;

/// <summary>条件分支一行：条件名（=输入端口名）+ 有效值范围 + 期望判断 + 执行模块 ID。</summary>
internal sealed class IfBranchRule
{
	internal const int StateOk = 1;

	internal const int StateNg = 2;

	internal string Name = string.Empty;

	internal double Min;

	internal double Max;

	internal int State = StateOk;

	/// <summary>执行模块 ID；-1 表示参数页未选择（原厂 IfBranchDynamicIO 用 -1 表示空）。</summary>
	internal int RunModuleId = -1;
}

/// <summary>
/// 条件分支语义（原厂 Logic/IfBranchModule）。
///
/// 证据：
///  - 参数行表语法：反编译 IfBranchDynamicIO.SetParamUnit / IfBranchModuleDynamicIO.GetParam
///    （legacy/docs/07-工具逆向/decompiled/ModuleControls/IfBranchModuleControl/Apps.XmlParser.ParamTab/
///     IfBranchDynamicIO.cs:194-230、IfBranchModuleDynamicIO.cs:138-193）：
///    每行 "{条件名}:{下限}:{上限}:{判断}:{执行模块ID};"，整体 UTF-8 补尾 0（UTF8GetBytesPadZero），
///    空表写 "0"；判断枚举 OK=1、NG=2（IfBranchDynamicIO.cs:95-109）；执行模块 ID 空写 -1。
///  - IfBranchModule.dll（SHA-256 4c01db8b1be38bec2a7ebf3b0659eb0d95d532dbb6e9ae0e3bfcfda147d844a8）
///    字符串表（文件偏移）：0x10D00 "BranchMatch"、0x10D10 "ModuStatus"、0x10D1C "chOK"、0x10D24 "chNG"、
///    0x10D30 "IfBranchText"、0x10D4C "IdList"、0x10D54 "_Max"、0x10D60 "_Min"、0x10D68 "_State"。
///  - 手册 13.14.1「条件分支」：有效值范围内为 OK，否则 NG；判断项选择 OK/NG 决定执行哪条后续模块；
///    模块状态 int 0=NG / 1=OK；分支路线 string = 满足条件可执行的分支模块 ID 列表。
///
/// 路由缺口：原厂把命中的执行模块 ID 交给 VM_M_SetNextModuleListEx 由执行层落地；
/// 本平台执行引擎没有 IFBRANCH 路由，这里只计算并发布 BranchMatch / ModuStatus。
/// </summary>
internal static class IfBranchRuleLogic
{
	/// <summary>解析 IfBranchText；空表（"0"）返回空列表。</summary>
	internal static List<IfBranchRule> Parse(string text)
	{
		List<IfBranchRule> rows = new List<IfBranchRule>();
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
			if (parts.Length < 5)
			{
				// 参数页整表写入五段；缺字段说明参数被外部改写，跳过该行。
				continue;
			}
			IfBranchRule rule = new IfBranchRule
			{
				Name = parts[0],
				Min = ParseDouble(parts[1]),
				Max = ParseDouble(parts[2]),
				State = ParseInt(parts[3], IfBranchRule.StateOk),
				RunModuleId = ParseInt(parts[4], -1)
			};
			rows.Add(rule);
		}
		return rows;
	}

	/// <summary>有效值范围判定：闭区间 [Min, Max]（手册 13.14.1）；取不到值视为 NG。</summary>
	internal static bool IsInRange(IfBranchRule rule, bool hasValue, double value)
	{
		return hasValue && value >= rule.Min && value <= rule.Max;
	}

	/// <summary>
	/// 逐行判断：范围内为 OK(1)、否则 NG(2)；判断结果等于行配置的期望判断且已选执行模块时命中。
	/// 返回按行表顺序排列的执行模块 ID。
	/// </summary>
	internal static List<int> Select(List<IfBranchRule> rows, Func<string, (bool HasValue, double Value)> readValue)
	{
		List<int> matched = new List<int>();
		foreach (IfBranchRule rule in rows)
		{
			(bool hasValue, double value) = readValue(rule.Name);
			int state = IsInRange(rule, hasValue, value) ? IfBranchRule.StateOk : IfBranchRule.StateNg;
			if (rule.RunModuleId >= 0 && state == rule.State)
			{
				matched.Add(rule.RunModuleId);
			}
		}
		return matched;
	}

	/// <summary>分支路线文本：命中项逐个 "ID{id};" 连接；无命中返回空串。</summary>
	internal static string FormatBranchMatch(IReadOnlyList<int> moduleIds)
	{
		if (moduleIds == null || moduleIds.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder builder = new StringBuilder();
		foreach (int moduleId in moduleIds)
		{
			builder.Append("ID");
			builder.Append(moduleId.ToString(CultureInfo.InvariantCulture));
			builder.Append(';');
		}
		return builder.ToString();
	}

	private static double ParseDouble(string token)
	{
		return double.TryParse(token?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ? value : 0d;
	}

	private static int ParseInt(string token, int defaultValue)
	{
		return int.TryParse(token?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : defaultValue;
	}
}
