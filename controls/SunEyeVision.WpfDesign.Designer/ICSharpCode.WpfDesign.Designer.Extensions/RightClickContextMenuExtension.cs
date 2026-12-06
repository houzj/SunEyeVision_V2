using System.Windows;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
///
/// </summary>
[ExtensionServer(typeof(OnlyOneItemSelectedExtensionServer))]
[ExtensionFor(typeof(UIElement))]
[Extension(Order = 20)]
public sealed class RightClickContextMenuExtension : PrimarySelectionAdornerProvider
{
	private DesignPanel panel;

	private ContextMenu contextMenu;

	public override string ToString()
	{
		return "1";
	}

	protected override void OnInitialized()
	{
		base.OnInitialized();
		contextMenu = new RightClickContextMenu(ExtendedItem);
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
