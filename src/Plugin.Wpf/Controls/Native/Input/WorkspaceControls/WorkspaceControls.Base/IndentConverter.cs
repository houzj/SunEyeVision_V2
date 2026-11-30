using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern;

using SunEyeVision.Plugin.Wpf.Native.Display.PresentationControls.Core.Utilities;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.Base;

/// <summary>
/// TreeViewItem的缩进值计算
/// </summary>
internal class IndentConverter : IValueConverter
{
	private const double c_IndentSize = 15.0;

	public object Convert(object o, Type type, object parameter, CultureInfo culture)
	{
		int num = -1;
		if (o is FrameworkElement source)
		{
			FrameworkElement? parent = ParentOf(source);
			// 原件用 WindowUtilities 的 GetParent<T>() 扩展；本机无该程序集，按可视树优先、
			// 逻辑树兜底就地实现，并在到达根时终止（原件假定树完整，这里不制造空引用）。
			while (parent is not null && parent is not TreeView)
			{
				if (parent is TreeViewItem)
				{
					num++;
				}
				parent = ParentOf(parent);
			}
		}
		num = ((num >= 0) ? num : 0);
		return new Thickness((double)num * 15.0, 0.0, 0.0, 0.0);
	}

	private static FrameworkElement? ParentOf(FrameworkElement child)
		=> VisualTreeHelper.GetParent(child) as FrameworkElement
		   ?? LogicalTreeHelper.GetParent(child) as FrameworkElement;

	public object ConvertBack(object o, Type type, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
