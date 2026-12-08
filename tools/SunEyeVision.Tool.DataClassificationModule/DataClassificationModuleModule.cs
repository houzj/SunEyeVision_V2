using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.DataClassificationModule;

/// <summary>
/// 数据分类模块（原厂 Logic/DataClassificationModule）。
///
/// 参数通道（反编译 DataClassificationParam / DataClassificationConfig，见 <see cref="DataClassificationLogic"/>）：
///   InputText（数据行）+ IsIncompatible（互斥）+ ClassText（分类）+ GroupText（条件组）+ ConditionText（判断条件）。
///
/// 输出（原厂 DataClassificationConfig.UpdateOuputIO）：每个分类对每个数据行复制一份输出
/// "{分类名}_{行名}"（组合行连同子端口一起复制），外加 "{分类名}_Count"（int，命中条数）。
/// 判定：组间或、组内且、条件为 Int/Float 闭区间；互斥时数据只进第一个满足的分类（用户手册 13.14.19）。
///
/// 未取证：原厂 ModuStatus 的 NG 判据（手册只写 0=NG/1=OK，未说明何时 NG），本实现执行成功即 1。
/// </summary>
public class DataClassificationModuleModule : SevModule
{
	public DataClassificationModuleModule(object param)
		: base(param, "DataClassificationModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		string inputText = ReadParamText("InputText");
		string classText = ReadParamText("ClassText");
		string groupText = ReadParamText("GroupText");
		string conditionText = ReadParamText("ConditionText");
		string incompatibleText = ReadParamText("IsIncompatible");

		List<ClassificationField> fields = DataClassificationLogic.ParseInputText(inputText);
		List<ClassificationClass> classes = DataClassificationLogic.ParseClassText(classText);
		DataClassificationLogic.ParseGroupText(groupText, classes);
		DataClassificationLogic.ParseConditionText(conditionText, classes);
		bool exclusive = DataClassificationLogic.ParseIsIncompatible(incompatibleText);

		Dictionary<string, double[]> columns = new Dictionary<string, double[]>(StringComparer.Ordinal);
		Dictionary<SevIO, Array> sourceArrays = new Dictionary<SevIO, Array>();
		List<SevIO> leaves = new List<SevIO>();
		foreach (ClassificationField field in fields)
		{
			SevIO port = Inputs[field.Name];
			if (port == null)
			{
				throw new InvalidOperationException($"数据分类数据行 {field.Name} 在模块输入端口里不存在（参数 InputText 与端口声明不一致）");
			}
			foreach (SevIO leaf in port.GetAllLeafIO())
			{
				Array array = ReadLeafArray(leaf);
				sourceArrays[leaf] = array;
				columns[leaf.Name] = ToDoubleArray(array, leaf.Name);
				leaves.Add(leaf);
			}
		}
		int count = ResolveCount(leaves, sourceArrays);

		Dictionary<string, List<int>> classified = DataClassificationLogic.Classify(classes, exclusive, columns, count);

		foreach (ClassificationClass item in classes)
		{
			List<int> matched = classified[item.Name];
			foreach (ClassificationField field in fields)
			{
				PublishClassRow(item.Name, field, matched, sourceArrays);
			}
			SevIO countPort = Outputs[item.Name + "_Count"];
			if (countPort == null)
			{
				throw new InvalidOperationException(
					$"数据分类分类 \"{item.Name}\" 缺少计数输出端口 {item.Name}_Count（分类设置页与模块输出声明不一致）");
			}
			PublishOutputValue(countPort, new object[] { matched.Count });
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

	/// <summary>发布 "{分类名}_{行名}"：叶子行直接写过滤后的数组，组合行按子端口逐个写。</summary>
	private void PublishClassRow(
		string className,
		ClassificationField field,
		List<int> matched,
		Dictionary<SevIO, Array> sourceArrays)
	{
		SevIO input = Inputs[field.Name];
		SevIO output = Outputs[className + "_" + field.Name];
		if (output == null)
		{
			throw new InvalidOperationException(
				$"数据分类分类 \"{className}\" 缺少数据行输出端口 {className}_{field.Name}（分类设置页与模块输出声明不一致）");
		}
		foreach (SevIO sourceLeaf in input.GetAllLeafIO())
		{
			SevIO targetLeaf = output.IsLeafNode
				? output
				: FindLeafByName(output.GetAllLeafIO(), className + "_" + sourceLeaf.Name);
			if (targetLeaf == null)
			{
				throw new InvalidOperationException(
					$"数据分类分类 \"{className}\" 的数据行 {field.Name} 缺少子端口 {className}_{sourceLeaf.Name}");
			}
			Array array = sourceArrays[sourceLeaf];
			if (targetLeaf.TypeName == "float")
			{
				PublishOutputValue(targetLeaf, new object[] { Filter(ToFloatArray(array), matched) });
			}
			else if (targetLeaf.TypeName == "int")
			{
				PublishOutputValue(targetLeaf, new object[] { Filter(ToIntArray(array), matched) });
			}
			else
			{
				object[] values = new object[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					values[i] = array.GetValue(i);
				}
				PublishOutputValue(targetLeaf, new object[] { Filter(values, matched) });
			}
		}
	}

	private static SevIO FindLeafByName(List<SevIO> leaves, string name)
	{
		foreach (SevIO leaf in leaves)
		{
			if (string.Equals(leaf.Name, name, StringComparison.Ordinal))
			{
				return leaf;
			}
		}
		return null;
	}

	private static int ResolveCount(List<SevIO> leaves, Dictionary<SevIO, Array> sourceArrays)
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
					$"数据分类数据列长度不一致：{firstName} 为 {count}，{leaf.Name} 为 {array.Length}（分类按数据项逐条判定，要求各列等长）");
			}
		}
		return count < 0 ? 0 : count;
	}

	private static Array ReadLeafArray(SevIO leaf)
	{
		SevIO source = ResolveSource(leaf);
		if (source == null)
		{
			throw new InvalidOperationException($"数据分类端口 {leaf.Name} 未订阅数据源（请在数据输入页为该行选择订阅关系）");
		}
		object raw = source.GetValue(uint.MaxValue, -1);
		Array array = raw as Array;
		if (array == null)
		{
			return raw == null ? Array.Empty<object>() : new object[] { raw };
		}
		return array;
	}

	private static T[] Filter<T>(T[] source, List<int> indices)
	{
		T[] result = new T[indices.Count];
		for (int i = 0; i < indices.Count; i++)
		{
			result[i] = source[indices[i]];
		}
		return result;
	}

	private static double[] ToDoubleArray(Array source, string leafName)
	{
		double[] result = new double[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			object raw = source.GetValue(i);
			if (raw == null)
			{
				result[i] = 0.0;
				continue;
			}
			if (!TryToDouble(raw, out result[i]))
			{
				throw new InvalidOperationException($"数据分类数据列 {leafName} 的元素 \"{raw}\" 不能转换为数值（判断条件只支持 int/float）");
			}
		}
		return result;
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
			if (!TryToDouble(raw, out double value))
			{
				throw new InvalidOperationException($"数据分类数据列元素 \"{raw}\" 不能转换为 int");
			}
			result[i] = (int)value;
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
			if (!TryToDouble(raw, out double value))
			{
				throw new InvalidOperationException($"数据分类数据列元素 \"{raw}\" 不能转换为 float");
			}
			result[i] = (float)value;
		}
		return result;
	}

	private static bool TryToDouble(object raw, out double value)
	{
		switch (raw)
		{
			case int intValue:
				value = intValue;
				return true;
			case long longValue:
				value = longValue;
				return true;
			case float floatValue:
				value = floatValue;
				return true;
			case double doubleValue:
				value = doubleValue;
				return true;
			case bool boolValue:
				value = boolValue ? 1 : 0;
				return true;
			case string text:
				return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
			default:
				value = 0.0;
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
