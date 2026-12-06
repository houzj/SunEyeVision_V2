using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors;

/// <summary>
/// TextBoxEditor
/// </summary>
public partial class TextBoxEditor : ClearableTextBox, IComponentConnector
{
	/// <summary>
	/// Creates a new TextBoxEditor instance.
	/// </summary>
	public TextBoxEditor()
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

	/// <inheritdoc />
	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			BindingOperations.GetBindingExpressionBase(this, TextBox.TextProperty)?.UpdateSource();
			SelectAll();
		}
		else if (e.Key == Key.Escape)
		{
			BindingOperations.GetBindingExpression(this, TextBox.TextProperty)?.UpdateTarget();
		}
	}
}
