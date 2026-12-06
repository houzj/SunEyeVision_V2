// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/ItemTemplateSelector.cs:1-24
//   显示对象行按「是否与 IO 关联」选模板：未关联用可编辑类型行的模板，已关联用只读关联信息模板。
using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.DynamicObjectConfigControl;

public class ItemTemplateSelector : DataTemplateSelector
{
	public DataTemplate FirstTemplate { get; set; }

	public DataTemplate SecondTemplate { get; set; }

	public override DataTemplate SelectTemplate(object item, DependencyObject container)
	{
		if (item is DisplayObjectDecorate displayObjectDecorate)
		{
			if (!displayObjectDecorate.IsDisplayForIO)
			{
				return FirstTemplate;
			}
			return SecondTemplate;
		}
		return base.SelectTemplate(item, container);
	}
}
