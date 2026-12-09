using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.Extensions;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.Interfaces;

namespace SunEyeVision.FrontendUI.Design.Extensions;

[ExtensionFor(typeof(SubRoot))]
public class SubRootPlacementBehavior : GridPlacementSupport
{
	public override bool CanEnterContainer(PlacementOperation operation, bool shouldAlwaysEnter)
	{
		if (operation.PlacedItems.Select((PlacementInformation p) => p.Item.View).Count((UIElement p) => p is Root || p is FrontendWindowClone) > 0)
		{
			return false;
		}
		// 原件此处是对基类的非虚调用（IL: call DefaultPlacementBehavior::CanEnterContainer）。
		// 反编译按 ((DefaultPlacementBehavior)this).X() 直译会在重编译后变成 callvirt，
		// 虚分派回本类重写 → 无限自递归（实测栈里该帧重复 10611 次后栈溢出）。
		// 用 base. 还原原件的非虚调用语义。
		return base.CanEnterContainer(operation, shouldAlwaysEnter);
	}

	public override bool CanPlace(IEnumerable<DesignItem> childItems, PlacementType type, PlacementAlignment position)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (childItems.Count() == 1 && type == PlacementType.Resize)
		{
			DesignItem val = childItems.First();
			UIElement view = val.View;
			IAutoStretchBehavior val2;
			if ((val2 = (IAutoStretchBehavior)(object)((view is IAutoStretchBehavior) ? view : null)) != null && val2.AutoStrechA)
			{
				return false;
			}
		}
		// 同上：原件是对基类的非虚调用，必须用 base. 而不是强转后调用。
		return base.CanPlace(childItems, type, position);
	}

	protected override int GetColumnIndex(double x, double y, out FrameworkElement inBorder)
	{
		inBorder = null;
		if (base.grid.ColumnDefinitions.Count == 0)
		{
			return 0;
		}
		FrameworkElement frameworkElement = default;
		int columnIndex = base.GetColumnIndex(x, 0.0, out frameworkElement);
		int rowIndex = base.GetRowIndex(y, 0.0, out frameworkElement);
		Rect rect = new Rect(columnIndex, rowIndex, 1.0, 1.0);
		Rect rect2 = rect;
		rect2.Inflate(-0.01, -0.01);
		foreach (SubBorder item in base.grid.Children.OfType<SubBorder>())
		{
			Rect rect3 = new Rect(Grid.GetColumn(item), Grid.GetRow(item), Grid.GetColumnSpan(item), Grid.GetRowSpan(item));
			Rect rect4 = rect3;
			rect4.Inflate(-0.01, -0.01);
			if (rect2.IntersectsWith(rect4))
			{
				inBorder = item;
				return Grid.GetColumn(item);
			}
		}
		return columnIndex;
	}

	protected override int GetRowIndex(double y, double x, out FrameworkElement inBorder)
	{
		inBorder = null;
		if (base.grid.RowDefinitions.Count == 0)
		{
			return 0;
		}
		FrameworkElement frameworkElement = default;
		int columnIndex = base.GetColumnIndex(x, 0.0, out frameworkElement);
		int rowIndex = base.GetRowIndex(y, 0.0, out frameworkElement);
		Rect rect = new Rect(columnIndex, rowIndex, 1.0, 1.0);
		Rect rect2 = rect;
		rect2.Inflate(-0.01, -0.01);
		foreach (SubBorder item in base.grid.Children.OfType<SubBorder>())
		{
			Rect rect3 = new Rect(Grid.GetColumn(item), Grid.GetRow(item), Grid.GetColumnSpan(item), Grid.GetRowSpan(item));
			Rect rect4 = rect3;
			rect4.Inflate(-0.01, -0.01);
			if (rect2.IntersectsWith(rect4))
			{
				inBorder = item;
				return Grid.GetRow(item);
			}
		}
		return rowIndex;
	}

	public override void SetPosition(PlacementInformation info)
	{
		// 原件是对基类的非虚调用；强转直译会变 callvirt 回到本类重写造成自递归，改用 base.。
		base.SetPosition(info);
	}

	public override void EnterContainer(PlacementOperation operation)
	{
		base.EnterContainer(operation);
		if (!(operation.ExternParam is Vector vector) || 1 == 0 || operation.Type != PlacementType.PasteItem)
		{
			return;
		}
		foreach (PlacementInformation placedItem in operation.PlacedItems)
		{
			int num = (int)placedItem.Item.Properties.GetAttachedProperty(Grid.ColumnProperty).ValueOnInstance;
			int num2 = (int)placedItem.Item.Properties.GetAttachedProperty(Grid.RowProperty).ValueOnInstance;
			placedItem.Item.Properties.GetAttachedProperty(Grid.ColumnProperty).SetValue((object)((double)num + vector.X));
			placedItem.Item.Properties.GetAttachedProperty(Grid.RowProperty).SetValue((object)((double)num2 + vector.Y));
		}
	}
}
