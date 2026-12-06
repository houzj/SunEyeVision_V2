using System.Windows;
using System.Windows.Data;
using SunEyeVision.PropertyGrid.Tools;

namespace SunEyeVision.PropertyGrid.Controls;

public class ReadOnlyTextPropertyEditor : PropertyEditorBase
{
	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		return new NormalTextBoxEditor
		{
			IsEnabled = false
		};
	}

	public override DependencyProperty GetDependencyProperty()
	{
		return NormalTextBoxEditor.TextProperty;
	}

	protected override IValueConverter GetConverter(PropertyItem propertyItem)
	{
		return HResourceHelper.GetResourceInternal<IValueConverter>("Object2StringConverter");
	}
}
