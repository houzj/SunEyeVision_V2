using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.Designer.Xaml;
using ICSharpCode.WpfDesign.Interfaces;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Adorner that displays the blue bar next to grids that can be used to create new rows/column.
/// </summary>
public class GridRailAdorner : FrameworkElement
{
	private readonly DesignItem gridItem;

	private readonly Grid grid;

	private readonly AdornerPanel adornerPanel;

	private readonly GridSplitterAdorner previewAdorner;

	private readonly Orientation orientation;

	private readonly GridUnitSelector unitSelector;

	private static readonly SolidColorBrush bgBrush;

	private static readonly SolidColorBrush selectedBgBrush;

	public const double RailSize = 15.0;

	public const double RailDistance = 6.0;

	public const double SplitterWidth = 15.0;

	private bool _bIsPreview = true;

	private bool displayUnitSelector;

	public bool IsPreview
	{
		get
		{
			return _bIsPreview;
		}
		set
		{
			_bIsPreview = value;
		}
	}

	public event MouseButtonEventHandler LeftMouseDownEvent;

	static GridRailAdorner()
	{
		bgBrush = new SolidColorBrush(Color.FromArgb(53, 30, 144, byte.MaxValue));
		bgBrush.Freeze();
		selectedBgBrush = new SolidColorBrush(Color.FromArgb(53, 247, 105, 0));
		selectedBgBrush.Freeze();
	}

	public GridRailAdorner(DesignItem gridItem, AdornerPanel adornerPanel, Orientation orientation)
	{
		this.gridItem = gridItem;
		grid = (Grid)gridItem.Component;
		this.adornerPanel = adornerPanel;
		this.orientation = orientation;
		displayUnitSelector = false;
		unitSelector = new GridUnitSelector(this);
		adornerPanel.Children.Add(unitSelector);
		if (orientation == Orientation.Horizontal)
		{
			Height = 15.0;
			previewAdorner = new GridColumnSplitterAdorner(this, gridItem, null, null);
		}
		else
		{
			Width = 15.0;
			previewAdorner = new GridRowSplitterAdorner(this, gridItem, null, null);
		}
		unitSelector.Orientation = orientation;
		previewAdorner.IsPreview = true;
		previewAdorner.IsHitTestVisible = false;
		unitSelector.Visibility = Visibility.Hidden;
		IsHitTestVisible = false;
	}

	protected override void OnRender(DrawingContext drawingContext)
	{
		base.OnRender(drawingContext);
		SolidColorBrush brush = bgBrush;
		if (IsPreview)
		{
			brush = selectedBgBrush;
		}
		if (orientation == Orientation.Horizontal)
		{
			Rect rectangle = new Rect(0.0, 0.0, grid.ActualWidth, 15.0);
			drawingContext.DrawRectangle(brush, null, rectangle);
			DesignItemProperty designItemProperty = gridItem.Properties["ColumnDefinitions"];
			{
				foreach (DesignItem collectionElement in designItemProperty.CollectionElements)
				{
					ColumnDefinition columnDefinition = collectionElement.Component as ColumnDefinition;
					if (!(columnDefinition.ActualWidth < 0.0))
					{
						GridLength len = (GridLength)columnDefinition.GetValue(ColumnDefinition.WidthProperty);
						FormattedText formattedText = new FormattedText(GridLengthToText(len), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Sergio UI"), 15.0, new SolidColorBrush(Color.FromArgb(byte.MaxValue, 190, 190, 190)));
						formattedText.TextAlignment = TextAlignment.Center;
						drawingContext.DrawText(formattedText, new Point(columnDefinition.Offset + columnDefinition.ActualWidth / 2.0, 0.0));
					}
				}
				return;
			}
		}
		Rect rectangle2 = new Rect(0.0, 0.0, 15.0, grid.ActualHeight);
		drawingContext.DrawRectangle(brush, null, rectangle2);
		DesignItemProperty designItemProperty2 = gridItem.Properties["RowDefinitions"];
		foreach (DesignItem collectionElement2 in designItemProperty2.CollectionElements)
		{
			RowDefinition rowDefinition = collectionElement2.Component as RowDefinition;
			if (!(rowDefinition.ActualHeight < 0.0))
			{
				GridLength len2 = (GridLength)rowDefinition.GetValue(RowDefinition.HeightProperty);
				FormattedText formattedText2 = new FormattedText(GridLengthToText(len2), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Sergio UI"), 15.0, new SolidColorBrush(Color.FromArgb(byte.MaxValue, 190, 190, 190)));
				formattedText2.TextAlignment = TextAlignment.Center;
				drawingContext.PushTransform(new RotateTransform(-90.0));
				drawingContext.DrawText(formattedText2, new Point((rowDefinition.Offset + rowDefinition.ActualHeight / 2.0) * -1.0, 0.0));
				drawingContext.Pop();
			}
		}
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		base.OnMouseEnter(e);
		if (gridItem.Services.Selection.SelectedItems.Contains(gridItem))
		{
			Cursor = Cursors.SizeAll;
		}
		else
		{
			Cursor = Cursors.Hand;
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (gridItem.Services.Selection.SelectedItems.Contains(gridItem))
		{
			Cursor = Cursors.SizeAll;
		}
		else
		{
			Cursor = Cursors.Hand;
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		Cursor = Cursors.Arrow;
		Mouse.UpdateCursor();
		if (!unitSelector.IsMouseOver)
		{
			unitSelector.Visibility = Visibility.Hidden;
			displayUnitSelector = false;
		}
		if (adornerPanel.Children.Contains(previewAdorner))
		{
			adornerPanel.Children.Remove(previewAdorner);
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		e.Handled = true;
		IDesignPanel designPanel = gridItem.Context.Services.DesignPanel;
		DesignPanelHitTestResult designPanelHitTestResult = designPanel.HitTest(e.GetPosition(designPanel), testAdorners: false, testDesignSurface: true, HitTestType.ElementSelection);
		if (designPanelHitTestResult.ModelHit != null)
		{
			if (designPanelHitTestResult.ModelHit.Component is TabItem)
			{
				goto IL_00aa;
			}
			if (designPanelHitTestResult.ModelHit.Component is IControlContainer)
			{
				XamlDesignItem obj = designPanelHitTestResult.ModelHit as XamlDesignItem;
				if (obj != null && obj.XamlObject.CanBeContained && !(designPanelHitTestResult.ModelHit.Component is Grid))
				{
					goto IL_00aa;
				}
			}
		}
		gridItem.Services.Selection.SetSelectedComponents(new DesignItem[1] { gridItem }, SelectionTypes.Auto);
		(gridItem.Services.Tool.PointerTool as PointerTool)?.OnPointerGridRailAdornerMouseDown(gridItem, e);
		if (LeftMouseDownEvent != null)
		{
			LeftMouseDownEvent(this, e);
		}
		new DragMoveMouseGesture(gridItem, isDoubleClick: false).Start(gridItem.Services.DesignPanel, e);
		return;
		IL_00aa:
		gridItem.Services.Selection.SetSelectedComponents(new DesignItem[1] { designPanelHitTestResult.ModelHit }, SelectionTypes.Auto);
	}

	private void FixIndicesAfterSplit(int splitIndex, DependencyProperty idxProperty, DependencyProperty spanProperty, double insertionPostion)
	{
		if (orientation == Orientation.Horizontal)
		{
			foreach (DesignItem collectionElement in gridItem.Properties["Children"].CollectionElements)
			{
				Point point = collectionElement.View.TranslatePoint(new Point(0.0, 0.0), grid);
				Thickness thickness = (Thickness)collectionElement.Properties[FrameworkElement.MarginProperty].ValueOnInstance;
				int num = (int)collectionElement.Properties.GetAttachedProperty(idxProperty).ValueOnInstance;
				int num2 = (int)collectionElement.Properties.GetAttachedProperty(spanProperty).ValueOnInstance;
				if (num <= splitIndex && splitIndex < num + num2)
				{
					double num3 = (double)collectionElement.Properties[FrameworkElement.ActualWidthProperty].ValueOnInstance;
					if (!(insertionPostion >= point.X + num3))
					{
						if (insertionPostion > point.X)
						{
							collectionElement.Properties.GetAttachedProperty(spanProperty).SetValue(num2 + 1);
						}
						else
						{
							collectionElement.Properties.GetAttachedProperty(idxProperty).SetValue(num + 1);
							thickness.Left = point.X - insertionPostion;
							collectionElement.Properties[FrameworkElement.MarginProperty].SetValue(thickness);
						}
					}
				}
				else if (num > splitIndex)
				{
					collectionElement.Properties.GetAttachedProperty(idxProperty).SetValue(num + 1);
				}
			}
			return;
		}
		foreach (DesignItem collectionElement2 in gridItem.Properties["Children"].CollectionElements)
		{
			Point point2 = collectionElement2.View.TranslatePoint(new Point(0.0, 0.0), grid);
			Thickness thickness2 = (Thickness)collectionElement2.Properties[FrameworkElement.MarginProperty].ValueOnInstance;
			int num4 = (int)collectionElement2.Properties.GetAttachedProperty(idxProperty).ValueOnInstance;
			int num5 = (int)collectionElement2.Properties.GetAttachedProperty(spanProperty).ValueOnInstance;
			if (num4 <= splitIndex && splitIndex < num4 + num5)
			{
				double num6 = (double)collectionElement2.Properties[FrameworkElement.ActualHeightProperty].ValueOnInstance;
				if (!(insertionPostion >= point2.Y + num6))
				{
					if (insertionPostion > point2.Y)
					{
						collectionElement2.Properties.GetAttachedProperty(spanProperty).SetValue(num5 + 1);
						continue;
					}
					collectionElement2.Properties.GetAttachedProperty(idxProperty).SetValue(num4 + 1);
					thickness2.Top = point2.Y - insertionPostion;
					collectionElement2.Properties[FrameworkElement.MarginProperty].SetValue(thickness2);
				}
			}
			else if (num4 > splitIndex)
			{
				collectionElement2.Properties.GetAttachedProperty(idxProperty).SetValue(num4 + 1);
			}
		}
	}

	private static void SplitLength(GridLength oldLength, double insertionPosition, double oldActualValue, out GridLength newLength1, out GridLength newLength2)
	{
		if (oldLength.IsAuto)
		{
			oldLength = new GridLength(oldActualValue);
		}
		double num = insertionPosition / oldActualValue;
		newLength1 = new GridLength(oldLength.Value * num, oldLength.GridUnitType);
		newLength2 = new GridLength(oldLength.Value - newLength1.Value, oldLength.GridUnitType);
	}

	private string GridLengthToText(GridLength len)
	{
		return len.GridUnitType switch
		{
			GridUnitType.Auto => "Auto", 
			GridUnitType.Star => (len.Value == 1.0) ? "*" : (Math.Round(len.Value, 2) + "*"), 
			GridUnitType.Pixel => Math.Round(len.Value, 2) + "px", 
			_ => string.Empty, 
		};
	}

	public void SetGridLengthUnit(GridUnitType unit)
	{
		DesignItem selectedItem = unitSelector.SelectedItem;
		grid.UpdateLayout();
		if (orientation == Orientation.Vertical)
		{
			SetGridLengthUnit(unit, selectedItem, RowDefinition.HeightProperty);
		}
		else
		{
			SetGridLengthUnit(unit, selectedItem, ColumnDefinition.WidthProperty);
		}
		grid.UpdateLayout();
		InvalidateVisual();
	}

	private void SetGridLengthUnit(GridUnitType unit, DesignItem item, DependencyProperty property)
	{
		DesignItemProperty designItemProperty = item.Properties[property];
		GridLength gridLength = (GridLength)designItemProperty.ValueOnInstance;
		GridLength newGridLength = GetNewGridLength(unit, gridLength);
		if (newGridLength != gridLength)
		{
			designItemProperty.SetValue(newGridLength);
		}
	}

	private GridLength GetNewGridLength(GridUnitType unit, GridLength oldValue)
	{
		if (unit == GridUnitType.Auto)
		{
			return GridLength.Auto;
		}
		return new GridLength(oldValue.Value, unit);
	}
}
