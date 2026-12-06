using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Xaml;
using System.Xml;
using System.Xml.XPath;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Contains template related helper methods.
/// </summary>
public static class TemplateHelper
{
	/// <summary>
	/// Gets a <see cref="T:System.Windows.FrameworkTemplate" /> based on the specified parameters.
	/// </summary>
	/// <param name="xmlElement">The xml element to get template xaml from.</param>
	/// <param name="parentObject">The <see cref="T:ICSharpCode.WpfDesign.XamlDom.XamlObject" /> to use as source for resources and contextual information.</param>
	/// <returns>A <see cref="T:System.Windows.FrameworkTemplate" /> based on the specified parameters.</returns>
	public static FrameworkTemplate GetFrameworkTemplate(XmlElement xmlElement, XamlObject parentObject)
	{
		XPathNavigator xPathNavigator = xmlElement.CreateNavigator();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		do
		{
			IDictionary<string, string> namespacesInScope = xPathNavigator.GetNamespacesInScope(XmlNamespaceScope.ExcludeXml);
			foreach (KeyValuePair<string, string> item in namespacesInScope)
			{
				if (!dictionary.ContainsKey(item.Key) && item.Key != "")
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
		}
		while (xPathNavigator.MoveToParent());
		xmlElement = (XmlElement)xmlElement.CloneNode(deep: true);
		foreach (KeyValuePair<string, string> item2 in dictionary.ToList())
		{
			string text = item2.Value;
			if (text.StartsWith("clr-namespace") && !text.Contains(";assembly=") && !string.IsNullOrEmpty(parentObject.OwnerDocument.CurrentProjectAssemblyName))
			{
				text = text + ";assembly=" + parentObject.OwnerDocument.CurrentProjectAssemblyName;
			}
			xmlElement.SetAttribute("xmlns:" + item2.Key, text);
		}
		string attribute = xmlElement.GetAttribute("Key", "http://schemas.microsoft.com/winfx/2006/xaml");
		if (string.IsNullOrEmpty(attribute))
		{
			xmlElement.SetAttribute("Key", "http://schemas.microsoft.com/winfx/2006/xaml", "$$temp&&§§%%__");
		}
		string outerXml = xmlElement.OuterXml;
		outerXml = "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/netfx/2007/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">" + outerXml + "</ResourceDictionary>";
		StringReader input = new StringReader(outerXml);
		XmlReader xmlReader = XmlReader.Create(input);
		XamlXmlReader xamlReader = new XamlXmlReader(xmlReader, parentObject.ServiceProvider.SchemaContext);
		XamlObjectWriterSettings seti = new XamlObjectWriterSettings();
		ResourceDictionary resourceDictionary = new ResourceDictionary();
		for (XamlObject xamlObject = parentObject; xamlObject != null; xamlObject = xamlObject.ParentObject)
		{
			if (xamlObject.Instance is ResourceDictionary)
			{
				ResourceDictionary resourceDictionary2 = xamlObject.Instance as ResourceDictionary;
				foreach (object key in resourceDictionary2.Keys)
				{
					if (!resourceDictionary.Contains(key))
					{
						resourceDictionary.Add(key, resourceDictionary2[key]);
					}
				}
			}
			else if (xamlObject.Instance is FrameworkElement)
			{
				ResourceDictionary resources = ((FrameworkElement)xamlObject.Instance).Resources;
				foreach (object key2 in resources.Keys)
				{
					if (!resourceDictionary.Contains(key2))
					{
						resourceDictionary.Add(key2, resources[key2]);
					}
				}
			}
		}
		seti.BeforePropertiesHandler = (object s, XamlObjectEventArgs e) =>
		{
			if (seti.BeforePropertiesHandler != null)
			{
				ResourceDictionary resourceDictionary4 = e.Instance as ResourceDictionary;
				resourceDictionary4.MergedDictionaries.Add(resourceDictionary);
				seti.BeforePropertiesHandler = null;
			}
		};
		XamlObjectWriter xamlObjectWriter = new XamlObjectWriter(parentObject.ServiceProvider.SchemaContext, seti);
		XamlServices.Transform(xamlReader, xamlObjectWriter);
		ResourceDictionary resourceDictionary3 = (ResourceDictionary)xamlObjectWriter.Result;
		IEnumerator enumerator5 = resourceDictionary3.Keys.GetEnumerator();
		enumerator5.MoveNext();
		object current5 = enumerator5.Current;
		FrameworkTemplate result = resourceDictionary3[current5] as FrameworkTemplate;
		resourceDictionary3.Remove(current5);
		return result;
	}

	private static Stream GenerateStreamFromString(string s)
	{
		MemoryStream memoryStream = new MemoryStream();
		StreamWriter streamWriter = new StreamWriter(memoryStream);
		streamWriter.Write(s);
		streamWriter.Flush();
		memoryStream.Position = 0L;
		return memoryStream;
	}
}
