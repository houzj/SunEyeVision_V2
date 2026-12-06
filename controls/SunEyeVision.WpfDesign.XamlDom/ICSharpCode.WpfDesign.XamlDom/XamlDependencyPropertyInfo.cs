using System;
using System.ComponentModel;
using System.Windows;

namespace ICSharpCode.WpfDesign.XamlDom;

internal class XamlDependencyPropertyInfo : XamlPropertyInfo
{
	private readonly DependencyProperty property;

	private readonly bool isAttached;

	private readonly bool isCollection;

	private Func<object, object> attachedGetter;

	public override DependencyProperty DependencyProperty => property;

	public override TypeConverter TypeConverter => TypeDescriptor.GetConverter(ReturnType);

	public override string FullyQualifiedName => TargetType.FullName + "." + Name;

	public override Type TargetType => property.OwnerType;

	public override Type ReturnType => property.PropertyType;

	public override string Name => property.Name;

	public override string Category => "Misc";

	public override bool IsAttached => isAttached;

	public override bool IsCollection => isCollection;

	public XamlDependencyPropertyInfo(DependencyProperty property, bool isAttached, Func<object, object> attachedGetter = null)
	{
		this.property = property;
		this.isAttached = isAttached;
		isCollection = CollectionSupport.IsCollectionType(property.PropertyType);
		this.attachedGetter = attachedGetter;
	}

	public override object GetValue(object instance)
	{
		try
		{
			if (attachedGetter != null)
			{
				return attachedGetter(instance);
			}
		}
		catch (Exception)
		{
		}
		if (instance is DependencyObject dependencyObject)
		{
			return dependencyObject.GetValue(property);
		}
		return null;
	}

	public override void SetValue(object instance, object value)
	{
		((DependencyObject)instance).SetValue(property, value);
	}

	public override void ResetValue(object instance)
	{
		((DependencyObject)instance).ClearValue(property);
	}
}
