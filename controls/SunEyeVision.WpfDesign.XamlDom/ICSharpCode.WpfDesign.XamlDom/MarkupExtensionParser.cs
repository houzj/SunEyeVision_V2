using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Markup;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// [MS-XAML 6.6.7.2]
/// </summary>
internal static class MarkupExtensionParser
{
	public static XamlObject Parse(string text, XamlObject parent, XmlAttribute attribute)
	{
		List<MarkupExtensionToken> list = MarkupExtensionTokenizer.Tokenize(text);
		if (list.Count < 3 || list[0].Kind != MarkupExtensionTokenKind.OpenBrace || list[1].Kind != MarkupExtensionTokenKind.TypeName || list[list.Count - 1].Kind != MarkupExtensionTokenKind.CloseBrace)
		{
			throw new XamlMarkupExtensionParseException("Invalid markup extension");
		}
		XamlTypeResolverProvider resolver = parent.ServiceProvider.Resolver;
		string value = list[1].Value;
		Type type = resolver.Resolve(value + "Extension");
		if (type == null)
		{
			type = resolver.Resolve(value);
		}
		if (type == null || !typeof(MarkupExtension).IsAssignableFrom(type))
		{
			throw new XamlMarkupExtensionParseException("Unknown markup extension " + value + "Extension");
		}
		List<string> positionalArgs = new List<string>();
		List<KeyValuePair<string, string>> list2 = new List<KeyValuePair<string, string>>();
		for (int i = 2; i < list.Count - 1; i++)
		{
			if (list[i].Kind == MarkupExtensionTokenKind.String)
			{
				positionalArgs.Add(list[i].Value);
			}
			else if (list[i].Kind == MarkupExtensionTokenKind.Membername)
			{
				if (list[i + 1].Kind != MarkupExtensionTokenKind.Equals || list[i + 2].Kind != MarkupExtensionTokenKind.String)
				{
					throw new XamlMarkupExtensionParseException("Invalid markup extension");
				}
				list2.Add(new KeyValuePair<string, string>(list[i].Value, list[i + 2].Value));
				i += 2;
			}
		}
		List<ConstructorInfo> list3 = (from c in type.GetConstructors()
			where c.GetParameters().Length == positionalArgs.Count
			select c).ToList();
		if (list3.Count < 1)
		{
			throw new XamlMarkupExtensionParseException("No constructor for " + type.FullName + " found that takes " + positionalArgs.Count + " arguments");
		}
		if (list3.Count > 1)
		{
		}
		ConstructorInfo constructorInfo = list3[0];
		ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
		bool flag = constructor != null;
		List<PropertyInfo> list4 = new List<PropertyInfo>();
		if (flag)
		{
			ParameterInfo[] parameters = constructorInfo.GetParameters();
			foreach (ParameterInfo parameterInfo in parameters)
			{
				PropertyInfo property = type.GetProperty(parameterInfo.Name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
				if (property == null)
				{
					flag = false;
					break;
				}
				list4.Add(property);
			}
		}
		object instance;
		if (flag)
		{
			instance = constructor.Invoke(null);
		}
		else
		{
			ParameterInfo[] parameters2 = constructorInfo.GetParameters();
			object[] array = new object[parameters2.Length];
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				Type parameterType = parameters2[num2].ParameterType;
				array[num2] = XamlParser.CreateObjectFromAttributeText(positionalArgs[num2], parameterType, parent);
			}
			instance = constructorInfo.Invoke(array);
		}
		XamlObject xamlObject = parent.OwnerDocument.CreateObject(instance);
		if (attribute != null)
		{
			xamlObject.XmlAttribute = attribute;
		}
		xamlObject.ParentObject = parent;
		if (flag)
		{
			for (int num3 = 0; num3 < positionalArgs.Count; num3++)
			{
				XmlAttribute xmlAttribute = parent.OwnerDocument.XmlDocument.CreateAttribute(list4[num3].Name);
				xmlAttribute.Value = positionalArgs[num3];
				XamlParser.ParseObjectAttribute(xamlObject, xmlAttribute, real: false);
			}
		}
		foreach (KeyValuePair<string, string> item in list2)
		{
			XmlAttribute xmlAttribute2 = parent.OwnerDocument.XmlDocument.CreateAttribute(item.Key);
			xmlAttribute2.Value = item.Value;
			XamlParser.ParseObjectAttribute(xamlObject, xmlAttribute2, real: false);
		}
		return xamlObject;
	}
}
