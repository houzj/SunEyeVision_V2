using System;
using System.Collections.Generic;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.Base;

public class ExtensionItemCollectionEventArgs : EventArgs
{
	private readonly ICollection<IExtensionItem> _items;

	public ICollection<IExtensionItem> Items => _items;

	public ExtensionItemCollectionEventArgs(ICollection<IExtensionItem> items)
	{
		_items = items;
	}
}
