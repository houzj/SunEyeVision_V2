using System;
using System.IO;
using SunEyeVision.Identity;
using SunEyeVision.Utility;

namespace SunEyeVision.AppData;

public static class AppDataFactory
{
	private static AppData _appData = null;

	public static string AppDataFilePath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "\\AppData.dat";

	public static string AppSavedDataFilePath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "\\Resources\\RevertSource\\AppData.dat";

	public static string AppDataGifPath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "\\WelcomePage.GIF";

	public static string AppSavedDataGifPath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "\\Resources\\RevertSource\\WelcomePage.GIF";

	public static string AppLibConfigPath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "\\myLibs\\Librarys.Config";

	public static string AppSaveLibConfigPath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "\\Resources\\RevertSource\\Librarys.Config";

	public static string AppDataExePath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "\\" + PlatformIdentity.ClientProcessName + ".exe";

	public static string AppDataBackupExePath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "\\Resources\\RevertSource\\" + PlatformIdentity.ClientProcessName + ".exe";

	public static AppData Instance(bool isLoadData = true)
	{
		if (_appData == null)
		{
			_appData = new AppData();
			if (isLoadData)
			{
				LoadAppData();
			}
		}
		return _appData;
	}

	private static bool IsDocumentIntegrity(string appDataFilePath)
	{
		if (!File.Exists(appDataFilePath))
		{
			return false;
		}
		if (new FileInfo(appDataFilePath).Length == 0L)
		{
			return false;
		}
		_appData = SerializationHelper.DeSerialization<AppData>(appDataFilePath);
		if (_appData == null)
		{
			return false;
		}
		return true;
	}

	public static void LoadAppData()
	{
		try
		{
			if (!IsDocumentIntegrity(AppDataFilePath))
			{
				_appData = new AppData();
				_appData.Serialization(AppDataFilePath);
				if (!File.Exists(AppSavedDataFilePath))
				{
					_appData.Serialization(AppSavedDataFilePath);
				}
				File.Copy(AppDataGifPath, AppSavedDataGifPath, overwrite: true);
			}
			if (File.Exists(AppDataFilePath) && !File.Exists(AppSavedDataFilePath))
			{
				File.Copy(AppDataFilePath, AppSavedDataFilePath, overwrite: true);
				File.Copy(AppDataGifPath, AppSavedDataGifPath, overwrite: true);
			}
			if (File.Exists(AppLibConfigPath) && !File.Exists(AppSaveLibConfigPath))
			{
				File.Copy(AppLibConfigPath, AppSaveLibConfigPath, overwrite: true);
			}
			if (File.Exists(AppDataExePath) && !File.Exists(AppDataBackupExePath))
			{
				File.Copy(AppDataExePath, AppDataBackupExePath);
			}
		}
		catch
		{
		}
	}

	public static void SaveAppData()
	{
		if (!File.Exists(AppDataFilePath))
		{
			_appData = new AppData();
		}
		_appData.Serialization(AppDataFilePath);
	}
}
