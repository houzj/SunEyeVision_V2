using System;
using System.Collections.Generic;
using System.Globalization;

namespace SunEyeVision.Tool.DataSortModule;

/// <summary>数据排序一行（模块自身输出行）：名称 + 类型 + 订阅源路径。</summary>
internal sealed class DataSortRow
{
	internal string Name = string.Empty;

	internal string ValueType = string.Empty;

	internal string SourcePath = string.Empty;
}

/// <summary>数据排序一条排序规则：订阅参数路径 + 排序类型 + 序号 + 参数类型名。</summary>
internal sealed class DataSortRule
{
	internal string KeyPath = string.Empty;

	/// <summary>0=顺序/顺时针，1=倒序/逆时针（原厂 SelectedSortTypeIndex，比较器按此取升/降）。</summary>
	internal int SortType;

	internal int RuleId;

	internal string TypeName = string.Empty;
}

/// <summary>排序键的取值形态（原厂 CMyAlgorithmManager::JudgeSortType + UpdateSortLineName 的 fieldType）。</summary>
internal enum SortFieldKind
{
	Int = 0,
	Float = 1,
	Point = 2
}

/// <summary>
/// 一条规则展开后的键列。int/float 规则只有数值列；point 规则额外需要 x/y 与算出的象限/斜率。
/// 证据：DataSortModule.dll FUN_18000c580（UpdateCollectAndRule，0x18000c580）按规则 fieldType 取
/// 1 个或 4 个 IO 数据列，point 规则算质心 + 象限 + 斜率。
/// </summary>
internal sealed class SortKeyColumn
{
	internal SortFieldKind Kind;

	internal bool Descending;

	internal int[] IntValues;

	internal float[] FloatValues;

	internal float[] Xs;

	internal float[] Ys;

	internal int[] Quadrants;

	internal float[] Slopes;
}

/// <summary>
/// 数据排序语义（原厂 Logic/DataSortModule）。
///
/// 参数通道（反编译 DataSortParam/DataSortConfig）：
///   InputText = "{行名}:{类型}:{订阅路径};"…      （DataSortConfig.SetSortParam）
///   SortText  = "%{订阅路径}%:{排序类型}:{序号}:{类型名};"…（DataSortConfig.SetSortConfig）
///
/// 排序语义（DataSortModule.dll）：
///   Process 0x18000bac0 = GetInputData → UpdateCollectAndRule(0x18000c580) → ProcessAlg(0x18000bdf0) → ProcessOutput；
///   ProcessAlg 建 0..N-1 下标数组，用插入排序（FUN_180015b20）配比较器 FUN_18000bf80 求排列，
///   同一排列应用到所有数据列（CheckDataNum 0x18000ebd0 要求各列长度一致，否则 0xE000030B）。
///   比较器（FUN_18000bf80）：int/float 按值升序（类型 0）/降序（类型 1）；
///   point 先比象限再比斜率，且 0=象限降序+斜率降序、1=象限升序+斜率升序。
///   point 的键：以该规则点集质心为原点，dx=x-cx、dy=y-cy；
///   象限：dx<=0 ? (dy>=0?4:3) : (dy<=0?2:1)；斜率 dy/dx，dx==0 记 float.MaxValue。
/// </summary>
internal static class DataSortLogic
{
	internal const int MaxRowCount = 10;

	internal const int MaxRuleCount = 10;

	/// <summary>解析 InputText："{行名}:{类型}:{订阅路径};"（订阅路径可含 ':'，按前两段切分）。</summary>
	internal static List<DataSortRow> ParseInputText(string text)
	{
		List<DataSortRow> rows = new List<DataSortRow>();
		if (string.IsNullOrEmpty(text))
		{
			return rows;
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
				throw new InvalidOperationException($"数据排序数据行 \"{entry}\" 缺少名称/类型分隔符（InputText 格式 名称:类型:订阅路径）");
			}
			int second = entry.IndexOf(':', first + 1);
			string name = entry.Substring(0, first).Trim();
			string type = (second < 0 ? entry.Substring(first + 1) : entry.Substring(first + 1, second - first - 1)).Trim();
			string path = second < 0 ? string.Empty : entry.Substring(second + 1).Trim();
			if (name.Length == 0)
			{
				throw new InvalidOperationException($"数据排序数据行 \"{entry}\" 名称为空");
			}
			rows.Add(new DataSortRow
			{
				Name = name,
				ValueType = type,
				SourcePath = path
			});
		}
		if (rows.Count > MaxRowCount)
		{
			throw new InvalidOperationException($"数据排序数据行数 {rows.Count} 超过上限 {MaxRowCount}");
		}
		return rows;
	}

	/// <summary>解析 SortText："%{订阅路径}%:{排序类型}:{序号}:{类型名};"。</summary>
	internal static List<DataSortRule> ParseSortText(string text)
	{
		List<DataSortRule> rules = new List<DataSortRule>();
		if (string.IsNullOrEmpty(text))
		{
			return rules;
		}
		foreach (string entry in text.Split(';'))
		{
			if (string.IsNullOrWhiteSpace(entry))
			{
				continue;
			}
			string[] parts = entry.Split(':');
			if (parts.Length != 4)
			{
				throw new InvalidOperationException($"数据排序规则 \"{entry}\" 字段数 {parts.Length} 不等于 4（SortText 格式 %订阅路径%:排序类型:序号:类型名）");
			}
			string key = parts[0].Trim();
			if (key.Length >= 2 && key[0] == '%' && key[key.Length - 1] == '%')
			{
				key = key.Substring(1, key.Length - 2);
			}
			if (key.Length == 0)
			{
				// 原厂 UpdateCollectAndRule：键为 "%%"（未订阅）时置位后 Process 返回 0xE000031B。
				throw new InvalidOperationException("数据排序规则未订阅排序参数（SortText 中键为空）");
			}
			if (!int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int sortType))
			{
				throw new InvalidOperationException($"数据排序规则 \"{entry}\" 的排序类型 \"{parts[1]}\" 不是整数");
			}
			if (!int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int ruleId))
			{
				throw new InvalidOperationException($"数据排序规则 \"{entry}\" 的序号 \"{parts[2]}\" 不是整数");
			}
			rules.Add(new DataSortRule
			{
				KeyPath = key,
				SortType = sortType,
				RuleId = ruleId,
				TypeName = parts[3].Trim()
			});
		}
		if (rules.Count > MaxRuleCount)
		{
			throw new InvalidOperationException($"数据排序规则数 {rules.Count} 超过上限 {MaxRuleCount}");
		}
		return rules;
	}

	/// <summary>
	/// 从订阅路径取端口名：原厂 UpdateCollectAndRule 取最后一个 '.' 之后、第一个 '[' 之前的片段
	/// （例 "DataSortModule.out[]" → "out"；"Match.pointx[]" → "pointx"）。
	/// </summary>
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

	/// <summary>按类型名判定排序键形态：int→0、float→1、其余按 point 处理（原厂 UpdateSortLineName）。</summary>
	internal static SortFieldKind ResolveKind(string typeName)
	{
		if (string.Equals(typeName, "int", StringComparison.OrdinalIgnoreCase))
		{
			return SortFieldKind.Int;
		}
		if (string.Equals(typeName, "float", StringComparison.OrdinalIgnoreCase))
		{
			return SortFieldKind.Float;
		}
		return SortFieldKind.Point;
	}

	/// <summary>point 规则的键：质心为原点算象限与斜率（原厂 FUN_18000c580 逐点循环）。</summary>
	internal static void ComputePointKeys(float[] xs, float[] ys, out int[] quadrants, out float[] slopes)
	{
		if (xs == null || ys == null)
		{
			throw new ArgumentNullException(nameof(xs));
		}
		if (xs.Length != ys.Length)
		{
			throw new InvalidOperationException($"数据排序 point 规则的 x/y 列长度不一致（{xs.Length} vs {ys.Length}）");
		}
		int count = xs.Length;
		quadrants = new int[count];
		slopes = new float[count];
		double sumX = 0.0;
		double sumY = 0.0;
		for (int i = 0; i < count; i++)
		{
			sumX += xs[i];
			sumY += ys[i];
		}
		float centerX = count == 0 ? 0f : (float)(sumX / count);
		float centerY = count == 0 ? 0f : (float)(sumY / count);
		for (int j = 0; j < count; j++)
		{
			float dx = xs[j] - centerX;
			float dy = ys[j] - centerY;
			if (dx <= 0f)
			{
				quadrants[j] = ((dy >= 0f) ? 1 : 0) + 3;
			}
			else
			{
				quadrants[j] = ((dy <= 0f) ? 1 : 0) + 1;
			}
			slopes[j] = dx == 0f ? float.MaxValue : dy / dx;
		}
	}

	/// <summary>
	/// 求排序排列（稳定插入排序，比较器逐条规则比较，规则间为“前一规则相等时用后一规则”）。
	/// 比较器语义见类注释（原厂 FUN_18000bf80）。
	/// </summary>
	internal static int[] BuildPermutation(IReadOnlyList<SortKeyColumn> columns, int count)
	{
		int[] order = new int[count];
		for (int i = 0; i < count; i++)
		{
			order[i] = i;
		}
		if (count <= 1 || columns == null || columns.Count == 0)
		{
			return order;
		}
		for (int i = 1; i < count; i++)
		{
			int value = order[i];
			int j = i;
			while (j > 0 && LessThan(columns, value, order[j - 1]))
			{
				order[j] = order[j - 1];
				j--;
			}
			order[j] = value;
		}
		return order;
	}

	/// <summary>比较器：a 是否排在 b 前（原厂 FUN_18000bf80，逐条规则短路）。</summary>
	internal static bool LessThan(IReadOnlyList<SortKeyColumn> columns, int a, int b)
	{
		foreach (SortKeyColumn column in columns)
		{
			switch (column.Kind)
			{
				case SortFieldKind.Int:
					if (column.IntValues[a] != column.IntValues[b])
					{
						return column.Descending
							? column.IntValues[b] < column.IntValues[a]
							: column.IntValues[a] < column.IntValues[b];
					}
					break;
				case SortFieldKind.Float:
					if (column.FloatValues[a] != column.FloatValues[b])
					{
						return column.Descending
							? column.FloatValues[b] < column.FloatValues[a]
							: column.FloatValues[a] < column.FloatValues[b];
					}
					break;
				case SortFieldKind.Point:
					if (column.Quadrants[a] != column.Quadrants[b])
					{
						// 原厂：类型 1（piVar6[0]==1）按象限升序，类型 0 按象限降序。
						return column.Descending
							? column.Quadrants[a] < column.Quadrants[b]
							: column.Quadrants[b] < column.Quadrants[a];
					}
					if (column.Xs[a] != column.Xs[b] || column.Ys[a] != column.Ys[b])
					{
						// 原厂 point 规则的斜率方向与象限相反：类型 1 取降序、类型 0 取升序。
						return column.Descending
							? column.Slopes[b] < column.Slopes[a]
							: column.Slopes[a] < column.Slopes[b];
					}
					break;
			}
		}
		return false;
	}

	/// <summary>按下标排列重排一列（返回新数组，原数组不动）。</summary>
	internal static T[] ApplyPermutation<T>(T[] source, int[] order)
	{
		T[] result = new T[order.Length];
		for (int i = 0; i < order.Length; i++)
		{
			result[i] = source[order[i]];
		}
		return result;
	}
}
