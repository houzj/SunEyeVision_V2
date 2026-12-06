using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.FrontendUI.Wpf.Editors;
using SunEyeVision.FrontendUI.Wpf.Extension;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Wpf.Localized;

internal static class LocalizedHelper
{
	private static string filepath;

	private static List<MappingItem> _items;

	static LocalizedHelper()
	{
		Reset();
	}

	public static void Reset()
	{
		filepath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "myLibs\\SunEyeVision.FrontendUI.Wpf\\Config\\localized.xml";
		_items = typeof(List<MappingItem>).DeSerialization(filepath) as List<MappingItem>;
		CustomPropertyDescriptorHelper.Reset();
		CommandTypeEditor.Rest();
		CommandTypeConvert.Rest();
		PatternConvert.Rest();
		PatternEditor.Rest();
	}

	internal static List<MappingItem> GetMappingItems(string category)
	{
		return (_items == null) ? null : _items.Where((MappingItem p) => p.Category == category).ToList();
	}

	internal static MappingItem GetMappingItem(this List<MappingItem> categoryitems, string name)
	{
		return categoryitems?.FirstOrDefault((MappingItem p) => p.Name == name);
	}

	internal static string GetMappingValue(this List<MappingItem> categoryitems, string name)
	{
		return categoryitems.GetMappingItem(name)?.DisplayName;
	}
}
