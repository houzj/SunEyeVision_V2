using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Represents a collection of design item properties.
/// </summary>
public abstract class DesignItemPropertyCollection : IEnumerable<DesignItemProperty>, IEnumerable
{
	/// <summary>
	/// Gets the property with the specified name.
	/// </summary>
	public DesignItemProperty this[string name] => GetProperty(name);

	/// <summary>
	/// Gets the design item property representing the specified dependency property.
	/// The property must not be an attached property.
	/// </summary>
	public DesignItemProperty this[DependencyProperty dependencyProperty] => GetProperty(dependencyProperty);

	/// <summary>
	/// Gets the design item property with the specified name.
	/// </summary>
	public abstract DesignItemProperty GetProperty(string name);

	/// <summary>
	/// Check the design item property with the specified name.
	/// </summary>
	public abstract bool ContainsKeyProperty(string name);

	/// <summary>
	/// Gets the attached property on the specified owner with the specified name.
	/// </summary>
	public abstract DesignItemProperty GetAttachedProperty(Type ownerType, string name);

	/// <summary>
	/// Gets the design item property representing the specified dependency property.
	/// The property must not be an attached property.
	/// </summary>
	public DesignItemProperty GetProperty(DependencyProperty dependencyProperty)
	{
		if (dependencyProperty == null)
		{
			throw new ArgumentNullException("dependencyProperty");
		}
		return GetProperty(dependencyProperty.Name);
	}

	/// <summary>
	/// Gets the design item property representing the specified attached dependency property.
	/// </summary>
	public DesignItemProperty GetAttachedProperty(DependencyProperty dependencyProperty)
	{
		if (dependencyProperty == null)
		{
			throw new ArgumentNullException("dependencyProperty");
		}
		return GetAttachedProperty(dependencyProperty.OwnerType, dependencyProperty.Name);
	}

	/// <summary>
	/// Gets an enumerator to enumerate the properties that have a non-default value.
	/// </summary>
	public abstract IEnumerator<DesignItemProperty> GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
