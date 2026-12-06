using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.BrushEditor;
using ICSharpCode.WpfDesign.Designer.themes;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.ColorEditor;

/// <summary>
/// ColorTypeEditor
/// </summary>
[TypeEditor(typeof(Color))]
public partial class ColorTypeEditor : UserControl, IComponentConnector
{
	private ChangeGroup _changeGroup = null;

	public ColorTypeEditor()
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
		PropertyNode pnode = DataContext as PropertyNode;
		ColorEditorPopup colorEditorPopup = new ColorEditorPopup();
		colorEditorPopup.PlacementTarget = this;
		colorEditorPopup.IsOpen = true;
		colorEditorPopup.solidBrushEditor.Color = (Color)pnode.Value;
		colorEditorPopup.Closed += ColorEditorPopup_Closed;
		DependencyPropertyDescriptor.FromProperty(SolidBrushEditor.ColorProperty, typeof(SolidBrushEditor)).AddValueChanged(colorEditorPopup.solidBrushEditor, (object s, EventArgs ee) =>
		{
			if (_changeGroup == null)
			{
				_changeGroup = pnode.Context.OpenGroup("change color", pnode.Properties.Select((DesignItemProperty p) => p.DesignItem).ToArray());
			}
			pnode.Value = colorEditorPopup.solidBrushEditor.Color;
		});
	}

	private void ColorEditorPopup_Closed(object sender, EventArgs e)
	{
		if (_changeGroup != null)
		{
			_changeGroup.Commit();
			_changeGroup = null;
		}
	}
}
