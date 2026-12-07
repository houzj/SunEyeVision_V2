using System.Collections.ObjectModel;
using System.Drawing;
using SunEyeVision.Localization;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public class FontStyleModel : ViewModelBase
{
	public FontFamily FontFamily
	{
		get
		{
			return GetValue(() => FontFamily);
		}
		set
		{
			SetValue(() => FontFamily, value);
		}
	}

	public string FontSize
	{
		get
		{
			return GetValue(() => FontSize);
		}
		set
		{
			SetValue(() => FontSize, value);
		}
	}

	public string FontStyle
	{
		get
		{
			return GetValue(() => FontStyle);
		}
		set
		{
			SetValue(() => FontStyle, value);
		}
	}

	public ObservableCollection<string> FontStyles
	{
		get
		{
			return GetValue(() => FontStyles);
		}
		set
		{
			SetValue(() => FontStyles, value);
		}
	}

	public FontStyleModel()
	{
		FontStyles = new ObservableCollection<string>();
		FontStyles.Add(AppLocalizationService.GetLang("Lang_Regular"));
		FontStyles.Add(AppLocalizationService.GetLang("Lang_Bold"));
		FontStyles.Add(AppLocalizationService.GetLang("Lang_Italic"));
	}
}
