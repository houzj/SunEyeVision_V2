using SunEyeVision.Localization;
using SunEyeVision.Utility;

namespace SunEyeVision.Controls.Utility;

public static class HelpDocumentUtil
{
	public static void OpenHelpDocument(string toolItemInfoPath)
	{
		if (!string.IsNullOrEmpty(toolItemInfoPath))
		{
			string language = ((AppLocalizationService.GetLangType() == "zh-cn") ? "CH" : "EN");
			switch (BrowserUtil.OpenModuleHelpUrl(toolItemInfoPath, language))
			{
			case 0:
				return;
			case 1:
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_本机无法打开网页"));
				return;
			}
		}
		SevMessageBox.Show(AppLocalizationService.GetLang("Lang_模块帮助文档的地址不存在"));
	}
}
