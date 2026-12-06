using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors;

/// <summary>
/// FlatCollectionEditor
/// </summary>
public partial class FlatCollectionEditor : Window, IComponentConnector
{
	private static readonly Dictionary<Type, Type> TypeMappings;

	private DesignItemProperty _itemProperty;

	private IComponentService _componentService;

	private Type _type;

	static FlatCollectionEditor()
	{
		TypeMappings = new Dictionary<Type, Type>();
		TypeMappings.Add(typeof(ListBox), typeof(ListBoxItem));
		TypeMappings.Add(typeof(ListView), typeof(ListViewItem));
		TypeMappings.Add(typeof(ComboBox), typeof(ComboBoxItem));
		TypeMappings.Add(typeof(TabControl), typeof(TabItem));
		TypeMappings.Add(typeof(ColumnDefinitionCollection), typeof(ColumnDefinition));
		TypeMappings.Add(typeof(RowDefinitionCollection), typeof(RowDefinition));
	}

	public FlatCollectionEditor()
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

	public Type GetItemsSourceType(Type t)
	{
		Type type = t.GetInterfaces().FirstOrDefault((Type x) => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(ICollection<>));
		return (type != null) ? type.GetGenericArguments()[0] : null;
	}

	public void LoadItemsCollection(DesignItemProperty itemProperty)
	{
		_itemProperty = itemProperty;
		_componentService = _itemProperty.DesignItem.Services.Component;
		TypeMappings.TryGetValue(_itemProperty.ReturnType, out _type);
		_type = _type ?? GetItemsSourceType(_itemProperty.ReturnType);
		if (_type == null)
		{
			AddItem.IsEnabled = false;
		}
		ListBox.ItemsSource = _itemProperty.CollectionElements;
	}

	private void OnAddItemClicked(object sender, RoutedEventArgs e)
	{
		DesignItem item = _componentService.RegisterComponentForDesigner(Activator.CreateInstance(_type));
		_itemProperty.CollectionElements.Add(item);
	}

	private void OnRemoveItemClicked(object sender, RoutedEventArgs e)
	{
		if (ListBox.SelectedItem is DesignItem item)
		{
			_itemProperty.CollectionElements.Remove(item);
		}
	}

	private void OnMoveItemUpClicked(object sender, RoutedEventArgs e)
	{
		if (ListBox.SelectedItem is DesignItem item && _itemProperty.CollectionElements.Count != 1 && _itemProperty.CollectionElements.IndexOf(item) != 0)
		{
			int num = _itemProperty.CollectionElements.IndexOf(item) - 1;
			DesignItem item2 = _itemProperty.CollectionElements[num];
			_itemProperty.CollectionElements.RemoveAt(num);
			if (num + 1 < _itemProperty.CollectionElements.Count + 1)
			{
				_itemProperty.CollectionElements.Insert(num + 1, item2);
			}
		}
	}

	private void OnMoveItemDownClicked(object sender, RoutedEventArgs e)
	{
		if (!(ListBox.SelectedItem is DesignItem item))
		{
			return;
		}
		int count = _itemProperty.CollectionElements.Count;
		if (count == 1 || _itemProperty.CollectionElements.IndexOf(item) == count)
		{
			return;
		}
		int num = _itemProperty.CollectionElements.IndexOf(item) + 1;
		if (num < count)
		{
			DesignItem item2 = _itemProperty.CollectionElements[num];
			_itemProperty.CollectionElements.RemoveAt(num);
			if (num > 0)
			{
				_itemProperty.CollectionElements.Insert(num - 1, item2);
			}
		}
	}

	private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		IPropertyGrid propertyGrid = PropertyGridView.PropertyGrid;
		IList selectedItems = ListBox.SelectedItems;
		propertyGrid.SelectedItems = ((selectedItems != null) ? selectedItems.Cast<DesignItem>() : null);
	}
}
