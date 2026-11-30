using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.SourceCommon.GateWay.BaseXml;

public class NameList : ICollection<IName>, IEnumerable<IName>, IEnumerable, ICollection
{
	private Hashtable hashtable;

	public int Count => hashtable.Count;

	public bool IsReadOnly => hashtable.IsReadOnly;

	public object SyncRoot => hashtable.Values;

	public bool IsSynchronized => true;

	public IName this[string name] => (IName)hashtable[name];

	public NameList()
	{
		hashtable = new Hashtable();
	}

	public void Add(IName item)
	{
		if (!hashtable.Contains(item.Name))
		{
			hashtable.Add(item.Name, item);
		}
	}

	public void Clear()
	{
		hashtable.Clear();
	}

	public bool Contains(IName item)
	{
		return hashtable.ContainsValue(item);
	}

	public void CopyTo(IName[] array, int arrayIndex)
	{
		hashtable.Values.CopyTo(array, arrayIndex);
	}

	public IEnumerator<IName> GetEnumerator()
	{
		return hashtable.Values.OfType<IName>().GetEnumerator();
	}

	public bool Remove(IName item)
	{
		if (hashtable[item.Name] == item)
		{
			hashtable.Remove(item.Name);
			return true;
		}
		return false;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return hashtable.Values.GetEnumerator();
	}

	public void CopyTo(Array array, int index)
	{
		hashtable.Values.CopyTo(array, index);
	}
}
