using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Linq;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class DynamicRow : DynamicObject, INotifyPropertyChanged
{
	private readonly Dictionary<string, object> _properties = new Dictionary<string, object>();

	[field: NonSerialized]
	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public object GetPropertyValue(string propertyName)
	{
		if (_properties.TryGetValue(propertyName, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetPropertyValue(string propertyName, object value)
	{
		if (_properties.ContainsKey(propertyName))
		{
			_properties[propertyName] = value;
			NotifyPropertyChanged(propertyName);
		}
		else
		{
			_properties.Add(propertyName, value);
			NotifyPropertyChanged(propertyName);
		}
	}

	public override string ToString()
	{
		return _properties.Values.Aggregate("", (string current, object value) => current + $"{value} ");
	}

	public override bool TrySetMember(SetMemberBinder binder, object value)
	{
		if (!_properties.Keys.Contains(binder.Name))
		{
			_properties.Add(binder.Name, value.ToString());
		}
		return true;
	}

	public override bool TryGetMember(GetMemberBinder binder, out object result)
	{
		return _properties.TryGetValue(binder.Name, out result);
	}
}
