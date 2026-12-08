using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.DataSetModule;

/// <summary>
/// 数据集合模块（原厂 Logic/DataSetModule）。
///
/// 执行语义：
/// 1) 清空判据按手册 13.14.14（见 <see cref="DataSetLogic.ShouldClear"/>）；
/// 2) 逐行读取该行绑定的前序数据（端口 RelateIO 即订阅源），按行类型累积；
/// 3) 输出每行的累积数组（原厂 SetOutputData：VM_M_BatchSetInt/Float/String）。
/// 参数通道（反编译 DataSetModuleDynamicIO/DataSetDynamicIO）：
/// DataCount + var{n}（名称）+ type{n}（int/float/string）。
/// </summary>
public class DataSetModuleModule : SevModule
{
	private const int MaxRowCount = 32;

	private readonly Dictionary<string, List<int>> _intValues =
		new Dictionary<string, List<int>>(StringComparer.Ordinal);

	private readonly Dictionary<string, List<float>> _floatValues =
		new Dictionary<string, List<float>>(StringComparer.Ordinal);

	private readonly Dictionary<string, List<string>> _stringValues =
		new Dictionary<string, List<string>>(StringComparer.Ordinal);

	public DataSetModuleModule(object param)
		: base(param, "DataSetModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		List<DataSetRow> rows = ReadRows();
		bool hasSignal = TryReadInputInt("ClearSignal", out int signal);
		bool hasLoopIndex = TryReadInputInt("LoopIndex", out int loopIndex);
		if (DataSetLogic.ShouldClear(hasSignal, signal, hasLoopIndex, loopIndex))
		{
			_intValues.Clear();
			_floatValues.Clear();
			_stringValues.Clear();
		}

		foreach (DataSetRow row in rows)
		{
			object raw = ReadSourceValue(row.Name);
			if (raw == null)
			{
				// 原厂：订阅未连接取不到值时不追加，也不判错。
				continue;
			}
			switch (row.ValueType)
			{
				case "int":
					if (DataSetLogic.TryToInt(raw, out int intValue))
					{
						Append(_intValues, row.Name, intValue);
					}
					break;
				case "float":
					if (TryToFloat(raw, out float floatValue))
					{
						Append(_floatValues, row.Name, floatValue);
					}
					break;
				case "string":
					Append(_stringValues, row.Name, Convert.ToString(raw, CultureInfo.InvariantCulture) ?? string.Empty);
					break;
				default:
					throw new InvalidOperationException($"数据集合行 {row.Name} 的类型 \"{row.ValueType}\" 不受支持（int/float/string）");
			}
		}

		foreach (DataSetRow row in rows)
		{
			SevIO target = Outputs[row.Name];
			if (target == null)
			{
				continue;
			}
			switch (row.ValueType)
			{
				case "int":
					PublishOutputValue(target, new object[] { GetArray(_intValues, row.Name) });
					break;
				case "float":
					PublishOutputValue(target, new object[] { GetArray(_floatValues, row.Name) });
					break;
				case "string":
					PublishOutputValue(target, new object[] { GetArray(_stringValues, row.Name) });
					break;
			}
		}

		PublishOutputValue(Outputs["ModuStatus"], new object[] { 1 });
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	private List<DataSetRow> ReadRows()
	{
		List<DataSetRow> rows = new List<DataSetRow>();
		if (!TryGetParam("DataCount", out string countText)
			|| !int.TryParse(countText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int count)
			|| count <= 0)
		{
			return rows;
		}
		if (count > MaxRowCount)
		{
			throw new InvalidOperationException($"数据集合行数 {count} 超过上限 {MaxRowCount}");
		}
		for (int i = 0; i < count; i++)
		{
			TryGetParam("var" + i.ToString(CultureInfo.InvariantCulture), out string name);
			TryGetParam("type" + i.ToString(CultureInfo.InvariantCulture), out string type);
			if (string.IsNullOrEmpty(name))
			{
				throw new InvalidOperationException($"数据集合第 {i} 行缺少名称（参数 var{i}）");
			}
			rows.Add(new DataSetRow
			{
				Name = name,
				ValueType = string.IsNullOrEmpty(type) ? "int" : type
			});
		}
		return rows;
	}

	/// <summary>订阅源取值：行端口 RelateIO 即绑定的前序数据（SetFilterSourceOperation 写入）。</summary>
	private object ReadSourceValue(string rowName)
	{
		SevIO target = Outputs[rowName];
		SevIO source = target?.RelateIO;
		if (source == null)
		{
			return null;
		}
		object raw = source.GetValue(uint.MaxValue, 0);
		if (raw is Array array)
		{
			return array.Length > 0 ? array.GetValue(0) : null;
		}
		return raw;
	}

	private bool TryReadInputInt(string inputName, out int value)
	{
		value = 0;
		SevIO io = Inputs[inputName];
		if (io == null)
		{
			return false;
		}
		object raw = io.GetValue(uint.MaxValue, 0);
		return DataSetLogic.TryToInt(raw, out value);
	}

	private static bool TryToFloat(object raw, out float value)
	{
		value = 0f;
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
				return false;
		}
	}

	private static void Append<T>(Dictionary<string, List<T>> store, string key, T value)
	{
		if (!store.TryGetValue(key, out List<T> list))
		{
			list = new List<T>();
			store[key] = list;
		}
		list.Add(value);
	}

	private static T[] GetArray<T>(Dictionary<string, List<T>> store, string key)
	{
		return store.TryGetValue(key, out List<T> list) ? list.ToArray() : new T[0];
	}
}
