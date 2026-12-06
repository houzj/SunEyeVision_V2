using System.Windows.Controls;

namespace SunEyeVision.PropertyGrid.Controls;

public class PropertyItemsControl : ListBox
{
	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is PropertyItem;
	}

	public PropertyItemsControl()
	{
		VirtualizingPanel.SetIsVirtualizingWhenGrouping(this, value: true);
		VirtualizingPanel.SetScrollUnit(this, ScrollUnit.Pixel);
	}
}
