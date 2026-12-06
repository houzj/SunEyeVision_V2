using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors;

/// <summary>
/// EventEditor
/// </summary>
[TypeEditor(typeof(MulticastDelegate))]
public partial class EventEditor : TextBox, IComponentConnector
{
	public PropertyNode PropertyNode => DataContext as PropertyNode;

	public string ValueString => ((string)PropertyNode.Value) ?? "";

	public EventEditor()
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

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			Commit();
		}
		else if (e.Key == Key.Escape)
		{
			BindingOperations.GetBindingExpression(this, TextBox.TextProperty)?.UpdateTarget();
		}
	}

	protected override void OnMouseDoubleClick(MouseButtonEventArgs e)
	{
		Commit();
	}

	protected override void OnPreviewLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
	{
		if (PropertyNode != null && Text != ValueString)
		{
			Commit();
		}
	}

	public void Commit()
	{
		if (Text != ValueString)
		{
			if (string.IsNullOrEmpty(Text))
			{
				PropertyNode.Reset();
				return;
			}
			PropertyNode.Value = Text;
		}
		PropertyNode.Services.GetService<IEventHandlerService>()?.CreateEventHandler(PropertyNode.FirstProperty);
	}
}
