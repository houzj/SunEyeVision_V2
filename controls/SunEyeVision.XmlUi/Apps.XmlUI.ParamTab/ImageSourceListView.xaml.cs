using System;
using System.Windows.Controls;
using System.Windows.Input;

namespace SunEyeVision.XmlUi.ParamTab;

/// <summary>
/// 图像拼接标定的「图像来源」列表视图。
///
/// 原厂：<c>IMVSImgStitchCalibModuControl.ImageSourceListView</c>
/// （artifacts/decomp/stitch/control/IMVSImgStitchCalibModuControl/ImageSourceListView.xaml:1-41、
/// ImageSourceListView.xaml.cs:8-28）。数据上下文是 IMVSImgStitchCalibModuDynamicIO（模板绑定 ImageSourceContainerA.BridgeObjA）。
/// 这里只承接原厂的滚轮步进：半格跳动，滚到边界才接管事件。
/// </summary>
public partial class ImageSourceListView : UserControl
{
	public ImageSourceListView()
	{
		InitializeComponent();
	}

	public void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			double num = Math.Abs(e.Delta / 2);
			double num2 = ((e.Delta <= 0) ? Math.Min(scrollViewer.ScrollableHeight, scrollViewer.VerticalOffset + num) : Math.Max(0.0, scrollViewer.VerticalOffset - num));
			if (num2 != scrollViewer.VerticalOffset)
			{
				scrollViewer.ScrollToVerticalOffset(num2);
				e.Handled = true;
			}
		}
	}
}
