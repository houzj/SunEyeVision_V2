using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid;

/// <summary>
/// PropertyContextMenu
/// </summary>
public partial class PropertyContextMenu : ContextMenu, IComponentConnector
{
	public PropertyNode PropertyNode => DataContext as PropertyNode;

	public PropertyContextMenu()
	{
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

	private void Click_Reset(object sender, RoutedEventArgs e)
	{
		PropertyNode.Reset();
	}

	private void Click_Binding(object sender, RoutedEventArgs e)
	{
		PropertyNode.CreateBinding();
	}

	private void Click_CustomExpression(object sender, RoutedEventArgs e)
	{
	}

	private void Click_ConvertToLocalValue(object sender, RoutedEventArgs e)
	{
	}

	private void Click_SaveAsResource(object sender, RoutedEventArgs e)
	{
	}
}
