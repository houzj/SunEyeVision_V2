using System.Windows;
using Apps.UIHelper.Extern;

namespace VMBaseControls.Base.ImageView;

public class ROIItemsPage : ImageViewItemsPage
{
	public event ObjectEventHandler DrawSubstituteComplete;

	static ROIItemsPage()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ROIItemsPage), new FrameworkPropertyMetadata(typeof(ROIItemsPage)));
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return new ContainerItem();
	}

	internal void CompleteDrawSubstitute(object data)
	{
		DrawSubstituteComplete?.Invoke(this, new ObjectEventArgs
		{
			Param = data
		});
	}
}
