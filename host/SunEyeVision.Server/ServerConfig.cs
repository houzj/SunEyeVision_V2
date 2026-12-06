// 版权所有（C）SunEyeVision。保留所有权利。
// 平台服务端配置（原厂 Applications/Server/ServerConfiguration.ini 的键同构迁移）。
// 原厂证据：C:/Program Files/VisionMaster4.4.0/Applications/Server/ServerConfiguration.ini
//（无节头的扁平键文件，# 注释，Key = Value 行式）。
// 值与原厂区分（rule-026 + 用户 2026-12-07 要求）：监听 15556、端口池 15000 起，
// 保证与原厂（5556/10000 起）同机共存。

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Server;

/// <summary>服务端配置（SunEyeVisionServer.ini，键结构与原厂 ServerConfiguration.ini 同构）。</summary>
internal sealed class ServerConfig
{
	/// <summary>配置文件名（与应用同目录，对齐原厂 ini 随服务部署的形态）。</summary>
	private const string IniFileName = "SunEyeVisionServer.ini";

	public string ServiceName { get; private set; }

	/// <summary>服务端监听地址（原厂注释「Communication address with client - receive command」）。</summary>
	public string ClientRepAddress { get; private set; }

	/// <summary>受管流程数量上限（原厂取值 [1,999]，默认 64）。</summary>
	public int ManageProcedureMaxCount { get; private set; }

	/// <summary>内存使用阈值百分比（原厂取值 [50,100]）。</summary>
	public int MemoryUseThreshold { get; private set; }

	/// <summary>端口池下界（原厂 10000；本产品默认 15000 与原厂区分）。</summary>
	public int PortPoolMin { get; private set; }

	/// <summary>端口池上界（原厂 10040）。</summary>
	public int PortPoolMax { get; private set; }

	/// <summary>公共库路径（原厂 ../PublicFile/x64）。</summary>
	public string PublicFilePath { get; private set; }

	/// <summary>从应用目录读 ini。文件缺失或必填键缺失直接抛错（rule-015 报错优先，不兜底默认值）。</summary>
	public static ServerConfig Load()
	{
		string path = Path.Combine(AppContext.BaseDirectory, IniFileName);
		if (!File.Exists(path))
		{
			throw new FileNotFoundException($"服务端配置缺失：{path}（原厂形态 ini 随服务部署，缺文件属部署错误）", path);
		}

		Dictionary<string, string> values = ParseIniFile(path);
		ServerConfig config = new ServerConfig
		{
			ServiceName = RequireString(values, path, "ServiceName"),
			ClientRepAddress = RequireString(values, path, "ClientRepAddress"),
			ManageProcedureMaxCount = RequireInt(values, path, "ManageProcedureMaxCount", 1, 999),
			MemoryUseThreshold = RequireInt(values, path, "MemoryUseThreshold", 50, 100),
			PortPoolMin = RequireInt(values, path, "PortPoolMin", 1024, 65535),
			PortPoolMax = RequireInt(values, path, "PortPoolMax", 1024, 65535),
			PublicFilePath = RequireString(values, path, "PublicFilePath"),
		};
		if (config.PortPoolMin > config.PortPoolMax)
		{
			throw new InvalidDataException(
				$"端口池配置无效：PortPoolMin={config.PortPoolMin} > PortPoolMax={config.PortPoolMax}");
		}
		return config;
	}

	/// <summary>拆「tcp://127.0.0.1:15556」为（IP 整型, 端口）。
	/// 原厂 ServerSetting 为「ip:port」两段（CSevObjectBase.cs:539-547 同口径），本 ini 带协议前缀。</summary>
	public (int IpInteger, ushort Port) ParseListenAddress()
	{
		string address = ClientRepAddress;
		if (address.StartsWith("tcp://", StringComparison.OrdinalIgnoreCase))
		{
			address = address.Substring("tcp://".Length);
		}
		string[] parts = address.Split(':');
		if (parts.Length != 2)
		{
			throw new InvalidDataException($"ClientRepAddress 无效：{ClientRepAddress}（期望 tcp://ip:port）");
		}
		return ((int)IPAddrConvert.StringToInt(parts[0]),
			ushort.Parse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture));
	}

	/// <summary>按原厂行式（# 注释 + Key = Value，无节头）解析；重复键报错不覆盖（rule-015）。</summary>
	private static Dictionary<string, string> ParseIniFile(string path)
	{
		Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string rawLine in File.ReadAllLines(path))
		{
			string line = rawLine.Trim();
			if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal) || line.StartsWith("[", StringComparison.Ordinal))
			{
				continue;
			}
			int equals = line.IndexOf('=');
			if (equals <= 0)
			{
				throw new InvalidDataException($"服务端配置存在无法解析的行：「{rawLine}」（文件 {path}）");
			}
			string key = line.Substring(0, equals).Trim();
			if (values.ContainsKey(key))
			{
				throw new InvalidDataException($"服务端配置键重复：{key}（文件 {path}）");
			}
			values[key] = line.Substring(equals + 1).Trim();
		}
		return values;
	}

	private static string RequireString(Dictionary<string, string> values, string path, string key)
	{
		if (!values.TryGetValue(key, out string value) || string.IsNullOrWhiteSpace(value))
		{
			throw new InvalidDataException($"服务端配置缺键：{key}（文件 {path}）");
		}
		return value;
	}

	private static int RequireInt(Dictionary<string, string> values, string path, string key, int min, int max)
	{
		string text = RequireString(values, path, key);
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) || value < min || value > max)
		{
			throw new InvalidDataException($"服务端配置键 {key}={text} 不是 [{min},{max}] 内的整数（文件 {path}）");
		}
		return value;
	}
}
