using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public abstract class GridSplitterAdorner : Control
{
	public static readonly DependencyProperty IsPreviewProperty = DependencyProperty.Register("IsPreview", typeof(bool), typeof(GridSplitterAdorner), new PropertyMetadata(SharedInstances.BoxedFalse));

	protected readonly Grid grid;

	protected readonly DesignItem gridItem;

	protected readonly DesignItem firstRow;

	protected readonly DesignItem secondRow;

	protected readonly GridRailAdorner rail;

	private ChangeGroup activeChangeGroup;

	private double mouseStartPos;

	private bool mouseIsDown;

	protected GridLength original1;

	protected GridLength original2;

	protected double originalPixelSize1;

	protected double originalPixelSize2;

	public bool IsPreview
	{
		get
		{
			return (bool)GetValue(IsPreviewProperty);
		}
		set
		{
			SetValue(IsPreviewProperty, SharedInstances.Box(value));
		}
	}

	protected abstract DependencyProperty RowColumnSizeProperty { get; }

	internal GridSplitterAdorner(GridRailAdorner rail, DesignItem gridItem, DesignItem firstRow, DesignItem secondRow)
	{
		grid = (Grid)gridItem.Component;
		this.gridItem = gridItem;
		this.firstRow = firstRow;
		this.secondRow = secondRow;
		this.rail = rail;
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		e.Handled = true;
		if (CaptureMouse())
		{
			Focus();
			mouseStartPos = GetCoordinate(e.GetPosition(grid));
			mouseIsDown = true;
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		if (mouseIsDown)
		{
			double coordinate = GetCoordinate(e.GetPosition(grid));
			if (activeChangeGroup == null && Math.Abs(coordinate - mouseStartPos) >= GetCoordinate(new Point(SystemParameters.MinimumHorizontalDragDistance, SystemParameters.MinimumVerticalDragDistance)))
			{
				activeChangeGroup = gridItem.OpenGroup("Change grid row/column size");
				RememberOriginalSize();
			}
			if (activeChangeGroup != null)
			{
				ChangeSize(coordinate - mouseStartPos);
			}
		}
	}

	protected abstract double GetCoordinate(Point point);

	protected abstract void RememberOriginalSize();

	private void ChangeSize(double delta)
	{
		if (delta < 0.0 - originalPixelSize1)
		{
			delta = 0.0 - originalPixelSize1;
		}
		if (delta > originalPixelSize2)
		{
			delta = originalPixelSize2;
		}
		if (original1.IsAuto)
		{
			original1 = new GridLength(originalPixelSize1);
		}
		if (original2.IsAuto)
		{
			original2 = new GridLength(originalPixelSize2);
		}
		GridLength gridLength = ((!original1.IsStar || !(originalPixelSize1 > 0.0)) ? new GridLength(originalPixelSize1 + delta) : new GridLength(original1.Value * (originalPixelSize1 + delta) / originalPixelSize1, GridUnitType.Star));
		GridLength gridLength2 = ((!original2.IsStar || !(originalPixelSize2 > 0.0)) ? new GridLength(originalPixelSize2 - delta) : new GridLength(original2.Value * (originalPixelSize2 - delta) / originalPixelSize2, GridUnitType.Star));
		firstRow.Properties[RowColumnSizeProperty].SetValue(gridLength);
		secondRow.Properties[RowColumnSizeProperty].SetValue(gridLength2);
		((UIElement)VisualTreeHelper.GetParent(this))?.InvalidateArrange();
		rail.InvalidateVisual();
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		if (activeChangeGroup != null)
		{
			activeChangeGroup.Commit();
			activeChangeGroup = null;
		}
		Stop();
	}

	protected override void OnLostMouseCapture(MouseEventArgs e)
	{
		Stop();
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			Stop();
		}
	}

	protected void Stop()
	{
		ReleaseMouseCapture();
		mouseIsDown = false;
		if (activeChangeGroup != null)
		{
			activeChangeGroup.Abort();
			activeChangeGroup = null;
		}
	}
}
