using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class ClearableTextBox : EnterTextBox
{
	private Button textRemoverButton;

	static ClearableTextBox()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ClearableTextBox), new FrameworkPropertyMetadata(typeof(ClearableTextBox)));
	}

	public ClearableTextBox()
	{
		GotFocus += TextBoxGotFocus;
		LostFocus += TextBoxLostFocus;
		TextChanged += TextBoxTextChanged;
		KeyUp += ClearableTextBox_KeyUp;
	}

	private void ClearableTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			TextRemoverClick(sender, null);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		textRemoverButton = GetTemplateChild("TextRemover") as Button;
		if (textRemoverButton != null)
		{
			textRemoverButton.Click += TextRemoverClick;
		}
		UpdateState();
	}

	protected void UpdateState()
	{
		if (string.IsNullOrEmpty(Text))
		{
			VisualStateManager.GoToState(this, "TextRemoverHidden", useTransitions: true);
		}
		else
		{
			VisualStateManager.GoToState(this, "TextRemoverVisible", useTransitions: true);
		}
	}

	private void TextBoxTextChanged(object sender, TextChangedEventArgs e)
	{
		UpdateState();
	}

	private void TextRemoverClick(object sender, RoutedEventArgs e)
	{
		Text = null;
		Focus();
	}

	private void TextBoxGotFocus(object sender, RoutedEventArgs e)
	{
		UpdateState();
	}

	private void TextBoxLostFocus(object sender, RoutedEventArgs e)
	{
		UpdateState();
	}
}
