using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Provides <see cref="T:ICSharpCode.WpfDesign.IPlacementBehavior" /> behavior for <see cref="T:System.Windows.Controls.Canvas" />.
/// </summary>
[ExtensionFor(typeof(Canvas), OverrideExtension = typeof(DefaultPlacementBehavior))]
public class CanvasPlacementSupport : SnaplinePlacementBehavior
{
	private Canvas grid;

	private bool enteredIntoNewContainer;

	private const double epsilon = 1E-08;

	private GrayOutDesignerExceptActiveArea grayOut;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		grid = (Canvas)ExtendedItem.Component;
	}

	private double GetColumnOffset(int index)
	{
		if (index == 0)
		{
			return 0.0;
		}
		return grid.ActualWidth;
	}

	private double GetRowOffset(int index)
	{
		if (index == 0)
		{
			return 0.0;
		}
		return grid.ActualHeight;
	}

	private int GetColumnIndex(double x)
	{
		return 0;
	}

	private int GetRowIndex(double y)
	{
		return 0;
	}

	private int GetEndColumnIndex(double x)
	{
		return 0;
	}

	private int GetEndRowIndex(double y)
	{
		return 0;
	}

	protected override void AddContainerSnaplines(Rect containerRect, List<Snapline> horizontalMap, List<Snapline> verticalMap)
	{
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
		if (operation.Type != PlacementType.PasteItem)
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
	}

	public override void SetPosition(PlacementInformation info)
	{
		base.SetPosition(info);
		int columnIndex = GetColumnIndex(info.Bounds.Left);
		int num = GetEndColumnIndex(info.Bounds.Right);
		if (num < columnIndex)
		{
			num = columnIndex;
		}
		SetColumn(info.Item, columnIndex, num - columnIndex + 1);
		int rowIndex = GetRowIndex(info.Bounds.Top);
		int num2 = GetEndRowIndex(info.Bounds.Bottom);
		if (num2 < rowIndex)
		{
			num2 = rowIndex;
		}
		SetRow(info.Item, rowIndex, num2 - rowIndex + 1);
		Rect rect = new Rect(new Point(GetColumnOffset(columnIndex), GetRowOffset(rowIndex)), new Point(GetColumnOffset(num + 1), GetRowOffset(num2 + 1)));
		if (info.Item == Services.Selection.PrimarySelection)
		{
			if (grayOut != null)
			{
				grayOut.AnimateActiveAreaRectTo(rect);
			}
			else
			{
				GrayOutDesignerExceptActiveArea.Start(ref grayOut, Services, ExtendedItem.View, rect);
			}
		}
		HorizontalAlignment horizontalAlignment = (HorizontalAlignment)info.Item.Properties[FrameworkElement.HorizontalAlignmentProperty].ValueOnInstance;
		VerticalAlignment verticalAlignment = (VerticalAlignment)info.Item.Properties[FrameworkElement.VerticalAlignmentProperty].ValueOnInstance;
		if (enteredIntoNewContainer)
		{
			horizontalAlignment = SuggestHorizontalAlignment(info.Bounds, rect);
			verticalAlignment = SuggestVerticalAlignment(info.Bounds, rect);
		}
		info.Item.Properties[FrameworkElement.HorizontalAlignmentProperty].SetValue(horizontalAlignment);
		info.Item.Properties[FrameworkElement.VerticalAlignmentProperty].SetValue(verticalAlignment);
		Thickness thickness = new Thickness(0.0, 0.0, 0.0, 0.0);
		if (horizontalAlignment == HorizontalAlignment.Left || horizontalAlignment == HorizontalAlignment.Stretch)
		{
			thickness.Left = info.Bounds.Left - GetColumnOffset(columnIndex);
		}
		if (verticalAlignment == VerticalAlignment.Top || verticalAlignment == VerticalAlignment.Stretch)
		{
			thickness.Top = info.Bounds.Top - GetRowOffset(rowIndex);
		}
		if (horizontalAlignment == HorizontalAlignment.Right || horizontalAlignment == HorizontalAlignment.Stretch)
		{
			thickness.Right = GetColumnOffset(num + 1) - info.Bounds.Right;
		}
		if (verticalAlignment == VerticalAlignment.Bottom || verticalAlignment == VerticalAlignment.Stretch)
		{
			thickness.Bottom = GetRowOffset(num2 + 1) - info.Bounds.Bottom;
		}
		info.Item.Properties[FrameworkElement.MarginProperty].SetValue(thickness);
		if (horizontalAlignment == HorizontalAlignment.Stretch)
		{
			info.Item.Properties[FrameworkElement.WidthProperty].Reset();
		}
		if (verticalAlignment == VerticalAlignment.Stretch)
		{
			info.Item.Properties[FrameworkElement.HeightProperty].Reset();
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
