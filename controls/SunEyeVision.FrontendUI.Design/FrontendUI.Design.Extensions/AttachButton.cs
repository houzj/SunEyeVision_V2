using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.FrontendUI.Design.Extensions;

public class AttachButton : Button
{
	static AttachButton()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(AttachButton), new FrameworkPropertyMetadata(typeof(AttachButton)));
	}
}
