using System.Windows;
using System.Windows.Controls;
using SunEyeVision.FrontendUI.Design.Extension;

namespace SunEyeVision.FrontendUI.Design.Extensions;

public class SelectedRectangle : Control
{
	public static readonly DependencyProperty StateProperty;

	public SelectedRectangleState State
	{
		get
		{
			return (SelectedRectangleState)GetValue(StateProperty);
		}
		set
		{
			SetValue(StateProperty, value);
		}
	}

	static SelectedRectangle()
	{
		StateProperty = DependencyProperty.Register("State", typeof(SelectedRectangleState), typeof(SelectedRectangle), new PropertyMetadata(SelectedRectangleState.Copy));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(SelectedRectangle));
	}
}
