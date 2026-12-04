using System;
using System.Diagnostics;
using System.ServiceProcess;
using System.Threading;

namespace SunEyeVision.PlatformService;

/// <summary>
/// 入口。命令形态对齐原厂（<c>VisionMasterServer.exe -i</c> 注册服务、<c>sc start</c> 启动）：
///   SunEyeVision.PlatformService install    注册并启动服务
///   SunEyeVision.PlatformService uninstall  停止并删除服务
///   SunEyeVision.PlatformService console    控制台运行（调试用，等 Ctrl+C）
///   SunEyeVision.PlatformService run        后台进程方式运行（由主程序拉起，原厂 vServerApp 形态）
///   无参数                                   以服务方式运行
/// </summary>
internal static class Program
{
	private static int Main(string[] args)
	{
		string command = args.Length > 0 ? args[0].Trim().ToLowerInvariant() : string.Empty;
		try
		{
			switch (command)
			{
				case "install":
					return Install();
				case "uninstall":
					return Uninstall();
				case "console":
					return RunConsole();
				case "run":
					// 后台进程形态：没有控制台，不读 Ctrl+C，只等进程结束（任务管理器里显示为后台进程）。
					return RunBackground();
				default:
					ServiceBase.Run(new PlatformService());
					return 0;
			}
		}
		catch (Exception ex)
		{
			Console.Error.WriteLine(ex.Message);
			return 1;
		}
	}

	private static int RunConsole()
	{
		using PlatformServer server = PlatformRuntime.Start(PlatformRuntime.DefaultConfigPath);
		Console.WriteLine("平台服务已启动（控制台模式）。按 Ctrl+C 退出。");
		ManualResetEventSlim stop = new ManualResetEventSlim(false);
		Console.CancelKeyPress += (_, e) =>
		{
			e.Cancel = true;
			stop.Set();
		};
		stop.Wait();
		return 0;
	}

	/// <summary>后台进程形态运行（原厂由主程序拉起的 vServerApp 就是这种形态）。</summary>
	private static int RunBackground()
	{
		using PlatformServer server = PlatformRuntime.Start(PlatformRuntime.DefaultConfigPath);
		new ManualResetEventSlim(false).Wait();
		return 0;
	}

	private static int Install()
	{
		string exePath = Process.GetCurrentProcess().MainModule.FileName;
		string serviceName = ServiceConfig.DefaultServiceName;
		int create = RunSc($"create {serviceName} binPath= \"{exePath}\" start= auto");
		if (create != 0)
		{
			return create;
		}
		// 服务描述与失败恢复：没有这两项时服务管理器里是一条无名服务，
		// 且进程崩溃后不会自动拉起，远程模式会表现为「服务端没了」。
		RunSc($"description {serviceName} \"SunEyeVision 平台服务：方案对象图、执行引擎与结果缓存\"");
		RunSc($"failure {serviceName} reset= 86400 actions= restart/5000/restart/10000/none/0");
		int start = RunSc($"start {serviceName}");
		if (start == 0)
		{
			Console.WriteLine("服务已安装并启动：" + serviceName);
		}
		return start;
	}

	private static int Uninstall()
	{
		string serviceName = ServiceConfig.DefaultServiceName;
		RunSc($"stop {serviceName}");
		return RunSc($"delete {serviceName}");
	}

	private static int RunSc(string arguments)
	{
		using Process process = Process.Start(new ProcessStartInfo
		{
			FileName = "sc.exe",
			Arguments = arguments,
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true
		});
		process.WaitForExit();
		string output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
		if (process.ExitCode != 0)
		{
			Console.Error.WriteLine("sc " + arguments + " 失败：" + output.Trim());
		}
		return process.ExitCode;
	}
}
