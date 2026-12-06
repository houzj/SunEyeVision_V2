using System.Windows;
using System.Windows.Controls.Primitives;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class EnumButton : ToggleButton
{
	public static readonly DependencyProperty ValueProperty;

	public object Value
	{
		get
		{
			return GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	static EnumButton()
	{
		ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(EnumButton));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(EnumButton), new FrameworkPropertyMetadata(typeof(EnumButton)));
	}
}
