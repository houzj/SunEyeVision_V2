using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.Services;

public class ComponentPropertyService : IComponentPropertyService
{
	protected HashSet<string> IgnoreTypes = new HashSet<string>(new string[13]
	{
		typeof(XmlAttributeProperties).Name,
		typeof(Typography).Name,
		typeof(ContextMenuService).Name,
		typeof(DesignerProperties).Name,
		typeof(InputLanguageManager).Name,
		typeof(InputMethod).Name,
		typeof(KeyboardNavigation).Name,
		typeof(NumberSubstitution).Name,
		typeof(RenderOptions).Name,
		typeof(TextSearch).Name,
		typeof(ToolTipService).Name,
		typeof(Validation).Name,
		typeof(Stylus).Name
	});

	public virtual IEnumerable<MemberDescriptor> GetAvailableProperties(DesignItem designItem)
	{
		return from x in TypeHelper.GetAvailableProperties(designItem.Component)
			where !x.Name.Contains(".") || !IgnoreTypes.Contains(x.Name.Split('.')[0])
			select x;
	}

	public virtual IEnumerable<MemberDescriptor> GetAvailableEvents(DesignItem designItem)
	{
		return TypeHelper.GetAvailableEvents(designItem.ComponentType);
	}

	public virtual IEnumerable<MemberDescriptor> GetCommonAvailableProperties(IEnumerable<DesignItem> designItems)
	{
		return from x in TypeHelper.GetCommonAvailableProperties(designItems.Select((DesignItem t) => t.Component))
			where !x.Name.Contains(".") || !IgnoreTypes.Contains(x.Name.Split('.')[0])
			select x;
	}
}
