using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Security;
using System.Xml;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

[Serializable]
public class ReadOnlyPropertiesDictionary : ISerializable, IDictionary, ICollection, IEnumerable
{
	private readonly Hashtable m_hashtable = new Hashtable();

	public virtual object this[string key]
	{
		get
		{
			return InnerHashtable[key];
		}
		set
		{
			throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
		}
	}

	protected Hashtable InnerHashtable => m_hashtable;

	bool IDictionary.IsReadOnly => true;

	object IDictionary.this[object key]
	{
		get
		{
			if (!(key is string))
			{
				throw new ArgumentException("key must be a string");
			}
			return InnerHashtable[key];
		}
		set
		{
			throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
		}
	}

	ICollection IDictionary.Values => InnerHashtable.Values;

	ICollection IDictionary.Keys => InnerHashtable.Keys;

	bool IDictionary.IsFixedSize => InnerHashtable.IsFixedSize;

	bool ICollection.IsSynchronized => InnerHashtable.IsSynchronized;

	public int Count => InnerHashtable.Count;

	object ICollection.SyncRoot => InnerHashtable.SyncRoot;

	public ReadOnlyPropertiesDictionary()
	{
	}

	public ReadOnlyPropertiesDictionary(ReadOnlyPropertiesDictionary propertiesDictionary)
	{
		foreach (DictionaryEntry item in (IEnumerable)propertiesDictionary)
		{
			InnerHashtable.Add(item.Key, item.Value);
		}
	}

	protected ReadOnlyPropertiesDictionary(SerializationInfo info, StreamingContext context)
	{
		foreach (SerializationEntry item in info)
		{
			InnerHashtable[XmlConvert.DecodeName(item.Name)] = item.Value;
		}
	}

	public string[] GetKeys()
	{
		string[] array = new string[InnerHashtable.Count];
		InnerHashtable.Keys.CopyTo(array, 0);
		return array;
	}

	public bool Contains(string key)
	{
		return InnerHashtable.Contains(key);
	}

	[SecurityCritical]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		foreach (DictionaryEntry item in InnerHashtable.Clone() as IDictionary)
		{
			string text = item.Key as string;
			object value = item.Value;
			if (text != null && value != null && value.GetType().IsSerializable)
			{
				info.AddValue(XmlConvert.EncodeLocalName(text), value);
			}
		}
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return InnerHashtable.GetEnumerator();
	}

	void IDictionary.Remove(object key)
	{
		throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
	}

	bool IDictionary.Contains(object key)
	{
		return InnerHashtable.Contains(key);
	}

	public virtual void Clear()
	{
		throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
	}

	void IDictionary.Add(object key, object value)
	{
		throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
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
