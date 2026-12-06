using System.Windows;
using System.Windows.Controls.Primitives;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class DragRepeatButton : RepeatButton
{
	public static readonly DependencyProperty IsDraggingProperty = DependencyProperty.Register("IsDragging", typeof(bool), typeof(DragRepeatButton));

	public bool IsDragging
	{
		get
		{
			return (bool)GetValue(IsDraggingProperty);
		}
		set
		{
			SetValue(IsDraggingProperty, value);
		}
	}
}
