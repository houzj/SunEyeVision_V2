using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

public class ParameterCollection : IParameterCollection, IList, ICollection, IEnumerable
{
	private struct ArgumentInfo(int index, ParameterInfo parameterInfo)
	{
		public readonly int Index = index;

		public readonly string Name = parameterInfo.Name;

		public readonly ParameterInfo ParameterInfo = parameterInfo;
	}

	private readonly List<ArgumentInfo> _argumentInfo;

	private readonly object[] _arguments;

	public object this[string parameterName]
	{
		get
		{
			return _arguments[_argumentInfo[IndexForInputParameterName(parameterName)].Index];
		}
		set
		{
			_arguments[_argumentInfo[IndexForInputParameterName(parameterName)].Index] = value;
		}
	}

	public object this[int index]
	{
		get
		{
			return _arguments[_argumentInfo[index].Index];
		}
		set
		{
			_arguments[_argumentInfo[index].Index] = value;
		}
	}

	public bool IsReadOnly { get; }

	public bool IsFixedSize { get; } = true;

	public int Count => _argumentInfo.Count;

	public object SyncRoot => this;

	public bool IsSynchronized => false;

	public ParameterCollection(object[] arguments, ParameterInfo[] argumentInfo, Predicate<ParameterInfo> isArgumentPartOfCollection)
	{
		Guard.ArgumentNotNull(arguments, "arguments");
		Guard.ArgumentNotNull(isArgumentPartOfCollection, "isArgumentPartOfCollection");
		_arguments = arguments;
		_argumentInfo = new List<ArgumentInfo>();
		for (int i = 0; i < argumentInfo.Length; i++)
		{
			if (isArgumentPartOfCollection(argumentInfo[i]))
			{
				_argumentInfo.Add(new ArgumentInfo(i, argumentInfo[i]));
			}
		}
	}

	private int IndexForInputParameterName(string paramName)
	{
		for (int i = 0; i < _argumentInfo.Count; i++)
		{
			if (_argumentInfo[i].Name == paramName)
			{
				return i;
			}
		}
		throw new ArgumentException("Invalid parameter Name", "paramName");
	}

	public ParameterInfo GetParameterInfo(int index)
	{
		return _argumentInfo[index].ParameterInfo;
	}

	public ParameterInfo GetParameterInfo(string parameterName)
	{
		return _argumentInfo[IndexForInputParameterName(parameterName)].ParameterInfo;
	}

	public string ParameterName(int index)
	{
		return _argumentInfo[index].Name;
	}

	public bool ContainsParameter(string parameterName)
	{
		return _argumentInfo.Any((ArgumentInfo info) => info.Name == parameterName);
	}

	public int Add(object value)
	{
		throw new NotSupportedException();
	}

	public bool Contains(object value)
	{
		return _argumentInfo.Exists((ArgumentInfo info) => _arguments[info.Index]?.Equals(value) ?? (value == null));
	}

	public void Clear()
	{
		throw new NotSupportedException();
	}

	public int IndexOf(object value)
	{
		return _argumentInfo.FindIndex((ArgumentInfo info) => _arguments[info.Index].Equals(value));
	}

	public void Insert(int index, object value)
	{
		throw new NotSupportedException();
	}

	public void Remove(object value)
	{
		throw new NotSupportedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	public void CopyTo(Array array, int index)
	{
		int destIndex = 0;
		_argumentInfo.GetRange(index, _argumentInfo.Count - index).ForEach((ArgumentInfo info) =>
		{
			array.SetValue(_arguments[info.Index], destIndex);
			int num = destIndex + 1;
			destIndex = num;
		});
	}

	public IEnumerator GetEnumerator()
	{
		int i = 0;
		while (i < _argumentInfo.Count)
		{
			yield return _arguments[_argumentInfo[i].Index];
			int num = i + 1;
			i = num;
		}
	}
}
