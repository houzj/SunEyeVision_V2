using System.Windows.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.Base;

public class ExtensionGrid : Grid, IExtensionItem
{
	private ExtensionItemDecorator extensionItemHelper;

	public ExtensionItemDecorator ExtensionDecorator => extensionItemHelper;

	public ExtensionGrid()
	{
		extensionItemHelper = new ExtensionItemDecorator(this);
	}
}
