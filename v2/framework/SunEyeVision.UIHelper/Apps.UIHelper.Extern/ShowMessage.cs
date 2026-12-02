using System;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Controls;
using SunEyeVision.Controls.BaseInterface;

namespace SunEyeVision.UIHelper.Extern;

public class ShowMessage
{
	public static void ShowVmExceptionMessage(ISevException vmException)
	{
		ShowVmExceptionMessage(vmException, 0u);
	}

	public static void ShowVmExceptionMessage(ISevException vmException, uint autoTimes)
	{
		LogHelper.Error("(ShowVmExceptionMessage)" + AppLocalizationService.GetLang("errCode:") + " " + vmException.errorCode.ToString("X"));
		if (vmException.errorCode == 0)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang(vmException.Message), MessageIcons.Error);
		}
		else if (autoTimes != 0)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("errCode:") + " " + vmException.errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + " " + AppLocalizationService.GetLang(ErrorCodeInfo.GetErrorInfo(vmException.errorCode)), MessageIcons.Error, MessageButtons.NoButton, autoTimes);
		}
		else
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("errCode:") + " " + vmException.errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + " " + AppLocalizationService.GetLang(ErrorCodeInfo.GetErrorInfo(vmException.errorCode)), MessageIcons.Error);
		}
	}
}
