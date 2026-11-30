using System;
using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public abstract class ExtensionServer
{
	private FrameworkElement _context;

	public FrameworkElement Context
	{
		get
		{
			if (_context == null)
			{
				throw new InvalidOperationException("Cannot access ExtensionServer.Context: The property is not initialized yet. Please move initialization logic that depends on Context into the OnInitialized method.");
			}
			return _context;
		}
	}

	public abstract event EventHandler<ExtensionItemCollectionEventArgs> ShouldApplyExtensionsInvalidated;

	protected virtual void OnInitialized()
	{
	}

	public virtual bool ShouldBeReApplied()
	{
		return false;
	}

	internal void InitializeExtensionServer(FrameworkElement context)
	{
		_context = context;
		OnInitialized();
	}

	public abstract bool ShouldApplyExtensions(IExtensionItem extendedItem);

	public abstract Extension CreateExtension(Type extensionType, IExtensionItem extendedItem);

	public abstract void RemoveExtension(Extension extension);
}
