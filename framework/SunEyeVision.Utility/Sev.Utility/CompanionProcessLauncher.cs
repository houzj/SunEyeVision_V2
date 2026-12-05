using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace SunEyeVision.Utility;

/// <summary>
/// 伴随进程拉起器。原厂主程序启动时拉起 <c>vServerApp</c> 与 <c>MvLogServer</c> 两个后台进程；
/// 日志服务走 UDP、没有可探测端口，只能按进程名判定。本类只承担这一件事。
/// </summary>
public static class CompanionProcessLauncher
{
	/// <summary>
	/// 按进程名确保一个后台进程在跑；不存在就按给定参数拉起。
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

	/// <summary>以独立窗口方式拉起，主程序退出不影响它。</summary>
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
}
