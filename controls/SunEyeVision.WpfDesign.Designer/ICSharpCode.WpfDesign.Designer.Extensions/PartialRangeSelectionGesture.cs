using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
///
/// </summary>
internal class PartialRangeSelectionGesture : RangeSelectionGesture
{
	public PartialRangeSelectionGesture(DesignItem container)
		: base(container)
	{
	}

	protected override ICollection<DesignItem> GetChildDesignItemsInContainer(Geometry geometry)
	{
		HashSet<DesignItem> resultItems = new HashSet<DesignItem>();
		ViewService viewService = container.Services.View;
		HitTestFilterCallback filterCallback = (DependencyObject potentialHitTestTarget) =>
		{
			if (potentialHitTestTarget is FrameworkElement frameworkElement && (frameworkElement.ActualWidth == 0.0 || frameworkElement.ActualHeight == 0.0))
			{
				DependencyObject dependencyObject = frameworkElement;
				DesignItem designItem = null;
				while (dependencyObject != null)
				{
					designItem = viewService.GetModel(dependencyObject);
					if (designItem != null)
					{
						break;
					}
					dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
				}
				if (designItem != container)
				{
					resultItems.Add(designItem);
					return HitTestFilterBehavior.ContinueSkipChildren;
				}
			}
			return HitTestFilterBehavior.Continue;
		};
		HitTestResultCallback resultCallback = (HitTestResult result) =>
		{
			if (((GeometryHitTestResult)result).IntersectionDetail == IntersectionDetail.FullyInside || (Mouse.RightButton == MouseButtonState.Pressed && ((GeometryHitTestResult)result).IntersectionDetail == IntersectionDetail.Intersects))
			{
				DependencyObject dependencyObject = result.VisualHit;
				DesignItem designItem = null;
				while (dependencyObject != null)
				{
					designItem = viewService.GetModel(dependencyObject);
					if (designItem != null)
					{
						break;
					}
					dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
				}
				if (designItem != container)
				{
					resultItems.Add(designItem);
				}
			}
			return HitTestResultBehavior.Continue;
		};
		VisualTreeHelper.HitTest(container.View, filterCallback, resultCallback, new GeometryHitTestParameters(geometry));
		return resultItems;
	}
}
