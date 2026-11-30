using System.ComponentModel.Design;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public class DefaultExtension : Extension
{
	private IExtensionItem _extendedItem;

	public IExtensionItem ExtendedItem
	{
		get
		{
			if (_extendedItem == null)
			{
				throw null;
			}
			return _extendedItem;
		}
	}

	public ServiceContainer Services => ExtendedItem.ExtensionDecorator.Services;

	public ExtensionServer Server { get; internal set; }

	protected virtual void OnInitialized()
	{
	}

	internal void InitializeDefaultExtension(IExtensionItem extendedItem)
	{
		_extendedItem = extendedItem;
		OnInitialized();
	}

	protected virtual void OnRemove()
	{
	}

	internal void CallOnRemove()
	{
		OnRemove();
	}
}
