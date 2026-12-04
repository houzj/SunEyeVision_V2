using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;

namespace HikUtil.Release;

public static class ReleaseHelper
{
	private const BindingFlags FieldsFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	public static void ReleaseComObject(object o)
	{
		if (o != null)
		{
			Marshal.FinalReleaseComObject(o);
		}
	}

	[DllImport("gdi32.dll")]
	public static extern bool DeleteObject(IntPtr handle);

	private static RoutedEventHandlerInfo[] GetRoutedEventHandlers(UIElement obj, RoutedEvent routedEvent)
	{
		PropertyInfo property = obj.GetType().GetProperty("EventHandlersStore", BindingFlags.Instance | BindingFlags.NonPublic);
		if (property == null)
		{
			return null;
		}
		object value = property.GetValue(obj, null);
		if (value == null)
		{
			return null;
		}
		MethodInfo method = value.GetType().GetMethod("GetRoutedEventHandlers", BindingFlags.Instance | BindingFlags.Public);
		object[] parameters = new object[1] { routedEvent };
		return method.Invoke(value, parameters) as RoutedEventHandlerInfo[];
	}

	private static FieldInfo GetFieldInfo(string name, Type basetype)
	{
		if (basetype == null)
		{
			return null;
		}
		FieldInfo fieldInfo = basetype.GetField(name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) ?? basetype.GetField(name + "Event", BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) ?? basetype.GetField("Event" + name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if ((object)fieldInfo == null)
		{
			fieldInfo = GetFieldInfo(name, basetype.BaseType);
		}
		return fieldInfo;
	}

	private static void RemoveEvents(object obj, Type type, List<string> events)
	{
		while (events.Count > 0)
		{
			string text = events[0];
			FieldInfo fieldInfo = GetFieldInfo(text, type);
			events.Remove(text);
			if (fieldInfo == null)
			{
				continue;
			}
			object value = fieldInfo.GetValue(obj);
			if (value == null)
			{
				continue;
			}
			EventInfo eventInfo = obj.GetType().GetEvent(text);
			if (eventInfo != null)
			{
				if (value is RoutedEvent)
				{
					RoutedEventHandlerInfo[] routedEventHandlers = GetRoutedEventHandlers(obj as UIElement, value as RoutedEvent);
					if (routedEventHandlers != null)
					{
						RoutedEventHandlerInfo[] array = routedEventHandlers;
						foreach (RoutedEventHandlerInfo routedEventHandlerInfo in array)
						{
							eventInfo.RemoveEventHandler(obj, routedEventHandlerInfo.Handler);
						}
					}
					continue;
				}
				MethodInfo method = value.GetType().GetMethod("GetInvocationList");
				if (!(method == null) && method.Invoke(value, null) is Delegate[] array2)
				{
					Delegate[] array3 = array2;
					foreach (Delegate handler in array3)
					{
						eventInfo.RemoveEventHandler(obj, handler);
					}
					fieldInfo.SetValue(obj, null);
				}
				continue;
			}
			MethodInfo method2 = value.GetType().GetMethod("GetInvocationList");
			if (!(method2 == null) && method2.Invoke(value, null) is Delegate[] array4)
			{
				Delegate[] array3 = array4;
				foreach (Delegate value2 in array3)
				{
					Delegate.RemoveAll(value as Delegate, value2);
				}
				fieldInfo.SetValue(obj, null);
			}
		}
	}

	private static void RemoveUiEvents(UIElement obj, Type type, List<string> events)
	{
		while (events.Count > 0)
		{
			string text = events[0];
			FieldInfo fieldInfo = GetFieldInfo(text, type);
			events.Remove(text);
			if (fieldInfo == null)
			{
				continue;
			}
			object value = fieldInfo.GetValue(obj);
			if (value == null)
			{
				continue;
			}
			EventInfo eventInfo = obj.GetType().GetEvent(text);
			if (eventInfo != null)
			{
				if (value is RoutedEvent)
				{
					RoutedEventHandlerInfo[] routedEventHandlers = GetRoutedEventHandlers(obj, value as RoutedEvent);
					if (routedEventHandlers != null)
					{
						RoutedEventHandlerInfo[] array = routedEventHandlers;
						foreach (RoutedEventHandlerInfo routedEventHandlerInfo in array)
						{
							eventInfo.RemoveEventHandler(obj, routedEventHandlerInfo.Handler);
						}
					}
					continue;
				}
				MethodInfo method = value.GetType().GetMethod("GetInvocationList");
				if (!(method == null) && method.Invoke(value, null) is Delegate[] array2)
				{
					Delegate[] array3 = array2;
					foreach (Delegate handler in array3)
					{
						eventInfo.RemoveEventHandler(obj, handler);
					}
					fieldInfo.SetValue(obj, null);
				}
				continue;
			}
			MethodInfo method2 = value.GetType().GetMethod("GetInvocationList");
			if (!(method2 == null) && method2.Invoke(value, null) is Delegate[] array4)
			{
				Delegate[] array3 = array4;
				foreach (Delegate value2 in array3)
				{
					Delegate.RemoveAll(value as Delegate, value2);
				}
				fieldInfo.SetValue(obj, null);
			}
		}
	}

	public static void RemoveEvents(this object obj)
	{
		Type type = obj.GetType();
		List<string> list = (from p in obj.GetType().GetEvents()
			select p.Name).ToList();
		list.AddRange(from p in type.GetFields(BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			where p.FieldType.BaseType != null && p.FieldType.BaseType == typeof(MulticastDelegate)
			select p.Name);
		list = list.Distinct().ToList();
		if (obj is UIElement obj2)
		{
			RemoveUiEvents(obj2, type, list);
		}
		else
		{
			RemoveEvents(obj, type, list);
		}
	}
}
