using System.Windows;
using System.Windows.Controls.Primitives;

namespace SunEyeVision.PropertyGrid.Controls;

public class TextToogleButton : ToggleButton
{
	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(ToggleButton), new PropertyMetadata(""));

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
}
