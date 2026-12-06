using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Class with static methods to parse XAML files and output a <see cref="T:ICSharpCode.WpfDesign.XamlDom.XamlDocument" />.
/// </summary>
public sealed class XamlParser
{
	private XmlNode currentParsedNode;

	private XamlDocument document;

	private XamlParserSettings settings;

	private IXamlErrorSink errorSink;

	private static readonly object[] emptyObjectArray = new object[0];

	private XmlSpace currentXmlSpace = XmlSpace.None;

	private XamlObject currentXamlObject;

	/// <summary>
	/// Parses a XAML document using a stream.
	/// </summary>
	public static XamlDocument Parse(Stream stream)
	{
		return Parse(stream, new XamlParserSettings());
	}

	/// <summary>
	/// Parses a XAML document using a TextReader.
	/// </summary>
	public static XamlDocument Parse(TextReader reader)
	{
		return Parse(reader, new XamlParserSettings());
	}

	/// <summary>
	/// Parses a XAML document using an XmlReader.
	/// </summary>
	public static XamlDocument Parse(XmlReader reader)
	{
		return Parse(reader, new XamlParserSettings());
	}

	/// <summary>
	/// Parses a XAML document using a stream.
	/// </summary>
	public static XamlDocument Parse(Stream stream, XamlParserSettings settings)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		return Parse(XmlReader.Create(stream), settings);
	}

	/// <summary>
	/// Parses a XAML document using a TextReader.
	/// </summary>
	public static XamlDocument Parse(TextReader reader, XamlParserSettings settings)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		return Parse(XmlReader.Create(reader), settings);
	}

	/// <summary>
	/// Parses a XAML document using an XmlReader.
	/// </summary>
	public static XamlDocument Parse(XmlReader reader, XamlParserSettings settings)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		XmlDocument xmlDocument = new PositionXmlDocument();
		IXamlErrorSink xamlErrorSink = (IXamlErrorSink)settings.ServiceProvider.GetService(typeof(IXamlErrorSink));
		try
		{
			xmlDocument.Load(reader);
			return Parse(xmlDocument, settings);
		}
		catch (XmlException ex)
		{
			if (xamlErrorSink == null)
			{
				throw;
			}
			xamlErrorSink.ReportError(ex.Message, ex.LineNumber, ex.LinePosition);
		}
		return null;
	}

	/// <summary>
	/// Creates a XAML document from an existing XmlDocument.
	/// </summary>
	internal static XamlDocument Parse(XmlDocument document, XamlParserSettings settings)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		XamlParser xamlParser = new XamlParser();
		xamlParser.settings = settings;
		xamlParser.errorSink = (IXamlErrorSink)settings.ServiceProvider.GetService(typeof(IXamlErrorSink));
		xamlParser.document = new XamlDocument(document, settings);
		try
		{
			XamlObject rootElement = xamlParser.ParseObject(document.DocumentElement);
			xamlParser.document.ParseComplete(rootElement);
		}
		catch (Exception x)
		{
			xamlParser.ReportException(x, xamlParser.currentParsedNode);
		}
		return xamlParser.document;
	}

	private XamlParser()
	{
	}

	private static Type FindType(XamlTypeFinder typeFinder, string namespaceUri, string localName)
	{
		Type type = typeFinder.GetType(namespaceUri, localName);
		if (type == null)
		{
			type = typeFinder.GetType(namespaceUri, localName + "Extension");
		}
		if (type == null)
		{
			throw new XamlLoadException("Cannot find type " + localName + " in " + namespaceUri);
		}
		return type;
	}

	private static string GetAttributeNamespace(XmlAttribute attribute)
	{
		if (attribute.NamespaceURI.Length > 0)
		{
			return attribute.NamespaceURI;
		}
		string text = attribute.OwnerElement.GetNamespaceOfPrefix("");
		if (string.IsNullOrEmpty(text))
		{
			text = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
		}
		return text;
	}

	private void ReportException(Exception x, XmlNode node)
	{
		if (errorSink != null)
		{
			IXmlLineInfo xmlLineInfo = node as IXmlLineInfo;
			string text = x.Message;
			for (Exception innerException = x.InnerException; innerException != null; innerException = innerException.InnerException)
			{
				text = text + Environment.NewLine + "\t(" + innerException.Message + ")";
			}
			if (xmlLineInfo != null)
			{
				errorSink.ReportError(text, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition);
			}
			else
			{
				errorSink.ReportError(text, 0, 0);
			}
			if (currentXamlObject != null)
			{
				currentXamlObject.HasErrors = true;
			}
			return;
		}
		throw x;
	}

	private XamlObject ParseObject(XmlElement element)
	{
		Type type = settings.TypeFinder.GetType(element.NamespaceURI, element.LocalName);
		if (typeof(FrameworkTemplate).IsAssignableFrom(type))
		{
			XamlObject xamlObject = new XamlObject(document, element, type, TemplateHelper.GetFrameworkTemplate(element, currentXamlObject));
			xamlObject.ParentObject = currentXamlObject;
			return xamlObject;
		}
		if (type == null)
		{
			type = settings.TypeFinder.GetType(element.NamespaceURI, element.LocalName + "Extension");
			if (type == null)
			{
				throw new XamlLoadException("Cannot find type " + element.Name);
			}
		}
		XmlSpace xmlSpace = currentXmlSpace;
		XamlObject xamlObject2 = currentXamlObject;
		if (element.HasAttribute("xml:space"))
		{
			currentXmlSpace = (XmlSpace)Enum.Parse(typeof(XmlSpace), element.GetAttribute("xml:space"), ignoreCase: true);
		}
		XamlPropertyInfo defaultProperty = GetDefaultProperty(type);
		XamlTextValue xamlTextValue = null;
		if (defaultProperty == null)
		{
			int num = 0;
			bool flag = true;
			foreach (XmlNode childNode in element.ChildNodes)
			{
				if (childNode.NodeType == XmlNodeType.Text)
				{
					num++;
				}
				else if (childNode.NodeType == XmlNodeType.Element)
				{
					flag = false;
				}
			}
			if (type == typeof(string) && num == 0)
			{
				xamlTextValue = new XamlTextValue(document, string.Empty);
			}
			else if (flag && num == 1)
			{
				foreach (XmlNode childNode2 in element.ChildNodes)
				{
					if (childNode2.NodeType == XmlNodeType.Text)
					{
						currentParsedNode = childNode2;
						xamlTextValue = (XamlTextValue)ParseValue(childNode2);
					}
				}
			}
		}
		currentParsedNode = element;
		object obj = ((xamlTextValue == null) ? settings.CreateInstanceCallback(type, emptyObjectArray) : TypeDescriptor.GetConverter(type).ConvertFromString(document.GetTypeDescriptorContext(null), CultureInfo.InvariantCulture, xamlTextValue.Text));
		XamlObject xamlObject3 = (currentXamlObject = new XamlObject(document, element, type, obj));
		xamlObject3.ParentObject = xamlObject2;
		if (xamlObject2 == null && xamlObject3.Instance is DependencyObject)
		{
			NameScope.SetNameScope((DependencyObject)xamlObject3.Instance, new NameScope());
		}
		ISupportInitialize supportInitialize = obj as ISupportInitialize;
		supportInitialize?.BeginInit();
		foreach (XmlAttribute attribute in element.Attributes)
		{
			if (attribute.Value.StartsWith("clr-namespace", StringComparison.OrdinalIgnoreCase))
			{
				string[] array = attribute.Value.Split(':', ';', '=');
				if (array.Length == 4)
				{
					Assembly assembly = settings.TypeFinder.LoadAssembly(array[3]);
					if (assembly != null)
					{
						settings.TypeFinder.RegisterAssembly(assembly);
					}
				}
				else
				{
					Assembly assembly2 = settings.TypeFinder.LoadAssembly(null);
					if (assembly2 != null)
					{
						settings.TypeFinder.RegisterAssembly(assembly2);
					}
				}
			}
			if (attribute.NamespaceURI == "http://www.w3.org/2000/xmlns/" || attribute.Name == "xml:space")
			{
				continue;
			}
			if (GetAttributeNamespace(attribute) == "http://schemas.microsoft.com/winfx/2006/xaml" || GetAttributeNamespace(attribute) == "http://schemas.microsoft.com/winfx/2009/xaml")
			{
				if (attribute.LocalName == "Name")
				{
					try
					{
						NameScopeHelper.NameChanged(xamlObject3, null, attribute.Value);
					}
					catch (Exception x)
					{
						ReportException(x, attribute);
					}
				}
			}
			else
			{
				ParseObjectAttribute(xamlObject3, attribute);
			}
		}
		ParseObjectContent(xamlObject3, element, defaultProperty, xamlTextValue);
		supportInitialize?.EndInit();
		currentXmlSpace = xmlSpace;
		currentXamlObject = xamlObject2;
		return xamlObject3;
	}

	private void ParseObjectContent(XamlObject obj, XmlElement element, XamlPropertyInfo defaultProperty, XamlTextValue initializeFromTextValueInsteadOfConstructor)
	{
		bool flag = false;
		XamlProperty xamlProperty = null;
		object obj2 = null;
		Type type = null;
		XmlElement collectionPropertyElement = null;
		IEnumerable<XmlNode> normalizedChildNodes = GetNormalizedChildNodes(element);
		if (defaultProperty == null && obj.Instance != null && CollectionSupport.IsCollectionType(obj.Instance.GetType()))
		{
			XamlObject parentObject = obj.ParentObject;
			XmlNode parentNode = element.ParentNode;
			if (parentObject != null)
			{
				XamlPropertyInfo propertyInfo = GetPropertyInfo(settings.TypeFinder, parentObject.Instance, parentObject.ElementType, parentNode.NamespaceURI, parentNode.LocalName);
				xamlProperty = FindExistingXamlProperty(parentObject, propertyInfo);
			}
			obj2 = obj.Instance;
			type = obj.ElementType;
			collectionPropertyElement = element;
		}
		else if (defaultProperty != null && defaultProperty.IsCollection && !element.IsEmpty)
		{
			foreach (XmlNode item in normalizedChildNodes)
			{
				if (!((currentParsedNode = item) is XmlElement element2) || !ObjectChildElementIsPropertyElement(element2))
				{
					obj.AddProperty(xamlProperty = new XamlProperty(obj, defaultProperty));
					type = defaultProperty.ReturnType;
					obj2 = defaultProperty.GetValue(obj.Instance);
					break;
				}
			}
		}
		currentParsedNode = element;
		if (type != null && obj2 == null && normalizedChildNodes.Count() == 1)
		{
			XmlElement element3 = normalizedChildNodes.First() as XmlElement;
			if (!ObjectChildElementIsCollectionInstance(element3, type))
			{
				throw new XamlLoadException("Collection Instance is null");
			}
			obj2 = ParseObject(element3);
			xamlProperty.PropertyValue = (XamlPropertyValue)obj2;
		}
		else
		{
			foreach (XmlNode item2 in normalizedChildNodes)
			{
				XmlNode xmlNode = (currentParsedNode = item2);
				if (xmlNode is XmlElement xmlElement)
				{
					if (xmlElement.NamespaceURI == "http://schemas.microsoft.com/winfx/2006/xaml")
					{
						continue;
					}
					if (ObjectChildElementIsPropertyElement(xmlElement))
					{
						ParseObjectChildElementAsPropertyElement(obj, xmlElement, defaultProperty);
						continue;
					}
				}
				if (initializeFromTextValueInsteadOfConstructor != null)
				{
					continue;
				}
				XamlPropertyValue xamlPropertyValue = ParseValue(xmlNode);
				if (xamlPropertyValue == null)
				{
					continue;
				}
				if (xamlProperty != null)
				{
					xamlProperty.ParserAddCollectionElement(collectionPropertyElement, xamlPropertyValue);
					CollectionSupport.AddToCollection(type, obj2, xamlPropertyValue);
					continue;
				}
				if (xamlProperty == null && obj2 is ResourceDictionary)
				{
					CollectionSupport.AddToCollection(type, obj2, xamlPropertyValue);
					continue;
				}
				if (defaultProperty == null)
				{
					throw new XamlLoadException("This element does not have a default value, cannot assign to it");
				}
				if (flag)
				{
					throw new XamlLoadException("default property may have only one value assigned");
				}
				obj.AddProperty(new XamlProperty(obj, defaultProperty, xamlPropertyValue));
				flag = true;
			}
		}
		currentParsedNode = element;
	}

	private IEnumerable<XmlNode> GetNormalizedChildNodes(XmlElement element)
	{
		XmlNode node = element.FirstChild;
		while (node != null)
		{
			XmlText text = node as XmlText;
			XmlCDataSection cData = node as XmlCDataSection;
			if (node.NodeType == XmlNodeType.SignificantWhitespace)
			{
				text = element.OwnerDocument.CreateTextNode(node.Value);
				element.ReplaceChild(text, node);
				node = text;
			}
			if (text != null || cData != null)
			{
				node = node.NextSibling;
				while (node != null && (node.NodeType == XmlNodeType.Text || node.NodeType == XmlNodeType.CDATA || node.NodeType == XmlNodeType.SignificantWhitespace))
				{
					if (text != null)
					{
						text.Value += node.Value;
					}
					else
					{
						cData.Value += node.Value;
					}
					XmlNode nodeToDelete = node;
					node = node.NextSibling;
					element.RemoveChild(nodeToDelete);
				}
				if (text != null)
				{
					yield return text;
				}
				else
				{
					yield return cData;
				}
			}
			else
			{
				yield return node;
				node = node.NextSibling;
			}
		}
	}

	private XamlPropertyValue ParseValue(XmlNode childNode)
	{
		currentParsedNode = childNode;
		try
		{
			return ParseValueCore(currentParsedNode);
		}
		catch (Exception x)
		{
			ReportException(x, currentParsedNode);
		}
		return null;
	}

	private XamlPropertyValue ParseValueCore(XmlNode childNode)
	{
		if (childNode is XmlText textNode)
		{
			return new XamlTextValue(document, textNode, currentXmlSpace);
		}
		if (childNode is XmlCDataSection cDataSection)
		{
			return new XamlTextValue(document, cDataSection, currentXmlSpace);
		}
		if (childNode is XmlElement element)
		{
			return ParseObject(element);
		}
		return null;
	}

	private static XamlProperty FindExistingXamlProperty(XamlObject obj, XamlPropertyInfo propertyInfo)
	{
		foreach (XamlProperty property in obj.Properties)
		{
			if (property.propertyInfo.FullyQualifiedName == propertyInfo.FullyQualifiedName)
			{
				return property;
			}
		}
		throw new XamlLoadException("Existing XamlProperty " + propertyInfo.FullyQualifiedName + " not found.");
	}

	private static XamlPropertyInfo GetDefaultProperty(Type elementType)
	{
		object[] customAttributes = elementType.GetCustomAttributes(typeof(ContentPropertyAttribute), inherit: true);
		int num = 0;
		if (num < customAttributes.Length)
		{
			ContentPropertyAttribute contentPropertyAttribute = (ContentPropertyAttribute)customAttributes[num];
			return FindProperty(null, elementType, contentPropertyAttribute.Name);
		}
		return null;
	}

	internal static XamlPropertyInfo FindProperty(object elementInstance, Type propertyType, string propertyName)
	{
		PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(propertyType)[propertyName];
		if (propertyDescriptor == null && elementInstance != null)
		{
			propertyDescriptor = TypeDescriptor.GetProperties(elementInstance).OfType<DependencyPropertyDescriptor>().FirstOrDefault((DependencyPropertyDescriptor x) => x.IsAttached && x.Name == propertyName);
		}
		if (propertyDescriptor != null)
		{
			return new XamlNormalPropertyInfo(propertyDescriptor);
		}
		XamlPropertyInfo xamlPropertyInfo = TryFindAttachedProperty(propertyType, propertyName);
		if (xamlPropertyInfo != null)
		{
			return xamlPropertyInfo;
		}
		EventDescriptorCollection eventDescriptorCollection = ((elementInstance == null) ? TypeDescriptor.GetEvents(propertyType) : TypeDescriptor.GetEvents(elementInstance));
		EventDescriptor eventDescriptor = eventDescriptorCollection[propertyName];
		if (eventDescriptor != null)
		{
			return new XamlEventPropertyInfo(eventDescriptor);
		}
		throw new XamlLoadException("property " + propertyName + " not found");
	}

	internal static XamlPropertyInfo TryFindAttachedProperty(Type elementType, string propertyName)
	{
		MethodInfo getMethod = elementType.GetMethod("Get" + propertyName, BindingFlags.Static | BindingFlags.Public);
		MethodInfo method = elementType.GetMethod("Set" + propertyName, BindingFlags.Static | BindingFlags.Public);
		if (getMethod != null || method != null)
		{
			FieldInfo field = elementType.GetField(propertyName + "Property", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null && field.FieldType == typeof(DependencyProperty))
			{
				Func<object, object> attachedGetter = null;
				if (getMethod != null)
				{
					attachedGetter = (object obj) => getMethod.Invoke(null, new object[1] { obj });
				}
				return new XamlDependencyPropertyInfo((DependencyProperty)field.GetValue(null), isAttached: true, attachedGetter);
			}
		}
		if (elementType.BaseType != null)
		{
			return TryFindAttachedProperty(elementType.BaseType, propertyName);
		}
		return null;
	}

	internal static XamlPropertyInfo TryFindAttachedEvent(Type elementType, string propertyName)
	{
		FieldInfo field = elementType.GetField(propertyName + "Event", BindingFlags.Static | BindingFlags.Public);
		if (field != null && field.FieldType == typeof(RoutedEvent))
		{
			return new XamlEventPropertyInfo(TypeDescriptor.GetEvents(elementType)[propertyName]);
		}
		if (elementType.BaseType != null)
		{
			return TryFindAttachedEvent(elementType.BaseType, propertyName);
		}
		return null;
	}

	private static XamlPropertyInfo FindAttachedProperty(Type elementType, string propertyName)
	{
		XamlPropertyInfo xamlPropertyInfo = TryFindAttachedProperty(elementType, propertyName);
		if (xamlPropertyInfo == null)
		{
			xamlPropertyInfo = TryFindAttachedEvent(elementType, propertyName);
		}
		if (xamlPropertyInfo != null)
		{
			return xamlPropertyInfo;
		}
		throw new XamlLoadException("attached property " + elementType.Name + "." + propertyName + " not found");
	}

	private static XamlPropertyInfo GetPropertyInfo(object elementInstance, Type elementType, XmlAttribute attribute, XamlTypeFinder typeFinder)
	{
		XamlPropertyInfo xamlSpecialProperty = GetXamlSpecialProperty(attribute);
		if (xamlSpecialProperty != null)
		{
			return xamlSpecialProperty;
		}
		if (attribute.LocalName.Contains("."))
		{
			return GetPropertyInfo(typeFinder, elementInstance, elementType, GetAttributeNamespace(attribute), attribute.LocalName);
		}
		return FindProperty(elementInstance, elementType, attribute.LocalName);
	}

	internal static XamlPropertyInfo GetXamlSpecialProperty(XmlAttribute attribute)
	{
		if (attribute.LocalName == "Ignorable" && attribute.NamespaceURI == "http://schemas.openxmlformats.org/markup-compatibility/2006")
		{
			return FindAttachedProperty(typeof(MarkupCompatibilityProperties), attribute.LocalName);
		}
		if (attribute.LocalName == "DesignHeight" && attribute.NamespaceURI == "http://schemas.microsoft.com/expression/blend/2008")
		{
			return FindAttachedProperty(typeof(DesignTimeProperties), attribute.LocalName);
		}
		if (attribute.LocalName == "DesignWidth" && attribute.NamespaceURI == "http://schemas.microsoft.com/expression/blend/2008")
		{
			return FindAttachedProperty(typeof(DesignTimeProperties), attribute.LocalName);
		}
		if (attribute.LocalName == "IsHidden" && attribute.NamespaceURI == "http://schemas.microsoft.com/expression/blend/2008")
		{
			return FindAttachedProperty(typeof(DesignTimeProperties), attribute.LocalName);
		}
		if (attribute.LocalName == "IsLocked" && attribute.NamespaceURI == "http://schemas.microsoft.com/expression/blend/2008")
		{
			return FindAttachedProperty(typeof(DesignTimeProperties), attribute.LocalName);
		}
		if (attribute.LocalName == "LayoutOverrides" && attribute.NamespaceURI == "http://schemas.microsoft.com/expression/blend/2008")
		{
			return FindAttachedProperty(typeof(DesignTimeProperties), attribute.LocalName);
		}
		if (attribute.LocalName == "LayoutRounding" && attribute.NamespaceURI == "http://schemas.microsoft.com/expression/blend/2008")
		{
			return FindAttachedProperty(typeof(DesignTimeProperties), attribute.LocalName);
		}
		if (attribute.LocalName == "DataContext" && attribute.NamespaceURI == "http://schemas.microsoft.com/expression/blend/2008")
		{
			return FindAttachedProperty(typeof(DesignTimeProperties), attribute.LocalName);
		}
		if (attribute.LocalName == "Class" && attribute.NamespaceURI == "http://schemas.microsoft.com/winfx/2006/xaml")
		{
			return FindAttachedProperty(typeof(XamlNamespaceProperties), attribute.LocalName);
		}
		if (attribute.LocalName == "Class" && attribute.NamespaceURI == "http://schemas.microsoft.com/winfx/2009/xaml")
		{
			return FindAttachedProperty(typeof(XamlNamespaceProperties), attribute.LocalName);
		}
		if (attribute.LocalName == "TypeArguments" && attribute.NamespaceURI == "http://schemas.microsoft.com/winfx/2006/xaml")
		{
			return FindAttachedProperty(typeof(XamlNamespaceProperties), attribute.LocalName);
		}
		if (attribute.LocalName == "TypeArguments" && attribute.NamespaceURI == "http://schemas.microsoft.com/winfx/2009/xaml")
		{
			return FindAttachedProperty(typeof(XamlNamespaceProperties), attribute.LocalName);
		}
		return null;
	}

	internal static XamlPropertyInfo GetPropertyInfo(XamlTypeFinder typeFinder, object elementInstance, Type elementType, string xmlNamespace, string localName, bool tryFindAllProperties = false)
	{
		SplitQualifiedIdentifier(localName, out var typeName, out var propertyName);
		Type type = FindType(typeFinder, xmlNamespace, typeName);
		if (tryFindAllProperties)
		{
			XamlPropertyInfo xamlPropertyInfo = null;
			try
			{
				xamlPropertyInfo = FindProperty(elementInstance, type, propertyName);
			}
			catch (Exception)
			{
			}
			if (xamlPropertyInfo != null)
			{
				return xamlPropertyInfo;
			}
		}
		if (elementType.IsAssignableFrom(type) || type.IsAssignableFrom(elementType))
		{
			return FindProperty(elementInstance, type, propertyName);
		}
		return FindAttachedProperty(type, propertyName);
	}

	private static void SplitQualifiedIdentifier(string qualifiedName, out string typeName, out string propertyName)
	{
		int num = qualifiedName.IndexOf('.');
		typeName = qualifiedName.Substring(0, num);
		propertyName = qualifiedName.Substring(num + 1);
	}

	private void ParseObjectAttribute(XamlObject obj, XmlAttribute attribute)
	{
		try
		{
			ParseObjectAttribute(obj, attribute, real: true);
		}
		catch (Exception x)
		{
			ReportException(x, attribute);
		}
	}

	internal static void ParseObjectAttribute(XamlObject obj, XmlAttribute attribute, bool real)
	{
		XamlPropertyInfo propertyInfo = GetPropertyInfo(obj.Instance, obj.ElementType, attribute, obj.OwnerDocument.TypeFinder);
		XamlPropertyValue xamlPropertyValue = null;
		string value = attribute.Value;
		if (!value.StartsWith("{", StringComparison.Ordinal) || value.StartsWith("{}", StringComparison.Ordinal))
		{
			xamlPropertyValue = ((!real) ? new XamlTextValue(obj.OwnerDocument, value) : new XamlTextValue(obj.OwnerDocument, attribute));
		}
		else
		{
			XamlObject xamlObject = MarkupExtensionParser.Parse(value, obj, real ? attribute : null);
			xamlPropertyValue = xamlObject;
		}
		XamlProperty property = new XamlProperty(obj, propertyInfo, xamlPropertyValue);
		obj.AddProperty(property);
	}

	private static bool ObjectChildElementIsPropertyElement(XmlElement element)
	{
		return element.LocalName.Contains(".");
	}

	private static bool ObjectChildElementIsCollectionInstance(XmlElement element, Type collectionType)
	{
		return element.Name == collectionType.Name;
	}

	private static bool IsElementChildACollectionForProperty(XamlTypeFinder typeFinder, XmlElement element, XamlPropertyInfo propertyInfo)
	{
		List<XmlNode> list = (from XmlNode x in element.ChildNodes
			where !(x is XmlWhitespace)
			select x).ToList();
		return list.Count == 1 && propertyInfo.ReturnType.IsAssignableFrom(FindType(typeFinder, list[0].NamespaceURI, list[0].LocalName));
	}

	private void ParseObjectChildElementAsPropertyElement(XamlObject obj, XmlElement element, XamlPropertyInfo defaultProperty)
	{
		XamlPropertyInfo propertyInfo = GetPropertyInfo(settings.TypeFinder, obj.Instance, obj.ElementType, element.NamespaceURI, element.LocalName);
		bool flag = false;
		object collectionInstance = null;
		bool flag2 = false;
		XamlProperty xamlProperty = null;
		if (propertyInfo.IsCollection)
		{
			if (defaultProperty != null && defaultProperty.FullyQualifiedName == propertyInfo.FullyQualifiedName)
			{
				foreach (XamlProperty property in obj.Properties)
				{
					if (property.propertyInfo == defaultProperty)
					{
						xamlProperty = property;
						break;
					}
				}
			}
			if (xamlProperty == null)
			{
				obj.AddProperty(xamlProperty = new XamlProperty(obj, propertyInfo));
			}
			flag2 = IsElementChildACollectionForProperty(settings.TypeFinder, element, propertyInfo);
			if (flag2)
			{
				xamlProperty.ParserSetPropertyElement((XmlElement)(from XmlNode x in element.ChildNodes
					where !(x is XmlWhitespace)
					select x).First());
			}
			else
			{
				collectionInstance = xamlProperty.propertyInfo.GetValue(obj.Instance);
				xamlProperty.ParserSetPropertyElement(element);
				collectionInstance = collectionInstance ?? Activator.CreateInstance(xamlProperty.propertyInfo.ReturnType);
			}
		}
		XmlSpace xmlSpace = currentXmlSpace;
		if (element.HasAttribute("xml:space"))
		{
			currentXmlSpace = (XmlSpace)Enum.Parse(typeof(XmlSpace), element.GetAttribute("xml:space"), ignoreCase: true);
		}
		foreach (XmlNode childNode in element.ChildNodes)
		{
			XamlPropertyValue xamlPropertyValue = ParseValue(currentParsedNode = childNode);
			if (xamlPropertyValue == null)
			{
				continue;
			}
			if (propertyInfo.IsCollection)
			{
				if (flag2)
				{
					xamlProperty.PropertyValue = xamlPropertyValue;
					continue;
				}
				CollectionSupport.AddToCollection(propertyInfo.ReturnType, collectionInstance, xamlPropertyValue);
				xamlProperty.ParserAddCollectionElement(element, xamlPropertyValue);
				continue;
			}
			if (flag)
			{
				throw new XamlLoadException("non-collection property may have only one child element");
			}
			flag = true;
			XamlProperty xamlProperty2 = new XamlProperty(obj, propertyInfo, xamlPropertyValue);
			xamlProperty2.ParserSetPropertyElement(element);
			obj.AddProperty(xamlProperty2);
		}
		currentParsedNode = element;
		currentXmlSpace = xmlSpace;
	}

	internal static object CreateObjectFromAttributeText(string valueText, XamlPropertyInfo targetProperty, XamlObject scope)
	{
		if (targetProperty.ReturnType == typeof(Uri))
		{
			return scope.OwnerDocument.TypeFinder.ConvertUriToLocalUri(new Uri(valueText, UriKind.RelativeOrAbsolute));
		}
		if (targetProperty.ReturnType == typeof(ImageSource))
		{
			Uri uri = scope.OwnerDocument.TypeFinder.ConvertUriToLocalUri(new Uri(valueText, UriKind.RelativeOrAbsolute));
			return targetProperty.TypeConverter.ConvertFromString(scope.OwnerDocument.GetTypeDescriptorContext(scope), CultureInfo.InvariantCulture, uri.ToString());
		}
		return targetProperty.TypeConverter.ConvertFromString(scope.OwnerDocument.GetTypeDescriptorContext(scope), CultureInfo.InvariantCulture, valueText);
	}

	internal static object CreateObjectFromAttributeText(string valueText, Type targetType, XamlObject scope)
	{
		TypeConverter typeConverter = XamlNormalPropertyInfo.GetCustomTypeConverter(targetType) ?? TypeDescriptor.GetConverter(targetType);
		return typeConverter.ConvertFromInvariantString(scope.OwnerDocument.GetTypeDescriptorContext(scope), valueText);
	}

	/// <summary>
	/// Removes namespace attributes defined in the root from the specified node and all child nodes.
	/// </summary>
	private static void RemoveRootNamespacesFromNodeAndChildNodes(XamlObject root, XmlNode node)
	{
		foreach (XmlNode childNode in node.ChildNodes)
		{
			RemoveRootNamespacesFromNodeAndChildNodes(root, childNode);
		}
		if (node.Attributes == null)
		{
			return;
		}
		List<XmlAttribute> list = new List<XmlAttribute>();
		foreach (XmlAttribute attribute in node.Attributes)
		{
			if (attribute.Name.StartsWith("xmlns:"))
			{
				string text = attribute.Name.Substring("xmlns:".Length);
				string prefixForNamespace = root.OwnerDocument.GetPrefixForNamespace(attribute.Value);
				if (prefixForNamespace == null)
				{
					string namespaceForPrefix = root.OwnerDocument.GetNamespaceForPrefix(text);
					if (string.IsNullOrEmpty(namespaceForPrefix))
					{
						root.OwnerDocument.XmlDocument.DocumentElement.Attributes.Append((XmlAttribute)attribute.CloneNode(deep: true));
						list.Add(attribute);
					}
					continue;
				}
				if (prefixForNamespace == text)
				{
					list.Add(attribute);
					continue;
				}
				string namespaceForPrefix2 = root.OwnerDocument.GetNamespaceForPrefix(text);
				if (string.IsNullOrEmpty(namespaceForPrefix2))
				{
					root.OwnerDocument.XmlDocument.DocumentElement.Attributes.Append((XmlAttribute)attribute.CloneNode(deep: true));
					list.Add(attribute);
				}
				else if (namespaceForPrefix2 == attribute.Value)
				{
					list.Add(attribute);
				}
			}
			else if (attribute.Name == "xmlns" && attribute.Value == "http://schemas.microsoft.com/winfx/2006/xaml/presentation")
			{
				list.Add(attribute);
			}
		}
		foreach (XmlAttribute item in list)
		{
			node.Attributes.Remove(item);
		}
	}

	/// <summary>
	/// Method use to parse a piece of Xaml.
	/// </summary>
	/// <param name="root">The Root XamlObject of the current document.</param>
	/// <param name="xaml">The Xaml being parsed.</param>
	/// <param name="settings">Parser settings used by <see cref="T:ICSharpCode.WpfDesign.XamlDom.XamlParser" />.</param>
	/// <returns>Returns the XamlObject of the parsed <paramref name="xaml" />.</returns>
	public static XamlObject ParseSnippet(XamlObject root, string xaml, XamlParserSettings settings)
	{
		return ParseSnippet(root, xaml, settings, null);
	}

	/// <summary>
	/// Method use to parse a piece of Xaml.
	/// </summary>
	/// <param name="root">The Root XamlObject of the current document.</param>
	/// <param name="xaml">The Xaml being parsed.</param>
	/// <param name="settings">Parser settings used by <see cref="T:ICSharpCode.WpfDesign.XamlDom.XamlParser" />.</param>
	/// <param name="parentObject">Parent Object, where the Parsed snippet will be inserted (Needed for Example for Bindings).</param>
	/// <returns>Returns the XamlObject of the parsed <paramref name="xaml" />.</returns>
	public static XamlObject ParseSnippet(XamlObject root, string xaml, XamlParserSettings settings, XamlObject parentObject)
	{
		XmlTextReader reader = new XmlTextReader(new StringReader(xaml));
		XmlNode xmlNode = root.OwnerDocument.XmlDocument.ReadNode(reader);
		if (xmlNode != null)
		{
			XmlAttribute xmlAttribute = null;
			foreach (XmlAttribute attribute in xmlNode.Attributes)
			{
				if (attribute.Name == "xmlns")
				{
					xmlAttribute = attribute;
				}
			}
			if (xmlAttribute != null)
			{
				xmlNode.Attributes.Remove(xmlAttribute);
			}
			XamlParser xamlParser = new XamlParser();
			xamlParser.settings = settings;
			xamlParser.errorSink = (IXamlErrorSink)settings.ServiceProvider.GetService(typeof(IXamlErrorSink));
			xamlParser.document = root.OwnerDocument;
			xamlParser.currentXamlObject = parentObject;
			XamlObject xamlObject = xamlParser.ParseObject(xmlNode as XmlElement);
			RemoveRootNamespacesFromNodeAndChildNodes(root, xmlNode);
			if (xamlObject != null)
			{
				return xamlObject;
			}
		}
		return null;
	}
}
