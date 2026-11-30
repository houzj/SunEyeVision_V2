using System;
using System.Collections;
using System.Runtime.Serialization;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

[Serializable]
public sealed class PropertiesDictionary : ReadOnlyPropertiesDictionary, ISerializable, IDictionary, ICollection, IEnumerable
{
	public override object this[string key]
	{
		get
		{
			return InnerHashtable[key];
		}
		set
		{
			InnerHashtable[key] = value;
		}
	}

	bool IDictionary.IsReadOnly => false;

	object IDictionary.this[object key]
	{
		get
		{
			if (!(key is string))
			{
				throw new ArgumentException("key must be a string", "key");
			}
			return InnerHashtable[key];
		}
		set
		{
			if (!(key is string))
			{
				throw new ArgumentException("key must be a string", "key");
			}
			InnerHashtable[key] = value;
		}
	}

	ICollection IDictionary.Values => InnerHashtable.Values;

	ICollection IDictionary.Keys => InnerHashtable.Keys;

	bool IDictionary.IsFixedSize => false;

	bool ICollection.IsSynchronized => InnerHashtable.IsSynchronized;

	object ICollection.SyncRoot => InnerHashtable.SyncRoot;

	public PropertiesDictionary()
	{
	}

	public PropertiesDictionary(ReadOnlyPropertiesDictionary propertiesDictionary)
		: base(propertiesDictionary)
	{
	}

	private PropertiesDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public void Remove(string key)
	{
		InnerHashtable.Remove(key);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return InnerHashtable.GetEnumerator();
	}

	void IDictionary.Remove(object key)
	{
		InnerHashtable.Remove(key);
	}

	bool IDictionary.Contains(object key)
	{
		return InnerHashtable.Contains(key);
	}

	public override void Clear()
	{
		InnerHashtable.Clear();
	}

	void IDictionary.Add(object key, object value)
	{
		if (!(key is string))
		{
			throw new ArgumentException("key must be a string", "key");
		}
		InnerHashtable.Add(key, value);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		InnerHashtable.CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)InnerHashtable).GetEnumerator();
	}
}
