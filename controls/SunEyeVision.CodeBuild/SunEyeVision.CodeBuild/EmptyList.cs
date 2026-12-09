using System;
using System.Collections;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

[Serializable]
public sealed class EmptyList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IEnumerator<T>, IDisposable, IEnumerator, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	public static readonly EmptyList<T> Instance = new EmptyList<T>();

	public T this[int index]
	{
		get
		{
			throw new ArgumentOutOfRangeException("index");
		}
		set
		{
			throw new ArgumentOutOfRangeException("index");
		}
	}

	public int Count => 0;

	bool ICollection<T>.IsReadOnly => true;

	T IEnumerator<T>.Current => default;

	object IEnumerator.Current => default(T);

	private EmptyList()
	{
	}

	int IList<T>.IndexOf(T item)
	{
		return -1;
	}

	void IList<T>.Insert(int index, T item)
	{
		throw new NotSupportedException();
	}

	void IList<T>.RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	void ICollection<T>.Add(T item)
	{
		throw new NotSupportedException();
	}

	void ICollection<T>.Clear()
	{
	}

	bool ICollection<T>.Contains(T item)
	{
		return false;
	}

	void ICollection<T>.CopyTo(T[] array, int arrayIndex)
	{
	}

	bool ICollection<T>.Remove(T item)
	{
		return false;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return this;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return this;
	}

	void IDisposable.Dispose()
	{
	}

	bool IEnumerator.MoveNext()
	{
		return false;
	}

	void IEnumerator.Reset()
	{
	}
}
