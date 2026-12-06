using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace SunEyeVision.Frontend.Controls;

public partial class CalculatorTextBox : UserControl, INotifyPropertyChanged, IComponentConnector
{
	public delegate void TBFoucsChanged(object sender, TextBoxFocusEventArgs e);

	public static readonly DependencyProperty TargetValueProperty = DependencyProperty.Register("TargetValue", typeof(string), typeof(CalculatorTextBox), new PropertyMetadata(""));

	public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(CalculatorTextBox), new PropertyMetadata(true));

	public string TargetValue
	{
		get
		{
			return (string)GetValue(TargetValueProperty);
		}
		set
		{
			SetValue(TargetValueProperty, value);
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return (bool)GetValue(IsReadOnlyProperty);
		}
		set
		{
			SetValue(IsReadOnlyProperty, value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public event TBFoucsChanged OnTBFoucsChanged;

	public CalculatorTextBox()
	{
		InitializeComponent();
		tb.TextChanged += (object s, TextChangedEventArgs e) =>
		{
			DoFocusChange();
		};
	}

	private void DoFocusChange()
	{
		if (OnTBFoucsChanged != null)
		{
			TextBoxFocusEventArgs e = new TextBoxFocusEventArgs
			{
				Text = tb.Text,
				IsFocus = tb.IsFocused,
				SelectionStart = tb.CaretIndex
			};
			OnTBFoucsChanged(null, e);
		}
	}

	private void tb_SelectionChanged(object sender, RoutedEventArgs e)
	{
		DoFocusChange();
	}

	private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	public void InsertText(string input)
	{
		InsertText(tb.CaretIndex, input);
	}

	public void InsertText(int index, string input)
	{
		if (string.IsNullOrEmpty(input) || index > tb.Text.Length - 1)
		{
			InsertTextToEnd(input);
			return;
		}
		tb.Text = tb.Text.Insert(index, input);
		tb.CaretIndex = index + input.Length;
		tb.Focus();
	}

	public void InsertTextToEnd(string input)
	{
		if (string.IsNullOrEmpty(tb.Text))
		{
			tb.Text = input;
		}
		else
		{
			tb.Text += input;
		}
		tb.CaretIndex = tb.Text.Length;
		tb.Focus();
	}

	public void RemoveText()
	{
		if (!string.IsNullOrEmpty(tb.Text))
		{
			if (tb.SelectedText.Length > 0)
			{
				int selectionStart = tb.SelectionStart;
				tb.Text = tb.Text.Remove(tb.SelectionStart, tb.SelectionLength);
				tb.CaretIndex = selectionStart;
				tb.Focus();
			}
			else
			{
				RemoveText(tb.CaretIndex - 1);
			}
		}
	}

	public void RemoveText(int index)
	{
		if (!string.IsNullOrEmpty(tb.Text) && index >= 0)
		{
			if (index > tb.Text.Length - 1)
			{
				index = tb.Text.Length - 1;
			}
			tb.Text = tb.Text.Remove(index, 1);
			tb.CaretIndex = index;
			tb.Focus();
		}
	}
}
