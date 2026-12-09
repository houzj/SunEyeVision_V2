using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class InsTreeDataTemplateSelector : DataTemplateSelector
{
	public override DataTemplate SelectTemplate(object item, DependencyObject container)
	{
		FrameworkElement frameworkElement = container as FrameworkElement;
		if (item is ISevApp)
		{
			return frameworkElement.FindResource("App") as DataTemplate;
		}
		if (item is IIns)
		{
			return frameworkElement.FindResource("Ins") as DataTemplate;
		}
		return null;
	}
}
