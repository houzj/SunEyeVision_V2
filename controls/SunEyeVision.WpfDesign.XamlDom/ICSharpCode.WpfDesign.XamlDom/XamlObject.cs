using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using System.Xaml;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Represents a xaml object element.
/// </summary>
[DebuggerDisplay("XamlObject: {Instance}")]
public sealed class XamlObject : XamlPropertyValue
{
	internal delegate void TypeConverterDelegate(object targetObject, XamlSetTypeConverterEventArgs eventArgs);

	private XamlDocument document;

	private XmlElement element;

	private Type elementType;

	private object instance;

	private List<XamlProperty> properties = new List<XamlProperty>();

	private string contentPropertyName;

	private XamlProperty nameProperty;

	private string runtimeNameProperty;

	private bool _bCanBeContained = true;

	private XamlObject parentObject;

	private XmlAttribute xmlAttribute;

	private XamlType _systemXamlTypeForProperty = null;

	private MarkupExtensionWrapper wrapper;

	public bool CanBeContained
	{
		get
		{
			return _bCanBeContained;
		}
		set
		{
			_bCanBeContained = value;
		}
	}

	/// <summary>
	/// Gets the parent object.
	/// </summary>
	public XamlObject ParentObject
	{
		get
		{
			return parentObject;
		}
		internal set
		{
			parentObject = value;
		}
	}

	public XmlElement XmlElement => element;

	public PositionXmlElement PositionXmlElement => element as PositionXmlElement;

	internal XmlAttribute XmlAttribute
	{
		get
		{
			return xmlAttribute;
		}
		set
		{
			xmlAttribute = value;
			element = VirtualAttachTo(XmlElement, value.OwnerElement);
		}
	}

	internal TypeConverterDelegate XamlSetTypeConverter { get; private set; }

	/// <summary>
	/// Gets a <see cref="T:System.Xaml.XamlType" /> representing the <see cref="P:ICSharpCode.WpfDesign.XamlDom.XamlObject.ElementType" />.
	/// </summary>
	public XamlType SystemXamlTypeForProperty
	{
		get
		{
			if (_systemXamlTypeForProperty == null)
			{
				_systemXamlTypeForProperty = new XamlType(ElementType, ServiceProvider.SchemaContext);
			}
			return _systemXamlTypeForProperty;
		}
	}

	/// <summary>
	/// Gets the XamlDocument where this XamlObject is declared in.
	/// </summary>
	public XamlDocument OwnerDocument => document;

	/// <summary>
	/// Gets the instance created by this object element.
	/// </summary>
	public object Instance => instance;

	/// <summary>
	/// Gets whether this instance represents a MarkupExtension.
	/// </summary>
	public bool IsMarkupExtension => instance is MarkupExtension;

	/// <summary>
	/// Gets whether there were load errors for this object.
	/// </summary>
	public bool HasErrors { get; internal set; }

	/// <summary>
	/// Gets the type of this object element.
	/// </summary>
	public Type ElementType => elementType;

	/// <summary>
	/// Gets a read-only collection of properties set on this XamlObject.
	/// This includes both attribute and element properties.
	/// </summary>
	public IList<XamlProperty> Properties => properties.AsReadOnly();

	/// <summary>
	/// Gets the name of the content property.
	/// </summary>
	public string ContentPropertyName => contentPropertyName;

	/// <summary>
	/// Gets which property name of the type maps to the XAML x:Name attribute.
	/// </summary>
	public string RuntimeNameProperty => runtimeNameProperty;

	/// <summary>
	/// Gets which property of the type maps to the XAML x:Name attribute.
	/// </summary>
	public XamlProperty NameProperty
	{
		get
		{
			if (nameProperty == null && runtimeNameProperty != null)
			{
				nameProperty = FindOrCreateProperty(runtimeNameProperty);
			}
			return nameProperty;
		}
	}

	/// <summary>
	/// Gets/Sets the name of this XamlObject.
	/// </summary>
	public string Name
	{
		get
		{
			string text = GetXamlAttribute("Name");
			if (string.IsNullOrEmpty(text) && NameProperty != null && NameProperty.IsSet)
			{
				text = (string)NameProperty.ValueOnInstance;
			}
			if (text == string.Empty)
			{
				text = null;
			}
			return text;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				SetXamlAttribute("Name", null);
			}
			else
			{
				SetXamlAttribute("Name", value);
			}
		}
	}

	/// <summary>
	/// Gets/Sets the <see cref="T:ICSharpCode.WpfDesign.XamlDom.XamlObjectServiceProvider" /> associated with this XamlObject.
	/// </summary>
	public XamlObjectServiceProvider ServiceProvider { get; set; }

	/// <summary>
	/// Is raised when the name of this XamlObject changes.
	/// </summary>
	public event EventHandler NameChanged;

	/// <summary>For use by XamlParser only.</summary>
	internal XamlObject(XamlDocument document, XmlElement element, Type elementType, object instance)
	{
		this.document = document;
		this.element = element;
		this.elementType = elementType;
		this.instance = instance;
		if (instance is IXamlObjectOwner xamlObjectOwner)
		{
			xamlObjectOwner.XamlObject = this;
		}
		contentPropertyName = GetContentPropertyName(elementType);
		XamlSetTypeConverter = GetTypeConverterDelegate(elementType);
		ServiceProvider = new XamlObjectServiceProvider(this);
		CreateWrapper();
		if (elementType.GetCustomAttributes(typeof(RuntimeNamePropertyAttribute), inherit: true) is RuntimeNamePropertyAttribute[] array && array.Length != 0 && !string.IsNullOrEmpty(array[0].Name))
		{
			runtimeNameProperty = array[0].Name;
		}
	}

	/// <summary>For use by XamlParser only.</summary>
	internal void AddProperty(XamlProperty property)
	{
		properties.Add(property);
	}

	internal override object GetValueFor(XamlPropertyInfo targetProperty)
	{
		if (IsMarkupExtension)
		{
			object obj = ProvideValue();
			if (obj is string && targetProperty != null && targetProperty.ReturnType != typeof(string))
			{
				return XamlParser.CreateObjectFromAttributeText((string)obj, targetProperty, this);
			}
			return obj;
		}
		return instance;
	}

	internal override XmlNode GetNodeForCollection()
	{
		return element;
	}

	internal override void OnParentPropertyChanged()
	{
		parentObject = ((ParentProperty != null) ? ParentProperty.ParentObject : null);
		base.OnParentPropertyChanged();
	}

	private string GetPrefixOfNamespace(string ns, XmlElement target)
	{
		string prefixOfNamespace = target.GetPrefixOfNamespace(ns);
		if (!string.IsNullOrEmpty(prefixOfNamespace))
		{
			return prefixOfNamespace;
		}
		for (XamlObject xamlObject = this; xamlObject != null; xamlObject = xamlObject.ParentObject)
		{
			prefixOfNamespace = xamlObject.XmlElement.GetPrefixOfNamespace(ns);
			if (!string.IsNullOrEmpty(prefixOfNamespace))
			{
				return prefixOfNamespace;
			}
		}
		return null;
	}

	private XmlElement VirtualAttachTo(XmlElement e, XmlElement target)
	{
		string prefixOfNamespace = GetPrefixOfNamespace(e.NamespaceURI, target);
		XmlElement xmlElement = e.OwnerDocument.CreateElement(prefixOfNamespace, e.LocalName, e.NamespaceURI);
		foreach (XmlAttribute attribute in target.Attributes)
		{
			if (attribute.Prefix == "xmlns" || attribute.Name == "xmlns")
			{
				xmlElement.Attributes.Append(attribute.Clone() as XmlAttribute);
			}
		}
		while (e.HasChildNodes)
		{
			xmlElement.AppendChild(e.FirstChild);
		}
		XmlAttributeCollection attributes = e.Attributes;
		while (attributes.Count > 0)
		{
			xmlElement.Attributes.Append(attributes[0]);
		}
		return xmlElement;
	}

	/// <summary>
	/// Gets the name of the content property for the specified element type, or null if not available.
	/// </summary>
	/// <param name="elementType">The element type to get the content property name for.</param>
	/// <returns>The name of the content property for the specified element type, or null if not available.</returns>
	internal static string GetContentPropertyName(Type elementType)
	{
		if (elementType.GetCustomAttributes(typeof(ContentPropertyAttribute), inherit: true) is ContentPropertyAttribute[] array && array.Length != 0)
		{
			return array[0].Name;
		}
		return null;
	}

	internal static TypeConverterDelegate GetTypeConverterDelegate(Type elementType)
	{
		if (elementType.GetCustomAttributes(typeof(XamlSetTypeConverterAttribute), inherit: true) is XamlSetTypeConverterAttribute[] array && array.Length != 0)
		{
			string xamlSetTypeConverterHandler = array[0].XamlSetTypeConverterHandler;
			MethodInfo method = elementType.GetMethod(xamlSetTypeConverterHandler, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			return (TypeConverterDelegate)Delegate.CreateDelegate(typeof(TypeConverterDelegate), method);
		}
		return null;
	}

	internal override void AddNodeTo(XamlProperty property)
	{
		if (!UpdateXmlAttribute(force: true, out var _))
		{
			property.AddChildNodeToProperty(element);
		}
		UpdateMarkupExtensionChain();
	}

	internal override void RemoveNodeFromParent()
	{
		XamlObject holder;
		if (XmlAttribute != null && XmlAttribute.OwnerElement != null)
		{
			XmlAttribute.OwnerElement.RemoveAttribute(XmlAttribute.Name);
			xmlAttribute = null;
		}
		else if (!UpdateXmlAttribute(force: false, out holder))
		{
			element.ParentNode.RemoveChild(element);
		}
	}

	internal void OnPropertyChanged(XamlProperty property)
	{
		if (!UpdateXmlAttribute(force: false, out var holder) && holder != null && holder.XmlAttribute != null)
		{
			holder.XmlAttribute.OwnerElement.RemoveAttributeNode(holder.XmlAttribute);
			holder.xmlAttribute = null;
			holder.ParentProperty.AddChildNodeToProperty(holder.element);
			bool flag = false;
			foreach (XamlObject item in (from prop in holder.Properties
				where prop.IsSet
				select prop.PropertyValue).OfType<XamlObject>())
			{
				bool flag2 = item.UpdateXmlAttribute(force: true, out var _);
				if (item == this)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				UpdateXmlAttribute(force: true, out holder);
			}
		}
		UpdateMarkupExtensionChain();
		if (!element.HasChildNodes && !element.IsEmpty)
		{
			element.IsEmpty = true;
		}
		if (property == NameProperty && NameChanged != null)
		{
			NameChanged(this, EventArgs.Empty);
		}
	}

	private void UpdateChildMarkupExtensions(XamlObject obj)
	{
		foreach (XamlProperty property in obj.Properties)
		{
			if (property.IsSet)
			{
				if (property.PropertyValue is XamlObject obj2)
				{
					UpdateChildMarkupExtensions(obj2);
				}
			}
			else
			{
				if (!property.IsCollection)
				{
					continue;
				}
				foreach (XamlObject item in property.CollectionElements.OfType<XamlObject>())
				{
					UpdateChildMarkupExtensions(item);
				}
			}
		}
		if (obj.IsMarkupExtension && obj.ParentProperty != null)
		{
			obj.ParentProperty.UpdateValueOnInstance();
		}
	}

	private void UpdateMarkupExtensionChain()
	{
		UpdateChildMarkupExtensions(this);
		XamlObject xamlObject = ParentObject;
		while (xamlObject != null && xamlObject.IsMarkupExtension && xamlObject.ParentProperty != null)
		{
			xamlObject.ParentProperty.UpdateValueOnInstance();
			xamlObject = xamlObject.ParentObject;
		}
	}

	private bool UpdateXmlAttribute(bool force, out XamlObject holder)
	{
		holder = FindXmlAttributeHolder();
		if (((holder == null) & force) && IsMarkupExtension)
		{
			holder = this;
		}
		if (holder != null && MarkupExtensionPrinter.CanPrint(holder))
		{
			string attribute = MarkupExtensionPrinter.Print(holder);
			XmlAttribute xmlAttribute = holder.ParentProperty.SetAttribute(attribute);
			if (xmlAttribute != null)
			{
				holder.XmlAttribute = xmlAttribute;
			}
			return true;
		}
		return false;
	}

	private XamlObject FindXmlAttributeHolder()
	{
		XamlObject xamlObject = this;
		while (xamlObject != null && xamlObject.IsMarkupExtension)
		{
			if (xamlObject.XmlAttribute != null)
			{
				return xamlObject;
			}
			xamlObject = xamlObject.ParentObject;
		}
		return null;
	}

	/// <summary>
	/// Finds the specified property, or creates it if it doesn't exist.
	/// </summary>
	public XamlProperty FindOrCreateProperty(string propertyName)
	{
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		foreach (XamlProperty property in properties)
		{
			if (!property.IsAttached && property.PropertyName == propertyName)
			{
				return property;
			}
		}
		PropertyDescriptorCollection propertyDescriptorCollection = TypeDescriptor.GetProperties(instance);
		PropertyDescriptor propertyDescriptor = propertyDescriptorCollection[propertyName];
		if (propertyDescriptor == null)
		{
			propertyDescriptorCollection = TypeDescriptor.GetProperties(elementType);
			propertyDescriptor = propertyDescriptorCollection[propertyName];
		}
		XamlProperty xamlProperty;
		if (propertyDescriptor != null)
		{
			xamlProperty = new XamlProperty(this, new XamlNormalPropertyInfo(propertyDescriptor));
		}
		else
		{
			EventDescriptorCollection events = TypeDescriptor.GetEvents(instance);
			EventDescriptor eventDescriptor = events[propertyName];
			if (eventDescriptor == null)
			{
				events = TypeDescriptor.GetEvents(elementType);
				eventDescriptor = events[propertyName];
			}
			if (eventDescriptor == null)
			{
				throw new ArgumentException("The property '" + propertyName + "' doesn't exist on " + elementType.FullName, "propertyName");
			}
			xamlProperty = new XamlProperty(this, new XamlEventPropertyInfo(eventDescriptor));
		}
		properties.Add(xamlProperty);
		return xamlProperty;
	}

	/// <summary>
	/// Finds the specified property, or creates it if it doesn't exist.
	/// </summary>
	public XamlProperty FindOrCreateAttachedProperty(Type ownerType, string propertyName)
	{
		if (ownerType == null)
		{
			throw new ArgumentNullException("ownerType");
		}
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		foreach (XamlProperty property in properties)
		{
			if (property.IsAttached && property.PropertyTargetType == ownerType && property.PropertyName == propertyName)
			{
				return property;
			}
		}
		XamlPropertyInfo xamlPropertyInfo = XamlParser.TryFindAttachedProperty(ownerType, propertyName);
		if (xamlPropertyInfo == null)
		{
			throw new ArgumentException("The attached property '" + propertyName + "' doesn't exist on " + ownerType.FullName, "propertyName");
		}
		XamlProperty xamlProperty = new XamlProperty(this, xamlPropertyInfo);
		properties.Add(xamlProperty);
		return xamlProperty;
	}

	/// <summary>
	/// Gets an attribute in the x:-namespace.
	/// </summary>
	public string GetXamlAttribute(string name)
	{
		string attribute = element.GetAttribute(name, "http://schemas.microsoft.com/winfx/2006/xaml");
		if (string.IsNullOrEmpty(attribute))
		{
			attribute = element.GetAttribute(name, "http://schemas.microsoft.com/winfx/2009/xaml");
		}
		return attribute;
	}

	/// <summary>
	/// Sets an attribute in the x:-namespace.
	/// </summary>
	public void SetXamlAttribute(string name, string value)
	{
		XamlProperty xamlProperty = null;
		bool flag = false;
		if (name == "Name")
		{
			flag = true;
			string text = GetXamlAttribute("Name");
			if (string.IsNullOrEmpty(text))
			{
				xamlProperty = NameProperty;
				if (xamlProperty != null)
				{
					if (xamlProperty.IsSet)
					{
						text = (string)xamlProperty.ValueOnInstance;
					}
					else
					{
						xamlProperty = null;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = null;
			}
			NameScopeHelper.NameChanged(this, text, value);
		}
		if (value == null)
		{
			element.RemoveAttribute(name, "http://schemas.microsoft.com/winfx/2006/xaml");
		}
		else
		{
			string prefixOfNamespace = element.GetPrefixOfNamespace("http://schemas.microsoft.com/winfx/2006/xaml");
			string prefixOfNamespace2 = element.GetPrefixOfNamespace("http://schemas.microsoft.com/winfx/2009/xaml");
			if (!string.IsNullOrEmpty(prefixOfNamespace))
			{
				XmlAttribute xmlAttribute = element.OwnerDocument.CreateAttribute(prefixOfNamespace, name, "http://schemas.microsoft.com/winfx/2006/xaml");
				xmlAttribute.InnerText = value;
				element.SetAttributeNode(xmlAttribute);
			}
			else if (!string.IsNullOrEmpty(prefixOfNamespace2))
			{
				XmlAttribute xmlAttribute2 = element.OwnerDocument.CreateAttribute(prefixOfNamespace, name, "http://schemas.microsoft.com/winfx/2009/xaml");
				xmlAttribute2.InnerText = value;
				element.SetAttributeNode(xmlAttribute2);
			}
			else
			{
				element.SetAttribute(name, "http://schemas.microsoft.com/winfx/2006/xaml", value);
			}
		}
		if (!flag)
		{
			return;
		}
		bool nameChangedAlreadyRaised = false;
		if (xamlProperty != null)
		{
			EventHandler value2 = (object sender, EventArgs e) =>
			{
				nameChangedAlreadyRaised = true;
			};
			NameChanged += value2;
			try
			{
				xamlProperty.Reset();
			}
			finally
			{
				NameChanged -= value2;
			}
		}
		if (NameChanged != null && !nameChangedAlreadyRaised)
		{
			NameChanged(this, EventArgs.Empty);
		}
	}

	private void CreateWrapper()
	{
		if (Instance is BindingBase)
		{
			wrapper = new BindingWrapper(this);
		}
		else if (Instance is StaticResourceExtension)
		{
			wrapper = new StaticResourceWrapper(this);
		}
		if (wrapper == null && IsMarkupExtension)
		{
			if (Instance.GetType().GetCustomAttributes(typeof(MarkupExtensionWrapperAttribute), inherit: false).FirstOrDefault() is MarkupExtensionWrapperAttribute markupExtensionWrapperAttribute)
			{
				wrapper = MarkupExtensionWrapper.CreateWrapper(markupExtensionWrapperAttribute.MarkupExtensionWrapperType, this);
			}
			else
			{
				wrapper = MarkupExtensionWrapper.TryCreateWrapper(Instance.GetType(), this);
			}
		}
	}

	private object ProvideValue()
	{
		if (wrapper != null)
		{
			return wrapper.ProvideValue();
		}
		if (ParentObject != null && ParentObject.ElementType == typeof(Setter) && ElementType == typeof(DynamicResourceExtension))
		{
			return Instance;
		}
		return (Instance as MarkupExtension).ProvideValue(ServiceProvider);
	}

	internal string GetNameForMarkupExtension()
	{
		string text = XmlElement.Name;
		if (text.EndsWith("Extension", StringComparison.Ordinal))
		{
			text = text.Substring(0, text.Length - 9);
		}
		return text;
	}
}
