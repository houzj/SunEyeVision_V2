using System;
using System.IO;
using Microsoft.Win32;

namespace SunEyeVision.GateWay.Localization;

public class CurrentPathHelper
{
	private readonly string _registrykeyPathName = "SOFTWARE\\WOW6432Node\\Microsoft\\.NETFramework\\v4.0.30319\\AssemblyFoldersEx\\VisionMaster";

	public bool IsSDKMode;

	public bool IsExeMode;

	private static readonly CurrentPathHelper instance;

	public static CurrentPathHelper Instance => instance;

	static CurrentPathHelper()
	{
		instance = new CurrentPathHelper();
		string config = ConfigurationHelper.GetConfig("StartClientMode");
		string config2 = ConfigurationHelper.GetConfig("ExeMode");
		if (string.IsNullOrWhiteSpace(config) || config.Equals("1"))
		{
			instance.IsSDKMode = true;
		}
		if (config2 == "1")
		{
			instance.IsExeMode = true;
		}
	}

	private CurrentPathHelper()
	{
	}

	public string GetCurrentPath()
	{
		string result = AppDomain.CurrentDomain.BaseDirectory;
		if (!IsExeMode)
		{
			if (IsSDKMode)
			{
				string text = GetRegistrykeyPath() + "\\SunEyeVision.GateWay";
				if (!string.IsNullOrWhiteSpace(text))
				{
					result = text;
				}
			}
			else
			{
				result = AppDomain.CurrentDomain.BaseDirectory + "\\SunEyeVision.GateWay";
			}
		}
		return result;
	}

	private string GetRegistrykeyPath()
	{
		string result = string.Empty;
		try
		{
			RegistryKey localMachine = Registry.LocalMachine;
			RegistryKey registryKey = localMachine.OpenSubKey(_registrykeyPathName);
			object value = registryKey.GetValue("");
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
			localMachine.Close();
		}
		catch
		{
		}
		return result;
	}
}
