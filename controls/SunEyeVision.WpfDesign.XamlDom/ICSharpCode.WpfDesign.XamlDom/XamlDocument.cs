using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Represents a .xaml document.
/// </summary>
public sealed class XamlDocument
{
	private sealed class DummyTypeDescriptorContext : ITypeDescriptorContext, IServiceProvider
	{
		private readonly IServiceProvider baseServiceProvider;

		public IContainer Container => null;

		public object Instance { get; set; }

		public PropertyDescriptor PropertyDescriptor => null;

		public DummyTypeDescriptorContext(IServiceProvider serviceProvider)
		{
			baseServiceProvider = serviceProvider;
		}

		public bool OnComponentChanging()
		{
			return false;
		}

		public void OnComponentChanged()
		{
		}

		public object GetService(Type serviceType)
		{
			return baseServiceProvider.GetService(serviceType);
		}
	}

	private static Dictionary<Color, string> _colorBrushDictionary;

	private XmlDocument _xmlDoc;

	private XamlObject _rootElement;

	private IServiceProvider _serviceProvider;

	private string _currentProjectAssemblyName;

	private XamlTypeFinder _typeFinder;

	private int namespacePrefixCounter;

	internal XmlDocument XmlDocument => _xmlDoc;

	/// <summary>
	/// Gets the type finder used for this XAML document.
	/// </summary>
	public XamlTypeFinder TypeFinder => _typeFinder;

	/// <summary>
	/// Gets the service provider used for markup extensions in this document.
	/// </summary>
	public IServiceProvider ServiceProvider => _serviceProvider;

	/// <summary>
	/// Gets the Current Projects Assembly Name (if it has any).
	/// </summary>
	public string CurrentProjectAssemblyName => _currentProjectAssemblyName;

	/// <summary>
	/// Gets the root xaml object.
	/// </summary>
	public XamlObject RootElement => _rootElement;

	/// <summary>
	/// Gets the object instance created by the root xaml object.
	/// </summary>
	public object RootInstance => (_rootElement != null) ? _rootElement.Instance : null;

	static XamlDocument()
	{
		_colorBrushDictionary = new Dictionary<Color, string>();
		foreach (PropertyInfo item in from p in typeof(Brushes).GetProperties(BindingFlags.Static | BindingFlags.Public)
			where p.PropertyType == typeof(SolidColorBrush)
			select p)
		{
			SolidColorBrush solidColorBrush = item.GetValue(null, null) as SolidColorBrush;
			if (!_colorBrushDictionary.ContainsKey(solidColorBrush.Color))
			{
				_colorBrushDictionary.Add(solidColorBrush.Color, item.Name);
			}
		}
	}

	/// <summary>
	/// Gets the type descriptor context used for type conversions.
	/// </summary>
	/// <param name="containingObject">The containing object, used when the
	/// type descriptor context needs to resolve an XML namespace.</param>
	internal ITypeDescriptorContext GetTypeDescriptorContext(XamlObject containingObject)
	{
		IServiceProvider serviceProvider;
		if (containingObject != null)
		{
			if (containingObject.OwnerDocument != this)
			{
				throw new ArgumentException("Containing object must belong to the document!");
			}
			serviceProvider = containingObject.ServiceProvider;
		}
		else
		{
			serviceProvider = ServiceProvider;
		}
		return new DummyTypeDescriptorContext(serviceProvider);
	}

	/// <summary>
	/// Saves the xaml document into the <paramref name="writer" />.
	/// </summary>
	public void Save(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		_xmlDoc.Save(writer);
	}

	/// <summary>
	/// Internal constructor, used by XamlParser.
	/// </summary>
	internal XamlDocument(XmlDocument xmlDoc, XamlParserSettings settings)
	{
		_xmlDoc = xmlDoc;
		_typeFinder = settings.TypeFinder;
		_serviceProvider = settings.ServiceProvider;
		_currentProjectAssemblyName = settings.CurrentProjectAssemblyName;
	}

	/// <summary>
	/// Called by XamlParser to finish initializing the document.
	/// </summary>
	internal void ParseComplete(XamlObject rootElement)
	{
		_rootElement = rootElement;
	}

	/// <summary>
	/// Create an XamlObject from the instance.
	/// </summary>
	public XamlObject CreateObject(object instance)
	{
		return (XamlObject)CreatePropertyValue(instance, null);
	}

	/// <summary>
	/// Creates a value that represents {x:Null}
	/// </summary>
	public XamlPropertyValue CreateNullValue()
	{
		return CreateObject(new NullExtension());
	}

	/// <summary>
	/// Create a XamlPropertyValue for the specified value instance.
	/// </summary>
	public XamlPropertyValue CreatePropertyValue(object instance, XamlProperty forProperty)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		Type type = instance.GetType();
		TypeConverter converter = TypeDescriptor.GetConverter(instance);
		DummyTypeDescriptorContext dummyTypeDescriptorContext = new DummyTypeDescriptorContext(ServiceProvider);
		dummyTypeDescriptorContext.Instance = instance;
		bool flag = converter.CanConvertTo(dummyTypeDescriptorContext, typeof(string)) && converter.CanConvertFrom(typeof(string));
		if ((forProperty != null) & flag)
		{
			if (instance is SolidColorBrush && _colorBrushDictionary.ContainsKey(((SolidColorBrush)instance).Color))
			{
				string textValue = _colorBrushDictionary[((SolidColorBrush)instance).Color];
				return new XamlTextValue(this, textValue);
			}
			return new XamlTextValue(this, converter.ConvertToInvariantString(dummyTypeDescriptorContext, instance));
		}
		string namespaceFor = GetNamespaceFor(type);
		string prefixForNamespace = GetPrefixForNamespace(namespaceFor);
		XmlElement xmlElement = _xmlDoc.CreateElement(prefixForNamespace, type.Name, namespaceFor);
		if (flag && (XamlObject.GetContentPropertyName(type) != null || IsNativeType(instance)))
		{
			xmlElement.InnerText = converter.ConvertToInvariantString(instance);
		}
		else if (instance is Brush && forProperty != null)
		{
			MemoryStream memoryStream = new MemoryStream();
			XamlWriter.Save(instance, memoryStream);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(memoryStream);
			xmlElement = (XmlElement)_xmlDoc.ImportNode(xmlDocument.DocumentElement, deep: true);
			List<XmlAttribute> list = xmlElement.Attributes.Cast<XmlAttribute>().ToList();
			foreach (XmlAttribute item in list)
			{
				if (item.Name.StartsWith("xmlns"))
				{
					XmlAttribute attributeNode = xmlDocument.DocumentElement.GetAttributeNode(item.Name);
					if (attributeNode != null && attributeNode.Value == item.Value)
					{
						xmlElement.Attributes.Remove(item);
					}
				}
			}
		}
		return new XamlObject(this, xmlElement, type, instance);
	}

	internal string GetNamespaceFor(Type type, bool getClrNamespace = false)
	{
		if (type == typeof(DesignTimeProperties))
		{
			return "http://schemas.microsoft.com/expression/blend/2008";
		}
		if (type == typeof(MarkupCompatibilityProperties))
		{
			return "http://schemas.openxmlformats.org/markup-compatibility/2006";
		}
		if (type == typeof(XamlNamespaceProperties))
		{
			return "http://schemas.microsoft.com/winfx/2009/xaml";
		}
		return _typeFinder.GetXmlNamespaceFor(type.Assembly, type.Namespace, getClrNamespace);
	}

	internal List<string> GetNamespacesFor(Type type, bool getClrNamespace = false)
	{
		if (type == typeof(DesignTimeProperties))
		{
			return new List<string> { "http://schemas.microsoft.com/expression/blend/2008" };
		}
		if (type == typeof(MarkupCompatibilityProperties))
		{
			return new List<string> { "http://schemas.openxmlformats.org/markup-compatibility/2006" };
		}
		if (type == typeof(XamlNamespaceProperties))
		{
			return new List<string> { "http://schemas.microsoft.com/winfx/2009/xaml", "http://schemas.microsoft.com/winfx/2006/xaml" };
		}
		return _typeFinder.GetXmlNamespacesFor(type.Assembly, type.Namespace, getClrNamespace);
	}

	internal string GetPrefixForNamespace(string @namespace)
	{
		if (@namespace == "http://schemas.microsoft.com/winfx/2006/xaml/presentation")
		{
			return null;
		}
		string text = _xmlDoc.DocumentElement.GetPrefixOfNamespace(@namespace);
		if (_xmlDoc.DocumentElement.NamespaceURI == @namespace && _xmlDoc.DocumentElement.Prefix == string.Empty)
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = _typeFinder.GetPrefixForXmlNamespace(@namespace);
			string text2 = null;
			if (!string.IsNullOrEmpty(text))
			{
				text2 = _xmlDoc.DocumentElement.GetNamespaceOfPrefix(text);
			}
			if (string.IsNullOrEmpty(text) || (!string.IsNullOrEmpty(text2) && text2 != @namespace))
			{
				do
				{
					text = "Controls" + namespacePrefixCounter++;
				}
				while (!string.IsNullOrEmpty(_xmlDoc.DocumentElement.GetNamespaceOfPrefix(text)));
			}
			string prefixOfNamespace = _xmlDoc.DocumentElement.GetPrefixOfNamespace("http://www.w3.org/2000/xmlns/");
			_xmlDoc.DocumentElement.SetAttribute(prefixOfNamespace + ":" + text, @namespace);
			if (@namespace == "http://schemas.microsoft.com/expression/blend/2008")
			{
				XamlProperty xamlProperty = new XamlProperty(_rootElement, new XamlDependencyPropertyInfo(MarkupCompatibilityProperties.IgnorableProperty, isAttached: true));
				xamlProperty.SetAttribute(text);
			}
		}
		return text;
	}

	internal string GetNamespaceForPrefix(string prefix)
	{
		return _xmlDoc.DocumentElement.GetNamespaceOfPrefix(prefix);
	}

	private bool IsNativeType(object instance)
	{
		return instance.GetType().Assembly == typeof(string).Assembly || instance.GetType().IsEnum;
	}
}
