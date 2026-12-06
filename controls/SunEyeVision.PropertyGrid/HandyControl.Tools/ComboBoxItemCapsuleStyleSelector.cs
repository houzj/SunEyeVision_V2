using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.PropertyGrid.Tools;

public class ComboBoxItemCapsuleStyleSelector : StyleSelector
{
	public override Style SelectStyle(object item, DependencyObject container)
	{
		ComboBox parent;
		if (container is ComboBoxItem comboBoxItem && (parent = VisualHelper.GetParent<ComboBox>(comboBoxItem)) != null)
		{
			int count = parent.Items.Count;
			if (count == 1)
			{
				return HResourceHelper.GetResourceInternal<Style>("ComboBoxItemCapsuleSingle");
			}
			int num = parent.ItemContainerGenerator.IndexFromContainer(comboBoxItem);
			return (num == 0) ? HResourceHelper.GetResourceInternal<Style>("ComboBoxItemCapsuleHorizontalFirst") : HResourceHelper.GetResourceInternal<Style>((num == count - 1) ? "ComboBoxItemCapsuleHorizontalLast" : "ComboBoxItemCapsuleDefault");
		}
		return null;
	}
}
