using System.Windows;

namespace ICSharpCode.WpfDesign.XamlDom;

internal class StaticResourceWrapper : MarkupExtensionWrapper
{
	public StaticResourceWrapper(XamlObject xamlObject)
		: base(xamlObject)
	{
	}

	public override object ProvideValue()
	{
		StaticResourceExtension staticResourceExtension = XamlObject.Instance as StaticResourceExtension;
		return XamlObject.ServiceProvider.Resolver.FindResource(staticResourceExtension.ResourceKey);
	}
}
