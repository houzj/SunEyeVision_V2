using System.Windows.Controls;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionServer(typeof(PrimarySelectionExtensionServer))]
[ExtensionFor(typeof(object))]
[Extension(Order = 10)]
public class DefaultCommandsContextMenuExtension : SelectionAdornerProvider
{
	private DesignPanel panel;

	private ContextMenu contextMenu;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		contextMenu = new DefaultCommandsContextMenu(ExtendedItem);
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
