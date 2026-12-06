using System;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Base class for extensions that have an parameter-less constructor and are initialized using the
/// OnInitialize method.
/// </summary>
public class DefaultExtension : Extension
{
	private DesignItem _extendedItem;

	/// <summary>
	/// Gets the item that is being extended by the BehaviorExtension.
	/// </summary>
	public DesignItem ExtendedItem
	{
		get
		{
			if (_extendedItem == null)
			{
				throw new InvalidOperationException("Cannot access BehaviorExtension.ExtendedItem: The property is not initialized yet. Please move initialization logic that depends on ExtendedItem into the OnInitialized method.");
			}
			return _extendedItem;
		}
	}

	/// <summary>
	/// Gets the design context of the extended item. "Context" is equivalent to "ExtendedItem.Context".
	/// </summary>
	public DesignContext Context => ExtendedItem.Context;

	/// <summary>
	/// Gets the service container of the extended item. "Services" is equivalent to "ExtendedItem.Services".
	/// </summary>
	public ServiceContainer Services => ExtendedItem.Services;

	/// <summary>
	/// Is called after the ExtendedItem was set.
	/// Override this method to register your behavior with the item.
	/// </summary>
	protected virtual void OnInitialized()
	{
	}

	/// <summary>
	/// Is called when the extension is removed.
	/// </summary>
	protected virtual void OnRemove()
	{
	}

	internal void CallOnRemove()
	{
		OnRemove();
	}

	internal void InitializeDefaultExtension(DesignItem extendedItem)
	{
		_extendedItem = extendedItem;
		OnInitialized();
	}
}
