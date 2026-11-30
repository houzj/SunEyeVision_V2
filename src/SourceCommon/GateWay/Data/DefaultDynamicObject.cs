using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace SunEyeVision.SourceCommon.GateWay.Data;

public class DefaultDynamicObject : DynamicObject
{
	private Dictionary<string, object> Properties = new Dictionary<string, object>();

	public void AddProperty(string propertyName, object value = null)
	{
		if (!Properties.Keys.Contains(propertyName))
		{
			Properties.Add(propertyName, value);
			return;
		}
		throw new Exception("Name Exist!");
	}

	public void RemoveProperty(string propertyName)
	{
		if (Properties.Keys.Contains(propertyName))
		{
			Properties.Remove(propertyName);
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

	public Dictionary<string, object> GetProperties()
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
