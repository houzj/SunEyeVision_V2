using System.Collections.Generic;
using SunEyeVision.FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.Extensions;
using ICSharpCode.WpfDesign.Extensions;

namespace SunEyeVision.FrontendUI.Design.Extensions;

[ExtensionFor(typeof(DockControl))]
public class DockControlPlacementBehavior : DefaultPlacementBehavior
{
	public override bool CanPlace(IEnumerable<DesignItem> childItems, PlacementType type, PlacementAlignment position)
	{
		return false;
	}
}
