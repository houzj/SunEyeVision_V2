using System;
using SunEyeVision.Localization;

namespace SunEyeVision.GlobalScriptUI;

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
