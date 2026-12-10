// 版权所有（C）SunEyeVision。保留所有权利。
// 服务端 ini 原厂键（SunEyeVisionServer.ini / ServerConfiguration.ini 同构）的进程内只读镜像。
// 键、默认值、取值口径照搬原厂 Applications/Server/ServerConfiguration.ini；
// 本类只做"取到使用者"的桥，不新增能力：每个键都有既有消费方在下面各文件里接住。

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 服务端配置键的轻量读取口。服务端进程由 <see cref="ServerConfig"/> 校验后把权威值写入
/// <see cref="ResourceMonitorIntervalOverride"/>；其它进程（脚本宿主、主程序）按同目录 ini 自行读取。
/// 解析口径与原厂行式 ini 一致：<c>#</c> 注释、<c>键 = 值</c>、键名大小写不敏感。
/// </summary>
public static class SevServerSettings
{
	private const string IniFileName = "SunEyeVisionServer.ini";

	private static readonly Dictionary<string, string> Values = ReadIni();

	/// <summary>服务端进程用校验后的值覆盖资源采集间隔（ServerConfig.ResourceMonitorInterval）。</summary>
	public static int? ResourceMonitorIntervalOverride { get; set; }

	/// <summary>资源监控上报间隔（秒），原厂默认 5、最小 1。</summary>
	public static int ResourceMonitorIntervalSeconds =>
		ResourceMonitorIntervalOverride ?? GetInt("ResourceMonitorInterval", 5, 1, int.MaxValue);

	/// <summary>启动子进程令牌来源，原厂默认 VisionMasterServerApp.exe。</summary>
	public static string TokenSrc => GetString("TokenSrc", "VisionMasterServerApp.exe");

	/// <summary>模块与服务是否同机，原厂默认 1。</summary>
	public static int ServerModuleInSamePc => GetInt("ServerModuleInSamePc", 1, 0, 1);

	/// <summary>开机引导延迟（秒），原厂默认 30。</summary>
	public static int AutoLoadSoluDelayWhenPcStartSeconds =>
		GetInt("AutoLoadSoluDelayWhenPcStart", 30, 0, 3600);

	/// <summary>服务与代理心跳开关，原厂默认 1（开）。</summary>
	public static int EnableHeartWithProxy => GetInt("EnableHeartWithProxy", 1, 0, 1);

	/// <summary>代理路径（无 .exe 后缀），原厂默认 ../ModuleProxy/x64/ModuleProxy。</summary>
	public static string ProxyPath => GetString("ProxyPath", "../ModuleProxy/x64/ModuleProxy");

	/// <summary>流程连续执行间隔（毫秒），原厂默认 100、范围 [0,100000]。</summary>
	public static int ProcessContinueExecuteIntervalMs =>
		GetInt("ProcessContinueExecuteInterval", 100, 0, 100000);

	/// <summary>方案处理最小超时（秒），原厂默认 300、上限 3600。</summary>
	public static int SolutionTimeoutMinSeconds => GetInt("SolutionTimeoutMin", 300, 1, 3600);

	/// <summary>方案处理最大超时（秒），原厂默认 600、上限 3600。</summary>
	public static int SolutionTimeoutMaxSeconds => GetInt("SolutionTimeoutMax", 600, 1, 3600);

	/// <summary>UI 分块数据映射阈值（kB），原厂默认 20480、最小 200。</summary>
	public static int UIChunkDataThresholdKb => GetInt("UiChunkDataThreshold", 20480, 200, int.MaxValue);

	/// <summary>装载方案时是否启用 UI 分块数据映射，原厂默认 0。</summary>
	public static int IsUIChunkDataMapWhenLoad => GetInt("IsUiChunkDataMapWhenLoad", 0, 0, 1);

	/// <summary>消息中间件选型，原厂 0-zeromq、1-hik mq，默认 1。</summary>
	public static int MQType => GetInt("MQType", 1, 0, 1);

	private static string GetString(string key, string fallback)
	{
		return Values.TryGetValue(key, out string value) && !string.IsNullOrWhiteSpace(value) ? value : fallback;
	}

	private static int GetInt(string key, int fallback, int min, int max)
	{
		if (!Values.TryGetValue(key, out string text)
			|| !int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			return fallback;
		}
		return value < min ? min : value > max ? max : value;
	}

	private static Dictionary<string, string> ReadIni()
	{
		Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string path = Path.Combine(AppContext.BaseDirectory, IniFileName);
		if (!File.Exists(path))
		{
			return result;
		}
		foreach (string rawLine in File.ReadAllLines(path))
		{
			string line = rawLine.Trim();
			if (line.Length == 0 || line[0] == '#' || line[0] == '[')
			{
				continue;
			}
			int equals = line.IndexOf('=');
			if (equals <= 0)
			{
				continue;
			}
			string key = line.Substring(0, equals).Trim();
			if (!result.ContainsKey(key))
			{
				result[key] = line.Substring(equals + 1).Trim();
			}
		}
		return result;
	}
}
