using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.FrontendUI.Design.Extension;

namespace SunEyeVision.FrontendUI.Design.Controls;

[TemplatePart(Name = "PART_TextBlock", Type = typeof(TextBlock))]
public class StringTextBox : TextBox
{
	private TextBlock _textBlock;

	private string _value = "";

	private const string StringPattern = "^\\S$";

	private const uint MaxLengthUTF8 = 256u;

	public static readonly DependencyProperty ValidProperty;

	public string Value
	{
		get
		{
			return _value;
		}
		private set
		{
			if (!(value == _value))
			{
				_value = value;
				ValueChanged?.Invoke(this, new EventArgs());
			}
		}
	}

	public bool Valid
	{
		get
		{
			return (bool)GetValue(ValidProperty);
		}
		set
		{
			SetValue(ValidProperty, value);
		}
	}

	public event EventHandler ValidChanged;

	public event EventHandler Verified;

	public event EventHandler ValueChanged;

	static StringTextBox()
	{
		ValidProperty = DependencyProperty.Register("Valid", typeof(bool), typeof(StringTextBox), new PropertyMetadata(true, ValidCallBack));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(StringTextBox));
	}

	public StringTextBox()
	{
		Text = "";
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ControlTemplate template = Template;
		_textBlock = (TextBlock)template.FindName("PART_TextBlock", this);
	}

	protected override void OnTextChanged(TextChangedEventArgs e)
	{
		base.OnTextChanged(e);
		OnVerify();
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		OnVerify();
	}

	protected virtual void OnVerify()
	{
		Valid = Verify(Text);
		if (Verified != null)
		{
			Verified(this, new EventArgs());
		}
	}

	private bool Verify(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return false;
		}
		if ((long)Encoding.UTF8.GetByteCount(input) <= 256L)
		{
			Value = input;
			return true;
		}
		return false;
	}

	protected virtual void OnValidChanged()
	{
		if (ValidChanged != null)
		{
			ValidChanged(this, new EventArgs());
		}
	}

	private static void CurrentPatternCallBack(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is StringTextBox stringTextBox)
		{
			stringTextBox.OnVerify();
		}
	}

	private static void ValidCallBack(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is StringTextBox stringTextBox)
		{
			stringTextBox.OnValidChanged();
		}
	}
}
