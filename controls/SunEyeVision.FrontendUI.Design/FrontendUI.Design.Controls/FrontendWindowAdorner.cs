using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class FrontendWindowAdorner : Adorner
{
	private UIElement child;

	public UIElement Child
	{
		get
		{
			return child;
		}
		set
		{
			if (value == null)
			{
				RemoveVisualChild(child);
			}
			else
			{
				AddVisualChild(value);
			}
			child = value;
		}
	}

	protected override int VisualChildrenCount => 1;

	public FrontendWindowAdorner(UIElement adornedElement)
		: base(adornedElement)
	{
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		child?.Arrange(new Rect(finalSize));
		return finalSize;
	}

	protected override Visual GetVisualChild(int index)
	{
		if (index == 0 && child != null)
		{
			return child;
		}
		return base.GetVisualChild(index);
	}
}
