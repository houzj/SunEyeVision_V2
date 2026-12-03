using System;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Controls;
using SunEyeVision.Controls.BaseInterface;

namespace SunEyeVision.UIHelper.Extern;

public class ShowMessage
{
	public static void ShowSevExceptionMessage(ISevException sevException)
	{
		ShowSevExceptionMessage(sevException, 0u);
	}

	public static void ShowSevExceptionMessage(ISevException sevException, uint autoTimes)
	{
		LogHelper.Error("(ShowVmExceptionMessage)" + AppLocalizationService.GetLang("errCode:") + " " + sevException.errorCode.ToString("X"));
		if (sevException.errorCode == 0)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang(sevException.Message), MessageIcons.Error);
		}
		else if (autoTimes != 0)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("errCode:") + " " + sevException.errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + " " + AppLocalizationService.GetLang(ErrorCodeInfo.GetErrorInfo(sevException.errorCode)), MessageIcons.Error, MessageButtons.NoButton, autoTimes);
		}
		else
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("errCode:") + " " + sevException.errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + " " + AppLocalizationService.GetLang(ErrorCodeInfo.GetErrorInfo(sevException.errorCode)), MessageIcons.Error);
		}
	}
}
