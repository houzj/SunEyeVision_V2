#define TRACE
using System;
using System.Diagnostics;
using System.IO;
using System.Xml;
using SunEyeVision.SourceCommon.Log;
using Microsoft.Win32;
using SunEyeVision.SourceCommon.VMUtility.SingleInstance;

namespace SunEyeVision.SourceCommon.VMUtility;

public static class BrowserUtil
{
	private static string GetSplitString(string src)
	{
		string[] array = src.Split('"');
		return (array != null && array.Length >= 2) ? array[1] : string.Empty;
	}

	private static string GetDefaultBrowserPath()
	{
		string result = string.Empty;
		try
		{
			string text = "shell\\open\\command\\";
			string name = "SOFTWARE\\Microsoft\\Windows\\Shell\\Associations\\UrlAssociations\\http\\UserChoice";
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(name);
			if (registryKey != null)
			{
				string text2 = registryKey.GetValue("ProgId").ToString();
				string arg = "SOFTWARE\\Classes";
				RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey($"{arg}\\{text2}\\{text}");
				if (registryKey2 != null)
				{
					result = GetSplitString(registryKey2.GetValue("").ToString());
				}
				else
				{
					Trace.WriteLine($"[HRPUriNavigator] GetDefaultBrowserPath first try failed, Registry[CurrentUser] SOFTWARE\\Classes\\{text2} is null.");
					RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey($"{arg}\\{text2}\\{text}");
					if (registryKey3 != null)
					{
						result = GetSplitString(registryKey3.GetValue("").ToString());
					}
					else
					{
						Trace.WriteLine($"[HRPUriNavigator] GetDefaultBrowserPath failed, Registry[LocalMachine] SOFTWARE\\Classes\\{text2} is null.");
					}
				}
			}
			else
			{
				RegistryKey registryKey4 = Registry.ClassesRoot.OpenSubKey($"http\\{text}");
				if (registryKey4 != null)
				{
					result = GetSplitString(registryKey4.GetValue("").ToString());
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}

	public static bool OpenUrl(string url)
	{
		string defaultBrowserPath = GetDefaultBrowserPath();
		if (string.IsNullOrEmpty(defaultBrowserPath))
		{
			return false;
		}
		url = url.Replace(".html%3F", ".html?");
		ProcessStartInfo processStartInfo = new ProcessStartInfo();
		processStartInfo.FileName = defaultBrowserPath;
		processStartInfo.UseShellExecute = false;
		processStartInfo.Arguments = "\"" + url + "\"";
		LogHelper.Info($"Open Help URL:{url}, Defalut Browser:{defaultBrowserPath}");
		Process process = Process.Start(processStartInfo);
		if (process == null || process.HasExited)
		{
			processStartInfo.FileName = "explorer.exe";
			Process process2 = Process.Start(processStartInfo);
			if (process2 == null || process2.HasExited)
			{
				return false;
			}
		}
		return true;
	}

	public static int OpenModuleHelpUrl(string moduleXmlPath, string language)
	{
		if (File.Exists(moduleXmlPath))
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(moduleXmlPath);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//ToolBoxItemData");
			if (xmlNode != null)
			{
				string text = xmlNode.SelectSingleNode("helpUrl")?.InnerText;
				string arg = CurrentPathHelper.Instance.GetCurrentPath();
				if (CurrentPathHelper.Instance.IsSDKMode)
				{
					arg = Path.GetDirectoryName(CurrentPathHelper.Instance.GetVMInstallPath());
				}
				string text2 = $"{arg}\\Help\\{language}\\{text}.html";
				if (!File.Exists(text2))
				{
					string path = Path.GetDirectoryName(moduleXmlPath) + "\\GuidTemp.txt";
					if (File.Exists(path))
					{
						text = File.ReadAllText(path);
						text2 = $"{arg}\\Help\\{language}\\{text}.html";
					}
				}
				if (File.Exists(text2))
				{
					string uri = $"{arg}\\Help\\{language}\\index.html";
					UriBuilder uriBuilder = new UriBuilder(uri);
					uriBuilder.Query = $"guid={text}.html";
					string url = uriBuilder.Uri.ToString();
					if (!OpenUrl(url))
					{
						return 1;
					}
					return 0;
				}
				LogHelper.Error($"html is not find,{text2}");
			}
			else
			{
				LogHelper.Error($"ToolBoxItemData is not find,{moduleXmlPath}");
			}
		}
		else
		{
			LogHelper.Error($"ToolItemInfo file is not find,{moduleXmlPath}");
		}
		return 2;
	}
}
