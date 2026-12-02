using System;
using System.ComponentModel;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;

namespace SunEyeVision.Data;

public static class CommonLibExtensions
{
	[DllImport("user32.dll")]
	public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int MoveWindow(IntPtr hWnd, int x, int y, int nWidth, int nHeight, bool BRePaint);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int ShowWindow(IntPtr hwnd, int nCmdShow);

	[DllImport("user32.dll")]
	public static extern int SendMessage(IntPtr hwnd, int wMsg, int wParam, int lParam);

	public static void SetPropertyValueByName(this object target, string PropertyName, object value)
	{
		if (!PropertyName.Contains("."))
		{
			SetPropertyValue(target, PropertyName, value);
			return;
		}
		string[] array = PropertyName.Split('.');
		object target2 = target;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!(array.Last() == text))
			{
				target2 = GetPropertyValue(target2, text);
			}
		}
		SetPropertyValue(target2, array.Last(), value);
	}

	private static void SetPropertyValue(object target, string PropertyName, object value)
	{
		if (target is DynamicObject)
		{
			(target as DynamicObject).TrySetMember(new SevSetMemberBinder(PropertyName, ignoreCase: false), value);
		}
		PropertyInfo[] properties = target.GetType().GetProperties();
		PropertyInfo propertyInfo;
		if ((object)(propertyInfo = properties.FirstOrDefault((PropertyInfo p) => p.Name == PropertyName)) == null)
		{
			return;
		}
		if (value is string text)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(propertyInfo.PropertyType);
			if (converter.CanConvertFrom(typeof(string)))
			{
				object value2 = converter.ConvertFromInvariantString(text);
				propertyInfo.SetValue(target, value2);
			}
			else
			{
				propertyInfo.SetValue(target, value);
			}
		}
		else
		{
			propertyInfo.SetValue(target, value);
		}
	}

	public static object GetPropertyValueByName(this object target, string PropertyName)
	{
		try
		{
			if (!PropertyName.Contains("."))
			{
				return GetPropertyValue(target, PropertyName);
			}
			string[] array = PropertyName.Split('.');
			object obj = target;
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text == array.Last())
				{
					return GetPropertyValue(obj, text);
				}
				obj = GetPropertyValue(obj, text);
			}
			return obj;
		}
		catch (Exception ex)
		{
			throw new Exception("获取属性值：" + PropertyName + "失败,原因" + ex.ToString());
		}
	}

	private static object GetPropertyValue(object target, string PropertyName)
	{
		PropertyInfo[] properties = target.GetType().GetProperties();
		PropertyInfo propertyInfo;
		if ((object)(propertyInfo = properties.FirstOrDefault((PropertyInfo p) => p.Name == PropertyName)) != null)
		{
			return propertyInfo.GetValue(target);
		}
		return null;
	}

	public static T GetParentObject<T>(DependencyObject obj) where T : FrameworkElement
	{
		DependencyObject parent = VisualTreeHelper.GetParent(obj);
		while (parent != null)
		{
			if (!(parent is T result))
			{
				parent = VisualTreeHelper.GetParent(parent);
				continue;
			}
			return result;
		}
		return null;
	}
}
