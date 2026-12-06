using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.FormatedTextEditor;

/// <summary>
/// Interaktionslogik für RichTextBoxToolbar.xaml
/// </summary>
/// <summary>
/// RichTextBoxToolbar
/// </summary>
public partial class RichTextBoxToolbar : UserControl, IComponentConnector
{
	public static readonly DependencyProperty RichTextBoxProperty = DependencyProperty.Register("RichTextBox", typeof(RichTextBox), typeof(RichTextBoxToolbar), new PropertyMetadata(null));

	public RichTextBox RichTextBox
	{
		get
		{
			return (RichTextBox)GetValue(RichTextBoxProperty);
		}
		set
		{
			SetValue(RichTextBoxProperty, value);
		}
	}

	public RichTextBoxToolbar()
	{
		SpecialInitializeComponent();
		cmbFontFamily.SelectionChanged += (object s, SelectionChangedEventArgs e) =>
		{
			if (cmbFontFamily.SelectedValue != null && RichTextBox != null)
			{
				TextRange textRange = new TextRange(RichTextBox.Selection.Start, RichTextBox.Selection.End);
				object selectedValue = cmbFontFamily.SelectedValue;
				textRange.ApplyPropertyValue(TextElement.FontFamilyProperty, selectedValue);
			}
		};
		cmbFontSize.SelectionChanged += (object s, SelectionChangedEventArgs e) =>
		{
			if (cmbFontSize.SelectedValue != null && RichTextBox != null)
			{
				TextRange textRange = new TextRange(RichTextBox.Selection.Start, RichTextBox.Selection.End);
				string s2 = ((ComboBoxItem)cmbFontSize.SelectedValue).Content?.ToString();
				if (double.TryParse(s2, out var result))
				{
					textRange.ApplyPropertyValue(TextElement.FontSizeProperty, result);
				}
			}
		};
		cmbFontSize.AddHandler(TextBoxBase.TextChangedEvent, (TextChangedEventHandler)((object s, TextChangedEventArgs e) =>
		{
			if (!string.IsNullOrEmpty(cmbFontSize.Text) && RichTextBox != null)
			{
				TextRange textRange = new TextRange(RichTextBox.Selection.Start, RichTextBox.Selection.End);
				textRange.ApplyPropertyValue(TextElement.FontSizeProperty, double.Parse(cmbFontSize.Text));
			}
		}));
	}

	public void SetValuesFromTextBlock(TextBlock textBlock)
	{
		cmbFontFamily.Text = textBlock.FontFamily.ToString();
		cmbFontSize.Text = textBlock.FontSize.ToString();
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
}
