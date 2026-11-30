using System;
using System.Collections.Generic;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public abstract class DefaultExtensionServer : ExtensionServer
{
	public override event EventHandler<ExtensionItemCollectionEventArgs> ShouldApplyExtensionsInvalidated;

	public override Extension CreateExtension(Type extensionType, IExtensionItem extendedItem)
	{
		DefaultExtension defaultExtension = (DefaultExtension)Activator.CreateInstance(extensionType);
		defaultExtension.Server = this;
		defaultExtension.InitializeDefaultExtension(extendedItem);
		return defaultExtension;
	}

	public override void RemoveExtension(Extension extension)
	{
		DefaultExtension defaultExtension = extension as DefaultExtension;
		defaultExtension.CallOnRemove();
	}

	protected void ReapplyExtensions(ICollection<IExtensionItem> items)
	{
		if (ShouldApplyExtensionsInvalidated != null)
		{
			ShouldApplyExtensionsInvalidated(this, new ExtensionItemCollectionEventArgs(items));
		}
	}
}
