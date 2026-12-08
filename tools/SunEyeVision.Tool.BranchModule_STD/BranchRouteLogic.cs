using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.Tool.BranchModule_STD;

/// <summary>分支路线一行：模块 ID + 条件输入值（数据源为参数 ModuleInfoList）。</summary>
internal sealed class BranchRoute
{
	internal int ModuleId;

	internal int IndexValue;
}

/// <summary>
/// 分支语义（原厂 Logic/BranchModule_STD）。
///
/// 证据：BranchModule_STD.dll（SHA-256 47e5ae68e1744c0a899d70a7f98db1723c1c4b921616b462d3b12d94a1f9ac73）
/// 执行函数 FUN_1800078f0（0x1800078f0，跨度 0x1800078f0-0x1800082a1）：
///  - VM_M_GetInt(param,"inputint",0,..) 读条件输入；读失败或值 &lt; 1 时清空路由直接返回；
///  - VM_M_GetNextModuleListEx 取后置模块 ID 列表（每项 0x244 字节，首字段为模块 ID）；
///  - 参数行表位于 this+0x58..this+0x60，行宽 0xc：+0 模块 ID、+8 条件输入值；
///  - this+0x50 == 0（按值索引）：行值 == 输入值且行 ID 在后置模块列表内 → 命中；
///  - this+0x50 == 1（按位索引）：((输入值 >> 行序号) &amp; 1) != 0 且行 ID 在后置模块列表内 → 命中；
///  - 命中项用 "ID%d;" 追加到 BranchMatch；命中列表非空 ModuStatus=1，否则 0 且 BranchMatch="No Module"；
///  - outputint 回写条件输入值（0x1800081?? VM_M_SetInt "outputint"）。
/// 参数行表语法取证：反编译 ListParam.List2Str/Str2List
/// （legacy/docs/07-工具逆向/decompiled/ModuleControls/BranchModule_STDControl/Apps.XmlParser.ParamTab/ListParam.cs:109-164）。
/// 手册：.tools/vm-manual.txt 13.14.3「分支模块」（按值索引/按位索引；输入值仅支持整数）。
///
/// 本平台执行引擎没有 IFBRANCH 路由通道（framework 全树无 NextModuleListEx 语义），
/// 因此这里只计算“哪些后置模块应当被执行”并发布到 BranchMatch，路由此处不落地。
/// </summary>
internal static class BranchRouteLogic
{
	internal const int IndexByValue = 0;

	internal const int IndexByBit = 1;

	internal const string NoRouteText = "No Module";

	/// <summary>解析 ModuleInfoList："{模块ID}#{条件输入值}$" 重复；空串返回空表。</summary>
	internal static List<BranchRoute> Parse(string text)
	{
		List<BranchRoute> rows = new List<BranchRoute>();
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
			if (parts.Length < 2)
			{
				// 行表由分支参数页整表写入；缺失字段说明参数被外部改写，按原厂 atoi 语义取默认值不中止整模块。
				continue;
			}
			if (!int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int moduleId))
			{
				continue;
			}
			rows.Add(new BranchRoute
			{
				ModuleId = moduleId,
				IndexValue = ParseIndexValue(parts[1])
			});
		}
		return rows;
	}

	/// <summary>按值索引：行值等于输入值、且行模块 ID 属于后置模块时命中（保持行表顺序）。</summary>
	internal static List<int> SelectByValue(List<BranchRoute> rows, int input, ICollection<uint> nextModuleIds)
	{
		List<int> matched = new List<int>();
		foreach (BranchRoute row in rows)
		{
			if (row.IndexValue == input && ContainsModule(nextModuleIds, row.ModuleId))
			{
				matched.Add(row.ModuleId);
			}
		}
		return matched;
	}

	/// <summary>按位索引：位序号 = 行表序号（0 起），该位为 1 且行模块 ID 属于后置模块时命中。</summary>
	internal static List<int> SelectByBit(List<BranchRoute> rows, int input, ICollection<uint> nextModuleIds)
	{
		List<int> matched = new List<int>();
		for (int index = 0; index < rows.Count; index++)
		{
			BranchRoute row = rows[index];
			if (index < 32 && ((input >> index) & 1) != 0 && ContainsModule(nextModuleIds, row.ModuleId))
			{
				matched.Add(row.ModuleId);
			}
		}
		return matched;
	}

	internal static List<int> Select(int indexUserSet, List<BranchRoute> rows, int input, ICollection<uint> nextModuleIds)
	{
		return indexUserSet == IndexByBit
			? SelectByBit(rows, input, nextModuleIds)
			: SelectByValue(rows, input, nextModuleIds);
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

	private static int ParseIndexValue(string token)
	{
		string value = token?.Trim() ?? string.Empty;
		// 按位索引模式下参数页不写具体数值，而写占位符 "N"（ListParamItem.BitValueN，见
		// legacy/.../BranchModule_STDControl/Apps.XmlParser.ParamTab/ListParamItem.cs:23-25、157）。
		if (value.Length == 0 || value == "N" || value == "Defaults")
		{
			return 0;
		}
		if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
		{
			return parsed;
		}
		throw new InvalidOperationException(
			$"分支参数 ModuleInfoList 的条件值 \"{token}\" 不是整数（允许整数、N、Defaults 或空）");
	}

	private static bool ContainsModule(ICollection<uint> nextModuleIds, int moduleId)
	{
		if (nextModuleIds == null || moduleId < 0)
		{
			return false;
		}
		foreach (uint id in nextModuleIds)
		{
			if (id == (uint)moduleId)
			{
				return true;
			}
		}
		return false;
	}
}
