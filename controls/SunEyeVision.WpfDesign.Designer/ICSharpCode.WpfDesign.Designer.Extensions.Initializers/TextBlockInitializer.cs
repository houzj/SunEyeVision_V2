using System.Windows;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions.Initializers;

[ExtensionFor(typeof(TextBlock))]
public class TextBlockInitializer : DefaultInitializer
{
	public override void InitializeDefaults(DesignItem item)
	{
		DesignItemProperty designItemProperty = item.Properties["Text"];
		if (designItemProperty.ValueOnInstance == null || designItemProperty.ValueOnInstance.ToString() == "")
		{
			designItemProperty.SetValue(item.ComponentType.Name);
			item.Properties[FrameworkElement.WidthProperty].Reset();
			item.Properties[FrameworkElement.HeightProperty].Reset();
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
