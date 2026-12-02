using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.ErrorCode;

public class ErrorCodeInfo
{
	private static Dictionary<uint, string> ErrorInfo { get; set; }

	private static string FilePath { get; set; }

	private static string LangSet { get; set; }

	static ErrorCodeInfo()
	{
		if (CurrentPathHelper.Instance.IsSDKMode)
		{
			FilePath = $"{CurrentPathHelper.Instance.GetCurrentPath()}/ErrorCode/";
		}
		else
		{
			FilePath = $"{AppDomain.CurrentDomain.BaseDirectory}/ErrorCode/";
		}
	}

	private static bool LoadErrorCode()
	{
		try
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(((ResourceDictionary)(object)LocalizationResourceDictionary.Instance).Source.AbsoluteUri);
			if (LangSet != fileNameWithoutExtension)
			{
				string uriString = $"{FilePath}{fileNameWithoutExtension}.xaml";
				ResourceDictionary resourceDictionary = new ResourceDictionary
				{
					Source = new Uri(uriString, UriKind.RelativeOrAbsolute)
				};
				ErrorInfo = new Dictionary<uint, string>();
				foreach (DictionaryEntry item in resourceDictionary)
				{
					// 原厂文案表的 key 形如 0xE0000001，Convert.ToUInt32(...,16) 不接受 0x 前缀，
					// 不剥离会导致整张表加载失败、所有错误码只显示兜底话术。
					string key = item.Key.ToString();
					if (key.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
					{
						key = key.Substring(2);
					}
					ErrorInfo.Add(Convert.ToUInt32(key, 16), item.Value.ToString());
				}
				LangSet = fileNameWithoutExtension;
			}
			return true;
		}
		catch (Exception ex)
		{
			LogHelper.Error($"{ex.Message},{ex.StackTrace?.ToString()}");
			return false;
		}
	}

	public static string GetErrorInfo(int nErrorCode)
	{
		if (LoadErrorCode())
		{
			if (ErrorInfo.ContainsKey((uint)nErrorCode))
			{
				return ErrorInfo[(uint)nErrorCode];
			}
			return AppLocalizationService.GetLang("未知错误信息") + $"({nErrorCode:X000})";
		}
		return AppLocalizationService.GetLang("Lang_ErrorCodeInfoMessage");
	}

	public static string GetErrorInfo(uint nErrorCode)
	{
		if (LoadErrorCode())
		{
			if (ErrorInfo.ContainsKey(nErrorCode))
			{
				return ErrorInfo[nErrorCode];
			}
			return AppLocalizationService.GetLang("未知错误信息") + $"({nErrorCode:X000})";
		}
		return AppLocalizationService.GetLang("Lang_ErrorCodeInfoMessage");
	}
}
