using System.Windows.Controls;

namespace Apps.UIHelper.Service.ExtensionControl;

public class ExtensionGrid : Grid, IExtensionItem
{
	private ExtensionItemDecorator extensionItemHelper;

	public ExtensionItemDecorator ExtensionDecorator => extensionItemHelper;

	public ExtensionGrid()
	{
		extensionItemHelper = new ExtensionItemDecorator(this);
	}
}
