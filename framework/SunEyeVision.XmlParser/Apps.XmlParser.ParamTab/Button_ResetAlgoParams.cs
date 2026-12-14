using System;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class Button_ResetAlgoParams : NameValueItem
{
	private Mvvm.Commands.DelegateCommand _clickCommand;

	public ICommand ClickCommand
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_0024: Expected Obj, but got Unknown
			Mvvm.Commands.DelegateCommand val = _clickCommand;
			if (val == null)
			{
				Mvvm.Commands.DelegateCommand val2 = new Mvvm.Commands.DelegateCommand((Action)ClickCommandCmdExecute);
				Mvvm.Commands.DelegateCommand val3 = val2;
				_clickCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	private void ClickCommandCmdExecute()
	{
		if (!(GetTopBaseNode() is AlgorithmTabRoot { Owner: SevModule owner } algorithmTabRoot))
		{
			return;
		}
		if (IsUnSupportedAlgoResetModule(owner.StrModuleName))
		{
			string strMsg = AppLocalizationService.GetLang("Lang_UnSupportAlgoParamReset") + "!";
			SevMessageBox.Show(strMsg, MessageButtons.Normal, MessageIcons.Error);
		}
		else if (SevMessageBox.Show(AppLocalizationService.GetLang("Lang_Sure"), AppLocalizationService.GetLang("Lang_ResetAlgoParamTips") + "?", MessageButtons.YesOrNo, MessageIcons.Question) == DialogResult.Yes)
		{
			try
			{
				algorithmTabRoot.ResetRunParamBind();
				owner.ResetParam();
			}
			catch (Exception ex)
			{
				string lang = AppLocalizationService.GetLang(ex.Message);
				SevMessageBox.Show(lang, MessageIcons.Error);
				LogHelper.objLog.Error(lang);
				return;
			}
			NameValueItem._IsResetAlgoParamsing = true;
			algorithmTabRoot.GetItemsValueUnit();
			NameValueItem._IsResetAlgoParamsing = false;
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ResetAlgoParamSuccess"), MessageButtons.Normal, MessageIcons.Ok);
		}
	}

	internal bool IsUnSupportedAlgoResetModule(string strModuleName)
	{
		if (strModuleName == "IMVSEdgeInspGroupModu" || strModuleName == "IMVSEdgePairInspGroupModu" || strModuleName == "IMVSImageCombineProcessModu")
		{
			return true;
		}
		return false;
	}
}
