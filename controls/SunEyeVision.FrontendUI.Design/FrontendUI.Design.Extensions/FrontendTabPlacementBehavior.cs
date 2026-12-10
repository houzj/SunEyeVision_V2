using System.Collections.Generic;
using System.Linq;
using SunEyeVision.FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.Extensions;
using ICSharpCode.WpfDesign.Extensions;

namespace SunEyeVision.FrontendUI.Design.Extensions;

[ExtensionFor(typeof(FrontendTabControl))]
public class FrontendTabPlacementBehavior : DefaultPlacementBehavior
{
	public override bool CanPlace(IEnumerable<DesignItem> childItems, PlacementType type, PlacementAlignment position)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (type == PlacementType.Delete && childItems.Select((DesignItem p) => p.View).OfType<FrontendTabItem>().Count() > 0 && (((DefaultExtension)this).ExtendedItem.View as FrontendTabControl).Items.Count == 1)
		{
			return false;
		}
		// 原件此处是对基类的非虚调用；直译成强转调用会被编译为 callvirt，
		// 虚分派回本类重写造成自递归（同 SubRootPlacementBehavior 的栈溢出问题）。
		return base.CanPlace(childItems, type, position);
	}

	public override bool CanEnterContainer(PlacementOperation operation, bool shouldAlwaysEnter)
	{
		return false;
	}
}
