using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Apps.ColorFun;
using Apps.Data;
using Apps.Localization;
using Apps.XmlParser;
using Apps.XmlParser.ParamTab;
using Hik.Xml;
using VM.AppData;
using VM.Core;
using VM.PlatformSDKCS;
using VM.Utility.SingleInstance;
using VMControls.Interface;
using VMControls.RenderInterface;
using VMControls.WPF.GlobalUI;

namespace VM.ExtensionMethod;

public static class ExtensionMethod
{
	private static bool _isUpdatedVersionInfo = false;

	public static List<IROI> GetRoiList(this VmModule module, int imageWidth, int imageHeight, string roiName = "RoiType")
	{
		if (imageWidth > 0 && imageHeight > 0)
		{
			List<IROI> list = new List<IROI>();
			BaseNode baseNode = module.Params.GetParamRoot()?.FindBaseNodeByName(roiName);
			if (baseNode is ROISelecter)
			{
				(baseNode as IGetROI)?.GetRoiList(imageWidth, imageHeight, list);
				return list;
			}
		}
		return null;
	}

	public static void SetRoiList(this VmModule module, int imageWidth, int imageHeight, List<IROI> inputRois, string roiName = "RoiType")
	{
		if (imageWidth > 0 && imageHeight > 0 && inputRois != null)
		{
			BaseNode baseNode = module.Params.GetParamRoot()?.FindBaseNodeByName(roiName);
			if (baseNode is ROISelecter)
			{
				(baseNode as IGetROI)?.SetRoiList(imageWidth, imageHeight, inputRois);
			}
		}
	}

	public static IList<object> GetDisplayObjectList(this VmModule module)
	{
		return (VmSolution.Instance[((IVmFullPath)module).FullPath + ".[Display]"] is ParamRoot paramRoot) ? paramRoot.GetDisplayList() : null;
	}

	public static List<string> GetCameraTypeList()
	{
		ObservableCollection<CameraInfo> observableCollection = new ObservableCollection<CameraInfo>();
		try
		{
			string text = CurrentPathHelper.Instance.GetCurrentPath() + "Module(sp)\\x64\\Global\\";
			string[] directories = Directory.GetDirectories(text);
			string[] array = directories;
			foreach (string path in array)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				FileInfo[] files = directoryInfo.GetFiles();
				foreach (FileInfo fileInfo in files)
				{
					if (fileInfo.Name == directoryInfo.Name + ".xml")
					{
						string path2 = text + "\\" + directoryInfo.Name + "\\" + fileInfo.Name;
						CameraDeviceTypeHelper.GetModuleType(path2, observableCollection);
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is VmException { errorCode: not -536870142 })
			{
				throw ex;
			}
			throw ex;
		}
		return observableCollection.Select((CameraInfo p) => p.Type)?.ToList();
	}

	public static void ChangeLanguageType(string type)
	{
		if ((!(type != "zh-cn") || !(type != "en-us")) && !(type == AppLocalizationService.GetLangType()))
		{
			AppLocalizationService.ChangeLanguage(type);
			FunctionCameraManager.Execute("OnCloseParamsTabControl");
		}
	}

	public static void ChangeColorStyle(int type)
	{
		if (type >= 1 && type <= 3)
		{
			ColorThemesResourceDictionary.SetColorResource("ColorStyle" + type);
		}
	}

	public static Dictionary<string, string> GetVMVisionInfo()
	{
		VM.AppData.AppData appData = AppDataFactory.Instance();
		if (!_isUpdatedVersionInfo)
		{
			using Process process = new Process();
			string text = Path.Combine(CurrentPathHelper.Instance.GetVMInstallPath(), "Tools\\VersionInfoTool.exe");
			if (File.Exists(text))
			{
				process.StartInfo.FileName = text;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.UseShellExecute = false;
				process.Start();
				process.WaitForExit(5000);
				_isUpdatedVersionInfo = true;
			}
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string lang = AppLocalizationService.GetLang("版本信息");
		string versionInfo = appData.VersionInfo;
		if (!string.IsNullOrEmpty(versionInfo))
		{
			versionInfo = GetBuildDate(versionInfo);
			dictionary.Add(lang, versionInfo);
		}
		string lang2 = AppLocalizationService.GetLang("补丁版本信息");
		string versionInfo2 = AppDataFactory.Instance().GetVersionInfo("VM_Patch");
		if (!string.IsNullOrEmpty(versionInfo2))
		{
			versionInfo2 = GetBuildDate(versionInfo2);
			dictionary.Add(lang2, versionInfo2);
		}
		string lang3 = AppLocalizationService.GetLang("2D_OperatorVersion");
		string text2 = AppDataFactory.Instance().GetVersionInfo("MVDAlgorithmSDK_2D");
		if (string.IsNullOrEmpty(text2))
		{
			try
			{
				text2 = GetAlgorithmVersionInfo("ReferencedAssemblies\\Algorithms\\MVDVersionObtain.Net.dll");
			}
			catch
			{
			}
		}
		if (!string.IsNullOrEmpty(text2))
		{
			text2 = GetBuildDate(text2);
			dictionary.Add(lang3, text2);
		}
		string lang4 = AppLocalizationService.GetLang("2D算子补丁版本号");
		string versionInfo3 = AppDataFactory.Instance().GetVersionInfo("MVDAlgorithmSDK_Patch");
		if (!string.IsNullOrEmpty(versionInfo3))
		{
			versionInfo3 = GetBuildDate(versionInfo3);
			dictionary.Add(lang4, versionInfo3);
		}
		string lang5 = AppLocalizationService.GetLang("DL_OperatorVersion");
		string text3 = AppDataFactory.Instance().GetVersionInfo("MVDAlgorithmSDK_DeepLearning");
		if (string.IsNullOrEmpty(text3))
		{
			try
			{
				text3 = GetAlgorithmVersionInfo("ReferencedAssemblies\\Algorithms\\MVD_DLAlgorithm.Net.dll");
			}
			catch
			{
			}
		}
		if (!string.IsNullOrEmpty(text3))
		{
			text3 = GetBuildDate(text3);
			dictionary.Add(lang5, text3);
		}
		string lang6 = AppLocalizationService.GetLang("MVS_Support_Version");
		string versionInfo4 = AppDataFactory.Instance().GetVersionInfo("MVS_STD");
		if (!string.IsNullOrEmpty(versionInfo4))
		{
			dictionary.Add(lang6, versionInfo4);
		}
		return dictionary;
	}

	private static string GetBuildDate(string versionValue)
	{
		if (versionValue.IndexOf("@") > -1)
		{
			versionValue = versionValue.Substring(0, versionValue.IndexOf("@"));
		}
		return versionValue;
	}

	private static string GetAlgorithmVersionInfo(string filePath)
	{
		string result = "";
		string environmentVariable = Environment.GetEnvironmentVariable("MVDALGO_DEV_ENV");
		if (!string.IsNullOrEmpty(environmentVariable))
		{
			string text = Path.Combine(environmentVariable, filePath);
			if (File.Exists(text))
			{
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text);
				string value = Regex.Match(versionInfo.FileVersion, "\\d+.\\d+.\\d+.\\d+").Value;
				string text2 = Regex.Match(versionInfo.FileDescription, "\\d{4}/\\d{2}/\\d{2}").Value.Replace("/", "");
				if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text2))
				{
					result = "V" + value + " Build" + text2;
				}
			}
		}
		return result;
	}
}
