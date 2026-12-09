using System.Windows.Controls;
using System.Windows.Markup;
using Apps.Localization;

namespace FrontendUI.Design.Guide;

public partial class LayoutSetting : UserControl, IComponentConnector
{
	private const string LANG_EN = "English";

	public bool IsEnglish => AppLocalizationService.GetLang("Language") == "English";

	public LayoutSetting()
	{
		InitializeComponent();
	}
}
