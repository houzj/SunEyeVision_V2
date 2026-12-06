using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

internal class RangeSelectionGesture : ClickOrDragMouseGesture
{
	protected DesignItem container;

	protected AdornerPanel adornerPanel;

	protected SelectionFrame selectionFrame;

	protected GrayOutDesignerExceptActiveArea grayOut;

	public RangeSelectionGesture(DesignItem container)
	{
		this.container = container;
		positionRelativeTo = container.View;
	}

	protected override void OnStarted(MouseButtonEventArgs e)
	{
		base.OnStarted(e);
		DoDragService(e);
	}

	private void DoDragService(MouseEventArgs e)
	{
		Point position = e.GetPosition(positionRelativeTo);
		Rect rect = new Rect(Math.Min(startPoint.X, position.X), Math.Min(startPoint.Y, position.Y), Math.Abs(startPoint.X - position.X), Math.Abs(startPoint.Y - position.Y));
		ICollection<DesignItem> childDesignItemsInContainer = GetChildDesignItemsInContainer(new RectangleGeometry(rect));
		if (childDesignItemsInContainer.Count == 0)
		{
			childDesignItemsInContainer.Add(container);
		}
		services.DragSelection.SetSelectedStartDrag(new List<DesignItem> { container }, SelectionTypes.Primary);
		services.DragSelection.SetSelectedComponents(childDesignItemsInContainer, rect);
	}

	protected override void OnDragStarted(MouseEventArgs e)
	{
		adornerPanel = new AdornerPanel();
		adornerPanel.SetAdornedElement(container.View, container);
		selectionFrame = new SelectionFrame();
		adornerPanel.Children.Add(selectionFrame);
		designPanel.Adorners.Add(adornerPanel);
		GrayOutDesignerExceptActiveArea.Start(ref grayOut, services, container.View);
	}

	protected override void OnMouseMove(object sender, MouseEventArgs e)
	{
		base.OnMouseMove(sender, e);
		if (hasDragStarted)
		{
			SetPlacement(e.GetPosition(positionRelativeTo));
			DoDragService(e);
		}
	}

	protected override void OnMouseUp(object sender, MouseButtonEventArgs e)
	{
		if (!hasDragStarted)
		{
			services.Selection.SetSelectedComponents(new DesignItem[1] { container }, SelectionTypes.Auto);
			if (container.Services.Tool.PointerTool is PointerTool pointerTool)
			{
				pointerTool.OnPointerMouseUp(sender, e);
			}
			if (MouseButtonHelper.IsDoubleClick(sender, e) && container.Services.Tool.PointerTool is PointerTool pointerTool2)
			{
				pointerTool2.OnPointerDoulbeMouseDown(sender, e);
			}
		}
		else
		{
			Point position = e.GetPosition(positionRelativeTo);
			Rect rect = new Rect(Math.Min(startPoint.X, position.X), Math.Min(startPoint.Y, position.Y), Math.Abs(startPoint.X - position.X), Math.Abs(startPoint.Y - position.Y));
			ICollection<DesignItem> childDesignItemsInContainer = GetChildDesignItemsInContainer(new RectangleGeometry(rect));
			if (childDesignItemsInContainer.Count == 0)
			{
				childDesignItemsInContainer.Add(container);
			}
			if (Keyboard.Modifiers != ModifierKeys.Control)
			{
				services.Selection.SetSelectedComponents(childDesignItemsInContainer, SelectionTypes.Primary);
			}
		}
		Stop();
	}

	protected virtual ICollection<DesignItem> GetChildDesignItemsInContainer(Geometry geometry)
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
				if (designItem != container && !(designItem.View is ISubBorder))
				{
					resultItems.Add(designItem);
					return HitTestFilterBehavior.ContinueSkipChildren;
				}
			}
			return HitTestFilterBehavior.Continue;
		};
		HitTestResultCallback resultCallback = (HitTestResult result) =>
		{
			if (((GeometryHitTestResult)result).IntersectionDetail == IntersectionDetail.FullyInside)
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
				if (designItem != null && designItem != container && !(designItem.View is ISubBorder))
				{
					resultItems.Add(designItem);
				}
			}
			return HitTestResultBehavior.Continue;
		};
		VisualTreeHelper.HitTest(container.View, filterCallback, resultCallback, new GeometryHitTestParameters(geometry));
		return resultItems;
	}

	private void SetPlacement(Point endPoint)
	{
		RelativePlacement relativePlacement = new RelativePlacement();
		relativePlacement.XOffset = Math.Min(startPoint.X, endPoint.X);
		relativePlacement.YOffset = Math.Min(startPoint.Y, endPoint.Y);
		relativePlacement.WidthOffset = Math.Max(startPoint.X, endPoint.X) - relativePlacement.XOffset;
		relativePlacement.HeightOffset = Math.Max(startPoint.Y, endPoint.Y) - relativePlacement.YOffset;
		AdornerPanel.SetPlacement(selectionFrame, relativePlacement);
	}

	protected override void OnStopped()
	{
		if (adornerPanel != null)
		{
			designPanel.Adorners.Remove(adornerPanel);
			adornerPanel = null;
		}
		GrayOutDesignerExceptActiveArea.Stop(ref grayOut);
		selectionFrame = null;
		base.OnStopped();
	}
}
