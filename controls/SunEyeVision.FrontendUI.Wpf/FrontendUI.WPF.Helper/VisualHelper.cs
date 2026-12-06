using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using SunEyeVision.FrontendUI.Wpf.Controls;

namespace SunEyeVision.FrontendUI.Wpf.Helper;

public class VisualHelper
{
	public static DependencyObject FindVisualTreeRoot(DependencyObject initial)
	{
		DependencyObject dependencyObject = initial;
		DependencyObject result = initial;
		while (dependencyObject != null)
		{
			result = dependencyObject;
			dependencyObject = ((!(dependencyObject is Visual) && !(dependencyObject is Visual3D)) ? LogicalTreeHelper.GetParent(dependencyObject) : VisualTreeHelper.GetParent(dependencyObject));
		}
		return result;
	}

	public static RootControl FindVisualTreeFrontendRoot(DependencyObject initial)
	{
		DependencyObject dependencyObject = initial;
		RootControl result = null;
		while (dependencyObject != null)
		{
			dependencyObject = ((!(dependencyObject is Visual) && !(dependencyObject is Visual3D)) ? LogicalTreeHelper.GetParent(dependencyObject) : VisualTreeHelper.GetParent(dependencyObject));
			if (dependencyObject is RootControl)
			{
				return dependencyObject as RootControl;
			}
		}
		return result;
	}
}
