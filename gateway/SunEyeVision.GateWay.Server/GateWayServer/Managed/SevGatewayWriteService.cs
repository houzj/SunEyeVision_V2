using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 本机回环写服务：把「11000 通信模块」的 <c>WriteXxx-{dev}#{addr}</c> 参数键转成网关写设备。
///
/// 背景（证据见验收文档第 50/51 节）：引擎（<c>SevCorePlatformBackend</c>）在平台服务端进程，
/// 网关在主程序进程，脚本写通信必须跨进程。原厂网关是独立应用、平台内核经
/// <c>GW-PlatformSDK.dll</c> 客户端封装下发；本侧选「网关留在主程序 + 本机回环写服务」这一形态，
/// 不改平台请求-应答协议（避免服务端读线程阻塞等回包）。
///
/// 协议：单行 JSON 请求 <c>{"Token":"…","Key":"WriteString-1#2","Value":"&lt;Base64&gt;"}</c>，
/// 单行 JSON 应答 <c>{"Code":0}</c>；端口与令牌写入
/// <c>%LOCALAPPDATA%\SunEyeVision\gateway-write.json</c>，服务端只读该文件。
/// 文件路径可用环境变量 <c>SUNEYEVISION_GATEWAY_WRITE_FILE</c> 覆盖（测试隔离用）。
/// </summary>
internal static class SevGatewayWriteService
{
	/// <summary>覆盖端口文件路径的环境变量（测试用；生产不设置）。</summary>
	internal const string FilePathEnvironmentVariable = "SUNEYEVISION_GATEWAY_WRITE_FILE";

	private const string DefaultFileName = "gateway-write.json";

	private static readonly object SyncRoot = new object();

	private static TcpListener _listener;

	private static Thread _thread;

	private static string _token;

	private static string _filePath;

	private static bool _running;

	/// <summary>服务是否在运行。</summary>
	internal static bool IsRunning
	{
		get
		{
			lock (SyncRoot)
			{
				return _running;
			}
		}
	}

	/// <summary>当前端口文件路径（未启动时为 null）。</summary>
	internal static string FilePath
	{
		get
		{
			lock (SyncRoot)
			{
				return _filePath;
			}
		}
	}

	/// <summary>启动写服务（幂等）。已启动返回 true。</summary>
	internal static bool Start()
	{
		lock (SyncRoot)
		{
			if (_running)
			{
				return true;
			}
			try
			{
				TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
				listener.Start();
				int port = ((IPEndPoint)listener.LocalEndpoint).Port;
				string token = Guid.NewGuid().ToString("N");
				string path = ResolveFilePath();
				string directory = Path.GetDirectoryName(path);
				if (!string.IsNullOrEmpty(directory))
				{
					Directory.CreateDirectory(directory);
				}
				string json = JsonSerializer.Serialize(new
				{
					Port = port,
					Token = token,
					ProcessId = Environment.ProcessId
				});
				File.WriteAllText(path, json, new UTF8Encoding(false));

				_listener = listener;
				_token = token;
				_filePath = path;
				_running = true;
				_thread = new Thread(AcceptLoop)
				{
					IsBackground = true,
					Name = "SevGatewayWriteService"
				};
				_thread.Start();
				LogHelper.objLog.Info($"[网关托管] 本机写服务已启动 port={port} 文件={path}");
				return true;
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error("[网关托管] 本机写服务启动失败：" + ex.Message);
				_listener = null;
				_filePath = null;
				_token = null;
				return false;
			}
		}
	}

	/// <summary>停止写服务并删除端口文件（幂等）。</summary>
	internal static void Stop()
	{
		lock (SyncRoot)
		{
			if (!_running)
			{
				return;
			}
			_running = false;
			try
			{
				_listener?.Stop();
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Warn("[网关托管] 本机写服务监听停止失败：" + ex.Message);
			}
			_listener = null;
			try
			{
				if (!string.IsNullOrEmpty(_filePath) && File.Exists(_filePath))
				{
					File.Delete(_filePath);
				}
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Warn("[网关托管] 本机写服务端口文件删除失败：" + ex.Message);
			}
			_filePath = null;
			_token = null;
			LogHelper.objLog.Info("[网关托管] 本机写服务已停止");
		}
	}

	private static string ResolveFilePath()
	{
		string overridePath = Environment.GetEnvironmentVariable(FilePathEnvironmentVariable);
		if (!string.IsNullOrWhiteSpace(overridePath))
		{
			return overridePath;
		}
		string directory = Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			"SunEyeVision");
		return Path.Combine(directory, DefaultFileName);
	}

	private static void AcceptLoop()
	{
		while (true)
		{
			TcpListener listener;
			lock (SyncRoot)
			{
				if (!_running || _listener == null)
				{
					return;
				}
				listener = _listener;
			}
			TcpClient client;
			try
			{
				client = listener.AcceptTcpClient();
			}
			catch (SocketException)
			{
				return;
			}
			catch (ObjectDisposedException)
			{
				return;
			}
			try
			{
				using (client)
				{
					client.ReceiveTimeout = 5000;
					client.SendTimeout = 5000;
					using NetworkStream stream = client.GetStream();
					using StreamReader reader = new StreamReader(stream, Encoding.UTF8, false, 1024, leaveOpen: true);
					using StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false), 1024, leaveOpen: true)
					{
						AutoFlush = true
					};
					string request = reader.ReadLine();
					int code = HandleRequest(request);
					writer.WriteLine(JsonSerializer.Serialize(new { Code = code }));
				}
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error("[网关托管] 本机写服务处理请求失败：" + ex.Message);
			}
		}
	}

	/// <summary>解析一行请求并执行写设备；返回网关错误码（不抛异常）。</summary>
	private static int HandleRequest(string request)
	{
		if (string.IsNullOrWhiteSpace(request))
		{
			return SevGatewayRuntime.InvalidParam;
		}
		WriteRequest parsed;
		try
		{
			parsed = JsonSerializer.Deserialize<WriteRequest>(request);
		}
		catch (JsonException ex)
		{
			LogHelper.objLog.Error("[网关托管] 本机写服务请求格式错误：" + ex.Message);
			return SevGatewayRuntime.InvalidParam;
		}
		if (parsed == null || string.IsNullOrEmpty(parsed.Token) || string.IsNullOrEmpty(parsed.Key))
		{
			return SevGatewayRuntime.InvalidParam;
		}
		lock (SyncRoot)
		{
			if (!_running || _token == null || !string.Equals(parsed.Token, _token, StringComparison.Ordinal))
			{
				LogHelper.objLog.Error("[网关托管] 本机写服务令牌校验失败");
				return SevGatewayRuntime.InvalidParam;
			}
		}
		byte[] value;
		try
		{
			value = parsed.Value == null ? Array.Empty<byte>() : Convert.FromBase64String(parsed.Value);
		}
		catch (FormatException ex)
		{
			LogHelper.objLog.Error("[网关托管] 本机写服务的值不是合法 Base64：" + ex.Message);
			return SevGatewayRuntime.InvalidParam;
		}
		return SevGatewayRuntime.Instance.TryWriteCommKey(parsed.Key, value);
	}

	/// <summary>请求体（字段名与 JSON 一致，大小写不敏感）。</summary>
	private sealed class WriteRequest
	{
		public string Token { get; set; }

		public string Key { get; set; }

		public string Value { get; set; }
	}

	/// <summary>
	/// 解析通信写键：<c>WriteString-/WriteInt-/WriteFloat-/WriteBytes-{dev}#{addr}</c>。
	/// 第 50 节证据：平台内核 <c>CClientManager::PF_SetBinaryData</c> 恒拼 <c>%d#%d</c>（地址 -1 即 <code>#-1</code>）；
	/// 为兼容脚本托管层「设备级无 #」的键，缺地址段时按 -1 处理。
	/// </summary>
	internal static bool TryParseCommKey(string key, out string operation, out uint moduleId, out int addressId)
	{
		operation = null;
		moduleId = 0u;
		addressId = -1;
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		string rest;
		if (key.StartsWith("WriteString-", StringComparison.Ordinal))
		{
			operation = "WriteString";
			rest = key.Substring("WriteString-".Length);
		}
		else if (key.StartsWith("WriteBytes-", StringComparison.Ordinal))
		{
			operation = "WriteBytes";
			rest = key.Substring("WriteBytes-".Length);
		}
		else if (key.StartsWith("WriteInt-", StringComparison.Ordinal))
		{
			operation = "WriteInt";
			rest = key.Substring("WriteInt-".Length);
		}
		else if (key.StartsWith("WriteFloat-", StringComparison.Ordinal))
		{
			operation = "WriteFloat";
			rest = key.Substring("WriteFloat-".Length);
		}
		else
		{
			return false;
		}
		string[] parts = rest.Split('#');
		if (parts.Length > 2 || parts.Length == 0)
		{
			return false;
		}
		if (!uint.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out moduleId))
		{
			return false;
		}
		if (parts.Length == 2
			&& !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out addressId))
		{
			return false;
		}
		return true;
	}

	/// <summary>小端 int 字节 → <c>1;2</c>（原厂脚本 <c>SendCommDeviceData</c> 用 <c>;</c> 分隔，对称）。</summary>
	internal static string FormatInts(byte[] value)
	{
		if (value == null || value.Length == 0)
		{
			return string.Empty;
		}
		List<string> parts = new List<string>(value.Length / 4);
		for (int i = 0; i + 4 <= value.Length; i += 4)
		{
			parts.Add(BitConverter.ToInt32(value, i).ToString(CultureInfo.InvariantCulture));
		}
		return string.Join(";", parts);
	}

	/// <summary>小端 float 字节 → <c>1.5;2.5</c>（同上，<c>;</c> 分隔）。</summary>
	internal static string FormatFloats(byte[] value)
	{
		if (value == null || value.Length == 0)
		{
			return string.Empty;
		}
		List<string> parts = new List<string>(value.Length / 4);
		for (int i = 0; i + 4 <= value.Length; i += 4)
		{
			parts.Add(BitConverter.ToSingle(value, i).ToString("R", CultureInfo.InvariantCulture));
		}
		return string.Join(";", parts);
	}
}
