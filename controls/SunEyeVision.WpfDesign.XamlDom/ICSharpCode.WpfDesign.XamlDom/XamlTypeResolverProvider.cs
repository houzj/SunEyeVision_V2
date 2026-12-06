using System;
using System.Windows;
using System.Windows.Markup;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

internal sealed class XamlTypeResolverProvider : IXamlTypeResolver, IServiceProvider
{
	private XamlDocument document;

	private XamlObject containingObject;

	private XmlElement ContainingElement => containingObject.XmlElement;

	public XamlTypeResolverProvider(XamlObject containingObject)
	{
		if (containingObject == null)
		{
			throw new ArgumentNullException("containingObject");
		}
		document = containingObject.OwnerDocument;
		this.containingObject = containingObject;
	}

	private string GetNamespaceOfPrefix(string prefix)
	{
		string namespaceOfPrefix = ContainingElement.GetNamespaceOfPrefix(prefix);
		if (!string.IsNullOrEmpty(namespaceOfPrefix))
		{
			return namespaceOfPrefix;
		}
		for (XamlObject parentObject = containingObject; parentObject != null; parentObject = parentObject.ParentObject)
		{
			namespaceOfPrefix = parentObject.XmlElement.GetNamespaceOfPrefix(prefix);
			if (!string.IsNullOrEmpty(namespaceOfPrefix))
			{
				return namespaceOfPrefix;
			}
		}
		return null;
	}

	public Type Resolve(string typeName)
	{
		string namespaceOfPrefix;
		string localName;
		if (typeName.Contains(":"))
		{
			namespaceOfPrefix = GetNamespaceOfPrefix(typeName.Substring(0, typeName.IndexOf(':')));
			localName = typeName.Substring(typeName.IndexOf(':') + 1);
		}
		else
		{
			namespaceOfPrefix = GetNamespaceOfPrefix("");
			localName = typeName;
		}
		if (string.IsNullOrEmpty(namespaceOfPrefix))
		{
			XamlTypeResolverProvider resolver = document.RootElement.ServiceProvider.Resolver;
			if (resolver != null && resolver != this)
			{
				return resolver.Resolve(typeName);
			}
			throw new XamlMarkupExtensionParseException("Unrecognized namespace prefix in type " + typeName);
		}
		return document.TypeFinder.GetType(namespaceOfPrefix, localName);
	}

	public object GetService(Type serviceType)
	{
		if (serviceType == typeof(IXamlTypeResolver) || serviceType == typeof(XamlTypeResolverProvider))
		{
			return this;
		}
		return document.ServiceProvider.GetService(serviceType);
	}

	public XamlPropertyInfo ResolveProperty(string propertyName)
	{
		string namespaceOfPrefix;
		if (propertyName.Contains(":"))
		{
			namespaceOfPrefix = ContainingElement.GetNamespaceOfPrefix(propertyName.Substring(0, propertyName.IndexOf(':')));
			propertyName = propertyName.Substring(propertyName.IndexOf(':') + 1);
		}
		else
		{
			namespaceOfPrefix = ContainingElement.GetNamespaceOfPrefix("");
		}
		Type type = null;
		for (XamlObject parentObject = containingObject; parentObject != null; parentObject = parentObject.ParentObject)
		{
			if (parentObject.Instance is Style style && style.TargetType != null)
			{
				type = style.TargetType;
				break;
			}
		}
		if (propertyName.Contains("."))
		{
			bool tryFindAllProperties = containingObject != null && (containingObject.ElementType == typeof(Setter) || containingObject.IsMarkupExtension);
			return XamlParser.GetPropertyInfo(document.TypeFinder, null, type, namespaceOfPrefix, propertyName, tryFindAllProperties);
		}
		if (type != null)
		{
			return XamlParser.FindProperty(null, type, propertyName);
		}
		return null;
	}

	public object FindResource(object key)
	{
		for (XamlObject parentObject = containingObject; parentObject != null; parentObject = parentObject.ParentObject)
		{
			if (parentObject.Instance is FrameworkElement frameworkElement)
			{
				object obj = frameworkElement.Resources[key];
				if (obj != null)
				{
					return obj;
				}
			}
		}
		return null;
	}

	public object FindLocalResource(object key)
	{
		if (containingObject.Instance is FrameworkElement frameworkElement)
		{
			return frameworkElement.Resources[key];
		}
		return null;
	}
}
