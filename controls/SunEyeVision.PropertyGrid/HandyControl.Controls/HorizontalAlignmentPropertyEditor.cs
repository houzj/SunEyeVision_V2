using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using SunEyeVision.PropertyGrid.Tools;

namespace SunEyeVision.PropertyGrid.Controls;

public class HorizontalAlignmentPropertyEditor : PropertyEditorBase
{
	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		return new ComboBox
		{
			Style = HResourceHelper.GetResourceInternal<Style>("ComboBoxCapsule"),
			ItemsSource = Enum.GetValues(propertyItem.PropertyType),
			ItemTemplateSelector = HResourceHelper.GetResourceInternal<DataTemplateSelector>("HorizontalAlignmentPathTemplateSelector"),
			HorizontalAlignment = HorizontalAlignment.Left,
			IsEnabled = !propertyItem.IsReadOnly
		};
	}

	public override DependencyProperty GetDependencyProperty()
	{
		return Selector.SelectedValueProperty;
	}
}
