using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors;

/// <summary>
/// OpenCollectionEditor
/// </summary>
[TypeEditor(typeof(ICollection))]
public partial class OpenCollectionEditor : UserControl, IComponentConnector
{
	public OpenCollectionEditor()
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

	private void open_Click(object sender, RoutedEventArgs e)
	{
		PropertyNode propertyNode = DataContext as PropertyNode;
		FlatCollectionEditor flatCollectionEditor = new FlatCollectionEditor();
		flatCollectionEditor.LoadItemsCollection(propertyNode.FirstProperty);
		flatCollectionEditor.ShowDialog();
	}
}
