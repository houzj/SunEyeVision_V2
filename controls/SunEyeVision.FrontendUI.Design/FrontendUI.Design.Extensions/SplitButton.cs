using System.Windows;
using SunEyeVision.FrontendUI.Design.Extension;

namespace SunEyeVision.FrontendUI.Design.Extensions;

public class SplitButton : AttachButton
{
	static SplitButton()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(SplitButton));
	}
}
