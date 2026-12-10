using System.Windows;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class CellAlignEditor : PropertyEditorBase
{
	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		return new CellAlignEditorPanel();
	}

	public override DependencyProperty GetDependencyProperty()
	{
		return CellAlignEditorPanel.CellAlignProperty;
	}
}
