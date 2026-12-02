using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.Framework.Container.Resolution;

public class ParameterOverrides : IEnumerable
{
	private IList<Tuple<string, object>> _values = new List<Tuple<string, object>>();

	public void Add(string key, object value)
	{
		_values.Add(new Tuple<string, object>(key, value));
	}

	public ResolverOverride[] OnType<T>()
	{
		return _values.Select((Tuple<string, object> p) => new ParameterOverride(p.Item1, p.Item2).OnType<T>()).ToArray();
	}

	public ResolverOverride[] OnType(Type targetType)
	{
		return new ResolverOverride[0];
	}

	public IEnumerator GetEnumerator()
	{
		foreach (Tuple<string, object> value in _values)
		{
			yield return new ParameterOverride(value.Item1, value.Item2);
		}
	}
}
