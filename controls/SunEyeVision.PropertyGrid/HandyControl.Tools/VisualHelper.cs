using System;
using System.Collections;
using System.Linq;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace SunEyeVision.PropertyGrid.Tools;

public static class VisualHelper
{
	internal static VisualStateGroup TryGetVisualStateGroup(DependencyObject d, string groupName)
	{
		FrameworkElement implementationRoot = GetImplementationRoot(d);
		if (implementationRoot == null)
		{
			return null;
		}
		IList visualStateGroups = VisualStateManager.GetVisualStateGroups(implementationRoot);
		return (visualStateGroups != null) ? visualStateGroups.OfType<VisualStateGroup>().FirstOrDefault((VisualStateGroup group) => string.CompareOrdinal(groupName, group.Name) == 0) : null;
	}

	internal static FrameworkElement GetImplementationRoot(DependencyObject d)
	{
		return (1 == VisualTreeHelper.GetChildrenCount(d)) ? (VisualTreeHelper.GetChild(d, 0) as FrameworkElement) : null;
	}

	public static T GetChild<T>(DependencyObject d) where T : DependencyObject
	{
		if (d == null)
		{
			return null;
		}
		if (d is T result)
		{
			return result;
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(d, i);
			T child2 = GetChild<T>(child);
			if (child2 != null)
			{
				return child2;
			}
		}
		return null;
	}

	public static T GetParent<T>(DependencyObject d) where T : DependencyObject
	{
		T result = null;
		if (d != null)
		{
			DependencyObject parent = VisualTreeHelper.GetParent(d);
			while (parent != null)
			{
				if (!(parent is T result2))
				{
					parent = VisualTreeHelper.GetParent(parent);
					continue;
				}
				return result2;
			}
		}
		return result;
	}

	public static IntPtr GetHandle(this Visual visual)
	{
		return (PresentationSource.FromVisual(visual) as HwndSource)?.Handle ?? IntPtr.Zero;
	}

	internal static void HitTestVisibleElements(Visual visual, HitTestResultCallback resultCallback, HitTestParameters parameters)
	{
		VisualTreeHelper.HitTest(visual, ExcludeNonVisualElements, resultCallback, parameters);
	}

	private static HitTestFilterBehavior ExcludeNonVisualElements(DependencyObject potentialHitTestTarget)
	{
		if (!(potentialHitTestTarget is Visual))
		{
			return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
		}
		if (!(potentialHitTestTarget is UIElement uIElement) || (uIElement.IsVisible && uIElement.IsEnabled))
		{
			return HitTestFilterBehavior.Continue;
		}
		return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
	}
}
