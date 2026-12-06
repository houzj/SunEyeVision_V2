using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using SunEyeVision.Localization;

namespace SunEyeVision.PropertyGrid.Controls;

public class FontStyleModel : INotifyPropertyChanged
{
	private FontFamily _fontFamily;

	private string _strFontSize;

	private string _strFontStyle;

	private ObservableCollection<string> _fontStyles;

	public FontFamily FontFamily
	{
		get
		{
			return _fontFamily;
		}
		set
		{
			_fontFamily = value;
			OnPropertyChanged("FontFamily");
		}
	}

	public string FontSize
	{
		get
		{
			return _strFontSize;
		}
		set
		{
			_strFontSize = value;
			OnPropertyChanged("FontSize");
		}
	}

	public string FontStyle
	{
		get
		{
			return _strFontStyle;
		}
		set
		{
			_strFontStyle = value;
			OnPropertyChanged("FontStyle");
		}
	}

	public ObservableCollection<string> FontStyles
	{
		get
		{
			return _fontStyles;
		}
		set
		{
			_fontStyles = value;
			OnPropertyChanged("FontStyles");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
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
