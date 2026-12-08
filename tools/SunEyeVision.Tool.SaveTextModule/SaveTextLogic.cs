using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace SunEyeVision.Tool.SaveTextModule;

/// <summary>保存条件（原厂 SaveConditionEnum：ALL/OK/NG/NONE）。</summary>
internal enum SaveConditionKind
{
	All = 0,
	Ok = 1,
	Ng = 2,
	None = 3
}

/// <summary>存储方式（原厂 SaveTypeEnum：OverWrite/NoSave）。</summary>
internal enum SaveMode
{
	Overwrite = 0,
	StopSaving = 1
}

/// <summary>文件命名（原厂 NameTypeEnum：Index/Time/None）。</summary>
internal enum NamingKind
{
	Index = 0,
	Time = 1,
	None = 2
}

/// <summary>数据源（原厂 OutputTypeEnum：TXT/CSV）。</summary>
internal enum OutputKind
{
	Txt = 0,
	Csv = 1
}

/// <summary>CSV 一列：列名 + 是否启用 + 取值来源（true=订阅数据，false=时间）。</summary>
internal sealed class SaveTextColumn
{
	internal string Name = string.Empty;

	internal bool IsAdded;

	internal bool FromData = true;

	/// <summary>该列订阅的输入端口名（GlobalVarN 的第 N 列对应 SendDataN，见 SaveTextModuleAlgorithmTab.xml）。</summary>
	internal string InputName = string.Empty;
}

/// <summary>
/// 文本保存语义（原厂 Logic/SaveTextModule）。
///
/// 证据：
///  · 参数与默认值：SaveTextModuleAlgorithm.xml（SaveCondition/Path/FileCount/FileLen/SaveType/TimeStamp/NameType/FILE
///    Name/MaxDayCount/SaveByDateTrigger/OutputType/GlobalVarN=column#True#1/SaveColumnNames/RealTimeSave）
///    与 SaveTextModuleAlgorithmTab.xml（枚举项顺序、范围：FileCount 1..65530、FileLen 100..10240、MaxDayCount 1..500）；
///  · 参数类型与文案：SaveTextModuleCs.xml（SaveTextParam 属性/枚举、范围注释）；
///  · 语义：用户手册 13.14.5「文本保存」——输入只支持 string（≤4095 字节）；先写缓存文件、达到文件容量后才产生
///    txt/csv；支持实时存储、触发保存（按保存条件）、按日期生成目录并清理超过保存天数的文件、文件命名（序号/时间/无）、
///    存储方式（覆盖存储/停止存储）。
///
/// 未证实（本实现取最一致读法，交付报告同步记录）：
///  · 缓存文件的命名与「缓存→正式文件」的具体动作：本实现写 &lt;base&gt;.cache，达到容量后把缓存重命名为正式文件；
///  · 文件名的拼接格式：本实现 = 前缀（FileName 订阅值，空则 SaveText）+ 序号/时间后缀 + 扩展名；
///  · 时间戳追加位置：本实现每次保存在本条文本前加一次 TimeStamp 格式化结果；
///  · CSV 列分隔符：","；
///  · 触发变量取值 1=OK、0=NG（手册以「OK时保存/NG时保存」描述，参数只声明 int 订阅）。
/// </summary>
internal static class SaveTextLogic
{
	internal const int MaxColumns = 100;

	internal const int MaxTextBytes = 4095;

	internal static SaveConditionKind ParseCondition(string text)
	{
		if (int.TryParse((text ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
			&& value >= 0 && value <= 3)
		{
			return (SaveConditionKind)value;
		}
		return SaveConditionKind.All;
	}

	internal static SaveMode ParseSaveMode(string text)
	{
		if (int.TryParse((text ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
			&& value >= 0 && value <= 1)
		{
			return (SaveMode)value;
		}
		return SaveMode.Overwrite;
	}

	internal static NamingKind ParseNaming(string text)
	{
		if (int.TryParse((text ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
			&& value >= 0 && value <= 2)
		{
			return (NamingKind)value;
		}
		return NamingKind.Index;
	}

	internal static OutputKind ParseOutputKind(string text)
	{
		return string.Equals((text ?? string.Empty).Trim(), "1", StringComparison.Ordinal) ? OutputKind.Csv : OutputKind.Txt;
	}

	/// <summary>
	/// 是否保存：未启用触发保存时一律保存（手册「触发保存 启用后…才可进行文件保存」）；
	/// 启用后按 SaveCondition 判定，触发变量 1=OK、0=NG。
	/// </summary>
	internal static bool ShouldSave(SaveConditionKind condition, bool triggerEnabled, bool hasTrigger, int triggerValue)
	{
		if (condition == SaveConditionKind.None)
		{
			return false;
		}
		if (!triggerEnabled)
		{
			return true;
		}
		if (!hasTrigger)
		{
			return false;
		}
		switch (condition)
		{
			case SaveConditionKind.Ok:
				return triggerValue == 1;
			case SaveConditionKind.Ng:
				return triggerValue == 0;
			default:
				return true;
		}
	}

	/// <summary>解析一列参数："column#True#1"（列名#是否启用#取值来源，见 SaveTextItem.SetParamUnit）。</summary>
	internal static SaveTextColumn ParseColumn(string key, string text)
	{
		SaveTextColumn column = new SaveTextColumn();
		if (string.IsNullOrEmpty(text))
		{
			column.Name = key ?? string.Empty;
			return column;
		}
		string[] parts = text.Split('#');
		column.Name = parts.Length > 0 && !string.IsNullOrEmpty(parts[0]) ? parts[0] : (key ?? string.Empty);
		column.IsAdded = parts.Length > 1 && string.Equals(parts[1].Trim(), "True", StringComparison.OrdinalIgnoreCase);
		column.FromData = parts.Length <= 2 || parts[2].Trim() != "0";
		return column;
	}

	/// <summary>本文件是否已达容量（FileLen 单位 K，手册「文件容量(K)」）。</summary>
	internal static bool ReachedCapacity(long cacheBytes, int fileLenK)
	{
		long threshold = Math.Max(1, fileLenK) * 1024L;
		return cacheBytes >= threshold;
	}

	/// <summary>文件数是否已到上限（FileCount 手册「文本保存数量」）。</summary>
	internal static bool ReachedFileCount(int fileCount, int maxCount)
	{
		return fileCount >= Math.Max(1, maxCount);
	}

	/// <summary>按命名方式生成正式文件名（不含扩展名）。</summary>
	internal static string BuildFileBaseName(string prefix, NamingKind naming, int index, DateTime timestamp)
	{
		string name = string.IsNullOrWhiteSpace(prefix) ? "SaveText" : prefix.Trim();
		switch (naming)
		{
			case NamingKind.Index:
				return name + "_" + index.ToString(CultureInfo.InvariantCulture);
			case NamingKind.Time:
				return name + "_" + timestamp.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
			default:
				return name;
		}
	}

	internal static string ExtensionOf(OutputKind kind)
	{
		return kind == OutputKind.Csv ? ".csv" : ".txt";
	}

	/// <summary>CSV 表头（SaveColumnNames 使能时写一次，列名按已启用列顺序）。</summary>
	internal static string BuildCsvHeader(IEnumerable<SaveTextColumn> columns)
	{
		List<string> names = new List<string>();
		foreach (SaveTextColumn column in columns)
		{
			if (column.IsAdded)
			{
				names.Add(column.Name);
			}
		}
		return string.Join(",", names);
	}

	/// <summary>CSV 一行：已启用列按顺序取值，取值来源为「时间」的列写时间戳。</summary>
	internal static string BuildCsvRow(IEnumerable<SaveTextColumn> columns, Func<SaveTextColumn, string> dataOf, string timeText)
	{
		List<string> values = new List<string>();
		foreach (SaveTextColumn column in columns)
		{
			if (!column.IsAdded)
			{
				continue;
			}
			values.Add(column.FromData ? (dataOf(column) ?? string.Empty) : timeText);
		}
		return string.Join(",", values);
	}

	/// <summary>时间戳前缀（TimeStamp 为 .NET 自定义日期时间格式，默认 "yyyy/MM/dd HH:mm:ss : "）。</summary>
	internal static string ApplyTimestamp(string text, string format, DateTime now)
	{
		if (string.IsNullOrWhiteSpace(format))
		{
			return text ?? string.Empty;
		}
		return now.ToString(format, CultureInfo.InvariantCulture) + (text ?? string.Empty);
	}

	/// <summary>日期目录名（保存按日期生成目录）。</summary>
	internal static string DateDirectoryName(DateTime now)
	{
		return now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
	}

	/// <summary>日期目录是否已超出保存天数（目录名非日期则视为不清理）。</summary>
	internal static bool IsExpiredDirectory(string directoryName, DateTime today, int maxDayCount)
	{
		if (!DateTime.TryParseExact(directoryName, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
		{
			return false;
		}
		return (today.Date - date.Date).TotalDays > Math.Max(1, maxDayCount);
	}

	/// <summary>文本长度限制（手册：输入变量最大 4095 字节）。</summary>
	internal static bool ExceedsTextLimit(string text)
	{
		return text != null && Encoding.UTF8.GetByteCount(text) > MaxTextBytes;
	}

	internal static string TrimToLimit(string text)
	{
		if (!ExceedsTextLimit(text))
		{
			return text ?? string.Empty;
		}
		int bytes = 0;
		int length = 0;
		foreach (char c in text)
		{
			int size = Encoding.UTF8.GetByteCount(c.ToString());
			if (bytes + size > MaxTextBytes)
			{
				break;
			}
			bytes += size;
			length++;
		}
		return text.Substring(0, length);
	}

	/// <summary>目录内现有正式文件（按名称排序），用于序号命名与数量上限。</summary>
	internal static List<string> ListDataFiles(string directory, string extension)
	{
		List<string> files = new List<string>();
		if (!Directory.Exists(directory))
		{
			return files;
		}
		foreach (string file in Directory.GetFiles(directory, "*" + extension))
		{
			if (!file.EndsWith(".cache", StringComparison.OrdinalIgnoreCase))
			{
				files.Add(file);
			}
		}
		files.Sort(StringComparer.Ordinal);
		return files;
	}

	internal static string CachePathOf(string directory, string baseName)
	{
		return Path.Combine(directory, baseName + ".cache");
	}
}
