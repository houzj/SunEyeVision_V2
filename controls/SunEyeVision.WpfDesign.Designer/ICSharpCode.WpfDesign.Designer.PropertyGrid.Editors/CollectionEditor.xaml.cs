using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.OutlineView;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors;

/// <summary>
/// CollectionEditor
/// </summary>
public partial class CollectionEditor : Window, IComponentConnector
{
	private static readonly Dictionary<Type, Type> TypeMappings;

	private DesignItem _item;

	private Type _type;

	private IComponentService _componentService;

	static CollectionEditor()
	{
		TypeMappings = new Dictionary<Type, Type>();
		TypeMappings.Add(typeof(Menu), typeof(MenuItem));
		TypeMappings.Add(typeof(ListBox), typeof(ListBoxItem));
		TypeMappings.Add(typeof(ListView), typeof(ListViewItem));
		TypeMappings.Add(typeof(ComboBox), typeof(ComboBoxItem));
		TypeMappings.Add(typeof(TreeView), typeof(TreeViewItem));
		TypeMappings.Add(typeof(TabControl), typeof(TabItem));
	}

	public CollectionEditor()
	{
		SpecialInitializeComponent();
		Owner = Application.Current.MainWindow;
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

	public void LoadItemsCollection(DesignItem item)
	{
		_item = item;
		_componentService = item.Services.Component;
		item.Services.Selection.SelectionChanged += delegate
		{
			PropertyGridView.SelectedItems = item.Services.Selection.SelectedItems;
		};
		if (item.View is ItemsControl itemsControl)
		{
			TypeMappings.TryGetValue(itemsControl.GetType(), out _type);
			if (_type != null)
			{
				IOutlineNode root = OutlineNode.Create(item);
				Outline.Root = root;
				PropertyGridView.PropertyGrid.SelectedItems = item.Services.Selection.SelectedItems;
				return;
			}
			PropertyGridView.IsEnabled = false;
			Outline.IsEnabled = false;
			AddItem.IsEnabled = false;
			RemoveItem.IsEnabled = false;
			MoveUpItem.IsEnabled = false;
			MoveDownItem.IsEnabled = false;
		}
	}

	private void OnAddItemClicked(object sender, RoutedEventArgs e)
	{
		DesignItem designItem = _componentService.RegisterComponentForDesigner(Activator.CreateInstance(_type));
		DesignItem primarySelection = _item.Services.Selection.PrimarySelection;
		if (primarySelection.ContentProperty.IsCollection)
		{
			primarySelection.ContentProperty.CollectionElements.Add(designItem);
		}
		else
		{
			primarySelection.ContentProperty.SetValue(designItem);
		}
		_item.Services.Selection.SetSelectedComponents(new DesignItem[1] { designItem });
	}

	private void OnRemoveItemClicked(object sender, RoutedEventArgs e)
	{
		DesignItem primarySelection = _item.Services.Selection.PrimarySelection;
		DesignItem parent = primarySelection.Parent;
		if (parent != null && primarySelection != _item)
		{
			if (parent.ContentProperty.IsCollection)
			{
				parent.ContentProperty.CollectionElements.Remove(primarySelection);
			}
			else
			{
				parent.ContentProperty.SetValue(null);
			}
			_item.Services.Selection.SetSelectedComponents(new DesignItem[1] { parent });
		}
	}

	private void OnMoveItemUpClicked(object sender, RoutedEventArgs e)
	{
		DesignItem primarySelection = _item.Services.Selection.PrimarySelection;
		DesignItem parent = primarySelection.Parent;
		if (parent != null && parent.ContentProperty.IsCollection && parent.ContentProperty.CollectionElements.Count != 1 && parent.ContentProperty.CollectionElements.IndexOf(primarySelection) != 0)
		{
			int num = parent.ContentProperty.CollectionElements.IndexOf(primarySelection) - 1;
			DesignItem item = parent.ContentProperty.CollectionElements[num];
			parent.ContentProperty.CollectionElements.RemoveAt(num);
			if (num + 1 < parent.ContentProperty.CollectionElements.Count + 1)
			{
				parent.ContentProperty.CollectionElements.Insert(num + 1, item);
			}
		}
	}

	private void OnMoveItemDownClicked(object sender, RoutedEventArgs e)
	{
		DesignItem primarySelection = _item.Services.Selection.PrimarySelection;
		DesignItem parent = primarySelection.Parent;
		if (parent == null || !parent.ContentProperty.IsCollection)
		{
			return;
		}
		int count = parent.ContentProperty.CollectionElements.Count;
		if (count == 1 || parent.ContentProperty.CollectionElements.IndexOf(primarySelection) == count)
		{
			return;
		}
		int num = parent.ContentProperty.CollectionElements.IndexOf(primarySelection) + 1;
		if (num < count)
		{
			DesignItem item = parent.ContentProperty.CollectionElements[num];
			parent.ContentProperty.CollectionElements.RemoveAt(num);
			if (num > 0)
			{
				parent.ContentProperty.CollectionElements.Insert(num - 1, item);
			}
		}
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		_item.Services.Selection.SetSelectedComponents(new DesignItem[1] { _item });
	}
}
