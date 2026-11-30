using System.Windows;

namespace SunEyeVision.SourceCommon.Controls.PropertyGrid.Editors;

public class PropertyGridEditorTimeSpanUpDown : TimeSpanUpDown
{
	static PropertyGridEditorTimeSpanUpDown()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PropertyGridEditorTimeSpanUpDown), new FrameworkPropertyMetadata(typeof(PropertyGridEditorTimeSpanUpDown)));
	}
}
