using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(object))]
public class OnlyDeletePlacementBehavior : BehaviorExtension, IPlacementBehavior
{
	private static InfoTextEnterArea infoTextEnterArea;

	static OnlyDeletePlacementBehavior()
	{
	}

	protected override void OnInitialized()
	{
		base.OnInitialized();
		if (!(ExtendedItem.Component is Panel) && !(ExtendedItem.Component is Control) && !(ExtendedItem.Component is Border) && !(ExtendedItem.Component is Viewbox) && !(ExtendedItem.Component is TextBlock))
		{
			ExtendedItem.AddBehavior(typeof(IPlacementBehavior), this);
		}
	}

	public virtual bool CanPlace(IEnumerable<DesignItem> childItems, PlacementType type, PlacementAlignment position)
	{
		return type == PlacementType.Delete;
	}

	public virtual void BeginPlacement(PlacementOperation operation)
	{
	}

	public virtual void EndPlacement(PlacementOperation operation)
	{
	}

	public virtual Rect GetPosition(PlacementOperation operation, DesignItem item)
	{
		return default;
	}

	public Rect GetPositionRelativeToContainer(PlacementOperation operation, DesignItem item)
	{
		return default;
	}

	public virtual void BeforeSetPosition(PlacementOperation operation)
	{
	}

	public virtual bool CanPlaceItem(PlacementInformation info)
	{
		return false;
	}

	public virtual void SetPosition(PlacementInformation info)
	{
	}

	public virtual bool CanLeaveContainer(PlacementOperation operation)
	{
		return true;
	}

	public virtual void LeaveContainer(PlacementOperation operation)
	{
		foreach (PlacementInformation placedItem in operation.PlacedItems)
		{
			if (placedItem.Item.ParentProperty.IsCollection)
			{
				placedItem.Item.ParentProperty.CollectionElements.Remove(placedItem.Item);
			}
			else
			{
				placedItem.Item.ParentProperty.Reset();
			}
		}
	}

	public virtual bool CanEnterContainer(PlacementOperation operation, bool shouldAlwaysEnter)
	{
		return false;
	}

	public virtual void EnterContainer(PlacementOperation operation)
	{
	}

	public virtual Point PlacePoint(Point point)
	{
		return default;
	}
}
