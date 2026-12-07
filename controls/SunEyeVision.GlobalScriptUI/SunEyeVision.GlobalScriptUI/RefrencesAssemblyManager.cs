using System;
using System.Reflection;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.GlobalScriptUI;

public class RefrencesAssemblyManager
{
	private static string _systemPath = "";

	private static string vmpath = "";

	public static string SyetemPath
	{
		get
		{
			if (string.IsNullOrEmpty(_systemPath))
			{
				_systemPath = GetSystemPath();
			}
			return _systemPath;
		}
	}

	/// <summary>
	/// 产品安装目录（程序目录，带结尾分隔符）。
	/// 原厂脚本引擎在安装目录下的 GlobalScript\ 子目录放可引用程序集；
	/// 本产品按命名中立规则把 SunEyeVision.* 程序集平铺在程序目录，引用清单按同一目录解析。
	/// </summary>
	public static string ProductPath => CurrentPathHelper.Instance.GetCurrentPath();

	public static string GlobalScriptPath => ProductPath;

	public static string GlobalScriptCustomPath => ProductPath + "GlobalScript\\DLL";

	public static string ShellScriptPath => ProductPath + "Module(sp)\\x64\\Logic\\ShellModule";

	public static string ShellScriptCusotmPath => ProductPath + "Module(sp)\\x64\\Logic\\ShellModule\\DLL";

	public static string PlatformInstallPath
	{
		get
		{
			if (string.IsNullOrEmpty(vmpath))
			{
				vmpath = CurrentPathHelper.Instance.GetRegistryPath();
			}
			return vmpath;
		}
	}

	public static string PlatformPath => ProductPath;

	public static string GetSystemPath()
	{
		string imageRuntimeVersion = Assembly.GetAssembly(typeof(object)).ImageRuntimeVersion;
		string text = "";
		text = ((IntPtr.Size == 8) ? ("%SYSTEMROOT%\\Microsoft.NET\\Framework64\\" + imageRuntimeVersion) : ("%SYSTEMROOT%\\Microsoft.NET\\Framework\\" + imageRuntimeVersion));
		return Environment.ExpandEnvironmentVariables(text);
	}

	public static bool CheckAssemly(string assemblyName)
	{
		return true;
	}
}
