using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

using SunEyeVision.SourceCommon.Utility.SingleInstance;

namespace SunEyeVision.SourceCommon.GateWay.Localization;

public static class AppLocalizationService
{
	private static CultureInfo curLanguageDefine;

	private static string strDllName;

	public static EventHandler<EventArgs> LanguageChangeEvent;

	public static CultureInfo CurLanguageDefine
	{
		get
		{
			return curLanguageDefine;
		}
		set
		{
			if (curLanguageDefine.LCID != value.LCID)
			{
				curLanguageDefine = value;
				GetResource(curLanguageDefine);
			}
		}
	}

	public static ResourceDictionary LangResourceDictionary { get; private set; }

	static AppLocalizationService()
	{
		curLanguageDefine = new CultureInfo("zh-cn");
		strDllName = CurrentPathHelper.Instance.GetCurrentPath();
		GetResource(CurLanguageDefine);
	}

	public static ResourceDictionary GetResource(CultureInfo cultureInfo)
	{
		string text = strDllName + "/Lang/" + cultureInfo.Name + ".xaml";
		if (!File.Exists(text))
		{
			text = strDllName + "/GateWay/Lang/" + cultureInfo.Name + ".xaml";
		}
		Uri source = new Uri(text, UriKind.RelativeOrAbsolute);
		try
		{
			LangResourceDictionary = new ResourceDictionary
			{
				Source = source
			};
			return LangResourceDictionary;
		}
		catch (Exception)
		{
			return null;
		}
	}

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
			return ((string)LangResourceDictionary[InfoKey]) ?? InfoKey;
		}
		catch
		{
			return InfoKey;
		}
	}

	public static string GetLangSet(params string[] ls)
	{
		StringBuilder sb = new StringBuilder();
		ls.ToList().ForEach((string p) =>
		{
			sb.Append(GetLang(p));
		});
		return sb.ToString();
	}

	public static void ChangeLanguage(string language)
	{
		if (LanguageChangeEvent != null)
		{
			LanguageChangeEvent(null, null);
		}
	}

    /// <summary>
    /// 原厂 <c>Apps.Localization.AppLocalizationService.GetLangParm()</c>：返回当前界面语言标识（如 zh-cn）。
    /// 本平台语言由 LanguageSet 配置与资源字典统一承载，这里返回同一语义的语言标识。
    /// </summary>
    public static string GetLangParm()
    {
        return CurLanguageDefine.Name;
    }
}
