using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using SunEyeVision.FrontendUI.Design.Extension;

namespace SunEyeVision.FrontendUI.Design.Helper;

internal static class PropertyFilter
{
	private static readonly Dictionary<Type, PropertyDescriptorCollection> PropertyDescriptorCollections = new Dictionary<Type, PropertyDescriptorCollection>();

	public static PropertyDescriptorCollection FilterProperties(this Type type, string[] filters)
	{
		if (PropertyDescriptorCollections.TryGetValue(type, out var value))
		{
			return value;
		}
		bool showAll = filters == null || filters.Length == 0;
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(type);
		PropertyDescriptor[] properties2 = (from PropertyDescriptor p in properties
			where showAll || filters.Contains(p.Name)
			select new CustomPropertyDescriptor(p)).ToArray();
		value = new PropertyDescriptorCollection(properties2, readOnly: true);
		PropertyDescriptorCollections.Add(type, value);
		return value;
	}

	public static PropertyDescriptorCollection Properties(this Type type)
	{
		if (PropertyDescriptorCollections.TryGetValue(type, out var value))
		{
			return value;
		}
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(type);
		PropertyDescriptor[] properties2 = (from PropertyDescriptor p in properties
			select new CustomPropertyDescriptor(p)).ToArray();
		value = new PropertyDescriptorCollection(properties2, readOnly: true);
		PropertyDescriptorCollections.Add(type, value);
		return value;
	}
}
