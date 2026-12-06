using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;

namespace ICSharpCode.WpfDesign.Designer.Tool;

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

	/// <summary>
	/// 释放指针对象
	/// </summary>
	/// <param name="handle"></param>
	/// <returns></returns>
	[DllImport("gdi32.dll")]
	public static extern bool DeleteObject(IntPtr handle);

	private static RoutedEventHandlerInfo[] GetRoutedEventHandlers(UIElement obj, RoutedEvent routedEvent)
	{
		Type type = obj.GetType();
		PropertyInfo property = type.GetProperty("EventHandlersStore", BindingFlags.Instance | BindingFlags.NonPublic);
		if (property == null)
		{
			return null;
		}
		object value = property.GetValue(obj, null);
		if (value == null)
		{
			return null;
		}
		Type type2 = value.GetType();
		MethodInfo method = type2.GetMethod("GetRoutedEventHandlers", BindingFlags.Instance | BindingFlags.Public);
		object[] parameters = new object[1] { routedEvent };
		return method?.Invoke(value, parameters) as RoutedEventHandlerInfo[];
	}

	private static FieldInfo GetFieldInfo(string name, Type basetype)
	{
		if (basetype == null)
		{
			return null;
		}
		FieldInfo fieldInfo = basetype.GetField(name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) ?? basetype.GetField(name + "Event", BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) ?? basetype.GetField("Event" + name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		return fieldInfo ?? GetFieldInfo(name, basetype.BaseType);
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
				Type type2 = value.GetType();
				MethodInfo method = type2.GetMethod("GetInvocationList");
				if (!(method == null) && method.Invoke(value, null) is Delegate[] array2)
				{
					Delegate[] array3 = array2;
					foreach (Delegate handler in array3)
					{
						eventInfo.RemoveEventHandler(obj, handler);
					}
					fieldInfo.SetValue(obj, null);
				}
			}
			else if (value is EventHandlerList)
			{
				(value as EventHandlerList).ClearEventHandlerList();
			}
			else
			{
				(value as Delegate).ClearDelegate();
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
				Type type2 = value.GetType();
				MethodInfo method = type2.GetMethod("GetInvocationList");
				if (!(method == null) && method.Invoke(value, null) is Delegate[] array2)
				{
					Delegate[] array3 = array2;
					foreach (Delegate handler in array3)
					{
						eventInfo.RemoveEventHandler(obj, handler);
					}
					fieldInfo.SetValue(obj, null);
				}
			}
			else if (value is EventHandlerList)
			{
				(value as EventHandlerList).ClearEventHandlerList();
			}
			else
			{
				(value as Delegate).ClearDelegate();
				fieldInfo.SetValue(obj, null);
			}
		}
	}

	public static void ClearDelegate(this Delegate sourceDelegate)
	{
		if ((object)sourceDelegate != null)
		{
			Delegate[] invocationList = sourceDelegate.GetInvocationList();
			Delegate[] array = invocationList;
			foreach (Delegate value in array)
			{
				Delegate.RemoveAll(sourceDelegate, value);
			}
		}
	}

	public static void ClearEventHandlerList(this EventHandlerList eventHandlerList)
	{
		FieldInfo field = eventHandlerList.GetType().GetField("head", BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (!(field == null))
		{
			for (object obj = field.GetValue(eventHandlerList); obj != null; obj = field.FieldType.GetField("next", BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(obj))
			{
				Delegate obj2 = field.FieldType.GetField("handler", BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(obj) as Delegate;
				object key = field.FieldType.GetField("key", BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(obj);
				eventHandlerList.RemoveHandler(key, obj2);
				obj2.ClearDelegate();
			}
			eventHandlerList.Dispose();
		}
	}

	/// <summary>
	/// 移除事件订阅，包括路由事件
	/// </summary>
	/// <param name="obj"></param>
	public static void RemoveEvents(this object obj)
	{
		Type type = obj.GetType();
		List<string> list = (from p in obj.GetType().GetEvents()
			select p.Name).ToList();
		list.AddRange(from p in type.GetFields(BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			where p.FieldType.BaseType != null && (p.FieldType.BaseType == typeof(MulticastDelegate) || p.FieldType == typeof(EventHandlerList))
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
