using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.Localization;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.View;

public partial class DesignerLayoutTemplateWin : BaseWindow, IComponentConnector
{
	private Regex generalCharacter_RegexString;

	private const int MaxLength = 20;

	private FrontendEdit _fw;

	public DesignerLayoutTemplateWin()
	{
		InitializeComponent();
		generalCharacter_RegexString = new Regex("^[一-龥A-Za-z0-9]+$");
	}

	public DesignerLayoutTemplateWin(FrontendEdit frontedWin)
		: this()
	{
		_fw = frontedWin;
	}

	private void BtnOk_Click(object sender, RoutedEventArgs e)
	{
		tbErrorTips.Text = string.Empty;
		string strErrorInfo = string.Empty;
		bool flag = true;
		string text = tbTemplateName.Text.Trim();
		string text2 = tbCreatorName.Text.Trim();
		string text3 = tbUsageScenarios.Text.Trim();
		string text4 = tbDescription.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			strErrorInfo = SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Err") + ":" + SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Name") + SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_PmNameEmpty");
			flag = false;
			tbErrorTips.Text = strErrorInfo;
			return;
		}
		if (!generalCharacter_RegexString.IsMatch(text))
		{
			strErrorInfo = string.Format("{0}:{1}{2}", SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Err"), SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Name"), SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("格式错误"));
			flag = false;
			tbErrorTips.Text = strErrorInfo;
			return;
		}
		if (text.Length > 20)
		{
			strErrorInfo = string.Format("{0}:{1}{2} [{3}]", SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Err"), SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Name"), SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"), 20);
			flag = false;
			tbErrorTips.Text = strErrorInfo;
			return;
		}
		if (text2.Length > 20)
		{
			strErrorInfo = string.Format("{0}:{1}{2} [{3}]", SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Err"), SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_CreatedBy"), SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"), 20);
			flag = false;
			tbErrorTips.Text = strErrorInfo;
			return;
		}
		if (text3.Length > 256)
		{
			strErrorInfo = string.Format("{0}:{1}{2} [{3}]", SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Err"), SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_UsageScenarios"), SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"), 256);
			flag = false;
			tbErrorTips.Text = strErrorInfo;
			return;
		}
		if (text4.Length > 256)
		{
			strErrorInfo = string.Format("{0}:{1}{2} [{3}]", SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Err"), SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Description"), SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"), 256);
			flag = false;
			tbErrorTips.Text = strErrorInfo;
			return;
		}
		bool flag2 = false;
		foreach (DesignTemplateData templateNoDesignData in DesignTemplateHelper.Instance.TemplateNoDesignDataList)
		{
			if (templateNoDesignData.TemplateName.Equals(text))
			{
				flag2 = true;
			}
		}
		if (flag2)
		{
			strErrorInfo = AppLocalizationService.GetLang("Lang_NameRepeat");
			tbErrorTips.Text = strErrorInfo;
			return;
		}
		string text5 = _fw?.GetNoBindingInfoRootStr();
		if (string.IsNullOrEmpty(text5))
		{
			strErrorInfo = AppLocalizationService.GetLang("数据无效");
			tbErrorTips.Text = strErrorInfo;
			return;
		}
		DesignTemplateData designTemplateData = new DesignTemplateData
		{
			ID = DesignTemplateHelper.Instance.GetNextNewItemID(),
			TemplateName = text,
			CreatedBy = text2,
			UsageScenarios = text3,
			Description = text4,
			CreationTime = DateTime.Now.ToString("G")
		};
		if (!SaveDesign(text5, designTemplateData, ref strErrorInfo))
		{
			tbErrorTips.Foreground = Brushes.Red;
			tbErrorTips.Text = strErrorInfo;
		}
		else
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_SaveSuccess"), MessageIcons.Ok, MessageButtons.NoButton, 1000u);
			DialogResult = true;
		}
	}

	private bool SaveDesign(string strDeign, DesignTemplateData designTemplateData, ref string strErrorInfo)
	{
		strErrorInfo = "";
		if (string.IsNullOrEmpty(strDeign))
		{
			strErrorInfo = AppLocalizationService.GetLang("数据无效");
			return false;
		}
		string templateName = designTemplateData.TemplateName;
		string saveFolder = DesignTemplateHelper.SaveFolder;
		if (!Directory.Exists(saveFolder))
		{
			Directory.CreateDirectory(saveFolder);
		}
		string text = saveFolder.TrimEnd('\\') + "\\" + templateName + ".vmd";
		if (text.Length > 260)
		{
			strErrorInfo = AppLocalizationService.GetLang("Lang_FilePathLenErr");
			return false;
		}
		if (File.Exists(text) && SevMessageBox.Show(AppLocalizationService.GetLang("Lang_PathExists"), MessageButtons.YesOrNo) == SunEyeVision.Controls.DialogResult.No)
		{
			return false;
		}
		DesignTemplateHelper.Instance.SaveLayoutInofToFile(strDeign, text);
		string text2 = templateName + ".png";
		FrontendWindow frontendWindow = (FrontendWindow)XamlReader.Parse(strDeign);
		if (frontendWindow != null)
		{
			designTemplateData.TemplateWidth = frontendWindow.Width;
			designTemplateData.TemplateHeight = frontendWindow.Height;
			designTemplateData.TemplateImagePath = text2;
			text2 = saveFolder.TrimEnd('\\') + "\\" + text2;
			SaveHiddenWindowToImage(frontendWindow, text2);
		}
		string path = saveFolder.TrimEnd('\\') + "\\" + templateName + ".xml";
		designTemplateData.Serialization(path);
		DesignTemplateHelper.Instance.UpateTemplateWithNoDesignData();
		return true;
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}

	private void SaveHiddenWindowToImage(Window hiddenWindow, string filePath)
	{
		hiddenWindow.ContentRendered += (object sender, EventArgs e) =>
		{
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)hiddenWindow.ActualWidth, (int)hiddenWindow.ActualHeight, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(hiddenWindow);
			BitmapEncoder bitmapEncoder = new PngBitmapEncoder
			{
				Frames = { BitmapFrame.Create(renderTargetBitmap) }
			};
			using (FileStream stream = new FileStream(filePath, FileMode.Create))
			{
				bitmapEncoder.Save(stream);
			}
			hiddenWindow.Close();
			hiddenWindow = null;
			GC.Collect();
		};
		hiddenWindow.Show();
		hiddenWindow.WindowState = WindowState.Minimized;
	}

	private void SaveWindowToImage2(Window window, string filePath)
	{
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(window);
		BitmapEncoder bitmapEncoder = new PngBitmapEncoder();
		bitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using FileStream stream = new FileStream(filePath, FileMode.Create);
		bitmapEncoder.Save(stream);
	}

	private void SaveWindowToImage(Window hiddenWindow, string filePath)
	{
		hiddenWindow.UpdateLayout();
		double width = hiddenWindow.Width;
		double height = hiddenWindow.Height;
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)width, (int)height, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(hiddenWindow);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using (FileStream stream = File.Create(filePath))
		{
			pngBitmapEncoder.Save(stream);
		}
		pngBitmapEncoder.Frames.Clear();
	}
}
