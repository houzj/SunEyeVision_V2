using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using SunEyeVision.Core;
using SunEyeVision.Log;

namespace SunEyeVision.Tool.SaveTextModule;

/// <summary>
/// 文本保存模块（原厂 Logic/SaveTextModule）。
///
/// 语义依据：用户手册 13.14.5 + SaveTextModuleAlgorithmTab.xml + SaveTextModuleCs.xml（细节与未证实项见
/// <see cref="SaveTextLogic"/> 头注释）。
///   1) 取数据源：TXT 用输入 StringA 的整段文本；CSV 按已启用列（GlobalVarN 的 "#True#1" 第 2 段）逐列取
///      SendDataN，取值来源为「时间」的列写时间戳；
///   2) 触发保存（SaveTrigger + SaveTriggerName）按 SaveCondition 判定是否保存；
///   3) 实时存储开：直接追加到正式文件；未开：先写 &lt;base&gt;.cache，达到 FileLen(K) 后把缓存转成正式文件；
///   4) 文件数超过 FileCount：覆盖存储删最旧、停止存储不再写（手册「存储方式」）；
///   5) 生成日期目录 + 保存天数：按 yyyyMMdd 建子目录，并清理超过 MaxDayCount 的日期目录。
/// 输出：SavePath（目录）、OutputFileName（最近一次正式文件名）、ModuStatus、ModuRunTime。
/// </summary>
public class SaveTextModuleModule : SevModule
{
	private const int MaxColumnIndex = 100;

	private const int DefaultFileCount = 100;

	private const int DefaultFileLen = 1024;

	private readonly object _writeLock = new object();

	private string _cachePath;

	private string _cacheBaseName;

	private string _lastFileName = string.Empty;

	private string _lastDirectory = string.Empty;

	public SaveTextModuleModule(object param)
		: base(param, "SaveTextModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		OutputKind outputKind = SaveTextLogic.ParseOutputKind(Param("OutputType", "0"));
		SaveConditionKind condition = SaveTextLogic.ParseCondition(Param("SaveCondition", "0"));
		SaveMode saveMode = SaveTextLogic.ParseSaveMode(Param("SaveType", "0"));
		NamingKind naming = SaveTextLogic.ParseNaming(Param("NameType", "0"));
		bool triggerEnabled = IsTrue(Param("SaveTrigger", "False"));
		bool saveColumnNames = IsTrue(Param("SaveColumnNames", "True"));
		bool realTimeSave = IsTrue(Param("RealTimeSave", "False"));
		bool saveByDate = IsTrue(Param("SaveByDateTrigger", "False"));
		bool asynSave = IsTrue(Param("AsynSave", "False"));
		string path = Param("Path", string.Empty);
		string timeStampFormat = Param("TimeStamp", "yyyy/MM/dd HH:mm:ss : ");
		int fileCount = ToInt(Param("FileCount", "100"), DefaultFileCount);
		int fileLen = ToInt(Param("FileLen", "1024"), DefaultFileLen);
		int maxDayCount = ToInt(Param("MaxDayCount", "30"), 30);

		bool hasTrigger = TryReadInputInt("SaveTriggerName", out int triggerValue);
		if (!SaveTextLogic.ShouldSave(condition, triggerEnabled, hasTrigger, triggerValue))
		{
			PublishOutputs(watch, string.Empty, string.Empty);
			return;
		}

		List<SaveTextColumn> columns = ReadColumns();
		DateTime now = DateTime.Now;
		string payload = outputKind == OutputKind.Csv
			? BuildCsvText(columns, now, timeStampFormat)
			: BuildTxtText(now, timeStampFormat);
		if (payload.Length == 0)
		{
			PublishOutputs(watch, string.Empty, string.Empty);
			return;
		}
		if (SaveTextLogic.ExceedsTextLimit(payload))
		{
			payload = SaveTextLogic.TrimToLimit(payload);
		}

		string fileNamePrefix = ReadInputString("FileName") ?? string.Empty;
		if (asynSave)
		{
			Task.Run(() => WriteSafely(path, outputKind, saveMode, naming, saveColumnNames, realTimeSave, saveByDate,
				fileCount, fileLen, maxDayCount, fileNamePrefix, columns, payload, now));
		}
		else
		{
			WriteSafely(path, outputKind, saveMode, naming, saveColumnNames, realTimeSave, saveByDate,
				fileCount, fileLen, maxDayCount, fileNamePrefix, columns, payload, now);
		}

		PublishOutputs(watch, _lastDirectory, _lastFileName);
	}

	private void WriteSafely(string path, OutputKind outputKind, SaveMode saveMode, NamingKind naming, bool saveColumnNames,
		bool realTimeSave, bool saveByDate, int fileCount, int fileLen, int maxDayCount, string fileNamePrefix,
		List<SaveTextColumn> columns, string payload, DateTime now)
	{
		lock (_writeLock)
		{
			try
			{
				string directory = ResolveDirectory(path, saveByDate, now, maxDayCount);
				_lastDirectory = directory;
				if (saveMode == SaveMode.StopSaving
					&& SaveTextLogic.ReachedFileCount(SaveTextLogic.ListDataFiles(directory, SaveTextLogic.ExtensionOf(outputKind)).Count, fileCount))
				{
					// 手册「停止存储」：达到最大数量后不再保存当前文本。
					LogHelper.Debug($"文本保存停止存储：目录 {directory} 已达文件数上限 {fileCount}");
					return;
				}
				if (saveMode == SaveMode.Overwrite)
				{
					DropOldest(directory, outputKind, fileCount);
				}
				if (realTimeSave)
				{
					AppendRealTime(directory, outputKind, naming, fileNamePrefix, saveColumnNames, columns, payload, now);
					return;
				}
				AppendCache(directory, outputKind, naming, fileNamePrefix, saveColumnNames, columns, payload, fileLen, now);
			}
			catch (IOException ex)
			{
				LogHelper.Error($"文本保存失败：{ex.Message}");
			}
			catch (UnauthorizedAccessException ex)
			{
				LogHelper.Error($"文本保存无权限：{ex.Message}");
			}
		}
	}

	/// <summary>目录：Path（+ 日期子目录），并清理超期日期目录。</summary>
	private string ResolveDirectory(string path, bool saveByDate, DateTime now, int maxDayCount)
	{
		string root = string.IsNullOrWhiteSpace(path) ? Path.Combine(AppContext.BaseDirectory, "SaveText") : path.Trim();
		Directory.CreateDirectory(root);
		if (!saveByDate)
		{
			return root;
		}
		foreach (string directory in Directory.GetDirectories(root))
		{
			if (SaveTextLogic.IsExpiredDirectory(Path.GetFileName(directory), now, maxDayCount))
			{
				try
				{
					Directory.Delete(directory, recursive: true);
				}
				catch (IOException ex)
				{
					LogHelper.Error($"清理过期日期目录失败：{ex.Message}");
				}
			}
		}
		string dated = Path.Combine(root, SaveTextLogic.DateDirectoryName(now));
		Directory.CreateDirectory(dated);
		return dated;
	}

	/// <summary>覆盖存储：文件数已达上限时删除最旧的文件。</summary>
	private void DropOldest(string directory, OutputKind outputKind, int fileCount)
	{
		List<string> files = SaveTextLogic.ListDataFiles(directory, SaveTextLogic.ExtensionOf(outputKind));
		while (SaveTextLogic.ReachedFileCount(files.Count, fileCount))
		{
			try
			{
				File.Delete(files[0]);
			}
			catch (IOException ex)
			{
				LogHelper.Error($"删除最旧文本文件失败：{ex.Message}");
				return;
			}
			files.RemoveAt(0);
		}
	}

	/// <summary>实时存储：直接追加到当日正式文件（首个文件补 CSV 表头）。</summary>
	private void AppendRealTime(string directory, OutputKind outputKind, NamingKind naming, string prefix,
		bool saveColumnNames, List<SaveTextColumn> columns, string payload, DateTime now)
	{
		string baseName = _cacheBaseName ?? NextBaseName(directory, outputKind, naming, prefix, now);
		string file = Path.Combine(directory, baseName + SaveTextLogic.ExtensionOf(outputKind));
		bool exists = File.Exists(file);
		using (FileStream stream = new FileStream(file, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
		using (StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)))
		{
			if (!exists && outputKind == OutputKind.Csv && saveColumnNames)
			{
				writer.WriteLine(SaveTextLogic.BuildCsvHeader(columns));
			}
			writer.Write(payload);
			writer.WriteLine();
		}
		if (!exists)
		{
			_cacheBaseName = null;
		}
		_lastFileName = Path.GetFileName(file);
	}

	/// <summary>非实时存储：写缓存，达到容量后把缓存转成正式文件（见 SaveTextLogic 未证实项）。</summary>
	private void AppendCache(string directory, OutputKind outputKind, NamingKind naming, string prefix, bool saveColumnNames,
		List<SaveTextColumn> columns, string payload, int fileLen, DateTime now)
	{
		if (string.IsNullOrEmpty(_cacheBaseName))
		{
			_cacheBaseName = NextBaseName(directory, outputKind, naming, prefix, now);
			_cachePath = SaveTextLogic.CachePathOf(directory, _cacheBaseName);
			if (outputKind == OutputKind.Csv && saveColumnNames && !File.Exists(_cachePath))
			{
				File.WriteAllText(_cachePath, SaveTextLogic.BuildCsvHeader(columns) + Environment.NewLine, new UTF8Encoding(false));
			}
		}
		using (FileStream stream = new FileStream(_cachePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
		using (StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)))
		{
			writer.Write(payload);
			writer.WriteLine();
		}
		long length = new FileInfo(_cachePath).Length;
		if (!SaveTextLogic.ReachedCapacity(length, fileLen))
		{
			_lastFileName = Path.GetFileName(_cachePath);
			return;
		}
		string target = Path.Combine(directory, _cacheBaseName + SaveTextLogic.ExtensionOf(outputKind));
		if (File.Exists(target))
		{
			File.Delete(target);
		}
		File.Move(_cachePath, target);
		_lastFileName = Path.GetFileName(target);
		_cacheBaseName = null;
		_cachePath = null;
	}

	/// <summary>下一个正式文件名（序号命名取目录内现有文件数 + 1）。</summary>
	private string NextBaseName(string directory, OutputKind outputKind, NamingKind naming, string prefix, DateTime now)
	{
		int index = SaveTextLogic.ListDataFiles(directory, SaveTextLogic.ExtensionOf(outputKind)).Count;
		return SaveTextLogic.BuildFileBaseName(prefix, naming, index, now);
	}

	private string BuildTxtText(DateTime now, string timeStampFormat)
	{
		string text = ReadInputString("StringA") ?? string.Empty;
		if (text.Length == 0)
		{
			return string.Empty;
		}
		return SaveTextLogic.ApplyTimestamp(text, timeStampFormat, now);
	}

	private string BuildCsvText(List<SaveTextColumn> columns, DateTime now, string timeStampFormat)
	{
		string timeText = SaveTextLogic.ApplyTimestamp(string.Empty, timeStampFormat, now).Trim();
		string row = SaveTextLogic.BuildCsvRow(columns, column => ReadColumnValue(column), timeText);
		return row;
	}

	/// <summary>列取值：GlobalVarN 列对应输入端口 SendDataN（SaveTextModuleAlgorithmTab.xml 的 SaveTextItem 触发 SetFilterSourceOperation(SendDataN)）。</summary>
	private string ReadColumnValue(SaveTextColumn column)
	{
		if (string.IsNullOrEmpty(column.InputName))
		{
			return string.Empty;
		}
		return ReadInputString(column.InputName) ?? string.Empty;
	}

	private List<SaveTextColumn> ReadColumns()
	{
		List<SaveTextColumn> columns = new List<SaveTextColumn>();
		for (int i = 1; i <= MaxColumnIndex; i++)
		{
			string key = "GlobalVar" + i.ToString(CultureInfo.InvariantCulture);
			if (!TryGetParam(key, out string text) || string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			SaveTextColumn column = SaveTextLogic.ParseColumn("column" + i.ToString(CultureInfo.InvariantCulture), text);
			column.InputName = "SendData" + i.ToString(CultureInfo.InvariantCulture);
			columns.Add(column);
		}
		return columns;
	}

	private string ReadInputString(string inputName)
	{
		SevIO io = Inputs[inputName];
		object raw = io?.GetValue(uint.MaxValue, 0);
		if (raw is Array array)
		{
			raw = array.Length > 0 ? array.GetValue(0) : null;
		}
		return raw == null ? null : Convert.ToString(raw, CultureInfo.InvariantCulture);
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
		return TryToInt(raw, out value);
	}

	private void PublishOutputs(Stopwatch watch, string savePath, string fileName)
	{
		PublishOutputValue(Outputs["SavePath"], new object[] { savePath ?? string.Empty });
		PublishOutputValue(Outputs["OutputFileName"], new object[] { fileName ?? string.Empty });
		PublishOutputValue(Outputs["ModuStatus"], new object[] { 1 });
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	private string Param(string key, string fallback)
	{
		return TryGetParam(key, out string value) && !string.IsNullOrEmpty(value) ? value : fallback;
	}

	private static bool IsTrue(string text)
	{
		return string.Equals((text ?? string.Empty).Trim(), "True", StringComparison.OrdinalIgnoreCase)
			|| (text ?? string.Empty).Trim() == "1";
	}

	private static int ToInt(string text, int fallback)
	{
		return int.TryParse((text ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
			? value
			: fallback;
	}

	private static bool TryToInt(object raw, out int value)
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
