using System.Windows;
using System.Windows.Data;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.PropertyGrid.Converts;

namespace SunEyeVision.PropertyGrid.Controls;

public class SizePropertyEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Insert;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		SizeEditorControl sizeEditorControl = new SizeEditorControl();
		Binding binding = new Binding(propertyItem.PropertyName)
		{
			NotifyOnValidationError = true,
			Source = propertyItem.DataSourceObj,
			Converter = GetConverter(propertyItem),
			Mode = BindingMode.TwoWay
		};
		ValidateRuleCheck(propertyItem, binding, sizeEditorControl);
		sizeEditorControl.SetBinding(SizeEditorControl.SizeProperty, binding);
		sizeEditorControl.SetBinding(UIElement.IsEnabledProperty, new Binding("IsReadOnly")
		{
			Source = propertyItem,
			Converter = new AntiBoolToConverter(),
			Mode = BindingMode.TwoWay
		});
		return sizeEditorControl;
	}
}
