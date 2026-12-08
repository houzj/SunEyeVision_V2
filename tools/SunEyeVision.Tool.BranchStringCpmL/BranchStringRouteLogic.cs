using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.Tool.BranchStringCpmL;

/// <summary>分支字符路线一行：模块 ID + 条件字符 + 调试模式。</summary>
internal sealed class BranchStringRoute
{
	internal int ModuleId;

	internal string InputValue = string.Empty;

	internal bool DebugMode;
}

/// <summary>
/// 分支字符语义（原厂 Logic/BranchStringCpmL）。
///
/// 证据：
///  - BranchStringCpmL.dll（SHA-256 8de8fe3ca4931b8201f52a310939a7c580d2566ff5606a9a7c31033c97b0b9a2）
///    字符串表：0x21DC0 "StringA"、0x21EB0 "StringMatch"、0x21EC0 "BranchMatch"、0x21E48 "ModuStatus"、
///    0x21F28 "ModuleInfoList"、0x21FB0 "NextModuleListChange"、0x21E38 "No Module"（文件偏移）。
///    说明该模块与分支模块同族：条件文本命中后组 "ID..;" 路线串，未命中用 "No Module"。
///  - 参数行表语法：反编译 ListParamStr.List2Str / Str2List
///    （legacy/docs/07-工具逆向/decompiled/ModuleControls/BranchStringCpmLControl/Apps.XmlParser.ParamTab/ListParamStr.cs:99-140）：
///    每行 "{模块ID}#{条件字符}#{调试模式0/1}$"；条件字符长度 ≤ 30 且不含 '#'、'$'（ListParamItemStr.cs:45）。
///  - 手册 13.14.4「分支字符」：条件输入值填 OK/NG；调试模式使能后该分支不管是否匹配均会执行，
///    并可通过箭头调整前后执行顺序。
///
/// 本平台执行引擎没有 IFBRANCH 路由通道（framework 全树无 NextModuleList 语义），
/// 这里只计算可执行分支并发布 BranchMatch，路由由执行层缺失。
/// </summary>
internal static class BranchStringRouteLogic
{
	internal const string NoRouteText = "No Module";

	/// <summary>解析 ModuleInfoList："{模块ID}#{条件字符}#{调试模式}$" 重复。</summary>
	internal static List<BranchStringRoute> Parse(string text)
	{
		List<BranchStringRoute> rows = new List<BranchStringRoute>();
		if (string.IsNullOrWhiteSpace(text))
		{
			return rows;
		}
		foreach (string segment in text.Split('$'))
		{
			if (segment.Length == 0)
			{
				continue;
			}
			string[] parts = segment.Split('#');
			if (parts.Length < 3)
			{
				// 参数页整表写入三段；缺字段说明参数被外部改写，跳过该行（不中止整模块）。
				continue;
			}
			if (!int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int moduleId))
			{
				continue;
			}
			rows.Add(new BranchStringRoute
			{
				ModuleId = moduleId,
				InputValue = parts[1],
				DebugMode = parts[2].Trim() == "1"
			});
		}
		return rows;
	}

	/// <summary>
	/// 命中判定：条件字符与输入完全相等（区分大小写）或该行启用调试模式；保持行表顺序
	/// （原厂参数页用上移/下移调整执行顺序，顺序即路线顺序）。
	/// </summary>
	internal static List<int> Select(List<BranchStringRoute> rows, string input)
	{
		List<int> matched = new List<int>();
		string condition = input ?? string.Empty;
		foreach (BranchStringRoute row in rows)
		{
			if (row.DebugMode || string.Equals(row.InputValue, condition, StringComparison.Ordinal))
			{
				matched.Add(row.ModuleId);
			}
		}
		return matched;
	}

	/// <summary>分支路线文本：命中项逐个 "ID{id};" 连接；无命中返回空串（调用方替换为 "No Module"）。</summary>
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
}
