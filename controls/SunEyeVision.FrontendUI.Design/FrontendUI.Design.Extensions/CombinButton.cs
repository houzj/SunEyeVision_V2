using System.Windows;
using SunEyeVision.FrontendUI.Design.Extension;

namespace SunEyeVision.FrontendUI.Design.Extensions;

public class CombinButton : AttachButton
{
	static CombinButton()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(CombinButton));
	}
}
