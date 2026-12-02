using System.Windows;
using System.Windows.Controls;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.BaseControls;

public class AdditionWTemplateSelector : DataTemplateSelector
{
	public override DataTemplate SelectTemplate(object item, DependencyObject container)
	{
		if (Ioc.HotGet<IAdditionService>() != null)
		{
			Ioc.Get<IAdditionService>()?.AdditionResource(container.GetParent<IImageViewBox>(), ResourceType.imagebox);
			return (DataTemplate)(container as FrameworkElement).FindResource("WCustomPlotCanvas");
		}
		return null;
	}
}
