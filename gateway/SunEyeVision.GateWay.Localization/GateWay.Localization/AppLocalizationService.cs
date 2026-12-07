using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;

namespace SunEyeVision.GateWay.Localization;

public static class AppLocalizationService
{
	private static CultureInfo curLanguageDefine;

	private static string strDllName;

	/// <summary>语言字典缓存的同步对象。</summary>
	private static readonly object dictionarySync = new object();

	/// <summary>已加载的语言字典；未加载或非 STA 线程访问时为 null。</summary>
	private static ResourceDictionary langResourceDictionary;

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
				lock (dictionarySync)
				{
					langResourceDictionary = null;
				}
				GetResource(curLanguageDefine);
			}
		}
	}

	/// <summary>
	/// 语言字典。WPF <see cref="ResourceDictionary"/> 有线程亲和性：一旦在后台线程加载，
	/// UI 线程读取会抛异常，<see cref="GetLang"/> 的 catch 便退回键名（实测通信管理窗口
	/// 显示 Lang_ComDeviceList 等键名即由此产生）。因此非 STA 线程返回 null，等 UI 线程再加载。
	/// </summary>
	public static ResourceDictionary LangResourceDictionary
	{
		get
		{
			lock (dictionarySync)
			{
				if (langResourceDictionary != null)
				{
					return langResourceDictionary;
				}
				if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
				{
					return null;
				}
				return GetResource(curLanguageDefine);
			}
		}
		private set
		{
			lock (dictionarySync)
			{
				langResourceDictionary = value;
			}
		}
	}

	static AppLocalizationService()
	{
		curLanguageDefine = new CultureInfo("zh-cn");
		strDllName = CurrentPathHelper.Instance.GetCurrentPath();
	}

	public static ResourceDictionary GetResource(CultureInfo cultureInfo)
	{
		string text = strDllName + "/Lang/" + cultureInfo.Name + ".xaml";
		if (!File.Exists(text))
		{
			text = strDllName + "/SunEyeVision.GateWay/Lang/" + cultureInfo.Name + ".xaml";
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
}
