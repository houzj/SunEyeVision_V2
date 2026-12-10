using System.Windows;
using SunEyeVision.FrontendUI.Design.Extension;

namespace SunEyeVision.FrontendUI.Design;

public class TitleBarHandleForRoot : TitleBarHandle
{
	static TitleBarHandleForRoot()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(TitleBarHandleForRoot));
	}
}
