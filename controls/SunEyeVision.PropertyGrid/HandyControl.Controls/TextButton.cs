using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.PropertyGrid.Controls;

public class TextButton : Button
{
	private Button _clickBtn;

	private Button _deleteBtn;

	public static readonly DependencyProperty TextProperty;

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public new event RoutedEventHandler ClickEvent;

	public event RoutedEventHandler DeleteClickEvent;

	static TextButton()
	{
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(TextButton), new PropertyMetadata(""));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TextButton), new FrameworkPropertyMetadata(typeof(TextButton)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ControlTemplate template = Template;
		_clickBtn = (Button)template.FindName("PART_ClickBtn", this);
		_clickBtn.Click += _clickBtn_Click;
		_deleteBtn = (Button)template.FindName("PART_deleteBtn", this);
		_deleteBtn.Click += _deleteBtn_Click;
	}

	private void _deleteBtn_Click(object sender, RoutedEventArgs e)
	{
		DeleteClickEvent?.Invoke(sender, e);
	}

	private void _clickBtn_Click(object sender, RoutedEventArgs e)
	{
		if (ClickEvent != null)
		{
			ClickEvent(sender, e);
		}
	}
}
