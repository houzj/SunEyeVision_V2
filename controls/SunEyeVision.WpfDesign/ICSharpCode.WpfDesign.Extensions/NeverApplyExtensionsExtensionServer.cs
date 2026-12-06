using System;

namespace ICSharpCode.WpfDesign.Extensions;

internal sealed class NeverApplyExtensionsExtensionServer : ExtensionServer
{
	public override event EventHandler<DesignItemCollectionEventArgs> ShouldApplyExtensionsInvalidated
	{
		add
		{
		}
		remove
		{
		}
	}

	public override bool ShouldApplyExtensions(DesignItem extendedItem)
	{
		return false;
	}

	public override Extension CreateExtension(Type extensionType, DesignItem extendedItem)
	{
		throw new NotImplementedException();
	}

	public override void RemoveExtension(Extension extension)
	{
		throw new NotImplementedException();
	}
}
