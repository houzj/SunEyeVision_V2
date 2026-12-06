using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace ICSharpCode.WpfDesign.PropertyGrid;

/// <summary>
/// Helper class with static methods to get the list of available properties/events.
/// </summary>
public static class TypeHelper
{
	private static string[] hiddenPropertiesOnWindow = new string[1] { "ClipToBounds" };

	/// <summary>
	/// Gets the available properties common to all input types.
	/// </summary>
	/// <param name="types">List of input types. The list must have at least one element.</param>
	public static IEnumerable<PropertyDescriptor> GetCommonAvailableProperties(IEnumerable<Type> types)
	{
		foreach (PropertyDescriptor pd1 in GetAvailableProperties(types.First()))
		{
			bool propertyOk = true;
			foreach (Type type in types.Skip(1))
			{
				bool typeOk = false;
				foreach (PropertyDescriptor pd2 in GetAvailableProperties(type))
				{
					if (pd1 == pd2)
					{
						typeOk = true;
						break;
					}
				}
				if (!typeOk)
				{
					propertyOk = false;
					break;
				}
			}
			if (propertyOk)
			{
				yield return pd1;
			}
		}
	}

	/// <summary>
	/// Gets the available properties for the type.
	/// </summary>
	public static IEnumerable<PropertyDescriptor> GetAvailableProperties(Type forType)
	{
		foreach (PropertyDescriptor p in TypeDescriptor.GetProperties(forType))
		{
			if (p.IsBrowsable && !p.IsReadOnly && p.Attributes.OfType<ObsoleteAttribute>().Count() == 0 && !p.Name.Contains("."))
			{
				yield return p;
			}
		}
	}

	/// <summary>
	/// Gets the available events for the type.
	/// </summary>
	public static IEnumerable<EventDescriptor> GetAvailableEvents(Type forType)
	{
		foreach (EventDescriptor e in TypeDescriptor.GetEvents(forType))
		{
			if (e.IsBrowsable && e.Attributes.OfType<ObsoleteAttribute>().Count() == 0 && !e.Name.Contains("."))
			{
				yield return e;
			}
		}
	}

	/// <summary>
	/// Gets available properties for an object, includes attached properties also.
	/// </summary>
	public static IEnumerable<PropertyDescriptor> GetAvailableProperties(object element)
	{
		if (element.GetType().FullName == "ICSharpCode.WpfDesign.Designer.Controls.WindowClone")
		{
			foreach (PropertyDescriptor p in TypeDescriptor.GetProperties(element))
			{
				if (p.IsBrowsable && (!p.IsReadOnly || typeof(ICollection).IsAssignableFrom(p.PropertyType)) && !hiddenPropertiesOnWindow.Contains(p.Name) && p.Attributes.OfType<ObsoleteAttribute>().Count() == 0)
				{
					yield return p;
				}
			}
			yield break;
		}
		foreach (PropertyDescriptor p2 in TypeDescriptor.GetProperties(element))
		{
			if (p2.IsBrowsable && (!p2.IsReadOnly || typeof(ICollection).IsAssignableFrom(p2.PropertyType)) && p2.Attributes.OfType<ObsoleteAttribute>().Count() == 0)
			{
				yield return p2;
			}
		}
	}

	/// <summary>
	/// Gets common properties between <paramref name="elements" />. Includes attached properties too.
	/// </summary>
	/// <param name="elements"></param>
	/// <returns></returns>
	public static IEnumerable<PropertyDescriptor> GetCommonAvailableProperties(IEnumerable<object> elements)
	{
		IEnumerable<PropertyDescriptor> enumerable = TypeDescriptor.GetProperties(elements.First()).Cast<PropertyDescriptor>();
		foreach (object item in elements.Skip(1))
		{
			IEnumerable<PropertyDescriptor> second = TypeDescriptor.GetProperties(item).Cast<PropertyDescriptor>();
			enumerable = enumerable.Intersect(second);
		}
		return enumerable;
	}
}
