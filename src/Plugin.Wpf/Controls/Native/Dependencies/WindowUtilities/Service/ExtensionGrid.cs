using System.Windows.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public class ExtensionGrid : Grid, IExtensionItem
{
	private ExtensionItemDecorator extensionItemHelper;

	public ExtensionItemDecorator ExtensionDecorator => extensionItemHelper;

	public ExtensionGrid()
	{
		extensionItemHelper = new ExtensionItemDecorator(this);
	}
}
