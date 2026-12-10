using System.Windows;
using FrontendUI.Design.Extension;

namespace FrontendUI.Design.Extensions;

public class SplitButton : AttachButton
{
	static SplitButton()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(SplitButton));
	}
}
