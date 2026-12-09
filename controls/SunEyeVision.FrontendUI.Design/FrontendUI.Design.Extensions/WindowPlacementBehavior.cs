using System.Collections.Generic;
using System.Windows;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.Extensions;
using ICSharpCode.WpfDesign.Extensions;

namespace SunEyeVision.FrontendUI.Design.Extensions;

[ExtensionFor(typeof(Window))]
public class WindowPlacementBehavior : DefaultPlacementBehavior
{
	public override bool CanPlace(IEnumerable<DesignItem> childItems, PlacementType type, PlacementAlignment position)
	{
		return false;
	}
}
