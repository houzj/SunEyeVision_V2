using System.Windows;
using System.Windows.Controls;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class GridBorder : Control
{
	public static readonly DependencyProperty IsPreviewProperty;

	public bool IsPreview
	{
		get
		{
			return (bool)GetValue(IsPreviewProperty);
		}
		set
		{
			SetValue(IsPreviewProperty, SharedInstances.Box(value));
		}
	}

	static GridBorder()
	{
		IsPreviewProperty = DependencyProperty.Register("IsPreview", typeof(bool), typeof(GridBorder), new PropertyMetadata(SharedInstances.BoxedFalse));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(GridBorder), new FrameworkPropertyMetadata(typeof(GridBorder)));
	}
}
