using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.FrontendUI.Design.Helper;

internal static class DesignerHelper
{
	internal static bool IsInDesignMode(this FrameworkElement control)
	{
		return control != null && DesignerProperties.GetIsInDesignMode(control);
	}
}
