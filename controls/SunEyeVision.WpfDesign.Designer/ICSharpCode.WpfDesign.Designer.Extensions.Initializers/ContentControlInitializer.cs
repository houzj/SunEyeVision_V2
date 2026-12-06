using System.Windows;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions.Initializers;

[ExtensionFor(typeof(ContentControl))]
public class ContentControlInitializer : DefaultInitializer
{
	public override void InitializeDefaults(DesignItem item)
	{
		if (item.Component is Button)
		{
			DesignItemProperty designItemProperty = item.Properties["Content"];
			if (designItemProperty.ValueOnInstance == null)
			{
				designItemProperty.SetValue(item.ComponentType.Name);
			}
		}
		DesignItemProperty designItemProperty2 = item.Properties["VerticalAlignment"];
		if (designItemProperty2.ValueOnInstance == null)
		{
			designItemProperty2.SetValue(VerticalAlignment.Center);
		}
		DesignItemProperty designItemProperty3 = item.Properties["HorizontalAlignment"];
		if (designItemProperty3.ValueOnInstance == null)
		{
			designItemProperty3.SetValue(HorizontalAlignment.Center);
		}
	}
}
