using System;
using System.Collections.Generic;
using System.Globalization;

namespace SunEyeVision.Tool.DataSetModule;

/// <summary>数据集合一行：输出名 + 值类型（int / float / string）。</summary>
internal sealed class DataSetRow
{
	internal string Name;

	internal string ValueType = "int";
}

/// <summary>
/// 数据集合语义（原厂 Logic/DataSetModule）。
/// 证据：用户手册 13.14.14「数据集合」——
/// 清空信号 空：完整输出循环数据，并在下一次循环开始前清空；
/// 0：完整输出循环数据，但下一次循环开始前不清空；
/// 非空非 0：只输出最后一次循环生成的数据。
/// </summary>
internal static class DataSetLogic
{
	internal static bool ShouldClear(bool hasSignal, int signal, bool hasLoopIndex, int loopIndex)
	{
		if (hasSignal)
		{
			return signal != 0;
		}
		if (!hasLoopIndex)
		{
			// 未处于循环：每轮就是一次独立集合，先清空再累积。
			return true;
		}
		// 循环首轮（LoopIndex=0）开始前清空，循环内累积。
		return loopIndex == 0;
	}

	internal static bool TryToInt(object raw, out int value)
	{
		value = 0;
		switch (raw)
		{
			case null:
				return false;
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
				try
				{
					value = Convert.ToInt32(raw, CultureInfo.InvariantCulture);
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
