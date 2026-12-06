using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.PropertyGrid.Controls;

public class PlainTextPropertyEditor : PropertyEditorBase
{
	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		return new NormalTextBoxEditor
		{
			IsEnabled = !propertyItem.IsReadOnly
		};
	}

	public override DependencyProperty GetDependencyProperty()
	{
		return NormalTextBoxEditor.TextProperty;
	}

	public override UpdateSourceTrigger GetUpdateSourceTrigger(PropertyItem propertyItem)
	{
		return UpdateSourceTrigger.LostFocus;
	}
}
