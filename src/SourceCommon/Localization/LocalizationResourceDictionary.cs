using System;
using System.IO;
using System.Threading;
using SunEyeVision.SourceCommon.BaseData;
using SunEyeVision.SourceCommon.VMUtility.SingleInstance;


namespace SunEyeVision.SourceCommon.Localization;

public class LocalizationResourceDictionary : DynamicResourceDictionary
{
	private static object syncObj = new object();

	private static LocalizationResourceDictionary instance = null;

	private static int updateTime = 0;

	public static LocalizationResourceDictionary Instance => GetInstance();

	public static LocalizationResourceDictionary GetInstance()
	{
		if (instance == null)
		{
			lock (syncObj)
			{
				if (instance == null)
				{
					instance = new LocalizationResourceDictionary();
				}
			}
		}
		return instance;
	}

	public LocalizationResourceDictionary()
	{
		try
		{
			string text = "zh-cn";
			Uri uri = null;
			if (File.Exists(CurrentPathHelper.Instance.GetCurrentPath() + "LangCFG/LanguageSet.cfg"))
			{
				text = AppLocalizationService.GetLangParm();
			}
			uri = new Uri(CurrentPathHelper.Instance.GetCurrentPath() + "/Lang/" + text + ".xaml", UriKind.RelativeOrAbsolute);
			Source = uri;
		}
		catch
		{
		}
	}

	public void UpdateSource()
	{
		try
		{
			if (updateTime <= 0)
			{
				Interlocked.Increment(ref updateTime);
				string text = "zh-cn";
				Uri uri = null;
				if (File.Exists(CurrentPathHelper.Instance.GetCurrentPath() + "LangCFG/LanguageSet.cfg"))
				{
					text = AppLocalizationService.GetLangParm();
				}
				uri = new Uri(CurrentPathHelper.Instance.GetCurrentPath() + "/Lang/" + text + ".xaml", UriKind.RelativeOrAbsolute);
				Source = uri;
			}
		}
		catch
		{
		}
	}
}
