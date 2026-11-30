using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace SunEyeVision.SourceCommon.PcUI;

public class HeadReNameTextBox : TextBox
{
	public static readonly DependencyProperty IsReNameProperty;

	public bool IsReName
	{
		get
		{
			return (bool)GetValue(IsReNameProperty);
		}
		set
		{
			SetValue(IsReNameProperty, value);
		}
	}

	static HeadReNameTextBox()
	{
		IsReNameProperty = DependencyProperty.Register("IsReName", typeof(bool), typeof(HeadReNameTextBox), new PropertyMetadata(false, OnIsReNameChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(HeadReNameTextBox), new FrameworkPropertyMetadata(typeof(HeadReNameTextBox)));
	}

	private static void OnIsReNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		HeadReNameTextBox headReNameTextBox = d as HeadReNameTextBox;
		bool flag = (bool)e.OldValue;
		if ((bool)e.NewValue)
		{
			headReNameTextBox.Focus();
			headReNameTextBox.SelectAll();
		}
		if (flag)
		{
			BindingExpression bindingExpression = headReNameTextBox.GetBindingExpression(TextBox.TextProperty);
			bindingExpression.UpdateSource();
		}
	}

	public HeadReNameTextBox()
	{
		KeyDown += HeadReNameTextBox_KeyDown;
		LostFocus += HeadReNameTextBox_LostFocus;
		ContextMenu = null;
	}

	private void HeadReNameTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		IsReName = false;
	}

	private void HeadReNameTextBox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			IsReName = false;
		}
	}
}
