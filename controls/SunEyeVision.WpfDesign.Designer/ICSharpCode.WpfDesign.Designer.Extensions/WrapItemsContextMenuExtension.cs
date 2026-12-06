using System.Windows.Controls;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
///
/// </summary>
public class WrapItemsContextMenuExtension : SelectionAdornerProvider
{
	private DesignPanel panel;

	private ContextMenu contextMenu;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		contextMenu = new WrapItemsContextMenu(ExtendedItem);
		panel = ExtendedItem.Context.Services.DesignPanel as DesignPanel;
		if (panel != null)
		{
			panel.AddContextMenu(contextMenu);
		}
	}

	protected override void OnRemove()
	{
		if (panel != null)
		{
			panel.RemoveContextMenu(contextMenu);
		}
		base.OnRemove();
	}
}
