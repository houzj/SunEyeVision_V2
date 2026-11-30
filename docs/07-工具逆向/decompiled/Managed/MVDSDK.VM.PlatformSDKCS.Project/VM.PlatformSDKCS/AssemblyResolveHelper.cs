using System;
using System.IO;
using System.Reflection;
using Microsoft.Win32;
using VM.Utility.SingleInstance;

namespace VM.PlatformSDKCS;

public class AssemblyResolveHelper
{
	private static readonly string _registrykeyPathName;

	private static readonly AssemblyResolveHelper instance;

	public static AssemblyResolveHelper Instance => instance;

	public static AssemblyResolveHelper GetInstance()
	{
		return instance;
	}

	static AssemblyResolveHelper()
	{
		_registrykeyPathName = "SOFTWARE\\WOW6432Node\\MVDAlgorithmSDK";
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
			string text = GetRegistrykeyPath() + "\\" + assemblyName.Name + ".dll";
			if (File.Exists(text))
			{
				assembly = Assembly.LoadFrom(text);
			}
			else
			{
				string text2 = GetRegistrykeyPath() + "\\myLibs\\" + assemblyName.Name + ".dll";
				if (!File.Exists(text2))
				{
					return null;
				}
				assembly = Assembly.LoadFrom(text2);
			}
		}
		return assembly;
	}

	private static string GetRegistrykeyPath()
	{
		string result = AppDomain.CurrentDomain.BaseDirectory;
		try
		{
			RegistryKey localMachine = Registry.LocalMachine;
			if (localMachine != null)
			{
				RegistryKey registryKey = localMachine.OpenSubKey(_registrykeyPathName);
				if (registryKey != null)
				{
					object value = registryKey.GetValue("VMControlPath");
					if (value != null && value is string text)
					{
						if (string.IsNullOrWhiteSpace(text))
						{
							return result;
						}
						if (Directory.Exists(text))
						{
							result = text;
						}
					}
					registryKey.Close();
				}
				localMachine.Close();
			}
		}
		catch
		{
		}
		return result;
	}
}
