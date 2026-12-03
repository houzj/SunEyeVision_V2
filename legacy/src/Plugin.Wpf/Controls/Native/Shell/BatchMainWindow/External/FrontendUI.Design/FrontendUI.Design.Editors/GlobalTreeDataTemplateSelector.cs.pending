using System.Windows;
using System.Windows.Controls;
using Frontend.Interface;

namespace FrontendUI.Design.Editors;

public class GlobalTreeDataTemplateSelector : DataTemplateSelector
{
	public override DataTemplate SelectTemplate(object item, DependencyObject container)
	{
		FrameworkElement frameworkElement = container as FrameworkElement;
		if (item is IGlobalParam)
		{
			return frameworkElement.FindResource("GlobalParamContainer") as DataTemplate;
		}
		if (item is IHierarchicalItemModel)
		{
			return frameworkElement.FindResource("SubParamName") as DataTemplate;
		}
		return null;
	}
}
