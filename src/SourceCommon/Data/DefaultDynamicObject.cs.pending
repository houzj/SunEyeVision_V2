using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace SunEyeVision.SourceCommon.Data;

public class DefaultDynamicObject : DynamicObject
{
	private ConcurrentDictionary<string, object> Properties = new ConcurrentDictionary<string, object>();

	public void AddProperty(string propertyName, object value = null)
	{
		if (!Properties.Keys.Contains(propertyName))
		{
			Properties.TryAdd(propertyName, value);
		}
		else
		{
			Properties[propertyName] = value;
		}
	}

	public void RemoveProperty(string propertyName)
	{
		if (Properties.Keys.Contains(propertyName))
		{
			Properties.TryRemove(propertyName, out var _);
		}
	}

	public override IEnumerable<string> GetDynamicMemberNames()
	{
		return Properties?.Select((KeyValuePair<string, object> p) => p.Key);
	}

	public override bool TrySetMember(SetMemberBinder binder, object value)
	{
		if (Properties.Keys.Contains(binder.Name))
		{
			Properties[binder.Name] = value;
		}
		return true;
	}

	public override bool TryGetMember(GetMemberBinder binder, out object result)
	{
		return Properties.TryGetValue(binder.Name, out result);
	}

	public ConcurrentDictionary<string, object> GetProperties()
	{
		return Properties;
	}

	public override string ToString()
	{
		return Properties.Values.Aggregate("", (string current, object value) => current + $"{value:f3} ");
	}

	public void Init()
	{
		Properties.Clear();
	}

	public object GetValue(string key)
	{
		Properties.TryGetValue(key, out var value);
		return value;
	}
}
