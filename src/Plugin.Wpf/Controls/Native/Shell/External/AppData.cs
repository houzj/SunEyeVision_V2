using ConfigurationHelper = SunEyeVision.SourceCommon.Utility.ConfigurationHelper;
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.Utility;
using SunEyeVision.SourceCommon.Utility.SingleInstance;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.ApplicationData;

public class AppData
{
	public static string ModulesDir = CurrentPathHelper.Instance.GetCurrentPath() + "//Module(sp)//x64//";

	public static string ApplicationTemplateDir = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "//ApplicationTemplate//";

	public const string GroupInfoName = "ToolGroup.xml";

	public const string ToolInfoName = "ToolItemInfo.xml";

	public const string ApplicationInfoName = "ApplicationItemInfo.xml";

	public const string SaveSol = "SaveSol";

	public const string SaveSolRemote = "SaveSolRemote";

	public const string OpenSol = "OpenSol";

	public const string OpenSolRemote = "OpenSolRemote";

	public const string OpenProcess = "OpenProcess";

	public const string OpenApp = "OpenApp";

	public const string OpenSample = "OpenSample";

	public bool IsNeutral { get; set; }

	public bool IsUseCustomName { get; set; }

	public string CustomName { get; set; }

	public bool IsUseCustomVersion { get; set; }

	public string CustomVersion { get; set; }

	public bool IsUseCustomCopyright { get; set; }

	public string CustomCopyright { get; set; }

	public bool IsHideWelcomePage { get; set; }

	public bool IsHideGuidePage { get; set; }

	public bool IsHideHelp { get; set; }

	public bool IsHideLogo { get; set; }

	public bool IsHideLoginLogo { get; set; }

	public bool IsHideCopyright { get; set; }

	public bool IsHideMultiLanguage { get; set; }

	public bool IsHideGuideLine { get; set; }

	public bool IsHideServerAppLOGO { get; set; }

	public bool IsRightLayout { get; set; }

	public string AppName
	{
		get
		{
			if (!IsUseCustomName)
			{
				return ConfigurationHelper.GetConfig("ApplicationName");
			}
			return CustomName;
		}
	}

	public string AppCfgName => (IsUseCustomName ? CustomName : ConfigurationHelper.GetConfig("ApplicationName")) + ".cfg";

	public string AppCfgTempName => (IsUseCustomName ? CustomName : ConfigurationHelper.GetConfig("ApplicationName")) + "Temp.cfg";

	public string VersionCfg => "VersionInfo.config";

	public string VersionInfo
	{
		get
		{
			string text = GetVersionInfo("VM");
			if (string.IsNullOrEmpty(text))
			{
				if (IsUseCustomVersion)
				{
					return CustomVersion;
				}
				text = AppLocalizationService.GetLang("Lang_version") + " Build";
				string text2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigurationHelper.GetConfig("ApplicationName") + ".exe");
				if (File.Exists(text2))
				{
					FileInfo fileInfo = new FileInfo(text2);
					text += fileInfo.LastWriteTime.ToString("yyyyMMdd");
				}
				else
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "myLibs");
					text += directoryInfo.LastWriteTime.ToString("yyyyMMdd");
				}
			}
			return text;
		}
	}

	public string LastWriteTime
	{
		get
		{
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigurationHelper.GetConfig("ApplicationName") + ".exe");
			if (File.Exists(text))
			{
				return new FileInfo(text).LastWriteTime.ToString("yyyyMMdd");
			}
			return new DirectoryInfo(AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "myLibs").LastWriteTime.ToString("yyyyMMdd");
		}
	}

	public AppData()
	{
		IsNeutral = false;
		IsUseCustomName = false;
		CustomName = ConfigurationHelper.GetConfig("ApplicationName");
		IsUseCustomVersion = false;
		CustomVersion = AppLocalizationService.GetLang("Lang_version")?.Substring(1);
		IsHideWelcomePage = false;
		IsHideGuidePage = false;
		IsHideHelp = false;
		IsHideLogo = false;
		IsHideLoginLogo = false;
		IsHideCopyright = false;
		IsHideMultiLanguage = false;
		IsHideGuideLine = false;
		IsHideServerAppLOGO = false;
		IsRightLayout = false;
	}

	public string GetVersionInfo(string key)
	{
		string text = "";
		string text2 = Path.Combine(GetCurrentVMPath(), AppDataFactory.Instance().VersionCfg);
		if (File.Exists(text2))
		{
			XElement xElement = (from x in XDocument.Load(text2).Root.Elements()
				where x.Name == "VersionInfo"
				select x).FirstOrDefault((XElement x) => x.Attribute("Key").Value == key);
			if (xElement != null)
			{
				text = xElement.Attribute("Value").Value.Replace("-", "");
				if (text.IndexOf("@") > -1)
				{
					text = text.Substring(0, text.IndexOf("@"));
				}
			}
		}
		return text;
	}

	public string GetCurrentVMPath()
	{
		string text = CurrentPathHelper.Instance.GetCurrentPath();
		if (text != AppDomain.CurrentDomain.BaseDirectory && Directory.Exists(text))
		{
			string text2 = new DirectoryInfo(text)?.Parent?.Parent?.Parent?.Parent?.FullName + "\\Applications\\";
			if (Directory.Exists(text2))
			{
				text = text2;
			}
		}
		return text;
	}
}
