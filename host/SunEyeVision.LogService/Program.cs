using System;
using System.Diagnostics;
using System.ServiceProcess;
using System.Threading;

namespace SunEyeVision.LogService;

/// <summary>
/// 入口。命令形态对齐原厂 <c>MVDLogServer.exe install</c> + <c>sc start MVDLogServer</c>：
///   SunEyeVision.LogService install    注册并启动服务
///   SunEyeVision.LogService uninstall  停止并删除服务
///   SunEyeVision.LogService console    控制台运行（调试用，不注册服务）
///   SunEyeVision.LogService run        后台进程方式运行（由主程序拉起，原厂 MvLogServer 形态）
///   无参数                              以服务方式运行（由 SCM 拉起）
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
					// 宿主按 pid 传保活契约：run <宿主PID>（见 CompanionProcessLauncher）。
					return RunBackground(args.Length > 1 ? args[1] : null);
				default:
					ServiceBase.Run(new LogService());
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
		using LogRuntime runtime = LogRuntime.Start(LogRuntime.DefaultConfigPath);
		Console.WriteLine("日志服务已启动（控制台模式）。按 Ctrl+C 退出。");
		ManualResetEventSlim stop = new ManualResetEventSlim(false);
		Console.CancelKeyPress += (_, e) =>
		{
			e.Cancel = true;
			stop.Set();
		};
		stop.Wait();
		return 0;
	}

	/// <summary>
	/// 后台进程形态运行（原厂 MvLogServer 由主程序拉起的形态）。
	/// 带宿主 PID 时启用 PID 保活：宿主消失即自退，避免闪退后进程泄露。
	/// 无 PID 时退化为旧行为（永久驻留），兼容手工/旧宿主拉起。
	/// </summary>
	private static int RunBackground(string hostPidText)
	{
		// 单实例互斥：对齐原厂 vServerApp Program.cs:34 的单实例检查。
		// 用具名 Mutex（Local 作用域），抢不到说明本实例已在跑，直接退出。
		using Mutex singleton = new Mutex(true, @"Local\SunEyeVision.LogService.SingleInstance", out bool createdNew);
		if (!createdNew)
		{
			Console.Error.WriteLine("日志服务实例已在运行，本次退出。" );
			return 0;
		}

		using LogRuntime runtime = LogRuntime.Start(LogRuntime.DefaultConfigPath);
		if (int.TryParse(hostPidText, out int hostPid) && hostPid > 0)
		{
			using HostWatchdog watchdog = new HostWatchdog(hostPid);
			watchdog.Start();
			new ManualResetEventSlim(false).Wait();
		}
		else
		{
			// 无宿主 PID：保持旧形态（手工 run，无保活契约）。
			new ManualResetEventSlim(false).Wait();
		}
		return 0;
	}

	private static int Install()
	{
		string exePath = Process.GetCurrentProcess().MainModule.FileName;
		int create = RunSc($"create {LogConfig.ServiceName} binPath= \"{exePath}\" start= auto DisplayName= \"{LogConfig.DisplayName}\"");
		if (create != 0)
		{
			return create;
		}
		RunSc($"description {LogConfig.ServiceName} \"{LogConfig.DisplayName}\"");
		return RunSc($"start {LogConfig.ServiceName}");
	}

	private static int Uninstall()
	{
		RunSc($"stop {LogConfig.ServiceName}");
		return RunSc($"delete {LogConfig.ServiceName}");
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
