using System;
using System.Collections.Generic;
using System.Windows;

namespace ICSharpCode.WpfDesign.Designer;

/// <summary>
/// Intializes different behaviors for the Root item.
/// <remarks>Could not be a extension since Root Item is can be of any type</remarks>
/// </summary>
public class RootItemBehavior : IRootPlacementBehavior, IPlacementBehavior
{
	private DesignItem _rootItem;

	public void Intialize(DesignContext context)
	{
		_rootItem = context.RootItem;
		_rootItem.AddBehavior(typeof(IRootPlacementBehavior), this);
	}

	public bool CanPlace(IEnumerable<DesignItem> childItems, PlacementType type, PlacementAlignment position)
	{
		return type == PlacementType.Resize && (position == PlacementAlignment.Right || position == PlacementAlignment.BottomRight || position == PlacementAlignment.Bottom);
	}

	public void BeginPlacement(PlacementOperation operation)
	{
	}

	public void EndPlacement(PlacementOperation operation)
	{
	}

	public Rect GetPosition(PlacementOperation operation, DesignItem childItem)
	{
		UIElement view = childItem.View;
		return new Rect(0.0, 0.0, ModelTools.GetWidth(view), ModelTools.GetHeight(view));
	}

	public void BeforeSetPosition(PlacementOperation operation)
	{
	}

	public void SetPosition(PlacementInformation info)
	{
		UIElement view = info.Item.View;
		Rect bounds = info.Bounds;
		if (bounds.Right != ModelTools.GetWidth(view))
		{
			info.Item.Properties[FrameworkElement.WidthProperty].SetValue(bounds.Right);
		}
		if (bounds.Bottom != ModelTools.GetHeight(view))
		{
			info.Item.Properties[FrameworkElement.HeightProperty].SetValue(bounds.Bottom);
		}
	}

	public bool CanLeaveContainer(PlacementOperation operation)
	{
		return false;
	}

	public void LeaveContainer(PlacementOperation operation)
	{
		throw new NotImplementedException();
	}

	public bool CanEnterContainer(PlacementOperation operation, bool shouldAlwaysEnter)
	{
		return false;
	}

	public void EnterContainer(PlacementOperation operation)
	{
		throw new NotImplementedException();
	}

	public Point PlacePoint(Point point)
	{
		return point;
	}
}
