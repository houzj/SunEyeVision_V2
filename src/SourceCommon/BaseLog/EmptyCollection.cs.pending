using System;
using System.Collections;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

[Serializable]
public sealed class EmptyCollection : ICollection, IEnumerable
{
	private static readonly EmptyCollection s_instance = new EmptyCollection();

	public static EmptyCollection Instance => s_instance;

	public bool IsSynchronized => true;

	public int Count => 0;

	public object SyncRoot => this;

	private EmptyCollection()
	{
	}

	public void CopyTo(Array array, int index)
	{
	}

	public IEnumerator GetEnumerator()
	{
		return NullEnumerator.Instance;
	}
}
