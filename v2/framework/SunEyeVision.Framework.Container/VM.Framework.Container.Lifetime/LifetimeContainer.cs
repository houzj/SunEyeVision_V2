using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.Framework.Container.Lifetime;

public class LifetimeContainer : ILifetimeContainer, IEnumerable<object>, IEnumerable, IDisposable
{
	private readonly List<object> _items = new List<object>();

	public IUnityContainer Container { get; }

	public int Count
	{
		get
		{
			lock (_items)
			{
				return _items.Count;
			}
		}
	}

	public LifetimeContainer(IUnityContainer owner = null)
	{
		Container = owner;
	}

	public void Add(object item)
	{
		lock (_items)
		{
			_items.Add(item);
		}
	}

	public bool Contains(object item)
	{
		lock (_items)
		{
			return _items.Contains(item);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		IDisposable[] array;
		lock (_items)
		{
			array = _items.OfType<IDisposable>().Distinct().Reverse()
				.ToArray();
			_items.Clear();
		}
		List<Exception> list = new List<Exception>();
		IDisposable[] array2 = array;
		foreach (IDisposable disposable in array2)
		{
			try
			{
				disposable.Dispose();
			}
			catch (Exception item)
			{
				list.Add(item);
			}
		}
		if (list.Count == 1)
		{
			throw list.First();
		}
		if (list.Count <= 1)
		{
			return;
		}
		throw new AggregateException(list);
	}

	public IEnumerator<object> GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Remove(object item)
	{
		lock (_items)
		{
			if (_items.Contains(item))
			{
				_items.Remove(item);
			}
		}
	}
}
