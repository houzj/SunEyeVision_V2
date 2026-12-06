using System;
using System.Collections.Generic;

namespace ICSharpCode.WpfDesign.Designer.Xaml;

internal sealed class XamlModelPropertyCollection : DesignItemPropertyCollection
{
	private XamlDesignItem _item;

	private Dictionary<string, XamlModelProperty> propertiesDictionary = new Dictionary<string, XamlModelProperty>();

	public XamlModelPropertyCollection(XamlDesignItem item)
	{
		_item = item;
	}

	public override DesignItemProperty GetProperty(string name)
	{
		if (propertiesDictionary.TryGetValue(name, out var value))
		{
			return value;
		}
		try
		{
			value = new XamlModelProperty(_item, _item.XamlObject.FindOrCreateProperty(name));
			propertiesDictionary.Add(name, value);
		}
		catch (ArgumentException)
		{
			return null;
		}
		return value;
	}

	public override DesignItemProperty GetAttachedProperty(Type ownerType, string name)
	{
		return new XamlModelProperty(_item, _item.XamlObject.FindOrCreateAttachedProperty(ownerType, name));
	}

	public override IEnumerator<DesignItemProperty> GetEnumerator()
	{
		foreach (XamlModelProperty value in propertiesDictionary.Values)
		{
			yield return value;
		}
	}

	public override bool ContainsKeyProperty(string name)
	{
		return propertiesDictionary.ContainsKey(name);
	}
}
