using System.Windows.Controls;
using FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer;
using ICSharpCode.WpfDesign.Extensions;

namespace FrontendUI.Design.Extensions;

[ExtensionServer(typeof(OnlyOneItemSelectedExtensionServer))]
[ExtensionFor(typeof(SubRoot))]
[Extension(Order = 19)]
public class SubRootRightClickContextMenuExtension : PrimarySelectionAdornerProvider
{
	private DesignPanel panel;

	private ContextMenu contextMenu;

	public override string ToString()
	{
		return "2";
	}

	protected override void OnInitialized()
	{
		((AdornerProvider)this).OnInitialized();
		IDesignPanel designPanel = ((DefaultExtension)this).ExtendedItem.Context.Services.DesignPanel;
		panel = (DesignPanel)(object)((designPanel is DesignPanel) ? designPanel : null);
		if (panel != null)
		{
			contextMenu = new SubRootRightContextMenu(((DefaultExtension)this).ExtendedItem);
			panel.AddContextMenu(contextMenu);
		}
	}

	protected override void OnRemove()
	{
		if (panel != null)
		{
			panel.RemoveContextMenu(contextMenu);
		}
		((AdornerProvider)this).OnRemove();
	}
}
