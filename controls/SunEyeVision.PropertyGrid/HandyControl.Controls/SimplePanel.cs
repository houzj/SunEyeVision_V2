using System;
using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.PropertyGrid.Controls;

public class SimplePanel : Panel
{
	protected override Size MeasureOverride(Size constraint)
	{
		Size result = default;
		foreach (UIElement internalChild in InternalChildren)
		{
			if (internalChild != null)
			{
				internalChild.Measure(constraint);
				result.Width = Math.Max(result.Width, internalChild.DesiredSize.Width);
				result.Height = Math.Max(result.Height, internalChild.DesiredSize.Height);
			}
		}
		return result;
	}

	protected override Size ArrangeOverride(Size arrangeSize)
	{
		foreach (UIElement internalChild in InternalChildren)
		{
			internalChild?.Arrange(new Rect(arrangeSize));
		}
		return arrangeSize;
	}
}
