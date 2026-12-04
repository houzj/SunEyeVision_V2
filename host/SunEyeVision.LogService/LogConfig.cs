using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SunEyeVision.LogService;

/// <summary>
/// 日志服务配置。键名与语义对齐原厂 <c>MVDTools\Log\LogConfig.ini</c>
/// （FileSize / LogLevel / SaveImageFileSize / SaveImageFlag / Path），
/// 另加 <c>ListenPort</c>：原厂固定用系统 syslog 端口 514，本产品改用独立端口避免冲突。
/// </summary>
internal sealed class LogConfig
{
	/// <summary>服务名（与原厂 MVDLogServer 区分，避免同机冲突）。</summary>
	public const string ServiceName = "SunEyeLogServer";

	public const string DisplayName = "SunEyeVision 日志服务";

	/// <summary>默认端口 5514：原厂 514 属系统 syslog，独立端口避免占用冲突。</summary>
	public const int DefaultPort = 5514;

	/// <summary>单个日志文件上限（MB）。</summary>
	public int FileSizeMb { get; private set; } = 50;

	/// <summary>日志等级：0 trace / 1 debug / 2 info / 3 warn / 4 err，大于等于该级别才写。</summary>
	public int LogLevel { get; private set; } = 2;

	public int SaveImageFileSizeMb { get; private set; } = 500;

	public bool SaveImageEnabled { get; private set; }

	public string LogPath { get; private set; }

	public int ListenPort { get; private set; } = DefaultPort;

	/// <summary>读配置文件；文件缺失时抛异常（报错优先，不静默用默认值跑）。</summary>
	public static LogConfig Load(string iniPath)
	{
		if (!File.Exists(iniPath))
		{
			throw new FileNotFoundException("日志服务配置文件不存在：" + iniPath, iniPath);
		}
		Dictionary<string, string> values = ParseIni(iniPath);
		LogConfig config = new LogConfig();
		config.FileSizeMb = ReadInt(values, "FileSize", 50);
		config.LogLevel = ReadInt(values, "LogLevel", 2);
		config.SaveImageFileSizeMb = ReadInt(values, "SaveImageFileSize", 500);
		config.SaveImageEnabled = ReadInt(values, "SaveImageFlag", 0) == 1;
		config.ListenPort = ReadInt(values, "ListenPort", DefaultPort);
		string path = ReadString(values, "Path", null);
		config.LogPath = string.IsNullOrWhiteSpace(path) || path.StartsWith("X:", StringComparison.OrdinalIgnoreCase)
			? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp")
			: path;
		if (!Directory.Exists(config.LogPath))
		{
			Directory.CreateDirectory(config.LogPath);
		}
		return config;
	}

	private static Dictionary<string, string> ParseIni(string iniPath)
	{
		Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string rawLine in File.ReadAllLines(iniPath, Encoding.UTF8))
		{
			string line = rawLine.Trim();
			if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("[") || line.StartsWith("#"))
			{
				continue;
			}
			int index = line.IndexOf('=');
			if (index <= 0)
			{
				continue;
			}
			values[line.Substring(0, index).Trim()] = line.Substring(index + 1).Trim();
		}
		return values;
	}

	private static int ReadInt(Dictionary<string, string> values, string key, int defaultValue)
	{
		if (values.TryGetValue(key, out string text) && int.TryParse(text, out int parsed))
		{
			return parsed;
		}
		return defaultValue;
	}

	private static string ReadString(Dictionary<string, string> values, string key, string defaultValue)
	{
		return values.TryGetValue(key, out string text) ? text : defaultValue;
	}
}
