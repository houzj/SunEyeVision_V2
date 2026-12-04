using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.ServiceProcess;
using System.Threading;
using System.Threading.Tasks;

namespace SunEyeVision.Utility;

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
		log?.Invoke("以进程方式拉起平台服务：" + serviceExePath);
		StartDetached(serviceExePath, "run");
		return WaitPort(host, port, timeoutMs, log);
	}

	/// <summary>
	/// 分离式启动：经一个短命的 cmd 转一手，cmd 拉起目标后立即退出。
	/// 直接 Process.Start 会让目标成为界面进程的子节点，任务管理器把后台进程折在
	/// 「应用 → SunEyeVision」下面；原厂的引擎/日志进程是独立后台进程（父进程不是界面），
	/// 转一手后目标进程的父 PID 指向已退出的 cmd，就与界面并列显示。
	/// </summary>
	private static void StartDetached(string exePath, string arguments)
	{
		string comspec = Environment.GetEnvironmentVariable("COMSPEC");
		if (string.IsNullOrEmpty(comspec))
		{
			comspec = "cmd.exe";
		}
		ProcessStartInfo startInfo = new ProcessStartInfo
		{
			FileName = comspec,
			// start 的第一个 "" 是窗口标题占位：缺了它，带引号的目标路径会被当成窗口标题。
			Arguments = "/c start \"\" \"" + exePath + "\" " + arguments,
			WorkingDirectory = Path.GetDirectoryName(exePath),
			UseShellExecute = false,
			CreateNoWindow = true
		};
		using Process launcher = Process.Start(startInfo);
		launcher?.WaitForExit(5000);
	}

	/// <summary>
	/// 按进程名确保一个后台进程在跑；不存在就按给定参数拉起。
	/// 用于没有 TCP 端口可探测的伴随进程（日志服务走 UDP，不能按端口判定）。
	/// 原厂同形态：主程序启动时拉起 vServerApp / MvLogServer 两个后台进程。
	/// </summary>
	public static bool EnsureProcessRunning(string processName, string exePath, string arguments,
		int waitMs = 5000, Action<string> log = null)
	{
		if (string.IsNullOrWhiteSpace(processName) || string.IsNullOrWhiteSpace(exePath))
		{
			return false;
		}
		if (IsProcessRunning(processName))
		{
			log?.Invoke("后台进程已在运行：" + processName);
			return true;
		}
		if (!File.Exists(exePath))
		{
			log?.Invoke("后台进程程序不存在：" + exePath);
			return false;
		}
		log?.Invoke("拉起后台进程：" + processName + "（" + exePath + " " + arguments + "）");
		StartDetached(exePath, arguments);
		int waited = 0;
		while (waited < waitMs)
		{
			if (IsProcessRunning(processName))
			{
				log?.Invoke("后台进程已就绪：" + processName);
				return true;
			}
			Thread.Sleep(100);
			waited += 100;
		}
		log?.Invoke("等待后台进程超时：" + processName);
		return false;
	}

	/// <summary>按进程名判断是否在跑（进程名不带 .exe）。</summary>
	public static bool IsProcessRunning(string processName)
	{
		try
		{
			return Process.GetProcessesByName(processName).Length > 0;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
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
			Task connect = probe.ConnectAsync(host, port);
			// 超时后连接任务仍可能在后台完成/失败（常以 SocketException「已中止 I/O 操作」收尾）。
			// 不接住这个异常就会变成未观察任务异常，被全局处理器弹成「程序异常」对话框。
			ObserveFault(connect);
			if (!connect.Wait(timeoutMs))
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

	/// <summary>接住任务的异常标记为已观察，避免未观察任务异常弹窗（异常本身仍不吞掉业务结果）。</summary>
	private static void ObserveFault(Task task)
	{
		task.ContinueWith(
			completed => { _ = completed.Exception; },
			CancellationToken.None,
			TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously,
			TaskScheduler.Default);
	}
}
