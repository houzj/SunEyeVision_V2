using System;
using System.Configuration;
using System.IO;
using System.Linq;

namespace SunEyeVision.SourceCommon.GateWay.Localization;

public class ConfigurationHelper
{
	public static string GetConfig(string key)
	{
		string result = string.Empty;
		try
		{
			result = ConfigurationManager.AppSettings[key];
		}
		catch (ConfigurationErrorsException)
		{
		}
		return result;
	}

	public static void SaveConfig(string key, string defaultValue)
	{
		Configuration configuration = ConfigurationManager.OpenExeConfiguration(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GateWayFramework.exe"));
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
}
