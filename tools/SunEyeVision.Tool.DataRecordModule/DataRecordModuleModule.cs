using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.DataRecordModule;

/// <summary>
/// 数据记录模块（原厂 Logic/DataRecordModule）。
///
/// 语义依据：用户手册 13.14.16——整合并存储前置模块输出的 int/float 数据，
/// 清空信号为空或 0 时不清空，其它数值时清空；输出供运行界面趋势/占比类控件订阅。
/// 参数通道与行表：反编译 DataRecordDynamicIO.SetParamUnit（DataCount + var{n} + type{n}），
/// 删除行时原厂额外下发 DeleteIO=名称（DataRecordDynamicIO.DeleteIOCommandExecuteDataRecord）。
///
/// 未取得：原厂原生模块（1.1MB）内部的历史长度上限；本实现按手册「存储至收到清空信号」累积，不设上限。
/// </summary>
public class DataRecordModuleModule : SevModule
{
	private const int MaxRowCount = 32;

	private readonly Dictionary<string, List<int>> _intValues =
		new Dictionary<string, List<int>>(StringComparer.Ordinal);

	private readonly Dictionary<string, List<float>> _floatValues =
		new Dictionary<string, List<float>>(StringComparer.Ordinal);

	public DataRecordModuleModule(object param)
		: base(param, "DataRecordModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		DropDeletedRow();
		List<DataRecordRow> rows = ReadRows();
		bool hasSignal = TryReadInputInt("ClearSignal", out int signal);
		if (DataRecordLogic.ShouldClear(hasSignal, signal))
		{
			_intValues.Clear();
			_floatValues.Clear();
		}

		foreach (DataRecordRow row in rows)
		{
			object raw = ReadSourceValue(row.Name);
			if (raw == null)
			{
				continue;
			}
			if (row.ValueType == "int")
			{
				if (DataRecordLogic.TryToInt(raw, out int intValue))
				{
					Append(_intValues, row.Name, intValue);
				}
			}
			else if (row.ValueType == "float")
			{
				if (TryToFloat(raw, out float floatValue))
				{
					Append(_floatValues, row.Name, floatValue);
				}
			}
			else
			{
				throw new InvalidOperationException($"数据记录行 {row.Name} 的类型 \"{row.ValueType}\" 不受支持（int/float）");
			}
		}

		foreach (DataRecordRow row in rows)
		{
			SevIO target = Outputs[row.Name];
			if (target == null)
			{
				continue;
			}
			if (row.ValueType == "int")
			{
				PublishOutputValue(target, new object[] { GetArray(_intValues, row.Name) });
			}
			else if (row.ValueType == "float")
			{
				PublishOutputValue(target, new object[] { GetArray(_floatValues, row.Name) });
			}
		}

		PublishOutputValue(Outputs["ModuStatus"], new object[] { 1 });
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	/// <summary>行删除时原厂下发 DeleteIO=名称，模块据此丢弃该名称的已存数据。</summary>
	private void DropDeletedRow()
	{
		if (!TryGetParam("DeleteIO", out string deletedName) || string.IsNullOrEmpty(deletedName))
		{
			return;
		}
		_intValues.Remove(deletedName);
		_floatValues.Remove(deletedName);
		Params["DeleteIO"] = string.Empty;
	}

	private List<DataRecordRow> ReadRows()
	{
		List<DataRecordRow> rows = new List<DataRecordRow>();
		if (!TryGetParam("DataCount", out string countText)
			|| !int.TryParse(countText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int count)
			|| count <= 0)
		{
			return rows;
		}
		if (count > MaxRowCount)
		{
			throw new InvalidOperationException($"数据记录行数 {count} 超过上限 {MaxRowCount}");
		}
		for (int i = 0; i < count; i++)
		{
			TryGetParam("var" + i.ToString(CultureInfo.InvariantCulture), out string name);
			TryGetParam("type" + i.ToString(CultureInfo.InvariantCulture), out string type);
			if (string.IsNullOrEmpty(name))
			{
				throw new InvalidOperationException($"数据记录第 {i} 行缺少名称（参数 var{i}）");
			}
			rows.Add(new DataRecordRow
			{
				Name = name,
				ValueType = string.IsNullOrEmpty(type) ? "int" : type
			});
		}
		return rows;
	}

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
		return DataRecordLogic.TryToInt(raw, out value);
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
