using System;
using System.Diagnostics;
using System.IO;
using System.ServiceProcess;
using SunEyeVision.Identity;
using SunEyeVision.Log;
using Microsoft.Win32;

namespace SunEyeVision.Host;

public class ServiceManager
{
	public static bool ServiceIsExisted(string serviceName)
	{
		ServiceController[] services = ServiceController.GetServices();
		ServiceController[] array = services;
		foreach (ServiceController serviceController in array)
		{
			if (serviceController.ServiceName == serviceName)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckServiceDirectory(string serviceName)
	{
		string expectedDirectory = GetServerDirectory();
		string imagePath = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + serviceName)?.GetValue("ImagePath") as string;
		if (string.IsNullOrEmpty(imagePath))
		{
			return false;
		}
		string imageDirectory = Path.GetDirectoryName(imagePath.Trim().Trim('"'));
		return string.Equals(imageDirectory, expectedDirectory, StringComparison.OrdinalIgnoreCase);
	}

	public static bool ServiceIsRunning(string serviceName)
	{
		ServiceController serviceController = null;
		try
		{
			serviceController = new ServiceController(serviceName);
			if (serviceController.Status != ServiceControllerStatus.Running && serviceController.Status != ServiceControllerStatus.StartPending)
			{
				return false;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.Message);
			return false;
		}
		finally
		{
			serviceController.Close();
		}
		return true;
	}

	/// <summary>
	/// 注册本产品自己的 Windows 服务。
	/// 原件执行 Server\ServerInstall.bat，脚本里写死 net stop / sc delete VisionMasterServer，
	/// 运行一次就会停用并删除原厂的同名服务；本产品改为用 sc.exe 注册自己的服务名和路径。
	/// </summary>
	public static bool InstallService()
	{
		string serverExecutable = GetServerExecutablePath();
		if (!File.Exists(serverExecutable))
		{
			throw new FileNotFoundException($"未找到服务端可执行文件，无法注册 Windows 服务：{serverExecutable}", serverExecutable);
		}
		string arguments = $"create \"{PlatformIdentity.ServerWindowsServiceName}\" binPath= \"\\\"{serverExecutable}\\\"\" start= demand DisplayName= \"{PlatformIdentity.ProductName} Server\"";
		ProcessStartInfo startInfo = new ProcessStartInfo("sc.exe", arguments)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};
		using (Process process = Process.Start(startInfo))
		{
			string standardOutput = process.StandardOutput.ReadToEnd();
			string standardError = process.StandardError.ReadToEnd();
			process.WaitForExit();
			if (process.ExitCode != 0)
			{
				throw new InvalidOperationException($"注册 Windows 服务失败（sc.exe 退出码 {process.ExitCode}）：{standardError}{standardOutput}");
			}
		}
		LogHelper.Info($"注册 Windows 服务成功：{PlatformIdentity.ServerWindowsServiceName} => {serverExecutable}");
		return true;
	}

	/// <summary>服务端可执行文件全路径（相对当前目录解析，Main 已把当前目录切到安装根目录）。</summary>
	private static string GetServerExecutablePath()
	{
		return Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), PlatformIdentity.ServerExecutableRelativePath));
	}

	/// <summary>服务端所在目录，用于判断已注册服务的实际路径是否属于本产品。</summary>
	private static string GetServerDirectory()
	{
		return Path.GetDirectoryName(GetServerExecutablePath());
	}

	public static bool StartService(string serviceName)
	{
		bool result = true;
		ServiceController serviceController = null;
		try
		{
			serviceController = new ServiceController(serviceName);
			if (serviceController.Status != ServiceControllerStatus.Running && serviceController.Status != ServiceControllerStatus.StartPending)
			{
				serviceController.Start();
			}
		}
		catch (Exception ex)
		{
			result = false;
			LogHelper.Error(ex.Message);
		}
		finally
		{
			serviceController?.Close();
		}
		return result;
	}
}
