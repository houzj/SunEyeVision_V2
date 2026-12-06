using System;
using System.Collections.Generic;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Base class for extension servers that create extensions that derive from <see cref="T:ICSharpCode.WpfDesign.Extensions.DefaultExtension" />.
/// </summary>
public abstract class DefaultExtensionServer : ExtensionServer
{
	internal sealed class Permanent : DefaultExtensionServer
	{
		public override bool ShouldApplyExtensions(DesignItem extendedItem)
		{
			return true;
		}
	}

	internal sealed class PermanentWithDesignPanel : DefaultExtensionServer
	{
		public override bool ShouldApplyExtensions(DesignItem extendedItem)
		{
			return Services.GetService(typeof(IDesignPanel)) != null;
		}
	}

	/// <summary>
	/// This event is raised when ShouldApplyExtensions is invalidated for a set of items.
	/// </summary>
	public override event EventHandler<DesignItemCollectionEventArgs> ShouldApplyExtensionsInvalidated;

	/// <summary>
	/// Creates an instance of the DefaultExtension and calls OnInitialize on it.
	/// </summary>
	public override Extension CreateExtension(Type extensionType, DesignItem extendedItem)
	{
		DefaultExtension defaultExtension = (DefaultExtension)Activator.CreateInstance(extensionType);
		defaultExtension.InitializeDefaultExtension(extendedItem);
		return defaultExtension;
	}

	/// <summary>
	/// Calls OnRemove() on the DefaultExtension.
	/// </summary>
	public override void RemoveExtension(Extension extension)
	{
		DefaultExtension defaultExtension = extension as DefaultExtension;
		defaultExtension.CallOnRemove();
	}

	/// <summary>
	/// Raise the ShouldApplyExtensionsInvalidated event for the specified set of design items.
	/// </summary>
	protected void ReapplyExtensions(ICollection<DesignItem> items)
	{
		if (ShouldApplyExtensionsInvalidated != null)
		{
			ShouldApplyExtensionsInvalidated(this, new DesignItemCollectionEventArgs(items));
		}
	}
}
