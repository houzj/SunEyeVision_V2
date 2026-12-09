using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace SunEyeVision.Core;

/// <summary>
/// 通信模块（11000）读键的跨进程桥（T135）。
///
/// 背景：引擎与工具在平台服务端进程，网关在主程序进程。读通信数据工具按
/// <c>ReadData-{dev}#{addr}</c> 键取设备字节（键格式证据：原厂内核
/// <c>ReadData-%d#%d</c>，<c>ReadDatasModule.dll</c> 字符串表 <c>ReadData-%d#</c>/<c>ReadData-%d</c>，
/// 见 <c>ReadDatasModule.cs:18</c>；平台入口
/// <c>GetBinaryDataForDataqueue(ID, nDataSize, "ReadData-设备#地址")</c>）。
/// 双进程下该键在服务端进程查不到设备数据，本桥按写桥同一通道（本机回环 + 令牌 +
/// <c>%LOCALAPPDATA%\SunEyeVision\gateway-write.json</c>）把键转给主程序进程的网关读设备。
///
/// 通道不可用（客户端未运行、服务未启动、令牌失效、超时）返回 <c>false</c>，绝不假成功；
/// 通道可用但网关拒绝时返回 <c>true</c> 并透传 <paramref name="code"/>（如 <c>0xE0000001</c>）。
/// </summary>
public static class SevCommReadBridge
{
	/// <summary>覆盖端口文件路径的环境变量（与写桥/网关侧同名，指向同一文件）。</summary>
	public const string FilePathEnvironmentVariable = "SUNEYEVISION_GATEWAY_WRITE_FILE";

	/// <summary>原厂通用失败码 <c>0xE0000001</c>（网关拒绝/未实现时透传）。</summary>
	public const int GatewayRejected = unchecked((int)0xE0000001);

	/// <summary>
	/// 单次读默认缓冲：ReadDatasModule 默认 RowNum=1 × 1024 字节
	/// （<c>ReadDatasLogic.BuildReceiveSize</c>）。
	/// </summary>
	public const int DefaultReadSize = 1024;

	private const int ConnectTimeoutMilliseconds = 2000;

	private const int IoTimeoutMilliseconds = 3000;

	private static readonly object SyncRoot = new object();

	private static string cachedPath;

	private static int cachedPort;

	private static string cachedToken;

	private static DateTime cachedStampUtc;

	private static DateTime cachedLoadedUtc;

	/// <summary>该参数键是否是通信读命令（<c>ReadData-</c>）。</summary>
	public static bool IsCommReadKey(string key)
	{
		return !string.IsNullOrEmpty(key) && key.StartsWith("ReadData-", StringComparison.Ordinal);
	}

	/// <summary>按默认缓冲（1024 字节）读设备；语义见 <see cref="TryRead(string,int,out byte[],out int)"/>。</summary>
	public static bool TryRead(string key, out byte[] data, out int code)
	{
		return TryRead(key, DefaultReadSize, out data, out code);
	}

	/// <summary>
	/// 把读键交给主程序进程的网关服务，取回设备字节。
	/// 返回 <c>true</c> 表示通道成功：<paramref name="code"/> 为网关错误码（0=成功），
	/// 非 0 时 <paramref name="data"/> 为 null；
	/// 返回 <c>false</c> 表示通道不可用（调用方必须按失败处理，不得当成功）。
	/// </summary>
	public static bool TryRead(string key, int maxBytes, out byte[] data, out int code)
	{
		data = null;
		code = GatewayRejected;
		if (!IsCommReadKey(key))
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
				Op = "Read",
				Key = key,
				Size = maxBytes > 0 ? maxBytes : DefaultReadSize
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
			if (code != 0)
			{
				return true;
			}
			if (!document.RootElement.TryGetProperty("Data", out JsonElement dataElement)
				|| dataElement.ValueKind != JsonValueKind.String)
			{
				// Code=0 却没有数据属协议违约：按通道失败处理，不返回空数组冒充成功。
				return false;
			}
			data = Convert.FromBase64String(dataElement.GetString() ?? string.Empty);
			return true;
		}
		catch (Exception)
		{
			// 通道失败按不可用处理（调用方返回失败，不伪造成功）；具体原因由网关侧日志记录。
			data = null;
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
