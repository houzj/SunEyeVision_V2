using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.FormatedTextEditor;

/// <summary>
/// Interaktionslogik für FormatedTextEditor.xaml
/// </summary>
/// <summary>
/// FormatedTextEditor
/// </summary>
public partial class FormatedTextEditor : UserControl, IComponentConnector
{
	private DesignItem designItem;

	public FormatedTextEditor(DesignItem designItem)
	{
		SpecialInitializeComponent();
		this.designItem = designItem;
		TextBlock textBlock = (TextBlock)designItem.Component;
		SetRichTextBoxTextFromTextBlock(richTextBox, textBlock);
		richTextBoxToolbar.RichTextBox = richTextBox;
		richTextBoxToolbar.SetValuesFromTextBlock(textBlock);
		richTextBox.Foreground = textBlock.Foreground;
		richTextBox.Background = textBlock.Background;
	}

	public static void SetRichTextBoxTextFromTextBlock(RichTextBox richTextBox, TextBlock textBlock)
	{
		IEnumerable<Inline> enumerable = null;
		enumerable = textBlock.Inlines.Select((Inline x) => CloneInline(x)).ToList();
		Paragraph paragraph = richTextBox.Document.Blocks.First() as Paragraph;
		paragraph.Inlines.AddRange(enumerable);
		richTextBox.Document.Blocks.Add(paragraph);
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

	private static void GetDesignItems(DesignItem designItem, TextElementCollection<Block> blocks, List<DesignItem> list)
	{
		bool flag = true;
		foreach (Block block in blocks)
		{
			if (block is Paragraph)
			{
				if (!flag)
				{
					list.Add(designItem.Services.Component.RegisterComponentForDesigner(new LineBreak()));
					list.Add(designItem.Services.Component.RegisterComponentForDesigner(new LineBreak()));
				}
				foreach (Inline inline in ((Paragraph)block).Inlines)
				{
					list.Add(InlineToDesignItem(designItem, inline));
				}
			}
			else if (block is Section)
			{
				GetDesignItems(designItem, ((Section)block).Blocks, list);
			}
			flag = false;
		}
	}

	private static Inline CloneInline(Inline inline)
	{
		Inline inline2 = null;
		if (inline is LineBreak)
		{
			inline2 = new LineBreak();
		}
		else if (inline is Span)
		{
			inline2 = new Span();
		}
		else if (inline is Run)
		{
			inline2 = new Run(((Run)inline).Text);
		}
		if (inline.ReadLocalValue(TextElement.BackgroundProperty) != DependencyProperty.UnsetValue)
		{
			inline2.Background = inline.Background;
		}
		if (inline.ReadLocalValue(TextElement.ForegroundProperty) != DependencyProperty.UnsetValue)
		{
			inline2.Foreground = inline.Foreground;
		}
		if (inline.ReadLocalValue(TextElement.FontFamilyProperty) != DependencyProperty.UnsetValue)
		{
			inline2.FontFamily = inline.FontFamily;
		}
		if (inline.ReadLocalValue(TextElement.FontSizeProperty) != DependencyProperty.UnsetValue)
		{
			inline2.FontSize = inline.FontSize;
		}
		if (inline.ReadLocalValue(TextElement.FontStretchProperty) != DependencyProperty.UnsetValue)
		{
			inline2.FontStretch = inline.FontStretch;
		}
		if (inline.ReadLocalValue(TextElement.FontStyleProperty) != DependencyProperty.UnsetValue)
		{
			inline2.FontStyle = inline.FontStyle;
		}
		if (inline.ReadLocalValue(TextElement.FontWeightProperty) != DependencyProperty.UnsetValue)
		{
			inline2.FontWeight = inline.FontWeight;
		}
		if (inline.ReadLocalValue(TextElement.TextEffectsProperty) != DependencyProperty.UnsetValue)
		{
			inline2.TextEffects = inline.TextEffects;
		}
		if (inline.ReadLocalValue(Inline.TextDecorationsProperty) != DependencyProperty.UnsetValue)
		{
			inline2.TextDecorations = inline.TextDecorations;
		}
		return inline2;
	}

	private static DesignItem InlineToDesignItem(DesignItem designItem, Inline inline)
	{
		DesignItem designItem2 = (designItem2 = designItem.Services.Component.RegisterComponentForDesigner(CloneInline(inline)));
		if (inline is Run)
		{
			Run run = inline as Run;
			if (run.ReadLocalValue(Run.TextProperty) != DependencyProperty.UnsetValue)
			{
				designItem2.Properties.GetProperty(Run.TextProperty).SetValue(run.Text);
			}
		}
		else if (!(inline is Span) && !(inline is LineBreak))
		{
			return null;
		}
		SetDesignItemTextpropertiesFromInline(designItem2, inline);
		return designItem2;
	}

	private static void SetDesignItemTextpropertiesFromInline(DesignItem targetDesignItem, Inline inline)
	{
		if (inline.ReadLocalValue(TextElement.BackgroundProperty) != DependencyProperty.UnsetValue)
		{
			targetDesignItem.Properties.GetProperty(TextElement.BackgroundProperty).SetValue(inline.Background);
		}
		if (inline.ReadLocalValue(TextElement.ForegroundProperty) != DependencyProperty.UnsetValue)
		{
			targetDesignItem.Properties.GetProperty(TextElement.ForegroundProperty).SetValue(inline.Foreground);
		}
		if (inline.ReadLocalValue(TextElement.FontFamilyProperty) != DependencyProperty.UnsetValue)
		{
			targetDesignItem.Properties.GetProperty(TextElement.FontFamilyProperty).SetValue(inline.FontFamily);
		}
		if (inline.ReadLocalValue(TextElement.FontSizeProperty) != DependencyProperty.UnsetValue)
		{
			targetDesignItem.Properties.GetProperty(TextElement.FontSizeProperty).SetValue(inline.FontSize);
		}
		if (inline.ReadLocalValue(TextElement.FontStretchProperty) != DependencyProperty.UnsetValue)
		{
			targetDesignItem.Properties.GetProperty(TextElement.FontStretchProperty).SetValue(inline.FontStretch);
		}
		if (inline.ReadLocalValue(TextElement.FontStyleProperty) != DependencyProperty.UnsetValue)
		{
			targetDesignItem.Properties.GetProperty(TextElement.FontStyleProperty).SetValue(inline.FontStyle);
		}
		if (inline.ReadLocalValue(TextElement.FontWeightProperty) != DependencyProperty.UnsetValue)
		{
			targetDesignItem.Properties.GetProperty(TextElement.FontWeightProperty).SetValue(inline.FontWeight);
		}
		if (inline.TextDecorations.Count <= 0)
		{
			return;
		}
		targetDesignItem.Properties.GetProperty("TextDecorations").SetValue(new TextDecorationCollection());
		DesignItemProperty property = targetDesignItem.Properties.GetProperty("TextDecorations");
		foreach (TextDecoration textDecoration in inline.TextDecorations)
		{
			DesignItem designItem = targetDesignItem.Services.Component.RegisterComponentForDesigner(new TextDecoration());
			if (inline.ReadLocalValue(TextDecoration.LocationProperty) != DependencyProperty.UnsetValue)
			{
				designItem.Properties.GetProperty(TextDecoration.LocationProperty).SetValue(textDecoration.Location);
			}
			if (inline.ReadLocalValue(TextDecoration.PenProperty) != DependencyProperty.UnsetValue)
			{
				designItem.Properties.GetProperty(TextDecoration.PenProperty).SetValue(textDecoration.Pen);
			}
			property.CollectionElements.Add(designItem);
		}
	}

	public static void SetTextBlockTextFromRichTextBlox(DesignItem designItem, RichTextBox richTextBox)
	{
		designItem.Properties.GetProperty(TextBlock.TextProperty).Reset();
		designItem.Properties.GetProperty(TextBlock.FontSizeProperty).Reset();
		designItem.Properties.GetProperty(TextBlock.FontFamilyProperty).Reset();
		designItem.Properties.GetProperty(TextBlock.FontStretchProperty).Reset();
		designItem.Properties.GetProperty(TextBlock.FontWeightProperty).Reset();
		designItem.Properties.GetProperty(TextBlock.BackgroundProperty).Reset();
		designItem.Properties.GetProperty(TextBlock.ForegroundProperty).Reset();
		designItem.Properties.GetProperty(TextBlock.FontStyleProperty).Reset();
		designItem.Properties.GetProperty(TextBlock.TextEffectsProperty).Reset();
		designItem.Properties.GetProperty(TextBlock.TextDecorationsProperty).Reset();
		DesignItemProperty property = designItem.Properties.GetProperty("Inlines");
		property.CollectionElements.Clear();
		FlowDocument document = richTextBox.Document;
		List<DesignItem> list = new List<DesignItem>();
		GetDesignItems(designItem, document.Blocks, list);
		if (list.Count == 1 && list.First().Component is Run)
		{
			Run run = list.First().Component as Run;
			SetDesignItemTextpropertiesFromInline(designItem, run);
			designItem.Properties.GetProperty(TextBlock.TextProperty).SetValue(run.Text);
			return;
		}
		foreach (DesignItem item in list)
		{
			property.CollectionElements.Add(item);
		}
	}

	private void Ok_Click(object sender, RoutedEventArgs e)
	{
		ChangeGroup changeGroup = designItem.OpenGroup("Formated Text");
		SetTextBlockTextFromRichTextBlox(designItem, richTextBox);
		changeGroup.Commit();
		this.TryFindParent<Window>()?.Close();
	}

	private void Cancel_Click(object sender, RoutedEventArgs e)
	{
		this.TryFindParent<Window>()?.Close();
	}

	private void StrikeThroughButton_Click(object sender, RoutedEventArgs e)
	{
		TextRange textRange = new TextRange(richTextBox.Selection.Start, richTextBox.Selection.End);
		TextDecorationCollection textDecorationCollection = (TextDecorationCollection)richTextBox.Selection.GetPropertyValue(Inline.TextDecorationsProperty);
		textRange.ApplyPropertyValue(value: (textDecorationCollection != null && textDecorationCollection.Equals(TextDecorations.Strikethrough)) ? null : TextDecorations.Strikethrough, formattingProperty: Inline.TextDecorationsProperty);
	}
}
