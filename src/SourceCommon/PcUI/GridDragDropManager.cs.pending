using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Apps.PcUI.DragDropControl;

public class GridDragDropManager<ItemType> where ItemType : class
{
	private bool canInitiateDrag;

	private DragAdorner dragAdorner;

	private double dragAdornerOpacity;

	private FrameworkElement indexToSelect;

	private bool isDragInProgress;

	private FrameworkElement itemUnderDragCursor;

	private Grid listView;

	private Point ptMouseDown;

	private bool showDragAdorner;

	public double DragAdornerOpacity
	{
		get
		{
			return dragAdornerOpacity;
		}
		set
		{
			if (IsDragInProgress)
			{
				throw new InvalidOperationException("Cannot set the DragAdornerOpacity property during a drag operation.");
			}
			if (value < 0.0 || value > 1.0)
			{
				throw new ArgumentOutOfRangeException("DragAdornerOpacity", value, "Must be between 0 and 1.");
			}
			dragAdornerOpacity = value;
		}
	}

	public bool IsDragInProgress
	{
		get
		{
			return isDragInProgress;
		}
		private set
		{
			isDragInProgress = value;
		}
	}

	public Grid ListView
	{
		get
		{
			return listView;
		}
		set
		{
			if (IsDragInProgress)
			{
				throw new InvalidOperationException("Cannot set the ListView property during a drag operation.");
			}
			if (listView != null)
			{
				listView.PreviewMouseLeftButtonDown -= listView_PreviewMouseLeftButtonDown;
				listView.PreviewMouseMove -= listView_PreviewMouseMove;
				listView.DragOver -= listView_DragOver;
				listView.DragLeave -= listView_DragLeave;
				listView.DragEnter -= listView_DragEnter;
				listView.Drop -= listView_Drop;
			}
			listView = value;
			if (listView != null)
			{
				if (!listView.AllowDrop)
				{
					listView.AllowDrop = true;
				}
				listView.PreviewMouseLeftButtonDown += listView_PreviewMouseLeftButtonDown;
				listView.PreviewMouseMove += listView_PreviewMouseMove;
				listView.DragOver += listView_DragOver;
				listView.DragLeave += listView_DragLeave;
				listView.DragEnter += listView_DragEnter;
				listView.Drop += listView_Drop;
			}
		}
	}

	public bool ShowDragAdorner
	{
		get
		{
			return showDragAdorner;
		}
		set
		{
			if (IsDragInProgress)
			{
				throw new InvalidOperationException("Cannot set the ShowDragAdorner property during a drag operation.");
			}
			showDragAdorner = value;
		}
	}

	private bool CanStartDragOperation
	{
		get
		{
			if (Mouse.LeftButton != MouseButtonState.Pressed)
			{
				return false;
			}
			if (!canInitiateDrag)
			{
				return false;
			}
			if (indexToSelect == null)
			{
				return false;
			}
			if (!HasCursorLeftDragThreshold)
			{
				return false;
			}
			return true;
		}
	}

	private bool HasCursorLeftDragThreshold
	{
		get
		{
			if (indexToSelect != null)
			{
				Rect descendantBounds = VisualTreeHelper.GetDescendantBounds(indexToSelect);
				Point point = listView.TranslatePoint(ptMouseDown, indexToSelect);
				double val = Math.Abs(point.Y);
				double val2 = Math.Abs(descendantBounds.Height - point.Y);
				double val3 = Math.Min(val, val2);
				double width = SystemParameters.MinimumHorizontalDragDistance * 2.0;
				double height = Math.Min(SystemParameters.MinimumVerticalDragDistance, val3) * 2.0;
				Size size = new Size(width, height);
				Rect rect = new Rect(ptMouseDown, size);
				rect.Offset(size.Width / -2.0, size.Height / -2.0);
				Point mousePosition = MouseUtilities.GetMousePosition(listView);
				return !rect.Contains(mousePosition);
			}
			return false;
		}
	}

	private FrameworkElement IndexUnderDragCursor
	{
		get
		{
			foreach (FrameworkElement child in listView.Children)
			{
				if (IsMouseOver(child))
				{
					return child;
				}
			}
			return null;
		}
	}

	private bool IsMouseOverScrollbar
	{
		get
		{
			Point mousePosition = MouseUtilities.GetMousePosition(listView);
			HitTestResult hitTestResult = VisualTreeHelper.HitTest(listView, mousePosition);
			if (hitTestResult == null)
			{
				return false;
			}
			for (DependencyObject dependencyObject = hitTestResult.VisualHit; dependencyObject != null; dependencyObject = ((!(dependencyObject is Visual) && !(dependencyObject is Visual3D)) ? LogicalTreeHelper.GetParent(dependencyObject) : VisualTreeHelper.GetParent(dependencyObject)))
			{
				if (dependencyObject is ScrollBar)
				{
					return true;
				}
			}
			return false;
		}
	}

	private FrameworkElement ItemUnderDragCursor
	{
		get
		{
			return itemUnderDragCursor;
		}
		set
		{
			if (itemUnderDragCursor == value)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				if (i == 1)
				{
					itemUnderDragCursor = value;
				}
				if (itemUnderDragCursor != null && indexToSelect != null && itemUnderDragCursor != indexToSelect)
				{
					ListViewItemDragState.SetIsUnderDragCursor(itemUnderDragCursor, i == 1);
				}
			}
		}
	}

	private bool ShowDragAdornerResolved
	{
		get
		{
			if (ShowDragAdorner)
			{
				return DragAdornerOpacity > 0.0;
			}
			return false;
		}
	}

	public event EventHandler<ProcessDropEventArgs<ItemType>> ProcessDrop;

	public GridDragDropManager()
	{
		canInitiateDrag = false;
		dragAdornerOpacity = 0.7;
		indexToSelect = null;
		showDragAdorner = true;
	}

	public GridDragDropManager(Grid listView)
		: this()
	{
		ListView = listView;
	}

	public GridDragDropManager(Grid listView, double dragAdornerOpacity)
		: this(listView)
	{
		DragAdornerOpacity = dragAdornerOpacity;
	}

	public GridDragDropManager(Grid listView, bool showDragAdorner)
		: this(listView)
	{
		ShowDragAdorner = showDragAdorner;
	}

	private void listView_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!Keyboard.IsKeyDown(Key.LeftShift) && !Keyboard.IsKeyDown(Key.RightShift))
		{
			return;
		}
		if (IsMouseOverScrollbar)
		{
			canInitiateDrag = false;
			return;
		}
		FrameworkElement indexUnderDragCursor = IndexUnderDragCursor;
		canInitiateDrag = indexUnderDragCursor != null;
		if (canInitiateDrag)
		{
			ptMouseDown = MouseUtilities.GetMousePosition(listView);
			indexToSelect = indexUnderDragCursor;
		}
		else
		{
			ptMouseDown = new Point(-10000.0, -10000.0);
			indexToSelect = null;
		}
	}

	private void listView_PreviewMouseMove(object sender, MouseEventArgs e)
	{
		if (CanStartDragOperation)
		{
			UIElement uIElement = indexToSelect;
			if (uIElement != null)
			{
				AdornerLayer adornerLayer = (ShowDragAdornerResolved ? InitializeAdornerLayer(uIElement) : null);
				InitializeDragOperation(uIElement);
				PerformDragOperation();
				FinishDragOperation(uIElement, adornerLayer);
			}
		}
	}

	private void listView_DragOver(object sender, DragEventArgs e)
	{
		e.Effects = DragDropEffects.Move;
		if (ShowDragAdornerResolved)
		{
			UpdateDragAdornerLocation();
		}
		ItemUnderDragCursor = IndexUnderDragCursor;
	}

	private void listView_DragLeave(object sender, DragEventArgs e)
	{
		if (!IsMouseOver(listView))
		{
			if (ItemUnderDragCursor != null)
			{
				ItemUnderDragCursor = null;
			}
			if (dragAdorner != null)
			{
				dragAdorner.Visibility = Visibility.Collapsed;
			}
		}
	}

	private void listView_DragEnter(object sender, DragEventArgs e)
	{
		if (dragAdorner != null && dragAdorner.Visibility != Visibility.Visible)
		{
			UpdateDragAdornerLocation();
			dragAdorner.Visibility = Visibility.Visible;
		}
	}

	private void listView_Drop(object sender, DragEventArgs e)
	{
		if (ItemUnderDragCursor != null)
		{
			ItemUnderDragCursor = null;
		}
		e.Effects = DragDropEffects.None;
		FrameworkElement indexUnderDragCursor = IndexUnderDragCursor;
		if (indexUnderDragCursor != null)
		{
			if (ProcessDrop != null)
			{
				ProcessDropEventArgs<ItemType> e2 = new ProcessDropEventArgs<ItemType>(null, indexToSelect, indexUnderDragCursor, e.AllowedEffects);
				ProcessDrop(this, e2);
				e.Effects = e2.Effects;
			}
			else
			{
				e.Effects = DragDropEffects.Move;
			}
		}
	}

	private void FinishDragOperation(UIElement draggedItem, AdornerLayer adornerLayer)
	{
		ListViewItemDragState.SetIsBeingDragged(draggedItem, value: false);
		IsDragInProgress = false;
		if (ItemUnderDragCursor != null)
		{
			ItemUnderDragCursor = null;
		}
		if (adornerLayer != null)
		{
			adornerLayer.Remove(dragAdorner);
			dragAdorner = null;
		}
	}

	private AdornerLayer InitializeAdornerLayer(UIElement itemToDrag)
	{
		VisualBrush brush = new VisualBrush(itemToDrag);
		dragAdorner = new DragAdorner(listView, itemToDrag.RenderSize, brush);
		dragAdorner.Opacity = DragAdornerOpacity;
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(listView);
		adornerLayer.Add(dragAdorner);
		ptMouseDown = MouseUtilities.GetMousePosition(listView);
		return adornerLayer;
	}

	private void InitializeDragOperation(UIElement itemToDrag)
	{
		IsDragInProgress = true;
		canInitiateDrag = false;
		ListViewItemDragState.SetIsBeingDragged(itemToDrag, value: true);
	}

	private bool IsMouseOver(Visual target)
	{
		Rect descendantBounds = VisualTreeHelper.GetDescendantBounds(target);
		Point mousePosition = MouseUtilities.GetMousePosition(target);
		return descendantBounds.Contains(mousePosition);
	}

	private void PerformDragOperation()
	{
		DragDropEffects allowedEffects = DragDropEffects.Move | DragDropEffects.Link;
		DragDrop.DoDragDrop(listView, indexToSelect.DataContext, allowedEffects);
	}

	private void UpdateDragAdornerLocation()
	{
		if (dragAdorner != null)
		{
			Point mousePosition = MouseUtilities.GetMousePosition(ListView);
			Point point = indexToSelect.TranslatePoint(new Point(0.0, 0.0), ListView);
			double top = point.Y + mousePosition.Y - ptMouseDown.Y;
			double left = point.X + mousePosition.X - ptMouseDown.X;
			dragAdorner.SetOffsets(left, top);
		}
	}
}
