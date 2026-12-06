using System;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Static methods to help with <see cref="T:System.Windows.Markup.INameScope" /> operations on Xaml elements.
/// </summary>
public static class NameScopeHelper
{
	/// <summary>
	/// Finds the XAML namescope for the specified object and uses it to unregister the old name and then register the new name.
	/// </summary>
	/// <param name="namedObject">The object where the name was changed.</param>
	/// <param name="oldName">The old name.</param>
	/// <param name="newName">The new name.</param>
	public static void NameChanged(XamlObject namedObject, string oldName, string newName)
	{
		for (XamlObject xamlObject = namedObject; xamlObject != null; xamlObject = xamlObject.ParentObject)
		{
			INameScope nameScopeFromObject = GetNameScopeFromObject(xamlObject);
			if (nameScopeFromObject != null)
			{
				if (oldName != null)
				{
					try
					{
						nameScopeFromObject.UnregisterName(oldName);
					}
					catch (Exception)
					{
					}
				}
				if (newName == null)
				{
					break;
				}
				nameScopeFromObject.RegisterName(newName, namedObject.Instance);
				try
				{
					PropertyInfo property = namedObject.ElementType.GetProperty(namedObject.RuntimeNameProperty);
					if (property != null)
					{
						property.SetValue(namedObject.Instance, newName, null);
					}
					break;
				}
				catch (Exception)
				{
					break;
				}
			}
		}
	}

	/// <summary>
	/// Gets the XAML namescope for the specified object.
	/// </summary>
	/// <param name="obj">The object to get the XAML namescope for.</param>
	/// <returns>A XAML namescope, as an <see cref="T:System.Windows.Markup.INameScope" /> instance.</returns>
	public static INameScope GetNameScopeFromObject(XamlObject obj)
	{
		INameScope nameScope = null;
		while (obj != null)
		{
			nameScope = obj.Instance as INameScope;
			if (nameScope == null)
			{
				XamlObject xamlObject = ((obj.ParentObject != null) ? obj.ParentObject : obj);
				if (xamlObject.Instance is DependencyObject dependencyObject)
				{
					nameScope = NameScope.GetNameScope(dependencyObject);
				}
				if (nameScope != null)
				{
					break;
				}
			}
			obj = obj.ParentObject;
		}
		return nameScope;
	}

	/// <summary>
	/// Clears the <see cref="F:System.Windows.NameScope.NameScopeProperty" /> if the object is a <see cref="T:System.Windows.DependencyObject" />.
	/// </summary>
	/// <param name="obj">The object to clear the <see cref="F:System.Windows.NameScope.NameScopeProperty" /> on.</param>
	public static void ClearNameScopeProperty(object obj)
	{
		if (obj is DependencyObject dependencyObject)
		{
			dependencyObject.ClearValue(NameScope.NameScopeProperty);
		}
	}
}
