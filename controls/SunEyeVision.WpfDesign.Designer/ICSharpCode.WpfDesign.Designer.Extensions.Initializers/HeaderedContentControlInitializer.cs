using System.Windows.Controls;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions.Initializers;

[ExtensionFor(typeof(HeaderedContentControl), OverrideExtension = typeof(ContentControlInitializer))]
public class HeaderedContentControlInitializer : DefaultInitializer
{
	public override void InitializeDefaults(DesignItem item)
	{
		DesignItemProperty designItemProperty = item.Properties["Header"];
		if (designItemProperty.ValueOnInstance == null)
		{
			designItemProperty.SetValue(item.ComponentType.Name);
		}
		DesignItemProperty designItemProperty2 = item.Properties["Content"];
		if (designItemProperty2.ValueOnInstance != null)
		{
			return;
		}
		if (UIHelpers.HeaderContentControlAddType == null)
		{
			designItemProperty2.SetValue(new PanelInstanceFactory().CreateInstance(typeof(Grid)));
			return;
		}
		IAutoStretchBehavior autoStretchBehavior = new PanelInstanceFactory().CreateInstance(UIHelpers.HeaderContentControlAddType) as IAutoStretchBehavior;
		designItemProperty2.SetValue(autoStretchBehavior);
		IAutoStretchBehavior autoStretchBehavior2;
		if ((autoStretchBehavior2 = autoStretchBehavior) != null)
		{
			autoStretchBehavior2.AutoStrech(1, 1);
		}
	}
}
