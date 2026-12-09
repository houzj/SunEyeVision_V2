using System.Windows;
using System.Windows.Controls;
using Frontend.Interface;

namespace FrontendUI.Design.Editors;

public class InsOutputDicTreeDataTemplateSelector : DataTemplateSelector
{
	public override DataTemplate SelectTemplate(object item, DependencyObject container)
	{
		FrameworkElement frameworkElement = container as FrameworkElement;
		if (item is IHikApp)
		{
			return frameworkElement.FindResource("App") as DataTemplate;
		}
		if (item is IIns)
		{
			return frameworkElement.FindResource("InsWithOutputDic") as DataTemplate;
		}
		if (item is IParamObject)
		{
			return frameworkElement.FindResource("OutputDic") as DataTemplate;
		}
		return null;
	}
}
