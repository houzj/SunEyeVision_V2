using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.Framework.Container.Lifetime;

public class HierarchicalLifetimeManager : SynchronizedLifetimeManager, IFactoryLifetimeManager, ITypeLifetimeManager
{
	private class DisposableAction : IDisposable
	{
		private readonly Action _action;

		public DisposableAction(Action action)
		{
			_action = action ?? throw new ArgumentNullException("action");
		}

		public void Dispose()
		{
			_action();
		}
	}

	private readonly IDictionary<ILifetimeContainer, object> _values = new ConcurrentDictionary<ILifetimeContainer, object>();

	protected override object SynchronizedGetValue(ILifetimeContainer container = null)
	{
		if (!_values.TryGetValue(container ?? throw new ArgumentNullException("container"), out var value))
		{
			return LifetimeManager.NoValue;
		}
		return value;
	}

	protected override void SynchronizedSetValue(object newValue, ILifetimeContainer container = null)
	{
		_values[container ?? throw new ArgumentNullException("container")] = newValue;
		container.Add(new DisposableAction(() =>
		{
			RemoveValue(container);
		}));
	}

	public override void RemoveValue(ILifetimeContainer container = null)
	{
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		if (_values.TryGetValue(container, out var value))
		{
			_values.Remove(container);
			if (value is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	protected override LifetimeManager OnCreateLifetimeManager()
	{
		return new HierarchicalLifetimeManager();
	}

	public override string ToString()
	{
		return "Lifetime:Hierarchical";
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (_values.Count != 0)
			{
				IDisposable[] array = _values.Values.OfType<IDisposable>().ToArray();
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Dispose();
				}
				_values.Clear();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
