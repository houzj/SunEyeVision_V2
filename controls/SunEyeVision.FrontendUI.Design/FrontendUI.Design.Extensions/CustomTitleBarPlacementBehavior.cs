using System.Collections.Generic;
using SunEyeVision.FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.Extensions;
using ICSharpCode.WpfDesign.Extensions;

namespace SunEyeVision.FrontendUI.Design.Extensions;

[ExtensionFor(typeof(CustomTitleBar))]
public class CustomTitleBarPlacementBehavior : DefaultPlacementBehavior
{
	public override bool CanPlace(IEnumerable<DesignItem> childItems, PlacementType type, PlacementAlignment position)
	{
		foreach (DesignItem childItem in childItems)
		{
			if (childItem.View is TitleBarHandle)
			{
				return false;
			}
			if (childItem.View is SubRoot && type == PlacementType.Delete)
			{
				return false;
			}
		}
		return true;
	}
}
