using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// WrapItemsContextMenu
/// </summary>
public partial class WrapItemsContextMenu : ContextMenu, IComponentConnector
{
	private DesignItem designItem;

	public WrapItemsContextMenu(DesignItem designItem)
	{
		this.designItem = designItem;
		SpecialInitializeComponent();
	}

	/// <summary>
	/// Fixes InitializeComponent with multiple Versions of same Assembly loaded
	/// </summary>
	public void SpecialInitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri(VersionedAssemblyResourceDictionary.GetXamlNameForType(GetType()), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
		InitializeComponent();
	}

	private void Click_WrapInCanvas(object sender, RoutedEventArgs e)
	{
		ModelTools.WrapItemsNewContainer(designItem.Services.Selection.SelectedItems, typeof(Canvas));
	}

	private void Click_WrapInGrid(object sender, RoutedEventArgs e)
	{
		ModelTools.WrapItemsNewContainer(designItem.Services.Selection.SelectedItems, typeof(Grid));
	}
}
