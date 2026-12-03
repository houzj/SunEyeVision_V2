using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows;
using SunEyeVision.BaseData;
using SunEyeVision.Log;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.Localization;

public class LocalLanguageResourceDictionary : DynamicResourceDictionary
{
	private static Lazy<LocalLanguageResourceDictionary> instance = new Lazy<LocalLanguageResourceDictionary>(() => new LocalLanguageResourceDictionary());

	private static int updateTime = 0;

	public static LocalLanguageResourceDictionary Instance => instance.Value;

	public LocalLanguageResourceDictionary()
	{
		try
		{
			LogHelper.Info("LocalLanguageResourceDictionary----构造----start");
			if (Application.Current == null)
			{
				new FrameworkElement();
			}
			LoadLangResource();
			LogHelper.Info("LocalLanguageResourceDictionary----构造----end");
		}
		catch (Exception ex)
		{
			LogHelper.Info("LocalLanguageResourceDictionary----构造----catch----start");
			new FrameworkElement();
			UpdateSource();
			Debugger.Log(0, null, "set language is error:" + ex.ToString());
			LogHelper.Info("LocalLanguageResourceDictionary----构造----catch----end");
		}
	}

	public void UpdateSource()
	{
		try
		{
			LogHelper.Info("LocalLanguageResourceDictionary----UpdateSource----start");
			if (updateTime <= 1)
			{
				Interlocked.Increment(ref updateTime);
				LoadLangResource();
				LogHelper.Info("LocalLanguageResourceDictionary----UpdateSource----end");
			}
		}
		catch (Exception ex)
		{
			Debugger.Log(0, null, "set language is error:" + ex.ToString());
		}
	}

	private void LoadLangResource()
	{
		LogHelper.Info("LocalLanguageResourceDictionary----LoadLangResource----start");
		string arg = "zh-cn";
		Uri uri = null;
		if (File.Exists(CurrentPathHelper.Instance.GetCurrentPath() + "LangCFG/LanguageSet.cfg"))
		{
			arg = AppLocalizationService.GetLangParm();
		}
		string uriString = $"Resources/{arg}.xaml";
		uri = new Uri(uriString, UriKind.RelativeOrAbsolute);
		Source = uri;
		LogHelper.Info("LocalLanguageResourceDictionary----LoadLangResource----end");
	}
}
