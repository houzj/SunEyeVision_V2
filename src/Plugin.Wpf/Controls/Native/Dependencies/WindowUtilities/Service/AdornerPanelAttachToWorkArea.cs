using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public class AdornerPanelAttachToWorkArea : AdornerPanel
{
	public AdornerPanelAttachToWorkArea()
	{
		ClipToBounds = true;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		if (AdornedElement != null)
		{
			foreach (DependencyObject internalChild in InternalChildren)
			{
				if (internalChild is UIElement uIElement)
				{
					uIElement.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				}
			}
			FrameworkElement frameworkElement = ((WorkAreaElement == null) ? Parent : WorkAreaElement) as FrameworkElement;
			return new Size(frameworkElement.ActualWidth, frameworkElement.ActualHeight);
		}
		return base.MeasureOverride(availableSize);
	}
}
