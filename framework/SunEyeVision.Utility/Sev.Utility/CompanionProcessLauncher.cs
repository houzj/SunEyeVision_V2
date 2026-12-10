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
	/// 确保一个后台进程在跑；不存在就按给定参数拉起。
	/// 判重按「进程名 + 可执行文件路径」：同名但来自其它安装目录的进程不算本实例，
	/// 避免新旧版本互扰（历史缺陷：旧版 D:\软件安装\ 占名导致新版不拉起自己的服务）。
	/// </summary>
	public static bool EnsureProcessRunning(string processName, string exePath, string arguments,
		int waitMs = 5000, Action<string> log = null)
	{
		if (string.IsNullOrWhiteSpace(processName) || string.IsNullOrWhiteSpace(exePath))
		{
			return false;
		}
		if (IsProcessRunning(processName, exePath, out bool foreignInstance))
		{
			log?.Invoke("后台进程已在运行：" + processName + "（" + exePath + "）");
			return true;
		}
		if (foreignInstance)
		{
			log?.Invoke("发现同名但非本安装目录的进程：" + processName
				+ "，按本产品路径重新拉起：" + exePath);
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
			if (IsProcessRunning(processName, exePath, out _))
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

	/// <summary>
	/// 判断指定进程是否以给定 exe 路径在跑。
	/// <paramref name="foreignInstance"/> 返回 true 表示存在同名但路径不同的进程（外部/旧版本实例）。
	/// </summary>
	public static bool IsProcessRunning(string processName, string exePath, out bool foreignInstance)
	{
		foreignInstance = false;
		try
		{
			string expected = string.IsNullOrWhiteSpace(exePath) ? null : Path.GetFullPath(exePath);
			foreach (Process p in Process.GetProcessesByName(processName))
			{
				try
				{
					string actual = p.MainModule.FileName;
					if (expected == null || string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					foreignInstance = true;
				}
				catch (Exception)
				{
					// 无权读取其它用户进程路径时按"存在"处理，避免重复拉起造成冲突。
					foreignInstance = true;
				}
			}
			return false;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
	}

	/// <summary>按进程名判断是否在跑（进程名不带 .exe）。保留兼容，不校验路径。</summary>
	public static bool IsProcessRunning(string processName)
	{
		return IsProcessRunning(processName, null, out _);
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
