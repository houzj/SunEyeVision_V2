using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Threading.Tasks;

namespace SunEyeVision.CodeBuild;

internal sealed class SharpDevelopServiceContainer : IServiceProvider, IServiceContainer, IDisposable
{
	private readonly ConcurrentStack<IServiceProvider> fallbackProviders = new ConcurrentStack<IServiceProvider>();

	private readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

	private readonly List<Type> servicesToDispose = new List<Type>();

	private readonly Dictionary<Type, object> taskCompletionSources = new Dictionary<Type, object>();

	public SharpDevelopServiceContainer()
	{
		services.Add(typeof(SharpDevelopServiceContainer), this);
		services.Add(typeof(IServiceContainer), this);
	}

	public object GetService(Type serviceType)
	{
		object value;
		lock (services)
		{
			if (services.TryGetValue(serviceType, out value) && value is ServiceCreatorCallback serviceCreatorCallback)
			{
				value = serviceCreatorCallback(this, serviceType);
				if (value != null)
				{
					services[serviceType] = value;
					OnServiceInitialized(serviceType, value);
				}
				else
				{
					services.Remove(serviceType);
				}
			}
		}
		if (value != null)
		{
			return value;
		}
		foreach (IServiceProvider fallbackProvider in fallbackProviders)
		{
			value = fallbackProvider.GetService(serviceType);
			if (value != null)
			{
				return value;
			}
		}
		return null;
	}

	public void Dispose()
	{
		Type[] array;
		lock (services)
		{
			array = servicesToDispose.ToArray();
			servicesToDispose.Clear();
		}
		for (int num = array.Length - 1; num >= 0; num--)
		{
			IDisposable disposable = null;
			lock (services)
			{
				if (services.TryGetValue(array[num], out var value))
				{
					disposable = value as IDisposable;
					if (disposable != null)
					{
						services.Remove(array[num]);
					}
				}
			}
			disposable?.Dispose();
		}
	}

	private void OnServiceInitialized(Type serviceType, object serviceInstance)
	{
		if (serviceInstance is IDisposable)
		{
			servicesToDispose.Add(serviceType);
		}
		if (taskCompletionSources.TryGetValue(serviceType, out dynamic value))
		{
			taskCompletionSources.Remove(serviceType);
			value.SetResult((dynamic)serviceInstance);
		}
	}

	public void AddService(Type serviceType, object serviceInstance)
	{
		lock (services)
		{
			services.Add(serviceType, serviceInstance);
			OnServiceInitialized(serviceType, serviceInstance);
		}
	}

	public void AddService(Type serviceType, object serviceInstance, bool promote)
	{
		AddService(serviceType, serviceInstance);
	}

	public void AddService(Type serviceType, ServiceCreatorCallback callback)
	{
		lock (services)
		{
			services.Add(serviceType, callback);
		}
	}

	public void AddService(Type serviceType, ServiceCreatorCallback callback, bool promote)
	{
		AddService(serviceType, callback);
	}

	public void RemoveService(Type serviceType)
	{
		lock (services)
		{
			if (services.TryGetValue(serviceType, out var value))
			{
				services.Remove(serviceType);
				if (value is IDisposable)
				{
					servicesToDispose.Remove(serviceType);
				}
			}
		}
	}

	public void RemoveService(Type serviceType, bool promote)
	{
		RemoveService(serviceType);
	}

	public Task<T> GetFutureService<T>()
	{
		Type typeFromHandle = typeof(T);
		lock (services)
		{
			if (services.ContainsKey(typeFromHandle))
			{
				return Task.FromResult((T)GetService(typeFromHandle));
			}
			if (taskCompletionSources.TryGetValue(typeFromHandle, out var value))
			{
				return ((TaskCompletionSource<T>)value).Task;
			}
			TaskCompletionSource<T> taskCompletionSource = new TaskCompletionSource<T>();
			taskCompletionSources.Add(typeFromHandle, taskCompletionSource);
			return taskCompletionSource.Task;
		}
	}
}
