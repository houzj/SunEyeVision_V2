using System;
using SunEyeVision.SourceCommon.VMUtility.SingleInstance;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Xml;

namespace SunEyeVision.SourceCommon.Localization;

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
			if (InfoKey.First() == '%' && InfoKey.Last() == '%' && InfoKey.Length > 1)
			{
				return InfoKey.Substring(1, InfoKey.Length - 2);
			}
			if (LocalizationResourceDictionary.GetInstance() == null)
			{
				return InfoKey;
			}
			if (LocalizationResourceDictionary.GetInstance().Count == 0 && Application.Current != null)
			{
				LocalizationResourceDictionary.GetInstance().UpdateSource();
			}
			string text = (string)LocalizationResourceDictionary.GetInstance()[InfoKey];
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

	public static string GetLangSet(string inputString, char separator)
	{
		return string.Join(separator.ToString() ?? "", from p in inputString.Split(separator)
			select GetLang(p));
	}

	public static void ChangeLanguage(string language)
	{
		if (LanguageChangeEvent != null)
		{
			LanguageChangeEvent(null, null);
		}
	}

	public static void LangSetSave(string Langtype)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string filename = CurrentPathHelper.Instance.GetCurrentPath() + "LangCFG\\LanguageSet.cfg";
		xmlDocument.Load(filename);
		xmlDocument.SelectSingleNode("VisionMasterCfgRoot/LangSet").InnerText = Langtype;
		xmlDocument.Save(filename);
	}

	public static string GetLangParm()
	{
		XmlDocument xmlDocument = new XmlDocument();
		string filename = CurrentPathHelper.Instance.GetCurrentPath() + "LangCFG\\LanguageSet.cfg";
		xmlDocument.Load(filename);
		return xmlDocument.SelectSingleNode("VisionMasterCfgRoot/LangSet").InnerText;
	}

	public static string GetLang(string InfoKey, string InfoValue)
	{
		try
		{
			if (LocalizationResourceDictionary.GetInstance().Count == 0 && Application.Current != null)
			{
				LocalizationResourceDictionary.GetInstance().UpdateSource();
			}
			if (LocalizationResourceDictionary.GetInstance().Contains(InfoKey))
			{
				return (string)LocalizationResourceDictionary.GetInstance()[InfoKey];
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
		if (!(lang == "DefaultCH"))
		{
			if (lang == "English")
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
