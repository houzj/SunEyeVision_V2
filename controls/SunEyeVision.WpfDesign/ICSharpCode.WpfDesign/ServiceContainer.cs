using System;
using System.Collections.Generic;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// The <see cref="T:ICSharpCode.WpfDesign.ServiceContainer" /> is a built-in service that manages the list of services.
/// You can only add services to it, removing or replacing services is not supported because
/// many designers depend on keeping their services available.
/// </summary>
public sealed class ServiceContainer : IServiceProvider
{
	private readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();

	private readonly Dictionary<Type, Delegate> _waitingSubscribers = new Dictionary<Type, Delegate>();

	/// <summary>
	/// Gets a collection of all registered services.
	/// </summary>
	public IEnumerable<object> AllServices => _services.Values;

	/// <summary>
	/// 拖拽多选
	/// </summary>
	public IDragMulSelctionService DragSelection => GetRequiredService<IDragMulSelctionService>();

	/// <summary>
	/// Gets the <see cref="T:ICSharpCode.WpfDesign.ISelectionService" />.
	/// Throws an exception if the service is not found.
	/// </summary>
	public ISelectionService Selection => GetRequiredService<ISelectionService>();

	public IGridPositionChangedService GridPositionChanged => GetRequiredService<IGridPositionChangedService>();

	/// <summary>
	/// Gets the <see cref="T:ICSharpCode.WpfDesign.IToolService" />.
	/// Throws an exception if the service is not found.
	/// </summary>
	public IToolService Tool => GetRequiredService<IToolService>();

	/// <summary>
	/// Gets the <see cref="T:ICSharpCode.WpfDesign.IComponentService" />.
	/// Throws an exception if the service is not found.
	/// </summary>
	public IComponentService Component => GetRequiredService<IComponentService>();

	/// <summary>
	/// Gets the <see cref="T:ICSharpCode.WpfDesign.ViewService" />.
	/// Throws an exception if the service is not found.
	/// </summary>
	public ViewService View => GetRequiredService<ViewService>();

	/// <summary>
	/// Gets the <see cref="P:ICSharpCode.WpfDesign.ServiceContainer.ExtensionManager" />.
	/// Throws an exception if the service is not found.
	/// </summary>
	public ExtensionManager ExtensionManager => GetRequiredService<ExtensionManager>();

	/// <summary>
	/// Gets the <see cref="T:ICSharpCode.WpfDesign.IDesignPanel" />.
	/// Throws an exception if the service is not found.
	/// </summary>
	public IDesignPanel DesignPanel => GetRequiredService<IDesignPanel>();

	/// <summary>
	/// Adds a new service to the container.
	/// </summary>
	/// <param name="serviceInterface">
	/// The type of the service interface to use as a key for the service.
	/// </param>
	/// <param name="serviceInstance">
	/// The service instance implementing that interface.
	/// </param>
	public void AddService(Type serviceInterface, object serviceInstance)
	{
		if (serviceInterface == null)
		{
			throw new ArgumentNullException("serviceInterface");
		}
		if (serviceInstance == null)
		{
			throw new ArgumentNullException("serviceInstance");
		}
		_services.Add(serviceInterface, serviceInstance);
		if (_waitingSubscribers.TryGetValue(serviceInterface, out var value))
		{
			_waitingSubscribers.Remove(serviceInterface);
			value.DynamicInvoke(serviceInstance);
		}
	}

	/// <summary>
	/// Adds a new service to the container or Replaces a existing one.
	/// </summary>
	/// <param name="serviceInterface">
	/// The type of the service interface to use as a key for the service.
	/// </param>
	/// <param name="serviceInstance">
	/// The service instance implementing that interface.
	/// </param>
	public void AddOrReplaceService(Type serviceInterface, object serviceInstance)
	{
		if (serviceInterface == null)
		{
			throw new ArgumentNullException("serviceInterface");
		}
		if (serviceInstance == null)
		{
			throw new ArgumentNullException("serviceInstance");
		}
		if (_services.ContainsKey(serviceInterface))
		{
			_services.Remove(serviceInterface);
		}
		_services.Add(serviceInterface, serviceInstance);
		if (_waitingSubscribers.TryGetValue(serviceInterface, out var value))
		{
			_waitingSubscribers.Remove(serviceInterface);
			value.DynamicInvoke(serviceInstance);
		}
	}

	public void RemoveService(Type serviceInterface)
	{
		if (serviceInterface == null)
		{
			throw new ArgumentNullException("serviceInterface");
		}
		if (_services.ContainsKey(serviceInterface))
		{
			_services.Remove(serviceInterface);
		}
	}

	/// <summary>
	/// Gets the service object of the specified type.
	/// Returns null when the service is not available.
	/// </summary>
	public object GetService(Type serviceType)
	{
		_services.TryGetValue(serviceType, out var value);
		return value;
	}

	/// <summary>
	/// Gets the service object of the type T.
	/// Returns null when the service is not available.
	/// </summary>
	public T GetService<T>() where T : class
	{
		return (T)GetService(typeof(T));
	}

	/// <summary>
	/// Subscribes to the service of type T.
	/// serviceAvailableAction will be called after the service gets available. If the service is already available,
	/// the action will be called immediately.
	/// </summary>
	public void RunWhenAvailable<T>(Action<T> serviceAvailableAction) where T : class
	{
		T service = GetService<T>();
		if (service != null)
		{
			serviceAvailableAction(service);
			return;
		}
		Type typeFromHandle = typeof(T);
		if (_waitingSubscribers.TryGetValue(typeFromHandle, out var value))
		{
			_waitingSubscribers[typeFromHandle] = Delegate.Combine(value, serviceAvailableAction);
		}
		else
		{
			_waitingSubscribers[typeFromHandle] = serviceAvailableAction;
		}
	}

	/// <summary>
	/// Gets a required service.
	/// Never returns null; instead a ServiceRequiredException is thrown when the service cannot be found.
	/// </summary>
	public T GetRequiredService<T>() where T : class
	{
		T val = (T)GetService(typeof(T));
		if (val == null)
		{
			throw new ServiceRequiredException(typeof(T));
		}
		return val;
	}
}
