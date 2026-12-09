using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SunEyeVision.Log;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.WPF.Editors;
using SunEyeVision.FrontendUI.WPF.Extension;
using static SunEyeVision.Frontend.Base.Utility.Resource;

namespace SunEyeVision.FrontendUI.WPF.Controls;

[TemplatePart(Name = "PART_NumUp", Type = typeof(UpDownButton))]
[TemplatePart(Name = "PART_NumDown", Type = typeof(UpDownButton))]
[TemplatePart(Name = "PART_TextBlock", Type = typeof(TextBlock))]
public class NumbericTextBox : TextBox
{
	private UpDownButton _numUpButton;

	private UpDownButton _numDownButton;

	private TextBlock _textBlock;

	private const string Integerpattern = "^-?\\d+$";

	private const string Floatpattern = "^-?\\d+(\\.\\d+)?$";

	private string _value = "0";

	public static readonly DependencyProperty CurrentPatternProperty;

	public static readonly DependencyProperty ValidProperty;

	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (!(value == _value))
			{
				_value = value;
				if (ValueChanged != null)
				{
					ValueChanged(this, new EventArgs());
				}
			}
		}
	}

	[Editor(typeof(PatternEditor), typeof(UITypeEditor))]
	[TypeConverter(typeof(PatternConvert))]
	public Pattern CurrentPattern
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Pattern)GetValue(CurrentPatternProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			SetValue(CurrentPatternProperty, value);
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

	static NumbericTextBox()
	{
		CurrentPatternProperty = DependencyProperty.Register("CurrentPattern", typeof(Pattern), typeof(NumbericTextBox), new PropertyMetadata((object)(Pattern)0, CurrentPatternCallBack));
		ValidProperty = DependencyProperty.Register("Valid", typeof(bool), typeof(NumbericTextBox), new PropertyMetadata(true, ValidCallBack));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(UpDownButton));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(NumbericTextBox));
	}

	public NumbericTextBox()
	{
		Text = "0";
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ControlTemplate template = Template;
		_numUpButton = (UpDownButton)template.FindName("PART_NumUp", this);
		_numDownButton = (UpDownButton)template.FindName("PART_NumDown", this);
		_textBlock = (TextBlock)template.FindName("PART_TextBlock", this);
		if (_textBlock == null)
		{
			return;
		}
		_textBlock.SizeChanged += (object s, SizeChangedEventArgs e) =>
		{
			UpDownButton numDownButton = _numDownButton;
			UpDownButton numUpButton = _numUpButton;
			UpDownButton numDownButton2 = _numDownButton;
			double num = (_numUpButton.Height = e.NewSize.Height / 2.0);
			double num3 = (numDownButton2.Height = num);
			double width = (numUpButton.Width = num3);
			numDownButton.Width = width;
		};
		_numUpButton.Click += (object s, RoutedEventArgs e) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			bool flag = (int)CurrentPattern == 0;
			double num = (flag ? 1.0 : 0.1);
			try
			{
				Text = (flag ? (int.Parse(Value) + (int)num).ToString("D") : (double.Parse(Value) + num).ToString());
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
			}
			ChangedFocus();
		};
		_numDownButton.Click += (object s, RoutedEventArgs e) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			bool flag = (int)CurrentPattern == 0;
			double num = (flag ? 1.0 : 0.1);
			try
			{
				Text = (flag ? (int.Parse(Value) - (int)num).ToString("D") : (double.Parse(Value) - num).ToString());
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
			}
			ChangedFocus();
		};
	}

	private void ChangedFocus()
	{
		Focus();
		Keyboard.ClearFocus();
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

	protected virtual void OnValidChanged()
	{
		if (ValidChanged != null)
		{
			ValidChanged(this, new EventArgs());
		}
	}

	private bool Verify(string input)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (string.IsNullOrEmpty(input))
		{
			return false;
		}
		bool flag = (int)CurrentPattern == 0;
		string pattern = (flag ? "^-?\\d+$" : "^-?\\d+(\\.\\d+)?$");
		if (!Regex.IsMatch(input, pattern))
		{
			return false;
		}
		int result = 0;
		double result2 = 0.0;
		bool flag2 = (flag ? int.TryParse(input, out result) : double.TryParse(input, out result2));
		if (flag2)
		{
			Value = (flag ? result.ToString("D") : result2.ToString());
		}
		return flag2;
	}

	private static void CurrentPatternCallBack(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is NumbericTextBox numbericTextBox)
		{
			numbericTextBox.OnVerify();
		}
	}

	private static void ValidCallBack(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is NumbericTextBox numbericTextBox)
		{
			numbericTextBox.OnValidChanged();
		}
	}
}
