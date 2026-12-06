using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using SunEyeVision.Localization;
using SunEyeVision.PropertyGrid.CustomAttribute;

namespace SunEyeVision.PropertyGrid.Controls;

public class EnumPropertyEditor : PropertyEditorBase
{
	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		EnumEditor enumEditor = new EnumEditor();
		Binding binding = new Binding(propertyItem.PropertyName)
		{
			NotifyOnValidationError = true,
			Source = propertyItem.DataSourceObj,
			Converter = GetConverter(propertyItem),
			Mode = BindingMode.TwoWay
		};
		enumEditor.SetBinding(EnumEditor.SelectedItemProperty, binding);
		Array values = Enum.GetValues(propertyItem.PropertyType);
		if (values == null)
		{
			return enumEditor;
		}
		if (values.Length > 0)
		{
			FieldInfo field = propertyItem.PropertyType.GetField(values.GetValue(0)?.ToString());
			if (null != field && field.GetCustomAttribute<EnumDisplayAttribute>() != null)
			{
				Dictionary<object, string> dictionary = new Dictionary<object, string>();
				foreach (object item in values)
				{
					FieldInfo field2 = propertyItem.PropertyType.GetField(item.ToString());
					EnumDisplayAttribute enumDisplayAttribute = (((object)field2 != null) ? field2.GetCustomAttribute<EnumDisplayAttribute>() : null);
					if (enumDisplayAttribute != null)
					{
						string value = (enumDisplayAttribute.CanBeTranslated ? AppLocalizationService.GetLang(enumDisplayAttribute.Name) : enumDisplayAttribute.Name);
						dictionary.Add(item, value);
					}
				}
				enumEditor.ItemSource = dictionary;
				enumEditor.IsDisplayAttribute = true;
			}
			else
			{
				enumEditor.ItemSource = values;
			}
		}
		return enumEditor;
	}

	public override DependencyProperty GetDependencyProperty()
	{
		return Selector.SelectedValueProperty;
	}
}
