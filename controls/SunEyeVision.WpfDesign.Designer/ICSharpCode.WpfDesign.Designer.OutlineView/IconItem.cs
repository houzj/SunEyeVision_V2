using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign.Designer.OutlineView;

public class IconItem : Control
{
	public static readonly DependencyProperty IconProperty;

	public static readonly DependencyProperty TextProperty;

	public ImageSource Icon
	{
		get
		{
			return (ImageSource)GetValue(IconProperty);
		}
		set
		{
			SetValue(IconProperty, value);
		}
	}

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

	static IconItem()
	{
		IconProperty = DependencyProperty.Register("Icon", typeof(ImageSource), typeof(IconItem));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(IconItem));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(IconItem), new FrameworkPropertyMetadata(typeof(IconItem)));
	}
}
