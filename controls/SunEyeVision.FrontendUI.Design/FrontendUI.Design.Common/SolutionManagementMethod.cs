using System;
using System.IO;
using System.Windows;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.PcUi.App;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Utility;
using SunEyeVision.Controls.Interface;
using starshipxac.Shell;
using starshipxac.Windows.Shell.Dialogs;
using starshipxac.Windows.Shell.Dialogs.Controls;

namespace SunEyeVision.FrontendUI.Design.Common;

[ShowInDesignerAsDataSource("方案", false, "", 0, true)]
public class SolutionManagementMethod : SingletonBase<SolutionManagementMethod>
{
	private string tempStrPassWord;

	[ShowInDesignerAsDataSource("Save", false, "", 0, true)]
	public void SolutionSave()
	{
		if (!((ISevSolution)SevSolution.Instance).IsSaving && !((ISevSolution)SevSolution.Instance).IsLoading && !SevSolution.Instance.IsRunning && !SevSolution.Instance.ContinuousRunEnable)
		{
			if (FrontendWindowData.Instance.IsCanSaveSolution())
			{
				FrontendWindowData.Instance.SaveSolutionExcute();
			}
			else
			{
				SevSolution.Save();
			}
		}
	}

	[ShowInDesignerAsDataSource("Lang_SaveAs", false, "", 0, true)]
	public void SaveAsSolution(FrameworkElement element)
	{
		if (((ISevSolution)SevSolution.Instance).IsSaving || ((ISevSolution)SevSolution.Instance).IsLoading || SevSolution.Instance.IsRunning || SevSolution.Instance.ContinuousRunEnable)
		{
			return;
		}
		try
		{
			if (FrontendWindowData.Instance.IsCanSaveSolution())
			{
				FrontendWindowData.Instance.SaveAsSolution();
				return;
			}
			if (SevSolution.Instance.IsHasPassword)
			{
				Decryption decryption = new Decryption();
				decryption.SolutionPath = SevSolution.Instance.SolutionPath;
				if (decryption.ShowDialog() != true)
				{
					return;
				}
			}
			string text = ConfigurationHelper.INIGetStringValue("SaveSol");
			using FileSaveDialog fileSaveDialog = new FileSaveDialog
			{
				FileTypeFilters = new FileTypeFilterCollection
				{
					new FileTypeFilter(AppLocalizationService.GetLang("解决方案"), $".{AppFileExtension.Solution}")
				},
				DefaultFileExtension = $".{AppFileExtension.Solution}",
				RestoreDirectory = true
			};
			if (text != null && Directory.Exists(text))
			{
				fileSaveDialog.InitialFolder = new ShellFolder(ShellItem.FromParsingName(text));
			}
			FileDialogButton fileDialogButton = new FileDialogButton("encryptButton", AppLocalizationService.GetLang("加密选项"));
			fileDialogButton.Click += button_Click;
			fileSaveDialog.Controls.Add(fileDialogButton);
			Window parentWindow = FrontendWindowData.GetParentWindow(element);
			FileDialogResult fileDialogResult = ((parentWindow != null) ? fileSaveDialog.Show(parentWindow) : fileSaveDialog.Show());
			if (fileDialogResult == FileDialogResult.Ok)
			{
				string passWord = ((tempStrPassWord == null) ? "" : tempStrPassWord);
				bool flag = true;
				SevSolution.SaveAs(fileSaveDialog.ShellFile.Path, passWord);
				string directoryName = Path.GetDirectoryName(fileSaveDialog.ShellFile.Path);
				if (Directory.Exists(directoryName))
				{
					ConfigurationHelper.INISetStringValue("SaveSol", directoryName);
				}
				tempStrPassWord = "";
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void button_Click(object sender, EventArgs e)
	{
		Encryption encryption = new Encryption();
		bool? flag = encryption.ShowDialog();
		bool? flag2 = flag;
		bool flag3 = true;
		if (flag2 == true == flag3 && flag2.HasValue && !string.IsNullOrEmpty(encryption.AccessAdministatorCode))
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_Sure"), AppLocalizationService.GetLang("SubWindowPassword") + "：" + encryption.textCodeSet.Password + "\r\n" + AppLocalizationService.GetLang("Lang_Password"), MessageIcons.Warning);
			tempStrPassWord = encryption.AccessAdministatorCode;
		}
	}

	public void ExecuteOnce(string strModuleFullName)
	{
	}
}
