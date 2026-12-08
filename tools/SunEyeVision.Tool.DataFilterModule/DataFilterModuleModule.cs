using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.DataFilterModule;

/// <summary>
/// 数据筛选模块（原厂 Logic/DataFilterModule）。
///
/// 执行取证（DataFilterModule.dll，SHA-256 abbb9866…9a79）：
/// GetInputData（0x1800119c0）按 InputText 逐行 BatchGetInt/Float 取数组（只处理 int/float）；
/// SizeJudge（0x1800112a0）计算组掩码并 OR 成全局掩码（组间或、组内且）；
/// Process（0x180010a00）按掩码筛数组输出，ModuStatus=1，DataNum=命中个数。
/// </summary>
public class DataFilterModuleModule : SevModule
{
	public DataFilterModuleModule(object param)
		: base(param, "DataFilterModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		List<FilterInputRow> rows = DataFilterRows.ParseInput(
			ReadBinary(DataFilterRows.InputKey));
		if (rows.Count == 0)
		{
			throw new InvalidOperationException("数据筛选未配置任何数据项（InputText 为空）");
		}

		Dictionary<string, double[]> values = new Dictionary<string, double[]>(StringComparer.Ordinal);
		Dictionary<string, double[]> baseNames = new Dictionary<string, double[]>(StringComparer.Ordinal);
		int count = int.MaxValue;
		foreach (FilterInputRow row in rows)
		{
			if (row.ValueType != "int" && row.ValueType != "float")
			{
				throw new NotSupportedException(
					$"数据筛选暂只支持 int/float 型数据项（原厂 GetInputData 亦只取这两类），当前项 \"{row.Name}\" 类型为 {row.ValueType}");
			}
			double[] rowValues = ReadRowValues(row.Name);
			values[row.Name] = rowValues;
			baseNames[row.Name] = rowValues;
			count = Math.Min(count, rowValues.Length);
		}
		if (count == int.MaxValue || count < 0)
		{
			count = 0;
		}

		List<FilterGroup> groups = DataFilterRows.ParseGroups(ReadBinary(DataFilterRows.GroupKey));
		List<FilterCondition> conditions = DataFilterRows.ParseConditions(ReadBinary(DataFilterRows.ConditionKey));

		bool[] mask = DataFilterAlgorithm.ComputeMask(count, groups, conditions, name =>
		{
			if (values.TryGetValue(name, out double[] exact))
			{
				return exact;
			}
			string baseName = DataFilterRows.ResolveRowName(name);
			if (baseNames.TryGetValue(baseName, out double[] byBase))
			{
				return byBase;
			}
			return null;
		});

		foreach (FilterInputRow row in rows)
		{
			SevIO target = Outputs[row.Name];
			if (target == null)
			{
				continue;
			}
			double[] filtered = DataFilterAlgorithm.Apply(values[row.Name], mask);
			if (row.ValueType == "int")
			{
				int[] ints = new int[filtered.Length];
				for (int i = 0; i < filtered.Length; i++)
				{
					ints[i] = (int)Math.Round(filtered[i]);
				}
				PublishOutputValue(target, new object[] { ints });
			}
			else
			{
				float[] floats = new float[filtered.Length];
				for (int i = 0; i < filtered.Length; i++)
				{
					floats[i] = (float)filtered[i];
				}
				PublishOutputValue(target, new object[] { floats });
			}
		}

		PublishOutputValue(Outputs["DataNum"], new object[] { DataFilterAlgorithm.CountTrue(mask) });
		PublishOutputValue(Outputs["ModuStatus"], new object[] { 1 });
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	private byte[] ReadBinary(string key)
	{
		return TryGetBinaryParam(key, out byte[] data) ? data : null;
	}

	/// <summary>数据项端口绑定前序数据（SetFilterSourceOperation 写 RelateIO），取其当前值并归一为数组。</summary>
	private double[] ReadRowValues(string rowName)
	{
		SevIO target = Outputs[rowName];
		SevIO source = target?.RelateIO;
		if (source == null)
		{
			return new double[0];
		}
		object raw = source.GetValue(uint.MaxValue, 0);
		List<double> result = new List<double>();
		if (raw is IEnumerable enumerable && !(raw is string))
		{
			foreach (object item in enumerable)
			{
				if (TryToDouble(item, out double value))
				{
					result.Add(value);
				}
			}
		}
		else if (TryToDouble(raw, out double single))
		{
			result.Add(single);
		}
		return result.ToArray();
	}

	private static bool TryToDouble(object raw, out double value)
	{
		value = 0;
		switch (raw)
		{
			case null:
				return false;
			case double doubleValue:
				value = doubleValue;
				return true;
			case float floatValue:
				value = floatValue;
				return true;
			case int intValue:
				value = intValue;
				return true;
			case long longValue:
				value = longValue;
				return true;
			case string text:
				return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
			default:
				try
				{
					value = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
					return true;
				}
				catch (InvalidCastException)
				{
					return false;
				}
				catch (FormatException)
				{
					return false;
				}
				catch (OverflowException)
				{
					return false;
				}
		}
	}
}
