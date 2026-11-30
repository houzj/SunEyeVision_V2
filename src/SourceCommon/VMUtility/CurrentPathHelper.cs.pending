using System;
using System.IO;
using Microsoft.Win32;

namespace SunEyeVision.SourceCommon.VMUtility.SingleInstance;

public class CurrentPathHelper
{
	private readonly string _registrykeyPathName = "SOFTWARE\\WOW6432Node\\MVDAlgorithmSDK";

	private readonly string _strSDKEnv = Environment.GetEnvironmentVariable("MVDALGO_DEV_ENV") + "\\ReferencedAssemblies\\VMControls";

	public bool IsSDKMode = true;

	private static readonly CurrentPathHelper instance;

	public static CurrentPathHelper Instance => instance;

	static CurrentPathHelper()
	{
		instance = new CurrentPathHelper();
		string config = ConfigurationHelper.GetConfig("StartClientMode");
		if (string.IsNullOrWhiteSpace(config) || config.Equals("1"))
		{
			instance.IsSDKMode = true;
		}
	}

	private CurrentPathHelper()
	{
	}

	public string GetCurrentPath()
	{
		string result = AppDomain.CurrentDomain.BaseDirectory;
		if (IsSDKMode)
		{
			string text = GetRegistrykeyPath();
			if (!text.EndsWith("\\"))
			{
				text += "\\";
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				result = text;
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
