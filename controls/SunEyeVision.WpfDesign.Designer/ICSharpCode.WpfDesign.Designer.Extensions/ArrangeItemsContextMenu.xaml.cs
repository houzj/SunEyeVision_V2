using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// ArrangeItemsContextMenu
/// </summary>
public partial class ArrangeItemsContextMenu : ContextMenu, IComponentConnector
{
	private DesignItem designItem;

	public override string ToString()
	{
		return "2";
	}

	public ArrangeItemsContextMenu(DesignItem designItem)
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

	private void Click_ArrangeLeft(object sender, RoutedEventArgs e)
	{
		ModelTools.ArrangeItems(designItem.Services.Selection.SelectedItems, ArrangeDirection.Left);
	}

	private void Click_ArrangeHorizontalCentered(object sender, RoutedEventArgs e)
	{
		ModelTools.ArrangeItems(designItem.Services.Selection.SelectedItems, ArrangeDirection.HorizontalMiddle);
	}

	private void Click_ArrangeRight(object sender, RoutedEventArgs e)
	{
		ModelTools.ArrangeItems(designItem.Services.Selection.SelectedItems, ArrangeDirection.Right);
	}

	private void Click_ArrangeTop(object sender, RoutedEventArgs e)
	{
		ModelTools.ArrangeItems(designItem.Services.Selection.SelectedItems, ArrangeDirection.Top);
	}

	private void Click_ArrangeVerticalCentered(object sender, RoutedEventArgs e)
	{
		ModelTools.ArrangeItems(designItem.Services.Selection.SelectedItems, ArrangeDirection.VerticalMiddle);
	}

	private void Click_ArrangeBottom(object sender, RoutedEventArgs e)
	{
		ModelTools.ArrangeItems(designItem.Services.Selection.SelectedItems, ArrangeDirection.Bottom);
	}

	private void Click_HorizSpaceMakeEqual(object sender, RoutedEventArgs e)
	{
		ModelTools.ArrangeItems(designItem.Services.Selection.SelectedItems, ArrangeDirection.HorizSpaceMakeEqual);
	}

	private void Click_VertSpaceMakeEqual(object sender, RoutedEventArgs e)
	{
		ModelTools.ArrangeItems(designItem.Services.Selection.SelectedItems, ArrangeDirection.VertSpaceMakeEqual);
	}
}
