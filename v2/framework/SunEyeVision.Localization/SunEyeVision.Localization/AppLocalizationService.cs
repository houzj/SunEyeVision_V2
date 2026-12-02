using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Xml;
using SunEyeVision.Log;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.Localization;

public static class AppLocalizationService
{
	public static EventHandler<EventArgs> LanguageChangeEvent;

	private const string ch = "。；，：？！、“”‘’（）—";

	private const string en = ".;,:?!\\\"\"''()-";

	public static ResourceDictionary LangResourceDictionary { get; private set; }

	public static ResourceDictionary ErrorCodeResourceDictionary { get; private set; }

	public static string UnDoTranslate(string info)
	{
		return "%" + info + "%";
	}

	public static string GetLang(string InfoKey)
	{
		try
		{
			if (string.IsNullOrEmpty(InfoKey))
			{
				return null;
			}
			if (InfoKey[0] == '%' && InfoKey[InfoKey.Length - 1] == '%' && InfoKey.Length > 1)
			{
				return InfoKey.Substring(1, InfoKey.Length - 2);
			}
			if (LocalizationResourceDictionary.Instance == null)
			{
				return InfoKey;
			}
			if (LocalizationResourceDictionary.Instance.Count == 0 && Application.Current != null)
			{
				LogHelper.Info($"GetLang(string InfoKey)----当前key为{InfoKey}---UpdateSource--start");
				LocalizationResourceDictionary.Instance.UpdateSource();
				LogHelper.Info($"GetLang(string InfoKey)----当前key为{InfoKey}---UpdateSource--end");
			}
			string text = (string)LocalizationResourceDictionary.Instance[InfoKey];
			if (text == null && ErrorCodeResourceDictionary != null)
			{
				text = (string)ErrorCodeResourceDictionary[InfoKey];
			}
			return text ?? InfoKey;
		}
		catch
		{
			return InfoKey;
		}
	}

	public static string GetLang(string InfoKey, bool needLeftSpace, bool needRightSpace)
	{
		if (GetLangType() != "English")
		{
			return GetLang(InfoKey);
		}
		return (needLeftSpace ? " " : "") + GetLang(InfoKey) + (needLeftSpace ? "" : " ");
	}

	public static string GetLangSet(string inputString, char separator)
	{
		return string.Join(separator.ToString() ?? "", from p in inputString.Split(separator)
			select GetLang(p));
	}

	public static void ChangeLanguage(string language)
	{
		LogHelper.Info("AppLocalizationService----ChangeLanguage----start");
		bool flag = LocalizationResourceDictionary.SetLangResource(language);
		if (LanguageChangeEvent != null)
		{
			LanguageChangeEvent(null, null);
		}
		if (flag)
		{
			LogHelper.Info("AppLocalizationService----ChangeLanguage-----LangSetSave--start");
			LangSetSave(language);
			LogHelper.Info("AppLocalizationService----ChangeLanguage----end");
		}
	}

	public static void LangSetSave(string Langtype)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string text = CurrentPathHelper.Instance.GetCurrentPath() + "LangCFG\\LanguageSet.cfg";
		try
		{
			xmlDocument.Load(text);
		}
		catch
		{
			CheckLangSet(text);
			xmlDocument.Load(text);
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("SunEyeVisionCfgRoot/LangSet");
		xmlNode.InnerText = Langtype;
		xmlDocument.Save(text);
	}

	public static string GetLangParm()
	{
		XmlDocument xmlDocument = new XmlDocument();
		string text = CurrentPathHelper.Instance.GetCurrentPath() + "LangCFG\\LanguageSet.cfg";
		try
		{
			xmlDocument.Load(text);
			return xmlDocument.SelectSingleNode("SunEyeVisionCfgRoot/LangSet")?.InnerText;
		}
		catch
		{
			return CheckLangSet(text);
		}
	}

	private static string CheckLangSet(string path)
	{
		string result = "zh-cn";
		string path2 = CurrentPathHelper.Instance.GetCurrentPath() + "LangCFG\\config\\LanguageSetCH.cfg";
		if (!File.Exists(path2))
		{
			return result;
		}
		using (FileStream stream = new FileStream(path2, FileMode.Open, FileAccess.ReadWrite, FileShare.None, 8192, FileOptions.WriteThrough))
		{
			StreamReader streamReader = new StreamReader(stream);
			string value = streamReader.ReadToEnd();
			using FileStream stream2 = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None, 8192, FileOptions.WriteThrough);
			StreamWriter streamWriter = new StreamWriter(stream2);
			streamWriter.Write(value);
			streamWriter.Flush();
		}
		return result;
	}

	public static string GetLang(string InfoKey, string InfoValue)
	{
		try
		{
			if (LocalizationResourceDictionary.Instance.Count == 0 && Application.Current != null)
			{
				LogHelper.Info($"GetLang(string InfoKey, string InfoValue)----当前key为{InfoKey}---UpdateSource--start");
				LocalizationResourceDictionary.Instance.UpdateSource();
				LogHelper.Info($"GetLang(string InfoKey, string InfoValue)----当前key为{InfoKey}---UpdateSource--end");
			}
			if (LocalizationResourceDictionary.Instance.Contains(InfoKey))
			{
				return (string)LocalizationResourceDictionary.Instance[InfoKey];
			}
			if (ErrorCodeResourceDictionary.Contains(InfoKey))
			{
				return (string)ErrorCodeResourceDictionary[InfoKey];
			}
			return InfoValue;
		}
		catch (Exception)
		{
			return InfoValue;
		}
	}

	public static ResourceDictionary GetResource(LanguageType languageType, CultureInfo cultureInfo)
	{
		Uri source = new Uri("pack://SiteOfOrigin:,,,/Language/" + languageType.ToString() + "/" + cultureInfo.Name + ".xaml", UriKind.RelativeOrAbsolute);
		LangResourceDictionary = new ResourceDictionary
		{
			Source = source
		};
		return LangResourceDictionary;
	}

	public static string GetLangType()
	{
		string lang = GetLang("Language");
		string text = "zh-cn";
		string text2 = lang;
		if (!(text2 == "DefaultCH"))
		{
			if (text2 == "English")
			{
				return "en-us";
			}
			return "zh-cn";
		}
		return "zh-cn";
	}

	public static string GetPunctuation(string para)
	{
		string result = para;
		if (GetLangType() == "en-us")
		{
			char[] array = para.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				int num = "。；，：？！、“”‘’（）—".IndexOf(array[i]);
				if (num != -1)
				{
					array[i] = ".;,:?!\\\"\"''()-"[num];
				}
			}
			result = new string(array) + " ";
		}
		return result;
	}

	public static string GetInternalLang(string InfoKey)
	{
		try
		{
			if (string.IsNullOrEmpty(InfoKey))
			{
				return null;
			}
			if (InfoKey[0] == '%' && InfoKey[InfoKey.Length - 1] == '%' && InfoKey.Length > 1)
			{
				return InfoKey.Substring(1, InfoKey.Length - 2);
			}
			if (LocalLanguageResourceDictionary.Instance == null)
			{
				return InfoKey;
			}
			if (LocalLanguageResourceDictionary.Instance.Count == 0 && Application.Current != null)
			{
				LocalLanguageResourceDictionary.Instance.UpdateSource();
			}
			string text = (string)LocalLanguageResourceDictionary.Instance[InfoKey];
			return text ?? InfoKey;
		}
		catch
		{
			return InfoKey;
		}
	}

	public static ResourceDictionary GetErrorCodeResouce(LanguageType languageType, CultureInfo cultureInfo)
	{
		Uri source = new Uri("pack://SiteOfOrigin:,,,/ErrorCode/" + languageType.ToString() + "/" + cultureInfo.Name + ".xaml", UriKind.RelativeOrAbsolute);
		ErrorCodeResourceDictionary = new ResourceDictionary
		{
			Source = source
		};
		return ErrorCodeResourceDictionary;
	}
}
