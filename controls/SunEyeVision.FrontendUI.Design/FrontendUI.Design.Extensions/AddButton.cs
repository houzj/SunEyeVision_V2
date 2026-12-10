using System.Windows;
using SunEyeVision.PcUi.App.Common;
using SunEyeVision.FrontendUI.Design.Extension;

namespace SunEyeVision.FrontendUI.Design.Extensions;

internal class AddButton : SuperImageButton
{
	static AddButton()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(AddButton));
	}
}
