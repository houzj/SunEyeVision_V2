using System.Windows;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class AspectRatioControl : BaseControl, IAspectRatio
{
	public static readonly DependencyProperty AspectRatioProperty = DependencyProperty.Register("AspectRatio", typeof(double), typeof(AspectRatioControl), new PropertyMetadata(1.0));

	public double AspectRatio
	{
		get
		{
			return (double)GetValue(AspectRatioProperty);
		}
		set
		{
			SetValue(AspectRatioProperty, value);
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		Size = sizeInfo.NewSize;
	}
}
