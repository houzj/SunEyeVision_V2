using System;
using System.Reflection;
using SunEyeVision.SourceCommon.VMUtility.SingleInstance;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript;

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

	public static string VisionMasterPath => CurrentPathHelper.Instance.GetCurrentPath();

	public static string GlobalScriptPath => VisionMasterPath + "GlobalScript";

	public static string GlobalScriptCustomPath => VisionMasterPath + "GlobalScript\\DLL";

	public static string ShellScriptPath => VisionMasterPath + "Module(sp)\\x64\\Logic\\ShellModule";

	public static string ShellScriptCusotmPath => VisionMasterPath + "Module(sp)\\x64\\Logic\\ShellModule\\DLL";

	public static string VMPath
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

	public static string VMPlatformPath => VisionMasterPath + "publicFile\\x64";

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
