using System.Collections.Generic;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Extensions;

namespace FrontendUI.Design.Extensions;

[ExtensionFor(typeof(TitleBarHandle))]
public class TitleBarHandleExtention : SelectionAdornerProvider
{
	protected override void OnInitialized()
	{
		((AdornerProvider)this).OnInitialized();
		DesignItem parent = ((DefaultExtension)this).ExtendedItem.Parent;
		object obj;
		if (parent == null)
		{
			obj = null;
		}
		else
		{
			DesignItem parent2 = parent.Parent;
			obj = ((parent2 != null) ? parent2.Component : null);
		}
		if (obj is CustomTitleBar)
		{
			ISelectionService selection = ((DefaultExtension)this).ExtendedItem.Services.Selection;
			List<DesignItem> list = new List<DesignItem>();
			DesignItem parent3 = ((DefaultExtension)this).ExtendedItem.Parent;
			list.Add((parent3 != null) ? parent3.Parent : null);
			selection.SetSelectedComponents((ICollection<DesignItem>)list, (SelectionTypes)2);
		}
	}
}
