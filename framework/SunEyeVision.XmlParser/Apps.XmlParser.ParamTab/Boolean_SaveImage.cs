using System;
using System.Windows.Input;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlParser.ParamTab;

public class Boolean_SaveImage : Boolean
{
	private Mvvm.Commands.DelegateCommand _ClickCommand = null;

	public ICommand ClickCommand
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			return (_ClickCommand != null) ? ((ICommand)_ClickCommand) : ((ICommand)new Mvvm.Commands.DelegateCommand((Action)ClickCommandExecute));
		}
	}

	private void ClickCommandExecute()
	{
		SevModule vmModule = GetSevModule();
		if (vmModule != null)
		{
			try
			{
				string strValue = string.Empty;
				ServerSDKManager.serverSDKManager.mModuleManager.GetParamValue(vmModule.ID, "TestFtp", ref strValue, bThrowException: true);
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ConnectSuccess"), MessageIcons.Ok);
				return;
			}
			catch (SevCoreException ex)
			{
				string strMsg = AppLocalizationService.GetLang("Lang_ConnectFailed") + Environment.NewLine + "(" + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode) + ")";
				SevMessageBox.Show(strMsg, MessageIcons.Error);
				return;
			}
		}
		SevMessageBox.Show(AppLocalizationService.GetLang("模块不存在"), MessageIcons.Error);
	}
}
