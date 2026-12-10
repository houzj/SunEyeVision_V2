using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Localization;

namespace SunEyeVision.FrontendUI.Design.Guide;

public partial class LayoutSegment : UserControl, IComponentConnector
{
	private const string LANG_EN = "English";

	public bool IsEnglish => AppLocalizationService.GetLang("Language") == "English";

	public LayoutSegment()
	{
		InitializeComponent();
	}
}
