using System;
using System.Collections.Generic;
using System.Globalization;

namespace SunEyeVision.Tool.DataClassificationModule;

/// <summary>数据分类的一行数据（模块自身输入行）：名称 + 类型 + 订阅源路径。</summary>
internal sealed class ClassificationField
{
	internal string Name = string.Empty;

	internal string ValueType = string.Empty;

	internal string SourcePath = string.Empty;
}

/// <summary>一个判断条件：订阅参数 + 类型 + 范围 [Low, High] + 所属条件组/条件序号。</summary>
internal sealed class ClassificationCondition
{
	internal string IoName = string.Empty;

	internal string TypeName = "int";

	internal double Low;

	internal double High;

	internal int GroupId;

	internal int ConditionId;

	/// <summary>在范围内为满足（原厂 IntegerBettween / FloatBettween 区间判定）。</summary>
	internal bool IsSatisfied(double value)
	{
		return value >= Low && value <= High;
	}
}

/// <summary>一个条件组：组内判断条件之间为“且”（原厂 ConditionText 同组多条即且）。</summary>
internal sealed class ClassificationConditionGroup
{
	internal string Name = string.Empty;

	internal int GroupId;

	internal readonly List<ClassificationCondition> Conditions = new List<ClassificationCondition>();

	internal bool IsSatisfied(IReadOnlyDictionary<string, double[]> columns, int index)
	{
		// 空组不成立：原厂未配置判断条件时该组无输出。
		if (Conditions.Count == 0)
		{
			return false;
		}
		foreach (ClassificationCondition condition in Conditions)
		{
			if (!columns.TryGetValue(condition.IoName, out double[] column))
			{
				throw new InvalidOperationException(
					$"数据分类条件订阅的参数 \"{condition.IoName}\" 不在数据输入页的行里");
			}
			if (!condition.IsSatisfied(column[index]))
			{
				return false;
			}
		}
		return true;
	}
}

/// <summary>一个分类：组之间为“或”（用户手册 13.14.19）。</summary>
internal sealed class ClassificationClass
{
	internal string Name = string.Empty;

	internal readonly List<ClassificationConditionGroup> Groups = new List<ClassificationConditionGroup>();

	internal bool IsSatisfied(IReadOnlyDictionary<string, double[]> columns, int index)
	{
		foreach (ClassificationConditionGroup group in Groups)
		{
			if (group.IsSatisfied(columns, index))
			{
				return true;
			}
		}
		return false;
	}
}

/// <summary>
/// 数据分类语义（原厂 Logic/DataClassificationModule）。
///
/// 参数通道（反编译 DataClassificationParam / DataClassificationConfig）：
///   InputText     = "{行名}:{类型}:{订阅路径};"…                     （DataClassificationConfig.SetInputText）
///   IsIncompatible= "1"/"0"（开启互斥：数据只进第一个满足的分类）      （SetIsIncompatible）
///   ClassText     = "{分类名}:{序号};"…                              （SetClassification）
///   GroupText     = "{组名}:{组号}:{分类名};"…                        （GetParamUnit 读回格式，见下）
///   ConditionText = "%{订阅路径}%:{类型}:{下限}:{上限}:{组号}:{条件号}:{分类名};"…（SetConditionItem + 读回格式）
///
/// 注意：反编译的 SetConditionGroup/SetConditionItem 写出的条目省略了分类名（只写 组名:组号; / 6 段条件），
/// 而 GetParamUnit 读回要求 3 段组条目与 7 段条件条目（末段为分类名）。本解析器两种都接受：
/// 缺分类名时归到最近一次出现的“分类名;”前缀行（SetConditionGroup 写出的首行）。
///
/// 判定（用户手册 13.14.19）：分类内条件组之间“或”，组内判断条件之间“且”，
/// 判断条件为 Int/Float 范围（在范围内满足）；互斥开启时数据只加入第一个满足的分类。
/// </summary>
internal static class DataClassificationLogic
{
	internal const int MaxFieldCount = 10;

	internal const int MaxClassCount = 10;

	internal const int MaxGroupCount = 10;

	internal const int MaxConditionCount = 10;

	/// <summary>解析 InputText："{行名}:{类型}:{订阅路径};"。</summary>
	internal static List<ClassificationField> ParseInputText(string text)
	{
		List<ClassificationField> fields = new List<ClassificationField>();
		if (string.IsNullOrEmpty(text))
		{
			return fields;
		}
		foreach (string entry in text.Split(';'))
		{
			if (string.IsNullOrWhiteSpace(entry))
			{
				continue;
			}
			int first = entry.IndexOf(':');
			if (first <= 0)
			{
				throw new InvalidOperationException($"数据分类数据行 \"{entry}\" 缺少名称/类型分隔符（InputText 格式 名称:类型:订阅路径）");
			}
			int second = entry.IndexOf(':', first + 1);
			string name = entry.Substring(0, first).Trim();
			string type = (second < 0 ? entry.Substring(first + 1) : entry.Substring(first + 1, second - first - 1)).Trim();
			string path = second < 0 ? string.Empty : entry.Substring(second + 1).Trim();
			fields.Add(new ClassificationField
			{
				Name = name,
				ValueType = type,
				SourcePath = path
			});
		}
		if (fields.Count > MaxFieldCount)
		{
			throw new InvalidOperationException($"数据分类数据行数 {fields.Count} 超过上限 {MaxFieldCount}");
		}
		return fields;
	}

	/// <summary>解析 ClassText："{分类名}:{序号};"（顺序即优先级，从上到下依次降低）。</summary>
	internal static List<ClassificationClass> ParseClassText(string text)
	{
		List<ClassificationClass> classes = new List<ClassificationClass>();
		if (string.IsNullOrEmpty(text))
		{
			return classes;
		}
		foreach (string entry in text.Split(';'))
		{
			if (string.IsNullOrWhiteSpace(entry))
			{
				continue;
			}
			string[] parts = entry.Split(':');
			if (parts.Length != 2)
			{
				throw new InvalidOperationException($"数据分类分类项 \"{entry}\" 字段数 {parts.Length} 不等于 2（ClassText 格式 分类名:序号）");
			}
			string name = parts[0].Trim();
			if (name.Length == 0)
			{
				throw new InvalidOperationException($"数据分类分类项 \"{entry}\" 名称为空");
			}
			classes.Add(new ClassificationClass { Name = name });
		}
		if (classes.Count > MaxClassCount)
		{
			throw new InvalidOperationException($"数据分类分类数 {classes.Count} 超过上限 {MaxClassCount}");
		}
		return classes;
	}

	/// <summary>解析 GroupText："{组名}:{组号}:{分类名};" 或 "{组名}:{组号};"（沿用上一个分类名）。</summary>
	internal static void ParseGroupText(string text, List<ClassificationClass> classes)
	{
		if (string.IsNullOrEmpty(text) || classes.Count == 0)
		{
			return;
		}
		string currentClassName = null;
		foreach (string entry in text.Split(';'))
		{
			if (string.IsNullOrWhiteSpace(entry))
			{
				continue;
			}
			string[] parts = entry.Split(':');
			if (parts.Length == 1)
			{
				// SetConditionGroup 写出的分类前缀行（"分类名;"）。
				currentClassName = parts[0].Trim();
				continue;
			}
			if (parts.Length != 2 && parts.Length != 3)
			{
				throw new InvalidOperationException($"数据分类条件组 \"{entry}\" 字段数 {parts.Length} 不在 2/3（GroupText 格式 组名:组号[:分类名]）");
			}
			string groupName = parts[0].Trim();
			if (!int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int groupId))
			{
				throw new InvalidOperationException($"数据分类条件组 \"{entry}\" 的组号 \"{parts[1]}\" 不是整数");
			}
			if (parts.Length == 3)
			{
				currentClassName = parts[2].Trim();
			}
			ClassificationClass owner = FindClass(classes, currentClassName, entry);
			if (owner.Groups.Count >= MaxGroupCount)
			{
				throw new InvalidOperationException($"数据分类 \"{owner.Name}\" 的条件组数超过上限 {MaxGroupCount}");
			}
			owner.Groups.Add(new ClassificationConditionGroup
			{
				Name = groupName,
				GroupId = groupId
			});
		}
	}

	/// <summary>解析 ConditionText：7 段（带分类名）或 6 段（沿用上一个分类名）。</summary>
	internal static void ParseConditionText(string text, List<ClassificationClass> classes)
	{
		if (string.IsNullOrEmpty(text) || classes.Count == 0)
		{
			return;
		}
		string currentClassName = null;
		foreach (string entry in text.Split(';'))
		{
			if (string.IsNullOrWhiteSpace(entry))
			{
				continue;
			}
			string[] parts = entry.Split(':');
			if (parts.Length == 1)
			{
				currentClassName = parts[0].Trim();
				continue;
			}
			if (parts.Length != 6 && parts.Length != 7)
			{
				throw new InvalidOperationException(
					$"数据分类判断条件 \"{entry}\" 字段数 {parts.Length} 不在 6/7（ConditionText 格式 %订阅路径%:类型:下限:上限:组号:条件号[:分类名]）");
			}
			string key = parts[0].Trim();
			if (key.Length >= 2 && key[0] == '%' && key[key.Length - 1] == '%')
			{
				key = key.Substring(1, key.Length - 2);
			}
			string ioName = ExtractIoName(key);
			if (ioName.Length == 0)
			{
				throw new InvalidOperationException($"数据分类判断条件 \"{entry}\" 未订阅判断参数");
			}
			string typeName = parts[1].Trim();
			if (!double.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double low))
			{
				throw new InvalidOperationException($"数据分类判断条件 \"{entry}\" 的下限 \"{parts[2]}\" 不是数值");
			}
			if (!double.TryParse(parts[3].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double high))
			{
				throw new InvalidOperationException($"数据分类判断条件 \"{entry}\" 的上限 \"{parts[3]}\" 不是数值");
			}
			if (!int.TryParse(parts[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int groupId))
			{
				throw new InvalidOperationException($"数据分类判断条件 \"{entry}\" 的组号 \"{parts[4]}\" 不是整数");
			}
			if (!int.TryParse(parts[5].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int conditionId))
			{
				throw new InvalidOperationException($"数据分类判断条件 \"{entry}\" 的条件号 \"{parts[5]}\" 不是整数");
			}
			if (parts.Length == 7)
			{
				currentClassName = parts[6].Trim();
			}
			ClassificationClass owner = FindClass(classes, currentClassName, entry);
			ClassificationConditionGroup group = FindGroup(owner, groupId, entry);
			if (group.Conditions.Count >= MaxConditionCount)
			{
				throw new InvalidOperationException($"数据分类条件组 \"{group.Name}\" 的判断条件数超过上限 {MaxConditionCount}");
			}
			group.Conditions.Add(new ClassificationCondition
			{
				IoName = ioName,
				TypeName = typeName,
				Low = low,
				High = high,
				GroupId = groupId,
				ConditionId = conditionId
			});
		}
	}

	/// <summary>解析 IsIncompatible：开启互斥时数据只加入第一个满足的分类（手册 13.14.19）。</summary>
	internal static bool ParseIsIncompatible(string text)
	{
		return !string.IsNullOrEmpty(text) && text.Trim() == "1";
	}

	/// <summary>订阅路径取端口名：最后一个 '.' 之后、第一个 '[' 之前（与排序模块同口径）。</summary>
	internal static string ExtractIoName(string keyPath)
	{
		if (string.IsNullOrEmpty(keyPath))
		{
			return string.Empty;
		}
		int dot = keyPath.LastIndexOf('.');
		int bracket = keyPath.IndexOf('[');
		int start = dot + 1;
		int end = bracket < 0 ? keyPath.Length : bracket;
		if (end <= start)
		{
			return keyPath.Trim();
		}
		return keyPath.Substring(start, end - start).Trim();
	}

	/// <summary>
	/// 逐项分类：返回每个分类命中的下标（按数据项顺序）。
	/// 互斥时某项只进第一个满足的分类（分类列表顺序即优先级）。
	/// </summary>
	internal static Dictionary<string, List<int>> Classify(
		IReadOnlyList<ClassificationClass> classes,
		bool exclusive,
		IReadOnlyDictionary<string, double[]> columns,
		int count)
	{
		Dictionary<string, List<int>> result = new Dictionary<string, List<int>>(StringComparer.Ordinal);
		foreach (ClassificationClass item in classes)
		{
			result[item.Name] = new List<int>();
		}
		for (int index = 0; index < count; index++)
		{
			foreach (ClassificationClass item in classes)
			{
				if (!item.IsSatisfied(columns, index))
				{
					continue;
				}
				result[item.Name].Add(index);
				if (exclusive)
				{
					break;
				}
			}
		}
		return result;
	}

	private static ClassificationClass FindClass(List<ClassificationClass> classes, string className, string entry)
	{
		if (string.IsNullOrEmpty(className))
		{
			if (classes.Count == 1)
			{
				return classes[0];
			}
			throw new InvalidOperationException($"数据分类条目 \"{entry}\" 未标明所属分类，且方案里有 {classes.Count} 个分类");
		}
		foreach (ClassificationClass item in classes)
		{
			if (string.Equals(item.Name, className, StringComparison.Ordinal))
			{
				return item;
			}
		}
		throw new InvalidOperationException($"数据分类条目 \"{entry}\" 所属分类 \"{className}\" 不在 ClassText 里");
	}

	private static ClassificationConditionGroup FindGroup(ClassificationClass owner, int groupId, string entry)
	{
		foreach (ClassificationConditionGroup group in owner.Groups)
		{
			if (group.GroupId == groupId)
			{
				return group;
			}
		}
		throw new InvalidOperationException($"数据分类判断条件 \"{entry}\" 的组号 {groupId} 在分类 \"{owner.Name}\" 的 GroupText 里不存在");
	}
}
