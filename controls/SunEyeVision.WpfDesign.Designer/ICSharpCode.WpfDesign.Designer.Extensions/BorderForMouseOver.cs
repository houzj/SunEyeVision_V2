using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(FrameworkElement))]
[ExtensionServer(typeof(MouseOverExtensionServer))]
public class BorderForMouseOver : AdornerProvider
{
	private readonly AdornerPanel adornerPanel;

	public BorderForMouseOver()
	{
		adornerPanel = new AdornerPanel
		{
			Order = AdornerOrder.Background
		};
		Adorners.Add(adornerPanel);
		Border border = new Border
		{
			BorderThickness = new Thickness(2.0),
			BorderBrush = Brushes.DodgerBlue,
			Margin = new Thickness(-2.0)
		};
		AdornerPanel.SetPlacement(border, AdornerPlacement.FillContent);
		adornerPanel.Children.Add(border);
	}
}
