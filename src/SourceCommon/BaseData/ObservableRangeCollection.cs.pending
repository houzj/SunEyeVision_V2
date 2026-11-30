using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows.Data;

namespace SunEyeVision.SourceCommon.BaseData;

public class ObservableRangeCollection<T> : ObservableCollection<T>
{
	private bool _suppressNotification;

	public override event NotifyCollectionChangedEventHandler CollectionChanged;

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs args)
	{
		if (_suppressNotification)
		{
			return;
		}
		NotifyCollectionChangedEventHandler notifyCollectionChangedEventHandler = CollectionChanged;
		if (notifyCollectionChangedEventHandler == null)
		{
			return;
		}
		foreach (NotifyCollectionChangedEventHandler item in notifyCollectionChangedEventHandler.GetInvocationList().Cast<NotifyCollectionChangedEventHandler>())
		{
			if (item.Target is CollectionView collectionView)
			{
				collectionView.Refresh();
			}
			else
			{
				item(this, args);
			}
		}
	}

	public virtual void AddRange(IEnumerable<T> items)
	{
		_suppressNotification = true;
		int count = Count;
		foreach (T item in items)
		{
			Add(item);
		}
		_suppressNotification = false;
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, items.ToList(), count));
	}

	public void InsertRange(int index, IEnumerable<T> items)
	{
		_suppressNotification = true;
		foreach (T item in items)
		{
			Insert(index, item);
		}
		_suppressNotification = false;
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, items.ToList(), index));
	}

	public void RemoveRange(int start, int count)
	{
		if (Count > start)
		{
			_suppressNotification = true;
			List<object> list = new List<object>();
			if (start + count > Count)
			{
				count = Count - start;
			}
			for (int i = 0; i < count; i++)
			{
				list.Add(base[start]);
				RemoveAt(start);
			}
			_suppressNotification = false;
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, list.ToList(), start));
		}
	}

	public void ReplaceRange(int start, int count)
	{
		if (Count > start)
		{
			_suppressNotification = true;
			List<object> list = new List<object>();
			if (start + count > Count)
			{
				count = Count - start;
			}
			list.Add(base[start]);
			RemoveAt(start);
			_suppressNotification = false;
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, list.ToList(), start));
		}
	}
}
