using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// A Small icon which shows up a menu containing common properties
/// </summary>
public class QuickOperationMenu : Control
{
	private MenuItem _mainHeader;

	/// <summary>
	/// Contains Default values in the Sub menu for example "HorizontalAlignment" has "HorizontalAlignment.Stretch" as it's value.
	/// </summary>
	private readonly Dictionary<MenuItem, MenuItem> _defaults = new Dictionary<MenuItem, MenuItem>();

	/// <summary>
	/// Is the main header menu which brings up all the menus.
	/// </summary>
	public MenuItem MainHeader => _mainHeader;

	static QuickOperationMenu()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(QuickOperationMenu), new FrameworkPropertyMetadata(typeof(QuickOperationMenu)));
	}

	/// <summary>
	/// Add a submenu with checkable values.
	/// </summary>
	/// <param name="parent">The parent menu under which to add.</param>
	/// <param name="enumValues">All the values of an enum to be showed in the menu</param>
	/// <param name="defaultValue">The default value out of all the enums.</param>
	/// <param name="setValue">The presently set value out of the enums</param>
	public void AddSubMenuCheckable(MenuItem parent, Array enumValues, string defaultValue, string setValue)
	{
		foreach (object enumValue in enumValues)
		{
			MenuItem menuItem = new MenuItem
			{
				Header = enumValue.ToString(),
				IsCheckable = true
			};
			parent.Items.Add(menuItem);
			if (enumValue.ToString() == defaultValue)
			{
				_defaults.Add(parent, menuItem);
			}
			if (enumValue.ToString() == setValue)
			{
				menuItem.IsChecked = true;
			}
		}
	}

	/// <summary>
	/// Add a menu in the main header.
	/// </summary>
	/// <param name="menuItem">The menu to add.</param>
	public void AddSubMenuInTheHeader(MenuItem menuItem)
	{
		if (_mainHeader != null)
		{
			_mainHeader.Items.Add(menuItem);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (Template.FindName("MainHeader", this) is MenuItem mainHeader)
		{
			_mainHeader = mainHeader;
		}
	}

	/// <summary>
	/// Checks a menu item and making it exclusive. If the check was toggled then the default menu item is selected.
	/// </summary>
	/// <param name="parent">The parent item of the sub menu</param>
	/// <param name="clickedOn">The Item clicked on</param>
	/// <returns>Returns the Default value if the checkable menu item is toggled or otherwise the new checked menu item.</returns>
	public string UncheckChildrenAndSelectClicked(MenuItem parent, MenuItem clickedOn)
	{
		_defaults.TryGetValue(parent, out var value);
		if (IsAnyItemChecked(parent))
		{
			foreach (object item in (IEnumerable)parent.Items)
			{
				if (item is MenuItem menuItem)
				{
					menuItem.IsChecked = false;
				}
			}
			clickedOn.IsChecked = true;
			return (string)clickedOn.Header;
		}
		if (value != null)
		{
			value.IsChecked = true;
			return (string)value.Header;
		}
		return null;
	}

	/// <summary>
	/// Checks in the sub-menu whether aby items has been checked or not
	/// </summary>
	/// <param name="parent"></param>
	/// <returns></returns>
	private bool IsAnyItemChecked(MenuItem parent)
	{
		bool result = false;
		if (parent.HasItems)
		{
			foreach (object item in (IEnumerable)parent.Items)
			{
				if (item is MenuItem { IsChecked: not false })
				{
					result = true;
				}
			}
		}
		return result;
	}
}
