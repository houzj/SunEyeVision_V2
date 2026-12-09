using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace SunEyeVision.CodeBuild;

public static class SharpDevelopExtensions
{
	public static T GetRequiredService<T>(this IServiceProvider provider) where T : class
	{
		return (T)provider.GetRequiredService(typeof(T));
	}

	public static object GetRequiredService(this IServiceProvider provider, Type serviceType)
	{
		return provider.GetService(serviceType) ?? throw new ServiceNotFoundException(serviceType);
	}

	public static void AddRange<T>(this ICollection<T> list, IEnumerable<T> elements)
	{
		foreach (T element in elements)
		{
			list.Add(element);
		}
	}

	public static XElement FormatXml(this XElement element, int indentationLevel)
	{
		StringWriter stringWriter = new StringWriter();
		using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
		{
			xmlTextWriter.Formatting = Formatting.Indented;
			element.WriteTo(xmlTextWriter);
		}
		return XElement.Parse(stringWriter.ToString().Replace(stringWriter.NewLine, stringWriter.NewLine + GetIndentation(indentationLevel)), LoadOptions.PreserveWhitespace);
	}

	public static IEnumerable<T> Flatten<T>(this IEnumerable<T> input, Func<T, IEnumerable<T>> recursion)
	{
		return TreeTraversal.PreOrder(input, recursion);
	}

	private static string GetIndentation(int level)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < level; i++)
		{
		}
		return stringBuilder.ToString();
	}

	public static XElement AddFirstWithIndentation(this XElement element, XElement newContent)
	{
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		XElement xElement = element;
		while (xElement != null)
		{
			xElement = xElement.Parent;
			num++;
		}
		if (!element.Nodes().Any())
		{
			element.Add(new XText(Environment.NewLine + GetIndentation(num - 1)));
		}
		element.AddFirst(newContent = newContent.FormatXml(num));
		element.AddFirst(new XText(Environment.NewLine + stringBuilder.ToString()));
		return newContent;
	}

	public static IModelCollection<TResult> SelectMany<TSource, TResult>(this IModelCollection<TSource> input, Func<TSource, IModelCollection<TResult>> selector)
	{
		return input.SelectMany(selector, (TSource a, TResult b) => b);
	}

	public static IModelCollection<TResult> SelectMany<TSource, TCollection, TResult>(this IModelCollection<TSource> source, Func<TSource, IModelCollection<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (collectionSelector == null)
		{
			throw new ArgumentNullException("collectionSelector");
		}
		if (resultSelector == null)
		{
			throw new ArgumentNullException("resultSelector");
		}
		return null;
	}

	public static int GetStableHashCode(this string text)
	{
		int num = 0;
		foreach (char c in text)
		{
			num = (num << 5) - num + c;
		}
		return num;
	}
}
