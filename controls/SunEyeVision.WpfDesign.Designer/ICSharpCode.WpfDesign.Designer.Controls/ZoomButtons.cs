using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class ZoomButtons : RangeBase
{
	private const double ZoomFactor = 1.1;

	static ZoomButtons()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ZoomButtons), new FrameworkPropertyMetadata(typeof(ZoomButtons)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ButtonBase buttonBase = (ButtonBase)Template.FindName("uxPlus", this);
		ButtonBase buttonBase2 = (ButtonBase)Template.FindName("uxMinus", this);
		ButtonBase buttonBase3 = (ButtonBase)Template.FindName("uxReset", this);
		ButtonBase buttonBase4 = (ButtonBase)Template.FindName("ux100Percent", this);
		if (buttonBase != null)
		{
			buttonBase.Click += OnZoomInClick;
		}
		if (buttonBase2 != null)
		{
			buttonBase2.Click += OnZoomOutClick;
		}
		if (buttonBase3 != null)
		{
			buttonBase3.Click += OnResetClick;
		}
		if (buttonBase4 != null)
		{
			buttonBase4.Click += On100PercentClick;
		}
	}

	private void OnZoomInClick(object sender, EventArgs e)
	{
		SetCurrentValue(RangeBase.ValueProperty, ZoomScrollViewer.RoundToOneIfClose(Value * 1.1));
	}

	private void OnZoomOutClick(object sender, EventArgs e)
	{
		SetCurrentValue(RangeBase.ValueProperty, ZoomScrollViewer.RoundToOneIfClose(Value / 1.1));
	}

	private void OnResetClick(object sender, EventArgs e)
	{
		SetCurrentValue(RangeBase.ValueProperty, 1.0);
	}

	private void On100PercentClick(object sender, EventArgs e)
	{
		ZoomControl zoomControl = this.TryFindParent<ZoomControl>();
		if (zoomControl == null || zoomControl.Content == null)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)zoomControl.Content).ActualWidth;
		double actualHeight = ((FrameworkElement)zoomControl.Content).ActualHeight;
		double actualWidth2 = zoomControl.ActualWidth;
		double actualHeight2 = zoomControl.ActualHeight;
		if (actualWidth > actualWidth2 || actualHeight > actualHeight2)
		{
			double num = actualWidth / actualWidth2;
			double num2 = actualHeight / actualHeight2;
			if (num > num2)
			{
				SetCurrentValue(RangeBase.ValueProperty, (actualWidth2 - 20.0) / actualWidth);
			}
			else
			{
				SetCurrentValue(RangeBase.ValueProperty, (actualHeight2 - 20.0) / actualHeight);
			}
		}
	}
}
