using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows;
using System.Windows.Media;
using SunEyeVision.FrontendUI.WPF.Convert;
using SunEyeVision.FrontendUI.WPF.Editors;
using SunEyeVision.FrontendUI.WPF.Localized;

namespace SunEyeVision.FrontendUI.WPF.Extension;

internal static class CustomPropertyDescriptorHelper
{
	private static List<MappingItem> _displaynameMaps;

	private static List<MappingItem> _categoryMaps;

	static CustomPropertyDescriptorHelper()
	{
		_displaynameMaps = LocalizedHelper.GetMappingItems("property_displayname");
		_categoryMaps = LocalizedHelper.GetMappingItems("property_category");
	}

	public static void Reset()
	{
		_displaynameMaps = LocalizedHelper.GetMappingItems("property_displayname");
		_categoryMaps = LocalizedHelper.GetMappingItems("property_category");
	}

	internal static TypeConverter GetTypeConverter(this PropertyDescriptor pd)
	{
		if (pd.PropertyType == typeof(Font))
		{
			return new FontConver();
		}
		if (pd.Name == "Header")
		{
			return new StringConverter();
		}
		if (pd.PropertyType == typeof(Thickness) && pd.Name == "Margin")
		{
			return new MarginConvert();
		}
		return pd.Converter;
	}

	internal static string GetDisplayName(this PropertyDescriptor pd)
	{
		string mappingValue = _displaynameMaps.GetMappingValue(pd.Name);
		return mappingValue ?? pd.DisplayName;
	}

	internal static string GetCategory(this PropertyDescriptor pd)
	{
		string mappingValue = _categoryMaps.GetMappingValue(pd.Name);
		return mappingValue ?? pd.Category;
	}

	internal static object GetCustomEditor(this PropertyDescriptor pd, Type baseEditorType)
	{
		if (pd.PropertyType == typeof(System.Windows.Media.Brush))
		{
			return new BrushEditor();
		}
		if (pd.PropertyType == typeof(Font))
		{
			return new FontEditor();
		}
		if (pd.PropertyType == typeof(string) && pd.Name == "ImageData")
		{
			return new ImageSourceEditor();
		}
		return pd.GetEditor(baseEditorType);
	}
}
