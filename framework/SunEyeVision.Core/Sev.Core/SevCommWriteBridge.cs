using System;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace SunEyeVision.Core;

/// <summary>
/// 通信模块（11000）写键的跨进程桥。
///
/// 背景（验收文档第 50/51 节）：引擎与脚本在平台服务端进程，网关在主程序进程。
/// 原厂网关是独立应用、平台内核经 <c>GW-PlatformSDK.dll</c> 客户端封装下发
/// （<c>CClientManager::PF_SetBinaryData</c> 拼 <c>WriteXxx-%d#%d</c>）；
/// 本侧网关留在主程序，并起一个本机回环写服务（<c>SevGatewayWriteService</c>），
/// 本桥按端口文件把键值转给该服务，拿真实返回码。
///
/// 端口文件：<c>%LOCALAPPDATA%\SunEyeVision\gateway-write.json</c>（含 Port/Token/ProcessId），
/// 路径可用环境变量 <c>SUNEYEVISION_GATEWAY_WRITE_FILE</c> 覆盖（测试隔离）。
/// 通道不可用（客户端未运行、写服务未启动、令牌失效、超时）返回 <c>false</c>，绝不假成功。
/// </summary>
public static class SevCommWriteBridge
{
	/// <summary>覆盖端口文件路径的环境变量（与网关侧同名）。</summary>
	public const string FilePathEnvironmentVariable = "SUNEYEVISION_GATEWAY_WRITE_FILE";

	/// <summary>原厂通用失败码 <c>0xE0000001</c>（网关拒绝/未实现时透传）。</summary>
	public const int GatewayRejected = unchecked((int)0xE0000001);

	private const int ConnectTimeoutMilliseconds = 2000;

	private const int IoTimeoutMilliseconds = 3000;

	private static readonly object SyncRoot = new object();

	private static string cachedPath;

	private static int cachedPort;

	private static string cachedToken;

	private static DateTime cachedStampUtc;

	private static DateTime cachedLoadedUtc;

	/// <summary>该参数键是否是通信写命令（<c>WriteString-/WriteInt-/WriteFloat-/WriteBytes-</c>）。</summary>
	public static bool IsCommWriteKey(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		return key.StartsWith("WriteString-", StringComparison.Ordinal)
			|| key.StartsWith("WriteInt-", StringComparison.Ordinal)
			|| key.StartsWith("WriteFloat-", StringComparison.Ordinal)
			|| key.StartsWith("WriteBytes-", StringComparison.Ordinal);
	}

	/// <summary>
	/// 把写键与值交给主程序进程的网关写服务。
	/// 返回 <c>true</c> 表示通道成功，<paramref name="code"/> 为网关错误码（0=成功）；
	/// 返回 <c>false</c> 表示通道不可用（调用方必须按失败处理，不得当成功）。
	/// </summary>
	public static bool TryWrite(string key, byte[] value, out int code)
	{
		code = GatewayRejected;
		if (!IsCommWriteKey(key))
		{
			return false;
		}
		if (!TryResolveEndpoint(out int port, out string token))
		{
			return false;
		}
		try
		{
			using TcpClient client = new TcpClient
			{
				NoDelay = true,
				ReceiveTimeout = IoTimeoutMilliseconds,
				SendTimeout = IoTimeoutMilliseconds
			};
			if (!client.ConnectAsync("127.0.0.1", port).Wait(ConnectTimeoutMilliseconds))
			{
				return false;
			}
			using NetworkStream stream = client.GetStream();
			string request = JsonSerializer.Serialize(new
			{
				Token = token,
				Key = key,
				Value = Convert.ToBase64String(value ?? Array.Empty<byte>())
			});
			byte[] payload = Encoding.UTF8.GetBytes(request + "\n");
			stream.Write(payload, 0, payload.Length);
			stream.Flush();

			using StreamReader reader = new StreamReader(stream, Encoding.UTF8, false, 1024, leaveOpen: true);
			string response = reader.ReadLine();
			if (string.IsNullOrWhiteSpace(response))
			{
				return false;
			}
			using JsonDocument document = JsonDocument.Parse(response);
			if (!document.RootElement.TryGetProperty("Code", out JsonElement codeElement)
				|| !codeElement.TryGetInt32(out code))
			{
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			// 通道失败按不可用处理（调用方返回失败，不伪造成功）；具体原因由网关侧日志记录。
			return false;
		}
	}

	private static bool TryResolveEndpoint(out int port, out string token)
	{
		port = 0;
		token = null;
		string path = ResolveFilePath();
		lock (SyncRoot)
		{
			DateTime now = DateTime.UtcNow;
			DateTime stamp = File.Exists(path) ? File.GetLastWriteTimeUtc(path) : DateTime.MinValue;
			if (cachedPath == path
				&& cachedStampUtc == stamp
				&& (now - cachedLoadedUtc).TotalSeconds < 3
				&& cachedToken != null)
			{
				port = cachedPort;
				token = cachedToken;
				return true;
			}
			try
			{
				using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
				if (!document.RootElement.TryGetProperty("Port", out JsonElement portElement)
					|| !portElement.TryGetInt32(out int parsedPort)
					|| !document.RootElement.TryGetProperty("Token", out JsonElement tokenElement))
				{
					return false;
				}
				string parsedToken = tokenElement.GetString();
				if (parsedPort <= 0 || string.IsNullOrEmpty(parsedToken))
				{
					return false;
				}
				cachedPath = path;
				cachedPort = parsedPort;
				cachedToken = parsedToken;
				cachedStampUtc = stamp;
				cachedLoadedUtc = now;
				port = parsedPort;
				token = parsedToken;
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}

	private static string ResolveFilePath()
	{
		string overridePath = Environment.GetEnvironmentVariable(FilePathEnvironmentVariable);
		if (!string.IsNullOrWhiteSpace(overridePath))
		{
			return overridePath;
		}
		return Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			"SunEyeVision",
			"gateway-write.json");
	}
}
