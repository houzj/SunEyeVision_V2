using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SunEyeVision.SourceCommon.PcUI.Common;

public class HorizontalScrollViewer : ScrollViewer
{
	public static readonly DependencyProperty BarVerticalAlignmentProperty;

	public VerticalAlignment BarVerticalAlignment
	{
		get
		{
			return (VerticalAlignment)GetValue(BarVerticalAlignmentProperty);
		}
		set
		{
			SetValue(BarVerticalAlignmentProperty, value);
		}
	}

	static HorizontalScrollViewer()
	{
		BarVerticalAlignmentProperty = DependencyProperty.Register("BarVerticalAlignment", typeof(VerticalAlignment), typeof(HorizontalScrollViewer), new PropertyMetadata(VerticalAlignment.Bottom));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(HorizontalScrollViewer), new FrameworkPropertyMetadata(typeof(HorizontalScrollViewer)));
	}

	public HorizontalScrollViewer()
	{
		PreviewMouseWheel += ScrollViewer_PreviewMouseWheel;
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			double num = Math.Abs(e.Delta / 2);
			double num2 = 0.0;
			num2 = ((e.Delta <= 0) ? Math.Min(scrollViewer.ScrollableWidth, scrollViewer.HorizontalOffset + num) : Math.Max(0.0, scrollViewer.HorizontalOffset - num));
			if (num2 != scrollViewer.HorizontalOffset)
			{
				scrollViewer.ScrollToHorizontalOffset(num2);
				e.Handled = true;
			}
		}
	}
}
