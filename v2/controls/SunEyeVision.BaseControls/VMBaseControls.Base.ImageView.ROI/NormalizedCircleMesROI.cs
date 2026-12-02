using System;
using System.Windows;
using System.Windows.Data;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.BaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(INormalizedCircleMesROI))]
public class NormalizedCircleMesROI : CircleMesROI
{
	public NormalizedCircleMesROI()
	{
		Uri resourceLocator = new Uri("/SunEyeVision.BaseControls;component/Base/ImageView/NormalizedROI/NormalizedCircleMesROI/NormalizedCircleMesROIStyle.xaml", UriKind.Relative);
		ResourceDictionary resourceDictionary = (ResourceDictionary)Application.LoadComponent(resourceLocator);
		SetBinding(CircleMesROI.CircleRadiusProperty, resourceDictionary["RadiusBinding"] as BindingBase);
		SetBinding(CircleMesROI.CircleCenterPointProperty, resourceDictionary["CenterPointBinding"] as BindingBase);
	}
}
