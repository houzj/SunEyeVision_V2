using System;
using System.ComponentModel;
using System.Windows;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Extension methods used in the WPF designer.
/// </summary>
public static class ExtensionMethods
{
	/// <summary>
	/// Rounds position and size of a Rect to PlacementInformation.BoundsPrecision digits. 
	/// </summary>
	public static Rect Round(this Rect rect)
	{
		return new Rect(Math.Round(rect.X, 0), Math.Round(rect.Y, 0), Math.Round(rect.Width, 0), Math.Round(rect.Height, 0));
	}

	/// <summary>
	/// Gets the design item property for the specified member descriptor.
	/// </summary>
	public static DesignItemProperty GetProperty(this DesignItemPropertyCollection properties, MemberDescriptor md)
	{
		DesignItemProperty designItemProperty = null;
		if (md is PropertyDescriptor property)
		{
			DependencyPropertyDescriptor dependencyPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(property);
			if (dependencyPropertyDescriptor != null)
			{
				designItemProperty = ((!dependencyPropertyDescriptor.IsAttached) ? properties.GetProperty(dependencyPropertyDescriptor.DependencyProperty) : properties.GetAttachedProperty(dependencyPropertyDescriptor.DependencyProperty));
			}
		}
		if (designItemProperty == null)
		{
			designItemProperty = properties[md.Name];
		}
		return designItemProperty;
	}

	/// <summary>
	/// Gets if the specified design item property represents an attached dependency property.
	/// </summary>
	public static bool IsAttachedDependencyProperty(this DesignItemProperty property)
	{
		if (property.DependencyProperty != null)
		{
			DependencyPropertyDescriptor dependencyPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(property.DependencyProperty, property.DesignItem.ComponentType);
			return dependencyPropertyDescriptor.IsAttached;
		}
		return false;
	}
}
