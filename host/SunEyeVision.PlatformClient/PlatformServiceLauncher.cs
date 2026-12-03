using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.ServiceProcess;
using System.Threading;

namespace SunEyeVision.PlatformClient;

/// <summary>
/// 平台服务拉起器。对齐原厂 <c>VisionMaster.cfg</c> 的 <c>StartServerByExe</c> 语义：
/// 0 = 系统服务形式（确认已注册的服务在运行，未安装则回退进程内）；
/// 1 = exe 方式启动（由主程序拉起服务进程）。
/// </summary>
public static class PlatformServiceLauncher
{
	public const int ModeInProcess = 0;

	public const int ModeSystemService = 0;

	public const int ModeSpawnExe = 1;

	/// <summary>按配置确保服务可用。返回 true 表示服务可达（可走远程），false 表示应回退进程内。</summary>
	public static bool EnsureRunning(string host, int port, int startServerByExe, string serviceName,
		string serviceExePath, int timeoutMs = 20000, Action<string> log = null)
	{
		if (IsPortOpen(host, port))
		{
			log?.Invoke("平台服务已在运行：" + host + ":" + port);
			return true;
		}
		if (startServerByExe == ModeSpawnExe)
		{
			return Spawn(host, port, serviceExePath, timeoutMs, log);
		}
		return StartWindowsService(host, port, serviceName, timeoutMs, log);
	}

	private static bool StartWindowsService(string host, int port, string serviceName, int timeoutMs, Action<string> log)
	{
		try
		{
			using ServiceController controller = new ServiceController(serviceName);
			if (controller.Status != ServiceControllerStatus.Running)
			{
				log?.Invoke("启动平台服务：" + serviceName);
				controller.Start();
				controller.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromMilliseconds(timeoutMs));
			}
			return WaitPort(host, port, timeoutMs, log);
		}
		catch (InvalidOperationException ex)
		{
			// 未安装：按原厂同口径回退进程内，不在这里报致命错误。
			log?.Invoke("平台服务未安装（" + serviceName + "），回退进程内：" + ex.Message);
			return false;
		}
		catch (System.ComponentModel.Win32Exception ex)
		{
			log?.Invoke("平台服务启动失败（" + serviceName + "），回退进程内：" + ex.Message);
			return false;
		}
	}

	private static bool Spawn(string host, int port, string serviceExePath, int timeoutMs, Action<string> log)
	{
		if (string.IsNullOrWhiteSpace(serviceExePath) || !File.Exists(serviceExePath))
		{
			log?.Invoke("服务程序不存在，回退进程内：" + serviceExePath);
			return false;
		}
		log?.Invoke("以 exe 方式拉起平台服务：" + serviceExePath);
		Process.Start(new ProcessStartInfo
		{
			FileName = serviceExePath,
			Arguments = "console",
			WorkingDirectory = Path.GetDirectoryName(serviceExePath),
			UseShellExecute = false,
			CreateNoWindow = true
		});
		return WaitPort(host, port, timeoutMs, log);
	}

	/// <summary>等服务端口可连（服务启动是异步的，不能起完就假设可用）。</summary>
	public static bool WaitPort(string host, int port, int timeoutMs, Action<string> log = null)
	{
		int waited = 0;
		while (waited < timeoutMs)
		{
			if (IsPortOpen(host, port))
			{
				log?.Invoke("平台服务已就绪：" + host + ":" + port);
				return true;
			}
			Thread.Sleep(200);
			waited += 200;
		}
		log?.Invoke("等待平台服务超时：" + host + ":" + port);
		return false;
	}

	public static bool IsPortOpen(string host, int port, int timeoutMs = 300)
	{
		try
		{
			using TcpClient probe = new TcpClient();
			if (!probe.ConnectAsync(host, port).Wait(timeoutMs))
			{
				return false;
			}
			return probe.Connected;
		}
		catch (AggregateException)
		{
			return false;
		}
		catch (SocketException)
		{
			return false;
		}
	}
}
