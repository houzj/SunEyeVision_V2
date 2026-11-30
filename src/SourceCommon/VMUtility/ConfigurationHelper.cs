using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using SunEyeVision.SourceCommon.Log;

namespace SunEyeVision.SourceCommon.VMUtility;

public class ConfigurationHelper
{
	private const string DefaultSectionName = "DefaultSection";

	private const string DefaultFileName = "App";

	private const string DefaultOpenPathKey = "ModuleOpenPath";

	public static string GetConfig(string key)
	{
		string result = string.Empty;
		try
		{
			result = ConfigurationManager.AppSettings[key];
		}
		catch (ConfigurationErrorsException)
		{
			LogHelper.Error($"Error reading app settings, key:{key}");
		}
		return result;
	}

	public static void SaveConfig(string key, string defaultValue)
	{
		Configuration configuration = ConfigurationManager.OpenExeConfiguration(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, GetConfig("ApplicationName") + ".exe"));
		AppSettingsSection appSettings = configuration.AppSettings;
		if (!appSettings.Settings.AllKeys.Contains(key))
		{
			appSettings.Settings.Add(key, defaultValue);
		}
		else
		{
			if (!(appSettings.Settings[key].Value != defaultValue))
			{
				return;
			}
			appSettings.Settings[key].Value = defaultValue;
		}
		configuration.Save(ConfigurationSaveMode.Modified);
		ConfigurationManager.RefreshSection("appSettings");
		Save(configuration.FilePath);
	}

	private static void Save(string path)
	{
		using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None, 8192, FileOptions.WriteThrough);
		string value = new StreamReader(fileStream).ReadToEnd();
		fileStream.Position = 0L;
		StreamWriter streamWriter = new StreamWriter(fileStream);
		streamWriter.Write(value);
		streamWriter.Flush();
		string directoryName = Path.GetDirectoryName(path);
		string path2 = string.Concat(str2: Path.GetExtension(path), str0: Path.GetFileNameWithoutExtension(path), str1: "_temp");
		using FileStream stream = new FileStream(Path.Combine(directoryName, path2), FileMode.Create, FileAccess.Write, FileShare.None, 8192, FileOptions.WriteThrough);
		StreamWriter streamWriter2 = new StreamWriter(stream);
		streamWriter2.Write(value);
		streamWriter2.Flush();
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	private static extern uint GetPrivateProfileSectionNames(IntPtr lpszReturnBuffer, uint nSize, string lpFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	private static extern uint GetPrivateProfileSection(string lpAppName, IntPtr lpReturnedString, uint nSize, string lpFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	private static extern uint GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, [In][Out] char[] lpReturnedString, uint nSize, string lpFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	private static extern uint GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, uint nSize, string lpFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	private static extern uint GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, string lpReturnedString, uint nSize, string lpFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool WritePrivateProfileSection(string lpAppName, string lpString, string lpFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool WritePrivateProfileString(string lpAppName, string lpKeyName, string lpString, string lpFileName);

	private static string[] INIGetAllSectionNames(string iniFile)
	{
		uint num = 32767u;
		string[] result = new string[0];
		IntPtr intPtr = Marshal.AllocCoTaskMem((int)(num * 2));
		uint privateProfileSectionNames = GetPrivateProfileSectionNames(intPtr, num, iniFile);
		if (privateProfileSectionNames != 0)
		{
			result = Marshal.PtrToStringAuto(intPtr, (int)privateProfileSectionNames).ToString().Split(new char[1], StringSplitOptions.RemoveEmptyEntries);
		}
		Marshal.FreeCoTaskMem(intPtr);
		return result;
	}

	private static string[] INIGetAllItems(string iniFile, string section)
	{
		uint num = 32767u;
		string[] result = new string[0];
		IntPtr intPtr = Marshal.AllocCoTaskMem((int)(num * 2));
		uint privateProfileSection = GetPrivateProfileSection(section, intPtr, num, iniFile);
		if (privateProfileSection != num - 2 || privateProfileSection == 0)
		{
			result = Marshal.PtrToStringAuto(intPtr, (int)privateProfileSection).Split(new char[1], StringSplitOptions.RemoveEmptyEntries);
		}
		Marshal.FreeCoTaskMem(intPtr);
		return result;
	}

	private static string[] INIGetAllItemKeys(string iniFile, string section)
	{
		string[] result = new string[0];
		if (string.IsNullOrEmpty(section))
		{
			throw new ArgumentException("必须指定节点名称", "section");
		}
		char[] array = new char[10240];
		if (GetPrivateProfileString(section, null, null, array, 10240u, iniFile) != 0)
		{
			result = new string(array).Split(new char[1], StringSplitOptions.RemoveEmptyEntries);
		}
		array = null;
		return result;
	}

	private static string INIGetStringValue(string iniFile, string section, string key, string defaultValue)
	{
		string result = defaultValue;
		if (string.IsNullOrEmpty(section))
		{
			throw new ArgumentException("必须指定节点名称", "section");
		}
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("必须指定键名称(key)", "key");
		}
		StringBuilder stringBuilder = new StringBuilder(10240);
		if (GetPrivateProfileString(section, key, defaultValue, stringBuilder, 10240u, iniFile) != 0)
		{
			result = stringBuilder.ToString();
		}
		stringBuilder = null;
		return result;
	}

	private static bool INIWriteItems(string iniFile, string section, string items)
	{
		if (string.IsNullOrEmpty(section))
		{
			throw new ArgumentException("必须指定节点名称", "section");
		}
		if (string.IsNullOrEmpty(items))
		{
			throw new ArgumentException("必须指定键值对", "items");
		}
		return WritePrivateProfileSection(section, items, iniFile);
	}

	private static bool INIWriteValue(string iniFile, string section, string key, string value)
	{
		if (string.IsNullOrEmpty(section))
		{
			throw new ArgumentException("必须指定节点名称", "section");
		}
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("必须指定键名称", "key");
		}
		if (value == null)
		{
			throw new ArgumentException("值不能为null", "value");
		}
		return WritePrivateProfileString(section, key, value, iniFile);
	}

	private static bool INIDeleteKey(string iniFile, string section, string key)
	{
		if (string.IsNullOrEmpty(section))
		{
			throw new ArgumentException("必须指定节点名称", "section");
		}
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("必须指定键名称", "key");
		}
		return WritePrivateProfileString(section, key, null, iniFile);
	}

	private static bool INIDeleteSection(string iniFile, string section)
	{
		if (string.IsNullOrEmpty(section))
		{
			throw new ArgumentException("必须指定节点名称", "section");
		}
		return WritePrivateProfileString(section, null, null, iniFile);
	}

	private static bool INIEmptySection(string iniFile, string section)
	{
		if (string.IsNullOrEmpty(section))
		{
			throw new ArgumentException("必须指定节点名称", "section");
		}
		return WritePrivateProfileSection(section, string.Empty, iniFile);
	}

	public static string INIGetStringValue(string keyName, string dirPath = null)
	{
		dirPath = ((dirPath != null) ? (dirPath + "/App.ini") : (AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "App.ini"));
		if (File.Exists(dirPath))
		{
			return INIGetStringValue(dirPath, "DefaultSection", keyName, null);
		}
		return null;
	}

	public static void INISetStringValue(string keyName, string value, string dirPath = null)
	{
		dirPath = ((dirPath != null) ? (dirPath + "/App.ini") : (AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "App.ini"));
		INIWriteValue(dirPath, "DefaultSection", keyName, value);
	}

	public static string INIGetDefaultOpenPath(string dirPath)
	{
		string text = INIGetStringValue("ModuleOpenPath", dirPath);
		if (Directory.Exists(text))
		{
			return text;
		}
		return null;
	}

	public static void INISetDefaultOpenPath(string value, string dirPath)
	{
		if (value != null && Directory.Exists(value))
		{
			INISetStringValue("ModuleOpenPath", value, dirPath);
		}
	}

	public static string GetConfigValue(string strkey)
	{
		string uri = GetConfig("ApplicationName") + ".cfg";
		try
		{
			return XDocument.Load(uri)?.Root.Elements().SingleOrDefault((XElement p) => p.Name == strkey)?.Elements().SingleOrDefault((XElement p) => p.Name == "CurValue")?.Value;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static void SaveConfig(XDocument doc)
	{
		string path = GetConfig("ApplicationName") + ".cfg";
		using FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 8192, FileOptions.WriteThrough);
		doc.Save(stream);
		string directoryName = Path.GetDirectoryName(path);
		string extension = Path.GetExtension(path);
		string path2 = Path.GetFileNameWithoutExtension(path) + "_temp" + extension;
		using FileStream stream2 = new FileStream(Path.Combine(directoryName, path2), FileMode.Create, FileAccess.Write, FileShare.None, 8192, FileOptions.WriteThrough);
		doc.Save(stream2);
	}

	public static void SaveConfig(XmlDocument doc)
	{
		string path = GetConfig("ApplicationName") + ".cfg";
		using FileStream outStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 8192, FileOptions.WriteThrough);
		doc.Save(outStream);
		string directoryName = Path.GetDirectoryName(path);
		string extension = Path.GetExtension(path);
		string path2 = Path.GetFileNameWithoutExtension(path) + "_temp" + extension;
		using FileStream outStream2 = new FileStream(Path.Combine(directoryName, path2), FileMode.Create, FileAccess.Write, FileShare.None, 8192, FileOptions.WriteThrough);
		doc.Save(outStream2);
	}
}
