using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlUi.ModuleControls;

/// <summary>
/// 颜色范围横向列表视图（原厂 IMVSColorExtractModuControl.UserScrollView 与
/// IMVSColorSegmentModuControl.UserScrollView，两份实现一致，合并为一个控件）。
/// 仅依赖 <see cref="IColorRangeItem"/>，颜色抽取与颜色分割两个参数页共用。
/// </summary>
public partial class ColorRangeScrollView : UserControl
{
	public ColorRangeScrollView()
	{
		InitializeComponent();
	}

	private void AddExtractRange_Click(object sender, RoutedEventArgs e)
	{
		sv.ScrollToRightEnd();
	}

	private void OnMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (e.Delta > 0)
		{
			((ScrollViewer)sender).LineLeft();
			((ScrollViewer)sender).LineLeft();
		}
		else
		{
			((ScrollViewer)sender).LineRight();
			((ScrollViewer)sender).LineRight();
		}
		e.Handled = true;
	}

	private void OnMouse_Enter(object sender, MouseEventArgs e)
	{
		if (((FrameworkElement)sender).DataContext is IColorRangeItem item)
		{
			item.CanDelete = true;
		}
	}

	private void OnMouse_Leave(object sender, MouseEventArgs e)
	{
		if (((FrameworkElement)sender).DataContext is IColorRangeItem item)
		{
			item.CanDelete = false;
		}
	}
}
