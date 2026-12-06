using System.Windows;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class RotateThumb : DesignerThumb
{
	static RotateThumb()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RotateThumb), new FrameworkPropertyMetadata(typeof(RotateThumb)));
	}

	public RotateThumb()
	{
		ThumbVisible = true;
	}
}
