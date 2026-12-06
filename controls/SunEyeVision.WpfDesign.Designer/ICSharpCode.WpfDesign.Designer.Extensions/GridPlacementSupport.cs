using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.Interfaces;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Provides <see cref="T:ICSharpCode.WpfDesign.IPlacementBehavior" /> behavior for <see cref="T:System.Windows.Controls.Grid" />.
/// </summary>
[ExtensionFor(typeof(Grid), OverrideExtension = typeof(DefaultPlacementBehavior))]
public class GridPlacementSupport : SnaplinePlacementBehavior
{
	protected Grid grid;

	private bool enteredIntoNewContainer;

	protected const double epsilon = 1E-08;

	private GrayOutDesignerExceptActiveArea grayOut;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		grid = (Grid)ExtendedItem.Component;
	}

	private double GetColumnWidth(int index)
	{
		if (grid.ColumnDefinitions.Count == 0)
		{
			return grid.ActualWidth;
		}
		return grid.ColumnDefinitions[index].ActualWidth;
	}

	private double GetRowHeight(int index)
	{
		if (grid.RowDefinitions.Count == 0)
		{
			return grid.ActualHeight;
		}
		return grid.RowDefinitions[index].ActualHeight;
	}

	private double GetColumnOffset(int index)
	{
		if (index == 0)
		{
			return 0.0;
		}
		if (index < grid.ColumnDefinitions.Count)
		{
			return grid.ColumnDefinitions[index].Offset;
		}
		return grid.ActualWidth;
	}

	private double GetRowOffset(int index)
	{
		if (index == 0)
		{
			return 0.0;
		}
		if (index < grid.RowDefinitions.Count)
		{
			return grid.RowDefinitions[index].Offset;
		}
		return grid.ActualHeight;
	}

	protected virtual int GetColumnIndex(double x, double y, out FrameworkElement inBorder)
	{
		inBorder = null;
		if (grid.ColumnDefinitions.Count == 0)
		{
			return 0;
		}
		for (int i = 1; i < grid.ColumnDefinitions.Count; i++)
		{
			if (x < grid.ColumnDefinitions[i].Offset - 1E-08)
			{
				return i - 1;
			}
		}
		return grid.ColumnDefinitions.Count - 1;
	}

	protected virtual int GetRowIndex(double y, double x, out FrameworkElement inBorder)
	{
		inBorder = null;
		if (grid.RowDefinitions.Count == 0)
		{
			return 0;
		}
		for (int i = 1; i < grid.RowDefinitions.Count; i++)
		{
			if (y < grid.RowDefinitions[i].Offset - 1E-08)
			{
				return i - 1;
			}
		}
		return grid.RowDefinitions.Count - 1;
	}

	private int GetEndColumnIndex(double x)
	{
		if (grid.ColumnDefinitions.Count == 0)
		{
			return 0;
		}
		for (int i = 1; i < grid.ColumnDefinitions.Count; i++)
		{
			if (x <= grid.ColumnDefinitions[i].Offset + 1E-08)
			{
				return i - 1;
			}
		}
		return grid.ColumnDefinitions.Count - 1;
	}

	private int GetEndRowIndex(double y)
	{
		if (grid.RowDefinitions.Count == 0)
		{
			return 0;
		}
		for (int i = 1; i < grid.RowDefinitions.Count; i++)
		{
			if (y <= grid.RowDefinitions[i].Offset + 1E-08)
			{
				return i - 1;
			}
		}
		return grid.RowDefinitions.Count - 1;
	}

	protected override void AddContainerSnaplines(Rect containerRect, List<Snapline> horizontalMap, List<Snapline> verticalMap)
	{
		Grid grid = (Grid)ExtendedItem.View;
		double num = 0.0;
		foreach (RowDefinition item in (IEnumerable<RowDefinition>)grid.RowDefinitions)
		{
			num += item.ActualHeight;
			horizontalMap.Add(new Snapline
			{
				RequireOverlap = false,
				Offset = num,
				Start = num,
				End = containerRect.Right
			});
			if (SnaplinePlacementBehavior.SnaplineMargin > 0.0)
			{
				horizontalMap.Add(new Snapline
				{
					RequireOverlap = false,
					Offset = num - SnaplinePlacementBehavior.SnaplineMargin,
					Start = num,
					End = containerRect.Right
				});
				horizontalMap.Add(new Snapline
				{
					RequireOverlap = false,
					Offset = num + SnaplinePlacementBehavior.SnaplineMargin,
					Start = num,
					End = containerRect.Right
				});
			}
		}
		num = 0.0;
		foreach (ColumnDefinition item2 in (IEnumerable<ColumnDefinition>)grid.ColumnDefinitions)
		{
			num += item2.ActualWidth;
			verticalMap.Add(new Snapline
			{
				RequireOverlap = false,
				Offset = num,
				Start = containerRect.Top,
				End = containerRect.Bottom
			});
			if (SnaplinePlacementBehavior.SnaplineMargin > 0.0)
			{
				verticalMap.Add(new Snapline
				{
					RequireOverlap = false,
					Offset = num - SnaplinePlacementBehavior.SnaplineMargin,
					Start = containerRect.Top,
					End = containerRect.Bottom
				});
				verticalMap.Add(new Snapline
				{
					RequireOverlap = false,
					Offset = num + SnaplinePlacementBehavior.SnaplineMargin,
					Start = containerRect.Top,
					End = containerRect.Bottom
				});
			}
		}
	}

	private static void SetColumn(DesignItem item, int column, int columnSpan)
	{
		item.Properties.GetAttachedProperty(Grid.ColumnProperty).SetValue(column);
		if (columnSpan == 1)
		{
			item.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).Reset();
		}
		else
		{
			item.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).SetValue(columnSpan);
		}
	}

	private static void SetRow(DesignItem item, int row, int rowSpan)
	{
		item.Properties.GetAttachedProperty(Grid.RowProperty).SetValue(row);
		if (rowSpan == 1)
		{
			item.Properties.GetAttachedProperty(Grid.RowSpanProperty).Reset();
		}
		else
		{
			item.Properties.GetAttachedProperty(Grid.RowSpanProperty).SetValue(rowSpan);
		}
	}

	private static HorizontalAlignment SuggestHorizontalAlignment(Rect itemBounds, Rect availableSpaceRect)
	{
		return HorizontalAlignment.Left;
	}

	private static VerticalAlignment SuggestVerticalAlignment(Rect itemBounds, Rect availableSpaceRect)
	{
		return VerticalAlignment.Top;
	}

	public override void EnterContainer(PlacementOperation operation)
	{
		enteredIntoNewContainer = true;
		grid.UpdateLayout();
		base.EnterContainer(operation);
		if (operation.ExternParam != null || operation.Type != PlacementType.PasteItem)
		{
			return;
		}
		foreach (PlacementInformation placedItem in operation.PlacedItems)
		{
			Thickness thickness = (Thickness)placedItem.Item.Properties.GetProperty(FrameworkElement.MarginProperty).ValueOnInstance;
			HorizontalAlignment horizontalAlignment = (HorizontalAlignment)placedItem.Item.Properties.GetProperty(FrameworkElement.HorizontalAlignmentProperty).ValueOnInstance;
			VerticalAlignment verticalAlignment = (VerticalAlignment)placedItem.Item.Properties.GetProperty(FrameworkElement.VerticalAlignmentProperty).ValueOnInstance;
			switch (horizontalAlignment)
			{
			case HorizontalAlignment.Left:
				thickness.Left += 10.0;
				break;
			case HorizontalAlignment.Right:
				thickness.Right -= 10.0;
				break;
			}
			switch (verticalAlignment)
			{
			case VerticalAlignment.Top:
				thickness.Top += 10.0;
				break;
			case VerticalAlignment.Bottom:
				thickness.Bottom -= 10.0;
				break;
			}
			placedItem.Item.Properties.GetProperty(FrameworkElement.MarginProperty).SetValue(thickness);
		}
	}

	public override void EndPlacement(PlacementOperation operation)
	{
		GrayOutDesignerExceptActiveArea.Stop(ref grayOut);
		enteredIntoNewContainer = false;
		base.EndPlacement(operation);
		if (operation.Type != PlacementType.Move)
		{
			return;
		}
		foreach (PlacementInformation placedItem in operation.PlacedItems)
		{
			int nCol = (int)placedItem.Item.Properties.GetAttachedProperty(Grid.ColumnProperty).ValueOnInstance;
			int nRow = (int)placedItem.Item.Properties.GetAttachedProperty(Grid.RowProperty).ValueOnInstance;
			GridPos newPos = new GridPos(placedItem.Item.Parent, nCol, nRow);
			Services.GridPositionChanged.GridPosChanged(placedItem.Item, newPos);
		}
	}

	public override void BeginPlacement(PlacementOperation operation)
	{
		base.BeginPlacement(operation);
		foreach (PlacementInformation placedItem in operation.PlacedItems)
		{
			int nCol = (int)placedItem.Item.Properties.GetAttachedProperty(Grid.ColumnProperty).ValueOnInstance;
			int nRow = (int)placedItem.Item.Properties.GetAttachedProperty(Grid.RowProperty).ValueOnInstance;
			int nRowSpan = (int)placedItem.Item.Properties.GetAttachedProperty(Grid.RowSpanProperty).ValueOnInstance;
			int nColSpan = (int)placedItem.Item.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).ValueOnInstance;
			GridPos pos = new GridPos(placedItem.Item.Parent, nCol, nRow, nColSpan, nRowSpan);
			Services.GridPositionChanged.GridPosMoveBeigin(placedItem.Item, pos);
		}
	}

	public override void SetPosition(PlacementInformation info)
	{
		base.SetPosition(info);
		bool flag = info.Item.View is IAutoStretchBehavior && (info.Item.View as IAutoStretchBehavior).AutoStrechA;
		int num = (flag ? GetColumnIndex(info.CurCursorPos.X, info.Bounds.Top, out var inBorder) : GetColumnIndex(info.Bounds.Left, info.Bounds.Top, out inBorder));
		int num2 = ((flag || inBorder == null) ? num : (num + Grid.GetColumnSpan(inBorder) - 1));
		if (num2 < num)
		{
			num2 = num;
		}
		SetColumn(info.Item, num, num2 - num + 1);
		inBorder = null;
		int num3 = (flag ? GetRowIndex(info.CurCursorPos.Y, info.Bounds.Left, out inBorder) : GetRowIndex(info.Bounds.Top, info.Bounds.Left, out inBorder));
		int num4 = ((flag || inBorder == null) ? num3 : (num3 + Grid.GetRowSpan(inBorder) - 1));
		if (num4 < num3)
		{
			num4 = num3;
		}
		SetRow(info.Item, num3, num4 - num3 + 1);
		Rect availableSpaceRect = new Rect(new Point(GetColumnOffset(num), GetRowOffset(num3)), new Point(GetColumnOffset(num2 + 1), GetRowOffset(num4 + 1)));
		if (info.Item == Services.Selection.PrimarySelection)
		{
		}
		HorizontalAlignment horizontalAlignment = (HorizontalAlignment)info.Item.Properties[FrameworkElement.HorizontalAlignmentProperty].ValueOnInstance;
		VerticalAlignment verticalAlignment = (VerticalAlignment)info.Item.Properties[FrameworkElement.VerticalAlignmentProperty].ValueOnInstance;
		if (enteredIntoNewContainer)
		{
			horizontalAlignment = SuggestHorizontalAlignment(info.Bounds, availableSpaceRect);
			verticalAlignment = SuggestVerticalAlignment(info.Bounds, availableSpaceRect);
		}
		info.Item.Properties[FrameworkElement.HorizontalAlignmentProperty].SetValue(horizontalAlignment);
		info.Item.Properties[FrameworkElement.VerticalAlignmentProperty].SetValue(verticalAlignment);
		Thickness thickness = new Thickness(0.0, 0.0, 0.0, 0.0);
		if (horizontalAlignment == HorizontalAlignment.Left || horizontalAlignment == HorizontalAlignment.Stretch || horizontalAlignment == HorizontalAlignment.Center)
		{
			thickness.Left = info.Bounds.Left - GetColumnOffset(num);
		}
		if (verticalAlignment == VerticalAlignment.Top || verticalAlignment == VerticalAlignment.Stretch || verticalAlignment == VerticalAlignment.Center)
		{
			thickness.Top = info.Bounds.Top - GetRowOffset(num3);
		}
		if (horizontalAlignment == HorizontalAlignment.Right || horizontalAlignment == HorizontalAlignment.Stretch || horizontalAlignment == HorizontalAlignment.Center)
		{
			thickness.Right = GetColumnOffset(num2 + 1) - info.Bounds.Right;
		}
		if (verticalAlignment == VerticalAlignment.Bottom || verticalAlignment == VerticalAlignment.Stretch || verticalAlignment == VerticalAlignment.Center)
		{
			thickness.Bottom = GetRowOffset(num4 + 1) - info.Bounds.Bottom;
		}
		if (horizontalAlignment == HorizontalAlignment.Center)
		{
			if (thickness.Left > thickness.Right)
			{
				thickness.Left -= thickness.Right;
				thickness.Right = 0.0;
				double num5 = GetColumnWidth(num) - info.Bounds.Width;
				if (thickness.Left > num5)
				{
					thickness.Right = num5 - thickness.Left;
					thickness.Left = num5;
				}
			}
			else
			{
				thickness.Right -= thickness.Left;
				thickness.Left = 0.0;
				double num6 = GetColumnWidth(num) - info.Bounds.Width;
				if (thickness.Right > num6)
				{
					thickness.Left = num6 - thickness.Right;
					thickness.Right = num6;
				}
			}
		}
		if (verticalAlignment == VerticalAlignment.Center)
		{
			if (thickness.Top > thickness.Bottom)
			{
				thickness.Top -= thickness.Bottom;
				thickness.Bottom = 0.0;
				double num7 = GetRowHeight(num3) - info.Bounds.Height;
				if (thickness.Top > num7)
				{
					thickness.Bottom = num7 - thickness.Top;
					thickness.Top = num7;
				}
			}
			else
			{
				thickness.Bottom -= thickness.Top;
				thickness.Top = 0.0;
				double num8 = GetRowHeight(num3) - info.Bounds.Height;
				if (thickness.Bottom > num8)
				{
					thickness.Top = num8 - thickness.Bottom;
					thickness.Bottom = num8;
				}
			}
		}
		if (verticalAlignment == VerticalAlignment.Bottom)
		{
			double rowHeight = GetRowHeight(num3);
			if (thickness.Bottom > rowHeight)
			{
				thickness.Top = rowHeight - thickness.Bottom;
				thickness.Bottom = rowHeight - thickness.Top;
			}
		}
		if (horizontalAlignment == HorizontalAlignment.Right)
		{
			double columnWidth = GetColumnWidth(num);
			if (thickness.Right > columnWidth)
			{
				thickness.Left = columnWidth - thickness.Right;
				thickness.Right = columnWidth - thickness.Left;
			}
		}
		info.Item.Properties[FrameworkElement.MarginProperty].SetValue(thickness);
		if (horizontalAlignment == HorizontalAlignment.Stretch)
		{
			info.Item.Properties[FrameworkElement.WidthProperty].SetValue(double.NaN);
		}
		if (verticalAlignment == VerticalAlignment.Stretch)
		{
			info.Item.Properties[FrameworkElement.HeightProperty].SetValue(double.NaN);
		}
	}

	public override void LeaveContainer(PlacementOperation operation)
	{
		GrayOutDesignerExceptActiveArea.Stop(ref grayOut);
		base.LeaveContainer(operation);
		foreach (PlacementInformation placedItem in operation.PlacedItems)
		{
			if (placedItem.Item.ComponentType == typeof(ColumnDefinition))
			{
				ExtendedItem.Properties["ColumnDefinitions"].CollectionElements.Remove(placedItem.Item);
				continue;
			}
			if (placedItem.Item.ComponentType == typeof(RowDefinition))
			{
				ExtendedItem.Properties["RowDefinitions"].CollectionElements.Remove(placedItem.Item);
				continue;
			}
			placedItem.Item.Properties.GetAttachedProperty(Grid.RowProperty).Reset();
			placedItem.Item.Properties.GetAttachedProperty(Grid.ColumnProperty).Reset();
			placedItem.Item.Properties.GetAttachedProperty(Grid.RowSpanProperty).Reset();
			placedItem.Item.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).Reset();
			HorizontalAlignment horizontalAlignment = (HorizontalAlignment)placedItem.Item.Properties[FrameworkElement.HorizontalAlignmentProperty].ValueOnInstance;
			VerticalAlignment verticalAlignment = (VerticalAlignment)placedItem.Item.Properties[FrameworkElement.VerticalAlignmentProperty].ValueOnInstance;
			if (horizontalAlignment == HorizontalAlignment.Stretch)
			{
				placedItem.Item.Properties[FrameworkElement.WidthProperty].SetValue(placedItem.Bounds.Width);
			}
			if (verticalAlignment == VerticalAlignment.Stretch)
			{
				placedItem.Item.Properties[FrameworkElement.HeightProperty].SetValue(placedItem.Bounds.Height);
			}
		}
	}
}
