using System.Windows;
using System.Windows.Data;
using SunEyeVision.PropertyGrid.CustomEditor;

namespace SunEyeVision.PropertyGrid.Controls;

public class ColorPickerPropertyEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Insert;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		ColorPickerShow colorPickerShow = new ColorPickerShow
		{
			IsEnabled = !propertyItem.IsReadOnly
		};
		Binding binding = new Binding(propertyItem.PropertyName)
		{
			Source = propertyItem.DataSourceObj,
			Converter = GetConverter(propertyItem),
			Mode = BindingMode.TwoWay
		};
		colorPickerShow.SetBinding(ColorPickerShow.BrushProperty, binding);
		return colorPickerShow;
	}
}
