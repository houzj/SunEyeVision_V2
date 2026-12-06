using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;

namespace ICSharpCode.WpfDesign.XamlDom;

internal sealed class XamlNormalPropertyInfo : XamlPropertyInfo
{
	private sealed class TypeTypeConverter : TypeConverter
	{
		public static readonly TypeTypeConverter Instance = new TypeTypeConverter();

		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (sourceType == typeof(string))
			{
				return true;
			}
			return base.CanConvertFrom(context, sourceType);
		}

		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				return null;
			}
			if (value is string)
			{
				IXamlTypeResolver xamlTypeResolver = (IXamlTypeResolver)context.GetService(typeof(IXamlTypeResolver));
				if (xamlTypeResolver == null)
				{
					throw new XamlLoadException("IXamlTypeResolver not found in type descriptor context.");
				}
				return xamlTypeResolver.Resolve((string)value);
			}
			return base.ConvertFrom(context, culture, value);
		}
	}

	private sealed class DependencyPropertyConverter : TypeConverter
	{
		public static readonly DependencyPropertyConverter Instance = new DependencyPropertyConverter();

		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (sourceType == typeof(string))
			{
				return true;
			}
			return base.CanConvertFrom(context, sourceType);
		}

		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				return null;
			}
			if (value is string)
			{
				XamlTypeResolverProvider xamlTypeResolverProvider = (XamlTypeResolverProvider)context.GetService(typeof(XamlTypeResolverProvider));
				if (xamlTypeResolverProvider == null)
				{
					throw new XamlLoadException("XamlTypeResolverProvider not found in type descriptor context.");
				}
				XamlPropertyInfo xamlPropertyInfo = xamlTypeResolverProvider.ResolveProperty((string)value);
				if (xamlPropertyInfo == null)
				{
					throw new XamlLoadException(string.Concat("Could not find property ", value, "."));
				}
				if (xamlPropertyInfo is XamlDependencyPropertyInfo xamlDependencyPropertyInfo)
				{
					return xamlDependencyPropertyInfo.DependencyProperty;
				}
				FieldInfo field = xamlPropertyInfo.TargetType.GetField(xamlPropertyInfo.Name + "Property", BindingFlags.Static | BindingFlags.Public);
				if (field != null && field.FieldType == typeof(DependencyProperty))
				{
					return (DependencyProperty)field.GetValue(null);
				}
				throw new XamlLoadException(string.Concat("Property ", value, " is not a dependency property."));
			}
			return base.ConvertFrom(context, culture, value);
		}
	}

	private PropertyDescriptor _propertyDescriptor;

	private DependencyProperty dependencyProperty;

	public static readonly TypeConverter StringTypeConverter = TypeDescriptor.GetConverter(typeof(string));

	public override DependencyProperty DependencyProperty => dependencyProperty;

	public override Type ReturnType => _propertyDescriptor.PropertyType;

	public override Type TargetType => _propertyDescriptor.ComponentType;

	public override string Category => _propertyDescriptor.Category;

	public override TypeConverter TypeConverter => GetCustomTypeConverter(_propertyDescriptor.PropertyType) ?? _propertyDescriptor.Converter;

	public override string FullyQualifiedName => _propertyDescriptor.ComponentType.FullName + "." + _propertyDescriptor.Name;

	public override string Name => _propertyDescriptor.Name;

	public override bool IsAttached => false;

	public override bool IsCollection => CollectionSupport.IsCollectionType(_propertyDescriptor.PropertyType);

	public override bool IsAdvanced
	{
		get
		{
			if (_propertyDescriptor.Attributes[typeof(EditorBrowsableAttribute)] is EditorBrowsableAttribute editorBrowsableAttribute)
			{
				return editorBrowsableAttribute.State == EditorBrowsableState.Advanced;
			}
			return false;
		}
	}

	public XamlNormalPropertyInfo(PropertyDescriptor propertyDescriptor)
	{
		_propertyDescriptor = propertyDescriptor;
		DependencyPropertyDescriptor dependencyPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(propertyDescriptor);
		if (dependencyPropertyDescriptor != null)
		{
			dependencyProperty = dependencyPropertyDescriptor.DependencyProperty;
		}
	}

	public override object GetValue(object instance)
	{
		return _propertyDescriptor.GetValue(instance);
	}

	public override void SetValue(object instance, object value)
	{
		_propertyDescriptor.SetValue(instance, value);
	}

	public override void ResetValue(object instance)
	{
		try
		{
			_propertyDescriptor.ResetValue(instance);
		}
		catch (Exception)
		{
		}
	}

	public static TypeConverter GetCustomTypeConverter(Type propertyType)
	{
		if (propertyType == typeof(object))
		{
			return StringTypeConverter;
		}
		if (propertyType == typeof(Type))
		{
			return TypeTypeConverter.Instance;
		}
		if (propertyType == typeof(DependencyProperty))
		{
			return DependencyPropertyConverter.Instance;
		}
		return null;
	}
}
