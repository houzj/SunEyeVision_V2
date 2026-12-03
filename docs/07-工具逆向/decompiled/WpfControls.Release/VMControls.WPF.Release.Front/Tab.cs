using System.Windows;
using System.Windows.Controls;
using FrontendUI.Design.Controls;

namespace VMControls.WPF.Release.Front;

[TemplatePart(Name = "PART_ItemsHolder", Type = typeof(Panel))]
public class Tab : FrontendUI.Design.Controls.Tab
{
	static Tab()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(Tab));
	}
}
