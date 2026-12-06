using System.Windows;

namespace ICSharpCode.WpfDesign.Designer.Services;

internal sealed class DefaultViewService : ViewService
{
	private readonly DesignContext context;

	public DefaultViewService(DesignContext context)
	{
		this.context = context;
	}

	public override DesignItem GetModel(DependencyObject view)
	{
		return context.Services.Component.GetDesignItem(view);
	}
}
