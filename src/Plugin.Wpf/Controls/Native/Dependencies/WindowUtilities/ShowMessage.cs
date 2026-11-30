using System;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.ErrorCodes;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern;

public class ShowMessage
{
	public static void ShowVmExceptionMessage(IVMException vmException)
	{
		ShowVmExceptionMessage(vmException, 0u);
	}

	public static void ShowVmExceptionMessage(IVMException vmException, uint autoTimes)
	{
		LogHelper.Error("(ShowVmExceptionMessage)" + AppLocalizationService.GetLang("errCode:") + " " + vmException.errorCode.ToString("X"));
		if (vmException.errorCode == 0)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang(vmException.Message), MessageIcons.Error);
		}
		else if (autoTimes != 0)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("errCode:") + " " + vmException.errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + " " + AppLocalizationService.GetLang(ErrorCodeInfo.GetErrorInfo(vmException.errorCode)), MessageIcons.Error, MessageButtons.NoButton, autoTimes);
		}
		else
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("errCode:") + " " + vmException.errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + " " + AppLocalizationService.GetLang(ErrorCodeInfo.GetErrorInfo(vmException.errorCode)), MessageIcons.Error);
		}
	}
}
