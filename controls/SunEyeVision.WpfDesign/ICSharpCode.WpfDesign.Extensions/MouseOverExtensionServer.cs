using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Applies an extension to the hovered components.
/// </summary>
public class MouseOverExtensionServer : DefaultExtensionServer, IDisposable
{
	private DesignItem _lastItem = null;

	/// <summary>
	/// Is called after the extension server is initialized and the Context property has been set.
	/// </summary>
	protected override void OnInitialized()
	{
		base.OnInitialized();
		if (Services.GetService<IDesignPanel>() is FrameworkElement)
		{
			((FrameworkElement)Services.DesignPanel).PreviewMouseMove += MouseOverExtensionServer_PreviewMouseMove;
			((FrameworkElement)Services.DesignPanel).MouseLeave += MouseOverExtensionServer_MouseLeave;
			Services.Selection.SelectionChanged += OnSelectionChanged;
		}
	}

	public void Dispose()
	{
		if (Services.GetService<IDesignPanel>() is FrameworkElement)
		{
			((FrameworkElement)Services.DesignPanel).PreviewMouseMove -= MouseOverExtensionServer_PreviewMouseMove;
			((FrameworkElement)Services.DesignPanel).MouseLeave -= MouseOverExtensionServer_MouseLeave;
			Services.Selection.SelectionChanged -= OnSelectionChanged;
		}
	}

	private void OnSelectionChanged(object sender, DesignItemCollectionEventArgs e)
	{
		ReapplyExtensions(e.Items);
	}

	private void MouseOverExtensionServer_MouseLeave(object sender, MouseEventArgs e)
	{
		if (_lastItem != null)
		{
			DesignItem lastItem = _lastItem;
			_lastItem = null;
			ReapplyExtensions(new DesignItem[1] { lastItem });
		}
	}

	private void MouseOverExtensionServer_PreviewMouseMove(object sender, MouseEventArgs e)
	{
		DesignItem element = null;
		VisualTreeHelper.HitTest((FrameworkElement)Services.DesignPanel, (DependencyObject potentialHitTestTarget) =>
		{
			if (potentialHitTestTarget is IAdornerLayer)
			{
				return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
			}
			if (Extension.GetDisableMouseOverExtensions(potentialHitTestTarget))
			{
				return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
			}
			DesignItem designItem = Services.Component.GetDesignItem(potentialHitTestTarget);
			if (designItem == null)
			{
				return HitTestFilterBehavior.ContinueSkipSelf;
			}
			if (!designItem.View.IsVisible)
			{
				return HitTestFilterBehavior.ContinueSkipSelf;
			}
			if (!designItem.IsCanMouseOverShowBorder())
			{
				return HitTestFilterBehavior.ContinueSkipSelf;
			}
			if (element == null || designItem.Parent == element)
			{
				element = designItem;
				return HitTestFilterBehavior.Continue;
			}
			for (DesignItem parent = designItem.Parent; parent != null; parent = parent.Parent)
			{
				if (parent.Parent == element)
				{
					element = designItem;
					return HitTestFilterBehavior.Continue;
				}
			}
			return HitTestFilterBehavior.Stop;
		}, (HitTestResult result) => HitTestResultBehavior.Stop, new PointHitTestParameters(e.GetPosition((FrameworkElement)Services.DesignPanel)));
		DesignItem lastItem = _lastItem;
		_lastItem = element;
		if (lastItem != null && lastItem != element)
		{
			ReapplyExtensions(new DesignItem[2] { lastItem, element });
		}
		else
		{
			ReapplyExtensions(new DesignItem[1] { element });
		}
	}

	/// <summary>
	/// Gets if the item is selected.
	/// </summary>
	public override bool ShouldApplyExtensions(DesignItem extendedItem)
	{
		return extendedItem == _lastItem && !Services.Selection.IsComponentSelected(extendedItem);
	}
}
