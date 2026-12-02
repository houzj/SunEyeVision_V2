using System;
using System.Windows;
using System.Windows.Data;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.BaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(INormalizedCircleCaliperROI))]
public class NormalizedCircleCaliperROI : CircleCaliperROI
{
	public NormalizedCircleCaliperROI()
	{
		Uri resourceLocator = new Uri("/SunEyeVision.BaseControls;component/Base/ImageView/NormalizedROI/NormalizedCircleCaliperROI/NormalizedCircleCaliperROIStyle.xaml", UriKind.Relative);
		ResourceDictionary resourceDictionary = (ResourceDictionary)Application.LoadComponent(resourceLocator);
		SetBinding(CircleCaliperROI.CaliperWidthProperty, resourceDictionary["CaliperWidthBinding"] as BindingBase);
		SetBinding(CircleCaliperROI.CaliperHeightProperty, resourceDictionary["CaliperHeightBinding"] as BindingBase);
		SetBinding(CircleCaliperROI.CircleRadiusProperty, resourceDictionary["RadiusBinding"] as BindingBase);
		SetBinding(CircleCaliperROI.CircleCenterPointProperty, resourceDictionary["CenterPointBinding"] as BindingBase);
	}
}
