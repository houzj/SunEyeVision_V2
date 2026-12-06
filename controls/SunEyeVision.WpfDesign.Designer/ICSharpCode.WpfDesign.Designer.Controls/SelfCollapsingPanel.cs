using System.Windows;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class SelfCollapsingPanel : CollapsiblePanel
{
	public static readonly DependencyProperty CanCollapseProperty = DependencyProperty.Register("CanCollapse", typeof(bool), typeof(SelfCollapsingPanel), new FrameworkPropertyMetadata(SharedInstances.BoxedFalse, OnCanCollapseChanged));

	public bool CanCollapse
	{
		get
		{
			return (bool)GetValue(CanCollapseProperty);
		}
		set
		{
			SetValue(CanCollapseProperty, value);
		}
	}

	private bool HeldOpenByMouse => IsMouseOver || IsMouseCaptureWithin;

	private static void OnCanCollapseChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SelfCollapsingPanel selfCollapsingPanel = (SelfCollapsingPanel)d;
		if ((bool)e.NewValue)
		{
			if (!selfCollapsingPanel.HeldOpenByMouse)
			{
				selfCollapsingPanel.IsCollapsed = true;
			}
		}
		else
		{
			selfCollapsingPanel.IsCollapsed = false;
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		if (CanCollapse && !HeldOpenByMouse)
		{
			IsCollapsed = true;
		}
	}

	protected override void OnLostMouseCapture(MouseEventArgs e)
	{
		base.OnLostMouseCapture(e);
		if (CanCollapse && !HeldOpenByMouse)
		{
			IsCollapsed = true;
		}
	}
}
