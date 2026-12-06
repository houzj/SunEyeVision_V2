using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Markup;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Static class containing helper methods to work with collections (like the XamlParser does)
/// </summary>
public static class CollectionSupport
{
	private static readonly Type[] RemoveAtParameters = new Type[1] { typeof(int) };

	/// <summary>
	/// Gets if the type is considered a collection in XAML.
	/// </summary>
	public static bool IsCollectionType(Type type)
	{
		return type != typeof(LineBreak) && (typeof(IList).IsAssignableFrom(type) || type.IsArray || typeof(IAddChild).IsAssignableFrom(type) || typeof(IDictionary).IsAssignableFrom(type));
	}

	/// <summary>
	/// Gets if the collection type <paramref name="col" /> can accepts items of type
	/// <paramref name="item" />.
	/// </summary>
	public static bool CanCollectionAdd(Type col, Type item)
	{
		Type type = col.GetInterface("IEnumerable`1");
		if (type != null && type.IsGenericType)
		{
			Type type2 = type.GetGenericArguments()[0];
			return type2.IsAssignableFrom(item);
		}
		return true;
	}

	/// <summary>
	/// Gets if the collection type <paramref name="col" /> can accept the specified items.
	/// </summary>
	public static bool CanCollectionAdd(Type col, IEnumerable items)
	{
		foreach (object item in items)
		{
			if (!CanCollectionAdd(col, item.GetType()))
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// Adds a value to the end of a collection.
	/// </summary>
	public static void AddToCollection(Type collectionType, object collectionInstance, XamlPropertyValue newElement)
	{
		if (collectionInstance is IAddChild addChild)
		{
			if (newElement is XamlTextValue)
			{
				addChild.AddText((string)newElement.GetValueFor(null));
			}
			else
			{
				addChild.AddChild(newElement.GetValueFor(null));
			}
		}
		else if (collectionInstance is IDictionary)
		{
			object valueFor = newElement.GetValueFor(null);
			object obj = ((newElement is XamlObject) ? ((XamlObject)newElement).GetXamlAttribute("Key") : null);
			if ((obj == null || obj as string == "") && valueFor is Style)
			{
				obj = ((Style)valueFor).TargetType;
			}
			if (obj == null || obj as string == "")
			{
				obj = valueFor;
			}
			((IDictionary)collectionInstance).Add(obj, valueFor);
		}
		else
		{
			collectionType.InvokeMember("Add", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, collectionInstance, new object[1] { newElement.GetValueFor(null) }, CultureInfo.InvariantCulture);
		}
	}

	/// <summary>
	/// Adds a value at the specified index in the collection.
	/// </summary>
	public static bool Insert(Type collectionType, object collectionInstance, XamlPropertyValue newElement, int index)
	{
		object valueFor = newElement.GetValueFor(null);
		if (collectionInstance is IList list)
		{
			if (list.Count == index)
			{
				list.Add(valueFor);
			}
			else
			{
				list.Insert(index, valueFor);
			}
			return true;
		}
		if (collectionType.GetMethods().Any((MethodInfo x) => x.Name == "Insert"))
		{
			collectionType.InvokeMember("Insert", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, collectionInstance, new object[2] { index, valueFor }, CultureInfo.InvariantCulture);
			return true;
		}
		return false;
	}

	/// <summary>
	/// Adds a value at the specified index in the collection. A return value indicates whether the Insert succeeded.
	/// </summary>
	/// <returns>True if the Insert succeeded, false if the collection type does not support Insert.</returns>
	internal static bool TryInsert(Type collectionType, object collectionInstance, XamlPropertyValue newElement, int index)
	{
		try
		{
			return Insert(collectionType, collectionInstance, newElement, index);
		}
		catch (MissingMethodException)
		{
			return false;
		}
	}

	/// <summary>
	/// Removes the item at the specified index of the collection.
	/// </summary>
	/// <returns>True if the removal succeeded, false if the collection type does not support RemoveAt.</returns>
	public static bool RemoveItemAt(Type collectionType, object collectionInstance, int index)
	{
		MethodInfo method = collectionType.GetMethod("RemoveAt", RemoveAtParameters);
		if (method != null)
		{
			method.Invoke(collectionInstance, new object[1] { index });
			return true;
		}
		return false;
	}

	/// <summary>
	/// Removes an item instance from the specified collection.
	/// </summary>
	public static void RemoveItem(Type collectionType, object collectionInstance, object item)
	{
		collectionType.InvokeMember("Remove", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, collectionInstance, new object[1] { item }, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// Removes an item instance from the specified collection.
	/// </summary>
	internal static void RemoveItem(Type collectionType, object collectionInstance, object item, XamlPropertyValue element)
	{
		IDictionary dictionary = collectionInstance as IDictionary;
		XamlObject xamlObject = element as XamlObject;
		if (dictionary != null && xamlObject != null)
		{
			dictionary.Remove(xamlObject.GetXamlAttribute("Key"));
		}
		else
		{
			RemoveItem(collectionType, collectionInstance, item);
		}
	}
}
