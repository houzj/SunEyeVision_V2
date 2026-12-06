using System;
using System.Drawing;
using System.Windows;
using System.Windows.Data;
using SunEyeVision.Localization;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.PropertyGrid.Tools.Converter;

namespace SunEyeVision.PropertyGrid.Controls;

public class FontPropertyEditor : CustomEditorBase
{
	private FontStyleEditorUsercontrol _win;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.DropDown;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		_win = new FontStyleEditorUsercontrol
		{
			Height = 100.0,
			Width = 200.0
		};
		if (propertyItem == null)
		{
			return _win;
		}
		Font font = propertyItem?.Value as Font;
		FontStyleModel fontStyleModel = new FontStyleModel();
		if (font != null)
		{
			fontStyleModel.FontSize = font.Size.ToString();
			fontStyleModel.FontFamily = font.FontFamily;
			fontStyleModel.FontStyle = AppLocalizationService.GetLang($"Lang_{font.Style.ToString()}");
		}
		_win.DataContext = fontStyleModel;
		return _win;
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

	public override object GetResult()
	{
		if (!(_win.DataContext is FontStyleModel fontStyleModel))
		{
			return null;
		}
		return new Font(fontStyleModel.FontFamily, float.Parse(fontStyleModel.FontSize), (System.Drawing.FontStyle)Enum.Parse(typeof(System.Drawing.FontStyle), GetEnText(fontStyleModel.FontStyle)));
	}

	public override IValueConverter GetShowValueConverter()
	{
		return new FontShowValueConverter();
	}
}
