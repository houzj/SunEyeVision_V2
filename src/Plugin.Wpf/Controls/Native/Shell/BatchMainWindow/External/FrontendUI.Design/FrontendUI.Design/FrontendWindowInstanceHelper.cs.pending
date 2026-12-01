using System.Windows;
using FrontendUI.Design.Common;

namespace FrontendUI.Design;

public static class FrontendWindowInstanceHelper
{
	public static EditFrontendWindow CurFrontendWindow;

	public static FrontendEdit GetParentFrontendWindow(FrameworkElement fe)
	{
		if (fe is FrontendEdit result)
		{
			return result;
		}
		return CommonMethod.FindVisualParent<FrontendEdit>(fe);
	}

	public static EditFrontendWindow GetFrontendWindow()
	{
		return CurFrontendWindow;
	}
}
