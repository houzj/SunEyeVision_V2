using System.Windows.Controls;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(Panel))]
[ExtensionFor(typeof(Border))]
[ExtensionFor(typeof(ContentControl))]
[ExtensionFor(typeof(Viewbox))]
public class PanelMove : PermanentAdornerProvider
{
	protected override void OnInitialized()
	{
		base.OnInitialized();
		AdornerPanel adornerPanel = new AdornerPanel();
		PanelMoveAdorner panelMoveAdorner = new PanelMoveAdorner(ExtendedItem);
		AdornerPanel.SetPlacement(panelMoveAdorner, AdornerPlacement.FillContent);
		adornerPanel.Children.Add(panelMoveAdorner);
		Adorners.Add(adornerPanel);
	}
}
