using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Localization;

namespace SunEyeVision.FrontendUI.Design.Guide;

public partial class SolutionTemplate : UserControl, INotifyPropertyChanged, IComponentConnector
{
	private const string LANG_EN = "English";

	public bool IsEnglish => AppLocalizationService.GetLang("Language") == "English";

	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}

	public SolutionTemplate()
	{
		InitializeComponent();
	}
}
