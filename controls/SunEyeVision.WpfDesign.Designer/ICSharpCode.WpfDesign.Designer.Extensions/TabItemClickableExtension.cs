using System.Windows;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Makes TabItems clickable.
/// </summary>
[ExtensionFor(typeof(FrameworkElement))]
[ExtensionServer(typeof(PrimarySelectionExtensionServer))]
public sealed class TabItemClickableExtension : DefaultExtension
{
	/// <summary />
	protected override void OnInitialized()
	{
		for (DesignItem designItem = ExtendedItem; designItem != null; designItem = designItem.Parent)
		{
			if (designItem.Component is TabItem)
			{
				TabItem tabItem = (TabItem)designItem.Component;
				if (tabItem.Parent is TabControl tabControl)
				{
					tabControl.SelectedItem = tabItem;
				}
			}
		}
	}
}
