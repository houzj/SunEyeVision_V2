using System.Windows;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.PropertyGrid.Controls;

public class SwitchPropertyEditor : PropertyEditorBase
{
	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		return new BoolEditor
		{
			IsEnabled = !propertyItem.IsReadOnly
		};
	}

	public override DependencyProperty GetDependencyProperty()
	{
		return BoolEditor.BoolProperty;
	}
}
