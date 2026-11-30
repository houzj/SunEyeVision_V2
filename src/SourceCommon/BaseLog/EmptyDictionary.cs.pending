using System;
using System.Collections;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

[Serializable]
public sealed class EmptyDictionary : IDictionary, ICollection, IEnumerable
{
	private static readonly EmptyDictionary s_instance = new EmptyDictionary();

	public static EmptyDictionary Instance => s_instance;

	public bool IsSynchronized => true;

	public int Count => 0;

	public object SyncRoot => this;

	public bool IsFixedSize => true;

	public bool IsReadOnly => true;

	public ICollection Keys => EmptyCollection.Instance;

	public ICollection Values => EmptyCollection.Instance;

	public object this[object key]
	{
		get
		{
			return null;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	private EmptyDictionary()
	{
	}

	public void CopyTo(Array array, int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return NullEnumerator.Instance;
	}

	public void Add(object key, object value)
	{
		throw new InvalidOperationException();
	}

	public void Clear()
	{
		throw new InvalidOperationException();
	}

	public bool Contains(object key)
	{
		return false;
	}

	public IDictionaryEnumerator GetEnumerator()
	{
		return NullDictionaryEnumerator.Instance;
	}

	public void Remove(object key)
	{
		throw new InvalidOperationException();
	}
}
