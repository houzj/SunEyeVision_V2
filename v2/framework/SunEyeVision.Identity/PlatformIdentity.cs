using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace SunEyeVision.Identity;

/// <summary>
/// SunEyeVision 平台身份的单一真源。
///
/// 本产品与原厂 VisionMaster 必须能同机独立运行：进程名、Windows 服务名、本机通信端点、
/// 模块代理端口池、辅助进程名、文件关联都只允许从这里取值。禁止在其它位置另写原厂身份字面量，
/// 也禁止"按进程名无条件终止进程"——那会终止同机上正在运行的原厂软件，属于对原厂安装的破坏。
///
/// 证据（原厂取值）：监听端点 tcp://127.0.0.1:5556 见 Server/ServerConfiguration.ini 的 ClientRepAddress；
/// 服务名 VisionMasterServer 见 Server/ServerInstall.bat 的 net stop / sc delete；
/// 模块代理端口池 10000-10040 见 ModuleProxy 配置的 PortPoolMin/PortPoolMax；
/// 文件关联 ProgID vm310 见原厂 VisionMaster.exe 的 RefreshRegistry。
/// 本产品在这里统一切换到 SunEyeVision 命名空间下的独立取值，不改动原厂任何注册与安装。
/// </summary>
public static class PlatformIdentity
{
	/// <summary>产品名（界面标题、配置文件前缀）。</summary>
	public const string ProductName = "SunEyeVision";

	/// <summary>客户宿主进程名（不含扩展名）。</summary>
	public const string ClientProcessName = "SunEyeVision.Host";

	/// <summary>服务端进程名（不含扩展名）。</summary>
	public const string ServerProcessName = "SunEyeVision.Server";

	/// <summary>服务端可执行文件相对安装根目录的路径。</summary>
	public const string ServerExecutableRelativePath = @"Server\SunEyeVision.Server.exe";

	/// <summary>Windows 服务名。原厂为 VisionMasterServer，本产品必须不同名，否则会停用/删除原厂服务。</summary>
	public const string ServerWindowsServiceName = "SunEyeVisionServer";

	/// <summary>本机通信端点。原厂为 tcp://127.0.0.1:5556，本产品必须换端口，否则会抢占原厂服务地址。</summary>
	public const string ClientEndpoint = "tcp://127.0.0.1:5656";

	/// <summary>模块代理端口池下限。原厂为 10000，本产品整体上移，避免与原厂子进程端口冲突。</summary>
	public const int ModuleProxyPortPoolMin = 20000;

	/// <summary>模块代理端口池上限。</summary>
	public const int ModuleProxyPortPoolMax = 20040;

	/// <summary>兼容工具进程名（不含扩展名）。</summary>
	public const string CompatibleToolProcessName = "SunEyeVision.CompatibleTool";

	/// <summary>兼容工具可执行文件名。</summary>
	public const string CompatibleToolExecutableName = "SunEyeVision.CompatibleTool.exe";

	/// <summary>安装根目录（含尾部目录分隔符）。</summary>
	public static string InstallRoot { get; } = EnsureTrailingSeparator(AppDomain.CurrentDomain.BaseDirectory);

	/// <summary>按安装根目录拼接本产品自己的可执行文件全路径。</summary>
	public static string GetOwnPath(string fileName)
	{
		return Path.Combine(InstallRoot, fileName);
	}

	/// <summary>判断给定路径是否位于本产品安装目录内。</summary>
	public static bool IsUnderInstallRoot(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return false;
		}
		string fullPath;
		try
		{
			fullPath = Path.GetFullPath(path);
		}
		catch (Exception exception) when (exception is ArgumentException || exception is NotSupportedException || exception is PathTooLongException)
		{
			// 路径非法时无法证明属于本产品，按"不属于"处理（宁可不终止，也不误杀）。
			return false;
		}
		return fullPath.StartsWith(InstallRoot, StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>
	/// 判断进程是否属于本产品安装目录。
	/// 读不到可执行路径（权限不足、位数不同）时按"不属于"处理：无法证明是自己的进程就绝不终止。
	/// </summary>
	public static bool IsOwnProcess(Process process)
	{
		if (process == null)
		{
			return false;
		}
		string fileName;
		try
		{
			fileName = process.MainModule?.FileName;
		}
		catch (Exception exception) when (exception is Win32Exception || exception is InvalidOperationException || exception is NotSupportedException)
		{
			return false;
		}
		return IsUnderInstallRoot(fileName);
	}

	/// <summary>
	/// 终止本产品安装目录内的同名进程，返回实际终止的数量。
	/// 同名的外厂进程（例如原厂的 CompatibleTool.exe）一律不动。
	/// </summary>
	public static int KillOwnProcesses(string processName, int waitMilliseconds)
	{
		int killedCount = 0;
		foreach (Process process in Process.GetProcessesByName(processName))
		{
			using (process)
			{
				if (!IsOwnProcess(process) || process.HasExited)
				{
					continue;
				}
				process.Kill();
				process.WaitForExit(waitMilliseconds);
				killedCount++;
			}
		}
		return killedCount;
	}

	/// <summary>
	/// 找出本产品安装目录内第一个指定名称的进程，没有则返回 null。
	/// 同名的外厂进程不会被返回，调用方不会误用它或被它误导。
	/// </summary>
	public static Process FindOwnProcess(string processName)
	{
		foreach (Process process in Process.GetProcessesByName(processName))
		{
			if (IsOwnProcess(process))
			{
				return process;
			}
			process.Dispose();
		}
		return null;
	}

	/// <summary>
	/// 检测当前安装目录是否落在原厂 VisionMaster 安装目录内，返回命中的原厂文件全路径；
	/// 独立安装返回 null。判据只用原厂可执行文件，不硬编码安装路径，
	/// 因为本产品若被放进原厂 Applications 目录，会覆盖原厂 Server 与配置文件，造成原厂无法启动。
	/// </summary>
	public static string DetectForeignInstallMarker()
	{
		string[] foreignMarkers = { "VisionMaster.exe", @"Server\vServerApp.exe" };
		foreach (string marker in foreignMarkers)
		{
			string path = GetOwnPath(marker);
			if (File.Exists(path))
			{
				return path;
			}
		}
		return null;
	}

	private static string EnsureTrailingSeparator(string directory)
	{
		if (string.IsNullOrEmpty(directory))
		{
			return string.Empty;
		}
		char last = directory[directory.Length - 1];
		if (last == Path.DirectorySeparatorChar || last == Path.AltDirectorySeparatorChar)
		{
			return directory;
		}
		return directory + Path.DirectorySeparatorChar;
	}
}
