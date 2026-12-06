using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Extends the Quick operation menu for the designer.
/// </summary>
[ExtensionServer(typeof(OnlyOneItemSelectedExtensionServer))]
public class QuickOperationMenuExtension : PrimarySelectionAdornerProvider
{
	private QuickOperationMenu _menu;

	private KeyBinding _keyBinding;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		_menu = new QuickOperationMenu();
		_menu.Loaded += OnMenuLoaded;
		_menu.RenderTransform = (Transform)ExtendedItem.GetCompleteAppliedTransformationToView().Inverse;
		RelativePlacement placement = new RelativePlacement(HorizontalAlignment.Right, VerticalAlignment.Top)
		{
			XOffset = 7.0,
			YOffset = 3.5
		};
		AddAdorners(placement, _menu);
		IKeyBindingService keyBindingService = ExtendedItem.Services.GetService(typeof(IKeyBindingService)) as IKeyBindingService;
		RelayCommand command = new RelayCommand(() =>
		{
			_menu.MainHeader.IsSubmenuOpen = true;
			_menu.MainHeader.Focus();
		});
		_keyBinding = new KeyBinding(command, Key.Return, ModifierKeys.Alt);
		keyBindingService?.RegisterBinding(_keyBinding);
	}

	private void OnMenuLoaded(object sender, EventArgs e)
	{
		if (_menu.MainHeader != null)
		{
			_menu.MainHeader.Click += MainHeaderClick;
		}
		int num = 0;
		UIElement view = ExtendedItem.View;
		if (view != null)
		{
			if (view is ItemsControl)
			{
				_menu.AddSubMenuInTheHeader(new MenuItem
				{
					Header = "Edit Items"
				});
			}
			if (view is Grid)
			{
				_menu.AddSubMenuInTheHeader(new MenuItem
				{
					Header = "Edit Rows"
				});
				_menu.AddSubMenuInTheHeader(new MenuItem
				{
					Header = "Edit Columns"
				});
			}
			string setValue;
			if (view is StackPanel)
			{
				MenuItem menuItem = new MenuItem
				{
					Header = "Change Orientation"
				};
				_menu.AddSubMenuInTheHeader(menuItem);
				setValue = ExtendedItem.Properties[StackPanel.OrientationProperty].ValueOnInstance.ToString();
				_menu.AddSubMenuCheckable(menuItem, Enum.GetValues(typeof(Orientation)), Orientation.Vertical.ToString(), setValue);
				_menu.MainHeader.Items.Add(new Separator());
				num++;
			}
			if (ExtendedItem.Parent != null && ExtendedItem.Parent.View is DockPanel)
			{
				MenuItem menuItem2 = new MenuItem
				{
					Header = "Set Dock to"
				};
				_menu.AddSubMenuInTheHeader(menuItem2);
				setValue = ExtendedItem.Properties.GetAttachedProperty(DockPanel.DockProperty).ValueOnInstance.ToString();
				_menu.AddSubMenuCheckable(menuItem2, Enum.GetValues(typeof(Dock)), Dock.Left.ToString(), setValue);
				_menu.MainHeader.Items.Add(new Separator());
				num++;
			}
			MenuItem menuItem3 = new MenuItem
			{
				Header = "Horizontal Alignment"
			};
			_menu.AddSubMenuInTheHeader(menuItem3);
			setValue = ExtendedItem.Properties[FrameworkElement.HorizontalAlignmentProperty].ValueOnInstance.ToString();
			_menu.AddSubMenuCheckable(menuItem3, Enum.GetValues(typeof(HorizontalAlignment)), HorizontalAlignment.Stretch.ToString(), setValue);
			num++;
			MenuItem menuItem4 = new MenuItem
			{
				Header = "Vertical Alignment"
			};
			_menu.AddSubMenuInTheHeader(menuItem4);
			setValue = ExtendedItem.Properties[FrameworkElement.VerticalAlignmentProperty].ValueOnInstance.ToString();
			_menu.AddSubMenuCheckable(menuItem4, Enum.GetValues(typeof(VerticalAlignment)), VerticalAlignment.Stretch.ToString(), setValue);
			num++;
		}
		if (num == 0)
		{
			OnRemove();
		}
	}

	private void MainHeaderClick(object sender, RoutedEventArgs e)
	{
		if (!(e.Source is MenuItem { Parent: MenuItem parent } menuItem))
		{
			return;
		}
		if ((string)menuItem.Header == "Edit Items")
		{
			CollectionEditor collectionEditor = new CollectionEditor();
			if (ExtendedItem.View is ItemsControl)
			{
				collectionEditor.LoadItemsCollection(ExtendedItem);
			}
			collectionEditor.Show();
		}
		if ((string)menuItem.Header == "Edit Rows")
		{
			FlatCollectionEditor flatCollectionEditor = new FlatCollectionEditor();
			if (ExtendedItem.View is Grid)
			{
				flatCollectionEditor.LoadItemsCollection(ExtendedItem.Properties["RowDefinitions"]);
			}
			flatCollectionEditor.Show();
		}
		if ((string)menuItem.Header == "Edit Columns")
		{
			FlatCollectionEditor flatCollectionEditor2 = new FlatCollectionEditor();
			if (ExtendedItem.View is Grid)
			{
				flatCollectionEditor2.LoadItemsCollection(ExtendedItem.Properties["ColumnDefinitions"]);
			}
			flatCollectionEditor2.Show();
		}
		if (parent.Header is string && (string)parent.Header == "Change Orientation")
		{
			string text = _menu.UncheckChildrenAndSelectClicked(parent, menuItem);
			if (text != null)
			{
				object obj = Enum.Parse(typeof(Orientation), text);
				if (obj != null)
				{
					ExtendedItem.Properties[StackPanel.OrientationProperty].SetValue(obj);
				}
			}
		}
		if (parent.Header is string && (string)parent.Header == "Set Dock to")
		{
			string text2 = _menu.UncheckChildrenAndSelectClicked(parent, menuItem);
			if (text2 != null)
			{
				object obj2 = Enum.Parse(typeof(Dock), text2);
				if (obj2 != null)
				{
					ExtendedItem.Properties.GetAttachedProperty(DockPanel.DockProperty).SetValue(obj2);
				}
			}
		}
		if (parent.Header is string && (string)parent.Header == "Horizontal Alignment")
		{
			string text3 = _menu.UncheckChildrenAndSelectClicked(parent, menuItem);
			if (text3 != null)
			{
				object obj3 = Enum.Parse(typeof(HorizontalAlignment), text3);
				if (obj3 != null)
				{
					ExtendedItem.Properties[FrameworkElement.HorizontalAlignmentProperty].SetValue(obj3);
				}
			}
		}
		if (!(parent.Header is string) || !((string)parent.Header == "Vertical Alignment"))
		{
			return;
		}
		string text4 = _menu.UncheckChildrenAndSelectClicked(parent, menuItem);
		if (text4 != null)
		{
			object obj4 = Enum.Parse(typeof(VerticalAlignment), text4);
			if (obj4 != null)
			{
				ExtendedItem.Properties[FrameworkElement.VerticalAlignmentProperty].SetValue(obj4);
			}
		}
	}

	protected override void OnRemove()
	{
		base.OnRemove();
		_menu.Loaded -= OnMenuLoaded;
		if (ExtendedItem.Services.GetService(typeof(IKeyBindingService)) is IKeyBindingService keyBindingService)
		{
			keyBindingService.DeregisterBinding(_keyBinding);
		}
	}
}
