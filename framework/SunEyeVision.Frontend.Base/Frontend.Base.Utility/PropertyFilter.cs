using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SunEyeVision.Frontend.Base.Utility;

internal static class PropertyFilter
{
	private static readonly Dictionary<Type, PropertyDescriptorCollection> PropertyDescriptorCollections = new Dictionary<Type, PropertyDescriptorCollection>();

	public static PropertyDescriptorCollection Properties(this Type type)
	{
		if (PropertyDescriptorCollections.TryGetValue(type, out var value))
		{
			return value;
		}
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(type);
		Dictionary<Type, PropertyDescriptorCollection> propertyDescriptorCollections = PropertyDescriptorCollections;
		PropertyDescriptor[] properties2 = (from PropertyDescriptor p in properties
			select new CustomPropertyDescriptor(p)).ToArray();
		propertyDescriptorCollections.Add(type, new PropertyDescriptorCollection(properties2, readOnly: true));
		return PropertyDescriptorCollections[type];
	}
}
