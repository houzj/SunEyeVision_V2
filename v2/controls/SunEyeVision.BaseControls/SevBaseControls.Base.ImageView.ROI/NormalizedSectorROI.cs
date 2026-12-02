using System;
using System.Windows;
using System.Windows.Data;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.BaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(INormalizedSectorROI))]
public class NormalizedSectorROI : SectorROI
{
	public NormalizedSectorROI()
	{
		Uri resourceLocator = new Uri("/SunEyeVision.BaseControls;component/Base/ImageView/NormalizedROI/NormalizedSectorROI/NormalizedSectorROIStyle.xaml", UriKind.Relative);
		ResourceDictionary resourceDictionary = (ResourceDictionary)Application.LoadComponent(resourceLocator);
		SetBinding(SectorROI.MinRadiusProperty, resourceDictionary["MinRadiusBinding"] as BindingBase);
		SetBinding(SectorROI.CircleRadiusProperty, resourceDictionary["RadiusBinding"] as BindingBase);
		SetBinding(SectorROI.CircleCenterPointProperty, resourceDictionary["CenterPointBinding"] as BindingBase);
	}
}
