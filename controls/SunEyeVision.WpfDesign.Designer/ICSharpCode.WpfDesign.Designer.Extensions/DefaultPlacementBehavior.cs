using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Designer.Xaml;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(Panel))]
[ExtensionFor(typeof(Control))]
[ExtensionFor(typeof(Border))]
[ExtensionFor(typeof(Viewbox))]
public class DefaultPlacementBehavior : BehaviorExtension, IPlacementBehavior
{
	private static InfoTextEnterArea infoTextEnterArea;

	static DefaultPlacementBehavior()
	{
	}

	protected override void OnInitialized()
	{
		base.OnInitialized();
		if (ExtendedItem.ContentProperty != null && !Metadata.IsPlacementDisabled(ExtendedItem.ComponentType))
		{
			ExtendedItem.AddBehavior(typeof(IPlacementBehavior), this);
		}
	}

	public virtual bool CanPlace(IEnumerable<DesignItem> childItems, PlacementType type, PlacementAlignment position)
	{
		return true;
	}

	public virtual void BeginPlacement(PlacementOperation operation)
	{
	}

	public virtual void EndPlacement(PlacementOperation operation)
	{
		InfoTextEnterArea.Stop(ref infoTextEnterArea);
	}

	public virtual Rect GetPosition(PlacementOperation operation, DesignItem item)
	{
		return GetPositionRelativeToContainer(operation, item);
	}

	public Rect GetPositionRelativeToContainer(PlacementOperation operation, DesignItem item)
	{
		if (item.View == null)
		{
			return Rect.Empty;
		}
		Point location = item.View.TranslatePoint(default, operation.CurrentContainer.View);
		return new Rect(location, PlacementOperation.GetRealElementSize(item.View));
	}

	public virtual void BeforeSetPosition(PlacementOperation operation)
	{
	}

	public virtual bool CanPlaceItem(PlacementInformation info)
	{
		return true;
	}

	public virtual void SetPosition(PlacementInformation info)
	{
		if (info.Operation.Type != PlacementType.Move && info.Operation.Type != PlacementType.MovePoint && info.Operation.Type != PlacementType.MoveAndIgnoreOtherContainers)
		{
			ModelTools.Resize(info.Item, info.Bounds.Width, info.Bounds.Height);
		}
	}

	public virtual bool CanLeaveContainer(PlacementOperation operation)
	{
		if (operation == null)
		{
			return false;
		}
		if (operation.Type == PlacementType.Move && operation.PlacedItems?.FirstOrDefault((PlacementInformation t) => t.Item.Component is TabItem) != null)
		{
			return false;
		}
		return true;
	}

	public virtual void LeaveContainer(PlacementOperation operation)
	{
		foreach (PlacementInformation placedItem in operation.PlacedItems)
		{
			DesignItemProperty parentProperty = placedItem.Item.ParentProperty;
			if (parentProperty.IsCollection)
			{
				parentProperty.CollectionElements.Remove(placedItem.Item);
			}
			else
			{
				parentProperty.Reset();
			}
		}
	}

	public virtual bool CanEnterContainer(PlacementOperation operation, bool shouldAlwaysEnter)
	{
		bool flag = internalCanEnterContainer(operation);
		if (!flag || shouldAlwaysEnter || Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt))
		{
			return flag;
		}
		InfoTextEnterArea.Start(activeRectInActiveContainer: new Rect(0.0, 0.0, ((FrameworkElement)ExtendedItem.View).ActualWidth, ((FrameworkElement)ExtendedItem.View).ActualHeight), grayOut: ref infoTextEnterArea, services: Services, activeContainer: ExtendedItem.View, text: Translations.Instance.PressAltText);
		return false;
	}

	private bool internalCanEnterContainer(PlacementOperation operation)
	{
		InfoTextEnterArea.Stop(ref infoTextEnterArea);
		if (ExtendedItem.Component is Expander && !((Expander)ExtendedItem.Component).IsExpanded)
		{
			((Expander)ExtendedItem.Component).IsExpanded = true;
		}
		if (ExtendedItem is XamlDesignItem { XamlObject: not null } xamlDesignItem && !xamlDesignItem.XamlObject.CanBeContained)
		{
			return false;
		}
		if (ExtendedItem.Component is UserControl && ExtendedItem.ComponentType != typeof(UserControl))
		{
			return false;
		}
		if (ExtendedItem.Component is Decorator)
		{
			return ((Decorator)ExtendedItem.Component).Child == null;
		}
		if (ExtendedItem.ContentProperty.IsCollection)
		{
			return CollectionSupport.CanCollectionAdd(ExtendedItem.ContentProperty.ReturnType, operation.PlacedItems.Select((PlacementInformation p) => p.Item.Component));
		}
		if (ExtendedItem.ContentProperty.ReturnType == typeof(string))
		{
			return false;
		}
		object valueOnInstance = ExtendedItem.ContentProperty.ValueOnInstance;
		return ExtendedItem.ContentProperty.Value == null && valueOnInstance is string && string.IsNullOrEmpty(valueOnInstance as string);
	}

	public virtual void EnterContainer(PlacementOperation operation)
	{
		if (ExtendedItem.ContentProperty.IsCollection)
		{
			foreach (PlacementInformation placedItem in operation.PlacedItems)
			{
				ExtendedItem.ContentProperty.CollectionElements.Add(placedItem.Item);
			}
		}
		else
		{
			ExtendedItem.ContentProperty.SetValue(operation.PlacedItems[0].Item);
		}
		if (operation.Type != PlacementType.AddItem)
		{
			return;
		}
		foreach (PlacementInformation placedItem2 in operation.PlacedItems)
		{
			SetPosition(placedItem2);
		}
	}

	public virtual Point PlacePoint(Point point)
	{
		return new Point(Math.Round(point.X), Math.Round(point.Y));
	}
}
