using System.Windows;
using System.Windows.Controls;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Wpf;

public class AdditionRangeResultSelector : DataTemplateSelector
{
	public override DataTemplate SelectTemplate(object item, DependencyObject container)
	{
		if (Ioc.HotGet<IAdditionService>() != null)
		{
			Ioc.Get<IAdditionService>()?.AdditionResource(container.GetParent<ModuleResultView>(), ResourceType.resultView);
			return (DataTemplate)(container as FrameworkElement).FindResource("RangePanelTemplate");
		}
		return null;
	}
}
