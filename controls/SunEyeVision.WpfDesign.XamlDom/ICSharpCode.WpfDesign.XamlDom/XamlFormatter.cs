using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace ICSharpCode.WpfDesign.XamlDom;

public static class XamlFormatter
{
	private enum AttributeLayout
	{
		X,
		XmlnsMicrosoft,
		Xmlns,
		XmlnsWithClr,
		SpecialOrder,
		ByName,
		Attached,
		WithPrefix
	}

	private class AttributeString
	{
		public XName Name;

		public string Prefix;

		public string Value;

		public string LocalName => Name.LocalName;

		public string FinalName => (Prefix == null) ? Name.LocalName : (Prefix + ":" + Name.LocalName);

		public string FinalString => FinalName + "=\"" + Value + "\"";

		public AttributeLayout GetAttributeLayout()
		{
			if (Prefix == "xmlns" || LocalName == "xmlns")
			{
				if (Value.StartsWith("http://schemas.microsoft.com"))
				{
					return AttributeLayout.XmlnsMicrosoft;
				}
				if (Value.StartsWith("clr"))
				{
					return AttributeLayout.XmlnsWithClr;
				}
				return AttributeLayout.Xmlns;
			}
			if (Prefix == "x")
			{
				return AttributeLayout.X;
			}
			if (Prefix != null)
			{
				return AttributeLayout.WithPrefix;
			}
			if (LocalName.Contains("."))
			{
				return AttributeLayout.Attached;
			}
			if (AttributeComparrer.SpecialOrder.Contains(LocalName))
			{
				return AttributeLayout.SpecialOrder;
			}
			return AttributeLayout.ByName;
		}
	}

	private class AttributeComparrer : IComparer<AttributeString>
	{
		public static AttributeComparrer Instance = new AttributeComparrer();

		public static string[] SpecialOrder = new string[16]
		{
			"Name", "Content", "Command", "Executed", "CanExecute", "Width", "Height", "Margin", "HorizontalAlignment", "VerticalAlignment",
			"HorizontalContentAlignment", "VerticalContentAlignment", "StartPoint", "EndPoint", "Offset", "Color"
		};

		public int Compare(AttributeString a1, AttributeString a2)
		{
			AttributeLayout attributeLayout = a1.GetAttributeLayout();
			AttributeLayout attributeLayout2 = a2.GetAttributeLayout();
			if (attributeLayout == attributeLayout2)
			{
				if (attributeLayout == AttributeLayout.SpecialOrder)
				{
					return Array.IndexOf(SpecialOrder, a1.LocalName).CompareTo(Array.IndexOf(SpecialOrder, a2.LocalName));
				}
				return a1.FinalName.CompareTo(a2.FinalName);
			}
			return attributeLayout.CompareTo(attributeLayout2);
		}
	}

	public static char IndentChar = ' ';

	public static int Indenation = 2;

	public static int LengthBeforeNewLine = 60;

	private static StringBuilder sb;

	private static int currentColumn;

	private static int nextColumn;

	private static int lineNumber;

	public static string Format(string xaml)
	{
		Dictionary<XamlElementLineInfo, XamlElementLineInfo> mappingOldNewLineInfo;
		return Format(xaml, out mappingOldNewLineInfo);
	}

	public static string Format(string xaml, out Dictionary<XamlElementLineInfo, XamlElementLineInfo> mappingOldNewLineInfo)
	{
		sb = new StringBuilder();
		lineNumber = 1;
		mappingOldNewLineInfo = new Dictionary<XamlElementLineInfo, XamlElementLineInfo>();
		currentColumn = 0;
		nextColumn = 0;
		try
		{
			XDocument node = XDocument.Parse(xaml, LoadOptions.SetLineInfo);
			WalkContainer(node, mappingOldNewLineInfo);
			return sb.ToString();
		}
		catch
		{
			return xaml;
		}
	}

	private static void WalkContainer(XContainer node, Dictionary<XamlElementLineInfo, XamlElementLineInfo> mappingOldNewLineInfo)
	{
		foreach (XNode item in node.Nodes())
		{
			if (item is XElement)
			{
				WalkElement(item as XElement, mappingOldNewLineInfo);
				continue;
			}
			NewLine();
			Append(item.ToString().Trim());
		}
	}

	private static void WalkElement(XElement e, Dictionary<XamlElementLineInfo, XamlElementLineInfo> mappingOldNewLineInfo)
	{
		XamlElementLineInfo xamlElementLineInfo = new XamlElementLineInfo(lineNumber, currentColumn);
		mappingOldNewLineInfo.Add(new XamlElementLineInfo(((IXmlLineInfo)e).LineNumber, ((IXmlLineInfo)e).LinePosition), xamlElementLineInfo);
		Console.WriteLine(((IXmlLineInfo)e).LinePosition);
		NewLine();
		string prefixOfNamespace = e.GetPrefixOfNamespace(e.Name.Namespace);
		string text = ((prefixOfNamespace == null) ? e.Name.LocalName : (prefixOfNamespace + ":" + e.Name.LocalName));
		xamlElementLineInfo.Position = sb.Length;
		Append("<" + text);
		List<AttributeString> list = new List<AttributeString>();
		int num = text.Length;
		foreach (XAttribute item in e.Attributes())
		{
			string prefixOfNamespace2 = e.GetPrefixOfNamespace(item.Name.Namespace);
			AttributeString attributeString = new AttributeString
			{
				Name = item.Name,
				Prefix = prefixOfNamespace2,
				Value = item.Value
			};
			list.Add(attributeString);
			num += attributeString.FinalString.Length;
		}
		list.Sort(AttributeComparrer.Instance);
		if (num > LengthBeforeNewLine)
		{
			nextColumn = currentColumn + 1;
			for (int i = 0; i < list.Count; i++)
			{
				if (i > 0)
				{
					NewLine();
				}
				else
				{
					Append(" ");
				}
				Append(list[i].FinalString);
			}
			nextColumn -= text.Length + 2;
		}
		else
		{
			foreach (AttributeString item2 in list)
			{
				Append(" " + item2.FinalString);
			}
		}
		if (e.Nodes().Count() > 0)
		{
			Append(">");
			nextColumn += Indenation;
			WalkContainer(e, mappingOldNewLineInfo);
			nextColumn -= Indenation;
			NewLine();
			Append("</" + text + ">");
		}
		else
		{
			Append(" />");
		}
		xamlElementLineInfo.Length = sb.Length - xamlElementLineInfo.Position;
	}

	private static void NewLine()
	{
		if (sb.Length > 0)
		{
			lineNumber++;
			sb.AppendLine();
			sb.Append(new string(' ', nextColumn));
			currentColumn = nextColumn;
		}
	}

	private static void Append(string s)
	{
		sb.Append(s);
		currentColumn += s.Length;
	}
}
