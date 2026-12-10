using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace SunEyeVision.CodeBuild;

public class SynchronizedModelCollection<T> : IMutableModelCollection<T>, IModelCollection<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ICollection<T>
{
	private readonly IMutableModelCollection<T> underlyingCollection;

	private readonly object syncRoot;

	public int Count
	{
		get
		{
			lock (syncRoot)
			{
				return underlyingCollection.Count;
			}
		}
	}

	public bool IsReadOnly
	{
		get
		{
			lock (syncRoot)
			{
				return underlyingCollection.IsReadOnly;
			}
		}
	}

	public event ModelCollectionChangedEventHandler<T> CollectionChanged
	{
		add
		{
			lock (syncRoot)
			{
				underlyingCollection.CollectionChanged += value;
			}
		}
		remove
		{
			lock (syncRoot)
			{
				underlyingCollection.CollectionChanged -= value;
			}
		}
	}

	public SynchronizedModelCollection(IMutableModelCollection<T> underlyingCollection)
		: this(underlyingCollection, new object())
	{
	}

	public SynchronizedModelCollection(IMutableModelCollection<T> underlyingCollection, object syncRoot)
	{
		if (underlyingCollection == null)
		{
			throw new ArgumentNullException("underlyingCollection");
		}
		if (syncRoot == null)
		{
			throw new ArgumentNullException("syncRoot");
		}
		this.underlyingCollection = underlyingCollection;
		this.syncRoot = syncRoot;
	}

	public void Clear()
	{
		lock (syncRoot)
		{
			underlyingCollection.Clear();
		}
	}

	public void Add(T item)
	{
		lock (syncRoot)
		{
			underlyingCollection.Add(item);
		}
	}

	public void AddRange(IEnumerable<T> items)
	{
		lock (syncRoot)
		{
			underlyingCollection.AddRange(items);
		}
	}

	public bool Remove(T item)
	{
		lock (syncRoot)
		{
			return underlyingCollection.Remove(item);
		}
	}

	public int RemoveAll(Predicate<T> predicate)
	{
		lock (syncRoot)
		{
			return underlyingCollection.RemoveAll(predicate);
		}
	}

	public IDisposable BatchUpdate()
	{
		Monitor.Enter(syncRoot);
		IDisposable disposable = underlyingCollection.BatchUpdate();
		return new CallbackOnDispose(() =>
		{
			try
			{
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			finally
			{
				Monitor.Exit(syncRoot);
			}
		});
	}

	public IReadOnlyCollection<T> CreateSnapshot()
	{
		lock (syncRoot)
		{
			return underlyingCollection.CreateSnapshot();
		}
	}

	public bool Contains(T item)
	{
		lock (syncRoot)
		{
			return underlyingCollection.Contains(item);
		}
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		lock (syncRoot)
		{
			underlyingCollection.CopyTo(array, arrayIndex);
		}
	}

	public IEnumerator<T> GetEnumerator()
	{
		IEnumerable<T> enumerable;
		lock (syncRoot)
		{
			enumerable = underlyingCollection.CreateSnapshot();
		}
		return enumerable.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
