using System.Windows;
using System.Windows.Data;
using SunEyeVision.PropertyGrid.CustomEditor;

namespace SunEyeVision.PropertyGrid.Controls;

public class MarginPropertyEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Insert;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		FrameworkElement frameworkElement = ((!(propertyItem.PropertyName == "Margin")) ? ((FrameworkElement)new ThicknessEditor
		{
			IsEnabled = !propertyItem.IsReadOnly
		}) : ((FrameworkElement)new MarginEditor
		{
			IsEnabled = !propertyItem.IsReadOnly
		}));
		Binding binding = new Binding(propertyItem.PropertyName)
		{
			NotifyOnValidationError = true,
			Source = propertyItem.DataSourceObj,
			Converter = GetConverter(propertyItem),
			Mode = BindingMode.TwoWay
		};
		ValidateRuleCheck(propertyItem, binding, frameworkElement);
		if (propertyItem.PropertyName == "Margin")
		{
			frameworkElement.SetBinding(MarginEditor.MarginProperty, binding);
		}
		else
		{
			frameworkElement.SetBinding(ThicknessEditor.MarginProperty, binding);
		}
		return frameworkElement;
	}
}
