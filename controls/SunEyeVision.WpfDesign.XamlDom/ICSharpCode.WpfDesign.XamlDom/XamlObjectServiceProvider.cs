using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Markup;
using System.Xaml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// A service provider that provides the IProvideValueTarget and IXamlTypeResolver services.
/// No other services (e.g. from the document's service provider) are offered.
/// </summary>
public class XamlObjectServiceProvider : IServiceProvider, IXamlNameResolver, IProvideValueTarget, IXamlSchemaContextProvider, IAmbientProvider, IUriContext
{
	private XamlSchemaContext iCsharpXamlSchemaContext;

	/// <summary>
	/// Gets the XamlObject that owns this service provider (e.g. the XamlObject that represents a markup extension).
	/// </summary>
	public XamlObject XamlObject { get; private set; }

	internal XamlTypeResolverProvider Resolver { get; private set; }

	/// <summary>
	/// Gets the target object (the DependencyObject instance on which a property should be set)
	/// </summary>
	public object TargetObject
	{
		get
		{
			XamlProperty parentProperty = XamlObject.ParentProperty;
			if (parentProperty == null)
			{
				return null;
			}
			if (parentProperty.IsCollection)
			{
				return parentProperty.ValueOnInstance;
			}
			return parentProperty.ParentObject.Instance;
		}
	}

	/// <summary>
	/// Gets the target dependency property.
	/// </summary>
	public object TargetProperty => XamlObject.ParentProperty?.DependencyProperty;

	/// <inheritdoc />		
	public virtual Uri BaseUri
	{
		get
		{
			return new Uri("pack://application:,,,/");
		}
		set
		{
		}
	}

	/// <inheritdoc />
	public XamlSchemaContext SchemaContext
	{
		get
		{
			XamlSchemaContext xamlSchemaContext = iCsharpXamlSchemaContext ?? System.Windows.Markup.XamlReader.GetWpfSchemaContext();
			XamlSchemaContext result = xamlSchemaContext;
			iCsharpXamlSchemaContext = xamlSchemaContext;
			return result;
		}
	}

	/// <inheritdoc />
	public bool IsFixupTokenAvailable => false;

	/// <inheritdoc />
	public event EventHandler OnNameScopeInitializationComplete;

	/// <summary>
	/// Creates a new XamlObjectServiceProvider instance.
	/// </summary>
	public XamlObjectServiceProvider(XamlObject obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		XamlObject = obj;
		Resolver = new XamlTypeResolverProvider(obj);
	}

	/// <summary>
	/// Retrieves the service of the specified type.
	/// </summary>
	public object GetService(Type serviceType)
	{
		if (serviceType == typeof(IProvideValueTarget))
		{
			return this;
		}
		if (serviceType == typeof(IXamlTypeResolver))
		{
			return Resolver;
		}
		if (serviceType == typeof(XamlTypeResolverProvider))
		{
			return Resolver;
		}
		if (serviceType == typeof(IXamlSchemaContextProvider))
		{
			return this;
		}
		if (serviceType == typeof(IAmbientProvider))
		{
			return this;
		}
		if (serviceType == typeof(IXamlNameResolver))
		{
			return this;
		}
		if (serviceType == typeof(IUriContext))
		{
			return this;
		}
		return null;
	}

	/// <inheritdoc />
	public AmbientPropertyValue GetFirstAmbientValue(IEnumerable<XamlType> ceilingTypes, params XamlMember[] properties)
	{
		return GetAllAmbientValues(ceilingTypes, properties).FirstOrDefault();
	}

	/// <inheritdoc />
	public object GetFirstAmbientValue(params XamlType[] types)
	{
		return null;
	}

	/// <inheritdoc />
	public IEnumerable<AmbientPropertyValue> GetAllAmbientValues(IEnumerable<XamlType> ceilingTypes, params XamlMember[] properties)
	{
		XamlObject obj;
		for (obj = XamlObject.ParentObject; obj != null; obj = obj.ParentObject)
		{
			if (ceilingTypes.Any((XamlType x) => obj.SystemXamlTypeForProperty.CanAssignTo(x)))
			{
				foreach (XamlProperty pr in obj.Properties)
				{
					if (properties.Any((XamlMember x) => x.Name == pr.PropertyName))
					{
						yield return new AmbientPropertyValue(pr.SystemXamlMemberForProperty, pr.ValueOnInstance);
					}
				}
			}
		}
	}

	/// <inheritdoc />
	public IEnumerable<object> GetAllAmbientValues(params XamlType[] types)
	{
		return new List<object>();
	}

	/// <inheritdoc />
	public IEnumerable<AmbientPropertyValue> GetAllAmbientValues(IEnumerable<XamlType> ceilingTypes, bool searchLiveStackOnly, IEnumerable<XamlType> types, params XamlMember[] properties)
	{
		return new List<AmbientPropertyValue>();
	}

	/// <inheritdoc />
	public object Resolve(string name)
	{
		INameScope nameScope = null;
		for (XamlObject xamlObject = XamlObject; xamlObject != null; xamlObject = xamlObject.ParentObject)
		{
			nameScope = NameScopeHelper.GetNameScopeFromObject(xamlObject);
			if (nameScope != null)
			{
				object obj = nameScope.FindName(name);
				if (obj != null)
				{
					return obj;
				}
			}
		}
		return null;
	}

	/// <inheritdoc />
	public object Resolve(string name, out bool isFullyInitialized)
	{
		object obj = Resolve(name);
		isFullyInitialized = obj != null;
		return obj;
	}

	/// <inheritdoc />
	public object GetFixupToken(IEnumerable<string> names)
	{
		return null;
	}

	/// <inheritdoc />
	public object GetFixupToken(IEnumerable<string> names, bool canAssignDirectly)
	{
		return null;
	}

	/// <inheritdoc />
	public IEnumerable<KeyValuePair<string, object>> GetAllNamesAndValuesInScope()
	{
		return null;
	}
}
