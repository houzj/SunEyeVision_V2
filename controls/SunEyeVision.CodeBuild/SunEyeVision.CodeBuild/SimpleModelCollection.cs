using System;
using System.Collections;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public class SimpleModelCollection<T> : IMutableModelCollection<T>, IModelCollection<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ICollection<T>
{
	private readonly ModelCollectionChangedEvent<T> collectionChangedEvent = new ModelCollectionChangedEvent<T>();

	private readonly List<T> list;

	private List<T> addedItems;

	private List<T> removedItems;

	private bool isWithinBatchOperation;

	private bool isRaisingEvent;

	public int Count => list.Count;

	bool ICollection<T>.IsReadOnly => false;

	public event ModelCollectionChangedEventHandler<T> CollectionChanged
	{
		add
		{
			collectionChangedEvent.AddHandler(value);
		}
		remove
		{
			collectionChangedEvent.RemoveHandler(value);
		}
	}

	public SimpleModelCollection()
	{
		list = new List<T>();
	}

	protected void CheckReentrancy()
	{
		if (isRaisingEvent)
		{
			throw new InvalidOperationException("Cannot modify the collection from within the CollectionChanged event.");
		}
	}

	protected virtual void ValidateItem(T item)
	{
	}

	private void RaiseEventIfNotInBatch()
	{
		if (isWithinBatchOperation)
		{
			return;
		}
		IReadOnlyCollection<T> readOnlyCollection = removedItems;
		IReadOnlyCollection<T> readOnlyCollection2 = addedItems;
		removedItems = null;
		addedItems = null;
		isRaisingEvent = true;
		try
		{
			OnCollectionChanged(readOnlyCollection ?? EmptyList<T>.Instance, readOnlyCollection2 ?? EmptyList<T>.Instance);
		}
		finally
		{
			isRaisingEvent = false;
		}
	}

	protected virtual void OnCollectionChanged(IReadOnlyCollection<T> removedItems, IReadOnlyCollection<T> addedItems)
	{
		collectionChangedEvent.Fire(removedItems, addedItems);
	}

	public virtual IDisposable BatchUpdate()
	{
		if (isWithinBatchOperation)
		{
			return null;
		}
		isWithinBatchOperation = true;
		return new CallbackOnDispose(() =>
		{
			isWithinBatchOperation = false;
			if (removedItems != null || addedItems != null)
			{
				RaiseEventIfNotInBatch();
			}
		});
	}

	public IReadOnlyCollection<T> CreateSnapshot()
	{
		return list.ToArray();
	}

	public bool Contains(T item)
	{
		return list.Contains(item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		list.CopyTo(array, arrayIndex);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return list.GetEnumerator();
	}

	protected virtual void OnRemove(T item)
	{
		if (addedItems == null || !addedItems.Remove(item))
		{
			if (removedItems == null)
			{
				removedItems = new List<T>();
			}
			removedItems.Add(item);
		}
	}

	protected virtual void OnAdd(T item)
	{
		if (removedItems == null || !removedItems.Remove(item))
		{
			if (addedItems == null)
			{
				addedItems = new List<T>();
			}
			addedItems.Add(item);
		}
	}

	public void Clear()
	{
		CheckReentrancy();
		addedItems = null;
		for (int i = 0; i < list.Count; i++)
		{
			OnRemove(list[i]);
		}
		list.Clear();
		RaiseEventIfNotInBatch();
	}

	public void Add(T item)
	{
		CheckReentrancy();
		ValidateItem(item);
		OnAdd(item);
		list.Add(item);
		RaiseEventIfNotInBatch();
	}

	public void AddRange(IEnumerable<T> items)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		CheckReentrancy();
		try
		{
			foreach (T item in items)
			{
				ValidateItem(item);
				OnAdd(item);
				list.Add(item);
			}
		}
		finally
		{
			RaiseEventIfNotInBatch();
		}
	}

	public bool Remove(T item)
	{
		CheckReentrancy();
		if (list.Remove(item))
		{
			OnRemove(item);
			RaiseEventIfNotInBatch();
			return true;
		}
		return false;
	}

	public int RemoveAll(Predicate<T> predicate)
	{
		CheckReentrancy();
		int num = list.RemoveAll((T obj) =>
		{
			if (predicate(obj))
			{
				OnRemove(obj);
				return true;
			}
			return false;
		});
		if (num > 0)
		{
			RaiseEventIfNotInBatch();
		}
		return num;
	}
}
