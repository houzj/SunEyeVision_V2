using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using System.Xaml;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Describes a property on a <see cref="T:ICSharpCode.WpfDesign.XamlDom.XamlObject" />.
/// </summary>
[DebuggerDisplay("XamlProperty: {PropertyName}")]
public sealed class XamlProperty
{
	private XamlObject parentObject;

	internal readonly XamlPropertyInfo propertyInfo;

	private XamlPropertyValue propertyValue;

	private CollectionElementsCollection collectionElements;

	private bool isCollection;

	private bool isResources;

	private static readonly IList<XamlPropertyValue> emptyCollectionElementsArray = new XamlPropertyValue[0];

	private XamlMember _systemXamlMemberForProperty = null;

	private XamlType _systemXamlTypeForProperty = null;

	private XmlElement _propertyElement;

	/// <summary>
	/// Gets the parent object for which this property was declared.
	/// </summary>
	public XamlObject ParentObject => parentObject;

	/// <summary>
	/// Gets the property name.
	/// </summary>
	public string PropertyName => propertyInfo.Name;

	/// <summary>
	/// Gets the type the property is declared on.
	/// </summary>
	public Type PropertyTargetType => propertyInfo.TargetType;

	/// <summary>
	/// Gets if this property is an attached property.
	/// </summary>
	public bool IsAttached => propertyInfo.IsAttached;

	/// <summary>
	/// Gets if this property is an event.
	/// </summary>
	public bool IsEvent => propertyInfo.IsEvent;

	/// <summary>
	/// Gets the return type of the property.
	/// </summary>
	public Type ReturnType => propertyInfo.ReturnType;

	/// <summary>
	/// Gets the type converter used to convert property values to/from string.
	/// </summary>
	public TypeConverter TypeConverter => propertyInfo.TypeConverter;

	/// <summary>
	/// Gets the category of the property.
	/// </summary>
	public string Category => propertyInfo.Category;

	/// <summary>
	/// Gets the value of the property. Can be null if the property is a collection property.
	/// </summary>
	public XamlPropertyValue PropertyValue
	{
		get
		{
			return propertyValue;
		}
		set
		{
			SetPropertyValue(value);
		}
	}

	/// <summary>
	/// Gets if the property represents the FrameworkElement.Resources property that holds a locally-defined resource dictionary.
	/// </summary>
	public bool IsResources => isResources;

	/// <summary>
	/// Gets if the property is a collection property.
	/// </summary>
	public bool IsCollection => isCollection;

	/// <summary>
	/// Gets the collection elements of the property. Is empty if the property is not a collection.
	/// </summary>
	public IList<XamlPropertyValue> CollectionElements
	{
		get
		{
			IList<XamlPropertyValue> list = collectionElements;
			return list ?? emptyCollectionElementsArray;
		}
	}

	/// <summary>
	/// Gets if the property is set.
	/// </summary>
	public bool IsSet => propertyValue != null || _propertyElement != null;

	/// <summary>
	/// Gets a <see cref="T:System.Xaml.XamlMember" /> representing the property. 
	/// </summary>
	public XamlMember SystemXamlMemberForProperty
	{
		get
		{
			if (_systemXamlMemberForProperty == null)
			{
				_systemXamlMemberForProperty = new XamlMember(PropertyName, SystemXamlTypeForProperty, isAttachable: false);
			}
			return _systemXamlMemberForProperty;
		}
	}

	/// <summary>
	/// Gets a <see cref="T:System.Xaml.XamlType" /> representing the type the property is declared on. 
	/// </summary>
	public XamlType SystemXamlTypeForProperty
	{
		get
		{
			if (_systemXamlTypeForProperty == null)
			{
				_systemXamlTypeForProperty = new XamlType(PropertyTargetType, ParentObject.ServiceProvider.SchemaContext);
			}
			return _systemXamlTypeForProperty;
		}
	}

	/// <summary>
	/// Gets/Sets the value of the property on the instance without updating the XAML document.
	/// </summary>
	public object ValueOnInstance
	{
		get
		{
			if (IsEvent)
			{
				if (propertyValue != null)
				{
					return propertyValue.GetValueFor(null);
				}
				return null;
			}
			return propertyInfo.GetValue(parentObject.Instance);
		}
		set
		{
			object value2 = value;
			if (propertyInfo.ReturnType == typeof(Uri))
			{
				value2 = ParentObject.OwnerDocument.TypeFinder.ConvertUriToLocalUri((Uri)value);
			}
			propertyInfo.SetValue(parentObject.Instance, value2);
			if (ValueOnInstanceChanged != null)
			{
				ValueOnInstanceChanged(this, EventArgs.Empty);
			}
		}
	}

	/// <summary>
	/// Gets the value of the text property on the instance without updating the XAML document.
	/// </summary>
	public string TextValueOnInstance
	{
		get
		{
			if (propertyValue is XamlTextValue)
			{
				return propertyValue.GetValueFor(null) as string;
			}
			return null;
		}
	}

	/// <summary>
	/// Gets if this property is considered "advanced" and should be hidden by default in a property grid.
	/// </summary>
	public bool IsAdvanced => propertyInfo.IsAdvanced;

	/// <summary>
	/// Gets the dependency property.
	/// </summary>
	public DependencyProperty DependencyProperty => propertyInfo.DependencyProperty;

	/// <summary>
	/// Occurs when the value of the IsSet property has changed.
	/// </summary>
	public event EventHandler IsSetChanged;

	/// <summary>
	/// Occurs when the value of the property has changed.
	/// </summary>
	public event EventHandler ValueChanged;

	/// <summary>
	/// Occurs when MarkupExtension evaluated PropertyValue dosn't changed but ValueOnInstance does.
	/// </summary>
	public event EventHandler ValueOnInstanceChanged;

	internal XamlProperty(XamlObject parentObject, XamlPropertyInfo propertyInfo, XamlPropertyValue propertyValue)
		: this(parentObject, propertyInfo)
	{
		PossiblyNameChanged(null, propertyValue);
		this.propertyValue = propertyValue;
		if (propertyValue != null)
		{
			propertyValue.ParentProperty = this;
		}
		UpdateValueOnInstance();
	}

	internal XamlProperty(XamlObject parentObject, XamlPropertyInfo propertyInfo)
	{
		this.parentObject = parentObject;
		this.propertyInfo = propertyInfo;
		if (propertyInfo.IsCollection)
		{
			isCollection = true;
			collectionElements = new CollectionElementsCollection(this);
			collectionElements.CollectionChanged += OnCollectionChanged;
			if (propertyInfo.Name.Equals("Resources", StringComparison.Ordinal) && propertyInfo.ReturnType == typeof(ResourceDictionary))
			{
				isResources = true;
			}
		}
	}

	private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (collectionElements.Count == 0 && propertyValue == null && _propertyElement != null)
		{
			_propertyElement.ParentNode.RemoveChild(_propertyElement);
			_propertyElement = null;
			ParentObject.OnPropertyChanged(this);
			if (IsSetChanged != null)
			{
				IsSetChanged(this, EventArgs.Empty);
			}
			if (ValueChanged != null)
			{
				ValueChanged(this, EventArgs.Empty);
			}
		}
	}

	private void SetPropertyValue(XamlPropertyValue value)
	{
		bool isSet = IsSet;
		PossiblyNameChanged(propertyValue, value);
		if (propertyValue is XamlObject { IsMarkupExtension: not false })
		{
			propertyInfo.ResetValue(parentObject.Instance);
		}
		ResetInternal();
		propertyValue = value;
		if (propertyValue != null)
		{
			propertyValue.ParentProperty = this;
			propertyValue.AddNodeTo(this);
		}
		UpdateValueOnInstance();
		ParentObject.OnPropertyChanged(this);
		if (!isSet && IsSetChanged != null)
		{
			IsSetChanged(this, EventArgs.Empty);
		}
		if (ValueChanged != null)
		{
			ValueChanged(this, EventArgs.Empty);
		}
	}

	internal void UpdateValueOnInstance()
	{
		if (PropertyValue != null)
		{
			try
			{
				ValueOnInstance = PropertyValue.GetValueFor(propertyInfo);
				if (parentObject.XamlSetTypeConverter != null && propertyValue is XamlTextValue)
				{
					ParentObject.XamlSetTypeConverter(parentObject.Instance, new XamlSetTypeConverterEventArgs(SystemXamlMemberForProperty, null, ((XamlTextValue)propertyValue).Text, parentObject.OwnerDocument.GetTypeDescriptorContext(parentObject), null));
				}
				if (propertyInfo.DependencyProperty == DesignTimeProperties.DesignWidthProperty)
				{
					XamlProperty xamlProperty = ParentObject.Properties.FirstOrDefault((XamlProperty x) => x.DependencyProperty == FrameworkElement.WidthProperty);
					if (xamlProperty == null || !xamlProperty.IsSet)
					{
						((FrameworkElement)ParentObject.Instance).Width = (double)ValueOnInstance;
					}
				}
				if (propertyInfo.DependencyProperty == DesignTimeProperties.DesignHeightProperty)
				{
					XamlProperty xamlProperty2 = ParentObject.Properties.FirstOrDefault((XamlProperty x) => x.DependencyProperty == FrameworkElement.HeightProperty);
					if (xamlProperty2 == null || !xamlProperty2.IsSet)
					{
						((FrameworkElement)ParentObject.Instance).Height = (double)ValueOnInstance;
					}
				}
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		if (!IsCollection || !(ValueOnInstance is IList list))
		{
			return;
		}
		list.Clear();
		foreach (XamlPropertyValue collectionElement in CollectionElements)
		{
			object valueFor = collectionElement.GetValueFor(propertyInfo);
			list.Add(valueFor);
		}
	}

	/// <summary>
	/// Resets the properties value.
	/// </summary>
	public void Reset()
	{
		if (IsSet)
		{
			propertyInfo.ResetValue(parentObject.Instance);
			ResetInternal();
			ParentObject.OnPropertyChanged(this);
			if (IsSetChanged != null)
			{
				IsSetChanged(this, EventArgs.Empty);
			}
			if (ValueChanged != null)
			{
				ValueChanged(this, EventArgs.Empty);
			}
		}
	}

	private void ResetInternal()
	{
		bool flag = false;
		if (propertyValue != null)
		{
			flag = IsCollection;
			propertyValue.RemoveNodeFromParent();
			propertyValue.ParentProperty = null;
			propertyValue = null;
		}
		if (_propertyElement != null)
		{
			if (!flag)
			{
				_propertyElement.ParentNode.RemoveChild(_propertyElement);
			}
			_propertyElement = null;
		}
	}

	internal void ParserSetPropertyElement(XmlElement propertyElement)
	{
		XmlElement propertyElement2 = _propertyElement;
		if (propertyElement2 == propertyElement)
		{
			return;
		}
		_propertyElement = propertyElement;
		if (propertyElement2 == null || !IsCollection)
		{
			return;
		}
		foreach (XamlPropertyValue collectionElement in collectionElements)
		{
			collectionElement.RemoveNodeFromParent();
			collectionElement.AddNodeTo(this);
		}
		propertyElement2.ParentNode.RemoveChild(propertyElement2);
	}

	private bool IsFirstChildResources(XamlObject obj)
	{
		return obj.XmlElement.FirstChild != null && obj.XmlElement.FirstChild.Name.EndsWith(".Resources") && obj.Properties.Where((XamlProperty prop) => prop.IsResources).FirstOrDefault() != null;
	}

	private XmlElement CreatePropertyElement()
	{
		Type propertyElementType = GetPropertyElementType();
		string namespaceFor = parentObject.OwnerDocument.GetNamespaceFor(propertyElementType);
		return parentObject.OwnerDocument.XmlDocument.CreateElement(parentObject.OwnerDocument.GetPrefixForNamespace(namespaceFor), propertyElementType.Name + "." + PropertyName, namespaceFor);
	}

	private Type GetPropertyElementType()
	{
		return IsAttached ? PropertyTargetType : parentObject.ElementType;
	}

	private static XmlNode FindChildNode(XmlNode node, Type elementType, string propertyName, XamlDocument xamlDocument)
	{
		string text = elementType.Name + "." + propertyName;
		List<string> namespacesFor = xamlDocument.GetNamespacesFor(elementType);
		string namespaceFor = xamlDocument.GetNamespaceFor(elementType, getClrNamespace: true);
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.LocalName == text && (namespacesFor.Contains(childNode.NamespaceURI) || childNode.NamespaceURI == namespaceFor))
			{
				return childNode;
			}
		}
		Type baseType = elementType.BaseType;
		namespacesFor = xamlDocument.GetNamespacesFor(baseType);
		while (baseType != typeof(object) && !(baseType.GetProperty(propertyName) == null))
		{
			text = baseType.Name + "." + propertyName;
			foreach (XmlNode childNode2 in node.ChildNodes)
			{
				if (childNode2.LocalName == text && namespacesFor.Contains(childNode2.NamespaceURI))
				{
					return childNode2;
				}
			}
			baseType = baseType.BaseType;
		}
		return null;
	}

	private bool IsNodeCollectionForThisProperty(XmlNode node)
	{
		return _propertyElement == null && ReturnType.IsAssignableFrom(ParentObject.OwnerDocument.TypeFinder.GetType(node.NamespaceURI, node.LocalName));
	}

	internal void AddChildNodeToProperty(XmlNode newChildNode)
	{
		if (IsCollection)
		{
			if (IsNodeCollectionForThisProperty(newChildNode))
			{
				Type propertyElementType = GetPropertyElementType();
				XmlNode xmlNode = FindChildNode(parentObject.XmlElement, propertyElementType, PropertyName, parentObject.OwnerDocument);
				if (xmlNode == null)
				{
					xmlNode = CreatePropertyElement();
					parentObject.XmlElement.AppendChild(xmlNode);
				}
				else if ((from XmlNode x in xmlNode.ChildNodes
					where !(x is XmlWhitespace)
					select x).Count() > 0)
				{
					throw new XamlLoadException("Collection property node must have no children when adding collection element.");
				}
				xmlNode.AppendChild(newChildNode);
				_propertyElement = (XmlElement)newChildNode;
			}
			else
			{
				InsertNodeInCollection(newChildNode, collectionElements.Count);
			}
			return;
		}
		if (_propertyElement == null)
		{
			if (PropertyName == parentObject.ContentPropertyName)
			{
				if (IsFirstChildResources(parentObject))
				{
					parentObject.XmlElement.InsertAfter(newChildNode, parentObject.XmlElement.FirstChild);
				}
				else
				{
					parentObject.XmlElement.InsertBefore(newChildNode, parentObject.XmlElement.FirstChild);
				}
				return;
			}
			_propertyElement = CreatePropertyElement();
			if (IsFirstChildResources(parentObject))
			{
				parentObject.XmlElement.InsertAfter(_propertyElement, parentObject.XmlElement.FirstChild);
			}
			else
			{
				parentObject.XmlElement.InsertBefore(_propertyElement, parentObject.XmlElement.FirstChild);
			}
		}
		_propertyElement.AppendChild(newChildNode);
	}

	internal void InsertNodeInCollection(XmlNode newChildNode, int index)
	{
		XmlElement xmlElement = _propertyElement;
		if (xmlElement == null)
		{
			if (collectionElements.Count == 0 && PropertyName != ParentObject.ContentPropertyName)
			{
				_propertyElement = CreatePropertyElement();
				if (IsResources)
				{
					parentObject.XmlElement.PrependChild(_propertyElement);
				}
				else
				{
					parentObject.XmlElement.AppendChild(_propertyElement);
				}
				xmlElement = _propertyElement;
			}
			else
			{
				xmlElement = parentObject.XmlElement;
			}
		}
		if (collectionElements.Count == 0)
		{
			xmlElement.AppendChild(newChildNode);
		}
		else if (index == collectionElements.Count)
		{
			xmlElement.InsertAfter(newChildNode, collectionElements[collectionElements.Count - 1].GetNodeForCollection());
		}
		else
		{
			xmlElement.InsertBefore(newChildNode, collectionElements[index].GetNodeForCollection());
		}
	}

	internal XmlAttribute SetAttribute(string value)
	{
		XmlElement xmlElement = ParentObject.XmlElement;
		string text;
		if (IsAttached)
		{
			text = ((!(PropertyTargetType == typeof(DesignTimeProperties)) && !(PropertyTargetType == typeof(MarkupCompatibilityProperties)) && !(PropertyTargetType == typeof(XamlNamespaceProperties))) ? (PropertyTargetType.Name + "." + PropertyName) : PropertyName);
			string namespaceFor = ParentObject.OwnerDocument.GetNamespaceFor(PropertyTargetType);
			string value2 = xmlElement.GetPrefixOfNamespace(namespaceFor);
			if (string.IsNullOrEmpty(value2))
			{
				value2 = ParentObject.OwnerDocument.GetPrefixForNamespace(namespaceFor);
			}
			if (!string.IsNullOrEmpty(value2))
			{
				xmlElement.SetAttribute(text, namespaceFor, value);
				return xmlElement.GetAttributeNode(text, namespaceFor);
			}
		}
		else
		{
			text = PropertyName;
		}
		xmlElement.SetAttribute(text, string.Empty, value);
		return xmlElement.GetAttributeNode(text);
	}

	internal string GetNameForMarkupExtension()
	{
		if (IsAttached)
		{
			string text = PropertyTargetType.Name + "." + PropertyName;
			XmlElement xmlElement = ParentObject.XmlElement;
			string namespaceFor = ParentObject.OwnerDocument.GetNamespaceFor(PropertyTargetType);
			string prefixOfNamespace = xmlElement.GetPrefixOfNamespace(namespaceFor);
			if (string.IsNullOrEmpty(prefixOfNamespace))
			{
				return text;
			}
			return prefixOfNamespace + ":" + text;
		}
		return PropertyName;
	}

	/// <summary>
	/// used internally by the XamlParser.
	/// Add a collection element that already is part of the XML DOM.
	/// </summary>
	internal void ParserAddCollectionElement(XmlElement collectionPropertyElement, XamlPropertyValue val)
	{
		if (collectionPropertyElement != null && _propertyElement == null)
		{
			ParserSetPropertyElement(collectionPropertyElement);
		}
		collectionElements.AddInternal(val);
		val.ParentProperty = this;
		if (collectionPropertyElement != _propertyElement)
		{
			val.RemoveNodeFromParent();
			val.AddNodeTo(this);
		}
	}

	private void PossiblyNameChanged(XamlPropertyValue oldValue, XamlPropertyValue newValue)
	{
		if (ParentObject.RuntimeNameProperty != null && PropertyName == ParentObject.RuntimeNameProperty)
		{
			if (!string.IsNullOrEmpty(ParentObject.GetXamlAttribute("Name")))
			{
				throw new XamlLoadException("The property 'Name' is set more than once.");
			}
			string oldName = null;
			string newName = null;
			if (oldValue is XamlTextValue xamlTextValue)
			{
				oldName = xamlTextValue.Text;
			}
			if (newValue is XamlTextValue xamlTextValue2)
			{
				newName = xamlTextValue2.Text;
			}
			NameScopeHelper.NameChanged(ParentObject, oldName, newName);
		}
	}
}
