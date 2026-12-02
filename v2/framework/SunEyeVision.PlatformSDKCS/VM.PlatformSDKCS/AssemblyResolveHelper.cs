using System;
using System.IO;
using System.Reflection;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 依赖程序集解析补位（原件按注册表 AssemblyFoldersEx\VisionMaster 指向原厂目录，
/// 已改为只从本程序目录解析）。
/// </summary>
public class AssemblyResolveHelper
{
	private static readonly AssemblyResolveHelper instance;

	public static AssemblyResolveHelper Instance => instance;

	/// <summary>
	/// 用于环境变量二次开发动态加载DLL
	/// [临时解决方案]
	/// </summary>
	/// <returns></returns>
	public static AssemblyResolveHelper GetInstance()
	{
		return instance;
	}

	static AssemblyResolveHelper()
	{
		instance = new AssemblyResolveHelper();
		if (CurrentPathHelper.Instance.IsSDKMode)
		{
			AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;
		}
	}

	private AssemblyResolveHelper()
	{
	}

	~AssemblyResolveHelper()
	{
		AppDomain.CurrentDomain.AssemblyResolve -= CurrentDomain_AssemblyResolve;
	}

	private static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
	{
		Assembly assembly = null;
		AssemblyName assemblyName = new AssemblyName(args.Name);
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		if (assemblies == null)
		{
			return assembly;
		}
		Assembly[] array = assemblies;
		foreach (Assembly assembly2 in array)
		{
			if (assembly2.FullName.Equals(args.Name, StringComparison.CurrentCultureIgnoreCase))
			{
				assembly = assembly2;
				break;
			}
		}
		if (assembly == null)
		{
			string text = GetAssemblyDirectory() + "\\" + assemblyName.Name + ".dll";
			if (File.Exists(text))
			{
				assembly = Assembly.LoadFrom(text);
			}
			else
			{
				string text2 = GetAssemblyDirectory() + "\\myLibs\\" + assemblyName.Name + ".dll";
				if (!File.Exists(text2))
				{
					return null;
				}
				assembly = Assembly.LoadFrom(text2);
			}
		}
		return assembly;
	}

	/// <summary>
	/// 原件从注册表 AssemblyFoldersEx\VisionMaster 取原厂安装目录并从中加载依赖程序集；
	/// 本产品不链接原厂二进制且只有桌面形态，只从本程序目录解析（见 CurrentPathHelper）。
	/// </summary>
	private static string GetAssemblyDirectory()
	{
		return CurrentPathHelper.Instance.GetCurrentPath().TrimEnd('\\');
	}
}
