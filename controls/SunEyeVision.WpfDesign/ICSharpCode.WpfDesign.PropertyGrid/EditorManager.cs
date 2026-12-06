using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace ICSharpCode.WpfDesign.PropertyGrid;

/// <summary>
/// Manages registered type and property editors.
/// </summary>
public static class EditorManager
{
	private static Dictionary<Type, Type> typeEditors = new Dictionary<Type, Type>();

	private static Dictionary<string, Type> propertyEditors = new Dictionary<string, Type>();

	private static Type defaultComboboxEditor;

	private static Type defaultTextboxEditor;

	/// <summary>
	/// Creates a property editor for the specified <paramref name="property" />
	/// </summary>
	public static FrameworkElement CreateEditor(DesignItemProperty property)
	{
		if (!propertyEditors.TryGetValue(property.FullName, out var value))
		{
			Type type = property.ReturnType;
			while (type != null && !typeEditors.TryGetValue(type, out value))
			{
				type = type.BaseType;
			}
			foreach (KeyValuePair<Type, Type> typeEditor in typeEditors)
			{
				if (typeEditor.Key.IsAssignableFrom(property.ReturnType))
				{
					return (FrameworkElement)Activator.CreateInstance(typeEditor.Value);
				}
			}
			if (value == null)
			{
				IEnumerable standardValues = Metadata.GetStandardValues(property.ReturnType);
				if (standardValues != null)
				{
					ItemsControl itemsControl = (ItemsControl)Activator.CreateInstance(defaultComboboxEditor);
					itemsControl.ItemsSource = standardValues;
					if (Nullable.GetUnderlyingType(property.ReturnType) != null)
					{
						itemsControl.GetType().GetProperty("IsNullable").SetValue(itemsControl, true, null);
					}
					return itemsControl;
				}
				return (FrameworkElement)Activator.CreateInstance(defaultTextboxEditor);
			}
		}
		return (FrameworkElement)Activator.CreateInstance(value);
	}

	/// <summary>
	/// Registers the Textbox Editor.
	/// </summary>
	public static void SetDefaultTextBoxEditorType(Type type)
	{
		defaultTextboxEditor = type;
	}

	/// <summary>
	/// Registers the Combobox Editor.
	/// </summary>
	public static void SetDefaultComboBoxEditorType(Type type)
	{
		defaultComboboxEditor = type;
	}

	/// <summary>
	/// Registers property editors defined in the specified assembly.
	/// </summary>
	public static void RegisterAssembly(Assembly assembly)
	{
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		Type[] exportedTypes = assembly.GetExportedTypes();
		foreach (Type type in exportedTypes)
		{
			object[] customAttributes = type.GetCustomAttributes(typeof(TypeEditorAttribute), inherit: false);
			for (int j = 0; j < customAttributes.Length; j++)
			{
				TypeEditorAttribute typeEditorAttribute = (TypeEditorAttribute)customAttributes[j];
				CheckValidEditor(type);
				typeEditors[typeEditorAttribute.SupportedPropertyType] = type;
			}
			object[] customAttributes2 = type.GetCustomAttributes(typeof(PropertyEditorAttribute), inherit: false);
			for (int k = 0; k < customAttributes2.Length; k++)
			{
				PropertyEditorAttribute propertyEditorAttribute = (PropertyEditorAttribute)customAttributes2[k];
				CheckValidEditor(type);
				string key = propertyEditorAttribute.PropertyDeclaringType.FullName + "." + propertyEditorAttribute.PropertyName;
				propertyEditors[key] = type;
			}
		}
	}

	private static void CheckValidEditor(Type type)
	{
		if (!typeof(FrameworkElement).IsAssignableFrom(type))
		{
			throw new DesignerException("Editor types must derive from FrameworkElement!");
		}
	}
}
