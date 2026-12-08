using System;
using System.Collections.Generic;
using System.Globalization;

namespace SunEyeVision.Tool.DataRecordModule;

/// <summary>数据记录一行：输出名 + 值类型（int / float）。</summary>
internal sealed class DataRecordRow
{
	internal string Name;

	internal string ValueType = "int";
}

/// <summary>
/// 数据记录清空判据。契约来源：用户手册 13.14.16「数据记录」——
/// 清空信号可自定义或订阅 int 型；空值或为 0 时不清空数据，其他数值时清空。
/// </summary>
internal static class DataRecordLogic
{
	internal static bool ShouldClear(bool hasSignal, int signal)
	{
		return hasSignal && signal != 0;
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
