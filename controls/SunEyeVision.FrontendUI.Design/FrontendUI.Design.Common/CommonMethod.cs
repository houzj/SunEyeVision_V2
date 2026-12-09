using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml;
using SunEyeVision.Log;
using SunEyeVision.FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Common;

internal class CommonMethod
{
	public static void FindAllChild(DependencyObject parent, ref List<FrameworkElement> lstT)
	{
		if (parent == null)
		{
			return;
		}
		IEnumerable children = LogicalTreeHelper.GetChildren(parent);
		foreach (object item2 in children)
		{
			if (item2 is FrameworkElement item)
			{
				lstT.Add(item);
			}
			FindAllChild(item2 as FrameworkElement, ref lstT);
		}
	}

	public static List<T> GetVisualChildControlsByType<T>(FrameworkElement parentControl) where T : class
	{
		List<T> list = new List<T>();
		getChildControlsByType(parentControl, list);
		return list;
	}

	private static void getChildControlsByType<T>(DependencyObject parentControl, List<T> resultList) where T : class
	{
		if (parentControl == null || resultList == null)
		{
			return;
		}
		IEnumerable children = LogicalTreeHelper.GetChildren(parentControl);
		foreach (object item in children)
		{
			if (item is T)
			{
				resultList.Add(item as T);
			}
			getChildControlsByType(item as DependencyObject, resultList);
		}
	}

	public static T GetVisualChildControlsByType<T>(FrameworkElement parentControl, string strName) where T : FrameworkElement
	{
		T result = null;
		if (string.IsNullOrEmpty(strName))
		{
			return result;
		}
		return getChildControlsByType<T>(parentControl, strName);
	}

	private static T getChildControlsByType<T>(DependencyObject parentControl, string strName) where T : FrameworkElement
	{
		if (parentControl == null)
		{
			return null;
		}
		IEnumerable children = LogicalTreeHelper.GetChildren(parentControl);
		foreach (object item in children)
		{
			if (item is T val && val.Name == strName)
			{
				return val;
			}
			T childControlsByType = getChildControlsByType<T>(item as DependencyObject, strName);
			if (childControlsByType != null)
			{
				return childControlsByType;
			}
		}
		return null;
	}

	public static T FindVisualParent<T>(DependencyObject obj) where T : class
	{
		T result = null;
		if (obj != null)
		{
			DependencyObject parent = VisualTreeHelper.GetParent(obj);
			while (parent != null)
			{
				if (!(parent is T result2))
				{
					parent = VisualTreeHelper.GetParent(parent);
					continue;
				}
				return result2;
			}
		}
		return result;
	}

	public static int TransColorStringToInt(string strColor)
	{
		int num = 0;
		System.Drawing.Color color = ColorTranslator.FromHtml(strColor);
		num = color.A << 24;
		num += color.R << 16;
		num += color.G << 8;
		return num + color.B;
	}

	public static System.Drawing.Color TransColorStringToColor(string strColor)
	{
		return ColorTranslator.FromHtml(strColor);
	}

	public static string TransColorIntToString(int nColor)
	{
		byte b = byte.MaxValue;
		System.Drawing.Color color = default;
		if (System.Convert.ToByte((nColor >> 24) & 0xFF) == 0)
		{
			byte red = System.Convert.ToByte((nColor >> 16) & 0xFF);
			byte green = System.Convert.ToByte((nColor >> 8) & 0xFF);
			byte blue = System.Convert.ToByte(nColor & 0xFF);
			color = System.Drawing.Color.FromArgb(255, red, green, blue);
		}
		else
		{
			b = System.Convert.ToByte((nColor >> 24) & 0xFF);
			byte red = System.Convert.ToByte((nColor >> 16) & 0xFF);
			byte green = System.Convert.ToByte((nColor >> 8) & 0xFF);
			byte blue = System.Convert.ToByte(nColor & 0xFF);
			color = System.Drawing.Color.FromArgb(b, red, green, blue);
		}
		return "#" + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");
	}

	public static int GetListNameMaxIndex(List<string> lstStr, string strNamePreFix)
	{
		int num = -1;
		if (lstStr == null)
		{
			return num;
		}
		foreach (string item in lstStr)
		{
			if (item == strNamePreFix)
			{
				if (num < 0)
				{
					num = 0;
				}
			}
			else
			{
				if (item == null || item.Length <= strNamePreFix.Length || !(item.Substring(0, strNamePreFix.Length) == strNamePreFix))
				{
					continue;
				}
				string value = item.Substring(strNamePreFix.Length, item.Length - strNamePreFix.Length);
				try
				{
					int num2 = System.Convert.ToInt32(value);
					if (num2 > num)
					{
						num = num2;
					}
				}
				catch (Exception)
				{
				}
			}
		}
		return num;
	}

	public static void AutoStrech(int nColSpan, int nRowSpan, DependencyObject Parent, DesignItem DesignItemA, SetPropertyBehavior BhObjA, int RowSpan, int ColumnSpan)
	{
		if (nColSpan == -1 && nRowSpan == -1 && Parent is SubRoot root)
		{
			SubRoot.Strech(root, DesignItemA);
			return;
		}
		BhObjA?.AutoStrech(nColSpan, nRowSpan);
		RowSpan = nRowSpan;
		ColumnSpan = nColSpan;
	}

	public static object ParseXaml(MemoryStream memory)
	{
		if (memory == null)
		{
			return null;
		}
		try
		{
			using XmlReader reader = XmlReader.Create(memory);
			return XamlReader.Load(reader);
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
			return null;
		}
	}

	internal static void TriggerDataCenterLoad(ISevModule moduleSource)
	{
		if (!(moduleSource is SevSolution { Modules: var modules }))
		{
		}
	}
}
