using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.DataSortModule;

/// <summary>
/// 数据排序模块（原厂 Logic/DataSortModule）。
///
/// 参数通道（反编译 DataSortParam/DataSortConfig，见 <see cref="DataSortLogic"/>）：
///   InputText = 数据行（模块自身输出行，名称:类型:订阅路径）
///   SortText  = 排序规则（%订阅路径%:排序类型:序号:类型名）
///
/// 执行语义（DataSortModule.dll）：
///   Process 0x18000bac0：GetInputData → UpdateCollectAndRule 0x18000c580 → ProcessAlg 0x18000bdf0 → ProcessOutput；
///   ProcessAlg 用一条下标排列重排所有数据列；CheckDataNum 0x18000ebd0 要求各列长度一致，
///   不一致返回 0xE000030B（本实现抛 InvalidOperationException 并写明各列长度）。
/// </summary>
public class DataSortModuleModule : SevModule
{
	public DataSortModuleModule(object param)
		: base(param, "DataSortModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		string inputText = ReadParamText("InputText");
		string sortText = ReadParamText("SortText");
		List<DataSortRow> rows = DataSortLogic.ParseInputText(inputText);
		List<DataSortRule> rules = DataSortLogic.ParseSortText(sortText);

		if (rows.Count == 0)
		{
			PublishOutputValue(Outputs["ModuStatus"], new object[] { 1 });
			watch.Stop();
			PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
			return;
		}

		// 行 → 叶子端口（组合类型如 POINT/BOX 的每个子端口各自订阅一列数据）。
		List<SevIO> rowLeaves = new List<SevIO>();
		Dictionary<string, List<SevIO>> leavesByRow = new Dictionary<string, List<SevIO>>(StringComparer.Ordinal);
		foreach (DataSortRow row in rows)
		{
			SevIO port = Outputs[row.Name];
			if (port == null)
			{
				throw new InvalidOperationException($"数据排序数据行 {row.Name} 在模块输出端口里不存在（参数 InputText 与端口声明不一致）");
			}
			List<SevIO> leaves = port.GetAllLeafIO();
			leavesByRow[row.Name] = leaves;
			rowLeaves.AddRange(leaves);
		}

		Dictionary<SevIO, Array> sourceArrays = new Dictionary<SevIO, Array>();
		foreach (SevIO leaf in rowLeaves)
		{
			sourceArrays[leaf] = ReadLeafArray(leaf);
		}
		int count = ResolveDataCount(rowLeaves, sourceArrays);

		List<SortKeyColumn> columns = new List<SortKeyColumn>();
		foreach (DataSortRule rule in rules)
		{
			columns.Add(BuildColumn(rule, leavesByRow, rowLeaves, sourceArrays, count));
		}

		int[] order = DataSortLogic.BuildPermutation(columns, count);

		foreach (SevIO leaf in rowLeaves)
		{
			PublishLeaf(leaf, sourceArrays[leaf], order);
		}

		PublishOutputValue(Outputs["ModuStatus"], new object[] { 1 });
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	/// <summary>读取二进制文本参数（原厂 IUserBytesData + UTF-8 补 0）。</summary>
	private string ReadParamText(string key)
	{
		if (!TryGetBinaryParam(key, out byte[] raw) || raw == null || raw.Length == 0)
		{
			// 兼容按字符串参数写入的旧方案（本产品参数页写的是二进制参数）。
			return TryGetParam(key, out string plain) ? plain ?? string.Empty : string.Empty;
		}
		string text = System.Text.Encoding.UTF8.GetString(raw);
		int zero = text.IndexOf('\0');
		return zero >= 0 ? text.Substring(0, zero) : text;
	}

	/// <summary>数据列长度：取第一列长度，其余列必须一致（原厂 CheckDataNum 0x18000ebd0）。</summary>
	private static int ResolveDataCount(List<SevIO> leaves, Dictionary<SevIO, Array> sourceArrays)
	{
		int count = -1;
		string firstName = null;
		foreach (SevIO leaf in leaves)
		{
			Array array = sourceArrays[leaf];
			if (count < 0)
			{
				count = array.Length;
				firstName = leaf.Name;
				continue;
			}
			if (array.Length != count)
			{
				throw new InvalidOperationException(
					$"数据排序列长度不一致：{firstName} 为 {count}，{leaf.Name} 为 {array.Length}（原厂 CheckDataNum 要求各列等长）");
			}
		}
		return count < 0 ? 0 : count;
	}

	/// <summary>读一列数据：叶子端口订阅源的值（未订阅直接报错，避免静默丢数据）。</summary>
	private static Array ReadLeafArray(SevIO leaf)
	{
		SevIO source = ResolveSource(leaf);
		if (source == null)
		{
			throw new InvalidOperationException($"数据排序端口 {leaf.Name} 未订阅数据源（请在数据输入页为该行选择订阅关系）");
		}
		object raw = source.GetValue(uint.MaxValue, -1);
		Array array = raw as Array;
		if (array == null)
		{
			if (raw == null)
			{
				return Array.Empty<object>();
			}
			array = new object[] { raw };
		}
		return array;
	}

	/// <summary>把一条规则解析成键列（int/float 单列；point 需要该点集的 x/y 两列）。</summary>
	private static SortKeyColumn BuildColumn(
		DataSortRule rule,
		Dictionary<string, List<SevIO>> leavesByRow,
		List<SevIO> rowLeaves,
		Dictionary<SevIO, Array> sourceArrays,
		int count)
	{
		string ioName = DataSortLogic.ExtractIoName(rule.KeyPath);
		SortFieldKind kind = DataSortLogic.ResolveKind(rule.TypeName);
		SortKeyColumn column = new SortKeyColumn
		{
			Kind = kind,
			Descending = rule.SortType == 1
		};
		if (kind == SortFieldKind.Point)
		{
			SevIO xLeaf;
			SevIO yLeaf;
			ResolvePointLeaves(ioName, leavesByRow, rowLeaves, out xLeaf, out yLeaf);
			float[] xs = ToFloatArray(sourceArrays[xLeaf]);
			float[] ys = ToFloatArray(sourceArrays[yLeaf]);
			DataSortLogic.ComputePointKeys(xs, ys, out int[] quadrants, out float[] slopes);
			column.Xs = xs;
			column.Ys = ys;
			column.Quadrants = quadrants;
			column.Slopes = slopes;
			return column;
		}

		SevIO leaf = FindLeaf(ioName, rowLeaves);
		if (leaf == null)
		{
			throw new InvalidOperationException(
				$"数据排序规则订阅的参数 \"{rule.KeyPath}\" 不在数据输入页的行里（可订阅端口：{string.Join(",", rowLeaves.ConvertAll(p => p.Name))}）");
		}
		if (kind == SortFieldKind.Int)
		{
			column.IntValues = ToIntArray(sourceArrays[leaf]);
		}
		else
		{
			column.FloatValues = ToFloatArray(sourceArrays[leaf]);
		}
		if (column.IntValues != null && column.IntValues.Length != count)
		{
			throw new InvalidOperationException($"数据排序规则键列长度 {column.IntValues.Length} 与数据列长度 {count} 不一致");
		}
		if (column.FloatValues != null && column.FloatValues.Length != count)
		{
			throw new InvalidOperationException($"数据排序规则键列长度 {column.FloatValues.Length} 与数据列长度 {count} 不一致");
		}
		return column;
	}

	/// <summary>
	/// point 规则定位所属点集的 x/y 子端口：先按订阅名找叶子，再上溯到该数据行，
	/// 在行内找 pointx/pointy（原厂 UpdateCollectAndRule 要求 point 规则对应 4 列：x/y/象限/斜率）。
	/// </summary>
	private static void ResolvePointLeaves(
		string ioName,
		Dictionary<string, List<SevIO>> leavesByRow,
		List<SevIO> rowLeaves,
		out SevIO xLeaf,
		out SevIO yLeaf)
	{
		SevIO anchor = FindLeaf(ioName, rowLeaves);
		if (anchor == null)
		{
			throw new InvalidOperationException(
				$"数据排序 point 规则订阅的参数 \"{ioName}\" 不在数据输入页的行里（可订阅端口：{string.Join(",", rowLeaves.ConvertAll(p => p.Name))}）");
		}
		SevIO top = anchor;
		while (top.Parent is SevIO parent)
		{
			top = parent;
		}
		xLeaf = null;
		yLeaf = null;
		foreach (KeyValuePair<string, List<SevIO>> pair in leavesByRow)
		{
			if (!pair.Value.Contains(anchor))
			{
				continue;
			}
			foreach (SevIO leaf in pair.Value)
			{
				if (leaf.Name.IndexOf("pointx", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					xLeaf = leaf;
				}
				else if (leaf.Name.IndexOf("pointy", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					yLeaf = leaf;
				}
			}
			break;
		}
		if (xLeaf == null || yLeaf == null)
		{
			throw new NotSupportedException(
				$"数据排序 point 规则所在数据行缺少 pointx/pointy 子端口（行 {top.Name}，已找到 x={xLeaf?.Name ?? "无"}、y={yLeaf?.Name ?? "无"}）");
		}
	}

	private static SevIO FindLeaf(string name, List<SevIO> leaves)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		foreach (SevIO leaf in leaves)
		{
			if (string.Equals(leaf.Name, name, StringComparison.Ordinal))
			{
				return leaf;
			}
		}
		return null;
	}

	private void PublishLeaf(SevIO leaf, Array source, int[] order)
	{
		if (leaf.TypeName == "float")
		{
			PublishOutputValue(leaf, new object[] { DataSortLogic.ApplyPermutation(ToFloatArray(source), order) });
			return;
		}
		if (leaf.TypeName == "int")
		{
			PublishOutputValue(leaf, new object[] { DataSortLogic.ApplyPermutation(ToIntArray(source), order) });
			return;
		}
		// 其他类型（string 等）按原样对象重排。
		object[] values = new object[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			values[i] = source.GetValue(i);
		}
		PublishOutputValue(leaf, new object[] { DataSortLogic.ApplyPermutation(values, order) });
	}

	private static int[] ToIntArray(Array source)
	{
		int[] result = new int[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			object raw = source.GetValue(i);
			if (raw == null)
			{
				result[i] = 0;
				continue;
			}
			if (!TryToInt(raw, out result[i]))
			{
				throw new InvalidOperationException($"数据排序列元素 \"{raw}\" 不能转换为 int");
			}
		}
		return result;
	}

	private static float[] ToFloatArray(Array source)
	{
		float[] result = new float[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			object raw = source.GetValue(i);
			if (raw == null)
			{
				result[i] = 0f;
				continue;
			}
			if (!TryToFloat(raw, out result[i]))
			{
				throw new InvalidOperationException($"数据排序列元素 \"{raw}\" 不能转换为 float");
			}
		}
		return result;
	}

	private static bool TryToInt(object raw, out int value)
	{
		switch (raw)
		{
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
				value = 0;
				return false;
		}
	}

	private static bool TryToFloat(object raw, out float value)
	{
		switch (raw)
		{
			case float floatValue:
				value = floatValue;
				return true;
			case double doubleValue:
				value = (float)doubleValue;
				return true;
			case int intValue:
				value = intValue;
				return true;
			case long longValue:
				value = longValue;
				return true;
			case string text:
				return float.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
			default:
				value = 0f;
				return false;
		}
	}

	/// <summary>
	/// 取叶子端口的订阅源：优先自身 RelateIO；组合行整体订阅时子端口没有单独订阅，
	/// 按同名从父端口的订阅源里找子端口（组合订阅语义）。
	/// </summary>
	private static SevIO ResolveSource(SevIO leaf)
	{
		if (leaf.RelateIO != null)
		{
			return leaf.RelateIO;
		}
		for (SevIO parent = leaf.Parent as SevIO; parent != null; parent = parent.Parent as SevIO)
		{
			SevIO parentSource = parent.RelateIO;
			if (parentSource == null)
			{
				continue;
			}
			foreach (SevIO candidate in parentSource.GetAllLeafIO())
			{
				if (string.Equals(candidate.Name, leaf.Name, StringComparison.Ordinal))
				{
					return candidate;
				}
			}
		}
		return null;
	}
}
