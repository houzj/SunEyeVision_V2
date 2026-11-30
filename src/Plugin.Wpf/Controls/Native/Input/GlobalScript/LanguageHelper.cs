using System;
using SunEyeVision.SourceCommon.Localization;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript;

public class LanguageHelper
{
	public static string GetLang(string InfoKey)
	{
		try
		{
			return AppLocalizationService.GetLang(InfoKey);
		}
		catch (Exception)
		{
			return InfoKey;
		}
	}
}
