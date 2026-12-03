using System;
using System.Collections.Generic;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public class ExtensionItemCollectionEventArgs : EventArgs
{
	private readonly ICollection<IExtensionItem> _items;

	public ICollection<IExtensionItem> Items => _items;

	public ExtensionItemCollectionEventArgs(ICollection<IExtensionItem> items)
	{
		_items = items;
	}
}
