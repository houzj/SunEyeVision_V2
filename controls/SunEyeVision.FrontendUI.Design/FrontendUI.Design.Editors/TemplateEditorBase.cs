using System;
using System.Windows;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class TemplateEditorBase : PropertyEditorBase
{
	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		throw new NotImplementedException();
	}

	public override DependencyProperty GetDependencyProperty()
	{
		throw new Exception("不需要");
	}
}
