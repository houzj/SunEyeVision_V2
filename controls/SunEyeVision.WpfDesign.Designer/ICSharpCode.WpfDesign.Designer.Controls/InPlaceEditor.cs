using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.FormatedTextEditor;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Supports editing Text in the Designer
/// </summary>
public class InPlaceEditor : Control
{
	/// <summary>
	/// This property is binded to the Text Property of the editor.
	/// </summary>
	public static readonly DependencyProperty BindProperty;

	private readonly DesignItem designItem;

	private ChangeGroup changeGroup;

	private RichTextBox editor;

	private bool _isChangeGroupOpen;

	public string Bind
	{
		get
		{
			return (string)GetValue(BindProperty);
		}
		set
		{
			SetValue(BindProperty, value);
		}
	}

	static InPlaceEditor()
	{
		BindProperty = DependencyProperty.Register("Bind", typeof(string), typeof(InPlaceEditor), new FrameworkPropertyMetadata());
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(InPlaceEditor), new FrameworkPropertyMetadata(typeof(InPlaceEditor)));
	}

	public InPlaceEditor(DesignItem designItem)
	{
		this.designItem = designItem;
		InputBindings.Add(new KeyBinding(EditingCommands.ToggleBold, Key.B, ModifierKeys.Control));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		editor = Template.FindName("PART_Editor", this) as RichTextBox;
		editor.PreviewKeyDown += (object sender, KeyEventArgs e) =>
		{
			if (e.Key == Key.Return && (e.KeyboardDevice.Modifiers & ModifierKeys.Shift) != ModifierKeys.Shift)
			{
				e.Handled = true;
			}
		};
		ToolTip = "Edit the Text. Press" + Environment.NewLine + "Enter to make changes." + Environment.NewLine + "Shift+Enter to insert a newline." + Environment.NewLine + "Esc to cancel editing.";
		FormatedTextEditor.SetRichTextBoxTextFromTextBlock(editor, (TextBlock)designItem.Component);
		editor.TextChanged += editor_TextChanged;
	}

	private void editor_TextChanged(object sender, TextChangedEventArgs e)
	{
		FormatedTextEditor.SetTextBlockTextFromRichTextBlox(designItem, editor);
	}

	protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
	{
		base.OnGotKeyboardFocus(e);
		StartEditing();
	}

	/// <summary>
	/// Change is committed if the user releases the Escape Key.
	/// </summary>
	/// <param name="e"></param>
	protected override void OnKeyUp(KeyEventArgs e)
	{
		base.OnKeyUp(e);
		if (e.KeyboardDevice.Modifiers != ModifierKeys.Shift)
		{
			switch (e.Key)
			{
			case Key.Return:
				if (designItem.Properties[Control.FontFamilyProperty].ValueOnInstance != editor.FontFamily)
				{
					designItem.Properties[Control.FontFamilyProperty].SetValue(editor.FontFamily);
				}
				if ((double)designItem.Properties[Control.FontSizeProperty].ValueOnInstance != editor.FontSize)
				{
					designItem.Properties[Control.FontSizeProperty].SetValue(editor.FontSize);
				}
				if ((FontStretch)designItem.Properties[Control.FontStretchProperty].ValueOnInstance != editor.FontStretch)
				{
					designItem.Properties[Control.FontStretchProperty].SetValue(editor.FontStretch);
				}
				if ((FontStyle)designItem.Properties[Control.FontStyleProperty].ValueOnInstance != editor.FontStyle)
				{
					designItem.Properties[Control.FontStyleProperty].SetValue(editor.FontStyle);
				}
				if ((FontWeight)designItem.Properties[Control.FontWeightProperty].ValueOnInstance != editor.FontWeight)
				{
					designItem.Properties[Control.FontWeightProperty].SetValue(editor.FontWeight);
				}
				if (changeGroup != null && _isChangeGroupOpen)
				{
					FormatedTextEditor.SetTextBlockTextFromRichTextBlox(designItem, editor);
					changeGroup.Commit();
					_isChangeGroupOpen = false;
				}
				changeGroup = null;
				Visibility = Visibility.Hidden;
				designItem.ReapplyAllExtensions();
				((TextBlock)designItem.Component).Visibility = Visibility.Visible;
				break;
			case Key.Escape:
				AbortEditing();
				break;
			}
		}
		else if (e.Key == Key.Return)
		{
			editor.Selection.Text += Environment.NewLine;
		}
	}

	public void AbortEditing()
	{
		if (changeGroup != null && _isChangeGroupOpen)
		{
			changeGroup.Abort();
			_isChangeGroupOpen = false;
		}
		Visibility = Visibility.Hidden;
	}

	public void StartEditing()
	{
		if (changeGroup == null)
		{
			changeGroup = designItem.OpenGroup("Change Text");
			_isChangeGroupOpen = true;
		}
		Visibility = Visibility.Visible;
	}
}
