using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.Tool.DataFilterModule;

internal sealed class FilterInputRow
{
	internal string Name;

	internal string ValueType = "int";

	internal string Source;
}

internal sealed class FilterGroup
{
	internal string Name;

	internal int GroupId;
}

internal sealed class FilterCondition
{
	internal string Name;

	internal string ValueType = "int";

	internal double Low;

	internal double High;

	internal int GroupId;

	internal int ConditionId;
}

/// <summary>
/// 数据筛选参数解析。格式取证（反编译 DataFilterConfig.SetParamUnitInput/Group/Condition）：
/// InputText     "{名称}:{类型}:{数据源};"
/// GroupText     "%{组名}%:{组ID};"
/// ConditionText "%{条件名}%:{类型}:{下限}:{上限}:{组ID}:{条件ID};"
/// </summary>
internal static class DataFilterRows
{
	internal const string InputKey = "InputText";
	internal const string GroupKey = "GroupText";
	internal const string ConditionKey = "ConditionText";

	internal static List<FilterInputRow> ParseInput(byte[] raw)
	{
		List<FilterInputRow> rows = new List<FilterInputRow>();
		foreach (string line in Split(raw))
		{
			string[] parts = line.Split(':');
			if (parts.Length < 3 || parts[0].Length == 0)
			{
				continue;
			}
			rows.Add(new FilterInputRow
			{
				Name = parts[0],
				ValueType = parts[1].Length == 0 ? "int" : parts[1],
				Source = parts[2]
			});
		}
		return rows;
	}

	internal static List<FilterGroup> ParseGroups(byte[] raw)
	{
		List<FilterGroup> groups = new List<FilterGroup>();
		foreach (string line in Split(raw))
		{
			string[] parts = line.Split(':');
			if (parts.Length != 2)
			{
				continue;
			}
			string name = parts[0].Replace("%", string.Empty);
			if (name.Length == 0
				|| !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
			{
				continue;
			}
			groups.Add(new FilterGroup { Name = name, GroupId = id });
		}
		return groups;
	}

	internal static List<FilterCondition> ParseConditions(byte[] raw)
	{
		List<FilterCondition> conditions = new List<FilterCondition>();
		foreach (string line in Split(raw))
		{
			string[] parts = line.Split(':');
			if (parts.Length != 6)
			{
				continue;
			}
			string name = parts[0].Replace("%", string.Empty);
			if (name.Length == 0
				|| !double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double low)
				|| !double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double high)
				|| !int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int groupId)
				|| !int.TryParse(parts[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out int conditionId))
			{
				continue;
			}
			conditions.Add(new FilterCondition
			{
				Name = name,
				ValueType = parts[1].Length == 0 ? "int" : parts[1],
				Low = low,
				High = high,
				GroupId = groupId,
				ConditionId = conditionId
			});
		}
		return conditions;
	}

	/// <summary>
	/// 原厂 SizeJudge 的条件名解析：取最后一个 '.' 之后、'[' 之前的参数名
	/// （条件内容形如 "1.Blob分析1.面积[0]"，取其 "%面积%" 定位数据项）。
	/// </summary>
	internal static string ResolveRowName(string conditionName)
	{
		string text = conditionName.Replace("%", string.Empty);
		int dot = text.LastIndexOf('.');
		int bracket = text.IndexOf('[', dot + 1);
		if (dot >= 0)
		{
			int end = bracket > dot ? bracket : text.Length;
			return text.Substring(dot + 1, end - dot - 1);
		}
		if (bracket > 0)
		{
			return text.Substring(0, bracket);
		}
		return text;
	}

	private static IEnumerable<string> Split(byte[] raw)
	{
		if (raw == null || raw.Length == 0)
		{
			yield break;
		}
		string text = Encoding.UTF8.GetString(raw);
		int zero = text.IndexOf('\0');
		if (zero >= 0)
		{
			text = text.Substring(0, zero);
		}
		foreach (string line in text.Split(';'))
		{
			if (line.Length > 0)
			{
				yield return line;
			}
		}
	}
}
