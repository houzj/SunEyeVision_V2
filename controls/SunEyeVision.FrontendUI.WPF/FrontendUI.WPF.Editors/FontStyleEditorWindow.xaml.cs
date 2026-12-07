using System;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public partial class FontStyleEditorWindow : BaseWindow, IComponentConnector
{
	public Font fontInstance;

	private FontStyleModel model;

	public FontStyleEditorWindow()
	{
		InitializeComponent();
	}

	public FontStyleEditorWindow(Font fontInstance)
	{
		InitializeComponent();
		this.fontInstance = fontInstance;
		model = new FontStyleModel();
		model.FontSize = fontInstance.Size.ToString();
		model.FontFamily = fontInstance.FontFamily;
		model.FontStyle = AppLocalizationService.GetLang($"Lang_{fontInstance.Style.ToString()}");
		DataContext = model;
	}

	private void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		FloatRule floatRule = new FloatRule();
		ValidationResult validationResult = floatRule.Validate(cmbFontSize.Text, null);
		if (validationResult.IsValid)
		{
			fontInstance = new Font(model.FontFamily, float.Parse(model.FontSize), (System.Drawing.FontStyle)Enum.Parse(typeof(System.Drawing.FontStyle), GetEnText(model.FontStyle)));
			DialogResult = true;
			Close();
		}
	}

	private string GetEnText(string text)
	{
		string lang = AppLocalizationService.GetLang("Lang_Regular");
		string lang2 = AppLocalizationService.GetLang("Lang_Bold");
		string lang3 = AppLocalizationService.GetLang("Lang_Italic");
		string result;
		if (text == lang3)
		{
			result = "Italic";
		}
		else
		{
			result = ((text == lang2) ? "Bold" : "Regular");
		}
		return result;
	}
}
