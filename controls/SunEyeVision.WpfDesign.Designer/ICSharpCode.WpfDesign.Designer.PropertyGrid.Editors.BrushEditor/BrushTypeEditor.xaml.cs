using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Designer.themes;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.BrushEditor;

/// <summary>
/// BrushTypeEditor
/// </summary>
[TypeEditor(typeof(Brush))]
public partial class BrushTypeEditor : UserControl, IComponentConnector
{
	private static BrushEditorPopup brushEditorPopup = new BrushEditorPopup();

	public BrushTypeEditor()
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

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		brushEditorPopup.BrushEditorView.BrushEditor.Property = DataContext as PropertyNode;
		brushEditorPopup.PlacementTarget = this;
		brushEditorPopup.IsOpen = true;
	}
}
