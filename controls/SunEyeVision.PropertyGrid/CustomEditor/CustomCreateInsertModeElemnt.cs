using System.Windows;
using System.Windows.Controls;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.PropertyGrid.CustomEditor;

public class CustomCreateInsertModeElemnt : CustomCreateElementBase, ICreateElement
{
	public CustomCreateInsertModeElemnt(CustomEditorBase customEditorBase)
		: base(customEditorBase)
	{
	}

	public FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		Grid grid = new Grid
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			MaxHeight = 200.0
		};
		FrameworkElement frameworkElement = CustomEditorA.CustomEditUI(propertyItem);
		if (frameworkElement != null)
		{
			grid.Children.Add(frameworkElement);
		}
		return grid;
	}
}
