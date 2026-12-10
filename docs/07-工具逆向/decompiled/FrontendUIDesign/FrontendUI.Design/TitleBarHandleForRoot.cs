using System.Windows;
using FrontendUI.Design.Extension;

namespace FrontendUI.Design;

public class TitleBarHandleForRoot : TitleBarHandle
{
	static TitleBarHandleForRoot()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(TitleBarHandleForRoot));
	}
}
