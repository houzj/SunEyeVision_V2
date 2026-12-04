using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SunEyeVision.PlatformService;

/// <summary>
/// 服务配置。键名语义对齐原厂 <c>ServerConfiguration.ini</c>（ServiceName / ClientRepAddress / PortPool 等），
/// 本实现先承载服务名与监听地址端口；地址与端口取我方独立值。
/// </summary>
internal sealed class ServiceConfig
{
	public const string DefaultServiceName = "SunEyeVisionServer";

	public const int DefaultPort = 6556;

	public string ServiceName { get; private set; } = DefaultServiceName;

	public string ListenAddress { get; private set; } = "127.0.0.1";

	public int ListenPort { get; private set; } = DefaultPort;

	public int MaxConnections { get; private set; } = 32;

	/// <summary>
	/// 连接空闲回收上限；0 = 不因空闲回收（服务端保持长连接）。
	///
	/// 原件服务端是常驻进程，界面与服务端之间是同一条长连接，用户编辑时可能几分钟不发命令，
	/// 服务端不会因此断开。此前这里默认 60 秒，会把正常编辑状态的连接收掉，
	/// 下一次拖动节点写参数就失败（10053）。默认值改为 0，需要时可用配置显式开启回收。
	/// </summary>
	public int IdleTimeoutMs { get; private set; }

	public static ServiceConfig Load(string iniPath)
	{
		if (!File.Exists(iniPath))
		{
			throw new FileNotFoundException("平台服务配置文件不存在：" + iniPath, iniPath);
		}
		Dictionary<string, string> values = ParseIni(iniPath);
		ServiceConfig config = new ServiceConfig();
		if (values.TryGetValue("ServiceName", out string name) && name.Length > 0)
		{
			config.ServiceName = name;
		}
		if (values.TryGetValue("ListenAddress", out string address) && address.Length > 0)
		{
			config.ListenAddress = address;
		}
		if (values.TryGetValue("ListenPort", out string port) && int.TryParse(port, out int parsedPort) && parsedPort > 0)
		{
			config.ListenPort = parsedPort;
		}
		if (values.TryGetValue("MaxConnections", out string max) && int.TryParse(max, out int parsedMax) && parsedMax > 0)
		{
			config.MaxConnections = parsedMax;
		}
		if (values.TryGetValue("IdleTimeoutMs", out string idle) && int.TryParse(idle, out int parsedIdle) && parsedIdle > 0)
		{
			config.IdleTimeoutMs = parsedIdle;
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
}
