using System.Windows;
using Apps.PcUI.Common;
using FrontendUI.Design.Extension;

namespace FrontendUI.Design.Extensions;

internal class AddButton : SuperImageButton
{
	static AddButton()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(AddButton));
	}
}
