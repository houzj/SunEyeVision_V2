using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;
using ICSharpCode.WpfDesign.Interfaces;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// RightClickContextMenu
/// </summary>
public partial class RightClickContextMenu : ContextMenu, IComponentConnector
{
	private DesignItem designItem;

	public RightClickContextMenu(DesignItem designItem)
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

	private void Click_BringToFront(object sender, RoutedEventArgs e)
	{
		if (designItem.ParentProperty != null && designItem.ParentProperty.IsCollection)
		{
			IObservableList<DesignItem> collectionElements = designItem.ParentProperty.CollectionElements;
			collectionElements.Remove(designItem);
			collectionElements.Add(designItem);
		}
	}

	private void Click_SendToBack(object sender, RoutedEventArgs e)
	{
		if (designItem.ParentProperty != null && designItem.ParentProperty.IsCollection)
		{
			IObservableList<DesignItem> collectionElements = designItem.ParentProperty.CollectionElements;
			collectionElements.Remove(designItem);
			collectionElements.Insert(0, designItem);
		}
	}

	private void Click_Backward(object sender, RoutedEventArgs e)
	{
		if (designItem.ParentProperty != null && designItem.ParentProperty.IsCollection)
		{
			IObservableList<DesignItem> collectionElements = designItem.ParentProperty.CollectionElements;
			int num = collectionElements.IndexOf(designItem);
			collectionElements.RemoveAt(num);
			collectionElements.Insert((--num >= 0) ? num : 0, designItem);
		}
	}

	private void Click_Forward(object sender, RoutedEventArgs e)
	{
		if (designItem.ParentProperty != null && designItem.ParentProperty.IsCollection)
		{
			IObservableList<DesignItem> collectionElements = designItem.ParentProperty.CollectionElements;
			int num = collectionElements.IndexOf(designItem);
			collectionElements.RemoveAt(num);
			int count = collectionElements.Count;
			collectionElements.Insert((++num > count) ? count : num, designItem);
		}
	}
}
