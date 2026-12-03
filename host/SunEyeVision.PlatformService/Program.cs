using System;
using System.Diagnostics;
using System.ServiceProcess;
using System.Threading;

namespace SunEyeVision.PlatformService;

/// <summary>
/// 入口。命令形态对齐原厂（<c>VisionMasterServer.exe -i</c> 注册服务、<c>sc start</c> 启动）：
///   SunEyeVision.PlatformService install    注册并启动服务
///   SunEyeVision.PlatformService uninstall  停止并删除服务
///   SunEyeVision.PlatformService console    控制台运行（调试用）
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

	private static int Install()
	{
		string exePath = Process.GetCurrentProcess().MainModule.FileName;
		int create = RunSc($"create {ServiceConfig.DefaultServiceName} binPath= \"{exePath}\" start= auto");
		if (create != 0)
		{
			return create;
		}
		return RunSc($"start {ServiceConfig.DefaultServiceName}");
	}

	private static int Uninstall()
	{
		RunSc($"stop {ServiceConfig.DefaultServiceName}");
		return RunSc($"delete {ServiceConfig.DefaultServiceName}");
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
