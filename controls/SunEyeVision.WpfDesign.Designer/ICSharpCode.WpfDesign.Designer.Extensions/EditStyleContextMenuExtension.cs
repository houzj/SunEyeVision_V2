using System.Windows.Controls;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

public class EditStyleContextMenuExtension : PrimarySelectionAdornerProvider
{
	private DesignPanel panel;

	private ContextMenu contextMenu;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		contextMenu = new EditStyleContextMenu(ExtendedItem);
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
