using System;
using SunEyeVision.Localization;
using SunEyeVision.Controls;

namespace SunEyeVision.XmlParser.ParamTab;

public class OpenFileForDataShellDialog : OpenFileDialog
{
	public override string FilterName => AppLocalizationService.GetLang("Lang_ModelScriptFilter");

	protected override void ValueChangedCmdExecute()
	{
		if (CurValueA == null)
		{
			return;
		}
		try
		{
			if (SetParamUnit() != 0)
			{
				SevMessageBox.Show("Lang_FileNameSetFail", "Lang_ModuErrtoDataSet", MessageIcons.Error, isTranslate: true);
				return;
			}
			bool flag = true;
			AlgorithmTabRoot algorithmTabRoot = GetTopBaseNode() as AlgorithmTabRoot;
			object obj = null;
			if (algorithmTabRoot != null)
			{
				foreach (Tab tab in algorithmTabRoot.Tabs)
				{
					IBottomCommand bottomCommand = tab.FindBaseNodeByName("txtOutputParams") as IBottomCommand;
					obj = tab.FindBaseNodeByName("shellOutputParams");
					if (bottomCommand != null)
					{
						flag = (bool)bottomCommand.ExecuteFunction(true);
					}
				}
			}
			if (flag)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_SetSuc"), MessageIcons.Ok);
			}
			PreExecuteRun();
		}
		catch (Exception ex)
		{
			string[] strArrMsg = new string[3]
			{
				AppLocalizationService.GetLang("Lang_SysErr"),
				":",
				ex.Message
			};
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_FileOpenFail"), strArrMsg, MessageIcons.Error);
		}
	}
}
