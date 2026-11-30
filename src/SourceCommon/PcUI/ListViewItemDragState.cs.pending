using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.SourceCommon.PcUI.DragDropControl;

public static class ListViewItemDragState
{
	public static readonly DependencyProperty IsBeingDraggedProperty = DependencyProperty.RegisterAttached("IsBeingDragged", typeof(bool), typeof(ListViewItemDragState), new UIPropertyMetadata(false));

	public static readonly DependencyProperty IsUnderDragCursorProperty = DependencyProperty.RegisterAttached("IsUnderDragCursor", typeof(bool), typeof(ListViewItemDragState), new UIPropertyMetadata(false));

	public static bool GetIsBeingDragged(ListViewItem item)
	{
		return (bool)item.GetValue(IsBeingDraggedProperty);
	}

	internal static void SetIsBeingDragged(UIElement item, bool value)
	{
		item.SetValue(IsBeingDraggedProperty, value);
	}

	public static bool GetIsUnderDragCursor(ListViewItem item)
	{
		return (bool)item.GetValue(IsUnderDragCursorProperty);
	}

	internal static void SetIsUnderDragCursor(UIElement item, bool value)
	{
		item.SetValue(IsUnderDragCursorProperty, value);
	}
}
