using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SunEyeVision.Watchdog;

/// <summary>
/// 看护配置。键名语义对齐原厂 <c>vServerApp</c> 的 appSettings（DumpEnable / DumpType / DumpProcesses），
/// 载体改用 ini，并补充主程序名、服务名、检查周期。
/// </summary>
internal sealed class WatchdogConfig
{
	public string MainProcess { get; private set; } = "SunEyeVision";

	public string ServiceName { get; private set; } = "SunEyeVisionServer";

	public string MainExecutable { get; private set; }

	public int CheckIntervalMs { get; private set; } = 2000;

	public bool DumpEnabled { get; private set; }

	public int DumpType { get; private set; }

	public string[] WatchProcesses { get; private set; } = Array.Empty<string>();

	public string LogFile { get; private set; } = "Watchdog.log";

	public static WatchdogConfig Load(string iniPath)
	{
		if (!File.Exists(iniPath))
		{
			throw new FileNotFoundException("看护配置文件不存在：" + iniPath, iniPath);
		}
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
		WatchdogConfig config = new WatchdogConfig();
		if (values.TryGetValue("MainProcess", out string main) && main.Length > 0)
		{
			config.MainProcess = main;
		}
		if (values.TryGetValue("ServiceName", out string service) && service.Length > 0)
		{
			config.ServiceName = service;
		}
		if (values.TryGetValue("MainExecutable", out string exe) && exe.Length > 0)
		{
			config.MainExecutable = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, exe));
		}
		if (values.TryGetValue("CheckIntervalMs", out string interval) && int.TryParse(interval, out int ms) && ms >= 200)
		{
			config.CheckIntervalMs = ms;
		}
		config.DumpEnabled = values.TryGetValue("DumpEnable", out string dump) && dump == "1";
		if (values.TryGetValue("DumpType", out string dumpType) && int.TryParse(dumpType, out int type))
		{
			config.DumpType = type;
		}
		if (values.TryGetValue("WatchProcesses", out string watch) && watch.Length > 0)
		{
			// net48 无 StringSplitOptions.TrimEntries：先 Split 再逐个 Trim 并去空项
			config.WatchProcesses = watch.Split(',')
				.Select(s => s.Trim())
				.Where(s => s.Length > 0)
				.ToArray();
		}
		if (values.TryGetValue("LogFile", out string log) && log.Length > 0)
		{
			config.LogFile = log;
		}
		return config;
	}
}
